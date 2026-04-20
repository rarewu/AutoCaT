using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public class ProcessManager
    {
        private IProcess _currentProcess;
        private List<IDeviceController> _devices;

        public event EventHandler<ProcessStatusChangedEventArgs> ProcessStatusChanged;
        public event EventHandler<ProcessProgressEventArgs> ProcessProgressChanged;
        public event EventHandler<ProcessCompletedEventArgs> ProcessCompleted;

        public IProcess CurrentProcess => _currentProcess;
        public bool IsProcessRunning => _currentProcess != null &&
            (_currentProcess.Status == ProcessStatus.Running || _currentProcess.Status == ProcessStatus.Paused);

        public ProcessManager()
        {
            _devices = new List<IDeviceController>();
        }

        public void RegisterDevice(IDeviceController device)
        {
            if (device != null && !_devices.Contains(device))
            {
                _devices.Add(device);
            }
        }

        public T GetDevice<T>() where T : IDeviceController
        {
            foreach (var device in _devices)
            {
                if (device is T typedDevice)
                {
                    return typedDevice;
                }
            }
            return default(T);
        }

        public async Task StartProcessAsync(IProcess process, string scriptPath = null)
        {
            if (IsProcessRunning)
            {
                throw new InvalidOperationException("Another process is already running");
            }

            _currentProcess = process;

            if (process is ProcessBase baseProcess)
            {
                var turntable = GetDevice<ITurntableController>();
                var chamber = GetDevice<IChamberController>();
                var power = GetDevice<IPowerController>();
                baseProcess.SetDevices(turntable, chamber, power);

                if (!string.IsNullOrEmpty(scriptPath))
                {
                    var script = new CommandActionScript();
                    await script.LoadAsync(scriptPath);
                    baseProcess.SetActionScript(script);
                }
            }

            SubscribeToProcessEvents(process);

            await process.StartAsync();
        }

        public async Task StopProcessAsync()
        {
            if (_currentProcess != null)
            {
                await _currentProcess.StopAsync();
            }
        }

        public void PauseProcess()
        {
            _currentProcess?.Pause();
        }

        public void ResumeProcess()
        {
            _currentProcess?.Resume();
        }

        private void SubscribeToProcessEvents(IProcess process)
        {
            process.ProgressChanged += OnProcessProgressChanged;
            process.Completed += OnProcessCompleted;

            if (process is ProcessBase baseProcess)
            {
                baseProcess.StatusChanged += OnProcessStatusChanged;
            }
        }

        private void UnsubscribeFromProcessEvents(IProcess process)
        {
            process.ProgressChanged -= OnProcessProgressChanged;
            process.Completed -= OnProcessCompleted;

            if (process is ProcessBase baseProcess)
            {
                baseProcess.StatusChanged -= OnProcessStatusChanged;
            }
        }

        private void OnProcessProgressChanged(object sender, ProcessProgressEventArgs e)
        {
            ProcessProgressChanged?.Invoke(sender, e);
        }

        private void OnProcessCompleted(object sender, ProcessCompletedEventArgs e)
        {
            if (sender is IProcess process)
            {
                UnsubscribeFromProcessEvents(process);
            }
            ProcessCompleted?.Invoke(sender, e);
            _currentProcess = null;
        }

        private void OnProcessStatusChanged(object sender, ProcessStatusChangedEventArgs e)
        {
            ProcessStatusChanged?.Invoke(sender, e);
        }
    }
}
