using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 现代化多行文本控件：圆角边框、占位符、焦点态与主题配色。
    /// 内部使用 RichTextBox，因此也支持朗读进度高亮（SelectionBackColor）。
    /// 主窗体目前使用「RoundedPanel + RichTextBox」组合，此控件作为通用控件库保留。
    /// </summary>
    public class ModernTextBox : UserControl
    {
        private RichTextBox _textBox;
        private Label _placeholderLabel;
        private string _placeholderText = "";
        private int _cornerRadius = 10;
        private bool _isFocused = false;
        private bool _isHovered = false;
        private Color _borderColor = Color.Empty;
        private Color _focusedBorderColor = Color.Empty;

        public override string Text
        {
            get { return _textBox == null ? "" : _textBox.Text; }
            set
            {
                if (_textBox != null)
                {
                    _textBox.Text = value;
                    UpdatePlaceholderVisibility();
                }
            }
        }

        public string PlaceholderText
        {
            get { return _placeholderText; }
            set
            {
                if (_placeholderText != value)
                {
                    _placeholderText = value;
                    if (_placeholderLabel != null) _placeholderLabel.Text = value;
                    UpdatePlaceholderVisibility();
                }
            }
        }

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set
            {
                int r = Math.Max(0, value);
                if (_cornerRadius != r) { _cornerRadius = r; Invalidate(); }
            }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { if (_borderColor != value) { _borderColor = value; Invalidate(); } }
        }

        public Color FocusedBorderColor
        {
            get { return _focusedBorderColor; }
            set { if (_focusedBorderColor != value) { _focusedBorderColor = value; Invalidate(); } }
        }

        public bool Multiline
        {
            get { return _textBox == null || _textBox.Multiline; }
            set
            {
                if (_textBox != null)
                {
                    _textBox.Multiline = value;
                    _textBox.ScrollBars = value ? RichTextBoxScrollBars.Vertical : RichTextBoxScrollBars.None;
                }
            }
        }

        public override Font Font
        {
            get { return _textBox == null ? base.Font : _textBox.Font; }
            set
            {
                base.Font = value;
                if (_textBox != null) _textBox.Font = value;
                if (_placeholderLabel != null) _placeholderLabel.Font = value;
            }
        }

        public bool ReadOnly
        {
            get { return _textBox != null && _textBox.ReadOnly; }
            set { if (_textBox != null) _textBox.ReadOnly = value; }
        }

        public bool WordWrap
        {
            get { return _textBox == null || _textBox.WordWrap; }
            set { if (_textBox != null) _textBox.WordWrap = value; }
        }

        public new event EventHandler TextChanged;

        public ModernTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            _textBox = new RichTextBox();
            _textBox.BorderStyle = BorderStyle.None;
            _textBox.Multiline = true;
            _textBox.WordWrap = true;
            _textBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            _textBox.HideSelection = false;
            _textBox.DetectUrls = false;
            _textBox.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point);
            _textBox.Enter += delegate { _isFocused = true; Invalidate(); };
            _textBox.Leave += delegate { _isFocused = false; Invalidate(); };
            _textBox.MouseEnter += delegate { _isHovered = true; Invalidate(); };
            _textBox.MouseLeave += delegate { _isHovered = false; Invalidate(); };
            _textBox.TextChanged += delegate
            {
                UpdatePlaceholderVisibility();
                EventHandler handler = TextChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            };

            _placeholderLabel = new Label();
            _placeholderLabel.AutoSize = false;
            _placeholderLabel.TextAlign = ContentAlignment.TopLeft;
            _placeholderLabel.BackColor = Color.Transparent;
            _placeholderLabel.Font = new Font("Microsoft YaHei", 11F, FontStyle.Regular, GraphicsUnit.Point);
            _placeholderLabel.Click += delegate { _textBox.Focus(); };

            Controls.Add(_textBox);
            Controls.Add(_placeholderLabel);

            BackColor = Color.White;
            Size = new Size(240, 120);
            UpdateLayout();
            UpdatePlaceholderVisibility();
        }

        public new void Focus()
        {
            if (_textBox != null) _textBox.Focus();
        }

        public void SelectAll()
        {
            if (_textBox != null) _textBox.SelectAll();
        }

        public void Clear()
        {
            if (_textBox != null) _textBox.Clear();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateLayout();
        }

        private void UpdateLayout()
        {
            const int padding = 10;
            Rectangle rect = new Rectangle(padding, padding,
                Math.Max(1, Width - padding * 2), Math.Max(1, Height - padding * 2));
            if (_textBox != null) _textBox.Bounds = rect;
            if (_placeholderLabel != null) _placeholderLabel.Bounds = rect;
        }

        private void UpdatePlaceholderVisibility()
        {
            if (_placeholderLabel == null) return;
            _placeholderLabel.Visible = string.IsNullOrEmpty(Text) && !string.IsNullOrEmpty(_placeholderText);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            ColorScheme c = ThemeManager.GetCurrentColors();
            Color outer = (Parent == null) ? BackColor : Parent.BackColor;
            g.Clear(outer);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = CreateRoundedRectanglePath(rect, _cornerRadius))
            using (SolidBrush brush = new SolidBrush(c.Surface))
            {
                g.FillPath(brush, path);
            }

            Color border = _borderColor.IsEmpty ? c.Border : _borderColor;
            if (_isFocused) border = _focusedBorderColor.IsEmpty ? c.Primary : _focusedBorderColor;
            else if (_isHovered) border = c.BorderStrong;

            using (GraphicsPath path = CreateRoundedRectanglePath(rect, _cornerRadius))
            using (Pen pen = new Pen(border, _isFocused ? 2 : 1))
            {
                g.DrawPath(pen, path);
            }

            if (_textBox != null)
            {
                _textBox.BackColor = c.Surface;
                _textBox.ForeColor = c.OnBackground;
            }
            if (_placeholderLabel != null)
            {
                _placeholderLabel.ForeColor = c.TextMuted;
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
