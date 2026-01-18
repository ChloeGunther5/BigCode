namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class SelectionPoint
    {
        public float X;
        public float Y;
        public FastReport.Utils.SizingPoint SizingPoint;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SelectionPoint(float x, float y, FastReport.Utils.SizingPoint pt)
        {
            this.X = x;
            this.Y = y;
            this.SizingPoint = pt;
        }
    }
}

