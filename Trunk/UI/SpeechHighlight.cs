using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 朗读进度高亮控制器（消除朗读时文本区的抖动）。
    ///
    /// 原来的做法每次进度事件都 Select + SelectionBackColor + ScrollToCaret，会带来三个问题：
    ///   1. RichTextBox 的 EM_EXSETSEL 带 ES_AUTOVSCROLL，选区一变控件就可能自动滚动；
    ///   2. ScrollToCaret 会把插入点滚到可视区底部，逐词朗读时视口被一次次往下拖，
    ///      行与行之间来回跳，看起来就是「文字在抖」；
    ///   3. 更新过程没有冻结重绘，清除旧高亮、选中新词、系统选中色、自定义背景色
    ///      这些中间态会逐帧画出来，且高亮结束后仍留着一段「选中块」。
    ///
    /// 这里把每次更新包成一个原子操作：
    ///   · WM_SETREDRAW 冻结重绘，所有格式改动只在最后重绘一次；
    ///   · 记录并恢复滚动位置与用户选区（EM_GETSCROLLPOS / EM_SETSCROLLPOS）；
    ///   · 高亮只写字符背景色，不留下选中块，光标也不再被朗读抢走；
    ///   · 只有朗读位置离开舒适可视区时才一次滚动约一屏，不再逐词滚动。
    /// 结果：文本区在朗读过程中保持静止，高亮块平滑推进，跨屏时才整体滚动一次。
    /// </summary>
    internal sealed class SpeechHighlight
    {
        private const int WM_SETREDRAW = 0x000B;
        private const int WM_USER = 0x0400;
        private const int EM_GETSCROLLPOS = WM_USER + 221;
        private const int EM_SETSCROLLPOS = WM_USER + 222;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessagePtr(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessagePoint(IntPtr hWnd, int msg, IntPtr wParam, ref POINT lParam);

        private sealed class Scope
        {
            public bool Frozen;
            public POINT Scroll;        // 更新前的滚动位置
            public POINT Final;         // 更新后应该停留的滚动位置
            public bool HasFinal;
            public int SelStart;        // 用户原本的插入点 / 选区
            public int SelLength;
        }

        private int _start = -1;
        private int _length;

        /// <summary>把高亮移动到新的朗读区间</summary>
        public void Apply(RichTextBox rtb, int pos, int len, Color highlight, Color background)
        {
            if (!CanUse(rtb)) return;

            int total = rtb.TextLength;
            if (total == 0) return;
            if (pos < 0) pos = 0;
            if (pos >= total) return;           // 文本已被替换，放弃这次进度

            int actual = Math.Min(len, total - pos);
            if (actual <= 0) actual = 1;

            // 语音引擎偶尔会对同一段文字重复回报进度，区间完全相同时不必重绘
            if (_start == pos && _length == actual) return;

            Scope s = Begin(rtb);
            try
            {
                ClearCore(rtb, background);

                rtb.Select(pos, actual);
                rtb.SelectionBackColor = highlight;
                _start = pos;
                _length = actual;

                Restore(rtb, s);
                Follow(rtb, s, pos);
            }
            finally
            {
                End(rtb, s);
            }
        }

        /// <summary>去掉当前高亮，同样不改变滚动位置和用户选区</summary>
        public void Clear(RichTextBox rtb, Color background)
        {
            if (!CanUse(rtb))
            {
                Reset();
                return;
            }

            Scope s = Begin(rtb);
            try
            {
                ClearCore(rtb, background);
                Restore(rtb, s);
            }
            finally
            {
                End(rtb, s);
            }
        }

        /// <summary>文本被整体替换（Rtf / Text 重设）后调用，旧的字符格式已经不存在了</summary>
        public void Reset()
        {
            _start = -1;
            _length = 0;
        }

        /// <summary>换入新文本后明确回到顶部，不用 ScrollToCaret（它会把视口拖到插入点所在行）</summary>
        public void ScrollToTop(RichTextBox rtb)
        {
            if (!CanUse(rtb)) return;
            try { rtb.Select(0, 0); }
            catch { }
            POINT top = new POINT();
            SetScroll(rtb, top);
        }

        private void ClearCore(RichTextBox rtb, Color background)
        {
            if (_start >= 0 && _length > 0 && _start + _length <= rtb.TextLength)
            {
                rtb.Select(_start, _length);
                rtb.SelectionBackColor = background;
            }
            _start = -1;
            _length = 0;
        }

        private static bool CanUse(RichTextBox rtb)
        {
            return rtb != null && !rtb.IsDisposed && rtb.IsHandleCreated;
        }

        private static Scope Begin(RichTextBox rtb)
        {
            Scope s = new Scope();
            s.SelStart = rtb.SelectionStart;
            s.SelLength = rtb.SelectionLength;

            try
            {
                POINT p = new POINT();
                SendMessagePoint(rtb.Handle, EM_GETSCROLLPOS, IntPtr.Zero, ref p);
                s.Scroll = p;
                s.Final = p;
                s.HasFinal = true;
            }
            catch
            {
                s.HasFinal = false;
            }

            try
            {
                SendMessagePtr(rtb.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
                s.Frozen = true;
            }
            catch
            {
                s.Frozen = false;   // 冻结失败时退化为普通更新，不影响功能
            }
            return s;
        }

        /// <summary>恢复用户选区，并把滚动位置强制拉回更新前的值（覆盖 EM_EXSETSEL 的自动滚动）</summary>
        private static void Restore(RichTextBox rtb, Scope s)
        {
            try
            {
                int start = Math.Min(s.SelStart, rtb.TextLength);
                int length = Math.Min(s.SelLength, rtb.TextLength - start);
                rtb.Select(start, length);
            }
            catch { }

            if (s.HasFinal)
            {
                SetScroll(rtb, s.Scroll);
                s.Final = s.Scroll;
            }
        }

        /// <summary>
        /// 只在朗读位置离开舒适可视区时滚动，且一次滚动到「朗读行位于视口 1/3 处」。
        /// 逐词滚动是抖动的主要来源；按屏滚动后，一屏文字读完之前视口完全不动。
        /// </summary>
        private static void Follow(RichTextBox rtb, Scope s, int charIndex)
        {
            if (!s.HasFinal) return;

            int height = rtb.ClientSize.Height;
            if (height < 80) return;

            int y;
            try
            {
                int index = Math.Max(0, Math.Min(charIndex, rtb.TextLength - 1));
                y = rtb.GetPositionFromCharIndex(index).Y;   // 相对控件客户区，已含滚动偏移
            }
            catch { return; }

            int bottom = height - Math.Max(24, height / 5);
            if (y >= 0 && y <= bottom) return;              // 仍在可视区，不滚动

            POINT current = new POINT();
            GetScroll(rtb, ref current);

            POINT dest = new POINT();
            dest.X = current.X;
            dest.Y = Math.Max(0, current.Y + y - height / 3);
            if (dest.Y == current.Y) return;

            SetScroll(rtb, dest);
            s.Final = dest;
        }

        private static void End(RichTextBox rtb, Scope s)
        {
            if (s.Frozen)
            {
                try { SendMessagePtr(rtb.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero); }
                catch { }
            }

            // 解冻后再确认一次滚动位置，避免冻结期间的设置被延迟布局覆盖
            if (s.HasFinal)
            {
                try
                {
                    POINT final = s.Final;
                    SendMessagePoint(rtb.Handle, EM_SETSCROLLPOS, IntPtr.Zero, ref final);
                }
                catch { }
            }

            // 无论冻结是否成功，都只在这里触发一次完整重绘
            try { rtb.Invalidate(); }
            catch { }
        }

        private static void GetScroll(RichTextBox rtb, ref POINT p)
        {
            try { SendMessagePoint(rtb.Handle, EM_GETSCROLLPOS, IntPtr.Zero, ref p); }
            catch { }
        }

        private static void SetScroll(RichTextBox rtb, POINT p)
        {
            try
            {
                POINT pos = p;
                SendMessagePoint(rtb.Handle, EM_SETSCROLLPOS, IntPtr.Zero, ref pos);
            }
            catch { }
        }
    }
}
