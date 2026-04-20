using System;
using AutoCaT.Communications;

namespace AutoCaT.Commands
{
    public interface ICommandDispatcher
    {
        CommandDispatchResult Dispatch(
            TransportKind transportKind,
            string protocolName,
            ProductBatchCommand command,
            ProductCommandBuildOptions options,
            Action<string> logger = null);
    }

    public class CommandDispatchResult
    {
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public int TargetCount { get; set; }
    }
}
