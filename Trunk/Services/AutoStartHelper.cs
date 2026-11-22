using System;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.Win32;

namespace TalkingClipboard.Services
{
    /// <summary>
    /// 「开机自动运行」管理。
    ///
    /// 使用 HKCU\Software\Microsoft\Windows\CurrentVersion\Run：
    ///   · 只影响当前用户，不需要管理员权限，也不需要安装程序
    ///   · 启动时带 --minimized，避免每次登录都弹出主窗口打扰用户
    ///   · 程序移动位置后旧路径会被识别出来，重新勾选即可刷新
    /// </summary>
    public static class AutoStartHelper
    {
        public const string StartupArgument = "--minimized";

        private const string RunKeyPath =
            @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "TalkingClipboard";

        /// <summary>写入 Run 项的命令行（路径带引号，兼容含空格的目录）</summary>
        public static string Command
        {
            get { return "\"" + Application.ExecutablePath + "\" " + StartupArgument; }
        }

        /// <summary>当前用户启动项里是否已经登记</summary>
        public static bool IsEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    return key != null && key.GetValue(ValueName, null) != null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("读取开机启动项失败: " + ex.Message);
                return false;
            }
        }

        /// <summary>登记或移除启动项；返回是否成功（失败通常是组策略或权限限制）</summary>
        public static bool SetEnabled(bool enabled)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (key == null) return false;
                    if (enabled)
                        key.SetValue(ValueName, Command, RegistryValueKind.String);
                    else
                        key.DeleteValue(ValueName, false);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("写入开机启动项失败: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 启动项指向的路径是否仍为当前程序。
        /// 程序被移动到别的目录后，勾选项虽在却指向旧 exe，界面会给出提示。
        /// </summary>
        public static bool PointsToCurrentExecutable()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (key == null) return false;
                    string command = key.GetValue(ValueName, null) as string;
                    if (string.IsNullOrEmpty(command)) return false;
                    return command.IndexOf(Application.ExecutablePath,
                        StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            catch { return false; }
        }
    }
}
