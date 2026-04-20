using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCaT
{
    public static class Utility
    {
        public class FrameIdInfo
        {
            public uint McuId;
            public uint ImuId;
        }


        public static FrameIdInfo ParseImuPos(uint id)
        {
            return new FrameIdInfo
            {
                McuId = (id >> 4) & 0x1F,
                ImuId = id & 0x0F
            };
        }
        public static string ParseImuPosString(uint id)
        {

            string McuId = ((id >> 4) & 0x1F).ToString("D3");
            string ImuId = (id & 0x0F).ToString("D3");
            return McuId + ImuId;
           
        }
    }
}
