using System.Collections.Generic;
using System.Windows.Forms;

namespace AutoCaT.UI.TopArea.Controls
{
    public partial class UcCaptureCountdown : UserControl, ITopAreaWidget
    {
        private Dictionary<string, string> _options = new Dictionary<string, string>();

        public UcCaptureCountdown()
        {
            InitializeComponent();
        }

        public void ApplyOptions(Dictionary<string, string> options)
        {
            _options = options ?? new Dictionary<string, string>();
        }

        public void BindContext(TopAreaWidgetContext context)
        {
            txtCaptureStatus.Text = context != null && context.IsCapturing ? "采集中" : "未采集";
            txtCountdown.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("倒计时", context?.CountdownText ?? "--"), context);
            txtRealtimeCount.Text = context?.RealtimeDataCount.ToString() ?? "0";
        }

        private string GetOption(string key, string fallback)
        {
            if (_options != null && _options.TryGetValue(key, out string value) && !string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            return fallback;
        }
    }
}
