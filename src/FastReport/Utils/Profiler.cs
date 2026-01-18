namespace FastReport.Utils
{
    using System;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public static class Profiler
    {
        private static long UfbISv2hMMY;
        private static int hCgISNc8afS;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Start()
        {
            UfbISv2hMMY = Process.GetCurrentProcess().PrivateMemorySize64;
            hCgISNc8afS = Environment.TickCount;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Stop()
        {
            MessageBox.Show(string.Concat(new object[] { ((Process.GetCurrentProcess().PrivateMemorySize64 - UfbISv2hMMY) / 0x400L).ToString(), " Kb", '\r', (Environment.TickCount - hCgISNc8afS).ToString(), " ms" }));
        }
    }
}

