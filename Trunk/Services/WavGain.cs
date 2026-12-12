using System;

namespace TalkingClipboard.Services
{
    /// <summary>
    /// 对 SAPI 生成的 16-bit PCM WAV 做数字增益。
    ///
    /// 为什么需要它：SpeechSynthesizer.Volume 的取值范围是 0~100，100 已经是语音引擎的
    /// 硬上限，属性本身不可能再调大；而不少系统自带语音（尤其是旧版中文语音）合成出来的
    /// 电平本来就偏低。想更响，只能把采样点本身放大。
    ///
    /// 放大前会先扫描整段峰值：若按用户指定倍数放大后会削波，就把实际增益压到不削波的
    /// 最大值，避免爆音。解析失败或非 16-bit PCM 时原样返回，绝不抛异常。
    /// </summary>
    internal static class WavGain
    {
        private sealed class WavInfo
        {
            public int Channels;
            public int SampleRate;
            public int BitsPerSample;
            public int DataOffset;
            public int DataLength;
        }

        private static int ReadI16(byte[] b, int o)
        {
            return (short)(b[o] | (b[o + 1] << 8));
        }

        private static int ReadI32(byte[] b, int o)
        {
            return b[o] | (b[o + 1] << 8) | (b[o + 2] << 16) | (b[o + 3] << 24);
        }

        private static void WriteI32(byte[] b, int o, int v)
        {
            b[o] = (byte)(v & 0xFF);
            b[o + 1] = (byte)((v >> 8) & 0xFF);
            b[o + 2] = (byte)((v >> 16) & 0xFF);
            b[o + 3] = (byte)((v >> 24) & 0xFF);
        }

        /// <summary>遍历 RIFF chunk 找到 fmt 与 data；不是可识别的 PCM WAV 时返回 null</summary>
        private static WavInfo Parse(byte[] wav)
        {
            if (wav == null || wav.Length < 44) return null;
            if (wav[0] != (byte)'R' || wav[1] != (byte)'I' || wav[2] != (byte)'F' || wav[3] != (byte)'F') return null;
            if (wav[8] != (byte)'W' || wav[9] != (byte)'A' || wav[10] != (byte)'V' || wav[11] != (byte)'E') return null;

            WavInfo info = new WavInfo();
            bool hasFmt = false;
            int p = 12;
            while (p + 8 <= wav.Length)
            {
                int size = ReadI32(wav, p + 4);
                int data = p + 8;
                if (size < 0 || data > wav.Length || size > wav.Length - data) break;

                if (wav[p] == (byte)'f' && wav[p + 1] == (byte)'m' && wav[p + 2] == (byte)'t' && wav[p + 3] == (byte)' ')
                {
                    if (size < 16) return null;
                    info.Channels = ReadI16(wav, data + 2);
                    info.SampleRate = ReadI32(wav, data + 4);
                    info.BitsPerSample = ReadI16(wav, data + 14);
                    hasFmt = true;
                }
                else if (wav[p] == (byte)'d' && wav[p + 1] == (byte)'a' && wav[p + 2] == (byte)'t' && wav[p + 3] == (byte)'a')
                {
                    info.DataOffset = data;
                    // 有些 SAPI 版本在关闭输出前不回填 data size，此时以实际剩余字节为准
                    int remain = wav.Length - data;
                    info.DataLength = (size > 0 && size <= remain) ? size : remain;
                    info.DataLength -= info.DataLength % 2;   // 只处理完整的 16-bit 采样
                    return hasFmt ? info : null;
                }

                // RIFF chunk 按偶数字节对齐
                p = data + size + (size & 1);
                if (p <= 12) break;
            }
            return null;
        }

        /// <summary>音频总时长（秒）；无法解析时返回 0</summary>
        public static double Duration(byte[] wav)
        {
            WavInfo i = Parse(wav);
            if (i == null || i.SampleRate <= 0 || i.Channels <= 0 || i.BitsPerSample != 16) return 0;
            return (double)i.DataLength / (2 * i.Channels) / i.SampleRate;
        }

        /// <summary>按 gain 放大采样点并返回新的 WAV 字节数组</summary>
        public static byte[] Apply(byte[] wav, double gain)
        {
            if (gain <= 1.0001) return wav;
            WavInfo i = Parse(wav);
            if (i == null || i.BitsPerSample != 16 || i.DataLength < 2) return wav;

            int count = i.DataLength / 2;
            int peak = 0;
            for (int n = 0; n < count; n++)
            {
                int s = ReadI16(wav, i.DataOffset + n * 2);
                if (s < 0) s = -s;             // int 足够容纳 -(-32768)
                if (s > peak) peak = s;
            }
            if (peak == 0) return wav;

            // 留一点余量（30000 而不是 32767），避免不同设备解码时的轻微过冲
            double effective = Math.Min(gain, 30000.0 / peak);
            if (effective <= 1.0001) return wav;

            byte[] result = (byte[])wav.Clone();
            for (int n = 0; n < count; n++)
            {
                int o = i.DataOffset + n * 2;
                double v = ReadI16(wav, o) * effective;
                int s = (int)Math.Round(v);
                if (s > 32767) s = 32767;
                if (s < -32768) s = -32768;
                result[o] = (byte)(s & 0xFF);
                result[o + 1] = (byte)((s >> 8) & 0xFF);
            }
            return result;
        }

        /// <summary>从 seconds 处切出后半段并重建 WAV 头，用于暂停后继续播放</summary>
        public static byte[] SliceFrom(byte[] wav, double seconds)
        {
            WavInfo i = Parse(wav);
            if (i == null || i.BitsPerSample != 16 || i.SampleRate <= 0 || i.Channels <= 0) return wav;

            int block = 2 * i.Channels;
            long start = (long)(seconds * i.SampleRate) * block;
            if (start < 0) start = 0;
            if (start >= i.DataLength) start = i.DataLength - block;
            if (start < 0) start = 0;
            start -= start % block;

            int prefix = i.DataOffset;          // data chunk 之前的所有字节（含 RIFF / fmt 头）
            int newData = i.DataLength - (int)start;
            if (newData <= 0) return wav;

            byte[] result = new byte[prefix + newData];
            Array.Copy(wav, 0, result, 0, prefix);
            Array.Copy(wav, i.DataOffset + (int)start, result, prefix, newData);

            WriteI32(result, 4, result.Length - 8);
            WriteI32(result, i.DataOffset - 4, newData);   // data chunk 的 size 字段
            return result;
        }
    }
}
