using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoCaT.Communications
{
    public class TransportRegistry : IDisposable
    {
        private readonly Dictionary<TransportKind, ITransportChannel> _channels =
            new Dictionary<TransportKind, ITransportChannel>();

        public event EventHandler ChannelsChanged;

        public void Register(ITransportChannel channel)
        {
            if (channel == null)
            {
                return;
            }

            if (_channels.TryGetValue(channel.Kind, out ITransportChannel oldChannel))
            {
                oldChannel.StatusChanged -= Channel_StatusChanged;
            }

            _channels[channel.Kind] = channel;
            channel.StatusChanged += Channel_StatusChanged;
            ChannelsChanged?.Invoke(this, EventArgs.Empty);
        }

        public ITransportChannel GetChannel(TransportKind kind)
        {
            return _channels.TryGetValue(kind, out ITransportChannel channel) ? channel : null;
        }

        public IReadOnlyList<ITransportChannel> GetAllChannels()
        {
            return _channels.Values.ToList();
        }

        public IReadOnlyList<ITransportChannel> GetConnectedChannels()
        {
            return _channels.Values.Where(c => c.IsConnected).ToList();
        }

        public IReadOnlyCollection<int> GetConnectedCanTargets()
        {
            ITransportChannel can = GetChannel(TransportKind.Can);
            return can?.GetOpenedTargets()?.ToArray() ?? Array.Empty<int>();
        }

        public void NotifyChannelsChanged()
        {
            ChannelsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void Channel_StatusChanged(object sender, TransportChannelStatusChangedEventArgs e)
        {
            ChannelsChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            foreach (ITransportChannel channel in _channels.Values)
            {
                channel.StatusChanged -= Channel_StatusChanged;
                channel.Dispose();
            }

            _channels.Clear();
        }
    }
}
