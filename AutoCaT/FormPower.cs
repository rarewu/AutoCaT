using System;
using System.Globalization;
using System.Windows.Forms;
using AutoCaT.Power;

namespace AutoCaT
{
    public partial class FormPower : Form
    {
        private readonly IPowerControlService _powerService;

        public FormPower(IPowerControlService powerService)
        {
            _powerService = powerService ?? throw new ArgumentNullException(nameof(powerService));
            InitializeComponent();
        }

        private void FormPowerControl_Load(object sender, EventArgs e)
        {
            RefreshConnectionStatus();
        }

        private void btnPowerOn_Click(object sender, EventArgs e)
        {
            if (_powerService.TurnOn(out string error))
            {
                ShowMessage("电源已开启。");
                RefreshConnectionStatus();
                return;
            }

            ShowError(error);
        }

        private void btnPowerOff_Click(object sender, EventArgs e)
        {
            if (_powerService.TurnOff(out string error))
            {
                ShowMessage("电源已关闭。");
                RefreshConnectionStatus();
                return;
            }

            ShowError(error);
        }

        private void btnSetVoltageAll_Click(object sender, EventArgs e)
        {
            if (!TryParseVoltage(out double voltage))
            {
                return;
            }

            if (_powerService.SetVoltage(voltage, out string error))
            {
                ShowMessage($"已设置全部通道电压为 {voltage:0.###}V。");
                return;
            }

            ShowError(error);
        }

        private void btnSetVoltageByChannel_Click(object sender, EventArgs e)
        {
            if (!TryParseVoltage(out double voltage))
            {
                return;
            }

            if (!int.TryParse(txtChannel.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int channel) || channel <= 0)
            {
                ShowError("通道号格式错误，请输入正整数。");
                return;
            }

            if (_powerService.SetVoltage(channel, voltage, out string error))
            {
                ShowMessage($"已设置通道 {channel} 电压为 {voltage:0.###}V。");
                return;
            }

            ShowError(error);
        }

        private void btnReadVoltage_Click(object sender, EventArgs e)
        {
            if (_powerService.TryReadVoltage(out double voltage, out string error))
            {
                txtReadVoltage.Text = voltage.ToString("0.00", CultureInfo.InvariantCulture) + " V";
                RefreshConnectionStatus();
                ShowMessage("读取电压成功。");
                return;
            }

            ShowError(error);
        }

        private void btnReadCurrent_Click(object sender, EventArgs e)
        {
            if (_powerService.TryReadCurrent(out double current, out string error))
            {
                txtReadCurrent.Text = current.ToString("0.00", CultureInfo.InvariantCulture) + " A";
                RefreshConnectionStatus();
                ShowMessage("读取电流成功。");
                return;
            }

            ShowError(error);
        }

        private bool TryParseVoltage(out double voltage)
        {
            if (double.TryParse(txtVoltage.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out voltage)
                || double.TryParse(txtVoltage.Text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out voltage))
            {
                if (voltage >= 0)
                {
                    return true;
                }
            }

            ShowError("电压格式错误，请输入大于等于 0 的数字。");
            return false;
        }

        private void RefreshConnectionStatus()
        {
            bool connected = _powerService.TryReadVoltage(out _, out _)
                || _powerService.TryReadCurrent(out _, out _);
            txtStatus.Text = connected ? "在线" : "离线";
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message ?? string.Empty;
        }

        private void ShowError(string error)
        {
            lblMessage.Text = "错误: " + (string.IsNullOrWhiteSpace(error) ? "未知错误" : error);
            txtStatus.Text = "离线";
        }
    }
}
