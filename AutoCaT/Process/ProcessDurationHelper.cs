using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    /// <summary>
    /// 与工序编排、顶部倒计时一致的「本工步采集时长」解析。
    /// </summary>
    internal static class ProcessDurationHelper
    {
        public static int GetStepDurationSeconds(ProcessSelectionItem item)
        {
            if (item == null)
            {
                return 0;
            }

            if (item.DurationSeconds > 0)
            {
                return item.DurationSeconds;
            }

            ProcessProfile profile = ProcessProfileCatalog.Get(item.Key);
            return profile?.CapturePolicy?.DurationSeconds ?? 0;
        }

        /// <summary>无动作脚本时按工序配置的时长等待，与 <see cref="GenericConfiguredProcess"/> 行为一致。</summary>
        public static async Task WaitStepDurationAsync(ProcessSelectionItem item, CancellationToken cancellationToken)
        {
            int seconds = GetStepDurationSeconds(item);
            if (seconds > 0)
            {
                await Task.Delay(System.TimeSpan.FromSeconds(seconds), cancellationToken);
            }
        }
    }
}
