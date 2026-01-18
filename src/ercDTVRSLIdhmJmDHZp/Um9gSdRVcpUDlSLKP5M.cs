namespace ercDTVRSLIdhmJmDHZp
{
    using A8Vv036RDpuGGpRGJEH;
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Matrix;
    using FastReport.Utils;
    using fQxjSIWUMjA4tEx2YHw;
    using System;
    using System.Runtime.CompilerServices;

    internal class Um9gSdRVcpUDlSLKP5M : uNTvJS62tMk1I7lRRCs
    {
        private ButtonItem mwwI08vNlbp;
        private ButtonItem ljyI05ET8jL;
        private ButtonItem KsTI0n5LsOL;
        private ButtonItem e4mI0XIePr8;
        private ButtonItem jGLI0MbbaX9;
        private ButtonItem OSJI0iqvpy9;
        private ButtonItem DToI0SvNBUa;
        private ButtonItem L3qI07djhGv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Um9gSdRVcpUDlSLKP5M(MatrixObject  , vXjD3vWMEpN7nf6G2qJ  , MatrixDescriptor  ) : base( ,  ,  )
        {
            MyRes res = new MyRes("ComponentMenu,MatrixCell");
            this.mwwI08vNlbp = base.Of728OLOuQA(null, Res.Get("Forms,DataBandEditor,Sort"), null);
            this.ljyI05ET8jL = base.Of728OLOuQA(null, Res.Get("Forms,GroupBandEditor,Ascending"), new EventHandler(this.aTFI0p1lOsu));
            this.ljyI05ET8jL.set_AutoCheckOnClick(true);
            this.ljyI05ET8jL.set_Tag(SortOrder.Ascending);
            this.KsTI0n5LsOL = base.Of728OLOuQA(null, Res.Get("Forms,GroupBandEditor,Descending"), new EventHandler(this.aTFI0p1lOsu));
            this.KsTI0n5LsOL.set_AutoCheckOnClick(true);
            this.KsTI0n5LsOL.set_Tag(SortOrder.Descending);
            this.e4mI0XIePr8 = base.Of728OLOuQA(null, Res.Get("Forms,GroupBandEditor,NoSort"), new EventHandler(this.aTFI0p1lOsu));
            this.e4mI0XIePr8.set_AutoCheckOnClick(true);
            this.e4mI0XIePr8.set_Tag(SortOrder.None);
            this.jGLI0MbbaX9 = base.Of728OLOuQA(null, res.Get("Totals"), new EventHandler(this.PDjI0Y6pfW3));
            this.jGLI0MbbaX9.set_AutoCheckOnClick(true);
            this.OSJI0iqvpy9 = base.Of728OLOuQA(null, Res.Get("ComponentMenu,Band,StartNewPage"), new EventHandler(this.ULMI0AFYmNP));
            this.OSJI0iqvpy9.set_AutoCheckOnClick(true);
            this.DToI0SvNBUa = base.Of728OLOuQA(null, res.Get("SuppressTotals"), new EventHandler(this.ov4I0lJCqfu));
            this.DToI0SvNBUa.set_AutoCheckOnClick(true);
            this.L3qI07djhGv = base.Of728OLOuQA(null, res.Get("TotalsFirst"), new EventHandler(this.OLGI0kXKd6W));
            this.L3qI07djhGv.set_AutoCheckOnClick(true);
            BaseItem[] itemArray = new BaseItem[] { this.ljyI05ET8jL, this.KsTI0n5LsOL, this.e4mI0XIePr8 };
            this.mwwI08vNlbp.get_SubItems().AddRange(itemArray);
            int index = base.jA528NtORh5().IndexOf(base.fBK2nAWy3Hr);
            base.jA528NtORh5().Insert(index, this.mwwI08vNlbp);
            base.jA528NtORh5().Insert(index + 1, this.jGLI0MbbaX9);
            base.jA528NtORh5().Insert(index + 2, this.OSJI0iqvpy9);
            base.jA528NtORh5().Insert(index + 3, this.DToI0SvNBUa);
            base.jA528NtORh5().Insert(index + 4, this.L3qI07djhGv);
            SortOrder sort = (base.lCb25zdgWAN() as MatrixHeaderDescriptor).Sort;
            this.ljyI05ET8jL.set_Checked(sort == SortOrder.Ascending);
            this.KsTI0n5LsOL.set_Checked(sort == SortOrder.Descending);
            this.e4mI0XIePr8.set_Checked(sort == SortOrder.None);
            this.jGLI0MbbaX9.set_Checked((base.lCb25zdgWAN() as MatrixHeaderDescriptor).Totals);
            this.jGLI0MbbaX9.set_Enabled(! .IsAncestor);
            this.OSJI0iqvpy9.set_Checked((base.lCb25zdgWAN() as MatrixHeaderDescriptor).PageBreak);
            this.DToI0SvNBUa.set_Checked((base.lCb25zdgWAN() as MatrixHeaderDescriptor).SuppressTotals);
            this.L3qI07djhGv.set_Checked((base.lCb25zdgWAN() as MatrixHeaderDescriptor).TotalsFirst);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aTFI0p1lOsu(object  , EventArgs  )
        {
            (base.lCb25zdgWAN() as MatrixHeaderDescriptor).Sort = (SortOrder) (  as ButtonItem).get_Tag();
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OLGI0kXKd6W(object  , EventArgs  )
        {
            (base.lCb25zdgWAN() as MatrixHeaderDescriptor).TotalsFirst = this.L3qI07djhGv.get_Checked();
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ov4I0lJCqfu(object  , EventArgs  )
        {
            (base.lCb25zdgWAN() as MatrixHeaderDescriptor).SuppressTotals = this.DToI0SvNBUa.get_Checked();
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PDjI0Y6pfW3(object  , EventArgs  )
        {
            (base.lCb25zdgWAN() as MatrixHeaderDescriptor).Totals = this.jGLI0MbbaX9.get_Checked();
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ULMI0AFYmNP(object  , EventArgs  )
        {
            (base.lCb25zdgWAN() as MatrixHeaderDescriptor).PageBreak = this.OSJI0iqvpy9.get_Checked();
            this.Change();
        }
    }
}

