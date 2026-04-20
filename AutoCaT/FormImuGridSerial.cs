using System;
using System.Windows.Forms;

namespace AutoCaT
{
    public partial class FormImuGridSerial : Form
    {
        private SerialImuGridConfig _config;

        public FormImuGridSerial()
        {
            InitializeComponent();
            _config = SerialImuGridConfig.Load();
            LoadConfigToUI();
        }

        private void LoadConfigToUI()
        {
            numMcusPerPort.Value = _config.McusPerPort;
            numImusPerMcu.Value = _config.ImusPerMcu;
            numImusPerRow.Value = _config.ImusPerRow;
            numMcusPerRow.Value = _config.McusPerRow;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _config.McusPerPort = (int)numMcusPerPort.Value;
            _config.ImusPerMcu = (int)numImusPerMcu.Value;
            _config.ImusPerRow = (int)numImusPerRow.Value;
            _config.McusPerRow = (int)numMcusPerRow.Value;
            _config.Save();
            MessageBox.Show("串口 IMU 配置已保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
