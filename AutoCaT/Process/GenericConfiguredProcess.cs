using System;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class GenericConfiguredProcess : ProcessBase
    {
        private readonly string _name;
        private readonly ProcessSelectionItem _selectionItem;

        public GenericConfiguredProcess(string name, ProcessSelectionItem selectionItem)
        {
            _name = string.IsNullOrWhiteSpace(name) ? "自定义工序" : name;
            _selectionItem = selectionItem ?? throw new System.ArgumentNullException(nameof(selectionItem));
        }

        public override string Name => _name;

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
