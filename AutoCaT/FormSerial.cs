using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;
using AutoCaT.Communications;

namespace AutoCaT
{
    public partial class FormSerial : Form
    {
        private const int MaxSerialTargets = 6;
        private readonly IAppServices _services;
        private FormImuGridSerial _formImuGridSerial;
        private readonly List<ComboBox> _portSelectors = new List<ComboBox>();
        private readonly List<Label> _targetStatusLabels = new List<Label>();

        public FormSerial() : this(AppServicesProvider.Current)
        {
        }

        public FormSerial(IAppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            InitializeComponent();
            BuildSerialRows();
            LoadPorts();
            RefreshStatus();
        }

        private void BuildSerialRows()
        {
            panelSerialRows.Controls.Clear();
            _portSelectors.Clear();
            _targetStatusLabels.Clear();

            for (int i = 0; i < MaxSerialTargets; i++)
            {
                int targetIndex = i;
                var row = new Panel
                {
                    Width = panelSerialRows.Width - 8,
                    Height = 28
                };

                var lblTarget = new Label
                {
                    AutoSize = true,
                    Left = 4,
                    Top = 7,
                    Text = $"串口{targetIndex + 1}"
                };

                var cboPort = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Left = 72,
                    Top = 2,
                    Width = 140
                };

                var btnOpen = new Button
                {
                    Left = 220,
                    Top = 0,
                    Width = 90,
                    Height = 26,
                    Text = "打开",
                    Tag = targetIndex
                };
                btnOpen.Click += (_, __) => OpenTarget(targetIndex);

                var btnClose = new Button
                {
                    Left = 316,
                    Top = 0,
                    Width = 90,
                    Height = 26,
                    Text = "关闭",
                    Tag = targetIndex
                };
                btnClose.Click += (_, __) => CloseTarget(targetIndex);

                var lblState = new Label
                {
                    AutoSize = true,
                    Left = 420,
                    Top = 7,
                    Text = "未打开"
                };

                row.Controls.Add(lblTarget);
                row.Controls.Add(cboPort);
                row.Controls.Add(btnOpen);
                row.Controls.Add(btnClose);
                row.Controls.Add(lblState);
                panelSerialRows.Controls.Add(row);

                _portSelectors.Add(cboPort);
                _targetStatusLabels.Add(lblState);
            }
        }

        private void LoadPorts()
        {
            string[] ports = SerialPort.GetPortNames().OrderBy(p => p).ToArray();
            foreach (ComboBox selector in _portSelectors)
            {
                selector.Items.Clear();
                foreach (string port in ports)
                {
                    selector.Items.Add(port);
                }
                if (selector.Items.Count > 0)
                {
                    selector.SelectedIndex = 0;
                }
            }
        }

        private ITransportChannel GetSerialChannel()
        {
            return _services.TransportRegistry.GetChannel(TransportKind.Serial);
        }

        private void OpenTarget(int targetIndex)
        {
            ITransportChannel channel = GetSerialChannel();
            string portName = targetIndex >= 0 && targetIndex < _portSelectors.Count
                ? Convert.ToString(_portSelectors[targetIndex].SelectedItem)
                : string.Empty;
            bool ok = channel?.Connect(new Dictionary<string, object>
            {
                ["targetIndex"] = targetIndex,
                ["portName"] = portName
            }) == true;
            AppendLog(ok
                ? $"串口{targetIndex + 1}已打开(Stub){(string.IsNullOrWhiteSpace(portName) ? string.Empty : $" [{portName}]")}"
                : $"串口{targetIndex + 1}打开失败");
            RefreshStatus();
        }

        private void CloseTarget(int targetIndex)
        {
            ITransportChannel channel = GetSerialChannel();
            bool ok = channel?.Disconnect(new Dictionary<string, object>
            {
                ["targetIndex"] = targetIndex
            }) == true;
            AppendLog(ok ? $"串口{targetIndex + 1}已关闭" : $"串口{targetIndex + 1}关闭失败");
            RefreshStatus();
        }

        private void btnImuGrid_Click(object sender, EventArgs e)
        {
            if (_formImuGridSerial == null || _formImuGridSerial.IsDisposed)
            {
                _formImuGridSerial = new FormImuGridSerial();
            }

            _formImuGridSerial.ShowDialog(this);
            AppendLog("已打开串口 IMU 网格设置。");
        }

        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            LoadPorts();
            AppendLog("串口列表已刷新。");
        }

        private void btnOpenAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < MaxSerialTargets; i++)
            {
                OpenTarget(i);
            }
            AppendLog("已执行全部串口打开。");
        }

        private void btnCloseAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < MaxSerialTargets; i++)
            {
                CloseTarget(i);
            }
            AppendLog("已执行全部串口关闭。");
        }

        private void RefreshStatus()
        {
            ITransportChannel channel = GetSerialChannel();
            IReadOnlyList<int> opened = channel?.GetOpenedTargets() ?? Array.Empty<int>();
            lblStatus.Text = "状态: " + (opened.Count > 0
                ? $"已连接({opened.Count}/{MaxSerialTargets})"
                : "未连接");

            for (int i = 0; i < _targetStatusLabels.Count; i++)
            {
                bool isOpen = opened.Contains(i);
                _targetStatusLabels[i].Text = isOpen ? "已打开" : "未打开";
                _targetStatusLabels[i].ForeColor = isOpen ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            }
        }

        private void AppendLog(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}");
        }
    }
}
