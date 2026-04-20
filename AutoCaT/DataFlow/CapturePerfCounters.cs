using System;
using System.Threading;

namespace AutoCaT.DataFlow
{
    public class CapturePerfCounters
    {
        private long _enqueuedFrames;
        private long _dequeuedFrames;
        private long _droppedFrames;
        private long _writtenFrames;
        private long _flushCount;
        private long _maxQueueDepth;

        public void IncrementEnqueued()
        {
            Interlocked.Increment(ref _enqueuedFrames);
        }

        public void IncrementDequeued()
        {
            Interlocked.Increment(ref _dequeuedFrames);
        }

        public void IncrementDropped()
        {
            Interlocked.Increment(ref _droppedFrames);
        }

        public void AddWritten(long count)
        {
            Interlocked.Add(ref _writtenFrames, count);
        }

        public void IncrementFlush()
        {
            Interlocked.Increment(ref _flushCount);
        }

        public void UpdateQueueDepth(long depth)
        {
            long current;
            do
            {
                current = Interlocked.Read(ref _maxQueueDepth);
                if (depth <= current)
                {
                    return;
                }
            } while (Interlocked.CompareExchange(ref _maxQueueDepth, depth, current) != current);
        }

        public string Snapshot()
        {
            return $"Enqueue={Interlocked.Read(ref _enqueuedFrames)}, Dequeue={Interlocked.Read(ref _dequeuedFrames)}, Drop={Interlocked.Read(ref _droppedFrames)}, Written={Interlocked.Read(ref _writtenFrames)}, Flush={Interlocked.Read(ref _flushCount)}, MaxQueueDepth={Interlocked.Read(ref _maxQueueDepth)}";
        }

        public void Reset()
        {
            Interlocked.Exchange(ref _enqueuedFrames, 0);
            Interlocked.Exchange(ref _dequeuedFrames, 0);
            Interlocked.Exchange(ref _droppedFrames, 0);
            Interlocked.Exchange(ref _writtenFrames, 0);
            Interlocked.Exchange(ref _flushCount, 0);
            Interlocked.Exchange(ref _maxQueueDepth, 0);
        }
    }
}
