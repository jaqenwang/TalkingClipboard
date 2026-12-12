using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace TalkingClipboard.Services
{
    /// <summary>
    /// 音量超过 100% 时使用的「增强播放」通道。
    ///
    /// 流程：用独立的 SpeechSynthesizer 把整段文本合成到内存 WAV → WavGain 放大采样点 →
    /// SoundPlayer 播放。播放进度由 WinForms Timer 驱动高亮；暂停时记住已播秒数，
    /// 恢复时从该处切出剩余 PCM 续播。全部在内存完成，不产生临时文件。
    ///
    /// 音量 ≤ 100% 时主窗体完全不走这里，原来的实时朗读（逐词高亮、暂停/继续、
    /// SpeakProgress 事件）保持原样，因此默认设置下零回归。
    /// </summary>
    internal sealed class BoostPlayback
    {
        private readonly Action<double> _onProgress;    // 参数：0~1 的播放进度
        private readonly Action _onCompleted;
        private readonly Timer _timer;

        private SpeechSynthesizer _synth;
        private SoundPlayer _player;
        private byte[] _wav;
        private double _duration;
        private double _offset;                        // 暂停前累计播放的秒数
        private Stopwatch _watch;
        private bool _active;
        private bool _paused;
        private string _voice;
        private int _rate;

        public bool IsPlaying { get { return _active && !_paused; } }
        public bool IsPaused { get { return _active && _paused; } }
        public bool IsActive { get { return _active; } }

        public BoostPlayback(Action<double> onProgress, Action onCompleted)
        {
            _onProgress = onProgress;
            _onCompleted = onCompleted;
            _timer = new Timer();                      // Tick 在 UI 线程，可直接更新高亮
            _timer.Interval = 90;
            _timer.Tick += Timer_Tick;
        }

        /// <summary>让增强通道与主窗体当前选中的语音、语速保持一致</summary>
        public void Configure(string voiceName, int rate)
        {
            _voice = voiceName;
            _rate = rate;
        }

        /// <summary>返回 false 表示增强通道不可用，调用方应回退到原来的实时朗读</summary>
        public bool Start(string text, double gain)
        {
            StopCore();
            if (string.IsNullOrWhiteSpace(text)) return false;

            try
            {
                if (_synth == null) _synth = new SpeechSynthesizer();
                if (!string.IsNullOrEmpty(_voice))
                {
                    try { _synth.SelectVoice(_voice); } catch { }
                }
                _synth.Rate = _rate;
                _synth.Volume = 100;                  // 引擎本身拉满，其余交给采样点增益

                using (MemoryStream ms = new MemoryStream())
                {
                    _synth.SetOutputToWaveStream(ms);
                    _synth.Speak(text);               // 同步合成，不经过扬声器
                    _synth.SetOutputToDefaultAudioDevice();
                    _wav = WavGain.Apply(ms.ToArray(), gain);
                }

                _duration = WavGain.Duration(_wav);
                if (_duration <= 0.05) { StopCore(); return false; }

                PlayFrom(0);
                return _active;
            }
            catch
            {
                StopCore();
                try { if (_synth != null) _synth.SetOutputToDefaultAudioDevice(); } catch { }
                return false;
            }
        }

        private void PlayFrom(double seconds)
        {
            try
            {
                // 续播时先释放上一段的播放器，避免 SoundPlayer 句柄累积
                if (_player != null)
                {
                    try { _player.Stop(); _player.Dispose(); } catch { }
                    _player = null;
                }

                byte[] data = seconds > 0.05 ? WavGain.SliceFrom(_wav, seconds) : _wav;
                SoundPlayer p = new SoundPlayer(new MemoryStream(data));
                p.Load();                              // 先同步载入，避免首播延迟

                _player = p;
                _offset = seconds;
                _watch = Stopwatch.StartNew();
                _player.Play();                        // 异步播放，由 Timer 判定结束
                _active = true;
                _paused = false;
                _timer.Start();
            }
            catch
            {
                _active = false;
                _paused = false;
                _timer.Stop();
            }
        }

        public void Pause()
        {
            if (!IsPlaying) return;
            double cur = _offset + (_watch != null ? _watch.Elapsed.TotalSeconds : 0);
            if (_watch != null) _watch.Stop();
            _timer.Stop();
            try { if (_player != null) _player.Stop(); } catch { }
            _offset = Math.Min(cur, _duration);
            _paused = true;
        }

        public void Resume()
        {
            if (!IsPaused) return;
            PlayFrom(_offset);
        }

        public void Stop()
        {
            StopCore();
        }

        private void StopCore()
        {
            _timer.Stop();
            _active = false;
            _paused = false;
            try
            {
                if (_player != null)
                {
                    _player.Stop();
                    _player.Dispose();
                }
            }
            catch { }
            _player = null;
            _watch = null;
            _wav = null;
            _offset = 0;
            _duration = 0;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!IsPlaying) return;
            double cur = _offset + (_watch != null ? _watch.Elapsed.TotalSeconds : 0);
            if (cur >= _duration)
            {
                StopCore();
                if (_onCompleted != null) _onCompleted();
                return;
            }
            if (_onProgress != null) _onProgress(cur / _duration);
        }

        public void Dispose()
        {
            StopCore();
            try { _timer.Dispose(); } catch { }
            try
            {
                if (_synth != null)
                {
                    _synth.Dispose();
                    _synth = null;
                }
            }
            catch { }
        }
    }
}
