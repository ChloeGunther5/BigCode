namespace FastReport
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class ColumnHeaderBand : BandBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ColumnHeaderBand()
        {
            base.BdO2po0tBAk(false);
        }

        [Browsable(false)]
        public bool StartNewPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.StartNewPage;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.StartNewPage = value;
        }

        [Browsable(false)]
        public bool PrintOnBottom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.PrintOnBottom;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.PrintOnBottom = value;
        }
    }
}

