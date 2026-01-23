namespace FastReport.DevComponents.DotNetBar.Metro.Helpers
{
    using System;
    using System.Runtime.InteropServices;

    internal static class DoubleHelpers
    {
        public static bool AreClose(double value1, double value2);
        public static bool IsNaN(double value);
        public static bool IsZero(double value);

        [StructLayout(LayoutKind.Explicit)]
        private struct NanUnion
        {
            [FieldOffset(0)]
            internal double DoubleValue;
            [FieldOffset(0)]
            internal ulong UintValue;
        }
    }
}

