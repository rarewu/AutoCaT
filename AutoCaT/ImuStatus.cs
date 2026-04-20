using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCaT
{
    public class ImuStatus
    {
        public int Id { get; set; }

        public bool IsOk { get; set; }
        public bool IsAlarm { get; set; }

        public string Group { get; set; }   // CAN口分组，如CAN1、CAN2
        public string Zone { get; set; }    // 工位

        public string DeviceId { get; set; }

        /// <summary>
        /// 串口侧为 true；CAN 侧为 false。
        /// </summary>
        public bool IsSerial { get; set; }

        /// <summary>
        /// 串口路序号 0~5；-1 表示非串口。
        /// </summary>
        public int SerialPortIndex { get; set; } = -1;

        public int DeviceIndex { get; set; }  // 设备索引 0~3
        public int Channel { get; set; }
        public int CanPortNumber { get; set; }  // CAN口编号 1~4
        public int ChannelNumber { get; set; }  // CAN通道编号 1~2
        public int McuNumber { get; set; }   // MCU编号 0~29
        public int ImuInMcuIndex { get; set; }  // MCU内的IMU编号 0~8
        public float Ax { get; set; }
        public float Ay { get; set; }
        public float Az { get; set; }
        public float Gx { get; set; }
        public float Gy { get; set; }
        public float Gz { get; set; }

        public string AlarmMsg { get; set; }

        public string SN { get; set; }
        public string Acupoint { get; set; }
        public bool HasSN => !string.IsNullOrEmpty(SN) && SN != "Unknown";
        public bool IsCalibratedFrame { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public bool HasDataUpdate => (DateTime.Now - LastUpdateTime).TotalSeconds < 2;
        public ImuDisplayState DisplayState { get; set; }
    }

    public enum ImuDisplayState
    {
        Unknown,
        CalibratedWithSN,
        RawWithSN,
        HasSNButUpdateError,
        NoSNButHasUpdate,
        NoSNNoUpdate
    }
    public class AlarmRecord
    {
        public DateTime Time { get; set; }
        public int ImuId { get; set; }
        public string Message { get; set; }
    }
    /// <summary>
    /// IMU状态操作事件
    /// </summary>
    public static class UiEventBus
    {
        public static Action<ImuStatus> ImuSelected;
        public static Action<ImuStatus> ImuDoubleClicked;
        public static Action<AlarmRecord> AlarmTriggered;
    }
}
