using System;
using System.Collections.Generic;
using System.Text;

namespace TalkingClipboard
{
    /// <summary>
    /// 送进语音引擎的文本，以及「朗读文本坐标 → 文本区原文坐标」的映射表。
    ///
    /// 为什么需要映射：为了让排版换行不产生停顿，朗读前会把文本里的软换行合并掉，
    /// 但 System.Speech 的 SpeakProgress 事件回报的 CharacterPosition 是相对「朗读文本」的，
    /// 直接拿去 Select 文本区会错位。MapRange 负责把它换算回原文坐标。
    /// </summary>
    public sealed class SpeechText
    {
        private readonly int[] _map; // 每个朗读字符对应原文索引；null 表示未做变换

        public readonly string Text;
        public readonly int JoinedLineBreaks;

        public SpeechText(string text, int[] map, int joinedLineBreaks)
        {
            Text = text ?? string.Empty;
            _map = map;
            JoinedLineBreaks = joinedLineBreaks;
        }

        /// <summary>未做任何变换：朗读文本 = 原文，进度坐标可直接用于文本区</summary>
        public static SpeechText Identity(string raw)
        {
            return new SpeechText(raw ?? string.Empty, null, 0);
        }

        /// <summary>把朗读进度区间换算成原文区间，用于精确高亮</summary>
        public void MapRange(int pos, int len, out int originalPos, out int originalLen)
        {
            if (_map == null || _map.Length == 0)
            {
                originalPos = pos;
                originalLen = len;
                return;
            }

            if (pos < 0) pos = 0;
            if (pos >= _map.Length) pos = _map.Length - 1;

            int end = pos + (len > 0 ? len : 1) - 1;
            if (end < pos) end = pos;
            if (end >= _map.Length) end = _map.Length - 1;

            originalPos = _map[pos];
            originalLen = Math.Max(1, _map[end] - originalPos + 1);
        }
    }

    /// <summary>
    /// 把「从 PDF / 网页复制来的带硬换行的文本」整理成适合朗读的连续文本。
    ///
    /// System.Speech（SAPI）会把换行符当成句子 / 段落边界并插入停顿，
    /// 于是「担⏎忧」会被读成「担 …… 忧」。本类只保留三类真正该停顿的换行：
    ///   · 句末标点之后的换行（。！？!?…；; .）
    ///   · 空行（段落分隔）
    ///   · 列表项 / 编号开头的换行（◆ ● 1. 等）
    /// 其余一律视为排版软换行合并掉，并按中英文习惯决定是否补空格。
    /// </summary>
    public static class SpeechTextNormalizer
    {
        // 收尾引号 / 括号：句末标点常常跟在它们后面
        private const string Closers = "”’\"')]}】』〉》」｟｠";

        // 常见的项目符号
        private const string Bullets = "◆●○◇■□▪▫‣•·*※▶►§";

        public static SpeechText Normalize(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return SpeechText.Identity(raw);

            StringBuilder sb = new StringBuilder(raw.Length);
            List<int> map = new List<int>(raw.Length);
            int joined = 0;
            int i = 0;
            int n = raw.Length;

            while (i < n)
            {
                char c = raw[i];

                if (c != '\r' && c != '\n')
                {
                    sb.Append(c);
                    map.Add(i);
                    i++;
                    continue;
                }

                // 吸收整个换行序列（\r\n / \n / \r）
                int nlStart = i;
                int j = (c == '\r' && i + 1 < n && raw[i + 1] == '\n') ? i + 2 : i + 1;

                // 跳过行尾残留空白后再判断是不是「空行 / 段落分隔」
                int peek = j;
                while (peek < n && (raw[peek] == ' ' || raw[peek] == '\t')) peek++;
                bool blankLine = (peek < n && (raw[peek] == '\r' || raw[peek] == '\n'));

                bool sentenceEnd = IsSentenceEnd(raw, nlStart);
                bool bullet = IsBulletStart(raw, j);

                if (blankLine || sentenceEnd || bullet)
                {
                    // 保留一次停顿；后续连续换行一并吞掉，避免多个 \n 叠加成超长停顿
                    sb.Append('\n');
                    map.Add(nlStart);
                    while (j < n && (raw[j] == '\r' || raw[j] == '\n'))
                    {
                        if (raw[j] == '\r' && j + 1 < n && raw[j + 1] == '\n') j += 2;
                        else j++;
                    }
                }
                else
                {
                    // 排版换行常常伴随行尾多余空格，合并前先清掉，
                    // 否则「担  ⏎忧」会变成「担  忧」，空格仍会造成轻微顿挫。
                    while (sb.Length > 0 && IsSpace(sb[sb.Length - 1]))
                    {
                        sb.Remove(sb.Length - 1, 1);
                        map.RemoveAt(map.Count - 1);
                    }

                    // 同样跳过下一行的行首缩进
                    while (j < n && IsSpace(raw[j])) j++;

                    char prev = (sb.Length > 0) ? sb[sb.Length - 1] : '\0';
                    char next = NextNonSpace(raw, j);
                    char joiner = DecideJoiner(prev, next);

                    if (prev == '-' && IsWordChar(next))
                    {
                        // 英文断词连字符：删掉行尾 '-'，把单词拼回来（poten-⏎tial → potential）
                        sb.Remove(sb.Length - 1, 1);
                        map.RemoveAt(map.Count - 1);
                    }
                    else if (joiner != '\0')
                    {
                        sb.Append(joiner);
                        map.Add(nlStart);
                    }

                    joined++;
                }

                i = j;
            }

            return new SpeechText(sb.ToString(), map.ToArray(), joined);
        }

        // 单段文字超过这个长度且刚好落在句末时另起一段，避免整篇挤成一大块
        private const int MaxParagraphChars = 160;

        /// <summary>
        /// 把复制来的文本整理成适合阅读的段落，用于文本区显示。
        /// 与 Normalize 的区别：Normalize 产出「给语音引擎的连续文本」并附带位置映射；
        /// 这里产出「给人看的排版文本」，段落之间用空行分隔，由 DisplayFormatter 转成 RTF。
        /// 本方法是幂等的：对已经排版过的文本再跑一次，结果保持不变。
        /// </summary>
        public static string FormatForDisplay(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return string.Empty;

            string text = raw.Replace("\r\n", "\n").Replace('\r', '\n');
            string[] lines = text.Split('\n');

            List<string> paragraphs = new List<string>();
            StringBuilder current = new StringBuilder();
            bool pendingBreak = false;

            foreach (string line in lines)
            {
                string trimmed = TrimSpaces(line);

                if (trimmed.Length == 0)
                {
                    if (current.Length > 0)
                    {
                        paragraphs.Add(current.ToString());
                        current.Length = 0;
                    }
                    pendingBreak = true;   // 空行 = 明确的段落分隔
                    continue;
                }

                bool isList = BulletPrefixLength(trimmed) > 0;

                if (current.Length == 0)
                {
                    current.Append(trimmed);
                }
                else if (pendingBreak || isList || ShouldBreakParagraph(current.ToString()))
                {
                    paragraphs.Add(current.ToString());
                    current.Length = 0;
                    current.Append(trimmed);
                }
                else
                {
                    // 排版软换行：合并成一段，中文直连、英文补空格、清掉行尾空白
                    while (current.Length > 0 && IsSpace(current[current.Length - 1]))
                        current.Length--;

                    if (current.Length > 0)
                    {
                        char prev = current[current.Length - 1];
                        char next = trimmed[0];
                        char joiner = DecideJoiner(prev, next);

                        if (prev == '-' && IsWordChar(next))
                            current.Length--;                 // 英文断词连字符
                        else if (joiner != '\0')
                            current.Append(joiner);
                    }
                    current.Append(trimmed);
                }

                pendingBreak = false;
            }

            if (current.Length > 0) paragraphs.Add(current.ToString());

            return string.Join("\n\n", paragraphs.ToArray());
        }

        /// <summary>段落过长且刚好落在句末时断开</summary>
        private static bool ShouldBreakParagraph(string paragraph)
        {
            return paragraph.Length >= MaxParagraphChars &&
                   IsSentenceEnd(paragraph, paragraph.Length);
        }

        /// <summary>返回行首项目符号 / 编号的长度（含其后空白），0 表示普通段落</summary>
        public static int BulletPrefixLength(string line)
        {
            if (string.IsNullOrEmpty(line)) return 0;

            int k = 0;
            while (k < line.Length && IsSpace(line[k])) k++;
            if (k >= line.Length) return 0;

            char c = line[k];
            if (Bullets.IndexOf(c) >= 0)
            {
                int end = k + 1;
                while (end < line.Length && IsSpace(line[end])) end++;
                return end;
            }

            if (char.IsDigit(c))
            {
                int m = k;
                while (m < line.Length && char.IsDigit(line[m])) m++;
                if (m < line.Length &&
                    (line[m] == '.' || line[m] == ')' || line[m] == '、' || line[m] == '．') &&
                    m + 1 < line.Length && IsSpace(line[m + 1]))
                {
                    int end = m + 1;
                    while (end < line.Length && IsSpace(line[end])) end++;
                    return end;
                }
            }
            return 0;
        }

        private static string TrimSpaces(string s)
        {
            int a = 0, b = s.Length;
            while (a < b && IsSpace(s[a])) a++;
            while (b > a && IsSpace(s[b - 1])) b--;
            return (a == 0 && b == s.Length) ? s : s.Substring(a, b - a);
        }

        /// <summary>换行前是否已经是一个完整句子（允许句末标点后跟收尾引号/括号）</summary>
        private static bool IsSentenceEnd(string raw, int nlStart)
        {
            int k = nlStart - 1;
            while (k >= 0 && IsSpace(raw[k])) k--;
            if (k < 0) return false;

            while (k >= 0 && Closers.IndexOf(raw[k]) >= 0)
            {
                k--;
                while (k >= 0 && IsSpace(raw[k])) k--;
            }
            if (k < 0) return false;

            char c = raw[k];
            // 数字后的点是小数点 / 序号，不作句末
            if (c == '.' && k - 1 >= 0 && char.IsDigit(raw[k - 1])) return false;

            return c == '。' || c == '！' || c == '？' || c == '!' || c == '?' ||
                   c == '…' || c == '\u2026' || c == '；' || c == ';' || c == '.';
        }

        /// <summary>换行后是否是列表项 / 编号开头</summary>
        private static bool IsBulletStart(string raw, int index)
        {
            int k = index;
            while (k < raw.Length && IsSpace(raw[k])) k++;
            if (k >= raw.Length) return false;

            char c = raw[k];
            if (Bullets.IndexOf(c) >= 0) return true;

            if (char.IsDigit(c))
            {
                int m = k;
                while (m < raw.Length && char.IsDigit(raw[m])) m++;
                if (m < raw.Length && (raw[m] == '.' || raw[m] == ')' || raw[m] == '、' || raw[m] == '．'))
                {
                    return m + 1 < raw.Length && IsSpace(raw[m + 1]);
                }
            }
            return false;
        }

        /// <summary>合并两行时要不要补一个空格（两侧空白已被清理）</summary>
        private static char DecideJoiner(char prev, char next)
        {
            if (prev == '\0' || next == '\0') return '\0';

            bool pCjk = IsCjk(prev), nCjk = IsCjk(next);
            bool pPunct = IsCjkPunct(prev), nPunct = IsCjkPunct(next);
            bool pWord = IsWordChar(prev), nWord = IsWordChar(next);

            if (pPunct || nPunct) return '\0';               // 中文标点两侧不加空格
            if (pCjk && nCjk) return '\0';                   // 「担」+「忧」→「担忧」
            if (pCjk && nWord) return ' ';
            if (pWord && nCjk) return ' ';
            if (pWord && nWord) return ' ';                   // 英文单词之间补空格
            if (IsAsciiPunct(prev) && nWord) return ' ';

            return '\0';
        }

        private static char NextNonSpace(string raw, int from)
        {
            int k = from;
            while (k < raw.Length && IsSpace(raw[k])) k++;
            if (k >= raw.Length || raw[k] == '\r' || raw[k] == '\n') return '\0';
            return raw[k];
        }

        private static bool IsSpace(char c)
        {
            return c == ' ' || c == '\t' || c == '\u3000' || c == '\u00A0';
        }

        private static bool IsCjk(char c)
        {
            return (c >= '\u3400' && c <= '\u9FFF') ||
                   (c >= '\uF900' && c <= '\uFAFF') ||
                   (c >= '\u3040' && c <= '\u30FF') ||
                   (c >= '\uAC00' && c <= '\uD7AF');
        }

        private static bool IsCjkPunct(char c)
        {
            return (c >= '\u3000' && c <= '\u303F') ||
                   (c >= '\uFF01' && c <= '\uFF65');
        }

        private static bool IsWordChar(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') ||
                   (c >= '0' && c <= '9');
        }

        private static bool IsAsciiPunct(char c)
        {
            return c == ',' || c == ':' || c == ';' || c == '!' || c == '?' || c == '.';
        }
    }
}
