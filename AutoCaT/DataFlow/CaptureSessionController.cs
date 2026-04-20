using System;
using System.IO;

namespace AutoCaT.DataFlow
{
    /// <summary>
    /// 采集会话控制器：封装开始/停止命令和倒计时计算。
    /// </summary>
    public class CaptureSessionController
    {
        private readonly DataCaptureService _captureService;
        private DateTime? _captureEndTime;

        public int DefaultDurationSeconds { get; set; } = 600;

        public CaptureSessionController(DataCaptureService captureService)
        {
            _captureService = captureService ?? throw new ArgumentNullException(nameof(captureService));
        }

        public void OnCaptureStatusChanged(bool isCapturing)
        {
            if (!isCapturing)
            {
                _captureEndTime = null;
                return;
            }

            // 在采集真正开始后对齐结束时刻（与 DataCaptureService 计时一致），避免仅入队时设置后被中途 Stop 清空导致倒计时不走
            if (_captureService != null && _captureService.IsCapturing)
            {
                int seconds = DefaultDurationSeconds;
                if (_captureService.CaptureDurationSeconds > 0)
                {
                    seconds = _captureService.CaptureDurationSeconds;
                }

                _captureEndTime = DateTime.Now.AddSeconds(seconds);
            }
        }

        public bool TryStartCapture(string savePath, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(savePath) || !Directory.Exists(savePath))
            {
                errorMessage = "请先设置有效的数据路径";
                return false;
            }

            var startCommand = CaptureCommand.CreateStartCommand(savePath, DefaultDurationSeconds);
            _captureService.EnqueueCommand(startCommand);
            errorMessage = null;
            return true;
        }

        public void StopCapture()
        {
            var stopCommand = CaptureCommand.CreateStopCommand();
            _captureService.EnqueueCommand(stopCommand);
        }

        public string GetCountdownText()
        {
            if (!_captureEndTime.HasValue || !_captureService.IsCapturing)
            {
                return "--:--:--";
            }

            TimeSpan remaining = _captureEndTime.Value - DateTime.Now;
            if (remaining < TimeSpan.Zero)
            {
                remaining = TimeSpan.Zero;
            }

            return remaining.ToString(@"hh\:mm\:ss");
        }
    }
}
