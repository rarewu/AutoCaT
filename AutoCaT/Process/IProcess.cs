using System;
using System.Threading.Tasks;

namespace AutoCaT.Process
{
    public interface IProcess
    {
        string Name { get; }
        ProcessStatus Status { get; }
        event EventHandler<ProcessProgressEventArgs> ProgressChanged;
        event EventHandler<ProcessCompletedEventArgs> Completed;

        Task StartAsync();
        Task StopAsync();
        void Pause();
        void Resume();
    }
}
