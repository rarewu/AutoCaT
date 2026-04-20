using System;
using System.Collections.Generic;
using System.IO;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using AutoCaT.Commands;
using AutoCaT.Communications;
using AutoCaT.DataFlow;
using AutoCaT.Process;
using AutoCaT.UI;
using AutoCaT.UI.Realtime;
using AutoCaT.UI.TopArea;

namespace AutoCaT
{
    public partial class FormMain : Form
    {
        private readonly IAppServices _services;
        private readonly IPowerRealtimeSource _powerRealtimeSource;
        private readonly ITopAreaBusinessContextSource _businessContextSource;
        private AutoCaT.DataFlow.DataCaptureService _dataCaptureService;
        private RealtimeUiPresenter _realtimeUiPresenter;
        private CanSessionBinder _canSessionBinder;
        private FormLauncher _formLauncher;
        private Timer _realtimeGridRefreshTimer;
        private TopAreaLayoutController _topAreaLayoutController;
        private TopAreaDataHub _topAreaDataHub;
        private TopAreaRealtimeAggregator _topAreaRealtimeAggregator;
        private CaptureSessionController _captureSessionController;
        private IProcessSelectionConfigProvider _processConfigProvider;
        private ProcessExecutionOrchestrator _processOrchestrator;
        private ProcessRuntimeSnapshot _processRuntimeSnapshot;

        public FormMain() : this(
            AppServicesProvider.Current,
            AppCompositionRoot.CreateTopAreaPowerSource(),
            AppCompositionRoot.CreateTopAreaBusinessContextSource())
        {
        }

        public FormMain(IAppServices services, IPowerRealtimeSource powerRealtimeSource, ITopAreaBusinessContextSource businessContextSource)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _powerRealtimeSource = powerRealtimeSource ?? new DefaultPowerRealtimeSource();
            _businessContextSource = businessContextSource ?? new DefaultTopAreaBusinessContextSource();
            InitializeComponent();
            InitUI();
            InitializeDataGridViewColumns();
            InitializeRealtimePresenter();
            InitEvent();
            SubscribeImuGridConfigEvents();
            InitTimer();
            InitTopAreaConfiguration();

            this.Resize += FormMain_Resize;
            InitializeCaptureEvents();
            InitializeDataCaptureService();
            InitializeProcessPipeline();
            InitializeRealtimeGridRefreshTimer();
        }
        /// <summary>
        /// 
        /// </summary>
        private void InitializeCaptureEvents()
        {
            btn_SearchPath.Click += btn_SearchPath_Click;
            btnCapture.Click += btnCapture_Click;
        }

        private void InitializeDataCaptureService()
        {
            _dataCaptureService = _services.DataCaptureService;
            _captureSessionController = new CaptureSessionController(_dataCaptureService);
            _topAreaDataHub = new TopAreaDataHub();
            _topAreaRealtimeAggregator = new TopAreaRealtimeAggregator(
                () => _services.CanfdManager,
                () => _formLauncher?.CurrentTurntableForm,
                () => _dataCaptureService,
                () => _realtimeUiPresenter?.CurrentRealtimeCount ?? 0,
                () => _captureSessionController?.GetCountdownText(),
                () => _processRuntimeSnapshot,
                _powerRealtimeSource);
            _canSessionBinder = new CanSessionBinder(DataCoordinator_UiDataReady, DataCoordinator_UiStatusReady);
            _formLauncher = new FormLauncher(_services);
            
            _dataCaptureService.CaptureStatusChanged += DataCaptureService_CaptureStatusChanged;
            _dataCaptureService.CaptureProgress += DataCaptureService_CaptureProgress;
            _dataCaptureService.CaptureError += DataCaptureService_CaptureError;
            _dataCaptureService.CaptureCompleted += DataCaptureService_CaptureCompleted;
        }

        private void InitializeProcessPipeline()
        {
            _processConfigProvider = new LocalFirstProcessSelectionConfigProvider();
            _processOrchestrator = new ProcessExecutionOrchestrator();
            _processOrchestrator.RuntimeChanged += ProcessOrchestrator_RuntimeChanged;
            _processOrchestrator.Completed += ProcessOrchestrator_Completed;
            ApplyConfiguredProcessPreview(_processConfigProvider.Load());
            _ = WarmupProcessConfigAsync();
        }

        private async Task WarmupProcessConfigAsync()
        {
            try
            {
                ProcessSelectionConfig serverConfig = await _processConfigProvider.TryLoadFromServerAsync();
                if (serverConfig != null)
                {
                    serverConfig.Normalize();
                    ApplyConfiguredProcessPreview(serverConfig);
                }
            }
            catch
            {
                // keep local configuration when server config unavailable.
            }
        }

        private void ProcessOrchestrator_RuntimeChanged(object sender, ProcessRuntimeChangedEventArgs e)
        {
            _processRuntimeSnapshot = e?.Snapshot;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    _topAreaLayoutController?.Render();
                }));
                return;
            }

            _topAreaLayoutController?.Render();
        }

        private void ProcessOrchestrator_Completed(object sender, ProcessCompletedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => ProcessOrchestrator_Completed(sender, e)));
                return;
            }

            btnCapture.Text = "数据采集";
            btnCapture.BackColor = SystemColors.Control;

            bool userStop = e != null && (e.UserCancelled
                || (!string.IsNullOrEmpty(e.Message) && e.Message.IndexOf("stopped by user", StringComparison.OrdinalIgnoreCase) >= 0));
            if (userStop)
            {
                MessageBox.Show("工序已停止。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string message = e?.Message ?? "工序执行结束";
            MessageBox.Show(
                message,
                e != null && e.Success ? "提示" : "错误",
                MessageBoxButtons.OK,
                e != null && e.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void DataCaptureService_CaptureStatusChanged(object sender, bool isCapturing)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => DataCaptureService_CaptureStatusChanged(sender, isCapturing)));
                return;
            }

            if (_processOrchestrator != null && _processOrchestrator.IsRunning)
            {
                btnCapture.Text = "停止工序";
                btnCapture.BackColor = Color.LightCoral;
            }
            else
            {
                btnCapture.Text = isCapturing ? "停止采集" : "数据采集";
                btnCapture.BackColor = isCapturing ? Color.LightCoral : SystemColors.Control;
            }

            _captureSessionController?.OnCaptureStatusChanged(isCapturing);
        }

        private void DataCaptureService_CaptureProgress(object sender, string message)
        {
            System.Diagnostics.Debug.WriteLine(message);
        }

        private void DataCaptureService_CaptureError(object sender, string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => DataCaptureService_CaptureError(sender, message)));
                return;
            }
            
            MessageBox.Show(message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void DataCaptureService_CaptureCompleted(object sender, string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => DataCaptureService_CaptureCompleted(sender, message)));
                return;
            }
            
            MessageBox.Show(message, "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormMain_Resize(object sender, EventArgs e)
        {
            UpdateStatusPanelLayout();
        }

        private void FlowLayoutPanelStatus_Resize(object sender, EventArgs e)
        {
            UpdateStatusPanelLayout();
        }

        private void UpdateStatusPanelLayout()
        {
            if (imuGrid != null && flowLayoutPanelStatus != null && !flowLayoutPanelStatus.IsDisposed)
            {
                try
                {
                    int newWidth = flowLayoutPanelStatus.ClientSize.Width;
                    if (newWidth > 10)
                    {
                        imuGrid.Width = newWidth - 4;
                        imuGrid.Invalidate();
                    }
                }
                catch
                {
                }
            }
        }

        
        private void FormMain_Load(object sender, EventArgs e)
        {
            //cmbChannel.SelectedIndex = 0;
            AdjustStatusControlsSize();
            //TestProtocolParsing();

            imuGrid.Width = flowLayoutPanelStatus.ClientSize.Width - 4;
            imuGrid.SetData(imuList);
            flowLayoutPanelStatus.PerformLayout();
        }

        
        
        private void AdjustStatusControlsSize()
        {
            if (flowLayoutPanelStatus != null)
            {
                flowLayoutPanelStatus.Dock = DockStyle.Fill;
            }
        }
        
        private void InitializeDataGridViewColumns()
        {
            dgvStatusInfo.Columns.Clear();
            dgvStatusInfo.Columns.Add("SN", "IMU SN");
            dgvStatusInfo.Columns.Add("Status", "状态");
            dgvStatusInfo.Columns.Add("FrameFormat", "帧格式");
            dgvStatusInfo.Columns.Add("Acupoint", "穴位");
            
            dgvRealTimeData.Columns.Clear();
            dgvRealTimeData.Columns.Add("SN", "IMU SN");
            dgvRealTimeData.Columns.Add("Acupoint", "穴位");
            dgvRealTimeData.Columns.Add("AX", "加速度X");
            dgvRealTimeData.Columns.Add("AY", "加速度Y");
            dgvRealTimeData.Columns.Add("AZ", "加速度Z");
            dgvRealTimeData.Columns.Add("GX", "角速度X");
            dgvRealTimeData.Columns.Add("GY", "角速度Y");
            dgvRealTimeData.Columns.Add("GZ", "角速度Z");
            dgvRealTimeData.Columns.Add("Timestamp", "时间戳");
        }
        //=================================自定义控件=========
        private ImuGridControl imuGrid;
        private ListView alarmList;
        private Chart chart;

        private List<ImuStatus> imuList = new List<ImuStatus>();
        private List<ImuStatus> _visibleImuList = new List<ImuStatus>();
        private Timer timer;
        private Random rand = new Random();

        private void InitUI()
        {
            flowLayoutPanelStatus.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelStatus.WrapContents = false;
            flowLayoutPanelStatus.AutoScroll = true;

            imuGrid = new ImuGridControl();
            flowLayoutPanelStatus.Controls.Add(imuGrid);

            alarmList = new ListView { Dock = DockStyle.Fill };
            alarmList.View = View.Details;
            alarmList.Columns.Add("时间", 100);
            alarmList.Columns.Add("IMU", 60);
            alarmList.Columns.Add("报警", 120);
            tabPageAlarm.Controls.Add(alarmList);

            InitializeInfoControls();

            //chart = new Chart { Dock = DockStyle.Fill };
            //chart.ChartAreas.Add(new ChartArea());
            //chart.Series.Add("Gx");
            //chart.Series.Add("Gy");
            //chart.Series.Add("Gz");
        }

        private void InitializeInfoControls()
        {
            _topAreaLayoutController?.Render();
        }

        private void InitializeGroupBox(GroupBox groupBox, (string Label, string Value)[] items)
        {
            groupBox.Controls.Clear();

            int yPos = 20;
            int labelWidth = 60;
            int valueWidth = groupBox.ClientSize.Width - labelWidth - 20;

            foreach (var item in items)
            {
                var label = new Label
                {
                    Text = item.Label + ":",
                    Location = new Point(10, yPos),
                    Size = new Size(labelWidth, 23),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                var textBox = new TextBox
                {
                    Text = item.Value,
                    Location = new Point(labelWidth + 10, yPos),
                    Size = new Size(valueWidth, 23),
                    ReadOnly = true,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                groupBox.Controls.Add(label);
                groupBox.Controls.Add(textBox);

                yPos += 30;
            }
        }

        private void SubscribeImuGridConfigEvents()
        {
            FixtureConfig.Saved -= OnImuGridConfigSaved;
            FixtureConfig.Saved += OnImuGridConfigSaved;
            SerialImuGridConfig.Saved -= OnImuGridConfigSaved;
            SerialImuGridConfig.Saved += OnImuGridConfigSaved;
        }

        private void OnImuGridConfigSaved()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(ReloadImuGridForActiveTransports));
                return;
            }

            ReloadImuGridForActiveTransports();
        }

        private void ReloadImuGridForActiveTransports()
        {
            imuList.Clear();
            _realtimeUiPresenter?.ResetCaches();

            IReadOnlyCollection<int> canTargets = _services.TransportRegistry?.GetConnectedCanTargets() ?? Array.Empty<int>();
            IReadOnlyList<int> serialTargets = _services.TransportRegistry?.GetChannel(TransportKind.Serial)?.GetOpenedTargets() ?? Array.Empty<int>();

            if (canTargets.Count > 0)
            {
                BuildCanImuStatuses(canTargets);
            }

            if (serialTargets.Count > 0)
            {
                BuildSerialImuStatuses(serialTargets);
            }

            ApplyImuGridLayoutForCurrentTransports(canTargets.Count > 0, serialTargets.Count > 0);
            RefreshImuGridVisibleData();
        }

        private void ApplyImuGridLayoutForCurrentTransports(bool hasCan, bool hasSerial)
        {
            if (imuGrid == null)
            {
                return;
            }

            if (hasCan && !hasSerial)
            {
                imuGrid.LoadConfig();
            }
            else if (hasSerial && !hasCan)
            {
                imuGrid.ApplySerialImuGridConfig(SerialImuGridConfig.Load());
            }
            else
            {
                imuGrid.LoadConfig();
            }
        }

        private void BuildCanImuStatuses(IReadOnlyCollection<int> canTargets)
        {
            FixtureConfig config = FixtureConfig.Load();
            int totalCanDevices = config.FixtureCount;
            int channelsPerDevice = 2;
            int mcusPerCan = config.McusPerFixture;
            int imusPerMcu = config.ImusPerMcu;

            int id = imuList.Count;
            foreach (int deviceIndex in canTargets.OrderBy(i => i))
            {
                if (deviceIndex < 0 || deviceIndex >= totalCanDevices)
                {
                    continue;
                }

                for (int channelIndex = 0; channelIndex < channelsPerDevice; channelIndex++)
                {
                    string groupName = $"CAN{deviceIndex + 1}_CH{channelIndex + 1}";

                    for (int mcuIndex = 0; mcuIndex < mcusPerCan; mcuIndex++)
                    {
                        for (int imuInMcu = 0; imuInMcu < imusPerMcu; imuInMcu++)
                        {
                            imuList.Add(new ImuStatus
                            {
                                Id = id,
                                IsSerial = false,
                                SerialPortIndex = -1,
                                Group = groupName,
                                Zone = "工位1",
                                DeviceId = "DEV" + deviceIndex,
                                DeviceIndex = deviceIndex,
                                Channel = id % 8,
                                CanPortNumber = deviceIndex + 1,
                                ChannelNumber = channelIndex + 1,
                                McuNumber = mcuIndex,
                                ImuInMcuIndex = imuInMcu,
                                LastUpdateTime = DateTime.Now.AddDays(-1),
                                IsOk = true
                            });
                            id++;
                        }
                    }
                }
            }
        }

        private void BuildSerialImuStatuses(IReadOnlyList<int> serialTargets)
        {
            SerialImuGridConfig cfg = SerialImuGridConfig.Load();
            int id = imuList.Count;

            foreach (int portIdx in serialTargets.OrderBy(i => i))
            {
                if (portIdx < 0 || portIdx > 5)
                {
                    continue;
                }

                string groupName = $"串口{portIdx + 1}";
                for (int mcuIndex = 0; mcuIndex < cfg.McusPerPort; mcuIndex++)
                {
                    for (int imuInMcu = 0; imuInMcu < cfg.ImusPerMcu; imuInMcu++)
                    {
                        imuList.Add(new ImuStatus
                        {
                            Id = id,
                            IsSerial = true,
                            SerialPortIndex = portIdx,
                            Group = groupName,
                            Zone = "工位1",
                            DeviceId = "SR" + portIdx,
                            DeviceIndex = portIdx,
                            Channel = 0,
                            CanPortNumber = 0,
                            ChannelNumber = 1,
                            McuNumber = mcuIndex,
                            ImuInMcuIndex = imuInMcu,
                            LastUpdateTime = DateTime.Now.AddDays(-1),
                            IsOk = true
                        });
                        id++;
                    }
                }
            }
        }

        private void InitEvent()
        {
            //UiEventBus.ImuSelected += OnImuSelected;
            UiEventBus.AlarmTriggered += OnAlarm;
            UiEventBus.ImuDoubleClicked += OnImuDoubleClicked;
        }

        private void OnImuDoubleClicked(ImuStatus imu)
        {
            try
            {
                string targetAcupoint = imu.IsSerial
                    ? $"S{imu.SerialPortIndex + 1}-{imu.McuNumber + 1}-{imu.ImuInMcuIndex + 1}"
                    : $"CAN{imu.CanPortNumber}-{imu.ChannelNumber}-{imu.McuNumber + 1}-{imu.ImuInMcuIndex + 1}";

                int rowIndex = _realtimeUiPresenter?.FindRealtimeRowIndexByAcupoint(targetAcupoint) ?? -1;
                if (rowIndex >= 0 && rowIndex < dgvRealTimeData.RowCount)
                {
                    dgvRealTimeData.ClearSelection();
                    dgvRealTimeData.Rows[rowIndex].Selected = true;
                    dgvRealTimeData.FirstDisplayedScrollingRowIndex = rowIndex;

                    if (tabControl1.SelectedTab != tabPageRealTime)
                    {
                        tabControl1.SelectedTab = tabPageRealTime;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"跳转实时数据失败: {ex.Message}");
            }
        }

        private void InitTimer()
        {
            timer = new Timer();
            timer.Interval = 500; // 5Hz
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            foreach (var imu in imuList)
            {
                int r = rand.Next(100);

                imu.IsOk = r > 5;
                imu.IsAlarm = r < 2;

                imu.Gx = (float)(rand.NextDouble() * 2 - 1);
                imu.Gy = (float)(rand.NextDouble() * 2 - 1);
                imu.Gz = (float)(rand.NextDouble() * 2 - 1);

                if (!imu.IsOk)
                    imu.AlarmMsg = "数据异常";

                AlarmManager.Check(imu);
            }

            imuGrid.Invalidate();
        }

        private void OnImuSelected(ImuStatus imu)
        {
            chart.Series["Gx"].Points.AddY(imu.Gx);
            chart.Series["Gy"].Points.AddY(imu.Gy);
            chart.Series["Gz"].Points.AddY(imu.Gz);

            if (chart.Series[0].Points.Count > 200)
            {
                foreach (var s in chart.Series)
                    s.Points.RemoveAt(0);
            }
        }

        private void OnAlarm(AlarmRecord alarm)
        {
            var item = new ListViewItem(alarm.Time.ToString("HH:mm:ss"));
            item.SubItems.Add(alarm.ImuId.ToString());
            item.SubItems.Add(alarm.Message);

            alarmList.Items.Insert(0, item);
        }

        /// <summary>
        /// canfd设置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void canfd设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_formLauncher == null)
                {
                    _formLauncher = new FormLauncher(_services);
                }

                _formLauncher.ShowCanSettings(
                    this,
                    formCan => _canSessionBinder?.Bind(formCan.DataCoordinator));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开设置窗体失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataCoordinator_UiDataReady(object sender, List<IMURealtimeData> dataList)
        {
            _realtimeUiPresenter?.QueueRealtimeData(dataList);
        }

        private void DataCoordinator_UiStatusReady(object sender, List<IMUStatusInfo> statusList)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => DataCoordinator_UiStatusReady(sender, statusList)));
                return;
            }

            _realtimeUiPresenter?.UpdateStatusDataDisplay(statusList);
        }

        private void TransportRegistry_ChannelsChanged(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => TransportRegistry_ChannelsChanged(sender, e)));
                return;
            }

            ReloadImuGridForActiveTransports();
        }

        private void RefreshImuGridVisibleData()
        {
            if (imuGrid == null)
            {
                return;
            }

            _visibleImuList = imuList.ToList();
            imuGrid.SetData(_visibleImuList);
        }

        private void 协议设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //var formProtocolTest = new FormProtocolTest();
            //formProtocolTest.Show();
        }

        private void 用户登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 顶部区域配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_topAreaLayoutController == null)
            {
                MessageBox.Show("顶部区域控制器未初始化", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_topAreaLayoutController.OpenConfigDialog(this, out string error))
            {
                MessageBox.Show("顶部区域配置已保存并应用", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                MessageBox.Show($"打开顶部区域配置失败: {error}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void 产品命令ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenProductCommandForm();
        }

        private void 电源设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_formLauncher == null)
                {
                    _formLauncher = new FormLauncher(_services);
                }

                _formLauncher.ShowPowerControl(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开电源设置窗体失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void 串口设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_formLauncher == null)
                {
                    _formLauncher = new FormLauncher(_services);
                }

                _formLauncher.ShowSerialSettings(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开串口设置窗体失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void 工序配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_formLauncher == null)
                {
                    _formLauncher = new FormLauncher(_services);
                }

                _formLauncher.ShowProcessConfig(
                    this,
                    _processConfigProvider,
                    StartConfiguredProcessAsync,
                    ApplyConfiguredProcessPreview);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开工序配置窗体失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyConfiguredProcessPreview(ProcessSelectionConfig config)
        {
            if (config == null)
            {
                return;
            }

            config.Normalize();
            ProcessSelectionItem current = config.SelectedProcesses.FirstOrDefault();
            List<ProcessSelectionItem> upcoming = config.SelectedProcesses.Skip(1).ToList();
            ProcessProfile currentProfile = current != null ? ProcessProfileCatalog.Get(current.Key) : null;

            string timerText = "--:--:--";
            if (current != null && currentProfile != null && currentProfile.TimeMode == ProcessTimeMode.Countdown)
            {
                int duration = current.DurationSeconds > 0
                    ? current.DurationSeconds
                    : (currentProfile.CapturePolicy?.DurationSeconds ?? 0);
                timerText = TimeSpan.FromSeconds(Math.Max(0, duration)).ToString(@"hh\:mm\:ss");
            }
            else if (current != null)
            {
                timerText = "00:00:00";
            }

            _processRuntimeSnapshot = new ProcessRuntimeSnapshot
            {
                IsRunning = false,
                Current = current,
                Upcoming = upcoming,
                TimeMode = currentProfile?.TimeMode ?? ProcessTimeMode.Countdown,
                TimerText = timerText,
                StepText = current != null ? $"0/{config.SelectedProcesses.Count}" : string.Empty
            };

            _topAreaLayoutController?.Render();
        }

        /// <summary>
        /// 以主界面 <see cref="txb_DataPath"/> 为唯一来源：规范化路径，不存在则创建目录；成功后回写文本框为完整路径。
        /// </summary>
        private bool TryEnsureDataSaveDirectoryFromTextBox(out string fullPath, out string errorMessage)
        {
            fullPath = null;
            errorMessage = null;
            string raw = txb_DataPath?.Text?.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                errorMessage = "请先在下方「数据路径」中填写保存目录。";
                return false;
            }

            try
            {
                fullPath = Path.GetFullPath(raw);
                if (!Directory.Exists(fullPath))
                {
                    Directory.CreateDirectory(fullPath);
                }

                if (!Directory.Exists(fullPath))
                {
                    errorMessage = "无法创建或访问该数据保存目录。";
                    return false;
                }

                txb_DataPath.Text = fullPath;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"数据路径无效：{ex.Message}";
                return false;
            }
        }

        private void btn_SearchPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "选择数据保存路径";
            if (!string.IsNullOrEmpty(txb_DataPath.Text) && System.IO.Directory.Exists(txb_DataPath.Text))
            {
                dialog.SelectedPath = txb_DataPath.Text;
            }
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txb_DataPath.Text = dialog.SelectedPath;
            }
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (_processOrchestrator != null && _processOrchestrator.IsRunning)
            {
                _ = _processOrchestrator.StopAsync();
                return;
            }

            ProcessSelectionConfig processConfig = _processConfigProvider?.Load();
            if (processConfig != null && processConfig.SelectedProcesses != null && processConfig.SelectedProcesses.Count > 0)
            {
                _ = StartConfiguredProcessAsync(processConfig);
                return;
            }

            if (_dataCaptureService.IsCapturing)
            {
                _captureSessionController?.StopCapture();
                return;
            }

            if (!TryEnsureDataSaveDirectoryFromTextBox(out string path, out string pathError))
            {
                MessageBox.Show(pathError, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_canSessionBinder == null)
            {
                _canSessionBinder = new CanSessionBinder(DataCoordinator_UiDataReady, DataCoordinator_UiStatusReady);
            }
            _canSessionBinder.Bind(_services.DataCoordinator);

            if (_canSessionBinder.CurrentCoordinator == null)
            {
                MessageBox.Show("无法初始化数据采集器", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_captureSessionController == null)
            {
                _captureSessionController = new CaptureSessionController(_dataCaptureService);
            }

            if (!_captureSessionController.TryStartCapture(path, out string errorMessage))
            {
                MessageBox.Show(errorMessage, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("采集已开始，数据将保存至当前「数据路径」目录。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task StartConfiguredProcessAsync(ProcessSelectionConfig config = null)
        {
            ProcessSelectionConfig effectiveConfig = config ?? _processConfigProvider?.Load();
            if (effectiveConfig == null)
            {
                MessageBox.Show("未找到工序配置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!effectiveConfig.Validate(out string error))
            {
                MessageBox.Show(error, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryEnsureDataSaveDirectoryFromTextBox(out string savePath, out string pathError))
            {
                MessageBox.Show(pathError, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_canSessionBinder == null)
            {
                _canSessionBinder = new CanSessionBinder(DataCoordinator_UiDataReady, DataCoordinator_UiStatusReady);
            }

            _canSessionBinder.Bind(_services.DataCoordinator);
            _processOrchestrator.DataSaveDirectory = savePath;
            _processOrchestrator.DataCaptureService = _dataCaptureService;

            try
            {
                btnCapture.Text = "停止工序";
                btnCapture.BackColor = Color.LightCoral;
                await _processOrchestrator.StartAsync(effectiveConfig);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动工序失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnCapture.Text = "数据采集";
                btnCapture.BackColor = SystemColors.Control;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_dataCaptureService != null && _dataCaptureService.IsCapturing)
            {
                _dataCaptureService.StopCapture();
            }
            
            _canSessionBinder?.Unbind();
            
            if (_dataCaptureService != null)
            {
                _dataCaptureService.CaptureStatusChanged -= DataCaptureService_CaptureStatusChanged;
                _dataCaptureService.CaptureProgress -= DataCaptureService_CaptureProgress;
                _dataCaptureService.CaptureError -= DataCaptureService_CaptureError;
                _dataCaptureService.CaptureCompleted -= DataCaptureService_CaptureCompleted;
            }

            _topAreaLayoutController?.Dispose();
            _topAreaLayoutController = null;
            FixtureConfig.Saved -= OnImuGridConfigSaved;
            SerialImuGridConfig.Saved -= OnImuGridConfigSaved;

            if (_services?.TransportRegistry != null)
            {
                _services.TransportRegistry.ChannelsChanged -= TransportRegistry_ChannelsChanged;
            }

            if (_realtimeGridRefreshTimer != null)
            {
                _realtimeGridRefreshTimer.Stop();
                _realtimeGridRefreshTimer.Dispose();
                _realtimeGridRefreshTimer = null;
            }

            _formLauncher?.CloseOpenForms();
            if (_processOrchestrator != null)
            {
                _processOrchestrator.RuntimeChanged -= ProcessOrchestrator_RuntimeChanged;
                _processOrchestrator.Completed -= ProcessOrchestrator_Completed;
                _processOrchestrator.Dispose();
                _processOrchestrator = null;
            }
            
            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Shift | Keys.C))
            {
                OpenProductCommandForm();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void 转台设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_formLauncher == null)
                {
                    _formLauncher = new FormLauncher(_services);
                }

                _formLauncher.ShowTurntableSettings(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开转台设置窗体失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void 工装设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("IMU Grid 设置已并入 Can设置/串口设置窗体。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InitTopAreaConfiguration()
        {
            _topAreaLayoutController?.Dispose();
            _topAreaLayoutController = new TopAreaLayoutController(
                new TopAreaLocalConfigStore(),
                new BuiltInWidgetRegistry(),
                GetTopAreaHostGroupBoxes,
                BuildTopAreaWidgetContext);
            _topAreaLayoutController.Initialize();
            _topAreaLayoutController.Render();
            _topAreaLayoutController.StartRefresh();
        }

        private List<Tuple<int, GroupBox>> GetTopAreaHostGroupBoxes()
        {
            return new List<Tuple<int, GroupBox>>
            {
                Tuple.Create(0, gp_ProcessInfo),
                Tuple.Create(1, gp_ProductInfo),
                Tuple.Create(2, gp_TimerInfo),
                Tuple.Create(3, gp_DeviceInfo),
                Tuple.Create(4, gp_RealTimeInfo)
            };
        }

        private TopAreaWidgetContext BuildTopAreaWidgetContext()
        {
            if (_topAreaDataHub == null)
            {
                _topAreaDataHub = new TopAreaDataHub();
            }
            if (_topAreaRealtimeAggregator == null)
            {
                _topAreaRealtimeAggregator = new TopAreaRealtimeAggregator(
                    () => _services.CanfdManager,
                    () => _formLauncher?.CurrentTurntableForm,
                    () => _dataCaptureService,
                    () => _realtimeUiPresenter?.CurrentRealtimeCount ?? 0,
                    () => _captureSessionController?.GetCountdownText(),
                    () => _processRuntimeSnapshot,
                    _powerRealtimeSource);
            }

            TopAreaRealtimeSnapshot snapshot = _topAreaRealtimeAggregator.Capture();
            TopAreaBusinessContextSnapshot businessContext = _businessContextSource?.GetContext();
            return _topAreaDataHub.BuildContext(
                _topAreaLayoutController?.ConfigRoot,
                snapshot,
                businessContext);
        }

        private void InitializeRealtimeGridRefreshTimer()
        {
            _realtimeGridRefreshTimer = new Timer();
            _realtimeGridRefreshTimer.Interval = 1000;
            _realtimeGridRefreshTimer.Tick += RealtimeGridRefreshTimer_Tick;
            _realtimeGridRefreshTimer.Start();
        }

        private void RealtimeGridRefreshTimer_Tick(object sender, EventArgs e)
        {
            _realtimeUiPresenter?.FlushRealtimeDataToUi();
        }

        private void InitializeRealtimePresenter()
        {
            _realtimeUiPresenter = new RealtimeUiPresenter(dgvRealTimeData, dgvStatusInfo, imuGrid, imuList);
            if (_services?.TransportRegistry != null)
            {
                _services.TransportRegistry.ChannelsChanged -= TransportRegistry_ChannelsChanged;
                _services.TransportRegistry.ChannelsChanged += TransportRegistry_ChannelsChanged;
                ReloadImuGridForActiveTransports();
            }
        }

        private void OpenProductCommandForm()
        {
            if (_formLauncher == null)
            {
                _formLauncher = new FormLauncher(_services);
            }

            _formLauncher.ShowProductCommand(this);
        }
    }
}
