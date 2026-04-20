using System;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class GwsTurntableActionAdapter : ITurntableActionAdapter
    {
        public string Model => "GWS";

        public TurntableCapability Capability { get; } = new TurntableCapability
        {
            SupportsPositionMode = true,
            SupportsVelocityMode = true,
            SupportsInnerOuterIndependentControl = false
        };

        public async Task ExecuteAsync(ITurntableController controller, TurntableActionItem action, CancellationToken cancellationToken)
        {
            if (controller == null)
            {
                throw new InvalidOperationException("转台控制器未初始化。");
            }

            // GWS暂按统一控制约束处理，避免动作下发与设备能力不一致。
            if (!Capability.SupportsInnerOuterIndependentControl &&
                action.InnerMode != action.OuterMode)
            {
                throw new NotSupportedException("GWS 不支持内外框不同运行模式。");
            }

            if (action.InnerMode == TurntableRunMode.Velocity || action.OuterMode == TurntableRunMode.Velocity)
            {
                await controller.SetVelocityAsync(action.TargetInnerVelocity, action.TargetOuterVelocity);
                return;
            }

            await controller.SetPositionAsync(action.TargetInnerPosition, action.TargetOuterPosition);
            await WaitReachedAsync(controller, cancellationToken);
        }

        private static async Task WaitReachedAsync(ITurntableController controller, CancellationToken cancellationToken)
        {
            DateTime deadline = DateTime.UtcNow.AddSeconds(30);
            while (DateTime.UtcNow <= deadline)
            {
                cancellationToken.ThrowIfCancellationRequested();
                TurntableState state = await controller.GetStateAsync();
                if (state != null && state.IsReachedPosition)
                {
                    return;
                }

                await Task.Delay(200, cancellationToken);
            }

            throw new TimeoutException("转台动作等待到位超时。");
        }
    }
}
