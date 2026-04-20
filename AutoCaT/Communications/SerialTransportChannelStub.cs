using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoCaT.Communications
{
    public class SerialTransportChannelStub : ITransportChannel
    {
        private bool _isConnected;
        private readonly HashSet<int> _openedTargets = new HashSet<int>();

        public SerialTransportChannelStub(string id = "serial-primary", string displayName = "Serial")
        {
            Id = id;
            DisplayName = displayName;
            Kind = TransportKind.Serial;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public TransportKind Kind { get; }
        public bool IsConnected => _isConnected;

        public event EventHandler<TransportChannelStatusChangedEventArgs> StatusChanged;

        public bool Connect(Dictionary<string, object> parameters = null)
        {
            int targetIndex = ResolveTargetIndex(parameters);
            if (targetIndex < 0 || targetIndex > 5)
            {
                targetIndex = 0;
            }

            _openedTargets.Add(targetIndex);
            _isConnected = _openedTargets.Count > 0;
            RaiseStatusChanged($"串口Stub通道{targetIndex + 1}已连接");
            return true;
        }

        public bool Disconnect(Dictionary<string, object> parameters = null)
        {
            if (parameters != null && parameters.TryGetValue("targetIndex", out object value) && value != null)
            {
                if (int.TryParse(value.ToString(), out int target))
                {
                    _openedTargets.Remove(target);
                }
            }
            else
            {
                _openedTargets.Clear();
            }

            _isConnected = _openedTargets.Count > 0;
            RaiseStatusChanged(_isConnected ? "串口Stub部分通道保持连接" : "串口Stub已断开");
            return true;
        }

        public bool Send(TransportPacket packet, int? targetIndex = null)
        {
            return _isConnected && packet?.Payload != null && packet.Payload.Length > 0;
        }

        public IReadOnlyList<int> GetOpenedTargets()
        {
            return _openedTargets.OrderBy(i => i).ToList();
        }

        private static int ResolveTargetIndex(Dictionary<string, object> parameters)
        {
            if (parameters == null)
            {
                return 0;
            }

            if (parameters.TryGetValue("targetIndex", out object target) &&
                target != null &&
                int.TryParse(target.ToString(), out int idx))
            {
                return idx;
            }

            return 0;
        }

        private void RaiseStatusChanged(string message)
        {
            StatusChanged?.Invoke(this, new TransportChannelStatusChangedEventArgs
            {
                IsConnected = _isConnected,
                Message = message
            });
        }

        public void Dispose()
        {
        }
    }
}
