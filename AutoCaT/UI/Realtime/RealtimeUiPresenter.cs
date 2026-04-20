using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AutoCaT.UI.Realtime
{
    /// <summary>
    /// 实时数据展示协调器：负责 DataGridView/ImuGrid 的刷新和状态映射。
    /// </summary>
    public class RealtimeUiPresenter
    {
        private readonly DataGridView _realtimeGridView;
        private readonly DataGridView _statusGridView;
        private readonly ImuGridControl _imuGrid;
        private readonly List<ImuStatus> _imuList;
        private readonly RealtimeUiModelMapper _uiModelMapper;
        private readonly Dictionary<string, bool> _onlineStateCache = new Dictionary<string, bool>();
        private readonly object _realtimeDataLock = new object();
        private List<IMURealtimeData> _pendingRealtimeData = new List<IMURealtimeData>();
        private List<IMURealtimeData> _currentDataList = new List<IMURealtimeData>();

        private string _lastBatchTimestamp;

        public RealtimeUiPresenter(
            DataGridView realtimeGridView,
            DataGridView statusGridView,
            ImuGridControl imuGrid,
            List<ImuStatus> imuList)
        {
            _realtimeGridView = realtimeGridView ?? throw new ArgumentNullException(nameof(realtimeGridView));
            _statusGridView = statusGridView ?? throw new ArgumentNullException(nameof(statusGridView));
            _imuGrid = imuGrid ?? throw new ArgumentNullException(nameof(imuGrid));
            _imuList = imuList ?? throw new ArgumentNullException(nameof(imuList));
            _uiModelMapper = new RealtimeUiModelMapper();

            _realtimeGridView.VirtualMode = true;
            _realtimeGridView.AllowUserToAddRows = false;
            _realtimeGridView.CellValueNeeded += OnRealtimeGridCellValueNeeded;
        }

        public int CurrentRealtimeCount => _currentDataList?.Count ?? 0;

        /// <summary>按穴位名查找当前实时列表中的行索引（VirtualMode 下列集合不可靠，用 backing store 查找）。</summary>
        public int FindRealtimeRowIndexByAcupoint(string acupoint)
        {
            if (string.IsNullOrEmpty(acupoint) || _currentDataList == null || _currentDataList.Count == 0)
            {
                return -1;
            }

            for (int i = 0; i < _currentDataList.Count; i++)
            {
                if (string.Equals(_currentDataList[i].Acupoint, acupoint, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        public void ResetCaches()
        {
            _onlineStateCache.Clear();
        }

        public void QueueRealtimeData(List<IMURealtimeData> dataList)
        {
            lock (_realtimeDataLock)
            {
                _pendingRealtimeData = dataList != null ? new List<IMURealtimeData>(dataList) : new List<IMURealtimeData>();
            }
        }

        public void FlushRealtimeDataToUi()
        {
            List<IMURealtimeData> snapshot;
            lock (_realtimeDataLock)
            {
                snapshot = _pendingRealtimeData != null ? new List<IMURealtimeData>(_pendingRealtimeData) : null;
            }

            if (snapshot != null && snapshot.Count > 0)
            {
                UpdateRealtimeDataDisplay(snapshot);
            }
        }

        public void UpdateStatusDataDisplay(List<IMUStatusInfo> statusList)
        {
            if (statusList == null)
            {
                return;
            }

            try
            {
                _statusGridView.Rows.Clear();
                foreach (IMUStatusInfo status in statusList.OrderBy(s => s.Acupoint))
                {
                    int rowIndex = _statusGridView.Rows.Add(
                        status.SN,
                        status.Status,
                        status.FrameFormat,
                        status.Acupoint);

                    DataGridViewRow row = _statusGridView.Rows[rowIndex];
                    bool isOnline = string.Equals(status.Status, "在线", StringComparison.Ordinal);
                    row.DefaultCellStyle.BackColor = isOnline ? Color.LightGreen : Color.LightCoral;
                }

                foreach (ImuStatus imu in _imuList)
                {
                    IMUStatusInfo matchingStatus = statusList.FirstOrDefault(s =>
                    {
                        if (imu.IsSerial)
                        {
                            return s.IsSerialTransport &&
                                   s.SerialPortIndex == imu.SerialPortIndex &&
                                   s.McuNumber == imu.McuNumber &&
                                   s.ImuNumber == imu.ImuInMcuIndex;
                        }

                        return !s.IsSerialTransport &&
                               s.DeviceIndex == imu.DeviceIndex &&
                               s.ChannelIndex == (imu.ChannelNumber - 1) &&
                               s.McuNumber == imu.McuNumber &&
                               s.ImuNumber == imu.ImuInMcuIndex;
                    });

                    if (matchingStatus == null)
                    {
                        continue;
                    }

                    bool isOnline = string.Equals(matchingStatus.Status, "在线", StringComparison.Ordinal);
                    string statusKey = ImuUiKey.FromImuStatus(imu).Key;
                    bool hadPreviousState = _onlineStateCache.TryGetValue(statusKey, out bool lastOnline);
                    _onlineStateCache[statusKey] = isOnline;

                    if (!isOnline)
                    {
                        _uiModelMapper.ApplyOnlineStatus(imu, false);
                        if (!hadPreviousState || lastOnline)
                        {
                            AlarmManager.Check(imu);
                        }
                    }
                    else
                    {
                        _uiModelMapper.ApplyOnlineStatus(imu, true);
                    }
                }

                _imuGrid.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新状态数据显示失败: {ex.Message}");
            }
        }

        private void UpdateRealtimeDataDisplay(List<IMURealtimeData> dataList)
        {
            try
            {
                EnsureRealTimeDataGridViewColumns();
                _lastBatchTimestamp = DateTime.Now.ToString("HH:mm:ss.fff");
                _currentDataList = dataList ?? new List<IMURealtimeData>();

                Control parent = _realtimeGridView.Parent;
                parent?.SuspendLayout();
                try
                {
                    _realtimeGridView.SuspendLayout();
                    _realtimeGridView.RowCount = _currentDataList.Count;
                }
                finally
                {
                    _realtimeGridView.ResumeLayout();
                    parent?.ResumeLayout();
                }

                UpdateImuGridData(_currentDataList);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新实时数据显示失败: {ex.Message}");
            }
        }

        private void OnRealtimeGridCellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex < 0 || _currentDataList == null || e.RowIndex >= _currentDataList.Count)
            {
                return;
            }

            IMURealtimeData data = _currentDataList[e.RowIndex];
            switch (e.ColumnIndex)
            {
                case 0:
                    e.Value = data.SN;
                    break;
                case 1:
                    e.Value = data.Acupoint;
                    break;
                case 2:
                    e.Value = data.Ax.ToString("F3");
                    break;
                case 3:
                    e.Value = data.Ay.ToString("F3");
                    break;
                case 4:
                    e.Value = data.Az.ToString("F3");
                    break;
                case 5:
                    e.Value = data.Gx.ToString("F3");
                    break;
                case 6:
                    e.Value = data.Gy.ToString("F3");
                    break;
                case 7:
                    e.Value = data.Gz.ToString("F3");
                    break;
                case 8:
                    e.Value = _lastBatchTimestamp;
                    break;
            }
        }

        private void UpdateImuGridData(List<IMURealtimeData> dataList)
        {
            try
            {
                Dictionary<ImuUiKey, IMURealtimeData> lookup = _uiModelMapper.BuildRealtimeLookup(dataList);
                foreach (ImuStatus imu in _imuList)
                {
                    ImuUiKey key = ImuUiKey.FromImuStatus(imu);
                    lookup.TryGetValue(key, out IMURealtimeData matchingData);

                    if (matchingData != null)
                    {
                        _uiModelMapper.ApplyRealtimeToImuStatus(imu, matchingData);
                    }

                    _uiModelMapper.RecalculateDisplayState(imu);
                }

                _imuGrid.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新IMU网格数据失败: {ex.Message}");
            }
        }

        private void EnsureRealTimeDataGridViewColumns()
        {
            if (_realtimeGridView.Columns.Count == 0)
            {
                _realtimeGridView.Columns.Clear();
                _realtimeGridView.Columns.Add("SN", "IMU SN");
                _realtimeGridView.Columns.Add("Acupoint", "穴位");
                _realtimeGridView.Columns.Add("AX", "加速度X");
                _realtimeGridView.Columns.Add("AY", "加速度Y");
                _realtimeGridView.Columns.Add("AZ", "加速度Z");
                _realtimeGridView.Columns.Add("GX", "角速度X");
                _realtimeGridView.Columns.Add("GY", "角速度Y");
                _realtimeGridView.Columns.Add("GZ", "角速度Z");
                _realtimeGridView.Columns.Add("Timestamp", "时间戳");
            }
        }

    }
}
