namespace FastReport.Export.Html
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Threading;

    public class HTMLPageData
    {
        private string G0IIMJTSucF;
        private string IcQIMz9cBf2;
        private List<Stream> rsnIiZfNsZ9 = new List<Stream>();
        private List<string> hSwIi2Rmj4u = new List<string>();
        private ManualResetEvent inrIiI4dcc6 = new ManualResetEvent(false);
        private int tF2Iig1wf81;
        private float jcGIiVeLFVW;
        private float UCwIiojH6ni;

        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jcGIiVeLFVW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jcGIiVeLFVW = value;
        }

        public float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UCwIiojH6ni;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UCwIiojH6ni = value;
        }

        public string CSSText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G0IIMJTSucF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.G0IIMJTSucF = value;
        }

        public string PageText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IcQIMz9cBf2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IcQIMz9cBf2 = value;
        }

        public List<Stream> Pictures =>
            this.rsnIiZfNsZ9;

        public List<string> Guids =>
            this.hSwIi2Rmj4u;

        public ManualResetEvent PageEvent =>
            this.inrIiI4dcc6;

        public int PageNumber
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tF2Iig1wf81;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tF2Iig1wf81 = value;
        }
    }
}

