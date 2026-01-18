namespace FastReport.Utils
{
    using FastReport;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class FRPaintEventArgs
    {
        private System.Drawing.Graphics w9jI7WP6xu3;
        private float VVdI7eDbdnV;
        private float zTkI7bNGB7f;
        private GraphicCache iqBI7w9WO5f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FRPaintEventArgs(System.Drawing.Graphics g, float scaleX, float scaleY, GraphicCache cache)
        {
            this.w9jI7WP6xu3 = g;
            this.VVdI7eDbdnV = scaleX;
            this.zTkI7bNGB7f = scaleY;
            this.iqBI7w9WO5f = cache;
        }

        public System.Drawing.Graphics Graphics =>
            this.w9jI7WP6xu3;

        public float ScaleX =>
            this.VVdI7eDbdnV;

        public float ScaleY =>
            this.zTkI7bNGB7f;

        public GraphicCache Cache =>
            this.iqBI7w9WO5f;
    }
}

