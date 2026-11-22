using System;
using System.Drawing;
using System.Text;
using TalkingClipboard;

namespace TalkingClipboard.UI
{
    /// <summary>文本区排版样式，随主题与字号自适应</summary>
    public sealed class RtfStyle
    {
        public string FontName = "Microsoft YaHei";
        public float FontSizePt = 16f;
        public double LineSpacing = 1.5;
        public bool FirstLineIndent = true;
        public Color TextColor = Color.FromArgb(31, 36, 48);
        public Color AccentColor = Color.FromArgb(79, 107, 237);
    }

    /// <summary>
    /// 把整理好段落的纯文本渲染成 RTF 交给 RichTextBox 显示。
    ///
    /// 直接设置 Text 只能控制字体，行距、段间空行、首行缩进、列表标记强调都做不到；
    /// RTF 可以精确控制这些，且 RichTextBox.Text 依然返回纯文本，
    /// 因此朗读文本、逐句高亮的字符索引完全不受排版样式影响。
    /// 所有中文以 \uN? 转义（\uc1 指定跳过 1 个回退字符），并对 \ { } 做转义。
    /// </summary>
    public static class DisplayFormatter
    {
        /// <summary>返回 null 表示空文本，由调用方回退到 RichTextBox.Text = ""</summary>
        public static string BuildRtf(string displayText, RtfStyle style)
        {
            if (string.IsNullOrEmpty(displayText)) return null;

            // RTF 字号单位是半点，行距 240 = 单倍，缩进单位是 twip（1/20 磅）
            int halfPoints = Math.Max(12, (int)Math.Round(style.FontSizePt * 2));
            int lineSpacing = Math.Max(240, (int)Math.Round(240 * style.LineSpacing));
            int firstIndent = style.FirstLineIndent
                ? (int)Math.Round(style.FontSizePt * 2 * 20)   // 首行缩进 2 个汉字
                : 0;

            StringBuilder sb = new StringBuilder();
            sb.Append("{\\rtf1\\ansi\\ansicpg936\\deff0\\uc1");
            sb.Append("{\\fonttbl{\\f0\\fnil\\fcharset134 ").Append(style.FontName).Append(";}}");
            sb.Append("{\\colortbl;")
              .Append(ToRtfColor(style.TextColor)).Append(';')
              .Append(ToRtfColor(style.AccentColor)).Append(";}");
            sb.Append("\\viewkind4");

            string[] lines = displayText.Split('\n');
            int paragraphIndex = 0;
            bool pendingBlank = false;

            foreach (string line in lines)
            {
                if (line.Trim().Length == 0)
                {
                    pendingBlank = true;
                    continue;
                }

                if (paragraphIndex > 0)
                {
                    sb.Append("\\par");
                    if (pendingBlank) sb.Append("\\par");   // 段落之间留一个空行
                }

                int mark = SpeechTextNormalizer.BulletPrefixLength(line);

                sb.Append("\\pard\\plain\\f0\\fs").Append(halfPoints)
                  .Append("\\cf1\\sl").Append(lineSpacing)
                  .Append("\\slmult1\\sb0\\sa0\\li0\\ri0\\fi")
                  .Append(mark > 0 ? 0 : firstIndent)
                  .Append(' ');

                if (mark > 0)
                {
                    // 列表标记用强调色加粗，正文回到常规色，且不套用首行缩进
                    sb.Append("\\b\\cf2 ");
                    AppendEscaped(sb, line.Substring(0, mark));
                    sb.Append("\\b0\\cf1 ");
                    AppendEscaped(sb, line.Substring(mark));
                }
                else
                {
                    AppendEscaped(sb, line);
                }

                paragraphIndex++;
                pendingBlank = false;
            }

            sb.Append('}');
            return sb.ToString();
        }

        private static string ToRtfColor(Color c)
        {
            return "\\red" + c.R + "\\green" + c.G + "\\blue" + c.B;
        }

        private static void AppendEscaped(StringBuilder sb, string text)
        {
            foreach (char ch in text)
            {
                if (ch == '\\' || ch == '{' || ch == '}')
                {
                    sb.Append('\\').Append(ch);
                }
                else if (ch == '\t')
                {
                    sb.Append("\\tab ");
                }
                else if (ch < 0x20)
                {
                    // 控制字符不写入 RTF
                }
                else if (ch < 0x80)
                {
                    sb.Append(ch);
                }
                else
                {
                    int code = (int)ch;
                    if (code > 32767) code -= 65536;   // \uN 使用有符号 16 位
                    sb.Append("\\u").Append(code).Append('?');
                }
            }
        }
    }
}
