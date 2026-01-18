namespace A8Vv036RDpuGGpRGJEH
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Matrix;
    using FastReport.Table;
    using FastReport.Utils;
    using fQxjSIWUMjA4tEx2YHw;
    using hZKjbK601L6aYC7SOP1;
    using Rd2JGo6HfZ12LJcaxdF;
    using rkuhiI0EPKMCFW416FR;
    using S8o6Unx5fnSkGSAba4w;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class uNTvJS62tMk1I7lRRCs : BXVKn86dbkuXWQQ51oV
    {
        private MatrixObject lIZ2nI5kB8a;
        private vXjD3vWMEpN7nf6G2qJ COB2ngRKVQM;
        private MatrixDescriptor z3E2nVdqpAn;
        public ButtonItem BFy2no9mUbi;
        public ButtonItem AWH2np0QIb2;
        public ButtonItem mWs2nYkpsnD;
        public ButtonItem fBK2nAWy3Hr;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uNTvJS62tMk1I7lRRCs(MatrixObject  , vXjD3vWMEpN7nf6G2qJ  , MatrixDescriptor  ) : base( .Report.Designer)
        {
            this.lIZ2nI5kB8a =  ;
            this.COB2ngRKVQM =  ;
            this.z3E2nVdqpAn =  ;
            this.BFy2no9mUbi = base.Of728OLOuQA(null, Res.Get("ComponentMenu,Component,Edit"), new EventHandler(this.lc8256vhUqU));
            this.AWH2np0QIb2 = base.Of728OLOuQA(Res.GetImage(0xa8), Res.Get("ComponentMenu,TextObject,Format"), new EventHandler(this.uaM25BuH5Ge));
            this.mWs2nYkpsnD = base.Of728OLOuQA(Res.GetImage(0xa7), Res.Get("ComponentMenu,ReportComponent,Hyperlink"), new EventHandler(this.flA25y9AU57));
            this.fBK2nAWy3Hr = base.Of728OLOuQA(Res.GetImage(0x33), Res.Get("Designer,Menu,Edit,Delete"), new EventHandler(this.JgB25u1QlCt));
            this.fBK2nAWy3Hr.set_BeginGroup(true);
            BaseItem[] itemArray = new BaseItem[] { this.BFy2no9mUbi, this.AWH2np0QIb2, this.mWs2nYkpsnD, this.fBK2nAWy3Hr };
            base.jA528NtORh5().AddRange(itemArray);
            bool flag = base.Designer.SelectedObjects.Count == 1;
            this.BFy2no9mUbi.set_Enabled(flag);
            this.fBK2nAWy3Hr.set_Enabled((flag && (  != null)) && ! .IsAncestor);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Change()
        {
            this.Matrix.BuildTemplate();
            base.Designer.SetModified(this.Matrix, "Change");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void flA25y9AU57(object  , EventArgs  )
        {
            using (eBQQGC0ZG0kPvFkl40W fklw = new eBQQGC0ZG0kPvFkl40W())
            {
                fklw.anU26vAY5Zm(this.Cell);
                if (this.nLu25cZvSOY() == ((vXjD3vWMEpN7nf6G2qJ) 3))
                {
                    fklw.rJW26RcZV2c(true);
                }
                if (fklw.ShowDialog() == DialogResult.OK)
                {
                    SelectedReportComponents components = new SelectedReportComponents(base.Designer);
                    components.GhDwUwGI5N();
                    components.SetHyperlink(fklw.uEh26L9KMbf(), fklw.ModifyAppearance, false);
                    this.Change();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JgB25u1QlCt(object  , EventArgs  )
        {
            if (((this.nLu25cZvSOY() == ((vXjD3vWMEpN7nf6G2qJ) 1)) || (this.nLu25cZvSOY() == ((vXjD3vWMEpN7nf6G2qJ) 2))) && object.ReferenceEquals((this.lCb25zdgWAN() as MatrixHeaderDescriptor).TemplateTotalCell, this.Cell))
            {
                (this.lCb25zdgWAN() as MatrixHeaderDescriptor).Totals = false;
            }
            else
            {
                switch (this.nLu25cZvSOY())
                {
                    case ((vXjD3vWMEpN7nf6G2qJ) 1):
                        this.Matrix.Data.Columns.Remove(this.lCb25zdgWAN() as MatrixHeaderDescriptor);
                        break;

                    case ((vXjD3vWMEpN7nf6G2qJ) 2):
                        this.Matrix.Data.Rows.Remove(this.lCb25zdgWAN() as MatrixHeaderDescriptor);
                        break;

                    case ((vXjD3vWMEpN7nf6G2qJ) 3):
                        this.Matrix.Data.Cells.Remove(this.lCb25zdgWAN() as MatrixCellDescriptor);
                        break;

                    default:
                        break;
                }
            }
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lc8256vhUqU(object  , EventArgs  )
        {
            this.Matrix.HandleCellDoubleClick(this.Cell);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixDescriptor lCb25zdgWAN() => 
            this.z3E2nVdqpAn;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public vXjD3vWMEpN7nf6G2qJ nLu25cZvSOY() => 
            this.COB2ngRKVQM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uaM25BuH5Ge(object  , EventArgs  )
        {
            using (wGEqpPxmAghDutr63FL dutrfl = new wGEqpPxmAghDutr63FL())
            {
                dutrfl.QV7Nr0mmWZ(this.Cell);
                if (dutrfl.ShowDialog() == DialogResult.OK)
                {
                    r5coR66qRaposbevNCQ vncq = new r5coR66qRaposbevNCQ(base.Designer);
                    vncq.Bdi25NliMpH();
                    vncq.RYl25v5IXxj(dutrfl.Formats);
                    this.Change();
                }
            }
        }

        public MatrixObject Matrix =>
            this.lIZ2nI5kB8a;

        public TableCell Cell =>
            base.Designer.SelectedObjects[0] as TableCell;
    }
}

