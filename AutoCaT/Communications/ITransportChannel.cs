using System;
using System.Collections.Generic;

namespace AutoCaT.Communications
{
    public enum TransportKind
    {
        Can,
        Serial
    }

    public class TransportPacket
    {
        public uint Address { get; set; }
        public byte[] Payload { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class TransportChannelStatusChangedEventArgs : EventArgs
    {
        public bool IsConnected { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public interface ITransportChannel : IDisposable
    {
        string Id { get; }
        string DisplayName { get; }
        TransportKind Kind { get; }
        bool IsConnected { get; }

        event EventHandler<TransportChannelStatusChangedEventArgs> StatusChanged;

        bool Connect(Dictionary<string, object> parameters = null);
        bool Disconnect(Dictionary<string, object> parameters = null);
        bool Send(TransportPacket packet, int? targetIndex = null);
        IReadOnlyList<int> GetOpenedTargets();
    }
}
