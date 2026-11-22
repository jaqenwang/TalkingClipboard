using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 圆角卡片面板：可配置填充色、边框色与圆角半径，用作文本区与控制区的容器。
    /// 圆角之外露出父容器背景，因此卡片边缘是真正的圆角而不是方形色块。
    /// </summary>
    public class RoundedPanel : Panel
    {
        private int _cornerRadius = 12;
        private Color _fillColor = Color.White;
        private Color _borderColor = Color.FromArgb(227, 232, 240);
        private int _borderWidth = 1;

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set
            {
                int r = Math.Max(0, value);
                if (_cornerRadius != r) { _cornerRadius = r; Invalidate(); }
            }
        }

        public Color FillColor
        {
            get { return _fillColor; }
            set
            {
                if (_fillColor != value)
                {
                    _fillColor = value;
                    base.BackColor = value;   // 让透明子控件继承正确的底色
                    Invalidate();
                }
            }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { if (_borderColor != value) { _borderColor = value; Invalidate(); } }
        }

        public int BorderWidth
        {
            get { return _borderWidth; }
            set { if (_borderWidth != value) { _borderWidth = value; Invalidate(); } }
        }

        public RoundedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            base.BackColor = _fillColor;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color outer = (Parent == null) ? _fillColor : Parent.BackColor;
            g.Clear(outer);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = CreateRoundedRectanglePath(rect, _cornerRadius))
            using (SolidBrush brush = new SolidBrush(_fillColor))
            {
                g.FillPath(brush, path);
            }

            if (_borderWidth > 0 && _borderColor != Color.Transparent)
            {
                using (GraphicsPath path = CreateRoundedRectanglePath(rect, _cornerRadius))
                using (Pen pen = new Pen(_borderColor, _borderWidth))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        private static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int r = Math.Min(radius, Math.Min(rect.Width / 2, rect.Height / 2));
            if (r <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            int d = r * 2;
            Rectangle arc = new Rectangle(rect.X, rect.Y, d, d);
            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
