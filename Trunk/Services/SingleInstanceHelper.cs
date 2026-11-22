using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace TalkingClipboard.Services
{
    /// <summary>
    /// 单实例保护 + 唤起已有实例。
    ///
    /// 常驻托盘的程序必须避免重复启动：第二次运行不应开第二个窗口，
    /// 而应把已经在后台（可能已隐藏）的主窗口找出来并激活。
    ///
    /// 这里不用 HWND_BROADCAST —— 广播只投递给「可见」的顶层窗口，
    /// 窗口躲进托盘时收不到。改为按进程 ID 枚举顶层窗口，精确 PostMessage，
    /// 隐藏窗口同样能收到自定义消息。
    /// </summary>
    public static class SingleInstanceHelper
    {
        private const string MutexName = @"Local\TalkingClipboard.SingleInstance.6B7A9C21";
        private const string MessageName = "TalkingClipboard.Activate.6B7A9C21";
        private const string WindowTitle = "话匣子";

        private static Mutex _mutex;
        private static uint _activateMessage;

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

        /// <summary>主窗体在 WndProc 中比对这个消息ID</summary>
        public static uint ActivateMessage
        {
            get
            {
                if (_activateMessage == 0)
                {
                    try { _activateMessage = RegisterWindowMessage(MessageName); }
                    catch { _activateMessage = 0; }
                }
                return _activateMessage;
            }
        }

        /// <summary>返回 true 表示当前进程拿到了实例所有权，可以继续启动</summary>
        public static bool TryClaim()
        {
            try
            {
                bool createdNew;
                _mutex = new Mutex(true, MutexName, out createdNew);
                if (!createdNew)
                {
                    try { _mutex.Dispose(); } catch { }
                    _mutex = null;
                    NotifyExistingInstance();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                // Mutex 不可用时宁可允许启动，也不要让程序完全打不开
                Debug.WriteLine("单实例检测失败: " + ex.Message);
                return true;
            }
        }

        public static void Release()
        {
            try
            {
                if (_mutex != null)
                {
                    try { _mutex.ReleaseMutex(); } catch { }
                    _mutex.Dispose();
                    _mutex = null;
                }
            }
            catch { }
        }

        private static void NotifyExistingInstance()
        {
            uint msg = ActivateMessage;
            if (msg == 0) return;

            try
            {
                int selfPid = Process.GetCurrentProcess().Id;
                Process[] processes = Process.GetProcessesByName("TalkingClipboard");

                foreach (Process process in processes)
                {
                    if (process.Id == selfPid) continue;
                    uint targetPid = (uint)process.Id;

                    EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
                    {
                        uint pid;
                        GetWindowThreadProcessId(hWnd, out pid);
                        if (pid != targetPid) return true;

                        StringBuilder sb = new StringBuilder(256);
                        GetWindowText(hWnd, sb, sb.Capacity);
                        if (sb.ToString() != WindowTitle) return true;

                        PostMessage(hWnd, msg, IntPtr.Zero, IntPtr.Zero);
                        return false;   // 已找到目标窗口，停止枚举
                    }, IntPtr.Zero);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("唤起已有实例失败: " + ex.Message);
            }
        }
    }
}
