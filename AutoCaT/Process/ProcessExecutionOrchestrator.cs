using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using AutoCaT.DataFlow;

namespace AutoCaT.Process
{
    public class ProcessRuntimeSnapshot
    {
        public bool IsRunning { get; set; }
        public ProcessSelectionItem Current { get; set; }
        public List<ProcessSelectionItem> Upcoming { get; set; } = new List<ProcessSelectionItem>();
        public ProcessTimeMode TimeMode { get; set; } = ProcessTimeMode.Countdown;
        public string TimerText { get; set; } = "--:--:--";
        public string StepText { get; set; } = string.Empty;
    }

    public class ProcessRuntimeChangedEventArgs : EventArgs
    {
        public ProcessRuntimeSnapshot Snapshot { get; set; }
    }

    public class ProcessExecutionOrchestrator : IDisposable
    {
        private readonly ProcessManager _processManager;
        private readonly Queue<ProcessSelectionItem> _executionQueue = new Queue<ProcessSelectionItem>();
        private readonly List<IProcessPipelineStage> _stages;
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private readonly Timer _timer = new Timer(500);
        private ProcessSelectionItem _currentItem;
        private int _totalCount;
        private bool _isRunning;
        private string _scriptPath;

        /// <summary>主界面「数据路径」；工序采数阶段写入此目录。</summary>
        public string DataSaveDirectory { get; set; }

        public DataCaptureService DataCaptureService { get; set; }

        public event EventHandler<ProcessRuntimeChangedEventArgs> RuntimeChanged;
        public event EventHandler<ProcessCompletedEventArgs> Completed;

        public ProcessExecutionOrchestrator(ProcessManager processManager = null, IEnumerable<IProcessPipelineStage> stages = null)
        {
            _processManager = processManager ?? new ProcessManager();
            _stages = stages?.ToList() ?? new List<IProcessPipelineStage>
            {
                new DeviceControlAndConditionStage(),
                new DataCaptureStage(),
                new ParseAndComputeStage(),
                new ReportStage(),
                new MesUploadStage()
            };

            _processManager.ProcessCompleted += ProcessManager_ProcessCompleted;
            _timer.Elapsed += Timer_Elapsed;
            _timer.AutoReset = true;
        }

        public bool IsRunning => _isRunning;

        public ProcessRuntimeSnapshot GetSnapshot()
        {
            ProcessSelectionItem[] upcoming = _executionQueue.ToArray();
            ProcessProfile profile = _currentItem != null ? ProcessProfileCatalog.Get(_currentItem.Key) : null;

            int completed = _totalCount - upcoming.Length - (_currentItem == null ? 0 : 1);
            if (completed < 0)
            {
                completed = 0;
            }

            string timerText = "--:--:--";
            if (_currentItem != null)
            {
                if (profile != null && profile.TimeMode == ProcessTimeMode.Countdown)
                {
                    int duration = ProcessDurationHelper.GetStepDurationSeconds(_currentItem);
                    TimeSpan left = TimeSpan.FromSeconds(Math.Max(0, duration - (int)_stopwatch.Elapsed.TotalSeconds));
                    timerText = left.ToString(@"hh\:mm\:ss");
                }
                else
                {
                    timerText = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss");
                }
            }

            return new ProcessRuntimeSnapshot
            {
                IsRunning = _isRunning,
                Current = _currentItem,
                Upcoming = upcoming.ToList(),
                TimeMode = profile?.TimeMode ?? ProcessTimeMode.Countdown,
                TimerText = timerText,
                StepText = _totalCount <= 0 ? string.Empty : $"{completed + (_currentItem == null ? 0 : 1)}/{_totalCount}"
            };
        }

        public async Task StartAsync(ProcessSelectionConfig config, string scriptPath = null)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (_isRunning)
            {
                throw new InvalidOperationException("工序正在执行中。");
            }

            if (!config.Validate(out string error))
            {
                throw new InvalidOperationException(error);
            }

            _executionQueue.Clear();
            foreach (ProcessSelectionItem item in config.SelectedProcesses)
            {
                _executionQueue.Enqueue(item);
            }

            _scriptPath = scriptPath;
            _totalCount = _executionQueue.Count;
            _isRunning = true;
            await StartNextAsync();
        }

        public async Task StopAsync()
        {
            if (!_isRunning)
            {
                return;
            }

            StopLinkedDataCapture();
            _executionQueue.Clear();
            _timer.Stop();
            _stopwatch.Reset();
            await _processManager.StopProcessAsync();
            _currentItem = null;
            _isRunning = false;
            PublishRuntimeChanged();
        }

        private async Task StartNextAsync()
        {
            if (_executionQueue.Count == 0)
            {
                FinishExecution(new ProcessCompletedEventArgs
                {
                    Success = true,
                    Message = "工序全部执行完成"
                });
                return;
            }

            StopLinkedDataCapture();

            _currentItem = _executionQueue.Dequeue();
            IProcess process = CreateProcessInstance(_currentItem);

            if (process == null)
            {
                FinishExecution(new ProcessCompletedEventArgs
                {
                    Success = false,
                    Message = $"无法创建工序: {_currentItem.Key}"
                });
                return;
            }

            _stopwatch.Restart();
            _timer.Start();
            PublishRuntimeChanged();

            try
            {
                ProcessExecutionContext context = new ProcessExecutionContext
                {
                    SelectionItem = _currentItem,
                    ProcessInstance = process,
                    DataSaveRootPath = DataSaveDirectory,
                    DataCaptureService = DataCaptureService
                };

                foreach (IProcessPipelineStage stage in _stages)
                {
                    await stage.ExecuteAsync(context);
                }

                await _processManager.StartProcessAsync(process, _scriptPath);
            }
            catch (Exception ex)
            {
                FinishExecution(new ProcessCompletedEventArgs
                {
                    Success = false,
                    Message = ex.Message,
                    Error = ex
                });
            }
        }

        private void ProcessManager_ProcessCompleted(object sender, ProcessCompletedEventArgs e)
        {
            _stopwatch.Stop();
            StopLinkedDataCapture();
            PublishRuntimeChanged();

            if (!_isRunning)
            {
                return;
            }

            if (e == null || !e.Success)
            {
                FinishExecution(e ?? new ProcessCompletedEventArgs
                {
                    Success = false,
                    Message = "工序执行失败"
                });
                return;
            }

            Task.Run(StartNextAsync);
        }

        private void FinishExecution(ProcessCompletedEventArgs result)
        {
            _timer.Stop();
            _stopwatch.Reset();
            StopLinkedDataCapture();
            _currentItem = null;
            _executionQueue.Clear();
            _isRunning = false;
            PublishRuntimeChanged();
            Completed?.Invoke(this, result ?? new ProcessCompletedEventArgs { Success = true, Message = "完成" });
        }

        private void StopLinkedDataCapture()
        {
            if (DataCaptureService != null && DataCaptureService.IsCapturing)
            {
                DataCaptureService.StopCapture();
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            PublishRuntimeChanged();
        }

        private void PublishRuntimeChanged()
        {
            RuntimeChanged?.Invoke(this, new ProcessRuntimeChangedEventArgs
            {
                Snapshot = GetSnapshot()
            });
        }

        private static IProcess CreateProcessInstance(ProcessSelectionItem item)
        {
            if (item == null)
            {
                return null;
            }

            switch (item.Key)
            {
                case ProcessKey.StaticTest:
                    return new StaticTestProcess(item);
                case ProcessKey.TemperatureCycleTest:
                    return new TemperatureCycleTestProcess(item);
                case ProcessKey.TemperatureCalibration:
                    return new TemperatureCalibrationProcess(item);
                case ProcessKey.TurntableCalibration:
                    return new TurntableCalibrationProcess(item);
                case ProcessKey.TurntableTest:
                    return new TurntableTestProcess(item);
                default:
                    ProcessProfile profile = ProcessProfileCatalog.Get(item.Key);
                    return new GenericConfiguredProcess(profile?.DisplayName ?? item.Key.ToString(), item);
            }
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Dispose();
            _processManager.ProcessCompleted -= ProcessManager_ProcessCompleted;
        }
    }
}
