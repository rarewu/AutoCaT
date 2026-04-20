using System;
using System.Collections.Generic;

namespace AutoCaT.UI.TopArea.Controls
{
    public static class TopAreaOptionHelper
    {
        public static Dictionary<string, string> ParseTextOptions(string text)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(text))
            {
                return result;
            }

            var rows = text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string row in rows)
            {
                string[] parts = row.Split(new[] { '=' }, 2);
                string key = parts.Length > 0 ? (parts[0] ?? string.Empty).Trim() : string.Empty;
                if (string.IsNullOrWhiteSpace(key))
                {
                    continue;
                }

                string value = parts.Length > 1 ? (parts[1] ?? string.Empty).Trim() : string.Empty;
                result[key] = value;
            }

            return result;
        }

        public static string ToTextOptions(Dictionary<string, string> options)
        {
            if (options == null || options.Count == 0)
            {
                return string.Empty;
            }

            var rows = new List<string>();
            foreach (var item in options)
            {
                rows.Add($"{item.Key}={item.Value}");
            }
            return string.Join(";", rows);
        }

        public static string ResolveTemplate(string rawValue, TopAreaWidgetContext context)
        {
            string value = rawValue ?? string.Empty;
            if (context == null)
            {
                return value;
            }

            return value
                .Replace("{CaptureStatus}", context.IsCapturing ? "采集中" : "未采集")
                .Replace("{RealtimeCount}", context.RealtimeDataCount.ToString())
                .Replace("{CanConnection}", context.CanConnected ? "已连接" : "未连接")
                .Replace("{ProcessName}", context.ProcessName ?? string.Empty)
                .Replace("{NextProcesses}", context.NextProcessNames ?? string.Empty)
                .Replace("{ProcessStep}", context.ProcessStepText ?? string.Empty)
                .Replace("{Operator}", context.OperatorName ?? string.Empty)
                .Replace("{ProductModel}", context.ProductModel ?? string.Empty)
                .Replace("{ProductStatus}", context.ProductStatus ?? string.Empty)
                .Replace("{PowerStatus}", context.PowerStatus ?? string.Empty)
                .Replace("{PowerVoltage}", context.PowerVoltage ?? string.Empty)
                .Replace("{PowerCurrent}", context.PowerCurrent ?? string.Empty)
                .Replace("{TurntableConnected}", context.TurntableConnected ?? string.Empty)
                .Replace("{OuterFrameSpeed}", context.OuterFrameSpeed ?? string.Empty)
                .Replace("{OuterFramePosition}", context.OuterFramePosition ?? string.Empty)
                .Replace("{InnerFrameSpeed}", context.InnerFrameSpeed ?? string.Empty)
                .Replace("{InnerFramePosition}", context.InnerFramePosition ?? string.Empty)
                .Replace("{TurntableStatus}", context.TurntableStatus ?? string.Empty)
                .Replace("{TurntableSpeed}", context.TurntableSpeed ?? string.Empty)
                .Replace("{TurntablePosition}", context.TurntablePosition ?? string.Empty)
                .Replace("{Countdown}", context.CountdownText ?? string.Empty);
        }
    }
}
