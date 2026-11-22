using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 「设置」二级菜单的圆角容器。
    ///
    /// 它不挂在窗体上，而是被一个无边框弹出窗体承载，所以圆角之外会露出
    /// 弹出窗体的背景色（由主窗体同步为当前主题的 Background）。
    /// 颜色通过 ApplyColors 由主窗体在每次换肤时刷新。
    /// </summary>
    public class SettingsPanel : Panel
    {
        private int _cornerRadius = 14;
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
                    base.BackColor = value;   // 透明子控件继承正确的底色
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

        public SettingsPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            base.BackColor = _fillColor;
        }

        /// <summary>按当前配色刷新面板自身</summary>
        public void ApplyColors(ColorScheme c)
        {
            FillColor = c.Surface;
            BorderColor = c.Border;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 四个圆角之外露出父容器（弹出窗体）的背景色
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

    /// <summary>
    /// 承载设置面板的弹出窗体：无边框、不进任务栏，并带系统投影，
    /// 视觉上就是一个从「设置」按钮展开的二级菜单。
    /// </summary>
    public class SettingsPopupForm : Form
    {
        private const int CS_DROPSHADOW = 0x00020000;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }
    }
}
