using System;
using System.Collections.Concurrent;
using System.Windows.Forms;

namespace AutoCaT.DataFlow
{
    public class DataCaptureService : IDisposable
    {
        private const int DEFAULT_CAPTURE_DURATION_SECONDS = 10;

        private readonly DataFlowCoordinator _dataCoordinator;
        private System.Windows.Forms.Timer _captureTimer;
        private System.Windows.Forms.Timer _commandQueueTimer;
        private bool _isDisposed;
        private int? _autoStopDuration;
        private readonly BlockingCollection<CaptureCommand> _commandQueue;

        public event EventHandler<bool> CaptureStatusChanged;
        public event EventHandler<string> CaptureProgress;
        public event EventHandler<string> CaptureError;
        public event EventHandler<string> CaptureCompleted;

        public bool IsCapturing { get; private set; }
        public int CaptureDurationSeconds { get; set; }
        public string SavePath { get; set; }
        public bool HasPendingCommands => !_commandQueue.IsCompleted && _commandQueue.Count > 0;

        public DataCaptureService(DataFlowCoordinator dataCoordinator)
        {
            _dataCoordinator = dataCoordinator ?? throw new ArgumentNullException(nameof(dataCoordinator));
            CaptureDurationSeconds = DEFAULT_CAPTURE_DURATION_SECONDS;

            _commandQueue = new BlockingCollection<CaptureCommand>();
            _commandQueueTimer = new System.Windows.Forms.Timer();
            _commandQueueTimer.Enabled = true;
            _commandQueueTimer.Interval = 10;
            _commandQueueTimer.Tick += CommandQueueTimer_Tick;

            _captureTimer = new System.Windows.Forms.Timer();
            _captureTimer.Enabled = false;
            _captureTimer.Interval = CaptureDurationSeconds * 1000;
            _captureTimer.Tick += CaptureTimer_Tick;
        }

        public void EnqueueCommand(CaptureCommand command)
        {
            if (!_commandQueue.IsAddingCompleted)
            {
                _commandQueue.Add(command);
            }
        }

        private void CommandQueueTimer_Tick(object sender, EventArgs e)
        {
            ProcessCommandQueue();
        }

        private void ProcessCommandQueue()
        {
            while (!_commandQueue.IsCompleted && _commandQueue.TryTake(out var command))
            {
                ExecuteCommandInternal(command);
            }
        }

        public void ExecuteCommand(CaptureCommand command)
        {
            ExecuteCommandInternal(command);
        }

        private void ExecuteCommandInternal(CaptureCommand command)
        {
            try
            {
                switch (command.CommandType)
                {
                    case CaptureCommandType.StartCapture:
                        string path = command.GetParameter<string>("SavePath");
                        int? duration = command.GetParameter<int?>("Duration");
                        StartCapture(path, duration);
                        break;

                    case CaptureCommandType.StopCapture:
                        StopCapture();
                        break;

                    case CaptureCommandType.SetSavePath:
                        SavePath = command.GetParameter<string>("SavePath");
                        break;

                    case CaptureCommandType.SetDuration:
                        int durationSeconds = command.GetParameter<int>("Duration", DEFAULT_CAPTURE_DURATION_SECONDS);
                        SetCaptureDuration(durationSeconds);
                        break;

                    case CaptureCommandType.PauseCapture:
                        PauseCapture();
                        break;

                    case CaptureCommandType.ResumeCapture:
                        ResumeCapture();
                        break;

                    default:
                        OnCaptureError($"未知命令类型: {command.CommandType}");
                        break;
                }
            }
            catch (Exception ex)
            {
                OnCaptureError($"执行命令失败: {ex.Message}");
            }
        }

        public void StartCapture(string path = null, int? durationSeconds = null)
        {
            if (IsCapturing)
            {
                OnCaptureError("采集已在进行中");
                return;
            }

            string savePath = path ?? SavePath;
            if (string.IsNullOrEmpty(savePath) || !System.IO.Directory.Exists(savePath))
            {
                OnCaptureError("请先设置有效的保存路径");
                return;
            }

            SavePath = savePath;
            IsCapturing = true;
            _autoStopDuration = durationSeconds;
            if (durationSeconds.HasValue && durationSeconds.Value > 0)
            {
                CaptureDurationSeconds = durationSeconds.Value;
            }

            _dataCoordinator.StartDataSave(SavePath, "data");

            if (_autoStopDuration.HasValue)
            {
                _captureTimer.Interval = _autoStopDuration.Value * 1000;
                _captureTimer.Start();
                OnCaptureProgress($"开始采集，保存路径: {SavePath}，时长: {_autoStopDuration.Value}秒（自动停止）");
            }
            else
            {
                OnCaptureProgress($"开始采集，保存路径: {SavePath}，等待手动停止");
            }

            OnCaptureStatusChanged(true);
        }

        public void StopCapture()
        {
            if (!IsCapturing)
            {
                return;
            }

            _captureTimer.Stop();
            _autoStopDuration = null;

            if (_dataCoordinator != null && _dataCoordinator.IsSaving)
            {
                _dataCoordinator.StopDataSave();
            }

            IsCapturing = false;
            OnCaptureStatusChanged(false);
            OnCaptureCompleted($"数据采集完成！");
        }

        public void SetCaptureDuration(int seconds)
        {
            if (seconds <= 0)
            {
                OnCaptureError("采集时长必须大于0");
                return;
            }

            CaptureDurationSeconds = seconds;
            if (!IsCapturing)
            {
                _captureTimer.Interval = CaptureDurationSeconds * 1000;
            }
        }

        private void PauseCapture()
        {
            OnCaptureError("暂停采集功能暂未实现");
        }

        private void ResumeCapture()
        {
            OnCaptureError("恢复采集功能暂未实现");
        }

        private void CaptureTimer_Tick(object sender, EventArgs e)
        {
            StopCapture();
        }

        protected virtual void OnCaptureStatusChanged(bool isCapturing)
        {
            CaptureStatusChanged?.Invoke(this, isCapturing);
        }

        protected virtual void OnCaptureProgress(string message)
        {
            CaptureProgress?.Invoke(this, message);
        }

        protected virtual void OnCaptureError(string message)
        {
            CaptureError?.Invoke(this, message);
        }

        protected virtual void OnCaptureCompleted(string message)
        {
            CaptureCompleted?.Invoke(this, message);
        }

        public void Dispose()
        {
            if (_isDisposed) return;

            _commandQueue.CompleteAdding();
            ProcessCommandQueue();

            if (IsCapturing)
            {
                StopCapture();
            }

            _commandQueueTimer?.Dispose();
            _captureTimer?.Dispose();
            _commandQueue?.Dispose();
            _isDisposed = true;
        }
    }
}
