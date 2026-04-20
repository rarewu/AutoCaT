namespace AutoCaT.DataFlow
{
    /// <summary>
    /// 统一构建 IMUStatusInfo，避免状态字段在多个入口分散定义。
    /// </summary>
    public static class IMUStatusInfoFactory
    {
        public static IMUStatusInfo Create(
            string sn,
            string status,
            string frameFormat,
            string acupoint,
            int deviceIndex,
            int channelIndex,
            int imuIndex,
            int? mcuNumber = null,
            int? imuNumber = null)
        {
            return new IMUStatusInfo
            {
                SN = sn,
                Status = status,
                FrameFormat = frameFormat,
                Acupoint = acupoint,
                DeviceIndex = deviceIndex,
                ChannelIndex = channelIndex,
                IMUIndex = imuIndex,
                McuNumber = mcuNumber ?? 0,
                ImuNumber = imuNumber ?? imuIndex
            };
        }
    }
}
