using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AutoCaT.UI.TopArea.Controls
{
    public partial class UcProcessInfo : UserControl, ITopAreaWidget
    {
        private Dictionary<string, string> _options = new Dictionary<string, string>();

        public UcProcessInfo()
        {
            InitializeComponent();
        }

        public void ApplyOptions(Dictionary<string, string> options)
        {
            _options = options ?? new Dictionary<string, string>();
        }

        public void BindContext(TopAreaWidgetContext context)
        {
            // 使用 {ProcessName} 占位符，使工序配置保存后 TopAreaWidgetContext.ProcessName 能反映到界面。
            // 旧版若将「工序」写死为字面量，ResolveTemplate 不会替换，见 TopAreaSlotConfig 中的迁移逻辑。
            txtProcessName.Text = TopAreaOptionHelper.ResolveTemplate(GetOption("工序", "{ProcessName}"), context);
            txtOperator.Text = string.IsNullOrWhiteSpace(context?.NextProcessNames)
                ? "无"
                : context.NextProcessNames;
            txtCaptureStatus.Text = context != null && context.IsCapturing ? $"执行中 {context.ProcessStepText}" : "未采集";

            if (txtProcessName.Font.Size < 10.9f || txtProcessName.Font.Style != FontStyle.Bold)
            {
                txtProcessName.Font = new Font(txtProcessName.Font.FontFamily, 11f, FontStyle.Bold);
            }
            lblOperator.Text = "后工序";
            lblCaptureStatus.Text = "执行态";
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
