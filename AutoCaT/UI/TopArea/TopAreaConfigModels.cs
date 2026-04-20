using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoCaT.UI.TopArea
{
    public enum TopAreaWidgetType
    {
        ProcessInfo,
        ProductInfo,
        DeviceStatus,
        ProcessRuntime,
        TurntableStatus,
        CustomKeyValue
    }

    public class TopAreaSlotConfig
    {
        private const string ProcessInfoKey = "ProcessInfo";
        private const string ProductInfoKey = "ProductInfo";
        private const string PowerRealtimeKey = "PowerRealtime";
        private const string TurntableRealtimeKey = "TurntableRealtime";
        private const string CaptureCountdownKey = "CaptureCountdown";

        public int SlotIndex { get; set; }
        public bool Visible { get; set; } = true;
        /// <summary>
        /// Legacy compatibility field. Primary field is WidgetKey.
        /// </summary>
        public TopAreaWidgetType WidgetType { get; set; } = TopAreaWidgetType.CustomKeyValue;
        public string WidgetKey { get; set; } = string.Empty;
        public List<TopAreaWidgetOption> WidgetOptions { get; set; } = new List<TopAreaWidgetOption>();
        public string Title { get; set; } = string.Empty;
        /// <summary>
        /// Legacy compatibility field. Primary field is WidgetOptions.
        /// </summary>
        public string ContentTemplate { get; set; } = string.Empty;

        public string GetEffectiveWidgetKey()
        {
            EnsurePrimaryFields();
            return string.IsNullOrWhiteSpace(WidgetKey) ? ProcessInfoKey : WidgetKey.Trim();
        }

        public void EnsurePrimaryFields()
        {
            if (WidgetOptions == null)
            {
                WidgetOptions = new List<TopAreaWidgetOption>();
            }

            bool widgetKeyFromLegacy = false;
            if (string.IsNullOrWhiteSpace(WidgetKey))
            {
                WidgetKey = MapWidgetTypeToWidgetKey(WidgetType);
                widgetKeyFromLegacy = true;
            }
            WidgetKey = string.IsNullOrWhiteSpace(WidgetKey) ? ProcessInfoKey : WidgetKey.Trim();

            bool optionsFromLegacy = false;
            if ((WidgetOptions == null || WidgetOptions.Count == 0) && !string.IsNullOrWhiteSpace(ContentTemplate))
            {
                WidgetOptions = ParseTemplateToOptions(ContentTemplate);
                optionsFromLegacy = WidgetOptions.Count > 0;
            }

            // Keep legacy fields in sync during transition period.
            WidgetType = MapWidgetKeyToWidgetType(WidgetKey);
            ContentTemplate = BuildTemplateFromOptions(WidgetOptions);

            // 旧版默认把「工序」选项写死为「转台测试」，无法随工序配置更新；迁移为占位符。
            if (string.Equals(WidgetKey, ProcessInfoKey, StringComparison.OrdinalIgnoreCase))
            {
                bool changed = false;
                foreach (TopAreaWidgetOption option in WidgetOptions)
                {
                    if (option != null &&
                        string.Equals(option.Key?.Trim(), "工序", StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(option.Value?.Trim(), "转台测试", StringComparison.Ordinal))
                    {
                        option.Value = "{ProcessName}";
                        changed = true;
                    }
                }

                if (changed)
                {
                    ContentTemplate = BuildTemplateFromOptions(WidgetOptions);
                }
            }

            if (widgetKeyFromLegacy || optionsFromLegacy)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"TopAreaConfig migrate slot={SlotIndex}, " +
                    $"WidgetKeyFromLegacy={widgetKeyFromLegacy}, OptionsFromLegacy={optionsFromLegacy}");
            }
        }

        public Dictionary<string, string> GetOptionMap()
        {
            EnsurePrimaryFields();
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (TopAreaWidgetOption option in WidgetOptions)
            {
                if (option == null || string.IsNullOrWhiteSpace(option.Key))
                {
                    continue;
                }
                result[option.Key.Trim()] = (option.Value ?? string.Empty).Trim();
            }

            return result;
        }

        public void SetOptionMap(Dictionary<string, string> options)
        {
            WidgetOptions = options == null
                ? new List<TopAreaWidgetOption>()
                : options.Select(item => new TopAreaWidgetOption
                {
                    Key = item.Key ?? string.Empty,
                    Value = item.Value ?? string.Empty
                }).ToList();
            EnsurePrimaryFields();
        }

        private static List<TopAreaWidgetOption> ParseTemplateToOptions(string contentTemplate)
        {
            var result = new List<TopAreaWidgetOption>();
            if (string.IsNullOrWhiteSpace(contentTemplate))
            {
                return result;
            }

            var rows = contentTemplate.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string row in rows)
            {
                string[] parts = row.Split(new[] { '=' }, 2);
                string key = parts.Length > 0 ? (parts[0] ?? string.Empty).Trim() : string.Empty;
                if (string.IsNullOrWhiteSpace(key))
                {
                    continue;
                }

                string value = parts.Length > 1 ? (parts[1] ?? string.Empty).Trim() : string.Empty;
                result.Add(new TopAreaWidgetOption { Key = key, Value = value });
            }

            return result;
        }

        private static string BuildTemplateFromOptions(List<TopAreaWidgetOption> widgetOptions)
        {
            if (widgetOptions == null || widgetOptions.Count == 0)
            {
                return string.Empty;
            }

            return string.Join(";", widgetOptions
                .Where(o => o != null && !string.IsNullOrWhiteSpace(o.Key))
                .Select(o => $"{o.Key?.Trim()}={o.Value?.Trim()}"));
        }

        public static string MapWidgetTypeToWidgetKey(TopAreaWidgetType widgetType)
        {
            switch (widgetType)
            {
                case TopAreaWidgetType.ProcessInfo:
                    return ProcessInfoKey;
                case TopAreaWidgetType.ProductInfo:
                    return ProductInfoKey;
                case TopAreaWidgetType.DeviceStatus:
                    return PowerRealtimeKey;
                case TopAreaWidgetType.ProcessRuntime:
                    return CaptureCountdownKey;
                case TopAreaWidgetType.TurntableStatus:
                    return TurntableRealtimeKey;
                default:
                    return ProcessInfoKey;
            }
        }

        public static TopAreaWidgetType MapWidgetKeyToWidgetType(string widgetKey)
        {
            if (string.Equals(widgetKey, ProcessInfoKey, StringComparison.OrdinalIgnoreCase))
            {
                return TopAreaWidgetType.ProcessInfo;
            }
            if (string.Equals(widgetKey, ProductInfoKey, StringComparison.OrdinalIgnoreCase))
            {
                return TopAreaWidgetType.ProductInfo;
            }
            if (string.Equals(widgetKey, PowerRealtimeKey, StringComparison.OrdinalIgnoreCase))
            {
                return TopAreaWidgetType.DeviceStatus;
            }
            if (string.Equals(widgetKey, CaptureCountdownKey, StringComparison.OrdinalIgnoreCase))
            {
                return TopAreaWidgetType.ProcessRuntime;
            }
            if (string.Equals(widgetKey, TurntableRealtimeKey, StringComparison.OrdinalIgnoreCase))
            {
                return TopAreaWidgetType.TurntableStatus;
            }
            return TopAreaWidgetType.CustomKeyValue;
        }
    }

    public class TopAreaWidgetOption
    {
        public string Key { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }

    public class TopAreaLayoutConfig
    {
        public string ProcessName { get; set; } = "默认工序";
        public List<TopAreaSlotConfig> Slots { get; set; } = new List<TopAreaSlotConfig>();
    }

    public class TopAreaConfigRoot
    {
        public const int CurrentSchemaVersion = 2;

        public int SchemaVersion { get; set; } = CurrentSchemaVersion;
        public string ActiveProcessName { get; set; } = "默认工序";
        public List<TopAreaLayoutConfig> Layouts { get; set; } = new List<TopAreaLayoutConfig>();

        public void Normalize()
        {
            SchemaVersion = CurrentSchemaVersion;
            if (Layouts == null)
            {
                Layouts = new List<TopAreaLayoutConfig>();
            }

            foreach (TopAreaLayoutConfig layout in Layouts)
            {
                if (layout == null)
                {
                    continue;
                }

                if (layout.Slots == null)
                {
                    layout.Slots = new List<TopAreaSlotConfig>();
                }

                for (int i = 0; i < layout.Slots.Count; i++)
                {
                    TopAreaSlotConfig slot = layout.Slots[i];
                    if (slot == null)
                    {
                        slot = new TopAreaSlotConfig { SlotIndex = i };
                        layout.Slots[i] = slot;
                    }

                    slot.EnsurePrimaryFields();
                }
            }
        }

        public static TopAreaConfigRoot CreateDefault()
        {
            TopAreaConfigRoot root = new TopAreaConfigRoot
            {
                ActiveProcessName = "默认工序",
                Layouts = new List<TopAreaLayoutConfig>
                {
                    new TopAreaLayoutConfig
                    {
                        ProcessName = "默认工序",
                        Slots = new List<TopAreaSlotConfig>
                        {
                            new TopAreaSlotConfig
                            {
                                SlotIndex = 0,
                                WidgetType = TopAreaWidgetType.ProcessInfo,
                                WidgetKey = "ProcessInfo",
                                Title = "工序信息",
                                WidgetOptions = new List<TopAreaWidgetOption>
                                {
                                    new TopAreaWidgetOption { Key = "工序", Value = "{ProcessName}" },
                                    new TopAreaWidgetOption { Key = "操作员", Value = "AG001" }
                                },
                                ContentTemplate = "工序={ProcessName};操作员=AG001"
                            },
                            new TopAreaSlotConfig
                            {
                                SlotIndex = 1,
                                WidgetType = TopAreaWidgetType.ProductInfo,
                                WidgetKey = "ProductInfo",
                                Title = "产品信息",
                                WidgetOptions = new List<TopAreaWidgetOption>
                                {
                                    new TopAreaWidgetOption { Key = "型号", Value = "IMU5131" },
                                    new TopAreaWidgetOption { Key = "产品状态", Value = "SOP" }
                                },
                                ContentTemplate = "型号=IMU5131;产品状态=SOP"
                            },
                            new TopAreaSlotConfig
                            {
                                SlotIndex = 2,
                                WidgetType = TopAreaWidgetType.ProcessRuntime,
                                WidgetKey = "CaptureCountdown",
                                Title = "采数倒计时",
                                WidgetOptions = new List<TopAreaWidgetOption>
                                {
                                    new TopAreaWidgetOption { Key = "倒计时", Value = "{Countdown}" }
                                },
                                ContentTemplate = "倒计时={Countdown};实时条数={RealtimeCount}"
                            },
                            new TopAreaSlotConfig
                            {
                                SlotIndex = 3,
                                WidgetType = TopAreaWidgetType.DeviceStatus,
                                WidgetKey = "PowerRealtime",
                                Title = "电源实时监视",
                                WidgetOptions = new List<TopAreaWidgetOption>
                                {
                                    new TopAreaWidgetOption { Key = "电源状态", Value = "{PowerStatus}" },
                                    new TopAreaWidgetOption { Key = "电压", Value = "{PowerVoltage}" },
                                    new TopAreaWidgetOption { Key = "电流", Value = "{PowerCurrent}" }
                                },
                                ContentTemplate = "电源状态={PowerStatus};电压={PowerVoltage};电流={PowerCurrent}"
                            },
                            new TopAreaSlotConfig
                            {
                                SlotIndex = 4,
                                WidgetType = TopAreaWidgetType.TurntableStatus,
                                WidgetKey = "TurntableRealtime",
                                Title = "转台实时信息",
                                WidgetOptions = new List<TopAreaWidgetOption>
                                {
                                    new TopAreaWidgetOption { Key = "转台连接", Value = "{TurntableConnected}" },
                                    new TopAreaWidgetOption { Key = "外框速度", Value = "{OuterFrameSpeed}" },
                                    new TopAreaWidgetOption { Key = "外框位置", Value = "{OuterFramePosition}" },
                                    new TopAreaWidgetOption { Key = "内框速度", Value = "{InnerFrameSpeed}" },
                                    new TopAreaWidgetOption { Key = "内框位置", Value = "{InnerFramePosition}" }
                                },
                                ContentTemplate = "转台连接={TurntableConnected};外框速度={OuterFrameSpeed};外框位置={OuterFramePosition};内框速度={InnerFrameSpeed};内框位置={InnerFramePosition}"
                            }
                        }
                    }
                }
            };
            root.Normalize();
            return root;
        }
    }

    public class TopAreaWidgetContext
    {
        public bool IsCapturing { get; set; }
        public int RealtimeDataCount { get; set; }
        public bool CanConnected { get; set; }
        public string ProcessName { get; set; }
        public string NextProcessNames { get; set; }
        public string ProcessStepText { get; set; }
        public string OperatorName { get; set; }
        public string ProductModel { get; set; }
        public string ProductStatus { get; set; }
        public string PowerStatus { get; set; }
        public string PowerVoltage { get; set; }
        public string PowerCurrent { get; set; }
        public string TurntableConnected { get; set; }
        public string OuterFrameSpeed { get; set; }
        public string OuterFramePosition { get; set; }
        public string InnerFrameSpeed { get; set; }
        public string InnerFramePosition { get; set; }
        public string TurntableStatus { get; set; }
        public string TurntableSpeed { get; set; }
        public string TurntablePosition { get; set; }
        public string CountdownText { get; set; }
    }
}
