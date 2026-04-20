using System;
using System.Windows.Forms;

namespace AutoCaT
{
    public partial class FormImuGrid : Form
    {
        private FixtureConfig _config;

        public FormImuGrid()
        {
            InitializeComponent();
            _config = FixtureConfig.Load();
            LoadConfigToUI();
        }

        private void LoadConfigToUI()
        {
            numFixtureCount.Value = _config.FixtureCount;
            numMcusPerFixture.Value = _config.McusPerFixture;
            numImusPerMcu.Value = _config.ImusPerMcu;
            numImusPerRow.Value = _config.ImusPerRow;
            numMcusPerRow.Value = _config.McusPerRow;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _config.FixtureCount = (int)numFixtureCount.Value;
            _config.McusPerFixture = (int)numMcusPerFixture.Value;
            _config.ImusPerMcu = (int)numImusPerMcu.Value;
            _config.ImusPerRow = (int)numImusPerRow.Value;
            _config.McusPerRow = (int)numMcusPerRow.Value;
            _config.Save();
            MessageBox.Show("配置保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
