using System;
using System.Collections.Generic;
using System.Threading;
using AutoCaT.Driver;

namespace AutoCaT.Communications
{
    public class CanFDCommunicator : ICommunicator
    {
        private const int MAX_DEVICES = 3;
        private const int MAX_CHANNELS = 2;
        
        private SIFCAN[] _sifCanDevices = new SIFCAN[MAX_DEVICES];
        private Thread[] _collectThreads = new Thread[MAX_DEVICES];
        private bool[] _threadRunning = new bool[MAX_DEVICES];
        private bool[] _deviceConnected = new bool[MAX_DEVICES];
        private bool _isDisposed = false;
        
        public string CommunicationType => "CANFD";
        public bool IsConnected { get; private set; }
        
        public bool[] DeviceConnected => _deviceConnected;

        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<ConnectionStatusEventArgs> ConnectionStatusChanged;
        public event EventHandler<ErrorEventArgs> ErrorOccurred;

        public CanFDCommunicator()
        {
        }

        public bool Connect(Dictionary<string, object> parameters = null)
        {
            try
            {
                bool[] selectedDevices = ParseSelectedDevices(parameters);
                bool anyConnected = false;
                for (int devIndex = 0; devIndex < MAX_DEVICES; devIndex++)
                {
                    if (selectedDevices[devIndex])
                    {
                        bool opened = OpenSingleDevice(devIndex);
                        anyConnected = anyConnected || opened;
                    }
                    else
                    {
                        _deviceConnected[devIndex] = false;
                    }
                }
                
                IsConnected = anyConnected;
                OnConnectionStatusChanged(anyConnected, anyConnected ? "CANFD设备连接成功" : "未成功连接任何CANFD设备", -1);
                return anyConnected;
            }
            catch (Exception ex)
            {
                OnErrorOccurred(ex, "连接CANFD设备失败", -1);
                return false;
            }
        }

        public bool Disconnect()
        {
            try
            {
                for (int devIndex = 0; devIndex < MAX_DEVICES; devIndex++)
                {
                    CloseSingleDevice(devIndex);
                }
                
                IsConnected = false;
                OnConnectionStatusChanged(false, "所有CANFD设备已断开", -1);
                return true;
            }
            catch (Exception ex)
            {
                OnErrorOccurred(ex, "断开CANFD设备失败", -1);
                return false;
            }
        }

        public bool SendData(byte[] data)
        {
            return SendFrame(0x400, data, null);
        }

        public bool SendFrame(uint canId, byte[] data, int? deviceIndex = null)
        {
            if (data == null || data.Length == 0)
            {
                return false;
            }

            bool anySent = false;
            if (deviceIndex.HasValue)
            {
                int index = deviceIndex.Value;
                if (index < 0 || index >= MAX_DEVICES || !_deviceConnected[index] || _sifCanDevices[index] == null)
                {
                    return false;
                }

                for (int ch = 0; ch < MAX_CHANNELS; ch++)
                {
                    if (_sifCanDevices[index].SendCanFdFrame(ch, canId, data))
                    {
                        anySent = true;
                    }
                }
                return anySent;
            }

            for (int dev = 0; dev < MAX_DEVICES; dev++)
            {
                if (!_deviceConnected[dev] || _sifCanDevices[dev] == null)
                {
                    continue;
                }

                for (int ch = 0; ch < MAX_CHANNELS; ch++)
                {
                    if (_sifCanDevices[dev].SendCanFdFrame(ch, canId, data))
                    {
                        anySent = true;
                    }
                }
            }

            return anySent;
        }

        public bool SendCommand(byte commandId, byte[] parameters = null)
        {
            throw new NotImplementedException("CANFD命令发送功能待实现");
        }

        public List<byte[]> GetAvailableChannels()
        {
            var channels = new List<byte[]>();
            for (int i = 0; i < MAX_DEVICES; i++)
            {
                for (int j = 0; j < MAX_CHANNELS; j++)
                {
                    channels.Add(new byte[] { (byte)i, (byte)j });
                }
            }
            return channels;
        }

        private bool OpenSingleDevice(int devIndex)
        {
            try
            {
                _sifCanDevices[devIndex] = new SIFCAN();
                _sifCanDevices[devIndex].device_type_index_ = 10;
                
                bool openResult = _sifCanDevices[devIndex].OpenDevice((uint)devIndex);
                if (!openResult)
                {
                    _deviceConnected[devIndex] = false;
                    OnConnectionStatusChanged(false, $"无法打开CANFD设备 {devIndex + 1}", devIndex);
                    return false;
                }

                bool initResult = _sifCanDevices[devIndex].InitCAN();
                if (!initResult)
                {
                    _deviceConnected[devIndex] = false;
                    OnConnectionStatusChanged(false, $"无法初始化CANFD设备 {devIndex + 1}", devIndex);
                    _sifCanDevices[devIndex] = null;
                    return false;
                }

                bool startResult = _sifCanDevices[devIndex].StartChannel(2);
                if (startResult)
                {
                    _deviceConnected[devIndex] = true;
                    OnConnectionStatusChanged(true, $"CANFD设备 {devIndex + 1} 启动成功", devIndex);
                    
                    if (_collectThreads[devIndex] == null || !_collectThreads[devIndex].IsAlive)
                    {
                        _threadRunning[devIndex] = true;
                        int index = devIndex;
                        _collectThreads[devIndex] = new Thread(() => CollectData(index));
                        _collectThreads[devIndex].Start();
                    }
                }
                else
                {
                    _deviceConnected[devIndex] = false;
                    OnConnectionStatusChanged(false, $"CANFD设备 {devIndex + 1} 启动失败", devIndex);
                }

                return startResult;
            }
            catch (Exception ex)
            {
                _deviceConnected[devIndex] = false;
                OnErrorOccurred(ex, $"打开CANFD设备 {devIndex + 1} 失败", devIndex);
                return false;
            }
        }

        private void CloseSingleDevice(int devIndex)
        {
            try
            {
                if (_collectThreads[devIndex] != null && _collectThreads[devIndex].IsAlive)
                {
                    _threadRunning[devIndex] = false;
                    _collectThreads[devIndex].Join(1000);
                    _collectThreads[devIndex] = null;
                }

                if (_sifCanDevices[devIndex] != null)
                {
                    _sifCanDevices[devIndex].ReleaseRecvThread();
                    if (_sifCanDevices[devIndex].DeviceHandle != IntPtr.Zero)
                    {
                        Method.ZCAN_CloseDevice(_sifCanDevices[devIndex].DeviceHandle);
                    }
                    _sifCanDevices[devIndex] = null;
                    _deviceConnected[devIndex] = false;
                    OnConnectionStatusChanged(false, $"CANFD设备 {devIndex + 1} 已关闭", devIndex);
                }
            }
            catch (Exception ex)
            {
                _deviceConnected[devIndex] = false;
                OnErrorOccurred(ex, $"关闭CANFD设备 {devIndex + 1} 失败", devIndex);
            }
        }
        /// <summary>
        /// canfd 数据接收
        /// </summary>
        /// <param name="devIndex"></param>
        private void CollectData(int devIndex)
        {
            try
            {
                while (_threadRunning[devIndex])
                {
                    if (_sifCanDevices[devIndex] == null)
                    {
                        Thread.Sleep(10);
                        continue;
                    }

                    var canDataQueue = _sifCanDevices[devIndex].GetMessageQueue();
                    if (canDataQueue != null)
                    {
                        ZCANDataObj data;
                        while (canDataQueue.TryTake(out data, 100))
                        {
                            try
                            {
                                int chIndex = data.chnl;
                                if (chIndex < 0 || chIndex >= MAX_CHANNELS) continue;

                                if (data.zcanCANFDData.frame.data == null) continue;

                                byte len = data.zcanCANFDData.frame.len;
                                if (len > 64) len = 64;

                                byte[] frameData = new byte[len];
                                Array.Copy(data.zcanCANFDData.frame.data, frameData, len);

                                uint canId = data.zcanCANFDData.frame.can_id;

                                var args = new DataReceivedEventArgs
                                {
                                    RawData = frameData,
                                    ChannelIndex = chIndex,
                                    DeviceIndex = devIndex,
                                    CanId = canId,
                                    Timestamp = DateTime.Now
                                };

                                OnDataReceived(args);
                            }
                            catch (Exception ex)
                            {
                                OnErrorOccurred(ex, $"处理CANFD数据失败 (设备 {devIndex + 1})", devIndex);
                            }
                        }
                    }

                    Thread.Sleep(1);
                }
            }
            catch (Exception ex)
            {
                OnErrorOccurred(ex, $"采集CANFD数据失败 (设备 {devIndex + 1})", devIndex);
            }
        }

        protected virtual void OnDataReceived(DataReceivedEventArgs e)
        {
            DataReceived?.Invoke(this, e);
        }

        protected virtual void OnConnectionStatusChanged(bool isConnected, string message, int deviceIndex)
        {
            ConnectionStatusChanged?.Invoke(this, new ConnectionStatusEventArgs
            {
                IsConnected = isConnected,
                Message = message,
                DeviceIndex = deviceIndex
            });
        }

        protected virtual void OnErrorOccurred(Exception ex, string message, int deviceIndex)
        {
            ErrorOccurred?.Invoke(this, new ErrorEventArgs
            {
                Exception = ex,
                ErrorMessage = message,
                DeviceIndex = deviceIndex
            });
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed) return;

            if (disposing)
            {
                Disconnect();
            }

            _isDisposed = true;
        }

        ~CanFDCommunicator()
        {
            Dispose(false);
        }

        private static bool[] ParseSelectedDevices(Dictionary<string, object> parameters)
        {
            var selected = new bool[MAX_DEVICES];
            if (parameters == null || !parameters.TryGetValue("deviceIndices", out object value))
            {
                for (int i = 0; i < MAX_DEVICES; i++)
                {
                    selected[i] = true;
                }
                return selected;
            }

            if (value is IEnumerable<int> intIndices)
            {
                foreach (int index in intIndices)
                {
                    if (index >= 0 && index < MAX_DEVICES)
                    {
                        selected[index] = true;
                    }
                }
                return selected;
            }

            for (int i = 0; i < MAX_DEVICES; i++)
            {
                selected[i] = true;
            }
            return selected;
        }
    }
}
