using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using TalkingClipboard.Services;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 「关于」对话框：无边框圆角浮层、系统投影、随主题换肤。
    /// 用代码创建控件而不是 Designer，避免引入额外的 .resx 依赖。
    /// </summary>
    public class AboutDialog : Form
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

        public AboutDialog()
        {
            ColorScheme c = ThemeManager.GetCurrentColors();

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MaximizeBox = false;
            MinimizeBox = false;
            KeyPreview = true;
            ClientSize = new Size(424, 332);
            BackColor = c.Surface;
            ForeColor = c.OnBackground;
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);

            Panel accent = new Panel();
            accent.Location = new Point(0, 0);
            accent.Size = new Size(424, 4);
            accent.BackColor = c.Primary;
            Controls.Add(accent);

            ModernButton close = new ModernButton();
            close.Text = "×";
            close.Font = new Font("Microsoft YaHei", 13F, FontStyle.Regular, GraphicsUnit.Point);
            close.Style = ModernButton.ButtonStyle.Text;
            close.CornerRadius = 6;
            close.Location = new Point(380, 12);
            close.Size = new Size(28, 28);
            close.Click += delegate(object sender, EventArgs e) { Close(); };
            Controls.Add(close);

            PictureBox logo = new PictureBox();
            logo.Location = new Point(28, 28);
            logo.Size = new Size(56, 56);
            logo.SizeMode = PictureBoxSizeMode.StretchImage;
            logo.Image = AppIcon.CreateBitmap(56);
            Controls.Add(logo);

            Label title = new Label();
            title.AutoSize = true;
            title.Font = new Font("Microsoft YaHei", 18F, FontStyle.Bold, GraphicsUnit.Point);
            title.ForeColor = c.OnBackground;
            title.Location = new Point(102, 30);
            title.Text = "话匣子";
            Controls.Add(title);

            Label version = new Label();
            version.AutoSize = true;
            version.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);
            version.ForeColor = c.TextMuted;
            version.Location = new Point(103, 64);
            version.Text = "TalkingClipboard  ·  v" + GetVersion();
            Controls.Add(version);

            Label desc = new Label();
            desc.AutoSize = true;
            desc.Font = new Font("Microsoft YaHei", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            desc.ForeColor = c.OnBackground;
            desc.Location = new Point(28, 100);
            desc.Text = "剪贴板文本朗读工具 · 复制不朗读，想听再开口";
            Controls.Add(desc);

            Controls.Add(MakeSeparator(28, 132, 368, c));

            Label keysTitle = new Label();
            keysTitle.AutoSize = true;
            keysTitle.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point);
            keysTitle.ForeColor = c.Primary;
            keysTitle.Location = new Point(28, 144);
            keysTitle.Text = "快捷键";
            Controls.Add(keysTitle);

            Label keys = new Label();
            keys.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point);
            keys.ForeColor = c.OnBackground;
            keys.Location = new Point(28, 170);
            keys.Size = new Size(124, 108);
            keys.Text = "Ctrl+C\nCtrl+Alt+C\nCtrl+Enter\nEsc\nF1";
            Controls.Add(keys);

            Label keysDesc = new Label();
            keysDesc.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);
            keysDesc.ForeColor = c.TextMuted;
            keysDesc.Location = new Point(152, 170);
            keysDesc.Size = new Size(244, 108);
            keysDesc.Text = "同步文本到文本区\n朗读（全局，窗口隐藏时也可用）\n朗读（窗口内）\n停止朗读 / 收起菜单\n打开关于窗口";
            Controls.Add(keysDesc);

            Controls.Add(MakeSeparator(28, 284, 368, c));

            Label tech = new Label();
            tech.AutoSize = true;
            tech.Font = new Font("Microsoft YaHei", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            tech.ForeColor = c.TextMuted;
            tech.Location = new Point(28, 296);
            tech.Text = "基于 .NET Framework 4.5 · System.Speech";
            Controls.Add(tech);

            ModernButton ok = new ModernButton();
            ok.Text = "确定";
            ok.Style = ModernButton.ButtonStyle.Primary;
            ok.CornerRadius = 8;
            ok.Location = new Point(328, 290);
            ok.Size = new Size(68, 30);
            ok.Click += delegate(object sender, EventArgs e) { Close(); };
            Controls.Add(ok);

            using (GraphicsPath path = CreateRoundedRectanglePath(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 14))
            {
                Region = new Region(path);
            }

            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) Close();
            };
            Deactivate += delegate(object sender, EventArgs e) { Close(); };
        }

        private static string GetVersion()
        {
            try
            {
                Version v = Assembly.GetExecutingAssembly().GetName().Version;
                return v == null ? "1.0.0.0" : v.ToString();
            }
            catch { return "1.0.0.0"; }
        }

        private static Panel MakeSeparator(int x, int y, int width, ColorScheme c)
        {
            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(width, 1);
            panel.BackColor = c.Border;
            return panel;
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
