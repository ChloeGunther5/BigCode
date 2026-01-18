namespace FUiascFLZM0wwINsfGT
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class FmX074FwpJJqW9DH5IG
    {
        private int O9bI8ko5Ydj;
        private Bitmap tM6I8845eka;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FmX074FwpJJqW9DH5IG()
        {
            this.SnapSize = 8;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void gpcI8Y64ogp(Graphics  , Rectangle  )
        {
            if (( .Width > 0) && (( .Height > 0) && (this.SnapSize > 2)))
            {
                int x = 0;
                if (this.tM6I8845eka.Width !=  .Width)
                {
                    this.tM6I8845eka = new Bitmap( .Width, 1);
                    x = 0;
                    while (x <  .Width)
                    {
                        this.tM6I8845eka.SetPixel(x, 0, Color.Gray);
                        x += this.SnapSize;
                    }
                }
                for (x =  .Top; x <  .Bottom; x += this.SnapSize)
                {
                     .DrawImage(this.tM6I8845eka,  .Left, x);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IZLI8p6xNgt()
        {
            this.tM6I8845eka = new Bitmap(1, 1);
        }

        public int SnapSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.O9bI8ko5Ydj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.O9bI8ko5Ydj = value;
                this.IZLI8p6xNgt();
            }
        }
    }
}

