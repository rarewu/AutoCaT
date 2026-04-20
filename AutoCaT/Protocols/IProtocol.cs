using System;
using System.Collections.Generic;

namespace AutoCaT.Protocols
{
    public interface IProtocol
    {
        string ProtocolName { get; }
        string ProtocolVersion { get; }
        
        bool CanParseFrame(byte[] frameData);
        ProtocolData ParseFrame(byte[] frameData);
        byte[] BuildCommand(ProtocolCommandType commandType, Dictionary<string, object> parameters = null);
        List<ProtocolFrameHeader> GetFrameHeaders();
    }

    public class ProtocolData
    {
        public string ProtocolName { get; set; }
        public DateTime Timestamp { get; set; }
        public byte[] RawData { get; set; }
        public ProtocolDataType DataType { get; set; }
        public object Data { get; set; }
    }

    public enum ProtocolDataType
    {
        Unknown,
        RealTimeData,
        SNData,
        CalibrationData,
        StatusData,
        CommandResponse
    }

    public class RealTimeData
    {
        public string SN { get; set; }
        public string Acupoint { get; set; }
        public double Ax { get; set; }
        public double Ay { get; set; }
        public double Az { get; set; }
        public double Gx { get; set; }
        public double Gy { get; set; }
        public double Gz { get; set; }
        public int DeviceIndex { get; set; }
        public int ChannelIndex { get; set; }
        public int IMUIndex { get; set; }
        
        public uint RawTimestamp { get; set; }
        public byte Sequence { get; set; }
        
        public double Temp0 { get; set; }
        public double Temp1 { get; set; }
        public double Temp2 { get; set; }
        
        public short Temperature { get; set; }
        public byte SelfTest { get; set; }
        public byte Flag { get; set; }
    }

    public class SNData
    {
        public string SN { get; set; }
        public ushort DID { get; set; }
        public bool IsBroadcast { get; set; }
    }

    public class CalibrationData
    {
        public byte DID { get; set; }
        public bool IsBroadcast { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
    }

    public class StatusData
    {
        public string SN { get; set; }
        public string Status { get; set; }
        public string FrameFormat { get; set; }
        public string Acupoint { get; set; }
    }

    public enum ProtocolCommandType
    {
        SwitchFrame,
        SaveConfig,
        ReadSN,
        ReadSNBroadcast,
        WriteCalibration,
        ReadCalibrationBroadcast
    }

    public class ProtocolFrameHeader
    {
        public byte[] Header { get; set; }
        public string Description { get; set; }
        public ProtocolDataType DataType { get; set; }
    }
}
