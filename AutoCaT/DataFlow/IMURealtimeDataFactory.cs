using System;

namespace AutoCaT.DataFlow
{
    /// <summary>
    /// 统一构建 IMURealtimeData，减少跨层重复字段拼装。
    /// </summary>
    public static class IMURealtimeDataFactory
    {
        public static IMURealtimeData Create(
            string sn,
            string acupoint,
            double ax,
            double ay,
            double az,
            double gx,
            double gy,
            double gz,
            int deviceIndex,
            int channelIndex,
            int imuIndex,
            int? mcuNumber = null,
            int? imuNumber = null,
            int? canPortNumber = null,
            int? channelNumber = null,
            bool isCalibratedFrame = false,
            DateTime? timestamp = null)
        {
            return new IMURealtimeData
            {
                SN = sn,
                Acupoint = acupoint,
                Ax = ax,
                Ay = ay,
                Az = az,
                Gx = gx,
                Gy = gy,
                Gz = gz,
                DeviceIndex = deviceIndex,
                ChannelIndex = channelIndex,
                IMUIndex = imuIndex,
                McuNumber = mcuNumber ?? imuIndex,
                ImuNumber = imuNumber ?? imuIndex,
                CanPortNumber = canPortNumber ?? (deviceIndex + 1),
                ChannelNumber = channelNumber ?? (channelIndex + 1),
                IsCalibratedFrame = isCalibratedFrame,
                Timestamp = timestamp ?? DateTime.Now
            };
        }
    }
}
