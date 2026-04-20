using System;
using System.Collections.Generic;
using System.Text;

namespace AutoCaT.Protocols
{
    /// <summary>
    /// 5150 协议实现：负责帧识别、数据解析与命令构建。
    /// </summary>
    public class Protocol5150 : IProtocol
    {
        public string ProtocolName => "5150";
        public string ProtocolVersion => "1.0";

        /// <summary>
        /// 协议已知帧头定义表，按帧头匹配到对应的数据类型。
        /// </summary>
        private static readonly List<ProtocolFrameHeader> FrameHeaders = new List<ProtocolFrameHeader>
        {
            new ProtocolFrameHeader { Header = new byte[] { 0xBD, 0x64, 0xCF }, Description = "原始数据周期上报", DataType = ProtocolDataType.RealTimeData },
            new ProtocolFrameHeader { Header = new byte[] { 0xBD, 0x64, 0x8B }, Description = "标定后数据周期上报", DataType = ProtocolDataType.RealTimeData },
            new ProtocolFrameHeader { Header = new byte[] { 0xBD, 0x64, 0x62 }, Description = "读SN广播响应/标定读取响应", DataType = ProtocolDataType.SNData },
            new ProtocolFrameHeader { Header = new byte[] { 0xBD, 0x64, 0xEA }, Description = "保存配置响应", DataType = ProtocolDataType.CommandResponse },
            new ProtocolFrameHeader { Header = new byte[] { 0xBD, 0x64, 0x2E }, Description = "切帧/标定写入指令", DataType = ProtocolDataType.CommandResponse },
            new ProtocolFrameHeader { Header = new byte[] { 0xBD, 0x64, 0x22 }, Description = "读SN广播/标定读取广播指令", DataType = ProtocolDataType.CommandResponse },
            new ProtocolFrameHeader { Header = new byte[] { 0xBD, 0x64, 0x6E }, Description = "标定写入响应", DataType = ProtocolDataType.CommandResponse }
        };

        /// <summary>
        /// 判断输入字节流是否为 5150 协议可识别帧。
        /// </summary>
        /// <param name="frameData">待检测的原始帧数据。</param>
        /// <returns>匹配已知帧头返回 true，否则 false。</returns>
        public bool CanParseFrame(byte[] frameData)
        {
            if (frameData == null || frameData.Length < 3)
                return false;

            foreach (var header in FrameHeaders)
            {
                if (frameData.Length >= header.Header.Length)
                {
                    bool match = true;
                    for (int i = 0; i < header.Header.Length; i++)
                    {
                        if (frameData[i] != header.Header[i])
                        {
                            match = false;
                            break;
                        }
                    }
                    if (match)
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 解析 5150 协议帧，并返回统一协议数据对象。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <returns>解析成功返回 <see cref="ProtocolData"/>，否则返回 null。</returns>
        public ProtocolData ParseFrame(byte[] frameData)
        {
            if (!CanParseFrame(frameData))
                return null;

            var protocolData = new ProtocolData
            {
                ProtocolName = ProtocolName,
                RawData = frameData,
                Timestamp = DateTime.Now,
                DataType = ProtocolDataType.Unknown
            };

            foreach (var header in FrameHeaders)
            {
                if (frameData.Length >= header.Header.Length)
                {
                    bool match = true;
                    for (int i = 0; i < header.Header.Length; i++)
                    {
                        if (frameData[i] != header.Header[i])
                        {
                            match = false;
                            break;
                        }
                    }
                    if (match)
                    {
                        protocolData.DataType = header.DataType;
                        protocolData.Data = ParseDataByType(frameData, header.Header, header.DataType);
                        break;
                    }
                }
            }

            return protocolData;
        }

        /// <summary>
        /// 根据帧头类型分发到具体解析方法。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <param name="header">已匹配的帧头。</param>
        /// <param name="dataType">协议数据类型。</param>
        /// <returns>具体业务数据对象。</returns>
        private object ParseDataByType(byte[] frameData, byte[] header, ProtocolDataType dataType)
        {
            if (header.Length >= 3 && header[0] == 0xBD && header[1] == 0x64)
            {
                switch (header[2])
                {
                    case 0xCF:
                        return ParseRawRealTimeData(frameData);
                    case 0x8B:
                        return ParseCalibratedRealTimeData(frameData);
                    case 0x62:
                        return ParseSNData(frameData);
                    case 0xEA:
                        return ParseSaveConfigResponse(frameData);
                    default:
                        return ParseGenericResponse(frameData);
                }
            }

            return null;
        }

        /// <summary>
        /// 解析原始实时帧（0xCF），包含六轴与温度数据。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <returns>实时数据对象，长度不足返回 null。</returns>
        private RealTimeData ParseRawRealTimeData(byte[] frameData)
        {
            if (frameData.Length < 64) return null;

            var data = new RealTimeData
            {
                IMUIndex = frameData[2],
                RawTimestamp = BitConverter.ToUInt32(frameData, 5)
            };

            data.Gx = ParseUlongToFloat(frameData, 10, true);
            data.Gy = ParseUlongToFloat(frameData, 14, true);
            data.Gz = ParseUlongToFloat(frameData, 18, true);
            data.Ax = ParseUlongToFloat(frameData, 22, true);
            data.Ay = ParseUlongToFloat(frameData, 26, true);
            data.Az = ParseUlongToFloat(frameData, 30, true);

            data.Temp0 = ParseUlongToFloat(frameData, 34);
            data.Temp1 = ParseUlongToFloat(frameData, 38);
            data.Temp2 = ParseUlongToFloat(frameData, 42);

            return data;
        }

        /// <summary>
        /// 解析标定后实时帧（0x8B），包含六轴、温度与状态位。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <returns>实时数据对象，长度不足返回 null。</returns>
        private RealTimeData ParseCalibratedRealTimeData(byte[] frameData)
        {
            if (frameData.Length < 64) return null;

            var data = new RealTimeData
            {
                IMUIndex = frameData[2],
                RawTimestamp = BitConverter.ToUInt32(frameData, 5),
                Sequence = frameData[9]
            };

            data.Gx = ParseUlongToFloat(frameData, 10);
            data.Gy = ParseUlongToFloat(frameData, 14);
            data.Gz = ParseUlongToFloat(frameData, 18);
            data.Ax = ParseUlongToFloat(frameData, 22);
            data.Ay = ParseUlongToFloat(frameData, 26);
            data.Az = ParseUlongToFloat(frameData, 30);

            data.Temperature = BitConverter.ToInt16(frameData, 34);
            data.SelfTest = frameData[36];
            data.Flag = frameData[37];

            return data;
        }

        /// <summary>
        /// 将 4 字节无符号整数按协议规则转换为浮点值。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <param name="offset">起始偏移。</param>
        /// <param name="divideBy65536">是否执行 1/65536 缩放（原始实时帧使用）。</param>
        /// <returns>转换后的浮点值。</returns>
        private float ParseUlongToFloat(byte[] frameData, int offset, bool divideBy65536 = false)
        {
            if (offset + 4 > frameData.Length)
                return 0;

            ulong value = BitConverter.ToUInt32(frameData, offset);
            float result = (float)value;
            
            if (divideBy65536)
            {
                result = result / 65536.0f;
            }
            
            return result;
        }

        /// <summary>
        /// 解析 SN 响应帧（0x62）。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <returns>SN 数据对象，长度不足返回 null。</returns>
        private SNData ParseSNData(byte[] frameData)
        {
            if (frameData.Length < 26) return null;

            var data = new SNData
            {
                DID = (ushort)(frameData[2] | (frameData[3] << 8)),
                IsBroadcast = true
            };

            if (frameData.Length >= 26)
            {
                byte[] snBytes = new byte[20];
                Array.Copy(frameData, 5, snBytes, 0, 20);
                data.SN = Encoding.ASCII.GetString(snBytes).Trim('\0');
            }

            return data;
        }

        /// <summary>
        /// 解析保存配置响应帧（0xEA），输出成功/失败状态。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <returns>命令响应对象，长度不足返回 null。</returns>
        private object ParseSaveConfigResponse(byte[] frameData)
        {
            if (frameData.Length < 5) return null;

            var data = new CommandResponseData
            {
                CommandType = "保存配置",
                Success = false,
                ResponseCode = 0
            };

            if (frameData[2] == 0x50)
            {
                if (frameData[3] == 0xB9 && frameData[4] == 0x00)
                {
                    data.Success = true;
                    data.Message = "保存成功";
                }
                else if (frameData[3] == 0xA9 && frameData[4] == 0x01)
                {
                    data.Success = false;
                    data.Message = "保存失败";
                }
            }

            return data;
        }

        /// <summary>
        /// 解析未单独建模的通用响应帧。
        /// </summary>
        /// <param name="frameData">原始帧数据。</param>
        /// <returns>通用命令响应对象。</returns>
        private object ParseGenericResponse(byte[] frameData)
        {
            var data = new CommandResponseData
            {
                CommandType = "通用响应",
                Success = true,
                RawData = frameData
            };

            return data;
        }

        /// <summary>
        /// 根据命令类型构建 5150 协议发送帧，并自动附加 CRC16。
        /// </summary>
        /// <param name="commandType">命令类型。</param>
        /// <param name="parameters">命令参数（可选）。</param>
        /// <returns>64 字节命令帧；不支持的命令返回 null。</returns>
        public byte[] BuildCommand(ProtocolCommandType commandType, Dictionary<string, object> parameters = null)
        {
            byte[] frame = new byte[64];

            switch (commandType)
            {
                case ProtocolCommandType.SwitchFrame:
                    frame[0] = 0xBD;
                    frame[1] = 0x64;
                    frame[2] = 0x2E;

                    if (parameters != null && parameters.ContainsKey("DID"))
                    {
                        ushort did = Convert.ToUInt16(parameters["DID"]);
                        frame[2] = (byte)(did & 0xFF);
                        frame[3] = (byte)((did >> 8) & 0xFF);
                    }
                    else
                    {
                        frame[2] = 0x06;
                        frame[3] = 0x02;
                    }

                    frame[4] = 0x01;

                    if (parameters != null && parameters.ContainsKey("FrameType"))
                    {
                        string frameType = parameters["FrameType"].ToString();
                        frame[5] = frameType == "CF" ? (byte)0xCF : (byte)0x8B;
                    }
                    else
                    {
                        frame[5] = 0xCF;
                    }

                    AddCRC16(frame);
                    return frame;

                case ProtocolCommandType.SaveConfig:
                    frame[0] = 0xBD;
                    frame[1] = 0x64;
                    frame[2] = 0xEA;
                    frame[3] = 0x50;
                    frame[4] = 0xA9;

                    AddCRC16(frame);
                    return frame;

                case ProtocolCommandType.ReadSN:
                case ProtocolCommandType.ReadSNBroadcast:
                    frame[0] = 0xBD;
                    frame[1] = 0x64;
                    frame[2] = 0x22;
                    frame[2] = 0x07;
                    frame[3] = 0x07;

                    AddCRC16(frame);
                    return frame;

                case ProtocolCommandType.WriteCalibration:
                    frame[0] = 0xBD;
                    frame[1] = 0x64;
                    frame[2] = 0x2E;

                    if (parameters != null && parameters.ContainsKey("DID"))
                    {
                        ushort did = Convert.ToUInt16(parameters["DID"]);
                        frame[2] = (byte)(did & 0xFF);
                        frame[3] = (byte)((did >> 8) & 0xFF);
                    }
                    else
                    {
                        frame[2] = 0x16;
                        frame[3] = 0x00;
                    }

                    frame[4] = 0x38;

                    if (parameters != null && parameters.ContainsKey("CalibrationData"))
                    {
                        byte[] calData = parameters["CalibrationData"] as byte[];
                        if (calData != null)
                        {
                            int copyLength = Math.Min(calData.Length, 56);
                            Array.Copy(calData, 0, frame, 5, copyLength);
                        }
                    }

                    AddCRC16(frame);
                    return frame;

                case ProtocolCommandType.ReadCalibrationBroadcast:
                    frame[0] = 0xBD;
                    frame[1] = 0x64;
                    frame[2] = 0x22;
                    frame[2] = 0x09;
                    frame[3] = 0x02;

                    AddCRC16(frame);
                    return frame;
            }

            return null;
        }

        /// <summary>
        /// 计算并写入协议双段 CRC16（第 47/48 字节与 62/63 字节）。
        /// </summary>
        /// <param name="frame">待写入 CRC 的 64 字节帧。</param>
        private void AddCRC16(byte[] frame)
        {
            if (frame.Length < 64) return;

            ushort crc1 = CalculateCRC16(frame, 0, 47);
            frame[47] = (byte)(crc1 & 0xFF);
            frame[48] = (byte)((crc1 >> 8) & 0xFF);

            ushort crc2 = CalculateCRC16(frame, 0, 62);
            frame[62] = (byte)(crc2 & 0xFF);
            frame[63] = (byte)((crc2 >> 8) & 0xFF);
        }

        /// <summary>
        /// 使用 0xA001 多项式计算 CRC16（Modbus 风格）。
        /// </summary>
        /// <param name="data">输入数据。</param>
        /// <param name="offset">起始偏移。</param>
        /// <param name="length">参与计算的长度。</param>
        /// <returns>CRC16 结果。</returns>
        private ushort CalculateCRC16(byte[] data, int offset, int length)
        {
            ushort crc = 0xFFFF;

            for (int i = offset; i < offset + length && i < data.Length; i++)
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

        /// <summary>
        /// 返回协议支持的帧头定义列表（副本）。
        /// </summary>
        /// <returns>帧头定义集合。</returns>
        public List<ProtocolFrameHeader> GetFrameHeaders()
        {
            return new List<ProtocolFrameHeader>(FrameHeaders);
        }
    }

    /// <summary>
    /// 命令响应数据模型。
    /// </summary>
    public class CommandResponseData
    {
        public string CommandType { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ResponseCode { get; set; }
        public byte[] RawData { get; set; }
    }
}
