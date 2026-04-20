using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoCaT.DataFlow
{
    /// <summary>
    /// 协议业务映射器注册表（启动期组装）。
    /// </summary>
    public class ProtocolDataMapperRegistry
    {
        private readonly Dictionary<string, IProtocolDataMapper> _mappers =
            new Dictionary<string, IProtocolDataMapper>(StringComparer.OrdinalIgnoreCase);

        public ProtocolDataMapperRegistry Register(IProtocolDataMapper mapper)
        {
            if (mapper == null || string.IsNullOrWhiteSpace(mapper.ProtocolName))
            {
                return this;
            }

            _mappers[mapper.ProtocolName] = mapper;
            return this;
        }

        public IReadOnlyList<IProtocolDataMapper> GetAll()
        {
            return _mappers.Values.ToList();
        }

        public static ProtocolDataMapperRegistry CreateDefault()
        {
            return new ProtocolDataMapperRegistry()
                .Register(new Protocol5150DataMapper())
                .Register(new Protocol330AB1HDataMapper());
        }
    }
}
