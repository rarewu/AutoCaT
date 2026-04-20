using System;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class TurntableTestProcess : ProcessBase
    {
        public override string Name => "转台测试工序";
        private readonly TurntableActionExecutor _executor;

        public TurntableTestProcess(ProcessSelectionItem selectionItem, TurntableActionExecutor executor = null)
        {
            if (selectionItem == null)
            {
                throw new System.ArgumentNullException(nameof(selectionItem));
            }

            _executor = executor ?? new TurntableActionExecutor();
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            if (_actionScript != null)
            {
                var progress = new Progress<int>(p => OnProgressChanged(p));
                await _actionScript.ExecuteAsync(_turntable, _chamber, _power, progress, cancellationToken);
            }
            else
            {
                await _executor.ExecuteAsync(
                    ProcessKey.TurntableTest,
                    _turntable,
                    _chamber,
                    ExecuteCaptureAsync,
                    cancellationToken);
            }
        }

        private static Task ExecuteCaptureAsync(TurntableActionItem action, CancellationToken cancellationToken)
        {
            if (action == null || action.CaptureDurationSeconds <= 0)
            {
                return Task.CompletedTask;
            }

            return Task.Delay(TimeSpan.FromSeconds(action.CaptureDurationSeconds), cancellationToken);
        }
    }

    public class TurntableCalibrationProcess : ProcessBase
    {
        public override string Name => "转台标定工序";
        private readonly TurntableActionExecutor _executor;

        public TurntableCalibrationProcess(ProcessSelectionItem selectionItem, TurntableActionExecutor executor = null)
        {
            if (selectionItem == null)
            {
                throw new System.ArgumentNullException(nameof(selectionItem));
            }

            _executor = executor ?? new TurntableActionExecutor();
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            if (_actionScript != null)
            {
                var progress = new Progress<int>(p => OnProgressChanged(p));
                await _actionScript.ExecuteAsync(_turntable, _chamber, _power, progress, cancellationToken);
            }
            else
            {
                await _executor.ExecuteAsync(
                    ProcessKey.TurntableCalibration,
                    _turntable,
                    _chamber,
                    ExecuteCaptureAsync,
                    cancellationToken);
            }
        }

        private static Task ExecuteCaptureAsync(TurntableActionItem action, CancellationToken cancellationToken)
        {
            if (action == null || action.CaptureDurationSeconds <= 0)
            {
                return Task.CompletedTask;
            }

            return Task.Delay(TimeSpan.FromSeconds(action.CaptureDurationSeconds), cancellationToken);
        }
    }

    public class TemperatureCycleTestProcess : ProcessBase
    {
        private readonly ProcessSelectionItem _selectionItem;

        public TemperatureCycleTestProcess(ProcessSelectionItem selectionItem)
        {
            _selectionItem = selectionItem ?? throw new System.ArgumentNullException(nameof(selectionItem));
        }

        public override string Name => "温度循环测试工序";

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            if (_actionScript != null)
            {
                var progress = new Progress<int>(p => OnProgressChanged(p));
                await _actionScript.ExecuteAsync(_turntable, _chamber, _power, progress, cancellationToken);
            }
            else
            {
                await ProcessDurationHelper.WaitStepDurationAsync(_selectionItem, cancellationToken);
            }
        }
    }

    public class TemperatureCalibrationProcess : ProcessBase
    {
        private readonly ProcessSelectionItem _selectionItem;

        public TemperatureCalibrationProcess(ProcessSelectionItem selectionItem)
        {
            _selectionItem = selectionItem ?? throw new System.ArgumentNullException(nameof(selectionItem));
        }

        public override string Name => "温度标定工序";

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            if (_actionScript != null)
            {
                var progress = new Progress<int>(p => OnProgressChanged(p));
                await _actionScript.ExecuteAsync(_turntable, _chamber, _power, progress, cancellationToken);
            }
            else
            {
                await ProcessDurationHelper.WaitStepDurationAsync(_selectionItem, cancellationToken);
            }
        }
    }
}
