using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoCaT.Protocols
{
    /// <summary>
    /// IMU协议管理器
    /// </summary>
    public class ProtocolManager
    {
        private readonly Dictionary<string, IProtocol> _protocols;
        private readonly List<IProtocol> _protocolList;
        private IProtocol _currentProtocol;
        private readonly Dictionary<int, string> _deviceProtocols;

        public event EventHandler<ProtocolData> DataReceived;

        public ProtocolManager()
            : this(null)
        {
        }

        public ProtocolManager(IEnumerable<IProtocol> protocols)
        {
            _protocols = new Dictionary<string, IProtocol>();
            _protocolList = new List<IProtocol>();
            _deviceProtocols = new Dictionary<int, string>();

            IEnumerable<IProtocol> sourceProtocols = protocols ?? ProtocolRegistry.CreateDefault().GetAll();
            foreach (IProtocol protocol in sourceProtocols)
            {
                RegisterProtocol(protocol);
            }

            _currentProtocol = _protocolList.FirstOrDefault();
            string defaultProtocolName = _currentProtocol?.ProtocolName ?? "5150";

            for (int i = 0; i < 3; i++)
            {
                _deviceProtocols[i] = defaultProtocolName;
            }
        }

        public void RegisterProtocol(IProtocol protocol)
        {
            if (!_protocols.ContainsKey(protocol.ProtocolName))
            {
                _protocols.Add(protocol.ProtocolName, protocol);
                _protocolList.Add(protocol);
            }
        }

        public IProtocol GetProtocol(string protocolName)
        {
            return _protocols.ContainsKey(protocolName) ? _protocols[protocolName] : null;
        }

        public List<IProtocol> GetAllProtocols()
        {
            return new List<IProtocol>(_protocolList);
        }

        public List<string> GetAllProtocolNames()
        {
            return new List<string>(_protocols.Keys);
        }

        public IProtocol CurrentProtocol
        {
            get { return _currentProtocol; }
            set { _currentProtocol = value; }
        }

        public string GetDeviceProtocol(int deviceIndex)
        {
            if (_deviceProtocols.ContainsKey(deviceIndex))
            {
                return _deviceProtocols[deviceIndex];
            }
            return "5150";
        }

        public void SetDeviceProtocol(int deviceIndex, string protocolName)
        {
            if (_protocols.ContainsKey(protocolName))
            {
                _deviceProtocols[deviceIndex] = protocolName;
            }
        }

        public ProtocolData ParseFrame(byte[] frameData)
        {
            foreach (var protocol in _protocolList)
            {
                if (protocol.CanParseFrame(frameData))
                {
                    var data = protocol.ParseFrame(frameData);
                    if (data != null)
                    {
                        OnDataReceived(data);
                        return data;
                    }
                }
            }
            return null;
        }

        public ProtocolData ParseFrame(int deviceIndex, byte[] frameData)
        {
            string protocolName = GetDeviceProtocol(deviceIndex);
            var protocol = GetProtocol(protocolName);
            if (protocol != null && protocol.CanParseFrame(frameData))
            {
                var data = protocol.ParseFrame(frameData);
                if (data != null)
                {
                    OnDataReceived(data);
                    return data;
                }
            }
            return null;
        }

        public byte[] BuildCommand(ProtocolCommandType commandType, Dictionary<string, object> parameters = null)
        {
            if (_currentProtocol != null)
            {
                return _currentProtocol.BuildCommand(commandType, parameters);
            }
            return null;
        }

        public byte[] BuildCommand(string protocolName, ProtocolCommandType commandType, Dictionary<string, object> parameters = null)
        {
            var protocol = GetProtocol(protocolName);
            if (protocol != null)
            {
                return protocol.BuildCommand(commandType, parameters);
            }
            return null;
        }

        protected virtual void OnDataReceived(ProtocolData data)
        {
            DataReceived?.Invoke(this, data);
        }
    }
}
