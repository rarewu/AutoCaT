using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AutoCaT.DataFlow
{
    public class TxtDataFileWriter : IDisposable
    {
        private readonly string _filePath;
        private readonly StreamWriter _streamWriter;
        private bool _disposed = false;
        private readonly object _lock = new object();

        public TxtDataFileWriter(string filePath)
        {
            _filePath = filePath;
            _streamWriter = new StreamWriter(filePath, false, Encoding.UTF8, 8192);
        }

        public void WriteFrame(DateTime timestamp, byte deviceIndex, byte channelIndex, uint canId, byte[] rawData)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TxtDataFileWriter));

            lock (_lock)
            {
                string rawDataHex = BitConverter.ToString(rawData).Replace("-", " ");

                string line = rawDataHex;
                _streamWriter.WriteLine(line);
            }
        }

        public void WriteLines(IEnumerable<string> lines)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TxtDataFileWriter));
            if (lines == null)
            {
                return;
            }

            lock (_lock)
            {
                foreach (var line in lines)
                {
                    _streamWriter.WriteLine(line);
                }
            }
        }

        public void Flush()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TxtDataFileWriter));
            
            lock (_lock)
            {
                _streamWriter.Flush();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                _streamWriter?.Close();
            }

            _disposed = true;
        }

        ~TxtDataFileWriter()
        {
            Dispose(false);
        }
    }
}
