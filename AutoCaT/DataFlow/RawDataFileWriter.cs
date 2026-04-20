using System;
using System.IO;

namespace AutoCaT.DataFlow
{
    public class RawDataFileWriter : IDisposable
    {
        private readonly string _filePath;
        private readonly FileStream _fileStream;
        private readonly BinaryWriter _binaryWriter;
        private bool _disposed = false;

        public RawDataFileWriter(string filePath)
        {
            _filePath = filePath;
            _fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read, 8192, FileOptions.WriteThrough);
            _binaryWriter = new BinaryWriter(_fileStream);
            WriteFileHeader();
        }

        private void WriteFileHeader()
        {
            _binaryWriter.Write(new byte[] { 0x43, 0x41, 0x4E, 0x46 });
            _binaryWriter.Write((ushort)0x0100);
            _binaryWriter.Write(DateTime.Now.Ticks);
            _binaryWriter.Write(new byte[22]);
        }

        public void WriteFrame(DateTime timestamp, byte deviceIndex, byte channelIndex, uint canId, byte[] rawData)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(RawDataFileWriter));

            _binaryWriter.Write(timestamp.Ticks);
            _binaryWriter.Write(deviceIndex);
            _binaryWriter.Write(channelIndex);
            _binaryWriter.Write(canId);
            _binaryWriter.Write((byte)rawData.Length);
            _binaryWriter.Write(rawData);
        }

        public void Flush()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(RawDataFileWriter));
            _binaryWriter.Flush();
            _fileStream.Flush(true);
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
                _binaryWriter?.Close();
                _fileStream?.Close();
            }

            _disposed = true;
        }

        ~RawDataFileWriter()
        {
            Dispose(false);
        }
    }
}
