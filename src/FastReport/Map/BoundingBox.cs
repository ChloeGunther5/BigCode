namespace FastReport.Map
{
    using System;
    using System.ComponentModel;
    using System.IO;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class BoundingBox
    {
        private double Bccg2tO8LrB;
        private double l7Og2Rc2BAj;
        private double gSkg2C4mFDX;
        private double aq7g2jeZKtJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(BoundingBox src);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string kDcg2NUKjgn();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void kYTg2LZFhFg(string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void LgFg2Td5VJ7(Stream  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private string LRcg2O5NC76(double  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void UnBg2syvHDY(Stream  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private double zg9g2vMoUoQ(string  );

        public double MinX { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public double MinY { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public double MaxX { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public double MaxY { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

