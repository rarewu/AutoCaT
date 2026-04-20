using System;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class TurntableActionExecutor
    {
        private readonly ITurntableActionConfigProvider _provider;
        private readonly TurntableAdapterRegistry _adapterRegistry;

        public TurntableActionExecutor(
            ITurntableActionConfigProvider provider = null,
            TurntableAdapterRegistry adapterRegistry = null)
        {
            _provider = provider ?? new ServerFirstTurntableActionProvider();
            _adapterRegistry = adapterRegistry ?? new TurntableAdapterRegistry();
        }

        public async Task ExecuteAsync(
            ProcessKey processKey,
            ITurntableController turntable,
            IChamberController chamber,
            Func<TurntableActionItem, CancellationToken, Task> captureExecutor,
            CancellationToken cancellationToken)
        {
            TurntableActionConfig config = await _provider.LoadAsync(processKey);
            if (!TurntableActionConfigValidator.Validate(config, out string error))
            {
                throw new InvalidOperationException("转台动作配置无效: " + error);
            }

            ITurntableActionAdapter adapter = _adapterRegistry.Resolve(config.TurntableModel);
            if (adapter == null)
            {
                throw new NotSupportedException($"未找到转台型号 {config.TurntableModel} 的动作适配器。");
            }

            foreach (TurntableCalibrationTemperatureStep step in config.TemperatureSteps)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await EnsureTemperatureAsync(chamber, step, cancellationToken);
                await SoakAsync(step, cancellationToken);

                foreach (TurntableActionItem action in step.Actions)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (action.CaptureEnabled && action.CaptureTrigger == CaptureTriggerMode.BeforeReached)
                    {
                        await ExecuteCaptureAsync(captureExecutor, action, cancellationToken);
                    }

                    await adapter.ExecuteAsync(turntable, action, cancellationToken);

                    if (action.CaptureEnabled && action.CaptureTrigger == CaptureTriggerMode.AfterReached)
                    {
                        await ExecuteCaptureAsync(captureExecutor, action, cancellationToken);
                    }
                }
            }
        }

        private static async Task EnsureTemperatureAsync(IChamberController chamber, TurntableCalibrationTemperatureStep step, CancellationToken cancellationToken)
        {
            if (step == null)
            {
                return;
            }

            if (chamber == null)
            {
                throw new InvalidOperationException("当前工序需要温箱控制，但温箱控制器未配置。");
            }

            await chamber.SetTemperatureAsync(step.TargetTemperature);
            DateTime deadline = DateTime.UtcNow.AddMinutes(20);
            while (DateTime.UtcNow <= deadline)
            {
                cancellationToken.ThrowIfCancellationRequested();
                ChamberState state = await chamber.GetStateAsync();
                if (state != null && state.IsReachedTemperature)
                {
                    return;
                }

                await Task.Delay(1000, cancellationToken);
            }

            throw new TimeoutException($"温箱未在限定时间内达到目标温度 {step.TargetTemperature}。");
        }

        private static Task SoakAsync(TurntableCalibrationTemperatureStep step, CancellationToken cancellationToken)
        {
            if (step == null || step.SoakDurationSeconds <= 0)
            {
                return Task.CompletedTask;
            }

            return Task.Delay(TimeSpan.FromSeconds(step.SoakDurationSeconds), cancellationToken);
        }

        private static async Task ExecuteCaptureAsync(
            Func<TurntableActionItem, CancellationToken, Task> captureExecutor,
            TurntableActionItem action,
            CancellationToken cancellationToken)
        {
            if (captureExecutor != null)
            {
                await captureExecutor(action, cancellationToken);
                return;
            }

            if (action.CaptureDurationSeconds > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(action.CaptureDurationSeconds), cancellationToken);
            }
        }
    }
}
