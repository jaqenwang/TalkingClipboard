using System;
using System.Drawing;
using System.Windows.Forms;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 轻量自检：只做纯内存断言，不读写用户设置、不抛出异常、不在启动时自动运行。
    /// 供开发调试时手动调用 RunAllTests()，结果输出到调试窗口。
    /// </summary>
    public static class ThemeManagerTests
    {
        public static void RunAllTests()
        {
            Safe("配色方案", TestColorSchemeCreation);
            Safe("主题切换", TestThemeChanging);
            Safe("主题应用", TestThemeApplication);
            Safe("ModernButton", TestModernButton);
            Safe("ModernTextBox", TestModernTextBox);
            System.Diagnostics.Debug.WriteLine("UI 自检完成");
        }

        private static void Safe(string name, Action test)
        {
            try
            {
                test();
                System.Diagnostics.Debug.WriteLine("[通过] " + name);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[失败] " + name + ": " + ex.Message);
            }
        }

        private static void TestColorSchemeCreation()
        {
            ColorScheme light = ColorScheme.CreateLightTheme();
            ColorScheme dark = ColorScheme.CreateDarkTheme();
            if (light.Background.GetBrightness() <= dark.Background.GetBrightness())
                throw new Exception("浅色主题背景应比深色更亮");
        }

        private static void TestThemeChanging()
        {
            ThemeManager.ThemeType original = ThemeManager.CurrentTheme;
            ThemeManager.CurrentTheme = ThemeManager.ThemeType.Dark;
            if (ThemeManager.CurrentTheme != ThemeManager.ThemeType.Dark)
                throw new Exception("主题切换失败");
            ThemeManager.CurrentTheme = original;
        }

        private static void TestThemeApplication()
        {
            using (Form form = new Form())
            using (Label label = new Label())
            {
                form.Controls.Add(label);
                ThemeManager.ApplyTheme(form);
            }
        }

        public static void TestModernButton()
        {
            using (ModernButton button = new ModernButton())
            {
                button.Text = "测试";
                button.Style = ModernButton.ButtonStyle.Secondary;
                button.CornerRadius = 8;
                button.CustomBackColor = Color.Red;
                button.CustomForeColor = Color.White;
                if (button.CornerRadius != 8 || button.CustomBackColor != Color.Red)
                    throw new Exception("ModernButton 属性设置失败");
            }
        }

        public static void TestModernTextBox()
        {
            using (ModernTextBox box = new ModernTextBox())
            {
                box.Text = "测试文本";
                box.PlaceholderText = "请输入文本";
                box.CornerRadius = 6;
                box.Multiline = true;
                box.ReadOnly = true;
                box.BorderColor = Color.Blue;
                box.FocusedBorderColor = Color.Green;
                if (box.Text != "测试文本" || box.CornerRadius != 6)
                    throw new Exception("ModernTextBox 属性设置失败");
                box.Clear();
                if (!string.IsNullOrEmpty(box.Text))
                    throw new Exception("ModernTextBox 清空失败");
            }
        }
    }
}
