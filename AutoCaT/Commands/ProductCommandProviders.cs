using System;
using System.Collections.Generic;
using AutoCaT.Protocols;

namespace AutoCaT.Commands
{
    public enum ProductBatchCommand
    {
        ReadSn,
        SaveConfig,
        SwitchFrame
    }

    public class ProductCommandBuildOptions
    {
        public uint CanId { get; set; } = 0x400;
        public string SwitchFrameType { get; set; } = "CF";
    }

    public class ProductCommandFrame
    {
        public uint CanId { get; set; }
        public byte[] Payload { get; set; }
        public string Description { get; set; }
    }

    public interface IProductCommandProvider
    {
        bool CanHandle(string protocolName);
        List<ProductCommandFrame> BuildFrames(string protocolName, ProtocolManager protocolManager, ProductBatchCommand command, ProductCommandBuildOptions options);
    }

    public class GenericProductCommandProvider : IProductCommandProvider
    {
        public bool CanHandle(string protocolName)
        {
            return !string.IsNullOrWhiteSpace(protocolName);
        }

        public List<ProductCommandFrame> BuildFrames(string protocolName, ProtocolManager protocolManager, ProductBatchCommand command, ProductCommandBuildOptions options)
        {
            var result = new List<ProductCommandFrame>();
            if (protocolManager == null || string.IsNullOrWhiteSpace(protocolName))
            {
                return result;
            }

            ProtocolCommandType protocolCommandType;
            Dictionary<string, object> parameters = null;
            switch (command)
            {
                case ProductBatchCommand.ReadSn:
                    protocolCommandType = ProtocolCommandType.ReadSNBroadcast;
                    break;
                case ProductBatchCommand.SaveConfig:
                    protocolCommandType = ProtocolCommandType.SaveConfig;
                    break;
                case ProductBatchCommand.SwitchFrame:
                    protocolCommandType = ProtocolCommandType.SwitchFrame;
                    parameters = new Dictionary<string, object>
                    {
                        ["FrameType"] = string.Equals(options?.SwitchFrameType, "8B", StringComparison.OrdinalIgnoreCase) ? "8B" : "CF"
                    };
                    break;
                default:
                    return result;
            }

            byte[] commandPayload = protocolManager.BuildCommand(protocolName, protocolCommandType, parameters);
            if (commandPayload == null || commandPayload.Length == 0)
            {
                return result;
            }

            result.Add(new ProductCommandFrame
            {
                CanId = options?.CanId ?? 0x400,
                Payload = commandPayload,
                Description = $"{protocolName}-{command}"
            });
            return result;
        }
    }

    public class ProductCommandProviderFactory
    {
        private readonly List<IProductCommandProvider> _providers;

        public ProductCommandProviderFactory()
        {
            _providers = new List<IProductCommandProvider>
            {
                new GenericProductCommandProvider()
            };
        }

        public IProductCommandProvider GetProvider(string protocolName)
        {
            foreach (var provider in _providers)
            {
                if (provider.CanHandle(protocolName))
                {
                    return provider;
                }
            }
            return null;
        }
    }
}
