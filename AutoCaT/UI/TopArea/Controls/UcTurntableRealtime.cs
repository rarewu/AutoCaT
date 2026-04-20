using System.Collections.Generic;
using System.Windows.Forms;

namespace AutoCaT.UI.TopArea.Controls
{
    public partial class UcTurntableRealtime : UserControl, ITopAreaWidget
    {
        private Dictionary<string, string> _options = new Dictionary<string, string>();

        public UcTurntableRealtime()
        {
            InitializeComponent();
        }

        public void ApplyOptions(Dictionary<string, string> options)
        {
            _options = options ?? new Dictionary<string, string>();
        }

        public void BindContext(TopAreaWidgetContext context)
        {
            txtTurntableConnected.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("转台连接", context?.TurntableConnected ?? "未连接"), context);
            txtOuterFrameSpeed.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("外框速度", context?.OuterFrameSpeed ?? "0"), context);
            txtOuterFramePosition.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("外框位置", context?.OuterFramePosition ?? "0"), context);
            txtInnerFrameSpeed.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("内框速度", context?.InnerFrameSpeed ?? "0"), context);
            txtInnerFramePosition.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("内框位置", context?.InnerFramePosition ?? "0"), context);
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
