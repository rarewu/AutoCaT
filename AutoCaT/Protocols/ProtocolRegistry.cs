using System.Collections.Generic;
using System.Linq;

namespace AutoCaT.Protocols
{
    /// <summary>
    /// 协议实现注册表（启动期组装）。
    /// </summary>
    public class ProtocolRegistry
    {
        private readonly Dictionary<string, IProtocol> _protocols =
            new Dictionary<string, IProtocol>(System.StringComparer.OrdinalIgnoreCase);

        public ProtocolRegistry Register(IProtocol protocol)
        {
            if (protocol == null || string.IsNullOrWhiteSpace(protocol.ProtocolName))
            {
                return this;
            }

            _protocols[protocol.ProtocolName] = protocol;
            return this;
        }

        public IReadOnlyList<IProtocol> GetAll()
        {
            return _protocols.Values.ToList();
        }

        public static ProtocolRegistry CreateDefault()
        {
            return new ProtocolRegistry()
                .Register(new Protocol5150())
                .Register(new Protocol330AB1H());
        }
    }
}
