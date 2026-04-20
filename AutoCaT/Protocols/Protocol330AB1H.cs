using System;
using System.Collections.Generic;

namespace AutoCaT.Protocols
{
    /// <summary>
    /// 330AB1H IMU工装协议（CANFD）
    /// 帧格式：
    /// - 状态帧: BD 64 7C
    /// - 数据帧: BD 64 CF
    /// </summary>
    public class Protocol330AB1H : IProtocol
    {
        public string ProtocolName => "330AB1H";
        public string ProtocolVersion => "1.0";

        private static readonly byte[] StatusHeader = { 0xBD, 0x64, 0x7C };
        private static readonly byte[] DataHeader = { 0xBD, 0x64, 0xCF };

        private static readonly List<ProtocolFrameHeader> FrameHeaders = new List<ProtocolFrameHeader>
        {
            new ProtocolFrameHeader { Header = StatusHeader, Description = "330AB1H IMU状态帧", DataType = ProtocolDataType.StatusData },
            new ProtocolFrameHeader { Header = DataHeader, Description = "330AB1H IMU实时数据帧", DataType = ProtocolDataType.RealTimeData }
        };

        public bool CanParseFrame(byte[] frameData)
        {
            if (frameData == null || frameData.Length < 3)
            {
                return false;
            }

            return IsHeader(frameData, StatusHeader) || IsHeader(frameData, DataHeader);
        }

        public ProtocolData ParseFrame(byte[] frameData)
        {
            if (!CanParseFrame(frameData))
            {
                return null;
            }

            var protocolData = new ProtocolData
            {
                ProtocolName = ProtocolName,
                Timestamp = DateTime.Now,
                RawData = frameData,
                DataType = ProtocolDataType.Unknown
            };

            if (IsHeader(frameData, StatusHeader))
            {
                protocolData.DataType = ProtocolDataType.StatusData;
                protocolData.Data = ParseStatusFrame(frameData);
            }
            else if (IsHeader(frameData, DataHeader))
            {
                protocolData.DataType = ProtocolDataType.RealTimeData;
                protocolData.Data = ParseDataFrame(frameData);
            }

            return protocolData.Data == null ? null : protocolData;
        }

        public byte[] BuildCommand(ProtocolCommandType commandType, Dictionary<string, object> parameters = null)
        {
            // 330AB1H当前只实现接收解析；指令构造保持未实现。
            return null;
        }

        public List<ProtocolFrameHeader> GetFrameHeaders()
        {
            return new List<ProtocolFrameHeader>(FrameHeaders);
        }

        private static bool IsHeader(byte[] frameData, byte[] header)
        {
            if (frameData.Length < header.Length)
            {
                return false;
            }

            for (int i = 0; i < header.Length; i++)
            {
                if (frameData[i] != header[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static Protocol330AB1HStatusData ParseStatusFrame(byte[] frameData)
        {
            // 最小需要到CRC高字节（byte36）
            if (frameData.Length < 37)
            {
                return null;
            }

            // byte4~5 固定长度 0x24（36）
            ushort payloadLength = BitConverter.ToUInt16(frameData, 4);
            if (payloadLength != 0x24)
            {
                return null;
            }

            // 状态帧 CRC16: byte35~36，覆盖byte0~34
            ushort frameCrc = BitConverter.ToUInt16(frameData, 35);
            ushort calcCrc = CalculateCRC16(frameData, 0, 35);
            if (frameCrc != calcCrc)
            {
                return null;
            }

            var statusBytes = new byte[24];
            Array.Copy(frameData, 11, statusBytes, 0, Math.Min(24, frameData.Length - 11));

            var imuOnlineStates = new bool[24];
            for (int i = 0; i < 24; i++)
            {
                imuOnlineStates[i] = statusBytes[i] == 0x01;
            }

            return new Protocol330AB1HStatusData
            {
                ImuIndex = frameData[3],
                PayloadLength = payloadLength,
                RawTimestamp = BitConverter.ToUInt32(frameData, 6),
                Sequence = frameData[10],
                StatusBytes = statusBytes,
                ImuOnlineStates = imuOnlineStates
            };
        }

        private static RealTimeData ParseDataFrame(byte[] frameData)
        {
            // 最小需要到CRC高字节（byte48）
            if (frameData.Length < 49)
            {
                return null;
            }

            ushort payloadLength = BitConverter.ToUInt16(frameData, 4);
            if (payloadLength != 0x24)
            {
                return null;
            }

            // 数据帧 CRC16: byte47~48，覆盖byte0~46
            ushort frameCrc = BitConverter.ToUInt16(frameData, 47);
            ushort calcCrc = CalculateCRC16(frameData, 0, 47);
            if (frameCrc != calcCrc)
            {
                return null;
            }

            return new RealTimeData
            {
                IMUIndex = frameData[3],
                RawTimestamp = BitConverter.ToUInt32(frameData, 6),
                Sequence = frameData[10],
                Gx = BitConverter.ToUInt32(frameData, 11),
                Gy = BitConverter.ToUInt32(frameData, 15),
                Gz = BitConverter.ToUInt32(frameData, 19),
                Ax = BitConverter.ToUInt32(frameData, 23),
                Ay = BitConverter.ToUInt32(frameData, 27),
                Az = BitConverter.ToUInt32(frameData, 31),
                Temp0 = BitConverter.ToUInt32(frameData, 35),
                Temp1 = BitConverter.ToUInt32(frameData, 39),
                Temp2 = BitConverter.ToUInt32(frameData, 43)
            };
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
    }

    public class Protocol330AB1HStatusData
    {
        public byte ImuIndex { get; set; }
        public ushort PayloadLength { get; set; }
        public uint RawTimestamp { get; set; }
        public byte Sequence { get; set; }
        public byte[] StatusBytes { get; set; }
        public bool[] ImuOnlineStates { get; set; }
    }
}
