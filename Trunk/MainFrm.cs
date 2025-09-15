using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Forms;

namespace TalkingClipboard
{
    /// <summary>
    /// Source code for the TalkingClipboard article.
    /// Author: Ravi Bhavnani, ravib@ravib.com
    /// License: CodeProject Open License
    /// </summary>
    /// 
    using System;
    using System.Diagnostics;
    using System.Runtime.InteropServices;
    using System.Threading;

    public static class NativeInput
    {
        // 常量定义
        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_SCANCODE = 0x0008;
        private const uint KEYEVENTF_EXTENDEDKEY = 0x0001; // 扩展键标志（如右Ctrl）
        private const uint MAPVK_VK_TO_VSC = 0x00;
        private const uint MAPVK_VK_TO_VSC_EX = 0x04; // 扩展扫描码获取（兼容更多键盘）

        private const ushort VK_CONTROL = 0x11;
        private const ushort VK_C = 0x43;

        // 导入Win32 API
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern IntPtr GetKeyboardLayout(uint idThread);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKeyEx(uint uCode, uint uMapType, IntPtr dwhkl);


        // 修正结构体定义（确保内存布局准确）
        [StructLayout(LayoutKind.Sequential)] // 强制1字节对齐，避免大小计算错误
        private struct INPUT
        {
            public uint type;
            public InputUnion u;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)]
            public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;       // 虚拟键码（使用扫描码时必须为0）
            public ushort wScan;     // 扫描码（必须有效，非0）
            public uint dwFlags;     // 标志位（不可冲突）
            public uint time;        // 时间戳（0表示系统自动分配）
            public IntPtr dwExtraInfo; // 额外信息（必须为IntPtr.Zero）
        }

        /// <summary>
        /// 模拟Ctrl+C复制（修复错误码87参数问题）
        /// </summary>
        public static bool SimulateCtrlC(IntPtr? targetWindow = null)
        {
            // 1. 确保目标窗口激活
            IntPtr hWnd = targetWindow ?? GetForegroundWindow();
            if (hWnd == IntPtr.Zero)
            {
                Trace.WriteLine("错误：无有效窗口句柄");
                return false;
            }
            SetForegroundWindow(hWnd);
            Thread.Sleep(100); // 等待窗口激活

            // 2. 获取当前键盘布局（解决不同语言键盘的扫描码问题）
            IntPtr keyboardLayout = GetKeyboardLayout(0); // 0表示当前线程的键盘布局

            // 3. 修复扫描码获取（使用扩展方法，确保非0）
            uint ctrlScan = GetValidScanCode(VK_CONTROL, keyboardLayout);
            uint cScan = GetValidScanCode(VK_C, keyboardLayout);

            if (ctrlScan == 0 || cScan == 0)
            {
                Trace.WriteLine("错误：扫描码无效（为0），无法模拟输入");
                return false;
            }
            Trace.WriteLine($"扫描码验证：Ctrl={ctrlScan:X2}, C={cScan:X2}"); // 调试用

            // 4. 定义输入序列（严格控制参数有效性）
            INPUT[] inputs = new INPUT[4];

            // 按下Ctrl（根据扫描码判断是否需要扩展标志）
            inputs[0] = CreateKeyInput((ushort)ctrlScan, isExtended: ctrlScan == 0x11D); // 右Ctrl的扫描码通常是0x11D

            // 按下C
            inputs[1] = CreateKeyInput((ushort)cScan, isExtended: false);

            // 释放C
            inputs[2] = CreateKeyInput((ushort)cScan, isExtended: false, isKeyUp: true);

            // 释放Ctrl
            inputs[3] = CreateKeyInput((ushort)ctrlScan, isExtended: ctrlScan == 0x11D, isKeyUp: true);

            // 5. 验证输入结构体大小（关键！错误码87的常见原因）
            int inputSize = Marshal.SizeOf(typeof(INPUT));
            Trace.WriteLine($"INPUT结构体大小：{inputSize} 字节（预期28字节）");
            if (inputSize != 32) // 32位系统通常是28字节，64位需确认
            {
                Trace.WriteLine($"警告：结构体大小异常，可能导致参数错误");
            }

            // 6. 发送输入
            uint result = SendInput((uint)inputs.Length, inputs, inputSize);
            if (result != inputs.Length)
            {
                int errorCode = Marshal.GetLastWin32Error();
                Trace.WriteLine($"模拟失败，错误码：{errorCode}（{GetErrorMessage(errorCode)}）");
                return false;
            }

            Thread.Sleep(50);
            Trace.WriteLine("Ctrl+C 模拟成功");
            return true;

        }

        /// <summary>
        /// 获取有效扫描码（确保非0，兼容不同键盘布局）
        /// </summary>
        private static uint GetValidScanCode(ushort vkCode, IntPtr keyboardLayout)
        {
            // 优先使用扩展方法获取扫描码
            uint scanCode = MapVirtualKeyEx(vkCode, MAPVK_VK_TO_VSC_EX, keyboardLayout);
            if (scanCode != 0) return scanCode;

            //  fallback到普通方法
            scanCode = MapVirtualKeyEx(vkCode, MAPVK_VK_TO_VSC, keyboardLayout);
            return scanCode;
        }

        /// <summary>
        /// 创建键盘输入结构体（确保参数正确）
        /// </summary>
        private static INPUT CreateKeyInput(ushort scanCode, bool isExtended, bool isKeyUp = false)
        {
            uint flags = KEYEVENTF_SCANCODE; // 必须使用扫描码标志
            if (isExtended) flags |= KEYEVENTF_EXTENDEDKEY; // 仅扩展键需要
            if (isKeyUp) flags |= KEYEVENTF_KEYUP; // 释放时添加

            return new INPUT
            {
                type = INPUT_KEYBOARD,
                u = new InputUnion
                {
                    ki = new KEYBDINPUT
                    {
                        wVk = 0, // 使用扫描码时，虚拟键必须为0（关键！）
                        wScan = scanCode,
                        dwFlags = flags,
                        time = 0,
                        dwExtraInfo = IntPtr.Zero // 必须为0
                    }
                }
            };
        }

        /// <summary>
        /// 将Win32错误码转换为描述信息
        /// </summary>
        private static string GetErrorMessage(int errorCode)
        {
            return errorCode.ToString(); 
            //switch
            //{
            //    5 => "访问被拒绝（可能需要管理员权限）",
            //    87 => "参数错误（扫描码或标志无效）",
            //    1400 => "无效的窗口句柄",
            //    1460 => "操作超时",
            //    _ => "未知错误"
            //};
        }

        /// <summary>
        /// 从剪贴板获取文本（配合Ctrl+C使用）
        /// </summary>
        public static string GetTextFromClipboard()
        {
            try
            {
                // 确保剪贴板操作在STA线程中执行
                if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
                {
                    string result = null;
                    Thread staThread = new Thread(() => result = System.Windows.Forms.Clipboard.GetText());
                    staThread.SetApartmentState(ApartmentState.STA);
                    staThread.Start();
                    staThread.Join();
                    return result;
                }
                else
                {
                    return System.Windows.Forms.Clipboard.GetText();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"从剪贴板读取失败: {ex.Message}");
                return null;
            }
        }
    }


    public partial class MainFrm : Form
    {
        #region Win32 integration

        const int WM_DRAWCLIPBOARD = 0x0308;

        const int WM_CHANGECBCHAIN = 0x030D;

        [DllImport("user32.dll")]
        static extern IntPtr SetClipboardViewer(IntPtr hWndNewViewer);

        [DllImport("user32.dll")]
        static extern bool ChangeClipboardChain(IntPtr hWndRemove, IntPtr hWndNewNext);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, IntPtr lParam);

        // Global hotkey support
        const int WM_HOTKEY = 0x0312;
        const uint MOD_ALT = 0x0001;
        const uint MOD_CONTROL = 0x0002;

        [DllImport("user32.dll")]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // SendInput API for simulating keyboard input
        [DllImport("user32.dll")]
        static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [StructLayout(LayoutKind.Sequential)]
        struct INPUT
        {
            public uint type;
            public INPUTUNION union;
        }

        [StructLayout(LayoutKind.Explicit)]
        struct INPUTUNION
        {
            [FieldOffset(0)]
            public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        const uint INPUT_KEYBOARD = 1;
        const uint KEYEVENTF_KEYUP = 0x0002;
        const ushort VK_CONTROL = 0x11;
        const ushort VK_C = 0x43;

        #endregion

        #region Constructor

        /// <summary>
        /// Default constructor.
        /// </summary>
        public MainFrm()
        {
           
            InitializeComponent();
            this.Disposed += MainFrm_Disposed;
            // Load list of available voices
            _voices = _synth.GetInstalledVoices();

            foreach (InstalledVoice voice in _voices)
                _comboVoices.Items.Add(voice.VoiceInfo.Name);

            var voiceSelect = _voices.FirstOrDefault(p => p.VoiceInfo.Name.Contains("Huihui"));
            
            //voiceSelect = _voices.FirstOrDefault(p => p.VoiceInfo.Name == Properties.Settings.Default.Voice);

            if (voiceSelect != null)
            {
                _comboVoices.SelectedItem = voiceSelect.VoiceInfo.Name;
            }
            else if (_comboVoices.Items.Count > 0)
                _comboVoices.SelectedIndex = 0;

            // Keep window topmost
            this.TopMost = true;

            
        }

        void MainFrm_Disposed(object sender, EventArgs e)
        {
            this.Stop();
            Properties.Settings.Default.Save();
        }

        #endregion

        private DateTime _lastHotkeyTime = DateTime.MinValue;
        private const int _debounceMs = 500;

        #region Overrides
        [Flags]
        enum StateEnum
        {
            None=0,
            Dot=1,
            Is0D=2,
            Is0A=4,
            CR=6,
            Enter=7,
        }
        /// <summary>
        /// Main window procedure.
        /// </summary>
        protected override void WndProc
          (ref Message m)
        {
            base.WndProc(ref m);

            switch (m.Msg)
            {
                case WM_DRAWCLIPBOARD:
                    // Ignore automatic clipboard change trigger; now we only react to global hotkey
                    break;

                case WM_CHANGECBCHAIN:
                    // The chain of clipboard listeners has changed.
                    Trace.WriteLine("WM_CHANGECBCHAIN handled");
                    if (_chainedWnd != IntPtr.Zero)
                    {
                        if (m.WParam == _chainedWnd)
                            _chainedWnd = m.LParam;
                        else
                            SendMessage(_chainedWnd, m.Msg, m.WParam, m.LParam);
                    }
                    break;

                case WM_HOTKEY:
                    if (m.WParam.ToInt32() == 1)
                    {
                        // On Ctrl+Alt+C, first copy selected text, then read clipboard text and speak
                        try
                        {
                            if ((DateTime.Now - _lastHotkeyTime).TotalMilliseconds < _debounceMs)
                                return;
                            _lastHotkeyTime = DateTime.Now;

                            OnHotkeyTriggered();

                            // Then read the clipboard content and speak it
                            IDataObject dataObj = Clipboard.GetDataObject();
                            string clipboardText = null;
                            if (dataObj != null)
                            {
                                if (dataObj.GetDataPresent(DataFormats.UnicodeText))
                                {
                                    clipboardText = dataObj.GetData(DataFormats.UnicodeText) as string;
                                }
                                else if (dataObj.GetDataPresent(DataFormats.Text))
                                {
                                    clipboardText = dataObj.GetData(DataFormats.Text) as string;
                                }
                            }
                            if (!string.IsNullOrEmpty(clipboardText))
                            {
                                SpeakText(clipboardText);
                                Console.WriteLine(clipboardText);
                            }
                        }
                        catch { }
                    }
                    else if (m.WParam.ToInt32() == 2)
                    {
                        // On Ctrl+Alt+Q, trigger stop button
                        try
                        {
                            _btnStop.PerformClick();
                        }
                        catch { }
                    }
                    break;
            }
        }

        private void SpeakText(string clipboardText)
        {
            bool isChinese = false;

            foreach (char c in clipboardText)
            {
                if (c >= 0x4e00)
                {
                    isChinese = true;
                    break;
                }

            }

            VoiceSelect(isChinese);

            if (_synth.Voice.Culture.ToString() == "en-US")
            {
                string text = Regex.Replace(clipboardText, @"\b\r\n", " ");
                richText.Text = Regex.Replace(text, "\r\n", "\r\n    ");
            }
            else
                richText.Text = clipboardText;



            if (_synth.State == SynthesizerState.Speaking)
                _synth.SpeakAsyncCancelAll();
            _btnSpeak.PerformClick();
        }

        private void VoiceSelect(bool isChinese)
        {
            string culture = isChinese ? "zh-CN" : "en-US";
            var voiceSelect = _voices.Where(p => p.VoiceInfo.Culture.ToString() == culture).LastOrDefault();//.FirstOrDefault(p => p.VoiceInfo.Name == Properties.Settings.Default.Voice);

            if (voiceSelect != null)
            {
                _comboVoices.Invoke(new Action(()=>
                    {
                        _comboVoices.SelectedItem = voiceSelect.VoiceInfo.Name;
                        SetVoice(voiceSelect.VoiceInfo.Name);
                    }));

            }
        }
        private async void OnHotkeyTriggered()
        {
            // 1. 快速模拟 Ctrl+C（不阻塞！）
            NativeInput.SimulateCtrlC();
            Thread.Sleep(50);
            // 2. 异步等待剪贴板内容（带超时）
            string text = await WaitForClipboardTextAsync(timeoutMs: 600);
            Thread.Sleep(50);
            // 3. 回到 UI 线程处理
            if (!string.IsNullOrEmpty(text))
            {
                this.Invoke((MethodInvoker)delegate {
                    SpeakText(text);
                });
            }
        }

        private async Task<string> WaitForClipboardTextAsync(int timeoutMs)
        {
            return await Task.Run(() =>
            {
                Thread.Sleep(30); // 给系统一点反应时间

                var watch = System.Diagnostics.Stopwatch.StartNew();
                while (watch.ElapsedMilliseconds < timeoutMs)
                {
                    try
                    {
                        if (Clipboard.ContainsText())
                        {
                            string text = Clipboard.GetText();
                            if (!string.IsNullOrWhiteSpace(text))
                                return text;
                        }
                    }
                    catch { }

                    Thread.Sleep(20); // 小步轮询
                }

                return null;
            });
        }

        private void CopySelectedText()
        {
            try
            {
                INPUT[] inputs = new INPUT[4];

                // Ctrl down
                inputs[0].type = INPUT_KEYBOARD;
                inputs[0].union.ki.wVk = VK_CONTROL;
                inputs[0].union.ki.dwFlags = 0;

                // C down
                inputs[1].type = INPUT_KEYBOARD;
                inputs[1].union.ki.wVk = VK_C;
                inputs[1].union.ki.dwFlags = 0;

                // C up
                inputs[2].type = INPUT_KEYBOARD;
                inputs[2].union.ki.wVk = VK_C;
                inputs[2].union.ki.dwFlags = KEYEVENTF_KEYUP;

                // Ctrl up
                inputs[3].type = INPUT_KEYBOARD;
                inputs[3].union.ki.wVk = VK_CONTROL;
                inputs[3].union.ki.dwFlags = KEYEVENTF_KEYUP;

                int size = Marshal.SizeOf(typeof(INPUT));
                uint result = SendInput(4, inputs, size);
                if (result != 4)
                {
                    // 发送失败
                    System.Diagnostics.Debug.WriteLine($"SendInput failed: {result}");
                }

                // 使用更智能的等待（可选）
                WaitForClipboardUpdate(); // 见下方
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Copy failed: " + ex.Message);
            }
        }

        // 等待剪贴板更新
        private void WaitForClipboardUpdate()
        {
            var current = Clipboard.ContainsText() ? Clipboard.GetText() : null;
            DateTime start = DateTime.Now;
            while (DateTime.Now.Subtract(start).TotalMilliseconds < 500)
            {
                try
                {
                    if (Clipboard.ContainsText())
                    {
                        string newText = Clipboard.GetText();
                        if (newText != current)
                            break;
                    }
                }
                catch { }
                Application.DoEvents(); // 防止 UI 冻结（WinForm）
                System.Threading.Thread.Sleep(10);
            }
        }

        #endregion

        #region Form events

        /// <summary>
        /// The form has loaded.
        /// </summary>
        private void MainFrm_Load
          (object sender,
           EventArgs e)
        {
            // Optional: stop auto clipboard listening by default (commented out)
            //_chainedWnd = SetClipboardViewer(this.Handle);

            // Register global hotkey Ctrl+Alt+C (id = 1)
            RegisterHotKey(this.Handle, 1, MOD_CONTROL | MOD_ALT, (uint)Keys.C);
            // Register global hotkey Ctrl+Alt+Q (id = 2)
            RegisterHotKey(this.Handle, 2, MOD_CONTROL | MOD_ALT, (uint)Keys.Q);
            _loaded = true;
        }

        /// <summary>
        /// The form is closing.
        /// </summary>
        private void MainFrm_FormClosing
          (object sender,
           FormClosingEventArgs e)
        {
            // Stop listening to clipboard changes if previously registered
            if (_chainedWnd != IntPtr.Zero)
            {
                ChangeClipboardChain(this.Handle, _chainedWnd);
                _chainedWnd = IntPtr.Zero;
            }

            // Unregister global hotkeys
            UnregisterHotKey(this.Handle, 1);
            UnregisterHotKey(this.Handle, 2);
        }

        #endregion

        #region Control events

        /// <summary>
        /// A new voice has been selected.
        /// </summary>
        private void _comboVoices_SelectionChangeCommitted
          (object sender,
           EventArgs e)
        {
            string voiceName = _comboVoices.SelectedItem as string;
            SetVoice(voiceName);
        }

        private void SetVoice(string voiceName)
        {
            _synth.SelectVoice(voiceName);

            Properties.Settings.Default.Voice = voiceName;
        }

        /// <summary>
        /// A new voice speed has been selected.
        /// </summary>
        private void _knobRate_ValueChanged
          (object sender,
           EventArgs e)
        {
            int rate = 2 * (_knobRate.Value - 5);
            _synth.Rate = rate;
            _lblSpeed.Text = string.Format("Speed ({0}):", rate.ToString());
        }

        /// <summary>
        /// Start speaking.
        /// </summary>
        private void _btnSpeak_Click
          (object sender,
           EventArgs e)
        {
            _btnStop.PerformClick();
           
            _synth.BookmarkReached += _synth_BookmarkReached;
            _synth.PhonemeReached += _synth_PhonemeReached;
            _synth.SpeakProgress += _synth_SpeakProgress;
            _synth.SpeakStarted += _synth_SpeakStarted;
            _synth.VisemeReached += _synth_VisemeReached;
            _synth.SpeakCompleted += _synth_SpeakCompleted;
            _synth.SpeakAsync(richText.Text);// _editText.Text);
          
        }

        void _synth_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
           
        }

        void _synth_VisemeReached(object sender, VisemeReachedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(e.ToString());
        }

        void _synth_SpeakStarted(object sender, SpeakStartedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(e.ToString());
        }

        void _synth_SpeakProgress(object sender, SpeakProgressEventArgs e)
        {
            richText.Select(e.CharacterPosition,e.CharacterCount);
            this.richText.ScrollToCaret();
            richText.Focus();
            System.Diagnostics.Debug.WriteLine(e.ToString());
        }

        void _synth_PhonemeReached(object sender, PhonemeReachedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(e.ToString());
        }

        void _synth_BookmarkReached(object sender, BookmarkReachedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(e.ToString());
        }

        /// <summary>
        /// Start speaking.
        /// </summary>
        private void _btnStop_Click
          (object sender,
           EventArgs e)
        {
            Stop();
        }

        private void Stop()
        {
            if (_synth.State == SynthesizerState.Paused)
                _synth.Resume();
            _synth.SpeakAsyncCancelAll();
            _btnPauseRestart.Text = "暂停";
        }

        /// <summary>
        /// Pause/Restart speech.
        /// </summary>
        private void _btnPauseRestart_Click
          (object sender,
           EventArgs e)
        {
            if (_synth.State == SynthesizerState.Speaking)
            {
                _synth.Pause();
                _btnPauseRestart.Text = "恢复";
            }
            else
            {
                if (_synth.State == SynthesizerState.Paused)
                {
                    _synth.Resume();
                    _btnPauseRestart.Text = "暂停";
                }
            }
        }

        /// <summary>
        /// Save speech to .WAV file.
        /// </summary>
        private void _btnSaveAsWavFile_Click
          (object sender,
           EventArgs e)
        {
            // Get name of .WAV file - return if user cancels
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "MP3 files (*.mp3)|*.mp3|All files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.Cancel)
                return;

            // Save speech as .WAV file
           
            _synth.SetOutputToWaveFile("talkingClipboard.wav");
            _isOutoutFile = true;
            _synth.SpeakAsync(richText.Text);// _editText.Text);
            
            _synth.SpeakCompleted += (obj, se) =>
                {
                    Convert2MP3(sfd.FileName);
                };

           
           

        }

        private void Convert2MP3(string filename)
        {
            if (_isOutoutFile)
            {
                _synth.SetOutputToDefaultAudioDevice();

                ConvertToMp3(filename);

                _isOutoutFile = true;
            }
        }

        public void ConvertToMp3(string filename)
        {
            if (string.IsNullOrEmpty(filename))
                return;
           
            //System.Diagnostics.Process p = new System.Diagnostics.Process();
            //p.StartInfo.UseShellExecute = true;
            //p.StartInfo.CreateNoWindow = false;
            //p.StartInfo.FileName = System.IO.Directory.GetCurrentDirectory() + @"\LAME\lame.exe";
            //p.StartInfo.Arguments = "-b 64 \"" + "talkingClipboard.wav\" \"" + "filename\"";
            //p.Start();
            //p.WaitForExit();

            Process p = Process.Start(System.IO.Directory.GetCurrentDirectory()+@"\LAME\lame.exe", "-V2 \"" + "talkingClipboard.wav" + "\" \"" + filename + "\"");
            p.StartInfo.UseShellExecute = true;
            p.StartInfo.CreateNoWindow = false;
            p.WaitForExit();

            System.IO.File.Delete("talkingClipboard.wav");
            MessageBox.Show(this, filename+"文件已存储!", "保存为MP3", MessageBoxButtons.OK, MessageBoxIcon.Information);
            filename = string.Empty;
          
        }

        

        #endregion

        #region Fields

        /// <summary>
        /// Flag: the form has loaded.
        /// </summary>
        bool _loaded;

        /// <summary>
        /// Next window in clipboard viewer chain to receive clipboard notifications.
        /// </summary>
        IntPtr _chainedWnd;

        /// <summary>
        /// The TTS engine.
        /// </summary>
        SpeechSynthesizer _synth = new SpeechSynthesizer();
        private ReadOnlyCollection<InstalledVoice> _voices;
        private bool _isOutoutFile =false;
       

        #endregion


        #region 字体



        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            var checkBox = sender as RadioButton;
            if (checkBox != null)
            {
                float size = float.Parse(checkBox.Text);
                this.richText.Font = new System.Drawing.Font("Microsoft YaHei", size, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));


            }
        }

        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            // Get name of .WAV file - return if user cancels
            OpenFileDialog sfd = new OpenFileDialog();
            sfd.Filter = "text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.Cancel)
                return;

            //_checkDontWatchClipboard.Checked = true;
         //   FileInfo fileinfo = new FileInfo(sfd.FileName);
            
            ReadCharacters(sfd.FileName);
        }


        async void ReadCharacters(string fileName)
        {
            String result="aa";
            Encoding encode = GetType(fileName);
            Encoding ansi = Encoding.GetEncoding("GB2312");

            using (StreamReader reader = new StreamReader(fileName, ansi))
            {
                result = await reader.ReadToEndAsync();//.ReadLineAsync();
                if (!string.IsNullOrWhiteSpace(result))
                {
                    this.richText.Text = result;// Encoding.UTF8.GetString(Encoding.Default.GetBytes(result));// result;
                    SpeakText(this.richText.Text);
                }
            }
        }

        public static Encoding GetType(string filename)
        {
            Encoding r = Encoding.Default;

            using (var fs= new FileStream(filename,FileMode.Open,FileAccess.Read))
            {
                r = GetType(fs);
            }

            return r;
        }

        private static Encoding GetType(FileStream fs)
        {
             BinaryReader r = new BinaryReader(fs);
             byte[] ss = r.ReadBytes(3);
             r.Close();
             if (ss == null || ss.Length <= 0)
             {
                 return null;
             }
             if (ss.Length >= 3 && ss[0] == 0xEF && ss[1] == 0xBB && ss[2] == 0xBF)
             {
                 return Encoding.UTF8;
             }
             else if (ss.Length >= 2 && ss[0] == 0xFF && ss[1] == 0xFE)
             {
                 return Encoding.BigEndianUnicode;
             }
             else if (ss.Length >= 2 && ss[0] == 0xFF && ss[1] == 0xFE)
             {
                 return Encoding.UTF32;
             }
             else
                 return Encoding.GetEncoding("GB2312");
        }
    }
}
