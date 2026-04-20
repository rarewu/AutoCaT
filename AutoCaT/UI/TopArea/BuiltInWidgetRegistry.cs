using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AutoCaT.UI.TopArea.Controls;

namespace AutoCaT.UI.TopArea
{
    public class BuiltInWidgetRegistry
    {
        private sealed class HostRenderState
        {
            public string WidgetKey { get; set; }

            public ITopAreaWidget Widget { get; set; }
        }

        public const string ProcessInfoKey = "ProcessInfo";
        public const string ProductInfoKey = "ProductInfo";
        public const string PowerRealtimeKey = "PowerRealtime";
        public const string TurntableRealtimeKey = "TurntableRealtime";
        public const string CaptureCountdownKey = "CaptureCountdown";

        public static readonly string[] BuiltInWidgetKeys =
        {
            ProcessInfoKey,
            ProductInfoKey,
            PowerRealtimeKey,
            TurntableRealtimeKey,
            CaptureCountdownKey
        };

        private readonly Dictionary<string, Func<ITopAreaWidget>> _widgetFactories;

        public BuiltInWidgetRegistry()
        {
            _widgetFactories = new Dictionary<string, Func<ITopAreaWidget>>(StringComparer.OrdinalIgnoreCase)
            {
                [ProcessInfoKey] = () => new UcProcessInfo(),
                [ProductInfoKey] = () => new UcProductInfo(),
                [PowerRealtimeKey] = () => new UcPowerRealtime(),
                [TurntableRealtimeKey] = () => new UcTurntableRealtime(),
                [CaptureCountdownKey] = () => new UcCaptureCountdown()
            };
        }

        public void Render(GroupBox host, TopAreaSlotConfig slotConfig, TopAreaWidgetContext context)
        {
            if (host == null || slotConfig == null)
            {
                return;
            }

            host.Visible = slotConfig.Visible;
            host.Text = string.IsNullOrWhiteSpace(slotConfig.Title) ? $"区域{slotConfig.SlotIndex + 1}" : slotConfig.Title;
            if (!host.Visible)
            {
                return;
            }

            string widgetKey = ResolveWidgetKey(slotConfig);
            if (!(host.Tag is HostRenderState state) || state.Widget == null || !string.Equals(state.WidgetKey, widgetKey, StringComparison.OrdinalIgnoreCase))
            {
                if (!_widgetFactories.TryGetValue(widgetKey, out Func<ITopAreaWidget> factory))
                {
                    factory = _widgetFactories[ProcessInfoKey];
                    widgetKey = ProcessInfoKey;
                }

                ClearHostControls(host);
                ITopAreaWidget widget = factory();
                if (!(widget is Control control))
                {
                    return;
                }

                control.Dock = DockStyle.Fill;
                host.Controls.Add(control);

                state = new HostRenderState
                {
                    WidgetKey = widgetKey,
                    Widget = widget
                };
                host.Tag = state;
            }

            state.Widget.ApplyOptions(slotConfig.GetOptionMap());
            state.Widget.BindContext(context);
        }

        private static string ResolveWidgetKey(TopAreaSlotConfig slotConfig)
        {
            return slotConfig?.GetEffectiveWidgetKey() ?? ProcessInfoKey;
        }

        private static void ClearHostControls(GroupBox host)
        {
            foreach (Control control in host.Controls)
            {
                control.Dispose();
            }

            host.Controls.Clear();
            host.Tag = null;
        }
    }
}
