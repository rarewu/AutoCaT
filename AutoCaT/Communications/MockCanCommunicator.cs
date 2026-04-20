using System;
using System.Collections.Generic;
using System.Threading;

namespace AutoCaT.Communications
{
    public class MockCanCommunicator : ICommunicator
    {
        private const int MAX_DEVICES = 3;
        private const int MAX_CHANNELS = 2;
        private const int MCUS_PER_CHANNEL = 15;
        private const int IMUS_PER_MCU = 24;
        private const int PRODUCTS_PER_CHANNEL = MCUS_PER_CHANNEL * IMUS_PER_MCU;
        private const int FREQUENCY_HZ = 5;
        private const int FRAME_INTERVAL_MS = 1000 / FREQUENCY_HZ;

        private Thread[] _generateThreads = new Thread[MAX_DEVICES];
        private bool[] _threadRunning = new bool[MAX_DEVICES];
        private bool[] _deviceConnected = new bool[MAX_DEVICES];
        private bool _isDisposed = false;
        private Random _random = new Random();
        private Dictionary<string, double> _productOffsets = new Dictionary<string, double>();
        private readonly Dictionary<int, string> _deviceProtocols = new Dictionary<int, string>();
        private readonly Dictionary<string, byte> _sequenceCounters = new Dictionary<string, byte>();

        public string CommunicationType => "MockCAN";
        public bool IsConnected { get; private set; }

        public bool[] DeviceConnected => _deviceConnected;

        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<ConnectionStatusEventArgs> ConnectionStatusChanged;
        public event EventHandler<ErrorEventArgs> ErrorOccurred;

        public MockCanCommunicator()
        {
        }

        public bool Connect(Dictionary<string, object> parameters = null)
        {
            try
            {
                ApplyProtocolParameters(parameters);
                bool[] selectedDevices = ParseSelectedDevices(parameters);
                bool anyConnected = false;
                for (int devIndex = 0; devIndex < MAX_DEVICES; devIndex++)
                {
                    if (selectedDevices[devIndex])
                    {
                        StartMockDevice(devIndex);
                        anyConnected = anyConnected || _deviceConnected[devIndex];
                    }
                }

                IsConnected = anyConnected;
                OnConnectionStatusChanged(anyConnected, anyConnected ? "模拟CAN设备连接成功" : "未成功连接任何模拟CAN设备", -1);
                return anyConnected;
            }
            catch (Exception ex)
            {
                OnErrorOccurred(ex, "连接模拟CAN设备失败", -1);
                return false;
            }
        }

        public bool Disconnect()
        {
            try
            {
                for (int devIndex = 0; devIndex < MAX_DEVICES; devIndex++)
                {
                    StopMockDevice(devIndex);
                }

                IsConnected = false;
                OnConnectionStatusChanged(false, "模拟CAN设备已断开", -1);
                return true;
            }
            catch (Exception ex)
            {
                OnErrorOccurred(ex, "断开模拟CAN设备失败", -1);
                return false;
            }
        }

        public bool SendData(byte[] data)
        {
            return true;
        }

        public bool SendFrame(uint canId, byte[] data, int? deviceIndex = null)
        {
            return true;
        }

        public bool SendCommand(byte commandId, byte[] parameters = null)
        {
            return true;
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

        private void StartMockDevice(int devIndex)
        {
            try
            {
                _deviceConnected[devIndex] = true;
                OnConnectionStatusChanged(true, $"模拟CAN设备 {devIndex + 1} 启动成功", devIndex);

                if (_generateThreads[devIndex] == null || !_generateThreads[devIndex].IsAlive)
                {
                    _threadRunning[devIndex] = true;
                    int index = devIndex;
                    _generateThreads[devIndex] = new Thread(() => GenerateDataThread(index));
                    _generateThreads[devIndex].IsBackground = true;
                    _generateThreads[devIndex].Start();
                }
            }
            catch (Exception ex)
            {
                _deviceConnected[devIndex] = false;
                OnErrorOccurred(ex, $"启动模拟CAN设备 {devIndex + 1} 失败", devIndex);
            }
        }

        private void StopMockDevice(int devIndex)
        {
            try
            {
                if (_generateThreads[devIndex] != null && _generateThreads[devIndex].IsAlive)
                {
                    _threadRunning[devIndex] = false;
                    _generateThreads[devIndex].Join(1000);
                    _generateThreads[devIndex] = null;
                }

                _deviceConnected[devIndex] = false;
                OnConnectionStatusChanged(false, $"模拟CAN设备 {devIndex + 1} 已关闭", devIndex);
            }
            catch (Exception ex)
            {
                _deviceConnected[devIndex] = false;
                OnErrorOccurred(ex, $"关闭模拟CAN设备 {devIndex + 1} 失败", devIndex);
            }
        }

        private void GenerateDataThread(int devIndex)
        {
            int productCounter = 0;

            while (_threadRunning[devIndex])
            {
                try
                {
                    DateTime startTime = DateTime.Now;

                    for (int chIndex = 0; chIndex < MAX_CHANNELS; chIndex++)
                    {
                        if (!string.Equals(GetDeviceProtocol(devIndex), "330AB1H", StringComparison.OrdinalIgnoreCase))
                        {
                            for (int i = 0; i < PRODUCTS_PER_CHANNEL; i++)
                            {
                                int productIndex = (productCounter + i) % PRODUCTS_PER_CHANNEL;
                                GenerateAndSendFrame5150(devIndex, chIndex, productIndex);
                            }
                        }
                        else
                        {
                            GenerateAndSend330AB1HFrames(devIndex, chIndex, productCounter);
                        }
                    }

                    productCounter++;

                    DateTime endTime = DateTime.Now;
                    int elapsed = (int)(endTime - startTime).TotalMilliseconds;
                    int sleepTime = Math.Max(0, FRAME_INTERVAL_MS - elapsed);
                    if (sleepTime > 0)
                    {
                        Thread.Sleep(sleepTime);
                    }
                }
                catch (Exception ex)
                {
                    OnErrorOccurred(ex, $"生成模拟数据失败 (设备 {devIndex + 1})", devIndex);
                    Thread.Sleep(100);
                }
            }
        }

        private void GenerateAndSendFrame5150(int devIndex, int chIndex, int productIndex)
        {
            uint canId = GenerateCanId(productIndex);
            byte[] frameData = GenerateFrameData5150(devIndex, chIndex, productIndex);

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

        private uint GenerateCanId(int productIndex)
        {
            int mcuIndex = productIndex / IMUS_PER_MCU;
            int imuIndex = productIndex % IMUS_PER_MCU;

            uint canId = 0x600;
            canId |= (uint)((mcuIndex & 0x0F) << 5);
            canId |= (uint)(imuIndex & 0x1F);

            return canId;
        }

        private byte[] GenerateFrameData5150(int devIndex, int chIndex, int productIndex)
        {
            byte[] frame = new byte[64];

            frame[0] = 0xBD;
            frame[1] = 0x64;
            frame[2] = 0x8B;

            string key = $"{devIndex}_{chIndex}_{productIndex}";
            if (!_productOffsets.ContainsKey(key))
            {
                _productOffsets[key] = _random.NextDouble() * Math.PI * 2;
            }

            double offset = _productOffsets[key];
            double time = DateTime.Now.TimeOfDay.TotalSeconds;

            double baseValue = 10000;
            double amplitude = 5000;
            double noise = 500;

            short gx = (short)(baseValue + amplitude * Math.Sin(time * 0.5 + offset) + _random.NextDouble() * noise - noise / 2);
            short gy = (short)(baseValue + amplitude * Math.Sin(time * 0.7 + offset + 1) + _random.NextDouble() * noise - noise / 2);
            short gz = (short)(baseValue + amplitude * Math.Sin(time * 0.9 + offset + 2) + _random.NextDouble() * noise - noise / 2);
            short ax = (short)(baseValue + amplitude * Math.Sin(time * 0.3 + offset + 3) + _random.NextDouble() * noise - noise / 2);
            short ay = (short)(baseValue + amplitude * Math.Sin(time * 0.4 + offset + 4) + _random.NextDouble() * noise - noise / 2);
            short az = (short)(baseValue + amplitude * Math.Sin(time * 0.6 + offset + 5) + _random.NextDouble() * noise - noise / 2);

            frame[3] = (byte)(gx & 0xFF);
            frame[4] = (byte)((gx >> 8) & 0xFF);
            frame[5] = (byte)(gy & 0xFF);
            frame[6] = (byte)((gy >> 8) & 0xFF);
            frame[7] = (byte)(gz & 0xFF);
            frame[8] = (byte)((gz >> 8) & 0xFF);
            frame[9] = (byte)(ax & 0xFF);
            frame[10] = (byte)((ax >> 8) & 0xFF);
            frame[11] = (byte)(ay & 0xFF);
            frame[12] = (byte)((ay >> 8) & 0xFF);
            frame[13] = (byte)(az & 0xFF);
            frame[14] = (byte)((az >> 8) & 0xFF);

            uint sn = (uint)(devIndex * 1000000 + chIndex * 100000 + productIndex + 100000);
            frame[15] = (byte)(sn & 0xFF);
            frame[16] = (byte)((sn >> 8) & 0xFF);
            frame[17] = (byte)((sn >> 16) & 0xFF);
            frame[18] = (byte)((sn >> 24) & 0xFF);

            return frame;
        }

        private void GenerateAndSend330AB1HFrames(int devIndex, int chIndex, int productCounter)
        {
            uint timestampMs = (uint)Environment.TickCount;
            for (int mcu = 0; mcu < MCUS_PER_CHANNEL; mcu++)
            {
                uint statusCanId = GenerateCanId(mcu * IMUS_PER_MCU + (IMUS_PER_MCU - 1));
                byte[] statusFrame = Generate330AB1HStatusFrame(devIndex, chIndex, mcu, timestampMs);
                OnDataReceived(new DataReceivedEventArgs
                {
                    RawData = statusFrame,
                    ChannelIndex = chIndex,
                    DeviceIndex = devIndex,
                    CanId = statusCanId,
                    Timestamp = DateTime.Now
                });

                for (int imu = 0; imu < IMUS_PER_MCU; imu++)
                {
                    int productIndex = mcu * IMUS_PER_MCU + imu;
                    uint canId = GenerateCanId(productIndex);
                    byte[] frameData = Generate330AB1HDataFrame(devIndex, chIndex, imu, timestampMs, productCounter);
                    OnDataReceived(new DataReceivedEventArgs
                    {
                        RawData = frameData,
                        ChannelIndex = chIndex,
                        DeviceIndex = devIndex,
                        CanId = canId,
                        Timestamp = DateTime.Now
                    });
                }
            }
        }

        private byte[] Generate330AB1HStatusFrame(int devIndex, int chIndex, int mcu, uint timestampMs)
        {
            byte[] frame = new byte[64];
            frame[0] = 0xBD;
            frame[1] = 0x64;
            frame[2] = 0x7C;
            frame[3] = (byte)(IMUS_PER_MCU - 1);
            WriteUInt16(frame, 4, 0x24);
            WriteUInt32(frame, 6, timestampMs);
            frame[10] = NextSequence(devIndex, chIndex);

            for (int i = 0; i < IMUS_PER_MCU; i++)
            {
                // 约5%的概率离线，便于UI观察掉线效果
                frame[11 + i] = _random.NextDouble() < 0.05 ? (byte)0x00 : (byte)0x01;
            }

            ushort crc = CalculateCRC16(frame, 0, 35);
            WriteUInt16(frame, 35, crc);
            return frame;
        }

        private byte[] Generate330AB1HDataFrame(int devIndex, int chIndex, int imuIndex, uint timestampMs, int productCounter)
        {
            byte[] frame = new byte[64];
            frame[0] = 0xBD;
            frame[1] = 0x64;
            frame[2] = 0xCF;
            frame[3] = (byte)imuIndex;
            WriteUInt16(frame, 4, 0x24);
            WriteUInt32(frame, 6, timestampMs);
            frame[10] = NextSequence(devIndex, chIndex);

            uint seed = (uint)((devIndex + 1) * 100000 + (chIndex + 1) * 10000 + productCounter * 10 + imuIndex);
            WriteUInt32(frame, 11, seed + 1);
            WriteUInt32(frame, 15, seed + 2);
            WriteUInt32(frame, 19, seed + 3);
            WriteUInt32(frame, 23, seed + 4);
            WriteUInt32(frame, 27, seed + 5);
            WriteUInt32(frame, 31, seed + 6);
            WriteUInt32(frame, 35, 2500 + (uint)_random.Next(0, 100));
            WriteUInt32(frame, 39, 2600 + (uint)_random.Next(0, 100));
            WriteUInt32(frame, 43, 2700 + (uint)_random.Next(0, 100));

            ushort crc = CalculateCRC16(frame, 0, 47);
            WriteUInt16(frame, 47, crc);
            return frame;
        }

        private static void WriteUInt16(byte[] frame, int offset, ushort value)
        {
            frame[offset] = (byte)(value & 0xFF);
            frame[offset + 1] = (byte)((value >> 8) & 0xFF);
        }

        private static void WriteUInt32(byte[] frame, int offset, uint value)
        {
            frame[offset] = (byte)(value & 0xFF);
            frame[offset + 1] = (byte)((value >> 8) & 0xFF);
            frame[offset + 2] = (byte)((value >> 16) & 0xFF);
            frame[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        private static ushort CalculateCRC16(byte[] data, int offset, int length)
        {
            ushort crc = 0xFFFF;
            int end = Math.Min(offset + length, data.Length);
            for (int i = offset; i < end; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return crc;
        }

        private byte NextSequence(int devIndex, int chIndex)
        {
            string key = $"{devIndex}_{chIndex}";
            if (!_sequenceCounters.TryGetValue(key, out byte current))
            {
                _sequenceCounters[key] = 0;
                return 0;
            }

            byte next = (byte)(current + 1);
            _sequenceCounters[key] = next;
            return next;
        }

        private string GetDeviceProtocol(int devIndex)
        {
            if (_deviceProtocols.TryGetValue(devIndex, out string protocolName))
            {
                return protocolName ?? string.Empty;
            }
            return "5150";
        }

        private void ApplyProtocolParameters(Dictionary<string, object> parameters)
        {
            _deviceProtocols.Clear();
            if (parameters == null || !parameters.TryGetValue("deviceProtocols", out object value))
            {
                return;
            }

            if (value is Dictionary<int, string> typedMap)
            {
                foreach (var kvp in typedMap)
                {
                    _deviceProtocols[kvp.Key] = kvp.Value;
                }
            }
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

        ~MockCanCommunicator()
        {
            Dispose(false);
        }
    }
}
