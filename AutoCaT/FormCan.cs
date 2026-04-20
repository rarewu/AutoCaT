using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AutoCaT.Communications;
using AutoCaT.DataFlow;
using AutoCaT.Protocols;
using CommErrorEventArgs = AutoCaT.Communications.ErrorEventArgs;

namespace AutoCaT
{
    public partial class FormCan : Form
    {
        private readonly IAppServices _services;
        private ICommunicator _canfdManager;
        private ProtocolManager _protocolManager;
        private DataFlowCoordinator _dataCoordinator;
        private readonly HashSet<int> _selectedDeviceIndices = new HashSet<int>();
        private FormCommand _formProductCommand;
        private FormImuGrid _formImuGrid;

        public DataFlowCoordinator DataCoordinator => _dataCoordinator;

        public FormCan() : this(AppServicesProvider.Current)
        {
        }

        public FormCan(IAppServices services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            InitializeComponent();

            _canfdManager = _services.CanfdManager;
            _protocolManager = _services.ProtocolManager;
            _dataCoordinator = _services.DataCoordinator;

            SubscribeEvents();

            this.Load += FormSettings_Load;
            this.FormClosing += FormSettings_FormClosing;
        }


        /// <summary>
        /// 事件订阅
        /// </summary>
        private void SubscribeEvents()
        {
            _canfdManager.ConnectionStatusChanged += CanfdManager_ConnectionStatusChanged;
            _canfdManager.ErrorOccurred += CanfdManager_ErrorOccurred;

            _dataCoordinator.SaveStatusChanged += DataCoordinator_SaveStatusChanged;
            _dataCoordinator.UiDataReady += DataCoordinator_UiDataReady;

            ckb_MockData.CheckedChanged += Ckb_MockData_CheckedChanged;
        }

        private void Ckb_MockData_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                bool isMock = ckb_MockData.Checked;

                UnsubscribeEvents();

                if (isMock)
                {
                    _canfdManager = new MockCanCommunicator();
                    Log("已切换到模拟数据模式");
                }
                else
                {
                    _canfdManager = new CanFDCommunicator();
                    Log("已切换到真实设备模式");
                }

                _services.OverrideCanfdManager(_canfdManager);

                SubscribeEvents();
                UpdateCurrentConnectionStatus();
                ReconnectWithCurrentSelection();
            }
            catch (Exception ex)
            {
                Log($"切换模式失败: {ex.Message}");
            }
        }

        private void DataCoordinator_SaveStatusChanged(object sender, bool isSaving)
        {
            Log($"保存状态: {(isSaving ? "开始" : "停止")}");
        }

        private void DataCoordinator_UiDataReady(object sender, List<AutoCaT.IMURealtimeData> dataList)
        {
        }

        private void CanfdManager_ConnectionStatusChanged(object sender, ConnectionStatusEventArgs e)
        {
            Log(e.Message);
            if (e.DeviceIndex >= 0)
            {
                for (int chIndex = 0; chIndex < 2; chIndex++)
                {
                    UpdateChannelStatus(e.DeviceIndex, chIndex, e.IsConnected);
                }
            }
        }

        private void CanfdManager_ErrorOccurred(object sender, CommErrorEventArgs e)
        {
            Log($"{e.ErrorMessage}: {e.Exception?.Message}");
        }

        private void FormSettings_Load(object sender, EventArgs e)
        {
            UpdateCurrentConnectionStatus();
        }

        private void UpdateCurrentConnectionStatus()
        {
            if (_canfdManager == null) return;

            if (_canfdManager.IsConnected)
            {
                Log("CANFD设备已连接");
                for (int devIndex = 0; devIndex < 3; devIndex++)
                {
                    bool isDeviceConnected = _canfdManager.DeviceConnected != null && _canfdManager.DeviceConnected.Length > devIndex && _canfdManager.DeviceConnected[devIndex];
                    for (int chIndex = 0; chIndex < 2; chIndex++)
                    {
                        UpdateChannelStatus(devIndex, chIndex, isDeviceConnected);
                    }
                }
            }
            else
            {
                Log("CANFD设备未连接");
                for (int devIndex = 0; devIndex < 3; devIndex++)
                {
                    for (int chIndex = 0; chIndex < 2; chIndex++)
                    {
                        UpdateChannelStatus(devIndex, chIndex, false);
                    }
                }
            }
        }
        private void openButton_Click(object sender, EventArgs e)
        {
            OpenCANFDDevices();
        }

       

        private void stopButton_Click(object sender, EventArgs e)
        {
            _dataCoordinator.StopDataSave();
            Log("停止保存数据");
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            CloseCANFDDevices();
        }

        private void OpenCANFDDevices()
        {
            _selectedDeviceIndices.Clear();
            _selectedDeviceIndices.Add(0);
            _selectedDeviceIndices.Add(1);
            _selectedDeviceIndices.Add(2);
            bool result = ConnectSelectedDevices();
            if (result)
            {
                Log("CANFD设备连接成功");
            }
            else
            {
                Log("CANFD设备连接失败");
                MessageBox.Show("CANFD设备连接失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CloseCANFDDevices()
        {
            _selectedDeviceIndices.Clear();
            if (_dataCoordinator.IsSaving)
            {
                _dataCoordinator.StopDataSave();
            }

            bool result = _canfdManager.Disconnect();
            if (result)
            {
                Log("CANFD设备断开成功");
            }
            else
            {
                Log("CANFD设备断开失败");
            }
        }

        private bool ConnectSelectedDevices()
        {
            if (_selectedDeviceIndices.Count == 0)
            {
                Log("未选择任何设备，不执行连接");
                return false;
            }

            var connectParameters = new Dictionary<string, object>
            {
                ["deviceIndices"] = _selectedDeviceIndices.OrderBy(i => i).ToArray(),
                ["deviceProtocols"] = new Dictionary<int, string>
                {
                    [0] = _protocolManager.GetDeviceProtocol(0),
                    [1] = _protocolManager.GetDeviceProtocol(1),
                    [2] = _protocolManager.GetDeviceProtocol(2)
                }
            };
            return _canfdManager.Connect(connectParameters);
        }

        private void ReconnectWithCurrentSelection()
        {
            if (_selectedDeviceIndices.Count == 0)
            {
                return;
            }

            if (_canfdManager.IsConnected)
            {
                _canfdManager.Disconnect();
            }

            bool result = ConnectSelectedDevices();
            if (result)
            {
                Log($"已按当前配置重连设备: {string.Join(",", _selectedDeviceIndices.OrderBy(i => i).Select(i => $"CANFD{i + 1}"))}");
            }
        }

        private void UpdateChannelStatus(int devIndex, int chIndex, bool isOpen)
        {
            Label statusLabel = null;

            if (devIndex == 0 && chIndex == 0)
                statusLabel = ch1Status0;
            else if (devIndex == 0 && chIndex == 1)
                statusLabel = ch2Status0;
            else if (devIndex == 1 && chIndex == 0)
                statusLabel = ch1Status1;
            else if (devIndex == 1 && chIndex == 1)
                statusLabel = ch2Status1;
            else if (devIndex == 2 && chIndex == 0)
                statusLabel = ch1Status2;
            else if (devIndex == 2 && chIndex == 1)
                statusLabel = ch2Status2;

            if (statusLabel != null)
            {
                if (isOpen)
                {
                    statusLabel.Text = "已打开";
                    statusLabel.ForeColor = Color.Green;
                }
                else
                {
                    statusLabel.Text = "未打开";
                    statusLabel.ForeColor = Color.Red;
                }
            }
        }

        private void Log(string message)
        {
            if (logTextBox != null)
            {
                string logMessage = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] {message}";
                if (logTextBox.InvokeRequired)
                {
                    logTextBox.Invoke(new Action(() =>
                    {
                        logTextBox.AppendText(logMessage + Environment.NewLine);
                        logTextBox.ScrollToCaret();
                    }));
                }
                else
                {
                    logTextBox.AppendText(logMessage + Environment.NewLine);
                    logTextBox.ScrollToCaret();
                }
            }
        }

        private void FormSettings_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_formProductCommand != null && !_formProductCommand.IsDisposed)
            {
                _formProductCommand.Close();
                _formProductCommand = null;
            }
            if (_formImuGrid != null && !_formImuGrid.IsDisposed)
            {
                _formImuGrid.Close();
                _formImuGrid = null;
            }

            UnsubscribeEvents();
        }

        private void UnsubscribeEvents()
        {
            if (_canfdManager != null)
            {
                _canfdManager.ConnectionStatusChanged -= CanfdManager_ConnectionStatusChanged;
                _canfdManager.ErrorOccurred -= CanfdManager_ErrorOccurred;
            }

            if (_dataCoordinator != null)
            {
                _dataCoordinator.SaveStatusChanged -= DataCoordinator_SaveStatusChanged;
                _dataCoordinator.UiDataReady -= DataCoordinator_UiDataReady;
            }
        }

        private void logTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void openDevButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button button) || button.Tag == null || !int.TryParse(button.Tag.ToString(), out int devIndex))
            {
                return;
            }

            _selectedDeviceIndices.Add(devIndex);
            if (_canfdManager.IsConnected)
            {
                _canfdManager.Disconnect();
            }

            bool result = ConnectSelectedDevices();
            if (result)
            {
                Log($"设备 {devIndex + 1} 已打开");
            }
            else
            {
                Log($"设备 {devIndex + 1} 打开失败");
            }
        }

        private void closeDevButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button button) || button.Tag == null || !int.TryParse(button.Tag.ToString(), out int devIndex))
            {
                return;
            }

            _selectedDeviceIndices.Remove(devIndex);
            if (_canfdManager.IsConnected)
            {
                _canfdManager.Disconnect();
            }

            if (_selectedDeviceIndices.Count > 0)
            {
                bool reconnectOk = ConnectSelectedDevices();
                if (reconnectOk)
                {
                    Log($"设备 {devIndex + 1} 已关闭，其余设备保持运行");
                }
                else
                {
                    Log($"关闭设备 {devIndex + 1} 后重连剩余设备失败");
                }
            }
            else
            {
                Log($"设备 {devIndex + 1} 已关闭，当前无设备打开");
            }
        }

        private void btnProductCommand_Click(object sender, EventArgs e)
        {
            OpenProductCommandForm();
        }

        private void OpenProductCommandForm()
        {
            if (_formProductCommand == null || _formProductCommand.IsDisposed)
            {
                _formProductCommand = new FormCommand(_services);
                _formProductCommand.FormClosed += (_, __) => { _formProductCommand = null; };
            }

            _formProductCommand.Show(this);
            _formProductCommand.BringToFront();
            _formProductCommand.Activate();
        }

        private void btnImuGrid_Click(object sender, EventArgs e)
        {
            if (_formImuGrid == null || _formImuGrid.IsDisposed)
            {
                _formImuGrid = new FormImuGrid();
            }

            _formImuGrid.ShowDialog(this);
        }
    }
}
