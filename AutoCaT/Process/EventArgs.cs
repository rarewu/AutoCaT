using System;

namespace AutoCaT.Process
{
    public class ProcessProgressEventArgs : EventArgs
    {
        public int Progress { get; set; }
        public string Message { get; set; }
    }

    public class ProcessCompletedEventArgs : EventArgs
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Exception Error { get; set; }

        /// <summary>用户主动停止或取消令牌触发，不应按业务失败处理。</summary>
        public bool UserCancelled { get; set; }
    }

    public class ProcessStatusChangedEventArgs : EventArgs
    {
        public ProcessStatus OldStatus { get; set; }
        public ProcessStatus NewStatus { get; set; }
        public string Message { get; set; }
    }
}
