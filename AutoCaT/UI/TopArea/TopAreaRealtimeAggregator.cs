using System;
using AutoCaT.Communications;
using AutoCaT.DataFlow;
using AutoCaT.Process;

namespace AutoCaT.UI.TopArea
{
    public class TopAreaRealtimeSnapshot
    {
        public bool IsCapturing { get; set; }
        public int RealtimeDataCount { get; set; }
        public bool CanConnected { get; set; }
        public string CountdownText { get; set; }

        public string PowerStatus { get; set; }
        public string PowerVoltage { get; set; }
        public string PowerCurrent { get; set; }

        public string CurrentProcessName { get; set; }
        public string NextProcessNames { get; set; }
        public string ProcessStepText { get; set; }

        public string TurntableConnected { get; set; }
        public string OuterFrameSpeed { get; set; }
        public string OuterFramePosition { get; set; }
        public string InnerFrameSpeed { get; set; }
        public string InnerFramePosition { get; set; }
        public string TurntableStatus { get; set; }
        public string TurntableSpeed { get; set; }
        public string TurntablePosition { get; set; }
    }

    public interface IPowerRealtimeSource
    {
        (string status, string voltage, string current) GetPower(ICommunicator communicator);
    }

    public class DefaultPowerRealtimeSource : IPowerRealtimeSource
    {
        public (string status, string voltage, string current) GetPower(ICommunicator communicator)
        {
            bool isConnected = communicator != null && communicator.IsConnected;
            // 当前链路暂无独立电源遥测数据，统一返回占位值，避免硬编码伪实时数字。
            return (isConnected ? "在线" : "离线", "--", "--");
        }
    }

    /// <summary>
    /// 顶部区域实时数据聚合层：统一采集电源/转台/倒计时等动态信息。
    /// </summary>
    public class TopAreaRealtimeAggregator
    {
        private readonly Func<ICommunicator> _communicatorProvider;
        private readonly Func<FormTurntable> _turntableProvider;
        private readonly Func<DataCaptureService> _captureServiceProvider;
        private readonly Func<int> _realtimeCountProvider;
        private readonly Func<string> _countdownTextProvider;
        private readonly Func<ProcessRuntimeSnapshot> _processRuntimeProvider;
        private readonly IPowerRealtimeSource _powerSource;

        public TopAreaRealtimeAggregator(
            Func<ICommunicator> communicatorProvider,
            Func<FormTurntable> turntableProvider,
            Func<DataCaptureService> captureServiceProvider,
            Func<int> realtimeCountProvider,
            Func<string> countdownTextProvider,
            Func<ProcessRuntimeSnapshot> processRuntimeProvider = null,
            IPowerRealtimeSource powerSource = null)
        {
            _communicatorProvider = communicatorProvider ?? throw new ArgumentNullException(nameof(communicatorProvider));
            _turntableProvider = turntableProvider ?? throw new ArgumentNullException(nameof(turntableProvider));
            _captureServiceProvider = captureServiceProvider ?? throw new ArgumentNullException(nameof(captureServiceProvider));
            _realtimeCountProvider = realtimeCountProvider ?? throw new ArgumentNullException(nameof(realtimeCountProvider));
            _countdownTextProvider = countdownTextProvider ?? throw new ArgumentNullException(nameof(countdownTextProvider));
            _processRuntimeProvider = processRuntimeProvider;
            _powerSource = powerSource ?? new DefaultPowerRealtimeSource();
        }

        public TopAreaRealtimeSnapshot Capture()
        {
            ICommunicator communicator = _communicatorProvider();
            DataCaptureService captureService = _captureServiceProvider();
            FormTurntable turntable = _turntableProvider();
            bool isTurntableConnected = turntable != null && !turntable.IsDisposed && turntable.IsTurntableConnected;
            string countdownText = _countdownTextProvider();
            ProcessRuntimeSnapshot processRuntime = _processRuntimeProvider?.Invoke();

            var power = _powerSource.GetPower(communicator);
            return new TopAreaRealtimeSnapshot
            {
                IsCapturing = captureService != null && captureService.IsCapturing,
                RealtimeDataCount = _realtimeCountProvider(),
                CanConnected = communicator != null && communicator.IsConnected,
                CountdownText = processRuntime != null && !string.IsNullOrWhiteSpace(processRuntime.TimerText)
                    ? processRuntime.TimerText
                    : (string.IsNullOrWhiteSpace(countdownText) ? "--:--:--" : countdownText),
                PowerStatus = power.status,
                PowerVoltage = string.IsNullOrWhiteSpace(power.voltage) ? "--" : power.voltage,
                PowerCurrent = string.IsNullOrWhiteSpace(power.current) ? "--" : power.current,
                CurrentProcessName = processRuntime?.Current != null
                    ? ProcessProfileCatalog.GetDisplayName(processRuntime.Current.Key)
                    : null,
                NextProcessNames = processRuntime?.Upcoming == null || processRuntime.Upcoming.Count == 0
                    ? string.Empty
                    : string.Join(" -> ", processRuntime.Upcoming.ConvertAll(p => ProcessProfileCatalog.GetDisplayName(p.Key))),
                ProcessStepText = processRuntime?.StepText ?? string.Empty,
                TurntableConnected = isTurntableConnected ? "已连接" : "未连接",
                OuterFrameSpeed = turntable != null && !turntable.IsDisposed ? turntable.OuterVelocityText : "--",
                OuterFramePosition = turntable != null && !turntable.IsDisposed ? turntable.OuterPositionText : "--",
                InnerFrameSpeed = turntable != null && !turntable.IsDisposed ? turntable.InnerVelocityText : "--",
                InnerFramePosition = turntable != null && !turntable.IsDisposed ? turntable.InnerPositionText : "--",
                // 兼容旧模板字段
                TurntableStatus = isTurntableConnected ? "运行中" : "未连接",
                TurntableSpeed = turntable != null && !turntable.IsDisposed ? turntable.OuterVelocityText : "--",
                TurntablePosition = turntable != null && !turntable.IsDisposed ? turntable.OuterPositionText : "--"
            };
        }
    }
}
