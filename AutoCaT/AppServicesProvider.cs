using System;

namespace AutoCaT
{
    /// <summary>
    /// 应用服务提供入口，允许后续替换为测试或不同启动配置。
    /// </summary>
    public static class AppServicesProvider
    {
        private static readonly object _syncRoot = new object();
        private static IAppServices _current;

        public static IAppServices Current
        {
            get
            {
                if (_current == null)
                {
                    throw new InvalidOperationException("AppServicesProvider 未配置。请在程序启动时调用 Configure。");
                }

                return _current;
            }
        }

        public static void Configure(IAppServices services)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            lock (_syncRoot)
            {
                _current = services;
            }
        }
    }
}
