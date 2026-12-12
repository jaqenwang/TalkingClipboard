using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Text;
using System.Windows.Forms;
using TalkingClipboard.Services;
using TalkingClipboard.UI;

namespace TalkingClipboard
{
    /// <summary>
    /// 话匣子主窗体。
    ///
    /// 交互约定（改造后的工作流）：
    ///   · 在任意程序中 Ctrl+C            → 只把文本同步到本程序文本区，不朗读
    ///   · 在任意位置 Ctrl+Alt+C          → 朗读文本区中当前的文本
    ///   · 点击「朗读」按钮              → 与 Ctrl+Alt+C 等效
    ///
    /// 朗读只由用户显式触发，剪贴板监听永远只是「搬运文本」。
    /// </summary>
    public partial class MainFrm : Form
    {
        #region Win32 integration

        const int WM_DRAWCLIPBOARD = 0x0308;
        const int WM_CHANGECBCHAIN = 0x030D;
        const int WM_CLIPBOARDUPDATE = 0x031D;
        const int WM_HOTKEY = 0x0312;

        const uint MOD_ALT = 0x0001;
        const uint MOD_CONTROL = 0x0002;
        const uint MOD_NOREPEAT = 0x4000;
        const uint VK_C = 0x43;
        const int HOTKEY_ID_SPEAK = 0x2333;

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        static extern IntPtr SetClipboardViewer(IntPtr hWndNewViewer);

        [DllImport("user32.dll")]
        static extern bool ChangeClipboardChain(IntPtr hWndRemove, IntPtr hWndNewNext);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, IntPtr lParam);

        #endregion

        #region Fields

        private enum StatusKind { Idle, Info, Playing, Busy, Success, Warn, Error }

        bool _loaded;
        bool _useClipboardListener;
        bool _hotkeyRegistered;
        bool _eventsWired;
        bool _isExporting;
        bool _initializing = true;          // 构造期从设置恢复控件值，不应触发保存
        bool _speakingMainText;             // 只有朗读主文本时才做逐句高亮
        IntPtr _chainedWnd = IntPtr.Zero;

        SpeechSynthesizer _synth = new SpeechSynthesizer();
        ReadOnlyCollection<InstalledVoice> _voices;
        List<VoiceItem> _voiceItems = new List<VoiceItem>();

        // 当前朗读文本与「朗读坐标 → 原文坐标」的映射
        SpeechText _currentSpeech;

        // 设置改动后延迟落盘，避免拖动滑块时频繁写 user.config
        Timer _saveTimer;

        // 文本区当前排版字号，RTF 的行距与首行缩进都据此换算
        float _displayFontSize = 16f;

        // 朗读高亮：冻结重绘 + 恢复滚动位置/选区，避免逐词高亮时文字抖动
        readonly SpeechHighlight _highlight = new SpeechHighlight();

        // 「设置」二级菜单：无边框弹出窗体 + 去抖，避免点按钮时「关不掉」
        Form _settingsPopup;
        bool _settingsPopupShown;
        int _settingsClosedTick;

        // 系统托盘与单实例
        bool _startHidden;              // 由 --minimized / 「启动时最小化」传入
        bool _forceExit;                // 托盘菜单「退出」时跳过「关闭到托盘」
        bool _suppressResize;           // 托盘化时改 WindowState 会触发 Resize，避免递归
        bool _suppressAutoStartEvent;   // 同步勾选状态时避免重复写注册表
        int _lastToastTick;
        Icon _appIcon;
        NotifyIcon _tray;
        ContextMenuStrip _trayMenu;
        ToolStripMenuItem _trayAutoStart;
        ToolStripMenuItem _traySpeak;
        ToolStripMenuItem _trayPause;
        FormWindowState _trayReturnState = FormWindowState.Normal;
        FormWindowState _lastNonMinimizedState = FormWindowState.Normal;

        string _lastStatusText = "就绪 · Ctrl+C 复制文本，Ctrl+Alt+C 朗读";
        StatusKind _lastStatusKind = StatusKind.Idle;

        #endregion

        /// <summary>音量 &gt; 100% 时启用的增强播放通道；≤ 100% 时完全不使用</summary>
        private BoostPlayback _boost;

        #region Constructor / lifecycle

        /// <summary>无参构造供 VS 窗体设计器使用</summary>
        public MainFrm() : this(false) { }

        /// <summary>startHidden 为真时启动后直接驻留托盘（开机自启 / 「启动时最小化」）</summary>
        public MainFrm(bool startHidden)
        {
            _startHidden = startHidden;

            InitializeComponent();
            _boost = new BoostPlayback(BoostProgress, BoostCompleted);
            // 「更多」菜单与托盘菜单共用同一套随主题动态取色的配色表
            _moreMenu.Renderer = new ToolStripProfessionalRenderer(new TrayColorTable());
            this.Disposed += MainFrm_Disposed;

            // 文本区在 Designer 中最后添加、Z-order 最高，会把这两个标签盖住
            _placeholder.BringToFront();
            _charCount.BringToFront();

            _saveTimer = new Timer();
            _saveTimer.Interval = 700;
            _saveTimer.Tick += SaveTimer_Tick;

            InitializeTray();
            InitializeThemeSystem();
            EnsureSettingsPopup();
            InitializeVoices();
            InitializeSettings();
            WireSynthEvents();
            RestoreWindowBounds();

            ApplyTheme();
            UpdatePlaceholder();
            UpdateCharCount();
            SetStatus(_lastStatusText, StatusKind.Idle);

            _initializing = false;
        }

        void MainFrm_Disposed(object sender, EventArgs e)
        {
            try
            {
                _synth.SpeakAsyncCancelAll();
                _synth.Dispose();
            }
            catch { }

            try { if (_boost != null) _boost.Dispose(); }
            catch { }

            try
            {
                if (_saveTimer != null)
                {
                    _saveTimer.Stop();
                    _saveTimer.Dispose();
                    _saveTimer = null;
                }
            }
            catch { }

            // 兜底：即便 FormClosing 未走完，也再保存一次
            try { SaveSettings(); }
            catch { }

            // 弹出层是独立窗体，主窗体销毁时一并释放
            try
            {
                if (_settingsPopup != null)
                {
                    _settingsPopup.Dispose();
                    _settingsPopup = null;
                }
            }
            catch { }

            // 托盘图标必须先移除，否则退出后通知区域会留下残影
            try
            {
                if (_tray != null)
                {
                    _tray.Visible = false;
                    _tray.Dispose();
                    _tray = null;
                }
            }
            catch { }

            try { if (_trayMenu != null) { _trayMenu.Dispose(); _trayMenu = null; } }
            catch { }

            try { if (_appIcon != null) { _appIcon.Dispose(); _appIcon = null; } }
            catch { }
        }

        private void MainFrm_Load(object sender, EventArgs e)
        {
            // 优先使用 Vista+ 的剪贴板格式监听器（无需维护剪贴板链），
            // 失败时回退到传统的 SetClipboardViewer 方式。
            try
            {
                _useClipboardListener = AddClipboardFormatListener(this.Handle);
                if (!_useClipboardListener)
                    _chainedWnd = SetClipboardViewer(this.Handle);
            }
            catch
            {
                _chainedWnd = SetClipboardViewer(this.Handle);
            }

            _loaded = true;
            RegisterSpeakHotKey();

            // 程序被移动过目录时，旧的 Run 项会指向失效路径，主动提示刷新
            if (!_startHidden && AutoStartHelper.IsEnabled() &&
                !AutoStartHelper.PointsToCurrentExecutable())
            {
                SetStatus("开机启动项指向旧路径 · 请在设置里重新勾选一次", StatusKind.Warn);
            }

            if (_startHidden)
            {
                // Application.Run 会先 Show 主窗体，延迟到消息循环启动后再收进托盘
                BeginInvoke(new Action(delegate { MinimizeToTray(false); }));
            }
        }

        private void MainFrm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 用户点关闭且启用了「关闭到托盘」：收进后台而不是退出。
            // 系统关机、任务管理器结束、托盘菜单「退出」都会走正常退出路径。
            if (!_forceExit &&
                e.CloseReason == CloseReason.UserClosing &&
                _chkCloseToTray.Checked &&
                _tray != null && _tray.Visible)
            {
                e.Cancel = true;
                RememberWindowBounds();
                MinimizeToTray(true);
                return;
            }

            _loaded = false;
            RememberWindowBounds();

            // 收起设置菜单，并注销静态主题事件（避免窗体销毁后仍被回调）
            try { HideSettingsPopup(); }
            catch { }
            ThemeManager.ThemeChanged -= OnThemeChanged;

            // 关闭时立即落盘，不依赖 Disposed 事件是否触发
            try { if (_saveTimer != null) _saveTimer.Stop(); }
            catch { }
            SaveSettings();

            try
            {
                if (_hotkeyRegistered) UnregisterHotKey(this.Handle, HOTKEY_ID_SPEAK);
            }
            catch { }

            try
            {
                if (_useClipboardListener)
                {
                    RemoveClipboardFormatListener(this.Handle);
                }
                else if (_chainedWnd != IntPtr.Zero)
                {
                    ChangeClipboardChain(this.Handle, _chainedWnd);
                    _chainedWnd = IntPtr.Zero;
                }
            }
            catch { }
        }

        #endregion

        #region Clipboard & hotkey

        protected override void WndProc(ref Message m)
        {
            // 第二个实例被启动时，通过自定义消息把已在后台的主窗口唤回
            uint activate = SingleInstanceHelper.ActivateMessage;
            if (activate != 0 && m.Msg == (int)activate)
            {
                if (!IsDisposed)
                {
                    try { BeginInvoke(new Action(RestoreFromTray)); }
                    catch { }
                }
                return;
            }

            switch (m.Msg)
            {
                case WM_HOTKEY:
                    if (m.WParam.ToInt32() == HOTKEY_ID_SPEAK)
                    {
                        if (!IsDisposed)
                        {
                            try { BeginInvoke(new Action(SpeakCurrentText)); }
                            catch { }
                        }
                        return;
                    }
                    break;

                case WM_CLIPBOARDUPDATE:
                    OnClipboardChanged();       // 只同步文本，绝不朗读
                    break;

                case WM_DRAWCLIPBOARD:
                    OnClipboardChanged();
                    if (_chainedWnd != IntPtr.Zero)
                        SendMessage(_chainedWnd, m.Msg, m.WParam, m.LParam);
                    break;

                case WM_CHANGECBCHAIN:
                    if (m.WParam == _chainedWnd)
                        _chainedWnd = m.LParam;
                    else if (_chainedWnd != IntPtr.Zero)
                        SendMessage(_chainedWnd, m.Msg, m.WParam, m.LParam);
                    break;
            }

            base.WndProc(ref m);
        }

        /// <summary>窗口内的键盘操作：Ctrl+Enter 朗读、Esc 停止 / 收起、F1 关于</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Enter))
            {
                SpeakCurrentText();
                return true;
            }

            if (keyData == Keys.Escape)
            {
                if (_settingsPopupShown) { HideSettingsPopup(); return true; }
                if (CurrentPlayState != PlayState.Ready)
                {
                    Stop();
                    return true;
                }
            }

            if (keyData == Keys.F1)
            {
                ShowAbout();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void RegisterSpeakHotKey()
        {
            try
            {
                _hotkeyRegistered = RegisterHotKey(this.Handle, HOTKEY_ID_SPEAK,
                    MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_C);
                if (!_hotkeyRegistered)
                {
                    SetStatus("Ctrl+Alt+C 已被其他程序占用，请使用「朗读」按钮", StatusKind.Warn);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("注册朗读热键失败: " + ex.Message);
            }
        }

        /// <summary>剪贴板变化：把文本搬进文本区，不触发朗读、不自动切换语音</summary>
        private void OnClipboardChanged()
        {
            if (!_loaded || !_chkWatchClipboard.Checked) return;

            try
            {
                if (!Clipboard.ContainsText()) return;
                string text = Clipboard.GetText(TextDataFormat.UnicodeText);
                if (string.IsNullOrEmpty(text)) return;

                if (InvokeRequired)
                {
                    BeginInvoke(new Action<string>(SetEditorText), text);
                    return;
                }
                SetEditorText(text);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("读取剪贴板失败: " + ex.Message);
            }
        }

        private void SetEditorText(string text)
        {
            if (IsDisposed) return;
            ApplyDisplayText(text);

            int paragraphs = CountParagraphs(richText.Text);
            SetStatus("已整理 " + paragraphs + " 个段落 · 按 Ctrl+Alt+C 朗读", StatusKind.Info);
            ShowCopyToastIfNeeded();
        }

        /// <summary>可选的复制气泡：带节流，避免连续 Ctrl+C 刷屏</summary>
        private void ShowCopyToastIfNeeded()
        {
            if (_initializing || !_chkShowCopyToast.Checked) return;
            if (_tray == null || !_tray.Visible) return;

            int now = Environment.TickCount;
            if (_lastToastTick != 0 && unchecked((uint)(now - _lastToastTick)) < 4000) return;
            _lastToastTick = now;

            int chars = 0;
            string t = richText.Text;
            for (int i = 0; i < t.Length; i++)
            {
                if (!char.IsWhiteSpace(t[i])) chars++;
            }

            try
            {
                _tray.ShowBalloonTip(1500, "已同步文本",
                    chars + " 字 · 按 Ctrl+Alt+C 朗读", ToolTipIcon.None);
            }
            catch { }
        }

        /// <summary>把外部文本（剪贴板 / 文件）整理成易读段落并显示</summary>
        private void ApplyDisplayText(string raw)
        {
            if (IsDisposed) return;

            string display = _chkJoinLines.Checked
                ? SpeechTextNormalizer.FormatForDisplay(raw)
                : NormalizeNewlines(raw);

            ClearHighlight();
            SetFormattedText(display);
            _highlight.ScrollToTop(richText);
        }

        /// <summary>用 RTF 应用排版样式；若 RTF 解析失败则降级为纯文本</summary>
        private void SetFormattedText(string display)
        {
            try
            {
                string rtf = DisplayFormatter.BuildRtf(display, GetRtfStyle());
                if (rtf == null) richText.Text = string.Empty;
                else richText.Rtf = rtf;
            }
            catch
            {
                try { richText.Text = display ?? string.Empty; }
                catch { }
            }

            UpdatePlaceholder();
            UpdateCharCount();
        }

        /// <summary>主题或字号变化后，保留当前文字重新渲染排版</summary>
        private void ReapplyDisplayFormat()
        {
            if (IsDisposed) return;
            string current = richText.Text;
            if (string.IsNullOrEmpty(current)) return;
            SetFormattedText(NormalizeNewlines(current));
        }

        private RtfStyle GetRtfStyle()
        {
            ColorScheme c = ThemeManager.GetCurrentColors();
            return new RtfStyle
            {
                FontName = "Microsoft YaHei",
                FontSizePt = _displayFontSize,
                LineSpacing = 1.5,
                FirstLineIndent = _chkJoinLines.Checked,
                TextColor = c.OnBackground,
                AccentColor = c.Primary
            };
        }

        private static string NormalizeNewlines(string raw)
        {
            return (raw ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
        }

        private static int CountParagraphs(string display)
        {
            if (string.IsNullOrEmpty(display)) return 0;
            int count = 0;
            foreach (string line in display.Split('\n'))
            {
                if (line.Trim().Length > 0) count++;
            }
            return count;
        }

        private void UpdateCharCount()
        {
            int count = 0;
            string text = richText.Text;
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsWhiteSpace(text[i])) count++;
            }
            _charCount.Text = count + " 字";
        }

        #endregion

        #region Speech

        private enum PlayState { Ready, Speaking, Paused }

        /// <summary>把「实时朗读」与「增强播放」两条链路的状态收敛成一处判断</summary>
        private PlayState CurrentPlayState
        {
            get
            {
                if (_boost != null)
                {
                    if (_boost.IsPaused) return PlayState.Paused;
                    if (_boost.IsPlaying) return PlayState.Speaking;
                }
                if (_synth == null) return PlayState.Ready;
                if (_synth.State == SynthesizerState.Paused) return PlayState.Paused;
                if (_synth.State == SynthesizerState.Speaking) return PlayState.Speaking;
                return PlayState.Ready;
            }
        }

        /// <summary>
        /// 增强通道没有 SAPI 的逐词进度事件，改用播放时间比例推进高亮。
        /// 仍走 SpeechHighlight，滚动位置与光标不会被抢，文字不会抖动。
        /// </summary>
        private void BoostProgress(double progress)
        {
            if (_isExporting || IsDisposed || !_speakingMainText || _currentSpeech == null) return;

            string t = _currentSpeech.Text;
            if (string.IsNullOrEmpty(t)) return;

            int pos = (int)(progress * t.Length);
            if (pos < 0) pos = 0;
            if (pos >= t.Length) pos = t.Length - 1;

            // 高亮到下一个标点 / 空白为止，最多 12 字，读起来像「当前这一小句」
            int len = 1;
            for (int i = pos; i < t.Length && i < pos + 12; i++)
            {
                len = i - pos + 1;
                if (char.IsWhiteSpace(t[i]) || char.IsPunctuation(t[i])) break;
            }

            int originalPos, originalLen;
            _currentSpeech.MapRange(pos, len, out originalPos, out originalLen);
            Highlight(originalPos, originalLen);
        }

        private void BoostCompleted()
        {
            if (IsDisposed) return;
            ClearHighlight();
            if (!_speakingMainText) return;      // 试听结束不改动状态栏
            _speakingMainText = false;
            _btnPauseRestart.Text = "⏸ 暂停";
            SetStatus("朗读完成 · 就绪", StatusKind.Success);
        }

        private void WireSynthEvents()
        {
            if (_eventsWired) return;
            _eventsWired = true;
            _synth.SpeakProgress += Synth_SpeakProgress;
            _synth.SpeakCompleted += Synth_SpeakCompleted;
        }

        /// <summary>朗读文本区中当前的文本（按钮与 Ctrl+Alt+C 热键共用）</summary>
        private void SpeakCurrentText()
        {
            if (_isExporting || IsDisposed) return;

            string text = richText.Text;

            // 文本区为空时，尝试再取一次剪贴板，兼容「一步到位」的用法
            if (string.IsNullOrWhiteSpace(text))
            {
                try
                {
                    if (Clipboard.ContainsText())
                    {
                        string fromClipboard = Clipboard.GetText(TextDataFormat.UnicodeText);
                        if (!string.IsNullOrEmpty(fromClipboard))
                        {
                            richText.Text = fromClipboard;
                            text = fromClipboard;
                        }
                    }
                }
                catch { }

                if (string.IsNullOrWhiteSpace(text))
                {
                    SetStatus("没有可朗读的文本，请先 Ctrl+C 复制", StatusKind.Warn);
                    return;
                }
            }

            if (_chkAutoVoice.Checked) AutoSelectVoiceFor(text);

            ClearHighlight();
            _currentSpeech = BuildSpeechText(text);
            _speakingMainText = true;

            // 音量 0~100 走原来的实时朗读；>100 时先合成再做采样点增益
            int volume = _knobVolume.Value;
            bool boosted = false;
            if (volume > 100)
            {
                // 整段预合成会短暂占用 UI 线程，长文本时先给个提示
                SetStatus("正在生成增强语音…", StatusKind.Busy);
                Application.DoEvents();
                _synth.SpeakAsyncCancelAll();
                VoiceItem vi = _comboVoices.SelectedItem as VoiceItem;
                _boost.Configure(vi == null ? null : vi.Name, 2 * (_knobRate.Value - 5));
                boosted = _boost.Start(_currentSpeech.Text, volume / 100.0);
                if (!boosted) _boost.Stop();       // 增强通道不可用时静默回退
            }
            else
            {
                _boost.Stop();
            }

            if (!boosted)
            {
                _synth.SpeakAsyncCancelAll();
                _synth.SpeakAsync(_currentSpeech.Text);
            }
            _btnPauseRestart.Text = "⏸ 暂停";

            string joined = (_currentSpeech.JoinedLineBreaks > 0)
                ? " · 已合并 " + _currentSpeech.JoinedLineBreaks + " 处排版换行"
                : "";
            string boostNote = boosted
                ? " · 音量增强 " + (volume / 100.0).ToString("0.0") + "×"
                : "";
            SetStatus("正在朗读…" + joined + boostNote + " · Ctrl+Alt+C 可重新朗读", StatusKind.Playing);
        }

        /// <summary>
        /// 生成真正送给语音引擎的文本。文本区显示的是自动排版后的文本，
        /// 这里再做一次规范化，兼容用户手动粘贴 / 编辑进来的硬换行。
        /// 映射表的「原文」即文本区当前内容，因此逐句高亮依旧准确。
        /// </summary>
        private SpeechText BuildSpeechText(string raw)
        {
            return _chkJoinLines.Checked
                ? SpeechTextNormalizer.Normalize(raw)
                : SpeechText.Identity(raw);
        }

        private void _btnSpeak_Click(object sender, EventArgs e)
        {
            SpeakCurrentText();
        }

        private void _btnStop_Click(object sender, EventArgs e)
        {
            Stop();
        }

        private void Stop()
        {
            _boost.Stop();
            if (_synth.State == SynthesizerState.Paused) _synth.Resume();
            _synth.SpeakAsyncCancelAll();
            _speakingMainText = false;
            _btnPauseRestart.Text = "⏸ 暂停";
            ClearHighlight();
            SetStatus("已停止 · 就绪", StatusKind.Idle);
        }

        private void _btnPauseRestart_Click(object sender, EventArgs e)
        {
            TogglePause();
        }

        /// <summary>暂停 / 继续，按钮与托盘菜单共用，两条播放链路统一判断</summary>
        private void TogglePause()
        {
            PlayState st = CurrentPlayState;
            if (st == PlayState.Speaking)
            {
                if (_boost.IsPlaying) _boost.Pause(); else _synth.Pause();
                _btnPauseRestart.Text = "▶ 恢复";
                SetStatus("已暂停", StatusKind.Info);
            }
            else if (st == PlayState.Paused)
            {
                if (_boost.IsPaused) _boost.Resume(); else _synth.Resume();
                _btnPauseRestart.Text = "⏸ 暂停";
                SetStatus("正在朗读…", StatusKind.Playing);
            }
            else
            {
                SetStatus("当前没有正在朗读的内容", StatusKind.Warn);
            }
        }

        private void _btnPreview_Click(object sender, EventArgs e)
        {
            if (_isExporting) return;
            VoiceItem item = _comboVoices.SelectedItem as VoiceItem;
            if (item == null) return;

            string sample = item.IsChinese
                ? "你好，这是当前语音的试听效果。话匣子，让文字开口说话。"
                : "Hello, this is a preview of the selected voice.";

            _synth.SpeakAsyncCancelAll();
            ClearHighlight();
            _speakingMainText = false;   // 试听内容不在文本区里，不能拿它的进度去高亮
            _currentSpeech = null;

            int volume = _knobVolume.Value;
            bool boosted = false;
            if (volume > 100)
            {
                _boost.Configure(item.Name, 2 * (_knobRate.Value - 5));
                boosted = _boost.Start(sample, volume / 100.0);
                if (!boosted) _boost.Stop();
            }
            else
            {
                _boost.Stop();
            }

            if (!boosted) _synth.SpeakAsync(sample);
            SetStatus("正在试听：" + item.Name, StatusKind.Playing);
        }

        private void Synth_SpeakProgress(object sender, SpeakProgressEventArgs e)
        {
            if (_isExporting || IsDisposed || !_speakingMainText) return;

            int pos = e.CharacterPosition;
            int len = e.CharacterCount;

            // 朗读文本可能已经合并过换行，先把进度坐标换算回文本区原文坐标
            if (_currentSpeech != null)
            {
                int originalPos;
                int originalLen;
                _currentSpeech.MapRange(pos, len, out originalPos, out originalLen);
                pos = originalPos;
                len = originalLen;
            }

            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<int, int>(Highlight), pos, len); }
                catch { }
                return;
            }
            Highlight(pos, len);
        }

        private void Synth_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (_isExporting || IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<SpeakCompletedEventArgs>(OnSpeakCompletedUi), e); }
                catch { }
                return;
            }
            OnSpeakCompletedUi(e);
        }

        private void OnSpeakCompletedUi(SpeakCompletedEventArgs e)
        {
            if (IsDisposed) return;
            // 取消朗读触发的完成事件不应覆盖新一轮朗读的状态
            if (e.Cancelled) return;

            ClearHighlight();
            _speakingMainText = false;
            _btnPauseRestart.Text = "⏸ 暂停";

            if (e.Error != null)
                SetStatus("朗读出错：" + e.Error.Message, StatusKind.Error);
            else
                SetStatus("朗读完成 · 就绪", StatusKind.Success);
        }

        /// <summary>
        /// 高亮当前朗读的文字。滚动位置、用户光标与选区都由 SpeechHighlight 保持在原位，
        /// 只有朗读位置离开可视区时才整体滚动一屏，文字不会再逐词抖动。
        /// </summary>
        private void Highlight(int pos, int len)
        {
            if (IsDisposed) return;
            ColorScheme c = ThemeManager.GetCurrentColors();
            _highlight.Apply(richText, pos, len, c.Highlight, richText.BackColor);
        }

        private void ClearHighlight()
        {
            if (IsDisposed)
            {
                _highlight.Reset();
                return;
            }
            _highlight.Clear(richText, richText.BackColor);
        }

        #endregion

        #region Voice selection

        /// <summary>语音列表项：把 VoiceInfo 包装成便于阅读的中文描述</summary>
        private sealed class VoiceItem
        {
            private readonly VoiceInfo _info;

            public VoiceItem(InstalledVoice voice)
            {
                _info = voice.VoiceInfo;
            }

            public string Name { get { return _info.Name; } }

            public string CultureName
            {
                get { return (_info.Culture == null) ? "" : _info.Culture.Name; }
            }

            public bool IsChinese
            {
                get { return CultureName.StartsWith("zh", StringComparison.OrdinalIgnoreCase); }
            }

            public string Language
            {
                get
                {
                    if (_info.Culture == null) return "未知语言";
                    string native = _info.Culture.NativeName;
                    return string.IsNullOrEmpty(native) ? CultureName : native;
                }
            }

            public string GenderText
            {
                get
                {
                    switch (_info.Gender)
                    {
                        case VoiceGender.Female: return "女声";
                        case VoiceGender.Male: return "男声";
                        default: return "未知";
                    }
                }
            }

            public string AgeText
            {
                get
                {
                    switch (_info.Age)
                    {
                        case VoiceAge.Child: return "童声";
                        case VoiceAge.Teen: return "少年";
                        case VoiceAge.Adult: return "成人";
                        case VoiceAge.Senior: return "老年";
                        default: return "";
                    }
                }
            }

            public string Detail
            {
                get
                {
                    string age = AgeText;
                    return Language + " · " + GenderText + (string.IsNullOrEmpty(age) ? "" : " · " + age);
                }
            }

            public override string ToString()
            {
                return Name + "   ·   " + Language + " · " + GenderText;
            }
        }

        private void InitializeVoices()
        {
            _voices = _synth.GetInstalledVoices();

            foreach (InstalledVoice voice in _voices)
            {
                if (voice.Enabled) _voiceItems.Add(new VoiceItem(voice));
            }

            // 中文语音优先，其次按语言代码、名称排序
            _voiceItems.Sort(delegate (VoiceItem a, VoiceItem b)
            {
                int ca = a.IsChinese ? 0 : 1;
                int cb = b.IsChinese ? 0 : 1;
                if (ca != cb) return ca.CompareTo(cb);
                int byCulture = string.Compare(a.CultureName, b.CultureName, StringComparison.Ordinal);
                if (byCulture != 0) return byCulture;
                return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
            });

            _comboVoices.Items.Clear();
            foreach (VoiceItem item in _voiceItems) _comboVoices.Items.Add(item);

            string saved = Properties.Settings.Default.Voice;
            VoiceItem selected = _voiceItems.Find(delegate (VoiceItem v) { return v.Name == saved; });
            if (selected == null) selected = _voiceItems.Find(delegate (VoiceItem v) { return v.IsChinese; });
            if (selected == null && _voiceItems.Count > 0) selected = _voiceItems[0];

            if (selected != null)
            {
                _comboVoices.SelectedItem = selected;
                ApplyVoice(selected.Name);
                _statusRight.Text = "语音：" + selected.Detail;
            }
            else
            {
                _btnSpeak.Enabled = false;
                _btnPreview.Enabled = false;
                SetStatus("未检测到可用语音，请在 Windows 设置中安装语音包", StatusKind.Error);
            }

            _hintRight.Text = "可用语音 " + _voiceItems.Count + " 个";
        }

        private void _comboVoices_SelectionChangeCommitted(object sender, EventArgs e)
        {
            VoiceItem item = _comboVoices.SelectedItem as VoiceItem;
            if (item == null) return;

            ApplyVoice(item.Name);
            Properties.Settings.Default.Voice = item.Name;
            _statusRight.Text = "语音：" + item.Detail;
            SetStatus("已选择语音：" + item.Name, StatusKind.Info);
            ScheduleSave();
        }

        private void ApplyVoice(string voiceName)
        {
            try { _synth.SelectVoice(voiceName); }
            catch (Exception ex) { Debug.WriteLine("选择语音失败: " + ex.Message); }
        }

        /// <summary>可选的「按文本语言自动选语音」，默认关闭，尊重用户手动选择</summary>
        private void AutoSelectVoiceFor(string text)
        {
            bool isChinese = false;
            foreach (char ch in text)
            {
                if (ch >= 0x4E00 && ch <= 0x9FFF) { isChinese = true; break; }
            }

            VoiceItem match = null;
            foreach (VoiceItem item in _voiceItems)
            {
                if (item.IsChinese == isChinese) match = item;
            }
            if (match == null) return;

            if (_comboVoices.SelectedItem != match) _comboVoices.SelectedItem = match;
            ApplyVoice(match.Name);
            _statusRight.Text = "语音：" + match.Detail;
        }

        private void _knobRate_ValueChanged(object sender, EventArgs e)
        {
            int rate = 2 * (_knobRate.Value - 5);
            _synth.Rate = rate;
            _lblRateValue.Text = (rate > 0 ? "+" : "") + rate;
            Properties.Settings.Default.Rate = _knobRate.Value;
            ScheduleSave();
        }

        private void _knobVolume_ValueChanged(object sender, EventArgs e)
        {
            // 0~100 直接调节引擎；101~200 引擎保持满音量，由 BoostPlayback 在合成后放大
            _synth.Volume = Math.Min(100, _knobVolume.Value);
            _lblVolumeValue.Text = _knobVolume.Value + "%";
            Properties.Settings.Default.Volume = _knobVolume.Value;
            ScheduleSave();
        }

        #endregion

        #region Text, files and MP3

        private void richText_TextChanged(object sender, EventArgs e)
        {
            UpdatePlaceholder();
            UpdateCharCount();
            // 文本被整体替换后，旧的高亮区间与字符格式都不再有效
            _highlight.Reset();
        }

        private void UpdatePlaceholder()
        {
            _placeholder.Visible = string.IsNullOrEmpty(richText.Text);
        }

        private void _placeholder_Click(object sender, EventArgs e)
        {
            richText.Focus();
        }

        private void FontButton_Click(object sender, EventArgs e)
        {
            ModernButton button = sender as ModernButton;
            if (button == null) return;
            float size;
            if (!float.TryParse(button.Text, out size)) return;
            SetFontSize(size);
        }

        private void SetFontSize(float size)
        {
            _displayFontSize = size;
            richText.Font = new Font("Microsoft YaHei", size, FontStyle.Regular, GraphicsUnit.Point);

            ModernButton[] buttons = { _btnFont12, _btnFont16, _btnFont20, _btnFont24 };
            foreach (ModernButton button in buttons)
            {
                float buttonSize;
                float.TryParse(button.Text, out buttonSize);
                button.Style = (Math.Abs(buttonSize - size) < 0.01f)
                    ? ModernButton.ButtonStyle.Primary
                    : ModernButton.ButtonStyle.Secondary;
            }

            Properties.Settings.Default.FontSize = (int)size;
            ScheduleSave();

            // 行距与首行缩进按字号换算，字号变化后要重新生成 RTF
            ReapplyDisplayFormat();
        }

        private void _btnOpenFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    ApplyDisplayText(ReadTextFile(ofd.FileName));
                    SetStatus("已载入 " + Path.GetFileName(ofd.FileName) + " · 按 Ctrl+Alt+C 朗读", StatusKind.Info);
                }
                catch (Exception ex)
                {
                    SetStatus("读取文件失败：" + ex.Message, StatusKind.Error);
                }
            }
        }

        /// <summary>按 BOM / UTF-8 严格解码 / 系统 ANSI 的顺序读取文本</summary>
        private static string ReadTextFile(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);

            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);

            try
            {
                return new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                return Encoding.Default.GetString(bytes);
            }
        }

        private void _btnSaveAsWavFile_Click(object sender, EventArgs e)
        {
            string text = richText.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                SetStatus("没有可保存的文本", StatusKind.Warn);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "MP3 文件 (*.mp3)|*.mp3|所有文件 (*.*)|*.*";
                sfd.FileName = "朗读.mp3";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                // 与屏幕朗读保持一致：同样合并排版换行
                ExportMp3(BuildSpeechText(text).Text, sfd.FileName);
            }
        }

        /// <summary>把文本合成为 WAV，再调用随程序附带的 LAME 编码为 MP3</summary>
        private void ExportMp3(string text, string mp3Path)
        {
            string wavPath = Path.Combine(Path.GetTempPath(),
                "TalkingClipboard_" + Guid.NewGuid().ToString("N") + ".wav");
            Cursor oldCursor = Cursor;
            _isExporting = true;

            try
            {
                Cursor = Cursors.WaitCursor;
                SetStatus("正在生成语音文件…", StatusKind.Busy);
                Application.DoEvents();

                // 停掉可能正在进行的朗读，但不改状态栏（保持「正在生成」提示）
                _boost.Stop();
                if (_synth.State == SynthesizerState.Paused) _synth.Resume();
                _synth.SpeakAsyncCancelAll();
                ClearHighlight();
                _synth.SetOutputToWaveFile(wavPath);
                _synth.Speak(text);                       // 同步写入 WAV（不经过扬声器）
                _synth.SetOutputToDefaultAudioDevice();
                // 部分 SAPI 实现切换输出目标后会重置参数，这里显式恢复
                _synth.Volume = Math.Min(100, _knobVolume.Value);

                // 导出的音频与实时朗读使用同一套增益，避免「听着响、导出却很小」
                if (_knobVolume.Value > 100)
                {
                    try
                    {
                        byte[] wav = File.ReadAllBytes(wavPath);
                        File.WriteAllBytes(wavPath, WavGain.Apply(wav, _knobVolume.Value / 100.0));
                    }
                    catch { }
                }

                string lame = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LAME", "lame.exe");
                if (!File.Exists(lame))
                {
                    string wavOut = Path.ChangeExtension(mp3Path, ".wav");
                    File.Copy(wavPath, wavOut, true);
                    SetStatus("未找到 LAME 编码器，已保存为 WAV：" + wavOut, StatusKind.Warn);
                }
                else
                {
                    if (File.Exists(mp3Path)) File.Delete(mp3Path);
                    RunLame(lame, wavPath, mp3Path);
                    SetStatus("MP3 已保存：" + mp3Path, StatusKind.Success);
                }
            }
            catch (Exception ex)
            {
                SetStatus("生成失败：" + ex.Message, StatusKind.Error);
            }
            finally
            {
                try { _synth.SetOutputToDefaultAudioDevice(); } catch { }
                try { if (File.Exists(wavPath)) File.Delete(wavPath); } catch { }
                Cursor = oldCursor;
                _isExporting = false;
            }
        }

        private static void RunLame(string lameExe, string wavPath, string mp3Path)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = lameExe;
            psi.Arguments = "-V2 \"" + wavPath + "\" \"" + mp3Path + "\"";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.WindowStyle = ProcessWindowStyle.Hidden;

            using (Process p = Process.Start(psi))
            {
                if (p == null) throw new Exception("无法启动 LAME 编码器");
                p.WaitForExit();
                if (p.ExitCode != 0)
                    throw new Exception("LAME 返回代码 " + p.ExitCode);
            }
        }

        #endregion

        #region Tray, startup and window state

        private void InitializeTray()
        {
            _appIcon = AppIcon.CreateIcon();
            this.Icon = _appIcon;

            BuildTrayMenu();

            _tray = new NotifyIcon();
            _tray.Icon = _appIcon;
            _tray.Text = "话匣子 · 让文字开口说话";
            _tray.ContextMenuStrip = _trayMenu;
            _tray.Visible = true;
            _tray.DoubleClick += delegate(object sender, EventArgs e) { RestoreFromTray(); };
            _tray.BalloonTipClicked += delegate(object sender, EventArgs e) { RestoreFromTray(); };
        }

        private void BuildTrayMenu()
        {
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Font = new Font("Microsoft YaHei", 9F, FontStyle.Regular, GraphicsUnit.Point);
            _trayMenu.Renderer = new ToolStripProfessionalRenderer(new TrayColorTable());
            _trayMenu.ShowImageMargin = false;
            _trayMenu.Opening += TrayMenu_Opening;

            ToolStripMenuItem show = new ToolStripMenuItem("显示主界面");
            show.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point);
            show.Click += delegate(object sender, EventArgs e) { RestoreFromTray(); };
            _trayMenu.Items.Add(show);
            _trayMenu.Items.Add(new ToolStripSeparator());

            _traySpeak = new ToolStripMenuItem("▶ 朗读当前文本");
            _traySpeak.ShortcutKeyDisplayString = "Ctrl+Alt+C";
            _traySpeak.Click += delegate(object sender, EventArgs e) { SpeakCurrentText(); };
            _trayMenu.Items.Add(_traySpeak);

            _trayPause = new ToolStripMenuItem("⏸ 暂停 / 继续");
            _trayPause.Click += delegate(object sender, EventArgs e) { TogglePauseFromTray(); };
            _trayMenu.Items.Add(_trayPause);

            ToolStripMenuItem stop = new ToolStripMenuItem("⏹ 停止朗读");
            stop.Click += delegate(object sender, EventArgs e) { Stop(); };
            _trayMenu.Items.Add(stop);
            _trayMenu.Items.Add(new ToolStripSeparator());

            _trayAutoStart = new ToolStripMenuItem("开机自动运行");
            _trayAutoStart.CheckOnClick = true;
            _trayAutoStart.Click += delegate(object sender, EventArgs e) { ApplyAutoStartFromTray(); };
            _trayMenu.Items.Add(_trayAutoStart);

            ToolStripMenuItem settings = new ToolStripMenuItem("设置…");
            settings.Click += delegate(object sender, EventArgs e)
            {
                RestoreFromTray();
                ShowSettingsPopup();
            };
            _trayMenu.Items.Add(settings);

            ToolStripMenuItem about = new ToolStripMenuItem("关于话匣子");
            about.Click += delegate(object sender, EventArgs e) { ShowAbout(); };
            _trayMenu.Items.Add(about);
            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exit = new ToolStripMenuItem("退出");
            exit.Click += delegate(object sender, EventArgs e) { ExitApplication(); };
            _trayMenu.Items.Add(exit);
        }

        private void TrayMenu_Opening(object sender, CancelEventArgs e)
        {
            if (_trayAutoStart != null) _trayAutoStart.Checked = AutoStartHelper.IsEnabled();
            if (_traySpeak != null) _traySpeak.Enabled = !string.IsNullOrWhiteSpace(richText.Text);
            if (_trayPause != null)
                _trayPause.Text = (CurrentPlayState == PlayState.Paused)
                    ? "▶ 继续朗读" : "⏸ 暂停 / 继续";
        }

        private void TogglePauseFromTray()
        {
            TogglePause();
        }

        private void ApplyAutoStartFromTray()
        {
            if (_trayAutoStart == null) return;
            bool wanted = _trayAutoStart.Checked;
            bool ok = AutoStartHelper.SetEnabled(wanted);
            if (!ok)
            {
                _trayAutoStart.Checked = !wanted;
                SetStatus("无法修改开机启动项（可能被系统策略限制）", StatusKind.Error);
                return;
            }

            // 同步设置面板里的勾选，但不让它再写一次注册表
            _suppressAutoStartEvent = true;
            _chkAutoStart.Checked = wanted;
            _suppressAutoStartEvent = false;
            Properties.Settings.Default.AutoStart = wanted;
            SetStatus(wanted ? "已开启开机自动运行" : "已关闭开机自动运行", StatusKind.Success);
            ScheduleSave();
        }

        private void ExitApplication()
        {
            _forceExit = true;
            try { HideSettingsPopup(); } catch { }
            Close();
        }

        /// <summary>
        /// 收进托盘。刻意只用 Hide / Show，不改 ShowInTaskbar：
        /// 后者会重建窗口句柄，导致全局热键与剪贴板监听器绑定到旧句柄而失效。
        /// </summary>
        private void MinimizeToTray(bool showHint)
        {
            try { HideSettingsPopup(); } catch { }

            _trayReturnState = _lastNonMinimizedState;

            _suppressResize = true;
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            _suppressResize = false;

            Hide();

            if (showHint && !Properties.Settings.Default.TrayHintShown && _tray != null)
            {
                Properties.Settings.Default.TrayHintShown = true;
                ScheduleSave();
                try
                {
                    _tray.ShowBalloonTip(2400, "话匣子已在后台运行",
                        "按 Ctrl+Alt+C 朗读复制的文本；右键托盘图标可退出。",
                        ToolTipIcon.Info);
                }
                catch { }
            }

            SetStatus("已收进托盘 · Ctrl+Alt+C 仍可朗读", StatusKind.Info);
        }

        private void RestoreFromTray()
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(RestoreFromTray)); }
                catch { }
                return;
            }

            Show();
            WindowState = _trayReturnState;
            Activate();
            BringToFront();
            richText.Focus();
            SetStatus("已返回主界面 · Ctrl+Alt+C 朗读", StatusKind.Info);
        }

        private void MainFrm_Resize(object sender, EventArgs e)
        {
            HideSettingsPopup();
            if (!_loaded || _suppressResize) return;

            // 记录最小化之前的状态，托盘恢复时才能回到「最大化」而不是普通尺寸
            if (WindowState != FormWindowState.Minimized)
                _lastNonMinimizedState = WindowState;

            if (!_chkMinimizeToTray.Checked) return;
            if (WindowState == FormWindowState.Minimized)
                MinimizeToTray(true);
        }

        private void ShowAbout()
        {
            try { HideSettingsPopup(); } catch { }
            try
            {
                using (AboutDialog dialog = new AboutDialog())
                {
                    dialog.ShowDialog(this);
                }
            }
            catch { }
        }

        /// <summary>恢复上次的窗口位置与大小；显示器布局变化时会交回系统居中启动</summary>
        private void RestoreWindowBounds()
        {
            try
            {
                string raw = Properties.Settings.Default.WindowBounds;
                if (string.IsNullOrEmpty(raw)) return;

                string[] parts = raw.Split('|');
                if (parts.Length < 4) return;

                int x, y, w, h;
                if (!int.TryParse(parts[0], out x) || !int.TryParse(parts[1], out y) ||
                    !int.TryParse(parts[2], out w) || !int.TryParse(parts[3], out h)) return;
                if (w < MinimumSize.Width || h < MinimumSize.Height) return;

                bool maximized = parts.Length >= 5 && parts[4] == "1";
                Rectangle bounds = new Rectangle(x, y, w, h);

                bool visible = false;
                foreach (Screen screen in Screen.AllScreens)
                {
                    Rectangle intersection = Rectangle.Intersect(bounds, screen.WorkingArea);
                    if (intersection.Width > 120 && intersection.Height > 120)
                    {
                        visible = true;
                        break;
                    }
                }
                if (!visible) return;

                StartPosition = FormStartPosition.Manual;
                Bounds = bounds;
                _trayReturnState = maximized
                    ? FormWindowState.Maximized : FormWindowState.Normal;
                _lastNonMinimizedState = _trayReturnState;
                if (maximized) WindowState = FormWindowState.Maximized;
            }
            catch { }
        }

        private void RememberWindowBounds()
        {
            try
            {
                Rectangle r = (WindowState == FormWindowState.Normal) ? Bounds : RestoreBounds;
                bool maximized = (WindowState == FormWindowState.Maximized);
                Properties.Settings.Default.WindowBounds =
                    r.X + "|" + r.Y + "|" + r.Width + "|" + r.Height + "|" +
                    (maximized ? "1" : "0");
                ScheduleSave();
            }
            catch { }
        }

        /// <summary>托盘右键菜单配色随主题走（每次绘制动态读取当前配色）</summary>
        private sealed class TrayColorTable : ProfessionalColorTable
        {
            public override Color MenuBorder { get { return ThemeManager.GetCurrentColors().Border; } }
            public override Color MenuItemBorder { get { return ThemeManager.GetCurrentColors().Border; } }
            public override Color MenuItemSelected { get { return ThemeManager.GetCurrentColors().PrimarySoft; } }
            public override Color MenuItemSelectedGradientBegin { get { return ThemeManager.GetCurrentColors().PrimarySoft; } }
            public override Color MenuItemSelectedGradientEnd { get { return ThemeManager.GetCurrentColors().PrimarySoft; } }
            public override Color MenuItemPressedGradientBegin { get { return ThemeManager.GetCurrentColors().PrimarySoft; } }
            public override Color MenuItemPressedGradientEnd { get { return ThemeManager.GetCurrentColors().PrimarySoft; } }
            public override Color MenuStripGradientBegin { get { return ThemeManager.GetCurrentColors().Surface; } }
            public override Color MenuStripGradientEnd { get { return ThemeManager.GetCurrentColors().Surface; } }
            public override Color ToolStripDropDownBackground { get { return ThemeManager.GetCurrentColors().Surface; } }
            public override Color ImageMarginGradientBegin { get { return ThemeManager.GetCurrentColors().Surface; } }
            public override Color ImageMarginGradientMiddle { get { return ThemeManager.GetCurrentColors().Surface; } }
            public override Color ImageMarginGradientEnd { get { return ThemeManager.GetCurrentColors().Surface; } }
            public override Color SeparatorDark { get { return ThemeManager.GetCurrentColors().Border; } }
            public override Color SeparatorLight { get { return ThemeManager.GetCurrentColors().Surface; } }
        }

        #endregion

        #region Settings & theme

        private void InitializeSettings()
        {
            Properties.Settings s = Properties.Settings.Default;

            int rate = s.Rate;
            if (rate < 0 || rate > 10) rate = 5;
            _knobRate.Value = rate;

            int volume = s.Volume;
            if (volume < 0 || volume > 200) volume = 100;   // 101~200 为增强区
            _knobVolume.Value = volume;

            // 即使 Value 恰好等于设计器默认值（不会触发 ValueChanged），也要把设置真正应用到引擎
            _synth.Rate = 2 * (_knobRate.Value - 5);
            _synth.Volume = Math.Min(100, _knobVolume.Value);   // 引擎上限 100，超出部分交给增益
            _lblRateValue.Text = (_synth.Rate > 0 ? "+" : "") + _synth.Rate;
            _lblVolumeValue.Text = _knobVolume.Value + "%";

            int fontSize = s.FontSize;
            if (fontSize < 9 || fontSize > 36) fontSize = 16;
            SetFontSize(fontSize);

            _chkAutoVoice.Checked = s.AutoVoice;
            _chkWatchClipboard.Checked = s.WatchClipboard;
            _chkTopMost.Checked = s.TopMost;
            _chkJoinLines.Checked = s.JoinLines;
            this.TopMost = _chkTopMost.Checked;

            _chkShowCopyToast.Checked = s.ShowCopyToast;
            _chkStartMinimized.Checked = s.StartMinimized;
            _chkMinimizeToTray.Checked = s.MinimizeToTray;
            _chkCloseToTray.Checked = s.CloseToTray;

            // 开机自启以注册表为真实来源：用户可能在别处改过启动项，
            // 设置文件里的值只作为展示与迁移用途，这里顺便校正回来。
            bool autoStart = AutoStartHelper.IsEnabled();
            _chkAutoStart.Checked = autoStart;
            s.AutoStart = autoStart;

            try
            {
                Version v = Assembly.GetExecutingAssembly().GetName().Version;
                _lblVersion.Text = "v" + (v == null ? "1.0.0.0" : v.ToString()) + " · .NET 4.5";
            }
            catch { _lblVersion.Text = "v1.0.0.0 · .NET 4.5"; }
        }

        /// <summary>
        /// 统一的设置落盘。原来只在 Disposed 里 Save，窗体被强关或崩溃时设置就丢了；
        /// 现在设置变化后延迟保存，关闭时立即保存。
        /// </summary>
        private void SaveSettings()
        {
            try
            {
                Properties.Settings s = Properties.Settings.Default;
                s.Theme = ThemeManager.CurrentTheme.ToString();
                s.FollowSystemTheme = ThemeManager.FollowSystemTheme;
                s.Save();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("保存设置失败: " + ex.Message);
            }
        }

        private void SaveTimer_Tick(object sender, EventArgs e)
        {
            if (_saveTimer != null) _saveTimer.Stop();
            SaveSettings();
        }

        /// <summary>防抖：连续拖动滑块只在停下来之后写一次 user.config</summary>
        private void ScheduleSave()
        {
            if (_initializing || _saveTimer == null) return;
            _saveTimer.Stop();
            _saveTimer.Start();
        }

        private void _chkTopMost_CheckedChanged(object sender, EventArgs e)
        {
            this.TopMost = _chkTopMost.Checked;
            if (_settingsPopup != null) _settingsPopup.TopMost = _chkTopMost.Checked;
            Properties.Settings.Default.TopMost = _chkTopMost.Checked;
            ScheduleSave();
        }

        private void _chkWatchClipboard_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.WatchClipboard = _chkWatchClipboard.Checked;
            ScheduleSave();
        }

        private void _chkAutoVoice_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AutoVoice = _chkAutoVoice.Checked;
            ScheduleSave();
        }

        private void _chkJoinLines_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.JoinLines = _chkJoinLines.Checked;
            if (_initializing) return;   // 构造期只是恢复上次的选择，不要弹提示、不要触发保存

            // 开启时立即整理当前文本区（用户手动粘贴进来的乱文本也一并变好看）；
            // 关闭时只去掉首行缩进等排版样式，原文换行在下一次复制时保留。
            string current = richText.Text;
            if (_chkJoinLines.Checked)
            {
                if (!string.IsNullOrEmpty(current))
                    SetFormattedText(SpeechTextNormalizer.FormatForDisplay(current));
            }
            else
            {
                ReapplyDisplayFormat();
            }

            SetStatus(_chkJoinLines.Checked
                ? "已开启自动排版：复制时整理段落，朗读不再被换行打断"
                : "已关闭自动排版：保留原始换行（下次复制生效）", StatusKind.Info);
            ScheduleSave();
        }

        private void _btnAbout_Click(object sender, EventArgs e)
        {
            ShowAbout();
        }

        /// <summary>「更多」二级菜单：与设置菜单互斥，从按钮下方展开</summary>
        private void _btnMore_Click(object sender, EventArgs e)
        {
            HideSettingsPopup();
            if (_moreMenu.Visible) { _moreMenu.Close(); return; }
            _moreMenu.Show(_btnMore, new Point(0, _btnMore.Height + 4));
        }

        private void _chkAutoStart_CheckedChanged(object sender, EventArgs e)
        {
            if (_initializing || _suppressAutoStartEvent) return;   // 构造期只恢复显示，不写注册表

            bool wanted = _chkAutoStart.Checked;
            bool ok = AutoStartHelper.SetEnabled(wanted);
            if (!ok)
            {
                _suppressAutoStartEvent = true;
                _chkAutoStart.Checked = !wanted;
                _suppressAutoStartEvent = false;
                SetStatus("无法修改开机启动项（可能被系统策略限制）", StatusKind.Error);
                return;
            }

            Properties.Settings.Default.AutoStart = wanted;
            SetStatus(wanted
                ? "已开启开机自动运行 · 登录后将静默驻留托盘"
                : "已关闭开机自动运行", StatusKind.Success);
            ScheduleSave();
        }

        private void _chkStartMinimized_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.StartMinimized = _chkStartMinimized.Checked;
            ScheduleSave();
        }

        private void _chkMinimizeToTray_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.MinimizeToTray = _chkMinimizeToTray.Checked;
            ScheduleSave();
        }

        private void _chkCloseToTray_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.CloseToTray = _chkCloseToTray.Checked;
            if (_initializing) return;
            SetStatus(_chkCloseToTray.Checked
                ? "关闭窗口将收进托盘，退出请用托盘菜单"
                : "关闭窗口将直接退出程序", StatusKind.Info);
            ScheduleSave();
        }

        private void _chkShowCopyToast_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.ShowCopyToast = _chkShowCopyToast.Checked;
            ScheduleSave();
        }

        #region Settings menu（「设置」二级菜单）

        /// <summary>创建承载设置面板的无边框弹出窗体（只创建一次，隐藏时复用，不销毁控件）</summary>
        private void EnsureSettingsPopup()
        {
            if (_settingsPopup != null) return;

            ColorScheme c = ThemeManager.GetCurrentColors();
            Form f = new SettingsPopupForm();
            f.FormBorderStyle = FormBorderStyle.None;
            f.ShowInTaskbar = false;
            f.StartPosition = FormStartPosition.Manual;
            f.KeyPreview = true;
            f.BackColor = c.Background;      // 圆角之外露出的底色
            f.ClientSize = _settingsPanel.Size;
            _settingsPanel.Location = Point.Empty;
            f.Controls.Add(_settingsPanel);
            f.Deactivate += SettingsPopup_Deactivate;
            f.KeyDown += SettingsPopup_KeyDown;
            _settingsPopup = f;
        }

        private void ShowSettingsPopup()
        {
            if (IsDisposed || _settingsPopupShown) return;
            EnsureSettingsPopup();

            ColorScheme c = ThemeManager.GetCurrentColors();
            _settingsPopup.BackColor = c.Background;
            _settingsPopup.TopMost = this.TopMost;

            // 右边缘与按钮右边缘对齐，落在按钮正下方；必要时翻转到上方并夹在屏幕内
            Point bottomRight = _btnSettings.PointToScreen(
                new Point(_btnSettings.Width, _btnSettings.Height));
            Point pos = new Point(bottomRight.X - _settingsPopup.Width, bottomRight.Y + 8);

            Rectangle screen = Screen.FromControl(this).WorkingArea;
            if (pos.X < screen.Left + 8) pos.X = screen.Left + 8;
            if (pos.X + _settingsPopup.Width > screen.Right - 8)
                pos.X = screen.Right - 8 - _settingsPopup.Width;
            if (pos.Y + _settingsPopup.Height > screen.Bottom - 8)
                pos.Y = _btnSettings.PointToScreen(Point.Empty).Y - _settingsPopup.Height - 8;
            if (pos.Y < screen.Top + 8) pos.Y = screen.Top + 8;

            _settingsPopup.Location = pos;
            _settingsPopupShown = true;
            _settingsPopup.Show(this);
        }

        private void HideSettingsPopup()
        {
            if (_settingsPopup == null || !_settingsPopupShown) return;
            _settingsPopupShown = false;
            _settingsClosedTick = Environment.TickCount;
            try { _settingsPopup.Hide(); }
            catch { }
        }

        private void _btnSettings_Click(object sender, EventArgs e)
        {
            if (_settingsPopupShown) { HideSettingsPopup(); return; }

            // 点击按钮会先让弹出层 Deactivate 自动收起；紧接着的 Click 不要立刻又把它打开
            uint elapsed = unchecked((uint)(Environment.TickCount - _settingsClosedTick));
            if (elapsed < 250) return;
            ShowSettingsPopup();
        }

        private void _btnCloseSettings_Click(object sender, EventArgs e)
        {
            HideSettingsPopup();
        }

        private void SettingsPopup_Deactivate(object sender, EventArgs e)
        {
            HideSettingsPopup();
        }

        private void SettingsPopup_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) HideSettingsPopup();
        }

        /// <summary>主窗体移动 / 缩放时收起菜单，避免它停在旧坐标</summary>
        private void MainFrm_PositionChanged(object sender, EventArgs e)
        {
            HideSettingsPopup();
        }

        /// <summary>设置面板不在主窗体控件树上，换肤时单独刷新它的配色</summary>
        private void ApplySettingsPanelTheme(ColorScheme c)
        {
            // 面板不在主窗体控件树上，先让主题管理器处理标准控件，再按语义覆盖
            ThemeManager.ApplyTheme(_settingsPanel);
            _settingsPanel.ApplyColors(c);
            if (_settingsPopup != null) _settingsPopup.BackColor = c.Background;

            _settingsHeader.ForeColor = c.OnBackground;
            _settingsSubtitle.ForeColor = c.TextMuted;
            _lblVersion.ForeColor = c.TextMuted;
            _lblSystemNote.ForeColor = c.TextMuted;

            Label[] sections = { _secVoice, _secSpeech, _secDisplay, _secBehavior, _secSystem };
            foreach (Label label in sections) label.ForeColor = c.Primary;

            Panel[] separators = {
                _settingsSep0, _settingsSep1, _settingsSep2,
                _settingsSep3, _settingsSep4, _settingsSep5
            };
            foreach (Panel panel in separators) panel.BackColor = c.Border;

            _lblSpeed.ForeColor = c.TextMuted;
            _lblVolume.ForeColor = c.TextMuted;
            _lblFont.ForeColor = c.TextMuted;
            _lblRateValue.ForeColor = c.OnBackground;
            _lblVolumeValue.ForeColor = c.OnBackground;

            if (_trayMenu != null)
            {
                _trayMenu.BackColor = c.Surface;
                _trayMenu.ForeColor = c.OnBackground;
                foreach (ToolStripItem item in _trayMenu.Items)
                    item.ForeColor = c.OnBackground;
                _trayMenu.Invalidate();
            }

            // 面板里的 ModernButton 不会被 ApplyTheme(this) 递归到，手动触发重绘
            InvalidateModernButtons(_settingsPanel);
            _settingsPanel.Invalidate();
        }

        #endregion

        private void InitializeThemeSystem()
        {
            ThemeManager.LoadThemeSettings();
            ThemeManager.ThemeChanged -= OnThemeChanged;   // 避免重复订阅
            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
            UpdateThemeButton();
            ScheduleSave();
        }

        private void _btnTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.CurrentTheme = (ThemeManager.CurrentTheme == ThemeManager.ThemeType.Dark)
                ? ThemeManager.ThemeType.Light
                : ThemeManager.ThemeType.Dark;
        }

        private void UpdateThemeButton()
        {
            _btnTheme.Text = (ThemeManager.CurrentTheme == ThemeManager.ThemeType.Dark)
                ? "切换到浅色"
                : "切换到深色";
        }

        private void ApplyTheme()
        {
            ColorScheme c = ThemeManager.GetCurrentColors();

            // 先让主题管理器处理标准控件，再按语义覆盖自定义控件
            ThemeManager.ApplyTheme(this);

            this.BackColor = c.Background;

            _topBar.BackColor = c.Surface;
            _topBarLine.BackColor = c.Border;
            _titleLabel.ForeColor = c.OnBackground;
            _subtitleLabel.ForeColor = c.TextMuted;
            _logoBadge.FillColor = c.Primary;
            _logoBadge.BorderColor = Color.Transparent;
            _logoText.ForeColor = c.OnPrimary;

            _hintBar.BackColor = c.PrimarySoft;
            _hintLabel.ForeColor = c.Primary;
            _hintRight.ForeColor = c.TextMuted;   // 状态信息用次要文字色，明确不是按钮

            // 菜单项默认用系统黑字，深色主题下会看不清，按主题重刷
            ApplyMenuColors(_moreMenu, c);
            ApplyMenuColors(_trayMenu, c);

            _statusBar.BackColor = c.Surface;
            _statusLine.BackColor = c.Border;
            _statusRight.ForeColor = c.TextMuted;

            _textCard.FillColor = c.Surface;
            _textCard.BorderColor = c.Border;
            _controlCard.FillColor = c.Surface;
            _controlCard.BorderColor = c.Border;

            richText.BackColor = c.SurfaceAlt;
            richText.ForeColor = c.OnBackground;
            _placeholder.ForeColor = c.TextMuted;
            _charCount.ForeColor = c.TextMuted;

            _lblSpeed.ForeColor = c.TextMuted;
            _lblVolume.ForeColor = c.TextMuted;
            _lblFont.ForeColor = c.TextMuted;
            _lblRateValue.ForeColor = c.OnBackground;
            _lblVolumeValue.ForeColor = c.OnBackground;
            _hotkeyHint.ForeColor = c.TextMuted;

            _comboVoices.BackColor = c.Surface;
            _comboVoices.ForeColor = c.OnBackground;
            _knobRate.BackColor = c.Surface;
            _knobVolume.BackColor = c.Surface;
            _chkAutoVoice.ForeColor = c.OnBackground;
            _chkJoinLines.ForeColor = c.OnBackground;
            _chkWatchClipboard.ForeColor = c.OnBackground;
            _chkTopMost.ForeColor = c.OnBackground;
            _chkShowCopyToast.ForeColor = c.OnBackground;
            _chkAutoStart.ForeColor = c.OnBackground;
            _chkStartMinimized.ForeColor = c.OnBackground;
            _chkMinimizeToTray.ForeColor = c.OnBackground;
            _chkCloseToTray.ForeColor = c.OnBackground;

            // 设置二级菜单不在主窗体控件树上，单独刷新
            ApplySettingsPanelTheme(c);

            InvalidateModernButtons(this);
            _logoBadge.Invalidate();
            _textCard.Invalidate();
            _controlCard.Invalidate();
            richText.Invalidate();

            // 主题色变了，重新渲染 RTF 里的正文色与列表强调色
            ReapplyDisplayFormat();

            UpdateThemeButton();
            SetStatus(_lastStatusText, _lastStatusKind);
        }

        /// <summary>
        /// ContextMenuStrip 的文字默认是系统黑字，深浅主题都要显式指定。
        /// 只改 ForeColor：显式设置 BackColor 会盖掉 Renderer 的悬停 / 选中高亮。
        /// </summary>
        private static void ApplyMenuColors(ContextMenuStrip menu, ColorScheme c)
        {
            if (menu == null) return;
            foreach (ToolStripItem item in menu.Items)
                item.ForeColor = c.OnBackground;
        }

        private void InvalidateModernButtons(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                ModernButton button = child as ModernButton;
                if (button != null) button.Invalidate();
                if (child.HasChildren) InvalidateModernButtons(child);
            }
        }

        private void SetStatus(string text, StatusKind kind)
        {
            _lastStatusText = text;
            _lastStatusKind = kind;

            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string, StatusKind>(ApplyStatusUi), text, kind); }
                catch { }
                return;
            }
            ApplyStatusUi(text, kind);
        }

        private void ApplyStatusUi(string text, StatusKind kind)
        {
            if (IsDisposed) return;
            ColorScheme c = ThemeManager.GetCurrentColors();
            Color color;
            switch (kind)
            {
                case StatusKind.Playing:
                case StatusKind.Info: color = c.Primary; break;
                case StatusKind.Busy:
                case StatusKind.Warn: color = c.Warning; break;
                case StatusKind.Success: color = c.Success; break;
                case StatusKind.Error: color = c.Error; break;
                default: color = c.TextMuted; break;
            }
            _statusLabel.Text = "●  " + text;
            _statusLabel.ForeColor = color;

            // 托盘提示随状态变化，鼠标悬停就能知道当前在做什么
            if (_tray != null && _tray.Visible)
            {
                string tip = (kind == StatusKind.Playing)
                    ? "话匣子 · 正在朗读"
                    : (!Visible ? "话匣子 · 后台运行中" : "话匣子 · 让文字开口说话");
                if (_tray.Text != tip)
                {
                    try { _tray.Text = tip; } catch { }
                }
            }
        }

        #endregion
    }
}
