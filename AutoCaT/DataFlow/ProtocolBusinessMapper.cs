using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoCaT.Protocols;

namespace AutoCaT.DataFlow
{
    internal static class AcupointFormatter
    {
        [System.ThreadStatic]
        private static StringBuilder _acupointBuffer;

        /// <summary>格式化 CAN 穴位标签（热路径尽量复用 StringBuilder，减少插值中间字符串）。</summary>
        public static string FormatCanAcupoint(int deviceIndex, int channelIndex, int mcuNumber, int imuNumber)
        {
            if (_acupointBuffer == null)
            {
                _acupointBuffer = new StringBuilder(32);
            }

            StringBuilder sb = _acupointBuffer;
            sb.Length = 0;
            sb.Append("CAN");
            sb.Append(deviceIndex + 1);
            sb.Append('-');
            sb.Append(channelIndex + 1);
            sb.Append('-');
            sb.Append(mcuNumber + 1);
            sb.Append('-');
            sb.Append(imuNumber + 1);
            return sb.ToString();
        }

        [System.ThreadStatic]
        private static StringBuilder _snBuffer;

        public static string FormatStatusSn330(string prefix, int mcu1Based, int imu1Based)
        {
            if (_snBuffer == null)
            {
                _snBuffer = new StringBuilder(24);
            }

            StringBuilder sb = _snBuffer;
            sb.Length = 0;
            sb.Append(prefix);
            sb.Append('-');
            if (mcu1Based < 10) sb.Append('0');
            sb.Append(mcu1Based);
            sb.Append('-');
            if (imu1Based < 10) sb.Append('0');
            sb.Append(imu1Based);
            return sb.ToString();
        }
    }

    public interface IProtocolDataMapper
    {
        string ProtocolName { get; }

        bool TryMapRealtimeData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            bool isCalibratedFrame,
            out IMURealtimeData mapped);

        bool TryMapStatusData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            out Dictionary<UiStatusCacheKey, IMUStatusInfo> mappedStatuses);
    }

    /// <summary>
    /// 业务映射层：把协议解析结果映射为 UI/业务模型。
    /// 协议层只负责“字节 -> 协议结构体”。
    /// </summary>
    public class ProtocolBusinessMapper
    {
        private readonly List<IProtocolDataMapper> _mappers;

        public ProtocolBusinessMapper()
            : this(new IProtocolDataMapper[]
            {
                new Protocol5150DataMapper(),
                new Protocol330AB1HDataMapper()
            })
        {
        }

        public ProtocolBusinessMapper(IEnumerable<IProtocolDataMapper> mappers)
        {
            _mappers = mappers?.ToList() ?? new List<IProtocolDataMapper>();
        }

        public bool TryMapRealtimeData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            bool isCalibratedFrame,
            out IMURealtimeData mapped)
        {
            mapped = null;
            IProtocolDataMapper mapper = ResolveMapper(parsedData);
            if (mapper == null)
            {
                return false;
            }

            return mapper.TryMapRealtimeData(frame, canIdInfo, parsedData, isCalibratedFrame, out mapped);
        }

        public bool TryMapStatusData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            out Dictionary<UiStatusCacheKey, IMUStatusInfo> mappedStatuses)
        {
            mappedStatuses = null;
            IProtocolDataMapper mapper = ResolveMapper(parsedData);
            if (mapper == null)
            {
                return false;
            }

            return mapper.TryMapStatusData(frame, canIdInfo, parsedData, out mappedStatuses);
        }

        private IProtocolDataMapper ResolveMapper(ProtocolData parsedData)
        {
            if (parsedData == null || string.IsNullOrWhiteSpace(parsedData.ProtocolName))
            {
                return null;
            }

            return _mappers.FirstOrDefault(m => string.Equals(m.ProtocolName, parsedData.ProtocolName, System.StringComparison.OrdinalIgnoreCase));
        }
    }

    internal static class ProtocolDataMapperHelper
    {
        public static IMURealtimeData CreateRealtimeModel(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            RealTimeData realTimeData,
            bool isCalibratedFrame,
            string fallbackSn)
        {
            return IMURealtimeDataFactory.Create(
                sn: string.IsNullOrWhiteSpace(realTimeData.SN) ? fallbackSn : realTimeData.SN,
                acupoint: canIdInfo.IsBroadcast
                    ? "广播"
                    : AcupointFormatter.FormatCanAcupoint(frame.DeviceIndex, frame.ChannelIndex, canIdInfo.McuNumber, canIdInfo.ImuNumber),
                ax: realTimeData.Ax,
                ay: realTimeData.Ay,
                az: realTimeData.Az,
                gx: realTimeData.Gx,
                gy: realTimeData.Gy,
                gz: realTimeData.Gz,
                deviceIndex: frame.DeviceIndex,
                channelIndex: frame.ChannelIndex,
                imuIndex: canIdInfo.ImuNumber,
                mcuNumber: canIdInfo.McuNumber,
                imuNumber: canIdInfo.ImuNumber,
                canPortNumber: frame.DeviceIndex + 1,
                channelNumber: frame.ChannelIndex + 1,
                isCalibratedFrame: isCalibratedFrame,
                timestamp: frame.Timestamp);
        }
    }

    public class Protocol5150DataMapper : IProtocolDataMapper
    {
        public string ProtocolName => "5150";

        public bool TryMapRealtimeData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            bool isCalibratedFrame,
            out IMURealtimeData mapped)
        {
            mapped = null;
            if (parsedData == null || parsedData.DataType != ProtocolDataType.RealTimeData || !(parsedData.Data is RealTimeData realTimeData))
            {
                return false;
            }

            string fallbackSn = $"MEMS-{realTimeData.IMUIndex:D3}";
            mapped = ProtocolDataMapperHelper.CreateRealtimeModel(frame, canIdInfo, realTimeData, isCalibratedFrame, fallbackSn);
            return true;
        }

        public bool TryMapStatusData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            out Dictionary<UiStatusCacheKey, IMUStatusInfo> mappedStatuses)
        {
            mappedStatuses = null;
            return false;
        }
    }

    public class Protocol330AB1HDataMapper : IProtocolDataMapper
    {
        public string ProtocolName => "330AB1H";

        public bool TryMapRealtimeData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            bool isCalibratedFrame,
            out IMURealtimeData mapped)
        {
            mapped = null;
            if (parsedData == null || parsedData.DataType != ProtocolDataType.RealTimeData || !(parsedData.Data is RealTimeData realTimeData))
            {
                return false;
            }

            string fallbackSn = $"330AB1H-{realTimeData.IMUIndex:D2}";
            mapped = ProtocolDataMapperHelper.CreateRealtimeModel(frame, canIdInfo, realTimeData, isCalibratedFrame, fallbackSn);
            return true;
        }

        public bool TryMapStatusData(
            RawFrameData frame,
            CanIdInfo canIdInfo,
            ProtocolData parsedData,
            out Dictionary<UiStatusCacheKey, IMUStatusInfo> mappedStatuses)
        {
            mappedStatuses = null;
            if (parsedData == null || parsedData.DataType != ProtocolDataType.StatusData || !(parsedData.Data is Protocol330AB1HStatusData statusData))
            {
                return false;
            }

            var result = new Dictionary<UiStatusCacheKey, IMUStatusInfo>();
            for (int imuIndex = 0; imuIndex < statusData.ImuOnlineStates.Length; imuIndex++)
            {
                bool isOnline = statusData.ImuOnlineStates[imuIndex];
                string acupoint = AcupointFormatter.FormatCanAcupoint(frame.DeviceIndex, frame.ChannelIndex, canIdInfo.McuNumber, imuIndex);
                var key = new UiStatusCacheKey(
                    (byte)frame.DeviceIndex,
                    (byte)frame.ChannelIndex,
                    (byte)canIdInfo.McuNumber,
                    (byte)imuIndex);
                result[key] = IMUStatusInfoFactory.Create(
                    sn: AcupointFormatter.FormatStatusSn330("330AB1H", canIdInfo.McuNumber + 1, imuIndex + 1),
                    status: isOnline ? "在线" : "离线",
                    frameFormat: "330AB1H",
                    acupoint: acupoint,
                    deviceIndex: frame.DeviceIndex,
                    channelIndex: frame.ChannelIndex,
                    imuIndex: imuIndex,
                    mcuNumber: canIdInfo.McuNumber,
                    imuNumber: imuIndex);
            }

            mappedStatuses = result;
            return true;
        }
    }
}
