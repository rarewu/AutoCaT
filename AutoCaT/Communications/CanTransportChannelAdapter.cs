using System;
using System.Collections.Generic;

namespace AutoCaT.Communications
{
    public class CanTransportChannelAdapter : ITransportChannel
    {
        private ICommunicator _communicator;

        public CanTransportChannelAdapter(ICommunicator communicator)
        {
            Id = "can-primary";
            DisplayName = "CAN";
            Kind = TransportKind.Can;
            SetCommunicator(communicator);
        }

        public string Id { get; }
        public string DisplayName { get; }
        public TransportKind Kind { get; }
        public bool IsConnected => _communicator?.IsConnected == true;

        public event EventHandler<TransportChannelStatusChangedEventArgs> StatusChanged;

        public void SetCommunicator(ICommunicator communicator)
        {
            if (_communicator == communicator)
            {
                return;
            }

            if (_communicator != null)
            {
                _communicator.ConnectionStatusChanged -= Communicator_ConnectionStatusChanged;
            }

            _communicator = communicator;
            if (_communicator != null)
            {
                _communicator.ConnectionStatusChanged += Communicator_ConnectionStatusChanged;
            }

            RaiseStatusChanged(IsConnected, "CAN通信实例已更新");
        }

        public bool Connect(Dictionary<string, object> parameters = null)
        {
            return _communicator?.Connect(parameters) == true;
        }

        public bool Disconnect(Dictionary<string, object> parameters = null)
        {
            return _communicator?.Disconnect() == true;
        }

        public bool Send(TransportPacket packet, int? targetIndex = null)
        {
            if (_communicator == null || packet?.Payload == null)
            {
                return false;
            }

            return _communicator.SendFrame(packet.Address, packet.Payload, targetIndex);
        }

        public IReadOnlyList<int> GetOpenedTargets()
        {
            var result = new List<int>();
            if (_communicator?.DeviceConnected == null)
            {
                return result;
            }

            for (int i = 0; i < _communicator.DeviceConnected.Length; i++)
            {
                if (_communicator.DeviceConnected[i])
                {
                    result.Add(i);
                }
            }

            return result;
        }

        private void Communicator_ConnectionStatusChanged(object sender, ConnectionStatusEventArgs e)
        {
            RaiseStatusChanged(e?.IsConnected ?? IsConnected, e?.Message ?? "CAN连接状态变更");
        }

        private void RaiseStatusChanged(bool connected, string message)
        {
            StatusChanged?.Invoke(this, new TransportChannelStatusChangedEventArgs
            {
                IsConnected = connected,
                Message = message ?? string.Empty
            });
        }

        public void Dispose()
        {
            if (_communicator != null)
            {
                _communicator.ConnectionStatusChanged -= Communicator_ConnectionStatusChanged;
            }
        }
    }
}
