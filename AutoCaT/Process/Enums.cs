using System;

namespace AutoCaT.Process
{
    public enum ProcessStatus
    {
        Idle,
        Initializing,
        Running,
        Paused,
        Completed,
        Failed,
        Stopped
    }
}
