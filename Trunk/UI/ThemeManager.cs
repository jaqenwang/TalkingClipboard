using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace TalkingClipboard.UI
{
    /// <summary>
    /// 主题管理器：负责当前主题、配色方案、事件通知与设置持久化。
    /// 自绘控件（ModernButton / RoundedPanel / RichTextBox）不在此统一着色，
    /// 它们会在重绘时自行读取 GetCurrentColors()。
    /// </summary>
    public static class ThemeManager
    {
        public enum ThemeType
        {
            Light,
            Dark,
            Auto    // 跟随系统
        }

        private static ThemeType _currentTheme = ThemeType.Light;
        private static ColorScheme _currentColors = ColorScheme.CreateLightTheme();
        private static bool _followSystemTheme = false;

        public static event EventHandler ThemeChanged;

        static ThemeManager()
        {
            try
            {
                SystemEvents.UserPreferenceChanged += OnSystemPreferenceChanged;
            }
            catch
            {
                // 某些精简环境没有注册表通知权限，忽略即可
            }
        }

        /// <summary>当前生效主题（只会是 Light 或 Dark）</summary>
        public static ThemeType CurrentTheme
        {
            get { return _currentTheme; }
            set
            {
                ThemeType target = (value == ThemeType.Auto) ? DetectSystemThemeValue() : value;
                _followSystemTheme = (value == ThemeType.Auto);
                if (_currentTheme == target) return;

                _currentTheme = target;
                _currentColors = (target == ThemeType.Dark)
                    ? ColorScheme.CreateDarkTheme()
                    : ColorScheme.CreateLightTheme();
                OnThemeChanged();
            }
        }

        public static bool FollowSystemTheme
        {
            get { return _followSystemTheme; }
            set
            {
                if (_followSystemTheme == value) return;
                _followSystemTheme = value;
                if (value)
                {
                    ThemeType detected = DetectSystemThemeValue();
                    if (_currentTheme != detected)
                    {
                        _currentTheme = detected;
                        _currentColors = (detected == ThemeType.Dark)
                            ? ColorScheme.CreateDarkTheme()
                            : ColorScheme.CreateLightTheme();
                        OnThemeChanged();
                    }
                }
            }
        }

        public static ColorScheme GetCurrentColors()
        {
            return _currentColors;
        }

        /// <summary>递归为标准控件应用基础颜色，自绘控件只触发重绘</summary>
        public static void ApplyTheme(Control parent)
        {
            if (parent == null) return;
            ApplyThemeToControl(parent, _currentColors);
            foreach (Control child in parent.Controls)
            {
                ApplyTheme(child);
            }
        }

        private static void ApplyThemeToControl(Control control, ColorScheme c)
        {
            if (control is ModernButton || control is RoundedPanel)
            {
                control.Invalidate();
                return;
            }

            // 文本区由主窗体单独设定（背景与卡片同色、朗读高亮色需要保留）
            if (control is RichTextBox) return;

            if (control is Form)
            {
                control.BackColor = c.Background;
                control.ForeColor = c.OnBackground;
            }
            else if (control is Label)
            {
                control.ForeColor = c.OnBackground;
            }
            else if (control is CheckBox || control is RadioButton)
            {
                control.BackColor = Color.Transparent;
                control.ForeColor = c.OnBackground;
            }
            else if (control is TrackBar)
            {
                control.BackColor = c.Surface;
            }
            else if (control is ComboBox)
            {
                control.BackColor = c.Surface;
                control.ForeColor = c.OnBackground;
            }
            else if (control is Button)
            {
                control.BackColor = c.Surface;
                control.ForeColor = c.OnBackground;
            }
            // 普通 Panel（顶栏、提示条、分隔线、状态栏）由主窗体按语义单独设色
        }

        private static ThemeType DetectSystemThemeValue()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object value = (key == null) ? null : key.GetValue("AppsUseLightTheme");
                    if (value is int)
                    {
                        return ((int)value == 0) ? ThemeType.Dark : ThemeType.Light;
                    }
                }
            }
            catch
            {
                // 读取失败时回退到浅色
            }
            return ThemeType.Light;
        }

        private static void OnSystemPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (!_followSystemTheme) return;
            if (e.Category != UserPreferenceCategory.General) return;

            ThemeType detected = DetectSystemThemeValue();
            if (_currentTheme == detected) return;
            _currentTheme = detected;
            _currentColors = (detected == ThemeType.Dark)
                ? ColorScheme.CreateDarkTheme()
                : ColorScheme.CreateLightTheme();
            OnThemeChanged();
        }

        private static void OnThemeChanged()
        {
            EventHandler handler = ThemeChanged;
            if (handler != null) handler(null, EventArgs.Empty);
        }

        public static void SaveThemeSettings()
        {
            try
            {
                Properties.Settings.Default.Theme = _currentTheme.ToString();
                Properties.Settings.Default.FollowSystemTheme = _followSystemTheme;
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("保存主题设置失败: " + ex.Message);
            }
        }

        public static void LoadThemeSettings()
        {
            try
            {
                ThemeType theme;
                if (Enum.TryParse<ThemeType>(Properties.Settings.Default.Theme, out theme))
                {
                    _followSystemTheme = Properties.Settings.Default.FollowSystemTheme || theme == ThemeType.Auto;
                    ThemeType target = _followSystemTheme ? DetectSystemThemeValue() : theme;
                    _currentTheme = target;
                    _currentColors = (target == ThemeType.Dark)
                        ? ColorScheme.CreateDarkTheme()
                        : ColorScheme.CreateLightTheme();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("加载主题设置失败: " + ex.Message);
                _currentTheme = ThemeType.Light;
                _followSystemTheme = false;
                _currentColors = ColorScheme.CreateLightTheme();
            }
        }
    }
}
