namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class OpenSaveDialogEventArgs
    {
        private string swi82KMt8v;
        private bool a8N8InVlAX;
        private object aI58gFCQAG;
        private FastReport.Design.Designer SdB8VCJRPc;
        private bool CJe8owag2g;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal OpenSaveDialogEventArgs(FastReport.Design.Designer designer)
        {
            this.SdB8VCJRPc = designer;
            this.swi82KMt8v = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void E7akzuA5sE(bool value)
        {
            this.CJe8owag2g = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool nvvkJ1GORY() => 
            this.CJe8owag2g;

        public string FileName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.swi82KMt8v;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.swi82KMt8v = value;
        }

        public bool Cancel
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a8N8InVlAX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.a8N8InVlAX = value;
        }

        public object Data
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aI58gFCQAG;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aI58gFCQAG = value;
        }

        public FastReport.Design.Designer Designer =>
            this.SdB8VCJRPc;
    }
}

