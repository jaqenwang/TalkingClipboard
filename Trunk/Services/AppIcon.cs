using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using TalkingClipboard.UI;

namespace TalkingClipboard.Services
{
    /// <summary>
    /// 用代码绘制与顶栏 Logo 一致的品牌图标，供窗体 / 托盘 / 关于框使用。
    /// 这样不需要额外的 .ico 资源文件，深浅主题下都能保持同一套视觉语言。
    /// </summary>
    public static class AppIcon
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        /// <summary>绘制任意尺寸的位图（关于框用大图）</summary>
        public static Bitmap CreateBitmap(int size)
        {
            if (size < 16) size = 16;
            Bitmap bmp = new Bitmap(size, size);
            ColorScheme c = ThemeManager.GetCurrentColors();

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                Rectangle rect = new Rectangle(0, 0, size - 1, size - 1);
                using (GraphicsPath path = CreateRoundedRectanglePath(rect, Math.Max(4, size / 5)))
                using (SolidBrush brush = new SolidBrush(c.Primary))
                {
                    g.FillPath(brush, path);
                }

                using (Font font = new Font("Microsoft YaHei", size * 0.54f,
                    FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush brush = new SolidBrush(Color.White))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("朗", font, brush,
                        new RectangleF(0, 0, size, size), sf);
                }
            }
            return bmp;
        }

        /// <summary>生成 32×32 的托盘 / 窗体图标</summary>
        public static Icon CreateIcon()
        {
            try
            {
                using (Bitmap bmp = CreateBitmap(32))
                {
                    IntPtr handle = bmp.GetHicon();
                    if (handle == IntPtr.Zero) return SystemIcons.Application;
                    try
                    {
                        // FromHandle 不拥有句柄，先 Clone 出独立副本再销毁原生句柄
                        using (Icon temp = Icon.FromHandle(handle))
                        {
                            return (Icon)temp.Clone();
                        }
                    }
                    finally
                    {
                        DestroyIcon(handle);
                    }
                }
            }
            catch
            {
                return SystemIcons.Application;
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
