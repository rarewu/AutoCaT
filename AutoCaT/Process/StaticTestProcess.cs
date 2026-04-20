using System;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class StaticTestProcess : ProcessBase
    {
        private readonly ProcessSelectionItem _selectionItem;

        public StaticTestProcess(ProcessSelectionItem selectionItem)
        {
            _selectionItem = selectionItem ?? throw new System.ArgumentNullException(nameof(selectionItem));
        }

        public override string Name => "静态测试工序";

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            if (_actionScript != null)
            {
                var progress = new Progress<int>(p => OnProgressChanged(p));
                await _actionScript.ExecuteAsync(_turntable, _chamber, _power, progress, cancellationToken);
                return;
            }

            await ProcessDurationHelper.WaitStepDurationAsync(_selectionItem, cancellationToken);
        }
    }
}
