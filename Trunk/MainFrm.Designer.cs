namespace TalkingClipboard
{
    partial class MainFrm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._topBar = new System.Windows.Forms.Panel();
            this._logoBadge = new TalkingClipboard.UI.RoundedPanel();
            this._logoText = new System.Windows.Forms.Label();
            this._titleLabel = new System.Windows.Forms.Label();
            this._subtitleLabel = new System.Windows.Forms.Label();
            this._topBarLine = new System.Windows.Forms.Panel();
            this._btnSettings = new TalkingClipboard.UI.ModernButton();
            this._toolTips = new System.Windows.Forms.ToolTip(this.components);
            // 「更多」二级菜单：文件操作与帮助的统一入口
            this._moreMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this._miOpenFile = new System.Windows.Forms.ToolStripMenuItem();
            this._miSaveMp3 = new System.Windows.Forms.ToolStripMenuItem();
            this._miMoreSep = new System.Windows.Forms.ToolStripSeparator();
            this._miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this._hintBar = new System.Windows.Forms.Panel();
            this._hintLabel = new System.Windows.Forms.Label();
            this._hintRight = new System.Windows.Forms.Label();
            this._textCard = new TalkingClipboard.UI.RoundedPanel();
            this.richText = new System.Windows.Forms.RichTextBox();
            this._placeholder = new System.Windows.Forms.Label();
            this._charCount = new System.Windows.Forms.Label();
            this._controlCard = new TalkingClipboard.UI.RoundedPanel();
            this._btnSpeak = new TalkingClipboard.UI.ModernButton();
            this._btnPauseRestart = new TalkingClipboard.UI.ModernButton();
            this._btnStop = new TalkingClipboard.UI.ModernButton();
            this._hotkeyHint = new System.Windows.Forms.Label();
            this._btnMore = new TalkingClipboard.UI.ModernButton();
            this._statusBar = new System.Windows.Forms.Panel();
            this._statusLine = new System.Windows.Forms.Panel();
            this._statusLabel = new System.Windows.Forms.Label();
            this._statusRight = new System.Windows.Forms.Label();

            // 「设置」二级菜单（由无边框弹出窗体承载，不挂在窗体控件树上）
            this._settingsPanel = new TalkingClipboard.UI.SettingsPanel();
            this._settingsHeader = new System.Windows.Forms.Label();
            this._settingsSubtitle = new System.Windows.Forms.Label();
            this._btnCloseSettings = new TalkingClipboard.UI.ModernButton();
            this._settingsSep0 = new System.Windows.Forms.Panel();
            this._settingsSep1 = new System.Windows.Forms.Panel();
            this._settingsSep2 = new System.Windows.Forms.Panel();
            this._settingsSep3 = new System.Windows.Forms.Panel();
            this._settingsSep4 = new System.Windows.Forms.Panel();
            this._settingsSep5 = new System.Windows.Forms.Panel();
            this._secVoice = new System.Windows.Forms.Label();
            this._secSpeech = new System.Windows.Forms.Label();
            this._secDisplay = new System.Windows.Forms.Label();
            this._secBehavior = new System.Windows.Forms.Label();
            this._secSystem = new System.Windows.Forms.Label();
            this._comboVoices = new System.Windows.Forms.ComboBox();
            this._btnPreview = new TalkingClipboard.UI.ModernButton();
            this._chkAutoVoice = new System.Windows.Forms.CheckBox();
            this._lblSpeed = new System.Windows.Forms.Label();
            this._knobRate = new System.Windows.Forms.TrackBar();
            this._lblRateValue = new System.Windows.Forms.Label();
            this._lblVolume = new System.Windows.Forms.Label();
            this._knobVolume = new System.Windows.Forms.TrackBar();
            this._lblVolumeValue = new System.Windows.Forms.Label();
            this._lblFont = new System.Windows.Forms.Label();
            this._btnFont12 = new TalkingClipboard.UI.ModernButton();
            this._btnFont16 = new TalkingClipboard.UI.ModernButton();
            this._btnFont20 = new TalkingClipboard.UI.ModernButton();
            this._btnFont24 = new TalkingClipboard.UI.ModernButton();
            this._chkJoinLines = new System.Windows.Forms.CheckBox();
            this._btnTheme = new TalkingClipboard.UI.ModernButton();
            this._chkWatchClipboard = new System.Windows.Forms.CheckBox();
            this._chkTopMost = new System.Windows.Forms.CheckBox();
            this._chkShowCopyToast = new System.Windows.Forms.CheckBox();
            this._chkAutoStart = new System.Windows.Forms.CheckBox();
            this._chkStartMinimized = new System.Windows.Forms.CheckBox();
            this._chkMinimizeToTray = new System.Windows.Forms.CheckBox();
            this._chkCloseToTray = new System.Windows.Forms.CheckBox();
            this._btnAbout = new TalkingClipboard.UI.ModernButton();
            this._lblVersion = new System.Windows.Forms.Label();
            this._lblSystemNote = new System.Windows.Forms.Label();

            this._topBar.SuspendLayout();
            this._logoBadge.SuspendLayout();
            this._hintBar.SuspendLayout();
            this._textCard.SuspendLayout();
            this._controlCard.SuspendLayout();
            this._statusBar.SuspendLayout();
            this._settingsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._knobRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._knobVolume)).BeginInit();
            this.SuspendLayout();

            // ---------------------------------------------------------------
            // 顶栏：品牌区 + 唯一的「设置」入口（帮助已并入「更多」菜单）
            // ---------------------------------------------------------------
            this._topBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._topBar.BackColor = System.Drawing.Color.White;
            this._topBar.Controls.Add(this._logoBadge);
            this._topBar.Controls.Add(this._titleLabel);
            this._topBar.Controls.Add(this._subtitleLabel);
            this._topBar.Controls.Add(this._btnSettings);
            this._topBar.Controls.Add(this._topBarLine);
            this._topBar.Location = new System.Drawing.Point(0, 0);
            this._topBar.Name = "_topBar";
            this._topBar.Size = new System.Drawing.Size(800, 56);
            this._topBar.TabIndex = 0;

            this._logoBadge.BackColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._logoBadge.BorderColor = System.Drawing.Color.Transparent;
            this._logoBadge.BorderWidth = 0;
            this._logoBadge.Controls.Add(this._logoText);
            this._logoBadge.CornerRadius = 9;
            this._logoBadge.FillColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._logoBadge.Location = new System.Drawing.Point(20, 12);
            this._logoBadge.Name = "_logoBadge";
            this._logoBadge.Size = new System.Drawing.Size(32, 32);
            this._logoBadge.TabIndex = 0;

            this._logoText.BackColor = System.Drawing.Color.Transparent;
            this._logoText.Dock = System.Windows.Forms.DockStyle.Fill;
            this._logoText.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._logoText.ForeColor = System.Drawing.Color.White;
            this._logoText.Location = new System.Drawing.Point(0, 0);
            this._logoText.Name = "_logoText";
            this._logoText.Size = new System.Drawing.Size(32, 32);
            this._logoText.TabIndex = 0;
            this._logoText.Text = "朗";
            this._logoText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this._titleLabel.AutoSize = true;
            this._titleLabel.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._titleLabel.ForeColor = System.Drawing.Color.FromArgb(31, 36, 48);
            this._titleLabel.Location = new System.Drawing.Point(62, 7);
            this._titleLabel.Name = "_titleLabel";
            this._titleLabel.Size = new System.Drawing.Size(66, 25);
            this._titleLabel.TabIndex = 1;
            this._titleLabel.Text = "话匣子";

            this._subtitleLabel.AutoSize = true;
            this._subtitleLabel.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._subtitleLabel.Location = new System.Drawing.Point(63, 32);
            this._subtitleLabel.Name = "_subtitleLabel";
            this._subtitleLabel.Size = new System.Drawing.Size(180, 16);
            this._subtitleLabel.TabIndex = 2;
            this._subtitleLabel.Text = "剪贴板文本朗读 · 让文字开口说话";

            // 「?」按钮已移除：入口不直观，帮助 / 关于统一收进「更多」菜单与 F1

            this._btnSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnSettings.CornerRadius = 8;
            this._btnSettings.Location = new System.Drawing.Point(688, 12);
            this._btnSettings.Name = "_btnSettings";
            this._btnSettings.Size = new System.Drawing.Size(96, 32);
            this._btnSettings.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnSettings.TabIndex = 4;
            this._btnSettings.Text = "设置 ▾";
            this._toolTips.SetToolTip(this._btnSettings, "打开设置菜单");
            this._btnSettings.Click += new System.EventHandler(this._btnSettings_Click);

            this._topBarLine.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._topBarLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._topBarLine.Location = new System.Drawing.Point(0, 55);
            this._topBarLine.Name = "_topBarLine";
            this._topBarLine.Size = new System.Drawing.Size(800, 1);
            this._topBarLine.TabIndex = 5;

            // ---------------------------------------------------------------
            // 快捷键提示条
            // ---------------------------------------------------------------
            this._hintBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._hintBar.BackColor = System.Drawing.Color.FromArgb(233, 238, 255);
            this._hintBar.Controls.Add(this._hintLabel);
            this._hintBar.Controls.Add(this._hintRight);
            this._hintBar.Location = new System.Drawing.Point(0, 56);
            this._hintBar.Name = "_hintBar";
            this._hintBar.Size = new System.Drawing.Size(800, 36);
            this._hintBar.TabIndex = 1;

            this._hintLabel.AutoSize = true;
            this._hintLabel.Font = new System.Drawing.Font("Microsoft YaHei", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._hintLabel.ForeColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._hintLabel.Location = new System.Drawing.Point(24, 9);
            this._hintLabel.Name = "_hintLabel";
            this._hintLabel.Size = new System.Drawing.Size(430, 18);
            this._hintLabel.TabIndex = 0;
            this._hintLabel.Text = "Ctrl+C 把文本复制到这里     ·     Ctrl+Alt+C 朗读当前文本";

            // 固定宽度的状态文字（不再是会随文字长度自适应、看起来像按钮的标签）
            this._hintRight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._hintRight.AutoSize = false;
            this._hintRight.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._hintRight.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._hintRight.Location = new System.Drawing.Point(600, 8);
            this._hintRight.Name = "_hintRight";
            this._hintRight.Size = new System.Drawing.Size(180, 20);
            this._hintRight.TabIndex = 1;
            this._hintRight.Text = "可用语音 —";
            this._hintRight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._toolTips.SetToolTip(this._hintRight, "当前系统已安装的可用语音数量（状态信息，不可点击）");

            // ---------------------------------------------------------------
            // 文本区卡片
            // ---------------------------------------------------------------
            this._textCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._textCard.BackColor = System.Drawing.Color.White;
            this._textCard.BorderColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._textCard.BorderWidth = 1;
            this._textCard.Controls.Add(this._placeholder);
            this._textCard.Controls.Add(this._charCount);
            this._textCard.Controls.Add(this.richText);
            this._textCard.CornerRadius = 14;
            this._textCard.FillColor = System.Drawing.Color.White;
            this._textCard.Location = new System.Drawing.Point(20, 104);
            this._textCard.Name = "_textCard";
            this._textCard.Size = new System.Drawing.Size(760, 348);
            this._textCard.TabIndex = 2;

            this.richText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.richText.BackColor = System.Drawing.Color.FromArgb(250, 251, 254);
            this.richText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richText.DetectUrls = false;
            this.richText.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richText.ForeColor = System.Drawing.Color.FromArgb(31, 36, 48);
            this.richText.HideSelection = false;
            this.richText.Location = new System.Drawing.Point(22, 18);
            this.richText.Name = "richText";
            this.richText.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richText.Size = new System.Drawing.Size(716, 296);
            this.richText.TabIndex = 0;
            this.richText.Text = "";
            this.richText.WordWrap = true;
            this.richText.TextChanged += new System.EventHandler(this.richText_TextChanged);

            this._placeholder.AutoSize = true;
            this._placeholder.BackColor = System.Drawing.Color.Transparent;
            this._placeholder.Font = new System.Drawing.Font("Microsoft YaHei", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._placeholder.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._placeholder.Location = new System.Drawing.Point(28, 26);
            this._placeholder.Name = "_placeholder";
            this._placeholder.Size = new System.Drawing.Size(300, 20);
            this._placeholder.TabIndex = 1;
            this._placeholder.Text = "在此查看复制的文本，也可以直接粘贴或编辑…";
            this._toolTips.SetToolTip(this._placeholder, "点击这里开始编辑，或直接 Ctrl+C 复制文本");
            this._placeholder.Click += new System.EventHandler(this._placeholder_Click);

            this._charCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._charCount.AutoSize = true;
            this._charCount.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._charCount.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._charCount.Location = new System.Drawing.Point(680, 318);
            this._charCount.Name = "_charCount";
            this._charCount.Size = new System.Drawing.Size(40, 16);
            this._charCount.TabIndex = 2;
            this._charCount.Text = "0 字";

            // ---------------------------------------------------------------
            // 控制面板：只保留操作，所有设置已迁入「设置」菜单
            // ---------------------------------------------------------------
            this._controlCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._controlCard.BackColor = System.Drawing.Color.White;
            this._controlCard.BorderColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._controlCard.BorderWidth = 1;
            this._controlCard.Controls.Add(this._btnSpeak);
            this._controlCard.Controls.Add(this._btnPauseRestart);
            this._controlCard.Controls.Add(this._btnStop);
            this._controlCard.Controls.Add(this._hotkeyHint);
            this._controlCard.Controls.Add(this._btnMore);
            this._controlCard.CornerRadius = 14;
            this._controlCard.FillColor = System.Drawing.Color.White;
            this._controlCard.Location = new System.Drawing.Point(20, 464);
            this._controlCard.Name = "_controlCard";
            this._controlCard.Size = new System.Drawing.Size(760, 76);
            this._controlCard.TabIndex = 3;

            this._btnSpeak.CornerRadius = 8;
            this._btnSpeak.Location = new System.Drawing.Point(16, 18);
            this._btnSpeak.Name = "_btnSpeak";
            this._btnSpeak.Size = new System.Drawing.Size(112, 40);
            this._btnSpeak.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Primary;
            this._btnSpeak.TabIndex = 0;
            this._btnSpeak.Text = "▶ 朗读";
            this._toolTips.SetToolTip(this._btnSpeak, "朗读当前文本（Ctrl+Alt+C / Ctrl+Enter）");
            this._btnSpeak.Click += new System.EventHandler(this._btnSpeak_Click);

            this._btnPauseRestart.CornerRadius = 8;
            this._btnPauseRestart.Location = new System.Drawing.Point(134, 18);
            this._btnPauseRestart.Name = "_btnPauseRestart";
            this._btnPauseRestart.Size = new System.Drawing.Size(96, 40);
            this._btnPauseRestart.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnPauseRestart.TabIndex = 1;
            this._btnPauseRestart.Text = "⏸ 暂停";
            this._toolTips.SetToolTip(this._btnPauseRestart, "暂停或继续朗读");
            this._btnPauseRestart.Click += new System.EventHandler(this._btnPauseRestart_Click);

            this._btnStop.CornerRadius = 8;
            this._btnStop.Location = new System.Drawing.Point(236, 18);
            this._btnStop.Name = "_btnStop";
            this._btnStop.Size = new System.Drawing.Size(96, 40);
            this._btnStop.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnStop.TabIndex = 2;
            this._btnStop.Text = "⏹ 停止";
            this._toolTips.SetToolTip(this._btnStop, "停止朗读（Esc）");
            this._btnStop.Click += new System.EventHandler(this._btnStop_Click);

            this._hotkeyHint.AutoSize = true;
            this._hotkeyHint.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._hotkeyHint.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._hotkeyHint.Location = new System.Drawing.Point(348, 29);
            this._hotkeyHint.Name = "_hotkeyHint";
            this._hotkeyHint.Size = new System.Drawing.Size(170, 17);
            this._hotkeyHint.TabIndex = 3;
            this._hotkeyHint.Text = "Ctrl+Alt+C 朗读当前文本";

            // 「更多」按钮：主界面只留这一个入口，文件操作与帮助都在二级菜单里
            this._btnMore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnMore.CornerRadius = 8;
            this._btnMore.Location = new System.Drawing.Point(628, 18);
            this._btnMore.Name = "_btnMore";
            this._btnMore.Size = new System.Drawing.Size(116, 40);
            this._btnMore.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnMore.TabIndex = 4;
            this._btnMore.Text = "⋯ 更多";
            this._toolTips.SetToolTip(this._btnMore, "打开文本文件、导出 MP3、关于话匣子");
            this._btnMore.Click += new System.EventHandler(this._btnMore_Click);

            // 「更多」二级菜单（配色在 MainFrm 里按主题刷新）
            this._moreMenu.Font = new System.Drawing.Font("Microsoft YaHei", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._moreMenu.Name = "_moreMenu";
            this._moreMenu.ShowImageMargin = false;
            this._moreMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this._miOpenFile,
                this._miSaveMp3,
                this._miMoreSep,
                this._miAbout});

            this._miOpenFile.Name = "_miOpenFile";
            this._miOpenFile.Text = "打开文本文件…";
            this._miOpenFile.Click += new System.EventHandler(this._btnOpenFile_Click);

            this._miSaveMp3.Name = "_miSaveMp3";
            this._miSaveMp3.Text = "导出为 MP3…";
            this._miSaveMp3.Click += new System.EventHandler(this._btnSaveAsWavFile_Click);

            this._miMoreSep.Name = "_miMoreSep";

            this._miAbout.Name = "_miAbout";
            this._miAbout.ShortcutKeyDisplayString = "F1";
            this._miAbout.Text = "关于话匣子";
            this._miAbout.Click += new System.EventHandler(this._btnAbout_Click);

            // ---------------------------------------------------------------
            // 状态栏
            // ---------------------------------------------------------------
            this._statusBar.BackColor = System.Drawing.Color.White;
            this._statusBar.Controls.Add(this._statusLabel);
            this._statusBar.Controls.Add(this._statusRight);
            this._statusBar.Controls.Add(this._statusLine);
            this._statusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._statusBar.Location = new System.Drawing.Point(0, 552);
            this._statusBar.Name = "_statusBar";
            this._statusBar.Size = new System.Drawing.Size(800, 28);
            this._statusBar.TabIndex = 4;

            this._statusLabel.AutoSize = true;
            this._statusLabel.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._statusLabel.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._statusLabel.Location = new System.Drawing.Point(20, 6);
            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Size = new System.Drawing.Size(60, 17);
            this._statusLabel.TabIndex = 0;
            this._statusLabel.Text = "●  就绪";

            this._statusRight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._statusRight.AutoSize = true;
            this._statusRight.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._statusRight.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._statusRight.Location = new System.Drawing.Point(720, 6);
            this._statusRight.Name = "_statusRight";
            this._statusRight.Size = new System.Drawing.Size(60, 16);
            this._statusRight.TabIndex = 1;
            this._statusRight.Text = "语音：—";

            this._statusLine.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._statusLine.Dock = System.Windows.Forms.DockStyle.Top;
            this._statusLine.Location = new System.Drawing.Point(0, 0);
            this._statusLine.Name = "_statusLine";
            this._statusLine.Size = new System.Drawing.Size(800, 1);
            this._statusLine.TabIndex = 2;

            // ---------------------------------------------------------------
            // 「设置」二级菜单面板：双列五组，宽 540 × 高 384
            // ---------------------------------------------------------------
            this._settingsPanel.BackColor = System.Drawing.Color.White;
            this._settingsPanel.BorderColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._settingsPanel.BorderWidth = 1;
            this._settingsPanel.CornerRadius = 14;
            this._settingsPanel.FillColor = System.Drawing.Color.White;
            this._settingsPanel.Controls.Add(this._settingsHeader);
            this._settingsPanel.Controls.Add(this._settingsSubtitle);
            this._settingsPanel.Controls.Add(this._btnCloseSettings);
            this._settingsPanel.Controls.Add(this._settingsSep0);
            this._settingsPanel.Controls.Add(this._secVoice);
            this._settingsPanel.Controls.Add(this._comboVoices);
            this._settingsPanel.Controls.Add(this._btnPreview);
            this._settingsPanel.Controls.Add(this._chkAutoVoice);
            this._settingsPanel.Controls.Add(this._settingsSep1);
            this._settingsPanel.Controls.Add(this._secSpeech);
            this._settingsPanel.Controls.Add(this._lblSpeed);
            this._settingsPanel.Controls.Add(this._knobRate);
            this._settingsPanel.Controls.Add(this._lblRateValue);
            this._settingsPanel.Controls.Add(this._lblVolume);
            this._settingsPanel.Controls.Add(this._knobVolume);
            this._settingsPanel.Controls.Add(this._lblVolumeValue);
            this._settingsPanel.Controls.Add(this._settingsSep2);
            this._settingsPanel.Controls.Add(this._btnAbout);
            this._settingsPanel.Controls.Add(this._lblVersion);
            this._settingsPanel.Controls.Add(this._secDisplay);
            this._settingsPanel.Controls.Add(this._lblFont);
            this._settingsPanel.Controls.Add(this._btnFont12);
            this._settingsPanel.Controls.Add(this._btnFont16);
            this._settingsPanel.Controls.Add(this._btnFont20);
            this._settingsPanel.Controls.Add(this._btnFont24);
            this._settingsPanel.Controls.Add(this._chkJoinLines);
            this._settingsPanel.Controls.Add(this._btnTheme);
            this._settingsPanel.Controls.Add(this._settingsSep3);
            this._settingsPanel.Controls.Add(this._secBehavior);
            this._settingsPanel.Controls.Add(this._chkWatchClipboard);
            this._settingsPanel.Controls.Add(this._chkTopMost);
            this._settingsPanel.Controls.Add(this._chkShowCopyToast);
            this._settingsPanel.Controls.Add(this._settingsSep4);
            this._settingsPanel.Controls.Add(this._secSystem);
            this._settingsPanel.Controls.Add(this._chkAutoStart);
            this._settingsPanel.Controls.Add(this._chkStartMinimized);
            this._settingsPanel.Controls.Add(this._chkMinimizeToTray);
            this._settingsPanel.Controls.Add(this._chkCloseToTray);
            this._settingsPanel.Controls.Add(this._settingsSep5);
            this._settingsPanel.Controls.Add(this._lblSystemNote);
            this._settingsPanel.Location = new System.Drawing.Point(0, 0);
            this._settingsPanel.Name = "_settingsPanel";
            this._settingsPanel.Size = new System.Drawing.Size(540, 384);
            this._settingsPanel.TabIndex = 0;

            // 面板头部
            this._settingsHeader.AutoSize = true;
            this._settingsHeader.BackColor = System.Drawing.Color.Transparent;
            this._settingsHeader.Font = new System.Drawing.Font("Microsoft YaHei", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._settingsHeader.ForeColor = System.Drawing.Color.FromArgb(31, 36, 48);
            this._settingsHeader.Location = new System.Drawing.Point(20, 10);
            this._settingsHeader.Name = "_settingsHeader";
            this._settingsHeader.Size = new System.Drawing.Size(54, 23);
            this._settingsHeader.TabIndex = 0;
            this._settingsHeader.Text = "设置";

            this._settingsSubtitle.AutoSize = true;
            this._settingsSubtitle.BackColor = System.Drawing.Color.Transparent;
            this._settingsSubtitle.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._settingsSubtitle.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._settingsSubtitle.Location = new System.Drawing.Point(20, 38);
            this._settingsSubtitle.Name = "_settingsSubtitle";
            this._settingsSubtitle.Size = new System.Drawing.Size(120, 16);
            this._settingsSubtitle.TabIndex = 1;
            this._settingsSubtitle.Text = "所有更改会自动保存";

            this._btnCloseSettings.CornerRadius = 6;
            this._btnCloseSettings.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnCloseSettings.Location = new System.Drawing.Point(496, 12);
            this._btnCloseSettings.Name = "_btnCloseSettings";
            this._btnCloseSettings.Size = new System.Drawing.Size(28, 26);
            this._btnCloseSettings.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Text;
            this._btnCloseSettings.TabIndex = 2;
            this._btnCloseSettings.Text = "×";
            this._toolTips.SetToolTip(this._btnCloseSettings, "收起设置菜单（Esc）");
            this._btnCloseSettings.Click += new System.EventHandler(this._btnCloseSettings_Click);

            this._settingsSep0.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._settingsSep0.Location = new System.Drawing.Point(20, 62);
            this._settingsSep0.Name = "_settingsSep0";
            this._settingsSep0.Size = new System.Drawing.Size(500, 1);
            this._settingsSep0.TabIndex = 3;

            // ---------------- 左列：语音 ----------------
            this._secVoice.AutoSize = true;
            this._secVoice.BackColor = System.Drawing.Color.Transparent;
            this._secVoice.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._secVoice.ForeColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._secVoice.Location = new System.Drawing.Point(20, 72);
            this._secVoice.Name = "_secVoice";
            this._secVoice.Size = new System.Drawing.Size(40, 17);
            this._secVoice.TabIndex = 4;
            this._secVoice.Text = "语音";

            this._comboVoices.BackColor = System.Drawing.Color.White;
            this._comboVoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._comboVoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._comboVoices.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._comboVoices.ForeColor = System.Drawing.Color.FromArgb(31, 36, 48);
            this._comboVoices.Location = new System.Drawing.Point(20, 96);
            this._comboVoices.Name = "_comboVoices";
            this._comboVoices.Size = new System.Drawing.Size(240, 26);
            this._comboVoices.TabIndex = 5;
            this._toolTips.SetToolTip(this._comboVoices, "选择朗读使用的语音");
            this._comboVoices.SelectionChangeCommitted += new System.EventHandler(this._comboVoices_SelectionChangeCommitted);

            this._btnPreview.CornerRadius = 6;
            this._btnPreview.Location = new System.Drawing.Point(20, 130);
            this._btnPreview.Name = "_btnPreview";
            this._btnPreview.Size = new System.Drawing.Size(100, 30);
            this._btnPreview.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnPreview.TabIndex = 6;
            this._btnPreview.Text = "试听语音";
            this._toolTips.SetToolTip(this._btnPreview, "用当前选中的语音试听一小段");
            this._btnPreview.Click += new System.EventHandler(this._btnPreview_Click);

            this._chkAutoVoice.AutoSize = true;
            this._chkAutoVoice.BackColor = System.Drawing.Color.Transparent;
            this._chkAutoVoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkAutoVoice.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkAutoVoice.Location = new System.Drawing.Point(128, 135);
            this._chkAutoVoice.Name = "_chkAutoVoice";
            this._chkAutoVoice.Size = new System.Drawing.Size(126, 20);
            this._chkAutoVoice.TabIndex = 7;
            this._chkAutoVoice.Text = "按语言自动选语音";
            this._toolTips.SetToolTip(this._chkAutoVoice, "根据文本中的中文 / 英文自动切换语音");
            this._chkAutoVoice.CheckedChanged += new System.EventHandler(this._chkAutoVoice_CheckedChanged);

            this._settingsSep1.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._settingsSep1.Location = new System.Drawing.Point(20, 170);
            this._settingsSep1.Name = "_settingsSep1";
            this._settingsSep1.Size = new System.Drawing.Size(240, 1);
            this._settingsSep1.TabIndex = 8;

            // ---------------- 左列：朗读 ----------------
            this._secSpeech.AutoSize = true;
            this._secSpeech.BackColor = System.Drawing.Color.Transparent;
            this._secSpeech.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._secSpeech.ForeColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._secSpeech.Location = new System.Drawing.Point(20, 180);
            this._secSpeech.Name = "_secSpeech";
            this._secSpeech.Size = new System.Drawing.Size(40, 17);
            this._secSpeech.TabIndex = 9;
            this._secSpeech.Text = "朗读";

            this._lblSpeed.AutoSize = true;
            this._lblSpeed.BackColor = System.Drawing.Color.Transparent;
            this._lblSpeed.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblSpeed.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._lblSpeed.Location = new System.Drawing.Point(20, 206);
            this._lblSpeed.Name = "_lblSpeed";
            this._lblSpeed.Size = new System.Drawing.Size(32, 17);
            this._lblSpeed.TabIndex = 10;
            this._lblSpeed.Text = "语速";

            this._knobRate.AutoSize = false;
            this._knobRate.BackColor = System.Drawing.Color.White;
            this._knobRate.Location = new System.Drawing.Point(58, 202);
            this._knobRate.Maximum = 10;
            this._knobRate.Minimum = 0;
            this._knobRate.Name = "_knobRate";
            this._knobRate.Size = new System.Drawing.Size(160, 30);
            this._knobRate.TabIndex = 11;
            this._knobRate.TickStyle = System.Windows.Forms.TickStyle.None;
            this._knobRate.Value = 5;
            this._knobRate.ValueChanged += new System.EventHandler(this._knobRate_ValueChanged);

            this._lblRateValue.AutoSize = true;
            this._lblRateValue.BackColor = System.Drawing.Color.Transparent;
            this._lblRateValue.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblRateValue.ForeColor = System.Drawing.Color.FromArgb(31, 36, 48);
            this._lblRateValue.Location = new System.Drawing.Point(222, 206);
            this._lblRateValue.Name = "_lblRateValue";
            this._lblRateValue.Size = new System.Drawing.Size(16, 17);
            this._lblRateValue.TabIndex = 12;
            this._lblRateValue.Text = "0";

            this._lblVolume.AutoSize = true;
            this._lblVolume.BackColor = System.Drawing.Color.Transparent;
            this._lblVolume.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblVolume.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._lblVolume.Location = new System.Drawing.Point(20, 240);
            this._lblVolume.Name = "_lblVolume";
            this._lblVolume.Size = new System.Drawing.Size(32, 17);
            this._lblVolume.TabIndex = 13;
            this._lblVolume.Text = "音量";

            this._knobVolume.AutoSize = false;
            this._knobVolume.BackColor = System.Drawing.Color.White;
            this._knobVolume.Location = new System.Drawing.Point(58, 236);
            this._knobVolume.Maximum = 200;
            this._knobVolume.Minimum = 0;
            this._knobVolume.Name = "_knobVolume";
            this._knobVolume.Size = new System.Drawing.Size(160, 30);
            this._knobVolume.TabIndex = 14;
            this._knobVolume.TickStyle = System.Windows.Forms.TickStyle.None;
            this._knobVolume.Value = 100;
            this._toolTips.SetToolTip(this._knobVolume, "100% 是语音引擎上限；继续往右会对合成音频做数字放大（最高 2 倍，自动防削波）");
            this._knobVolume.ValueChanged += new System.EventHandler(this._knobVolume_ValueChanged);

            this._lblVolumeValue.AutoSize = true;
            this._lblVolumeValue.BackColor = System.Drawing.Color.Transparent;
            this._lblVolumeValue.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblVolumeValue.ForeColor = System.Drawing.Color.FromArgb(31, 36, 48);
            this._lblVolumeValue.Location = new System.Drawing.Point(222, 240);
            this._lblVolumeValue.Name = "_lblVolumeValue";
            this._lblVolumeValue.Size = new System.Drawing.Size(40, 17);
            this._lblVolumeValue.TabIndex = 15;
            this._lblVolumeValue.Text = "100%";

            this._settingsSep2.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._settingsSep2.Location = new System.Drawing.Point(20, 272);
            this._settingsSep2.Name = "_settingsSep2";
            this._settingsSep2.Size = new System.Drawing.Size(240, 1);
            this._settingsSep2.TabIndex = 16;

            this._btnAbout.CornerRadius = 6;
            this._btnAbout.Location = new System.Drawing.Point(20, 288);
            this._btnAbout.Name = "_btnAbout";
            this._btnAbout.Size = new System.Drawing.Size(96, 30);
            this._btnAbout.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnAbout.TabIndex = 17;
            this._btnAbout.Text = "关于";
            this._toolTips.SetToolTip(this._btnAbout, "查看版本、快捷键与技术信息");
            this._btnAbout.Click += new System.EventHandler(this._btnAbout_Click);

            this._lblVersion.AutoSize = true;
            this._lblVersion.BackColor = System.Drawing.Color.Transparent;
            this._lblVersion.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblVersion.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._lblVersion.Location = new System.Drawing.Point(20, 326);
            this._lblVersion.Name = "_lblVersion";
            this._lblVersion.Size = new System.Drawing.Size(150, 16);
            this._lblVersion.TabIndex = 18;
            this._lblVersion.Text = "v1.0.0.0 · .NET 4.5";

            // ---------------- 右列：显示 ----------------
            this._secDisplay.AutoSize = true;
            this._secDisplay.BackColor = System.Drawing.Color.Transparent;
            this._secDisplay.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._secDisplay.ForeColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._secDisplay.Location = new System.Drawing.Point(280, 72);
            this._secDisplay.Name = "_secDisplay";
            this._secDisplay.Size = new System.Drawing.Size(40, 17);
            this._secDisplay.TabIndex = 19;
            this._secDisplay.Text = "显示";

            this._lblFont.AutoSize = true;
            this._lblFont.BackColor = System.Drawing.Color.Transparent;
            this._lblFont.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblFont.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._lblFont.Location = new System.Drawing.Point(280, 98);
            this._lblFont.Name = "_lblFont";
            this._lblFont.Size = new System.Drawing.Size(32, 17);
            this._lblFont.TabIndex = 20;
            this._lblFont.Text = "字号";

            this._btnFont12.CornerRadius = 6;
            this._btnFont12.Location = new System.Drawing.Point(322, 92);
            this._btnFont12.Name = "_btnFont12";
            this._btnFont12.Size = new System.Drawing.Size(38, 30);
            this._btnFont12.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnFont12.TabIndex = 21;
            this._btnFont12.Text = "12";
            this._btnFont12.Click += new System.EventHandler(this.FontButton_Click);

            this._btnFont16.CornerRadius = 6;
            this._btnFont16.Location = new System.Drawing.Point(364, 92);
            this._btnFont16.Name = "_btnFont16";
            this._btnFont16.Size = new System.Drawing.Size(38, 30);
            this._btnFont16.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Primary;
            this._btnFont16.TabIndex = 22;
            this._btnFont16.Text = "16";
            this._btnFont16.Click += new System.EventHandler(this.FontButton_Click);

            this._btnFont20.CornerRadius = 6;
            this._btnFont20.Location = new System.Drawing.Point(406, 92);
            this._btnFont20.Name = "_btnFont20";
            this._btnFont20.Size = new System.Drawing.Size(38, 30);
            this._btnFont20.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnFont20.TabIndex = 23;
            this._btnFont20.Text = "20";
            this._btnFont20.Click += new System.EventHandler(this.FontButton_Click);

            this._btnFont24.CornerRadius = 6;
            this._btnFont24.Location = new System.Drawing.Point(448, 92);
            this._btnFont24.Name = "_btnFont24";
            this._btnFont24.Size = new System.Drawing.Size(38, 30);
            this._btnFont24.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnFont24.TabIndex = 24;
            this._btnFont24.Text = "24";
            this._btnFont24.Click += new System.EventHandler(this.FontButton_Click);

            this._chkJoinLines.AutoSize = true;
            this._chkJoinLines.BackColor = System.Drawing.Color.Transparent;
            this._chkJoinLines.Checked = true;
            this._chkJoinLines.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkJoinLines.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkJoinLines.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkJoinLines.Location = new System.Drawing.Point(280, 132);
            this._chkJoinLines.Name = "_chkJoinLines";
            this._chkJoinLines.Size = new System.Drawing.Size(84, 20);
            this._chkJoinLines.TabIndex = 25;
            this._chkJoinLines.Text = "自动排版";
            this._toolTips.SetToolTip(this._chkJoinLines, "自动整理段落，并让朗读不被排版换行打断");
            this._chkJoinLines.CheckedChanged += new System.EventHandler(this._chkJoinLines_CheckedChanged);

            this._btnTheme.CornerRadius = 6;
            this._btnTheme.Location = new System.Drawing.Point(386, 126);
            this._btnTheme.Name = "_btnTheme";
            this._btnTheme.Size = new System.Drawing.Size(134, 30);
            this._btnTheme.Style = TalkingClipboard.UI.ModernButton.ButtonStyle.Secondary;
            this._btnTheme.TabIndex = 26;
            this._btnTheme.Text = "切换到深色";
            this._toolTips.SetToolTip(this._btnTheme, "在浅色与深色主题之间切换");
            this._btnTheme.Click += new System.EventHandler(this._btnTheme_Click);

            this._settingsSep3.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._settingsSep3.Location = new System.Drawing.Point(280, 166);
            this._settingsSep3.Name = "_settingsSep3";
            this._settingsSep3.Size = new System.Drawing.Size(240, 1);
            this._settingsSep3.TabIndex = 27;

            // ---------------- 右列：行为 ----------------
            this._secBehavior.AutoSize = true;
            this._secBehavior.BackColor = System.Drawing.Color.Transparent;
            this._secBehavior.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._secBehavior.ForeColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._secBehavior.Location = new System.Drawing.Point(280, 176);
            this._secBehavior.Name = "_secBehavior";
            this._secBehavior.Size = new System.Drawing.Size(40, 17);
            this._secBehavior.TabIndex = 28;
            this._secBehavior.Text = "行为";

            this._chkWatchClipboard.AutoSize = true;
            this._chkWatchClipboard.BackColor = System.Drawing.Color.Transparent;
            this._chkWatchClipboard.Checked = true;
            this._chkWatchClipboard.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkWatchClipboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkWatchClipboard.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkWatchClipboard.Location = new System.Drawing.Point(280, 202);
            this._chkWatchClipboard.Name = "_chkWatchClipboard";
            this._chkWatchClipboard.Size = new System.Drawing.Size(102, 20);
            this._chkWatchClipboard.TabIndex = 29;
            this._chkWatchClipboard.Text = "监听剪贴板";
            this._toolTips.SetToolTip(this._chkWatchClipboard, "Ctrl+C 时把文本同步到文本区；关闭后不再自动同步");
            this._chkWatchClipboard.CheckedChanged += new System.EventHandler(this._chkWatchClipboard_CheckedChanged);

            this._chkTopMost.AutoSize = true;
            this._chkTopMost.BackColor = System.Drawing.Color.Transparent;
            this._chkTopMost.Checked = true;
            this._chkTopMost.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkTopMost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkTopMost.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkTopMost.Location = new System.Drawing.Point(396, 202);
            this._chkTopMost.Name = "_chkTopMost";
            this._chkTopMost.Size = new System.Drawing.Size(78, 20);
            this._chkTopMost.TabIndex = 30;
            this._chkTopMost.Text = "窗口置顶";
            this._toolTips.SetToolTip(this._chkTopMost, "让窗口始终显示在其他窗口之上");
            this._chkTopMost.CheckedChanged += new System.EventHandler(this._chkTopMost_CheckedChanged);

            this._chkShowCopyToast.AutoSize = true;
            this._chkShowCopyToast.BackColor = System.Drawing.Color.Transparent;
            this._chkShowCopyToast.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkShowCopyToast.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkShowCopyToast.Location = new System.Drawing.Point(280, 228);
            this._chkShowCopyToast.Name = "_chkShowCopyToast";
            this._chkShowCopyToast.Size = new System.Drawing.Size(114, 20);
            this._chkShowCopyToast.TabIndex = 31;
            this._chkShowCopyToast.Text = "复制后气泡提示";
            this._toolTips.SetToolTip(this._chkShowCopyToast, "复制文本后从托盘弹出一条提示（不发出声音）");
            this._chkShowCopyToast.CheckedChanged += new System.EventHandler(this._chkShowCopyToast_CheckedChanged);

            this._settingsSep4.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._settingsSep4.Location = new System.Drawing.Point(280, 256);
            this._settingsSep4.Name = "_settingsSep4";
            this._settingsSep4.Size = new System.Drawing.Size(240, 1);
            this._settingsSep4.TabIndex = 32;

            // ---------------- 右列：系统 / 启动 ----------------
            this._secSystem.AutoSize = true;
            this._secSystem.BackColor = System.Drawing.Color.Transparent;
            this._secSystem.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._secSystem.ForeColor = System.Drawing.Color.FromArgb(79, 107, 237);
            this._secSystem.Location = new System.Drawing.Point(280, 266);
            this._secSystem.Name = "_secSystem";
            this._secSystem.Size = new System.Drawing.Size(40, 17);
            this._secSystem.TabIndex = 33;
            this._secSystem.Text = "系统";

            this._chkAutoStart.AutoSize = true;
            this._chkAutoStart.BackColor = System.Drawing.Color.Transparent;
            this._chkAutoStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkAutoStart.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkAutoStart.Location = new System.Drawing.Point(280, 292);
            this._chkAutoStart.Name = "_chkAutoStart";
            this._chkAutoStart.Size = new System.Drawing.Size(102, 20);
            this._chkAutoStart.TabIndex = 34;
            this._chkAutoStart.Text = "开机自动运行";
            this._toolTips.SetToolTip(this._chkAutoStart, "登录 Windows 后自动在后台启动（写入当前用户的启动项）");
            this._chkAutoStart.CheckedChanged += new System.EventHandler(this._chkAutoStart_CheckedChanged);

            this._chkStartMinimized.AutoSize = true;
            this._chkStartMinimized.BackColor = System.Drawing.Color.Transparent;
            this._chkStartMinimized.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkStartMinimized.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkStartMinimized.Location = new System.Drawing.Point(396, 292);
            this._chkStartMinimized.Name = "_chkStartMinimized";
            this._chkStartMinimized.Size = new System.Drawing.Size(102, 20);
            this._chkStartMinimized.TabIndex = 35;
            this._chkStartMinimized.Text = "启动时最小化";
            this._toolTips.SetToolTip(this._chkStartMinimized, "启动时不显示主窗口，直接驻留系统托盘");
            this._chkStartMinimized.CheckedChanged += new System.EventHandler(this._chkStartMinimized_CheckedChanged);

            this._chkMinimizeToTray.AutoSize = true;
            this._chkMinimizeToTray.BackColor = System.Drawing.Color.Transparent;
            this._chkMinimizeToTray.Checked = true;
            this._chkMinimizeToTray.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkMinimizeToTray.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkMinimizeToTray.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkMinimizeToTray.Location = new System.Drawing.Point(280, 318);
            this._chkMinimizeToTray.Name = "_chkMinimizeToTray";
            this._chkMinimizeToTray.Size = new System.Drawing.Size(102, 20);
            this._chkMinimizeToTray.TabIndex = 36;
            this._chkMinimizeToTray.Text = "最小化到托盘";
            this._toolTips.SetToolTip(this._chkMinimizeToTray, "点击最小化按钮时收进托盘，而不是留在任务栏");
            this._chkMinimizeToTray.CheckedChanged += new System.EventHandler(this._chkMinimizeToTray_CheckedChanged);

            this._chkCloseToTray.AutoSize = true;
            this._chkCloseToTray.BackColor = System.Drawing.Color.Transparent;
            this._chkCloseToTray.Checked = true;
            this._chkCloseToTray.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkCloseToTray.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chkCloseToTray.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._chkCloseToTray.Location = new System.Drawing.Point(396, 318);
            this._chkCloseToTray.Name = "_chkCloseToTray";
            this._chkCloseToTray.Size = new System.Drawing.Size(102, 20);
            this._chkCloseToTray.TabIndex = 37;
            this._chkCloseToTray.Text = "关闭时到托盘";
            this._toolTips.SetToolTip(this._chkCloseToTray, "点击关闭按钮时收进托盘；需要退出请用托盘右键菜单");
            this._chkCloseToTray.CheckedChanged += new System.EventHandler(this._chkCloseToTray_CheckedChanged);

            this._settingsSep5.BackColor = System.Drawing.Color.FromArgb(227, 232, 240);
            this._settingsSep5.Location = new System.Drawing.Point(280, 346);
            this._settingsSep5.Name = "_settingsSep5";
            this._settingsSep5.Size = new System.Drawing.Size(240, 1);
            this._settingsSep5.TabIndex = 38;

            this._lblSystemNote.AutoSize = false;
            this._lblSystemNote.BackColor = System.Drawing.Color.Transparent;
            this._lblSystemNote.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblSystemNote.ForeColor = System.Drawing.Color.FromArgb(122, 132, 153);
            this._lblSystemNote.Location = new System.Drawing.Point(280, 354);
            this._lblSystemNote.Name = "_lblSystemNote";
            this._lblSystemNote.Size = new System.Drawing.Size(240, 16);
            this._lblSystemNote.TabIndex = 39;
            this._lblSystemNote.Text = "托盘右键菜单可彻底退出程序";

            // ---------------------------------------------------------------
            // 主窗体
            // ---------------------------------------------------------------
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 251);
            this.ClientSize = new System.Drawing.Size(800, 580);
            this.Controls.Add(this._statusBar);
            this.Controls.Add(this._controlCard);
            this.Controls.Add(this._textCard);
            this.Controls.Add(this._hintBar);
            this.Controls.Add(this._topBar);
            this.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(780, 520);
            this.Name = "MainFrm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "话匣子";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrm_FormClosing);
            this.Load += new System.EventHandler(this.MainFrm_Load);
            this.Move += new System.EventHandler(this.MainFrm_PositionChanged);
            this.Resize += new System.EventHandler(this.MainFrm_Resize);

            this._statusBar.ResumeLayout(false);
            this._statusBar.PerformLayout();
            this._controlCard.ResumeLayout(false);
            this._controlCard.PerformLayout();
            this._textCard.ResumeLayout(false);
            this._textCard.PerformLayout();
            this._hintBar.ResumeLayout(false);
            this._hintBar.PerformLayout();
            this._logoBadge.ResumeLayout(false);
            this._topBar.ResumeLayout(false);
            this._topBar.PerformLayout();
            this._settingsPanel.ResumeLayout(false);
            this._settingsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._knobRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._knobVolume)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _topBar;
        private TalkingClipboard.UI.RoundedPanel _logoBadge;
        private System.Windows.Forms.Label _logoText;
        private System.Windows.Forms.Label _titleLabel;
        private System.Windows.Forms.Label _subtitleLabel;
        private System.Windows.Forms.Panel _topBarLine;
        private TalkingClipboard.UI.ModernButton _btnSettings;
        private System.Windows.Forms.ToolTip _toolTips;
        private System.Windows.Forms.ContextMenuStrip _moreMenu;
        private System.Windows.Forms.ToolStripMenuItem _miOpenFile;
        private System.Windows.Forms.ToolStripMenuItem _miSaveMp3;
        private System.Windows.Forms.ToolStripSeparator _miMoreSep;
        private System.Windows.Forms.ToolStripMenuItem _miAbout;
        private System.Windows.Forms.Panel _hintBar;
        private System.Windows.Forms.Label _hintLabel;
        private System.Windows.Forms.Label _hintRight;
        private TalkingClipboard.UI.RoundedPanel _textCard;
        private System.Windows.Forms.RichTextBox richText;
        private System.Windows.Forms.Label _placeholder;
        private System.Windows.Forms.Label _charCount;
        private TalkingClipboard.UI.RoundedPanel _controlCard;
        private TalkingClipboard.UI.ModernButton _btnSpeak;
        private TalkingClipboard.UI.ModernButton _btnPauseRestart;
        private TalkingClipboard.UI.ModernButton _btnStop;
        private System.Windows.Forms.Label _hotkeyHint;
        private TalkingClipboard.UI.ModernButton _btnMore;
        private System.Windows.Forms.Panel _statusBar;
        private System.Windows.Forms.Panel _statusLine;
        private System.Windows.Forms.Label _statusLabel;
        private System.Windows.Forms.Label _statusRight;

        private TalkingClipboard.UI.SettingsPanel _settingsPanel;
        private System.Windows.Forms.Label _settingsHeader;
        private System.Windows.Forms.Label _settingsSubtitle;
        private TalkingClipboard.UI.ModernButton _btnCloseSettings;
        private System.Windows.Forms.Panel _settingsSep0;
        private System.Windows.Forms.Panel _settingsSep1;
        private System.Windows.Forms.Panel _settingsSep2;
        private System.Windows.Forms.Panel _settingsSep3;
        private System.Windows.Forms.Panel _settingsSep4;
        private System.Windows.Forms.Panel _settingsSep5;
        private System.Windows.Forms.Label _secVoice;
        private System.Windows.Forms.Label _secSpeech;
        private System.Windows.Forms.Label _secDisplay;
        private System.Windows.Forms.Label _secBehavior;
        private System.Windows.Forms.Label _secSystem;
        private System.Windows.Forms.Label _lblVersion;
        private System.Windows.Forms.Label _lblSystemNote;

        private System.Windows.Forms.ComboBox _comboVoices;
        private TalkingClipboard.UI.ModernButton _btnPreview;
        private System.Windows.Forms.CheckBox _chkAutoVoice;
        private System.Windows.Forms.Label _lblSpeed;
        private System.Windows.Forms.TrackBar _knobRate;
        private System.Windows.Forms.Label _lblRateValue;
        private System.Windows.Forms.Label _lblVolume;
        private System.Windows.Forms.TrackBar _knobVolume;
        private System.Windows.Forms.Label _lblVolumeValue;
        private System.Windows.Forms.Label _lblFont;
        private TalkingClipboard.UI.ModernButton _btnFont12;
        private TalkingClipboard.UI.ModernButton _btnFont16;
        private TalkingClipboard.UI.ModernButton _btnFont20;
        private TalkingClipboard.UI.ModernButton _btnFont24;
        private System.Windows.Forms.CheckBox _chkJoinLines;
        private TalkingClipboard.UI.ModernButton _btnTheme;
        private System.Windows.Forms.CheckBox _chkWatchClipboard;
        private System.Windows.Forms.CheckBox _chkTopMost;
        private System.Windows.Forms.CheckBox _chkShowCopyToast;
        private System.Windows.Forms.CheckBox _chkAutoStart;
        private System.Windows.Forms.CheckBox _chkStartMinimized;
        private System.Windows.Forms.CheckBox _chkMinimizeToTray;
        private System.Windows.Forms.CheckBox _chkCloseToTray;
        private TalkingClipboard.UI.ModernButton _btnAbout;
    }
}
