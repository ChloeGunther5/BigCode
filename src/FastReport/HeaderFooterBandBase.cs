namespace FastReport
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using zBgKAC6TLr8LigVhrn0;

    public class HeaderFooterBandBase : BandBase
    {
        private bool fTD2asP47Cr;
        private bool oTM2at1Angc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            HeaderFooterBandBase base2 = source as HeaderFooterBandBase;
            this.KeepWithData = base2.KeepWithData;
            this.RepeatOnEveryPage = base2.RepeatOnEveryPage;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new vFnH5a6yt1L1WBmuy6d(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            HeaderFooterBandBase diffObject = writer.DiffObject as HeaderFooterBandBase;
            base.Serialize(writer);
            if (this.KeepWithData != diffObject.KeepWithData)
            {
                writer.WriteBool("KeepWithData", this.KeepWithData);
            }
            if (this.RepeatOnEveryPage != diffObject.RepeatOnEveryPage)
            {
                writer.WriteBool("RepeatOnEveryPage", this.RepeatOnEveryPage);
            }
        }

        [DefaultValue(false), Category("Behavior")]
        public bool KeepWithData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fTD2asP47Cr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fTD2asP47Cr = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool RepeatOnEveryPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oTM2at1Angc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.oTM2at1Angc = value;
        }
    }
}

