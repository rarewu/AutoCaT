using AutoCaT.Protocols;

namespace AutoCaT.DataFlow
{
    public struct PositionFrameKey
    {
        public byte DeviceIndex { get; set; }
        public byte ChannelIndex { get; set; }
        public int McuNumber { get; set; }
        public int ImuNumber { get; set; }
        public bool IsBroadcast { get; set; }

        public int CanPortNumber => DeviceIndex + 1;
        public int ChannelNumber => ChannelIndex + 1;

        public static PositionFrameKey FromRaw(byte deviceIndex, byte channelIndex, uint canId)
        {
            var canIdInfo = CanIdParser.Parse(canId);
            return new PositionFrameKey
            {
                DeviceIndex = deviceIndex,
                ChannelIndex = channelIndex,
                McuNumber = canIdInfo.McuNumber,
                ImuNumber = canIdInfo.ImuNumber,
                IsBroadcast = canIdInfo.IsBroadcast
            };
        }

        public string ToStorageKey()
        {
            if (IsBroadcast)
            {
                return $"CAN{CanPortNumber}_CH{ChannelNumber}_BROADCAST";
            }

            return $"CAN{CanPortNumber}_CH{ChannelNumber}_MCU{McuNumber + 1:D2}_IMU{ImuNumber + 1:D2}";
        }
    }
}
