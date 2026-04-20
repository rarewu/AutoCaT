using System;

namespace AutoCaT.DataFlow
{
    /// <summary>
    /// 实时 UI 缓存键：避免 UpdateUiCache 热路径上按帧分配字符串键。
    /// </summary>
    public readonly struct UiRealtimeCacheKey : IEquatable<UiRealtimeCacheKey>
    {
        public readonly byte DeviceIndex;
        public readonly byte ChannelIndex;
        public readonly uint CanId;

        public UiRealtimeCacheKey(byte deviceIndex, byte channelIndex, uint canId)
        {
            DeviceIndex = deviceIndex;
            ChannelIndex = channelIndex;
            CanId = canId;
        }

        public bool Equals(UiRealtimeCacheKey other)
        {
            return DeviceIndex == other.DeviceIndex
                   && ChannelIndex == other.ChannelIndex
                   && CanId == other.CanId;
        }

        public override bool Equals(object obj)
        {
            return obj is UiRealtimeCacheKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = DeviceIndex;
                hash = (hash * 397) ^ ChannelIndex;
                hash = (hash * 397) ^ (int)CanId;
                return hash;
            }
        }
    }

    /// <summary>
    /// 状态 UI 缓存键，对应原字符串格式 D{d}C{c}M{m}I{i}。
    /// </summary>
    public readonly struct UiStatusCacheKey : IEquatable<UiStatusCacheKey>
    {
        public readonly byte DeviceIndex;
        public readonly byte ChannelIndex;
        public readonly byte McuNumber;
        public readonly byte ImuIndex;

        public UiStatusCacheKey(byte deviceIndex, byte channelIndex, byte mcuNumber, byte imuIndex)
        {
            DeviceIndex = deviceIndex;
            ChannelIndex = channelIndex;
            McuNumber = mcuNumber;
            ImuIndex = imuIndex;
        }

        public bool Equals(UiStatusCacheKey other)
        {
            return DeviceIndex == other.DeviceIndex
                   && ChannelIndex == other.ChannelIndex
                   && McuNumber == other.McuNumber
                   && ImuIndex == other.ImuIndex;
        }

        public override bool Equals(object obj)
        {
            return obj is UiStatusCacheKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = DeviceIndex;
                hash = (hash * 397) ^ ChannelIndex;
                hash = (hash * 397) ^ McuNumber;
                hash = (hash * 397) ^ ImuIndex;
                return hash;
            }
        }
    }
}
