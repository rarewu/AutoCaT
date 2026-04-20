using System;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class JiujiangTurntableActionAdapter : ITurntableActionAdapter
    {
        public string Model => "Jiujiang";

        public TurntableCapability Capability { get; } = new TurntableCapability
        {
            SupportsPositionMode = true,
            SupportsVelocityMode = true,
            SupportsInnerOuterIndependentControl = true
        };

        public async Task ExecuteAsync(ITurntableController controller, TurntableActionItem action, CancellationToken cancellationToken)
        {
            if (controller == null)
            {
                throw new InvalidOperationException("转台控制器未初始化。");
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
