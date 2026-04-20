using System.IO;
using System.Threading.Tasks;
using AutoCaT.DataFlow;

namespace AutoCaT.Process
{
    public class ProcessExecutionContext
    {
        public ProcessSelectionItem SelectionItem { get; set; }
        public IProcess ProcessInstance { get; set; }

        /// <summary>数据保存根目录（与主界面数据路径一致）。</summary>
        public string DataSaveRootPath { get; set; }

        public DataCaptureService DataCaptureService { get; set; }
    }

    public interface IProcessPipelineStage
    {
        string Name { get; }
        Task ExecuteAsync(ProcessExecutionContext context);
    }

    public class DeviceControlAndConditionStage : IProcessPipelineStage
    {
        public string Name => "设备控制与条件达成";

        public Task ExecuteAsync(ProcessExecutionContext context)
        {
            // 预留：不同工序下设备控制逻辑在此扩展。
            return Task.CompletedTask;
        }
    }

    public class DataCaptureStage : IProcessPipelineStage
    {
        public string Name => "采数阶段";

        public Task ExecuteAsync(ProcessExecutionContext context)
        {
            if (context?.DataCaptureService == null)
            {
                return Task.CompletedTask;
            }

            if (string.IsNullOrWhiteSpace(context.DataSaveRootPath) || !Directory.Exists(context.DataSaveRootPath))
            {
                return Task.CompletedTask;
            }

            int seconds = ProcessDurationHelper.GetStepDurationSeconds(context.SelectionItem);
            if (seconds <= 0)
            {
                return Task.CompletedTask;
            }

            if (context.DataCaptureService.IsCapturing)
            {
                context.DataCaptureService.StopCapture();
            }

            context.DataCaptureService.EnqueueCommand(CaptureCommand.CreateStartCommand(context.DataSaveRootPath, seconds));
            return Task.CompletedTask;
        }
    }

    public class ParseAndComputeStage : IProcessPipelineStage
    {
        public string Name => "解析与计算阶段";

        public Task ExecuteAsync(ProcessExecutionContext context)
        {
            // 预留：接入现有解析与计算实现。
            return Task.CompletedTask;
        }
    }

    public class ReportStage : IProcessPipelineStage
    {
        public string Name => "报告输出阶段";

        public Task ExecuteAsync(ProcessExecutionContext context)
        {
            // 预留：后续挂接报告模块。
            return Task.CompletedTask;
        }
    }

    public class MesUploadStage : IProcessPipelineStage
    {
        public string Name => "MES上传阶段";

        public Task ExecuteAsync(ProcessExecutionContext context)
        {
            // 预留：后续挂接 MES 上传模块。
            return Task.CompletedTask;
        }
    }
}
