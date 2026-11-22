using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using TalkingClipboard;
using TalkingClipboard.Services;

namespace WindowsFormsApplication2
{
    static class Program
    {
        /// <summary>
        /// 程序入口。
        ///
        /// 常驻托盘工具的标准启动顺序：
        ///   1. 视觉样式 / 全局异常兜底
        ///   2. 单实例检测（重复启动只唤起已有窗口）
        ///   3. 迁移上一版本的用户设置
        ///   4. 判断是否需要静默启动到托盘
        ///   5. 运行主窗体
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainException;

            // 重复启动时不创建第二个实例；已有窗口（哪怕已隐藏到托盘）会被唤起
            if (!SingleInstanceHelper.TryClaim()) return;

            UpgradeSettings();

            bool startMinimized =
                HasArgument(args, AutoStartHelper.StartupArgument) ||
                TalkingClipboard.Properties.Settings.Default.StartMinimized;

            try
            {
                Application.Run(new MainFrm(startMinimized));
            }
            finally
            {
                SingleInstanceHelper.Release();
            }
        }

        private static bool HasArgument(string[] args, string name)
        {
            if (args == null) return false;
            foreach (string arg in args)
            {
                if (string.Equals(arg, name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 程序集版本变化后，把上一版本 user.config 里的用户设置迁移过来。
        /// UpgradeRequired 默认 True，首次运行迁移一次并置为 False。
        /// </summary>
        private static void UpgradeSettings()
        {
            try
            {
                TalkingClipboard.Properties.Settings settings =
                    TalkingClipboard.Properties.Settings.Default;
                if (settings.UpgradeRequired)
                {
                    settings.Upgrade();
                    settings.UpgradeRequired = false;
                    settings.Save();
                }
            }
            catch
            {
                // 配置文件损坏或不可写时不应阻止程序启动，此时使用默认设置
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            LogException(e.Exception);
            try
            {
                MessageBox.Show(
                    "话匣子遇到了一个问题，但仍可继续使用。\n\n" +
                    (e.Exception == null ? "未知错误" : e.Exception.Message),
                    "话匣子", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch { }
        }

        private static void OnDomainException(object sender, UnhandledExceptionEventArgs e)
        {
            LogException(e.ExceptionObject as Exception);
        }

        /// <summary>把未处理异常写进本地日志，方便反馈问题时定位</summary>
        private static void LogException(Exception ex)
        {
            try
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TalkingClipboard");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "error.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine +
                    (ex == null ? "未知错误" : ex.ToString()) +
                    Environment.NewLine + Environment.NewLine);
            }
            catch { }
        }
    }
}
