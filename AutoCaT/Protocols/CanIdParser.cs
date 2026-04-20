using System;

namespace AutoCaT.Protocols
{
    public class CanIdInfo
    {
        public uint RawCanId { get; set; }
        public bool IsBroadcast { get; set; }
        public int McuNumber { get; set; }
        public int ImuNumber { get; set; }
        public string Acupoint => $"{McuNumber}-{ImuNumber}";

        public CanIdInfo()
        {
            IsBroadcast = false;
            McuNumber = 0;
            ImuNumber = 0;
        }
    }

    public static class CanIdParser
    {
        private const uint BROADCAST_ID = 0x400;

        public static CanIdInfo Parse(uint canId)
        {
            var info = new CanIdInfo
            {
                RawCanId = canId
            };

            if (canId == BROADCAST_ID)
            {
                info.IsBroadcast = true;
                return info;
            }

            info.McuNumber = (int)((canId >> 5) & 0x0F);
            info.ImuNumber = (int)(canId & 0x1F);

            return info;
        }

        public static uint BuildCanId(int mcuNumber, int imuNumber)
        {
            if (mcuNumber < 0 || mcuNumber > 15)
                throw new ArgumentOutOfRangeException(nameof(mcuNumber), "MCU编号必须在0~15之间");
            
            if (imuNumber < 0 || imuNumber > 31)
                throw new ArgumentOutOfRangeException(nameof(imuNumber), "IMU编号必须在0~31之间");

            uint canId = 0;
            canId |= 0x600;
            canId |= (uint)((mcuNumber & 0x0F) << 5);
            canId |= (uint)(imuNumber & 0x1F);

            return canId;
        }
    }
}
