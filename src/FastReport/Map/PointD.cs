namespace FastReport.Map
{
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    public struct PointD
    {
        private double jEJIBjHrA6V;
        private double uhAIBEXgJ1E;
        public double X
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jEJIBjHrA6V;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jEJIBjHrA6V = value;
        }
        public double Y
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uhAIBEXgJ1E;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uhAIBEXgJ1E = value;
        }
        [MethodImpl(MethodImplOptions.NoInlining)]
        public PointD(double x, double y)
        {
            this.jEJIBjHrA6V = x;
            this.uhAIBEXgJ1E = y;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void yNhIBRyKZ7E(Stream  )
        {
            byte[] buffer = new byte[8];
             .Read(buffer, 0, buffer.Length);
            this.X = BitConverter.ToDouble(buffer, 0);
             .Read(buffer, 0, buffer.Length);
            this.Y = BitConverter.ToDouble(buffer, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void owQIBCRRwhc(Stream  )
        {
            byte[] bytes = BitConverter.GetBytes(this.X);
             .Write(bytes, 0, bytes.Length);
            bytes = BitConverter.GetBytes(this.Y);
             .Write(bytes, 0, bytes.Length);
        }
    }
}

