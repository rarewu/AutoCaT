using System.Collections.Generic;
using System.Windows.Forms;

namespace AutoCaT.UI.TopArea.Controls
{
    public partial class UcPowerRealtime : UserControl, ITopAreaWidget
    {
        private Dictionary<string, string> _options = new Dictionary<string, string>();

        public UcPowerRealtime()
        {
            InitializeComponent();
        }

        public void ApplyOptions(Dictionary<string, string> options)
        {
            _options = options ?? new Dictionary<string, string>();
        }

        public void BindContext(TopAreaWidgetContext context)
        {
            txtPowerStatus.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("电源状态", context?.PowerStatus ?? "未连接"), context);
            txtVoltage.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("电压", context?.PowerVoltage ?? "0.0V"), context);
            txtCurrent.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("电流", context?.PowerCurrent ?? "0.0A"), context);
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
