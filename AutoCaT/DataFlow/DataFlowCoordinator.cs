using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Windows.Forms;
using AutoCaT.Communications;
using AutoCaT.Protocols;

namespace AutoCaT.DataFlow
{
    public struct RawFrameData
    {
        public DateTime Timestamp;
        public byte DeviceIndex;
        public byte ChannelIndex;
        public uint CanId;
        public byte[] RawData;
    }
    /// <summary>
    /// 数据协调器
    /// </summary>
    public class DataFlowCoordinator : IDisposable
    {
        private readonly SaveController _saveController;
        private readonly CapturePerfCounters _perfCounters;
        private readonly ShardedPositionWriterPool _positionWriterPool;
        private readonly ProtocolBusinessMapper _businessMapper;

        private readonly ConcurrentDictionary<UiRealtimeCacheKey, AutoCaT.IMURealtimeData> _uiDataCache;
        private readonly ConcurrentDictionary<UiStatusCacheKey, AutoCaT.IMUStatusInfo> _uiStatusCache;
        private readonly System.Windows.Forms.Timer _uiUpdateTimer;
        private const int UI_UPDATE_INTERVAL = 200;

        private ICommunicator _commManager;
        private readonly ProtocolManager _protocolManager;
        private readonly IMUDataRepository _repository;

        public event EventHandler<List<AutoCaT.IMURealtimeData>> UiDataReady;
        public event EventHandler<List<AutoCaT.IMUStatusInfo>> UiStatusReady;
        public event EventHandler<bool> SaveStatusChanged;

        public bool IsSaving => _saveController.IsSaving;
        /// <summary>
        ///
        /// </summary>
        /// <param name="commManager"></param>
        /// <param name="protocolManager"></param>
        /// <param name="repository"></param>
        public DataFlowCoordinator(
            ICommunicator commManager,
            ProtocolManager protocolManager,
            IMUDataRepository repository,
            IEnumerable<IProtocolDataMapper> mappers = null)
        {
            _commManager = commManager;
            _protocolManager = protocolManager;
            _repository = repository;

            _saveController = new SaveController();
            _saveController.SaveStarted += OnSaveStarted;
            _saveController.SaveStopped += OnSaveStopped;

            _perfCounters = new CapturePerfCounters();
            _positionWriterPool = new ShardedPositionWriterPool(_saveController, _perfCounters, shardCount: 4, lineThreshold: 100, flushSeconds: 5);
            _businessMapper = mappers == null
                ? new ProtocolBusinessMapper()
                : new ProtocolBusinessMapper(mappers);

            _uiDataCache = new ConcurrentDictionary<UiRealtimeCacheKey, AutoCaT.IMURealtimeData>();
            _uiStatusCache = new ConcurrentDictionary<UiStatusCacheKey, AutoCaT.IMUStatusInfo>();

            _uiUpdateTimer = new System.Windows.Forms.Timer
            {
                Interval = UI_UPDATE_INTERVAL
            };
            _uiUpdateTimer.Tick += UiUpdateTimer_Tick;
            _uiUpdateTimer.Start();

            _commManager.DataReceived += CommManager_DataReceived;
        }

        public void StartDataSave(string folder = null, string fileName = null)
        {
            _saveController.StartSave(folder, fileName);
        }

        public void StopDataSave()
        {
            _saveController.StopSave();
        }

        private void CommManager_DataReceived(object sender, DataReceivedEventArgs e)
        {
            var frameData = new RawFrameData
            {
                Timestamp = DateTime.Now,
                DeviceIndex = (byte)e.DeviceIndex,
                ChannelIndex = (byte)e.ChannelIndex,
                CanId = e.CanId,
                RawData = (byte[])e.RawData.Clone()
            };

            if (_saveController.IsSaving)
            {
                _positionWriterPool.TryEnqueue(frameData);
            }

            UpdateUiCache(frameData);
        }

        private void UpdateUiCache(RawFrameData frame)
        {
            var dataKey = new UiRealtimeCacheKey((byte)frame.DeviceIndex, (byte)frame.ChannelIndex, frame.CanId);

            try
            {
                var canIdInfo = CanIdParser.Parse(frame.CanId);
                var parsedData = _protocolManager.ParseFrame(frame.DeviceIndex, frame.RawData);
                
                bool isCalibratedFrame = false;
                if (frame.RawData.Length >= 3)
                {
                    if (frame.RawData[0] == 0xBD && frame.RawData[1] == 0x64)
                    {
                        isCalibratedFrame = frame.RawData[2] == 0x8B;
                    }
                }
                
                if (_businessMapper.TryMapRealtimeData(frame, canIdInfo, parsedData, isCalibratedFrame, out AutoCaT.IMURealtimeData imuData))
                {
                    _uiDataCache[dataKey] = imuData;
                }

                if (_businessMapper.TryMapStatusData(frame, canIdInfo, parsedData, out Dictionary<UiStatusCacheKey, AutoCaT.IMUStatusInfo> mappedStatuses))
                {
                    foreach (var item in mappedStatuses)
                    {
                        _uiStatusCache[item.Key] = item.Value;
                    }
                }
            }
            catch
            {
            }
        }

        private void OnSaveStarted(object sender, EventArgs e)
        {
            _perfCounters.Reset();
            _positionWriterPool.Start();
            SaveStatusChanged?.Invoke(this, true);
        }

        private void OnSaveStopped(object sender, EventArgs e)
        {
            _positionWriterPool.StopAndFlush();
            System.Diagnostics.Debug.WriteLine($"CapturePerf: {_perfCounters.Snapshot()}");
            SaveStatusChanged?.Invoke(this, false);
        }

        private void UiUpdateTimer_Tick(object sender, EventArgs e)
        {
            var dataList = new List<AutoCaT.IMURealtimeData>(_uiDataCache.Values);
            var statusList = new List<AutoCaT.IMUStatusInfo>(_uiStatusCache.Values);

            if (dataList.Count > 0)
            {
                UiDataReady?.Invoke(this, dataList);
            }
            if (statusList.Count > 0)
            {
                UiStatusReady?.Invoke(this, statusList);
            }
        }

        public void Dispose()
        {
            _uiUpdateTimer?.Stop();
            _uiUpdateTimer?.Dispose();
            _positionWriterPool.StopAndFlush();

            if (_commManager != null)
            {
                _commManager.DataReceived -= CommManager_DataReceived;
            }

            if (_saveController != null)
            {
                _saveController.SaveStarted -= OnSaveStarted;
                _saveController.SaveStopped -= OnSaveStopped;
            }
        }

        public void UpdateCommunicator(ICommunicator newCommManager)
        {
            if (_commManager != null)
            {
                _commManager.DataReceived -= CommManager_DataReceived;
            }

            _commManager = newCommManager;

            if (_commManager != null)
            {
                _commManager.DataReceived += CommManager_DataReceived;
            }
        }
    }
}
