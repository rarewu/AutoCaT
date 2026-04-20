
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Turntable;

namespace AutoCaT
{
    public partial class FormTurntable : Form
    {
        private static Jiujiang _jiujiangInstance;
        private static bool _isConnected;
        private static string _selectedPort;
        private static string _selectedTurntableType;

        public FormTurntable()
        {
            InitializeComponent();
        }

        public bool IsTurntableConnected => _isConnected;

        public string OuterVelocityText => txbOuterVelocity?.Text ?? "0";

        public string OuterPositionText => txbOuterPos?.Text ?? "0";

        public string InnerVelocityText => txbInnerVelocity?.Text ?? "0";

        public string InnerPositionText => txbInnerPos?.Text ?? "0";

        private void RefreshComPorts()
        {
            string[] ports = SerialPort.GetPortNames();

            string selectedTurntable = cbx_TurntablePort.SelectedItem as string;

            cbx_TurntablePort.Items.Clear();
            cbx_TurntablePort.Items.AddRange(ports);
            if (ports.Contains(selectedTurntable))
            {
                cbx_TurntablePort.SelectedItem = selectedTurntable;
            }
            else if (_selectedPort != null && ports.Contains(_selectedPort))
            {
                cbx_TurntablePort.SelectedItem = _selectedPort;
            }
        }

        private void FormTurntable_Load(object sender, EventArgs e)
        {
            RefreshComPorts();
            UIInitial();

            if (_selectedPort != null)
            {
                cbx_TurntablePort.SelectedItem = _selectedPort;
            }
            if (_selectedTurntableType != null && cob_TurntableType.Items.Contains(_selectedTurntableType))
            {
                cob_TurntableType.SelectedItem = _selectedTurntableType;
            }

            UpdateConnectionStatus();
        }

        private void UIInitial()
        {
            cob_TurntableType.Items.Clear();
            cob_TurntableType.Items.Add("GWS");
            cob_TurntableType.Items.Add("JiuJiang");
            cob_TurntableType.SelectedIndex = 0;
        }

        private void FormTurntable_FormClosing(object sender, FormClosingEventArgs e)
        {
            uiTimer.Stop();
        }

        private void btn_ConnectTurntable_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_isConnected)
                {
                    string tblPort = cbx_TurntablePort.Text;
                    if (string.IsNullOrEmpty(tblPort))
                    {
                        MessageBox.Show("请选择转台串口", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int tblBaud = 115200;
                    _jiujiangInstance = new Jiujiang(tblPort, tblBaud, Parity.None, 8, StopBits.One);
                    _isConnected = true;
                    _selectedPort = tblPort;
                    _selectedTurntableType = cob_TurntableType.SelectedItem as string;

                    uiTimer.Start();
                    btn_ConnectTurntable.Text = "断开转台";
                }
                else
                {
                    uiTimer.Stop();
                    _jiujiangInstance = null;
                    _isConnected = false;
                    btn_ConnectTurntable.Text = "连接转台";
                }

                UpdateConnectionStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"操作失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateConnectionStatus()
        {
            if (_isConnected)
            {
                btn_ConnectTurntable.Text = "断开转台";
                btn_ConnectTurntable.BackColor = Color.LightGreen;
            }
            else
            {
                btn_ConnectTurntable.Text = "连接转台";
                btn_ConnectTurntable.BackColor = SystemColors.Control;
            }
        }

        private void uiTimer_Tick(object sender, EventArgs e)
        {
            if (_jiujiangInstance != null)
            {
                txbInnerPos.Text = Jiujiang.tableState.innerpos.ToString();
                txbOuterPos.Text = Jiujiang.tableState.outerpos.ToString();
                txbInnerVelocity.Text = Jiujiang.tableState.innervel.ToString();
                txbOuterVelocity.Text = Jiujiang.tableState.outervel.ToString();
            }
        }

        private void gp21_Enter(object sender, EventArgs e)
        {

        }
    }
}
