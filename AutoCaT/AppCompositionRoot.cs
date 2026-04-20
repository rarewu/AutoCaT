using System;
using AutoCaT.DataFlow;
using AutoCaT.Power;
using AutoCaT.Protocols;
using AutoCaT.UI.TopArea;

namespace AutoCaT
{
    /// <summary>
    /// 应用组合根：统一配置协议与业务映射注册。
    /// </summary>
    public static class AppCompositionRoot
    {
        private static Func<IPowerControlService> _powerControlServiceFactory =
            () => new TcpPowerControlService(new PowerServiceOptions());
        private static Func<IPowerRealtimeSource> _powerSourceFactory =
            () => new TcpPowerRealtimeSource(CreatePowerControlService());
        private static Func<ITopAreaBusinessContextSource> _businessContextSourceFactory = () => new DefaultTopAreaBusinessContextSource();

        public static void Configure()
        {
            ServiceManager.ConfigureProtocolRegistryFactory(() =>
                new ProtocolRegistry()
                    .Register(new Protocol5150())
                    .Register(new Protocol330AB1H()));

            ServiceManager.ConfigureMapperRegistryFactory(() =>
                new ProtocolDataMapperRegistry()
                    .Register(new Protocol5150DataMapper())
                    .Register(new Protocol330AB1HDataMapper()));
        }

        public static void ConfigurePowerSourceFactory(Func<IPowerRealtimeSource> powerSourceFactory)
        {
            _powerSourceFactory = powerSourceFactory ?? (() => new DefaultPowerRealtimeSource());
        }

        public static void ConfigurePowerControlServiceFactory(Func<IPowerControlService> powerControlServiceFactory)
        {
            _powerControlServiceFactory = powerControlServiceFactory ?? (() => new TcpPowerControlService(new PowerServiceOptions()));
        }

        public static IPowerControlService CreatePowerControlService()
        {
            return _powerControlServiceFactory?.Invoke() ?? new TcpPowerControlService(new PowerServiceOptions());
        }

        public static IPowerRealtimeSource CreateTopAreaPowerSource()
        {
            return _powerSourceFactory?.Invoke() ?? new DefaultPowerRealtimeSource();
        }

        public static void ConfigureBusinessContextSourceFactory(Func<ITopAreaBusinessContextSource> businessContextSourceFactory)
        {
            _businessContextSourceFactory = businessContextSourceFactory ?? (() => new DefaultTopAreaBusinessContextSource());
        }

        public static ITopAreaBusinessContextSource CreateTopAreaBusinessContextSource()
        {
            return _businessContextSourceFactory?.Invoke() ?? new DefaultTopAreaBusinessContextSource();
        }
    }
}
