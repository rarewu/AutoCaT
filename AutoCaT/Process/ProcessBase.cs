using System;
using System.Threading;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public abstract class ProcessBase : IProcess
    {
        protected IActionScript _actionScript;
        protected ProcessStatus _status;
        protected CancellationTokenSource _cancellationTokenSource;
        protected ITurntableController _turntable;
        protected IChamberController _chamber;
        protected IPowerController _power;

        public abstract string Name { get; }

        public ProcessStatus Status
        {
            get => _status;
            protected set
            {
                if (_status != value)
                {
                    ProcessStatus oldStatus = _status;
                    _status = value;
                    OnStatusChanged(oldStatus, value);
                }
            }
        }

        public event EventHandler<ProcessProgressEventArgs> ProgressChanged;
        public event EventHandler<ProcessCompletedEventArgs> Completed;
        public event EventHandler<ProcessStatusChangedEventArgs> StatusChanged;

        protected ProcessBase()
        {
            _status = ProcessStatus.Idle;
        }

        public void SetDevices(ITurntableController turntable, IChamberController chamber, IPowerController power)
        {
            _turntable = turntable;
            _chamber = chamber;
            _power = power;
        }

        public void SetActionScript(IActionScript actionScript)
        {
            _actionScript = actionScript;
        }

        public virtual async Task StartAsync()
        {
            if (Status != ProcessStatus.Idle && Status != ProcessStatus.Completed && Status != ProcessStatus.Stopped && Status != ProcessStatus.Failed)
            {
                throw new InvalidOperationException("Process is already running");
            }

            Status = ProcessStatus.Initializing;
            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                await InitializeAsync();
                Status = ProcessStatus.Running;
                await ExecuteAsync(_cancellationTokenSource.Token);
                Status = ProcessStatus.Completed;
                OnCompleted(true, "Process completed successfully");
            }
            catch (OperationCanceledException)
            {
                Status = ProcessStatus.Stopped;
                OnCompleted(false, "用户已停止工序", null, userCancelled: true);
            }
            catch (Exception ex)
            {
                Status = ProcessStatus.Failed;
                OnCompleted(false, "Process failed: " + ex.Message, ex);
            }
            finally
            {
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        public virtual async Task StopAsync()
        {
            if (Status == ProcessStatus.Running || Status == ProcessStatus.Paused)
            {
                _actionScript?.Stop();
                _cancellationTokenSource?.Cancel();
                await Task.CompletedTask;
            }
        }

        public virtual void Pause()
        {
            if (Status == ProcessStatus.Running)
            {
                _actionScript?.Pause();
                Status = ProcessStatus.Paused;
            }
        }

        public virtual void Resume()
        {
            if (Status == ProcessStatus.Paused)
            {
                _actionScript?.Resume();
                Status = ProcessStatus.Running;
            }
        }

        protected virtual Task InitializeAsync()
        {
            return Task.CompletedTask;
        }

        protected abstract Task ExecuteAsync(CancellationToken cancellationToken);

        protected void OnProgressChanged(int progress, string message = "")
        {
            ProgressChanged?.Invoke(this, new ProcessProgressEventArgs
            {
                Progress = progress,
                Message = message
            });
        }

        protected void OnCompleted(bool success, string message, Exception error = null, bool userCancelled = false)
        {
            Completed?.Invoke(this, new ProcessCompletedEventArgs
            {
                Success = success,
                Message = message,
                Error = error,
                UserCancelled = userCancelled
            });
        }

        protected void OnStatusChanged(ProcessStatus oldStatus, ProcessStatus newStatus, string message = "")
        {
            StatusChanged?.Invoke(this, new ProcessStatusChangedEventArgs
            {
                OldStatus = oldStatus,
                NewStatus = newStatus,
                Message = message
            });
        }
    }
}
