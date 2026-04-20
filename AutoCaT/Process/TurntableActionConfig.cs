using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AutoCaT.Process
{
    public enum TurntableRunMode
    {
        Position,
        Velocity
    }

    public enum CaptureTriggerMode
    {
        BeforeReached,
        AfterReached
    }

    [DataContract]
    public class TurntableActionConfig
    {
        [DataMember(Order = 1)]
        public int SchemaVersion { get; set; } = 1;

        [DataMember(Order = 2)]
        public string TurntableModel { get; set; } = "Jiujiang";

        [DataMember(Order = 3)]
        public string ProcessKey { get; set; } = string.Empty;

        [DataMember(Order = 4)]
        public List<TurntableCalibrationTemperatureStep> TemperatureSteps { get; set; } = new List<TurntableCalibrationTemperatureStep>();
    }

    [DataContract]
    public class TurntableCalibrationTemperatureStep
    {
        [DataMember(Order = 1)]
        public string StepId { get; set; } = string.Empty;

        [DataMember(Order = 2)]
        public double TargetTemperature { get; set; }

        [DataMember(Order = 3)]
        public double RampRate { get; set; }

        [DataMember(Order = 4)]
        public int SoakDurationSeconds { get; set; }

        [DataMember(Order = 5)]
        public List<TurntableActionItem> Actions { get; set; } = new List<TurntableActionItem>();
    }

    [DataContract]
    public class TurntableActionItem
    {
        [DataMember(Order = 1)]
        public string ActionId { get; set; } = string.Empty;

        [DataMember(Order = 2)]
        public TurntableRunMode InnerMode { get; set; } = TurntableRunMode.Position;

        [DataMember(Order = 3)]
        public TurntableRunMode OuterMode { get; set; } = TurntableRunMode.Position;

        [DataMember(Order = 4)]
        public double TargetInnerPosition { get; set; }

        [DataMember(Order = 5)]
        public double TargetOuterPosition { get; set; }

        [DataMember(Order = 6)]
        public double TargetInnerVelocity { get; set; }

        [DataMember(Order = 7)]
        public double TargetOuterVelocity { get; set; }

        [DataMember(Order = 8)]
        public bool CaptureEnabled { get; set; }

        [DataMember(Order = 9)]
        public CaptureTriggerMode CaptureTrigger { get; set; } = CaptureTriggerMode.AfterReached;

        [DataMember(Order = 10)]
        public int CaptureDurationSeconds { get; set; }

        [DataMember(Order = 11)]
        public string FileNamePattern { get; set; } = "{Process}_{ActionId}_{Timestamp}.txt";
    }

    public static class TurntableActionConfigValidator
    {
        public static bool Validate(TurntableActionConfig config, out string error)
        {
            error = null;
            if (config == null)
            {
                error = "转台动作配置为空。";
                return false;
            }

            if (config.SchemaVersion <= 0)
            {
                error = "SchemaVersion 非法。";
                return false;
            }

            if (config.TemperatureSteps == null || config.TemperatureSteps.Count == 0)
            {
                error = "缺少温度步骤。";
                return false;
            }

            foreach (TurntableCalibrationTemperatureStep step in config.TemperatureSteps)
            {
                if (step == null)
                {
                    continue;
                }

                if (step.SoakDurationSeconds < 0)
                {
                    error = $"温度步骤 {step.StepId} 保温时长非法。";
                    return false;
                }

                if (step.Actions == null || step.Actions.Count == 0)
                {
                    error = $"温度步骤 {step.StepId} 缺少动作列表。";
                    return false;
                }

                foreach (TurntableActionItem action in step.Actions)
                {
                    if (action == null)
                    {
                        continue;
                    }

                    if (action.CaptureEnabled && action.CaptureDurationSeconds <= 0)
                    {
                        error = $"动作 {action.ActionId} 采集时长必须大于0。";
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
