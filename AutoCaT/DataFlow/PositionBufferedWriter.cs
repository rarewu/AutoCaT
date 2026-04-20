using System;
using System.Collections.Generic;

namespace AutoCaT.DataFlow
{
    public class PositionBufferedWriter
    {
        private readonly List<string> _lines;

        public PositionBufferedWriter()
        {
            _lines = new List<string>(128);
            LastFlushUtc = DateTime.UtcNow;
        }

        public DateTime LastFlushUtc { get; private set; }
        public int Count => _lines.Count;

        public void Append(RawFrameData frame)
        {
            _lines.Add(FormatFrame(frame));
        }

        public bool ShouldFlush(DateTime nowUtc, int lineThreshold, TimeSpan flushInterval)
        {
            return _lines.Count >= lineThreshold || (nowUtc - LastFlushUtc) >= flushInterval;
        }

        public List<string> Drain()
        {
            var drained = new List<string>(_lines);
            _lines.Clear();
            LastFlushUtc = DateTime.UtcNow;
            return drained;
        }

        private static string FormatFrame(RawFrameData frame)
        {
            return ToHex(frame.RawData);
        }

        private static string ToHex(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                return string.Empty;
            }

            var chars = new char[data.Length * 3 - 1];
            int index = 0;
            for (int i = 0; i < data.Length; i++)
            {
                byte b = data[i];
                chars[index++] = GetHexNibble((byte)(b >> 4));
                chars[index++] = GetHexNibble((byte)(b & 0x0F));
                if (i != data.Length - 1)
                {
                    chars[index++] = ' ';
                }
            }
            return new string(chars);
        }

        private static char GetHexNibble(byte value)
        {
            return (char)(value < 10 ? '0' + value : 'A' + (value - 10));
        }
    }
}
