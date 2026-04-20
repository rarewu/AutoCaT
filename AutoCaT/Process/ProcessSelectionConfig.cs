using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoCaT.Process
{
    public enum ProcessKey
    {
        StaticTest,
        TemperatureCycleTest,
        TemperatureCalibration,
        TurntableCalibration,
        TurntableTest
    }

    public enum ProcessExecutionMode
    {
        Single,
        Linked
    }

    public enum ProcessTimeMode
    {
        Countdown,
        Countup
    }

    public enum ExternalDeviceType
    {
        Chamber,
        Turntable,
        TurntableChamber,
        Power
    }

    public class ProcessDeviceConfig
    {
        public ExternalDeviceType DeviceType { get; set; }
        public bool Enabled { get; set; } = true;
    }

    public class ProcessCapturePolicy
    {
        public int DurationSeconds { get; set; } = 600;
    }

    public class ProcessProfile
    {
        public ProcessKey Key { get; set; }
        public string DisplayName { get; set; }
        public ProcessTimeMode TimeMode { get; set; }
        public List<ExternalDeviceType> RequiredDevices { get; set; } = new List<ExternalDeviceType>();
        public List<string> VisibleWidgetKeys { get; set; } = new List<string>();
        public ProcessCapturePolicy CapturePolicy { get; set; } = new ProcessCapturePolicy();
        public bool AllowLinkedNext { get; set; }
        public bool IsBuiltIn { get; set; } = true;
    }

    public class ProcessSelectionItem
    {
        public ProcessKey Key { get; set; }
        public int DurationSeconds { get; set; } = 600;
        public List<ProcessDeviceConfig> DeviceConfigs { get; set; } = new List<ProcessDeviceConfig>();
    }

    public class ProcessSelectionConfig
    {
        public string StationId { get; set; } = string.Empty;
        public ProcessExecutionMode ExecutionMode { get; set; } = ProcessExecutionMode.Single;
        public List<ProcessSelectionItem> SelectedProcesses { get; set; } = new List<ProcessSelectionItem>();
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public void Normalize()
        {
            if (SelectedProcesses == null)
            {
                SelectedProcesses = new List<ProcessSelectionItem>();
            }

            foreach (ProcessSelectionItem item in SelectedProcesses)
            {
                if (item == null)
                {
                    continue;
                }

                ProcessProfile profile = ProcessProfileCatalog.Get(item.Key);
                if (profile != null)
                {
                    if (item.DurationSeconds <= 0)
                    {
                        item.DurationSeconds = profile.CapturePolicy?.DurationSeconds > 0
                            ? profile.CapturePolicy.DurationSeconds
                            : 600;
                    }

                    if (item.DeviceConfigs == null || item.DeviceConfigs.Count == 0)
                    {
                        item.DeviceConfigs = profile.RequiredDevices
                            .Select(d => new ProcessDeviceConfig { DeviceType = d, Enabled = true })
                            .ToList();
                    }
                }
            }

            if (SelectedProcesses.Count <= 1)
            {
                ExecutionMode = ProcessExecutionMode.Single;
            }
        }

        public bool Validate(out string errorMessage)
        {
            Normalize();
            errorMessage = null;

            if (SelectedProcesses.Count == 0)
            {
                errorMessage = "至少选择一个工序。";
                return false;
            }

            if (SelectedProcesses.Count == 1)
            {
                return ValidateItem(SelectedProcesses[0], out errorMessage);
            }

            if (SelectedProcesses.Count == 2)
            {
                ProcessSelectionItem first = SelectedProcesses[0];
                ProcessSelectionItem second = SelectedProcesses[1];
                ProcessProfile firstProfile = ProcessProfileCatalog.Get(first.Key);
                if (firstProfile == null || !firstProfile.AllowLinkedNext)
                {
                    errorMessage = $"{ProcessProfileCatalog.GetDisplayName(first.Key)} 不允许串行联动。";
                    return false;
                }

                if (first.Key != ProcessKey.TurntableCalibration || second.Key != ProcessKey.TurntableTest)
                {
                    errorMessage = "当前版本仅支持：转台标定 -> 转台测试。";
                    return false;
                }

                if (!ValidateItem(first, out errorMessage) || !ValidateItem(second, out errorMessage))
                {
                    return false;
                }

                ExecutionMode = ProcessExecutionMode.Linked;
                return true;
            }

            errorMessage = "当前仅支持单工序或“转台标定+转台测试”联动。";
            return false;
        }

        private static bool ValidateItem(ProcessSelectionItem item, out string errorMessage)
        {
            errorMessage = null;
            if (item == null)
            {
                errorMessage = "工序项不能为空。";
                return false;
            }

            ProcessProfile profile = ProcessProfileCatalog.Get(item.Key);
            if (profile == null)
            {
                errorMessage = $"未知工序: {item.Key}";
                return false;
            }

            if (profile.TimeMode == ProcessTimeMode.Countdown && item.DurationSeconds <= 0)
            {
                errorMessage = $"{profile.DisplayName} 倒计时时长必须大于0秒。";
                return false;
            }

            return true;
        }
    }

    public static class ProcessProfileCatalog
    {
        private static readonly Dictionary<ProcessKey, ProcessProfile> BuiltInProfiles =
            new Dictionary<ProcessKey, ProcessProfile>
            {
                [ProcessKey.StaticTest] = new ProcessProfile
                {
                    Key = ProcessKey.StaticTest,
                    DisplayName = "静态测试",
                    TimeMode = ProcessTimeMode.Countdown,
                    RequiredDevices = new List<ExternalDeviceType> { ExternalDeviceType.Power },
                    VisibleWidgetKeys = new List<string> { "PowerRealtime", "CaptureCountdown" },
                    CapturePolicy = new ProcessCapturePolicy { DurationSeconds = 600 },
                    AllowLinkedNext = false
                },
                [ProcessKey.TemperatureCycleTest] = new ProcessProfile
                {
                    Key = ProcessKey.TemperatureCycleTest,
                    DisplayName = "温循测试",
                    TimeMode = ProcessTimeMode.Countdown,
                    RequiredDevices = new List<ExternalDeviceType> { ExternalDeviceType.Chamber, ExternalDeviceType.Power },
                    VisibleWidgetKeys = new List<string> { "PowerRealtime", "CaptureCountdown" },
                    CapturePolicy = new ProcessCapturePolicy { DurationSeconds = 1200 },
                    AllowLinkedNext = false
                },
                [ProcessKey.TemperatureCalibration] = new ProcessProfile
                {
                    Key = ProcessKey.TemperatureCalibration,
                    DisplayName = "温循标定",
                    TimeMode = ProcessTimeMode.Countdown,
                    RequiredDevices = new List<ExternalDeviceType> { ExternalDeviceType.Chamber, ExternalDeviceType.Power },
                    VisibleWidgetKeys = new List<string> { "PowerRealtime", "CaptureCountdown" },
                    CapturePolicy = new ProcessCapturePolicy { DurationSeconds = 900 },
                    AllowLinkedNext = false
                },
                [ProcessKey.TurntableCalibration] = new ProcessProfile
                {
                    Key = ProcessKey.TurntableCalibration,
                    DisplayName = "转台标定",
                    TimeMode = ProcessTimeMode.Countup,
                    RequiredDevices = new List<ExternalDeviceType> { ExternalDeviceType.Turntable, ExternalDeviceType.TurntableChamber, ExternalDeviceType.Power },
                    VisibleWidgetKeys = new List<string> { "TurntableRealtime", "PowerRealtime", "CaptureCountdown" },
                    CapturePolicy = new ProcessCapturePolicy { DurationSeconds = 0 },
                    AllowLinkedNext = true
                },
                [ProcessKey.TurntableTest] = new ProcessProfile
                {
                    Key = ProcessKey.TurntableTest,
                    DisplayName = "转台测试",
                    TimeMode = ProcessTimeMode.Countup,
                    RequiredDevices = new List<ExternalDeviceType> { ExternalDeviceType.Turntable, ExternalDeviceType.TurntableChamber, ExternalDeviceType.Power },
                    VisibleWidgetKeys = new List<string> { "TurntableRealtime", "PowerRealtime", "CaptureCountdown" },
                    CapturePolicy = new ProcessCapturePolicy { DurationSeconds = 0 },
                    AllowLinkedNext = false
                }
            };
        private static readonly Dictionary<ProcessKey, ProcessProfile> CustomProfiles =
            new Dictionary<ProcessKey, ProcessProfile>();

        public static IReadOnlyList<ProcessProfile> GetAll()
        {
            var list = BuiltInProfiles.Values.ToList();
            list.AddRange(CustomProfiles.Values);
            return list;
        }

        public static ProcessProfile Get(ProcessKey key)
        {
            if (CustomProfiles.TryGetValue(key, out ProcessProfile custom))
            {
                return custom;
            }

            return BuiltInProfiles.TryGetValue(key, out ProcessProfile profile) ? profile : null;
        }

        public static string GetDisplayName(ProcessKey key)
        {
            return Get(key)?.DisplayName ?? key.ToString();
        }

        public static void SetCustomProfiles(IEnumerable<ProcessProfile> profiles)
        {
            CustomProfiles.Clear();
            if (profiles == null)
            {
                return;
            }

            foreach (ProcessProfile profile in profiles)
            {
                if (profile == null)
                {
                    continue;
                }

                profile.IsBuiltIn = false;
                CustomProfiles[profile.Key] = profile;
            }
        }
    }
}
