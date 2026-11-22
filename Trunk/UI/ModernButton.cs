using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 现代化按钮：扁平、无系统焦点虚线框、平滑圆角，颜色随主题自动变化。
    /// 通过 Style 区分主按钮、次要按钮、轮廓按钮与纯文字按钮。
    ///
    /// 边缘之所以会「毛」，以及这里的对策：
    ///   · 1px Pen 描边画在路径中心，一半落在控件外被裁掉，圆角处会出现半像素锯齿；
    ///     改成「外层填边框色 + 内层填背景色」两次抗锯齿填充，边框宽度恒定且边缘平滑。
    ///   · 路径用 (0, 0, Width, Height)，不再用 Width-1 / Height-1，
    ///     避免最右、最下各留 1px 半透明缝。
    ///   · 每帧先用父容器底色清屏，避免「双缓冲 + 透明背景」在圆角外留下上一帧的方角色块。
    /// CornerRadius = 0 即为干净直角，> 0 为平滑圆角。
    /// </summary>
    public class ModernButton : Button
    {
        public enum ButtonStyle
        {
            Primary,
            Secondary,
            Outline,
            Text
        }

        private ButtonStyle _buttonStyle = ButtonStyle.Primary;
        private int _cornerRadius = 8;
        private bool _isHovered = false;
        private bool _isPressed = false;
        private Color _customBackColor = Color.Empty;
        private Color _customForeColor = Color.Empty;

        public ButtonStyle Style
        {
            get { return _buttonStyle; }
            set { if (_buttonStyle != value) { _buttonStyle = value; Invalidate(); } }
        }

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { int r = Math.Max(0, value); if (_cornerRadius != r) { _cornerRadius = r; Invalidate(); } }
        }

        public Color CustomBackColor
        {
            get { return _customBackColor; }
            set { if (_customBackColor != value) { _customBackColor = value; Invalidate(); } }
        }

        public Color CustomForeColor
        {
            get { return _customForeColor; }
            set { if (_customForeColor != value) { _customForeColor = value; Invalidate(); } }
        }

        public ModernButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);
            Size = new Size(100, 34);
            Cursor = Cursors.Hand;
        }

        /// <summary>不画系统焦点虚线框，避免出现一圈锯齿状虚线</summary>
        protected override bool ShowFocusCues
        {
            get { return false; }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _isPressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _isPressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;

            // 圆角之外必须与父容器同色，否则透明背景 + 双缓冲会留下方角残影
            g.Clear(GetParentBackColor());

            ColorScheme c = ThemeManager.GetCurrentColors();
            Rectangle outer = new Rectangle(0, 0, Width, Height);
            Rectangle inner = new Rectangle(1, 1, Math.Max(0, Width - 2), Math.Max(0, Height - 2));

            Color back, fore, border;
            GetStateColors(c, out back, out fore, out border);

            bool hasBorder = (border != Color.Transparent && _buttonStyle != ButtonStyle.Text);
            bool hasBack = (back != Color.Transparent);

            if (hasBorder || hasBack)
            {
                using (GraphicsPath outerPath = CreateRoundedRectanglePath(outer, _cornerRadius))
                {
                    // 外层：边框色（无边框时直接是背景色）
                    using (SolidBrush brush = new SolidBrush(hasBorder ? border : back))
                    {
                        g.FillPath(brush, outerPath);
                    }

                    // 内层：背景色，比外层小 1px，形成宽度恒定的平滑边框
                    if (hasBorder && hasBack)
                    {
                        using (GraphicsPath innerPath =
                            CreateRoundedRectanglePath(inner, Math.Max(0, _cornerRadius - 1)))
                        using (SolidBrush brush = new SolidBrush(back))
                        {
                            g.FillPath(brush, innerPath);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(Text))
            {
                TextRenderer.DrawText(g, Text, Font, outer, fore,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPadding |
                    TextFormatFlags.NoPrefix);
            }
        }

        private void GetStateColors(ColorScheme c, out Color back, out Color fore, out Color border)
        {
            Color primary = _customBackColor.IsEmpty ? c.Primary : _customBackColor;
            Color primaryFore = _customForeColor.IsEmpty ? c.OnPrimary : _customForeColor;

            switch (_buttonStyle)
            {
                case ButtonStyle.Secondary:
                    back = c.Surface; fore = c.OnBackground; border = c.BorderStrong;
                    break;
                case ButtonStyle.Outline:
                    // 淡底 + 主色边框：有实底才能走双层填充，边缘才平滑
                    back = c.PrimarySoft; fore = primary; border = primary;
                    break;
                case ButtonStyle.Text:
                    back = Color.Transparent; fore = primary; border = Color.Transparent;
                    break;
                default:
                    back = primary; fore = primaryFore; border = primary;
                    break;
            }

            if (!Enabled)
            {
                back = (_buttonStyle == ButtonStyle.Primary) ? c.Disabled
                     : (_buttonStyle == ButtonStyle.Text) ? Color.Transparent
                     : c.Surface;
                fore = c.TextMuted;
                border = c.Border;
            }
            else if (_isPressed)
            {
                back = (_buttonStyle == ButtonStyle.Primary) ? c.PrimaryHover : c.Hover;
            }
            else if (_isHovered)
            {
                if (_buttonStyle == ButtonStyle.Primary)
                    back = c.PrimaryHover;
                else if (_buttonStyle == ButtonStyle.Secondary || _buttonStyle == ButtonStyle.Outline)
                    back = c.Hover;
                else
                    back = c.PrimarySoft;
            }
        }

        /// <summary>取最近一层不透明的父容器底色，用于圆角外的清屏</summary>
        private Color GetParentBackColor()
        {
            Control parent = Parent;
            while (parent != null)
            {
                Color bc = parent.BackColor;
                if (bc != Color.Transparent && bc.A == 255) return bc;
                parent = parent.Parent;
            }
            return SystemColors.Control;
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
