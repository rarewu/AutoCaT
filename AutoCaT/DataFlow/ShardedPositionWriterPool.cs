using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace AutoCaT.DataFlow
{
    public class ShardedPositionWriterPool : IDisposable
    {
        private readonly SaveController _saveController;
        private readonly int _shardCount;
        private readonly int _lineThreshold;
        private readonly TimeSpan _flushInterval;
        private readonly CapturePerfCounters _perfCounters;

        private BlockingCollection<RawFrameData>[] _shardQueues;
        private Thread[] _workers;
        private volatile bool _running;

        private readonly Dictionary<int, Dictionary<string, PositionBufferedWriter>> _bufferMaps;
        private readonly Dictionary<int, Dictionary<string, TxtDataFileWriter>> _writerMaps;

        public ShardedPositionWriterPool(
            SaveController saveController,
            CapturePerfCounters perfCounters,
            int shardCount = 4,
            int lineThreshold = 100,
            int flushSeconds = 5)
        {
            _saveController = saveController;
            _perfCounters = perfCounters;
            _shardCount = Math.Max(1, shardCount);
            _lineThreshold = Math.Max(10, lineThreshold);
            _flushInterval = TimeSpan.FromSeconds(Math.Max(1, flushSeconds));

            _bufferMaps = new Dictionary<int, Dictionary<string, PositionBufferedWriter>>();
            _writerMaps = new Dictionary<int, Dictionary<string, TxtDataFileWriter>>();
            for (int i = 0; i < _shardCount; i++)
            {
                _bufferMaps[i] = new Dictionary<string, PositionBufferedWriter>();
                _writerMaps[i] = new Dictionary<string, TxtDataFileWriter>();
            }
        }

        public void Start()
        {
            StopAndFlush();

            _running = true;
            _shardQueues = new BlockingCollection<RawFrameData>[_shardCount];
            _workers = new Thread[_shardCount];

            for (int i = 0; i < _shardCount; i++)
            {
                _shardQueues[i] = new BlockingCollection<RawFrameData>(new ConcurrentQueue<RawFrameData>(), 10000);
                int shardIndex = i;
                _workers[i] = new Thread(() => WorkerProc(shardIndex))
                {
                    IsBackground = true,
                    Name = $"PositionWriterShard-{shardIndex}"
                };
                _workers[i].Start();
            }
        }

        public bool TryEnqueue(RawFrameData frame)
        {
            if (!_running || _shardQueues == null)
            {
                return false;
            }

            int shard = ResolveShard(frame);
            bool queued = _shardQueues[shard].TryAdd(frame);
            if (queued)
            {
                _perfCounters.IncrementEnqueued();
                _perfCounters.UpdateQueueDepth(_shardQueues[shard].Count);
            }
            else
            {
                _perfCounters.IncrementDropped();
            }

            return queued;
        }

        public void StopAndFlush()
        {
            _running = false;
            if (_shardQueues != null)
            {
                foreach (var queue in _shardQueues)
                {
                    queue?.CompleteAdding();
                }
            }

            if (_workers != null)
            {
                foreach (var worker in _workers)
                {
                    try
                    {
                        worker?.Join(3000);
                    }
                    catch
                    {
                    }
                }
            }

            FlushAll();
            DisposeAllWriters();
            _shardQueues = null;
            _workers = null;
        }

        private void WorkerProc(int shardIndex)
        {
            var queue = _shardQueues[shardIndex];
            while (_running || (queue != null && !queue.IsCompleted))
            {
                try
                {
                    if (queue != null && queue.TryTake(out var frame, 100))
                    {
                        _perfCounters.IncrementDequeued();
                        HandleFrame(shardIndex, frame);
                    }

                    FlushDue(shardIndex);
                }
                catch
                {
                }
            }

            FlushShard(shardIndex);
        }

        private void HandleFrame(int shardIndex, RawFrameData frame)
        {
            if (!IsTargetFrame(frame.RawData))
            {
                return;
            }

            var positionKey = PositionFrameKey.FromRaw(frame.DeviceIndex, frame.ChannelIndex, frame.CanId).ToStorageKey();
            var shardBuffers = _bufferMaps[shardIndex];
            if (!shardBuffers.TryGetValue(positionKey, out var buffer))
            {
                buffer = new PositionBufferedWriter();
                shardBuffers[positionKey] = buffer;
            }

            buffer.Append(frame);
            if (buffer.ShouldFlush(DateTime.UtcNow, _lineThreshold, _flushInterval))
            {
                FlushBuffer(shardIndex, positionKey, buffer);
            }
        }

        private void FlushDue(int shardIndex)
        {
            var now = DateTime.UtcNow;
            var shardBuffers = _bufferMaps[shardIndex];
            foreach (var kv in shardBuffers.ToList())
            {
                if (kv.Value.Count > 0 && kv.Value.ShouldFlush(now, _lineThreshold, _flushInterval))
                {
                    FlushBuffer(shardIndex, kv.Key, kv.Value);
                }
            }
        }

        private void FlushBuffer(int shardIndex, string positionKey, PositionBufferedWriter buffer)
        {
            var lines = buffer.Drain();
            if (lines.Count == 0)
            {
                return;
            }

            string path = _saveController.GetTxtDataFilePath(positionKey);
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var shardWriters = _writerMaps[shardIndex];
            if (!shardWriters.TryGetValue(positionKey, out var writer))
            {
                writer = new TxtDataFileWriter(path);
                shardWriters[positionKey] = writer;
            }

            writer.WriteLines(lines);
            _perfCounters.AddWritten(lines.Count);
            _perfCounters.IncrementFlush();
        }

        private void FlushShard(int shardIndex)
        {
            var shardBuffers = _bufferMaps[shardIndex];
            foreach (var kv in shardBuffers.ToList())
            {
                if (kv.Value.Count > 0)
                {
                    FlushBuffer(shardIndex, kv.Key, kv.Value);
                }
            }

            foreach (var writer in _writerMaps[shardIndex].Values)
            {
                try
                {
                    writer.Flush();
                }
                catch
                {
                }
            }
        }

        private void FlushAll()
        {
            for (int i = 0; i < _shardCount; i++)
            {
                FlushShard(i);
            }
        }

        private void DisposeAllWriters()
        {
            for (int i = 0; i < _shardCount; i++)
            {
                foreach (var writer in _writerMaps[i].Values)
                {
                    try
                    {
                        writer.Dispose();
                    }
                    catch
                    {
                    }
                }
                _writerMaps[i].Clear();
                _bufferMaps[i].Clear();
            }
        }

        private int ResolveShard(RawFrameData frame)
        {
            string storageKey = PositionFrameKey.FromRaw(frame.DeviceIndex, frame.ChannelIndex, frame.CanId).ToStorageKey();
            int hash = storageKey.GetHashCode();
            if (hash == int.MinValue)
            {
                hash = 0;
            }
            return Math.Abs(hash) % _shardCount;
        }

        private static bool IsTargetFrame(byte[] rawData)
        {
            if (rawData == null || rawData.Length != 64)
            {
                return false;
            }

            if (rawData[0] != 0xBD)
            {
                return false;
            }

            // 兼容用户描述中的 BD DB 与当前协议常见 BD 64
            return rawData[1] == 0xDB || rawData[1] == 0x64;
        }

        public void Dispose()
        {
            StopAndFlush();
        }
    }
}
