namespace FastReport
{
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class GraphicCache : IDisposable
    {
        private Hashtable SaogVvhE9BD;
        private Hashtable XmcgVN9Q8Lt;
        private Hashtable F6TgVL0ijmi;
        private Hashtable JTdgVTBmwUc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GraphicCache();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public SolidBrush GetBrush(Color color);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Font GetFont(string name, float size, FontStyle style);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Pen GetPen(Color color, float width, DashStyle style);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Pen GetPen(Color color, float width, DashStyle style, LineJoin lineJoin);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public StringFormat GetStringFormat(StringAlignment align, StringAlignment lineAlign, StringTrimming trimming, StringFormatFlags flags, float firstTab, float tabWidth);
    }
}

