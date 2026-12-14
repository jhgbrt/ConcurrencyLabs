using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ConcurrencyLabs
{
    // A value that is larger than a machine word (8 bytes on a 64-bit process).
    // Note: on a 32-bit process, a plain 'long' behaves exactly like this struct.
    public struct Pair
    {
        public long A;
        public long B;
        public Pair(long value) { A = value; B = value; }
        public override string ToString() => $"A = {A:X16}, B = {B:X16}";
    }

    public class _02_ReaderWriterTest
    {
        private static Pair s_x;
        private static readonly object s_gate = new();
        private static readonly Pair Zero = new(0L);
        private static readonly Pair Ones = new(-1L);

        [Fact]
        public void __02__Value_WhenWrittenFromOneThread_And_ReadFromAnotherThread_ShouldAlwaysBeTheSame()
        {
            s_x = Zero;

            using var cts = new CancellationTokenSource();

            // CODE UNDER TEST -->

            var taskA = Task.Run(() => ThreadA(cts.Token));
            var taskB = Task.Run(() => ThreadB(cts.Token));

            // <-- CODE UNDER TEST

            // if the test doesn't fail unmodified, try increasing wait time
            Task.WaitAny([taskA, taskB], TimeSpan.FromSeconds(1));

            // stop both threads
            cts.Cancel();
            Task.WhenAll(taskA, taskB).ContinueWith(_ => { }).Wait();

            // the reader thread only ever expects to see Zero or Ones.
            // why does it see a mix of both? how can you fix it?
            if (taskA.IsFaulted)
                throw taskA.Exception!.Flatten().InnerExceptions.First();
            if (taskB.IsFaulted)
                throw taskB.Exception!.Flatten().InnerExceptions.First();
        }

        static void ThreadA(CancellationToken token)
        {
            int i = 0;
            while (!token.IsCancellationRequested)
            {
                lock (s_gate) s_x = (i & 1) == 0 ? Zero : Ones;
                i++;
            }
        }

        static void ThreadB(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                Pair x;
                lock (s_gate) x = s_x;
                if (x.A != x.B)
                {
                    throw new Exception($"!! torn read: {x}");
                }
            }
        }
    }
}
