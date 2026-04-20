using System;
using System.Collections.Generic;

namespace AutoCaT.Communications
{
  
    public interface ICommunicator : IDisposable
    {
        string CommunicationType { get; }
        bool IsConnected { get; }
        bool[] DeviceConnected { get; }
        
        event EventHandler<DataReceivedEventArgs> DataReceived;
        event EventHandler<ConnectionStatusEventArgs> ConnectionStatusChanged;
        event EventHandler<ErrorEventArgs> ErrorOccurred;
        
        bool Connect(Dictionary<string, object> parameters = null);
        bool Disconnect();
        bool SendData(byte[] data);
        bool SendFrame(uint canId, byte[] data, int? deviceIndex = null);
        bool SendCommand(byte commandId, byte[] parameters = null);
        List<byte[]> GetAvailableChannels();
    }

    public class DataReceivedEventArgs : EventArgs
    {
        public byte[] RawData { get; set; }
        public int ChannelIndex { get; set; }
        public int DeviceIndex { get; set; }
        public uint CanId { get; set; }
        public DateTime Timestamp { get; set; }
        public Dictionary<string, object> AdditionalInfo { get; set; }
    }

    public class ConnectionStatusEventArgs : EventArgs
    {
        public bool IsConnected { get; set; }
        public string Message { get; set; }
        public int DeviceIndex { get; set; }
    }

    public class ErrorEventArgs : EventArgs
    {
        public Exception Exception { get; set; }
        public string ErrorMessage { get; set; }
        public int DeviceIndex { get; set; }
    }
}
