using System.Drawing;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 应用程序配色方案。所有界面颜色集中在此定义，浅色 / 深色主题各一套，
    /// 控件在绘制时通过 ThemeManager.GetCurrentColors() 读取，从而实现即时换肤。
    /// </summary>
    public struct ColorScheme
    {
        /// <summary>主强调色（按钮、链接、播放状态）</summary>
        public Color Primary { get; set; }

        /// <summary>主强调色的悬停 / 按下态</summary>
        public Color PrimaryHover { get; set; }

        /// <summary>主强调色的浅底色（提示条、选中项、幽灵按钮悬停）</summary>
        public Color PrimarySoft { get; set; }

        /// <summary>次要强调色</summary>
        public Color Secondary { get; set; }

        /// <summary>窗体背景色</summary>
        public Color Background { get; set; }

        /// <summary>卡片 / 面板表面色</summary>
        public Color Surface { get; set; }

        /// <summary>次级表面色（文本编辑区背景）</summary>
        public Color SurfaceAlt { get; set; }

        /// <summary>主强调色之上的文字颜色</summary>
        public Color OnPrimary { get; set; }

        /// <summary>主要文字颜色</summary>
        public Color OnBackground { get; set; }

        /// <summary>次要 / 说明文字颜色</summary>
        public Color TextMuted { get; set; }

        public Color Success { get; set; }
        public Color Warning { get; set; }
        public Color Error { get; set; }

        /// <summary>常规边框色</summary>
        public Color Border { get; set; }

        /// <summary>强调边框色（次要按钮）</summary>
        public Color BorderStrong { get; set; }

        public Color Disabled { get; set; }
        public Color Hover { get; set; }

        /// <summary>朗读进度高亮色</summary>
        public Color Highlight { get; set; }

        /// <summary>阴影色（带 alpha）</summary>
        public Color Shadow { get; set; }

        /// <summary>浅色主题：淡蓝灰背景 + 白色卡片 + 靛蓝强调色</summary>
        public static ColorScheme CreateLightTheme()
        {
            return new ColorScheme
            {
                Primary      = Color.FromArgb(79, 107, 237),   // #4F6BED
                PrimaryHover = Color.FromArgb(61, 88, 216),    // #3D58D8
                PrimarySoft  = Color.FromArgb(233, 238, 255),  // #E9EEFF
                Secondary    = Color.FromArgb(240, 160, 32),
                Background   = Color.FromArgb(244, 246, 251),  // #F4F6FB
                Surface      = Color.FromArgb(255, 255, 255),
                SurfaceAlt   = Color.FromArgb(250, 251, 254),
                OnPrimary    = Color.FromArgb(255, 255, 255),
                OnBackground = Color.FromArgb(31, 36, 48),
                TextMuted    = Color.FromArgb(122, 132, 153),
                Success      = Color.FromArgb(38, 174, 111),
                Warning      = Color.FromArgb(224, 146, 20),
                Error        = Color.FromArgb(224, 72, 78),
                Border       = Color.FromArgb(227, 232, 240),
                BorderStrong = Color.FromArgb(201, 210, 227),
                Disabled     = Color.FromArgb(158, 158, 158),
                Hover        = Color.FromArgb(242, 245, 252),
                Highlight    = Color.FromArgb(255, 226, 148),
                Shadow       = Color.FromArgb(28, 31, 46, 71)
            };
        }

        /// <summary>深色主题：深蓝灰背景 + 抬升的卡片表面 + 柔和亮蓝强调色</summary>
        public static ColorScheme CreateDarkTheme()
        {
            return new ColorScheme
            {
                Primary      = Color.FromArgb(124, 140, 255),  // #7C8CFF
                PrimaryHover = Color.FromArgb(150, 163, 255),
                PrimarySoft  = Color.FromArgb(43, 51, 82),
                Secondary    = Color.FromArgb(240, 160, 32),
                Background   = Color.FromArgb(19, 23, 32),
                Surface      = Color.FromArgb(29, 34, 48),
                SurfaceAlt   = Color.FromArgb(35, 41, 57),
                OnPrimary    = Color.FromArgb(20, 24, 36),
                OnBackground = Color.FromArgb(236, 240, 248),
                TextMuted    = Color.FromArgb(144, 153, 173),
                Success      = Color.FromArgb(63, 195, 133),
                Warning      = Color.FromArgb(240, 176, 60),
                Error        = Color.FromArgb(240, 106, 110),
                Border       = Color.FromArgb(46, 54, 72),
                BorderStrong = Color.FromArgb(66, 76, 98),
                Disabled     = Color.FromArgb(97, 97, 97),
                Hover        = Color.FromArgb(43, 50, 68),
                Highlight    = Color.FromArgb(112, 92, 38),
                Shadow       = Color.FromArgb(60, 0, 0, 0)
            };
        }
    }
}
