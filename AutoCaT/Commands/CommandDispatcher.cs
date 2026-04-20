using System;
using System.Collections.Generic;
using System.Linq;
using AutoCaT.Communications;
using AutoCaT.Protocols;

namespace AutoCaT.Commands
{
    public class CommandDispatcher : ICommandDispatcher
    {
        private readonly IAppServices _services;
        private readonly ProductCommandProviderFactory _providerFactory;

        public CommandDispatcher(IAppServices services, ProductCommandProviderFactory providerFactory = null)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _providerFactory = providerFactory ?? new ProductCommandProviderFactory();
        }

        public CommandDispatchResult Dispatch(
            TransportKind transportKind,
            string protocolName,
            ProductBatchCommand command,
            ProductCommandBuildOptions options,
            Action<string> logger = null)
        {
            ITransportChannel channel = _services.TransportRegistry?.GetChannel(transportKind);
            if (channel == null)
            {
                throw new InvalidOperationException($"未找到通信通道: {transportKind}");
            }

            IReadOnlyList<int> openedTargets = channel.GetOpenedTargets();
            if (openedTargets == null || openedTargets.Count == 0)
            {
                throw new InvalidOperationException($"未检测到已打开的{channel.DisplayName}设备，请先打开至少一个设备。");
            }

            ProtocolManager protocolManager = _services.ProtocolManager;
            if (protocolManager == null)
            {
                throw new InvalidOperationException("协议管理器未初始化。");
            }

            ApplyProtocolToTargets(protocolManager, openedTargets, protocolName);
            IProductCommandProvider provider = _providerFactory.GetProvider(protocolName);
            if (provider == null)
            {
                throw new InvalidOperationException($"协议 {protocolName} 未匹配到命令提供器。");
            }

            List<ProductCommandFrame> frames = provider.BuildFrames(protocolName, protocolManager, command, options);
            if (frames == null || frames.Count == 0)
            {
                throw new InvalidOperationException($"协议 {protocolName} 未实现命令 {command}。");
            }

            logger?.Invoke($"开始发送命令: transport={channel.DisplayName}, protocol={protocolName}, targets={openedTargets.Count}");

            int success = 0;
            int fail = 0;
            foreach (int target in openedTargets)
            {
                foreach (ProductCommandFrame frame in frames)
                {
                    bool ok = channel.Send(new TransportPacket
                    {
                        Address = frame.CanId,
                        Payload = frame.Payload,
                        Description = frame.Description
                    }, target);

                    if (ok)
                    {
                        success++;
                        logger?.Invoke($"目标{target + 1}发送成功: {frame.Description}");
                    }
                    else
                    {
                        fail++;
                        logger?.Invoke($"目标{target + 1}发送失败: {frame.Description}");
                    }
                }
            }

            return new CommandDispatchResult
            {
                SuccessCount = success,
                FailureCount = fail,
                TargetCount = openedTargets.Count
            };
        }

        private static void ApplyProtocolToTargets(ProtocolManager manager, IEnumerable<int> targets, string protocolName)
        {
            if (manager == null || string.IsNullOrWhiteSpace(protocolName))
            {
                return;
            }

            foreach (int target in targets.Distinct())
            {
                manager.SetDeviceProtocol(target, protocolName);
            }
        }
    }
}
