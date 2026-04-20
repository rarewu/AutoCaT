using System;
using System.Collections.Generic;

namespace AutoCaT.UI.Realtime
{
    internal readonly struct ImuUiKey : IEquatable<ImuUiKey>
    {
        public readonly string Key;

        private ImuUiKey(string key)
        {
            Key = key ?? string.Empty;
        }

        public static ImuUiKey FromRealtime(IMURealtimeData data)
        {
            if (data == null)
            {
                return new ImuUiKey(string.Empty);
            }

            if (data.IsSerialTransport)
            {
                return new ImuUiKey($"S:{data.SerialPortIndex}:{data.McuNumber}:{data.ImuNumber}");
            }

            return new ImuUiKey($"C:{data.DeviceIndex}:{data.ChannelIndex}:{data.McuNumber}:{data.ImuNumber}");
        }

        public static ImuUiKey FromImuStatus(ImuStatus imu)
        {
            if (imu == null)
            {
                return new ImuUiKey(string.Empty);
            }

            if (imu.IsSerial)
            {
                return new ImuUiKey($"S:{imu.SerialPortIndex}:{imu.McuNumber}:{imu.ImuInMcuIndex}");
            }

            return new ImuUiKey($"C:{imu.DeviceIndex}:{imu.ChannelNumber - 1}:{imu.McuNumber}:{imu.ImuInMcuIndex}");
        }

        public bool Equals(ImuUiKey other)
        {
            return string.Equals(Key, other.Key, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is ImuUiKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Key != null ? StringComparer.Ordinal.GetHashCode(Key) : 0;
        }
    }

    /// <summary>
    /// 统一封装实时域模型到 UI 模型的映射规则。
    /// </summary>
    internal class RealtimeUiModelMapper
    {
        internal Dictionary<ImuUiKey, IMURealtimeData> BuildRealtimeLookup(List<IMURealtimeData> dataList)
        {
            var result = new Dictionary<ImuUiKey, IMURealtimeData>();
            if (dataList == null)
            {
                return result;
            }

            foreach (IMURealtimeData data in dataList)
            {
                if (data == null)
                {
                    continue;
                }

                result[ImuUiKey.FromRealtime(data)] = data;
            }

            return result;
        }

        internal void ApplyRealtimeToImuStatus(ImuStatus imu, IMURealtimeData realtimeData)
        {
            if (imu == null || realtimeData == null)
            {
                return;
            }

            imu.Gx = (float)realtimeData.Gx;
            imu.Gy = (float)realtimeData.Gy;
            imu.Gz = (float)realtimeData.Gz;
            imu.Ax = (float)realtimeData.Ax;
            imu.Ay = (float)realtimeData.Ay;
            imu.Az = (float)realtimeData.Az;
            imu.SN = realtimeData.SN;
            imu.Acupoint = realtimeData.Acupoint;
            imu.ChannelNumber = realtimeData.ChannelNumber;
            imu.IsCalibratedFrame = realtimeData.IsCalibratedFrame;
            imu.LastUpdateTime = realtimeData.Timestamp;
        }

        internal void ApplyOnlineStatus(ImuStatus imu, bool isOnline)
        {
            if (imu == null)
            {
                return;
            }

            imu.IsOk = isOnline;
            imu.AlarmMsg = isOnline ? null : "IMU通信掉线";
            if (!isOnline)
            {
                imu.DisplayState = ImuDisplayState.NoSNNoUpdate;
                return;
            }

            RecalculateDisplayState(imu);
        }

        internal void RecalculateDisplayState(ImuStatus imu)
        {
            if (imu == null)
            {
                return;
            }

            bool hasSn = imu.HasSN;
            bool hasDataUpdate = imu.HasDataUpdate;
            bool isCalibratedFrame = imu.IsCalibratedFrame;

            if (hasSn && hasDataUpdate)
            {
                imu.DisplayState = isCalibratedFrame ? ImuDisplayState.CalibratedWithSN : ImuDisplayState.RawWithSN;
            }
            else if (hasSn && !hasDataUpdate)
            {
                imu.DisplayState = ImuDisplayState.HasSNButUpdateError;
            }
            else if (!hasSn && hasDataUpdate)
            {
                imu.DisplayState = ImuDisplayState.NoSNButHasUpdate;
            }
            else
            {
                imu.DisplayState = ImuDisplayState.NoSNNoUpdate;
            }
        }
    }
}
