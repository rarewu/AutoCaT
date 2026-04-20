using System.Collections.Generic;
using System.Windows.Forms;

namespace AutoCaT.UI.TopArea.Controls
{
    public partial class UcProductInfo : UserControl, ITopAreaWidget
    {
        private Dictionary<string, string> _options = new Dictionary<string, string>();

        public UcProductInfo()
        {
            InitializeComponent();
        }

        public void ApplyOptions(Dictionary<string, string> options)
        {
            _options = options ?? new Dictionary<string, string>();
        }

        public void BindContext(TopAreaWidgetContext context)
        {
            txtProductModel.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("型号", context?.ProductModel ?? "N/A"), context);
            txtProductStatus.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("产品状态", context?.ProductStatus ?? "待机"), context);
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
