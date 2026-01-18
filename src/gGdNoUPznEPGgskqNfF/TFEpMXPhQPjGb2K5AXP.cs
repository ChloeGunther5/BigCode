namespace gGdNoUPznEPGgskqNfF
{
    using CKIeCBFuLJi9DniutsX;
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class TFEpMXPhQPjGb2K5AXP : Control
    {
        private cyUdhBAxh2XHCWoMFxm TAl29YbCclx;
        private k90lmsFeeEX6VpLmpu7 aRX29ADRYJH;
        private int Tqv29lEJiPb;
        public Button Pda29kIAYxr;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TFEpMXPhQPjGb2K5AXP(k90lmsFeeEX6VpLmpu7  )
        {
            this.aRX29ADRYJH =  ;
            this.TAl29YbCclx = new cyUdhBAxh2XHCWoMFxm();
            this.Pda29kIAYxr = new Button();
            this.Pda29kIAYxr.Height = 0x18;
            this.Pda29kIAYxr.Dock = DockStyle.Top;
            this.Pda29kIAYxr.FlatStyle = FlatStyle.Flat;
            this.Pda29kIAYxr.FlatAppearance.BorderColor = SystemColors.ButtonFace;
            this.Pda29kIAYxr.FlatAppearance.BorderSize = 0;
            this.Pda29kIAYxr.Font = FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q();
            this.Pda29kIAYxr.TextAlign = ContentAlignment.MiddleLeft;
            this.Pda29kIAYxr.Cursor = Cursors.Hand;
            this.Pda29kIAYxr.Click += new EventHandler(this.z9U2UBOYMAu);
            base.Controls.Add(this.Pda29kIAYxr);
            this.po729IXsKLC();
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.DoubleBuffer, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IQl2UyQHyem(BandBase  , cyUdhBAxh2XHCWoMFxm  )
        {
            if (  != null)
            {
                 .lAQ295pQBFf().n7Y29nYVeGg( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool ixj292audBR(Point  , Rectangle  ) => 
            ( .X >=  .Left) && (( .X <=  .Right) && (( .Y >=  .Top) && ( .Y <=  .Bottom)));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Jy12UrDcNFo(GroupHeaderBand  , cyUdhBAxh2XHCWoMFxm  )
        {
            if (  != null)
            {
                cyUdhBAxh2XHCWoMFxm fxm =  .lAQ295pQBFf();
                fxm.n7Y29nYVeGg( .Header);
                fxm.n7Y29nYVeGg( );
                this.Jy12UrDcNFo( .NestedGroup, fxm);
                this.u7n2UuBJ1Qw( .Data, fxm);
                fxm.n7Y29nYVeGg( .GroupFooter);
                fxm.n7Y29nYVeGg( .Footer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kjg2UcVFkj3(BandBase  , cyUdhBAxh2XHCWoMFxm  )
        {
            if (  is DataBand)
            {
                this.u7n2UuBJ1Qw(  as DataBand,  );
            }
            else if (  is GroupHeaderBand)
            {
                this.Jy12UrDcNFo(  as GroupHeaderBand,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDoubleClick(EventArgs  )
        {
            base.OnDoubleClick( );
            if ((this.Designer.SelectedObjects.Count == 1) && (this.Designer.SelectedObjects[0] is BandBase))
            {
                BandBase base2 = this.Designer.SelectedObjects[0] as BandBase;
                if (!base2.HasRestriction(Restrictions.DontEdit))
                {
                    base2.HandleDoubleClick();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDown(MouseEventArgs  )
        {
            base.OnMouseDown( );
            if (!this.aRX29ADRYJH.JEw2oejS3TK())
            {
                List<cyUdhBAxh2XHCWoMFxm> list = new List<cyUdhBAxh2XHCWoMFxm>();
                this.XaE2Uz4c241(list, this.TAl29YbCclx);
                float num = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                int num2 = 0x18 + this.Offset;
                foreach (cyUdhBAxh2XHCWoMFxm fxm in list)
                {
                    foreach (BandBase base2 in fxm.SZD294FyhQT)
                    {
                        if (this.ixj292audBR( .Location, new Rectangle((int) fxm.F7n29iLl5jt, ((int) (base2.Top * num)) + num2, base.Width - ((int) fxm.F7n29iLl5jt), (int) (base2.Height * num))))
                        {
                            this.Designer.SelectedObjects.Clear();
                            this.Designer.SelectedObjects.Add(base2);
                            this.Designer.SelectionChanged(null);
                            break;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs  )
        {
            base.OnMouseUp( );
            if (!this.aRX29ADRYJH.JEw2oejS3TK() && (( .Button == MouseButtons.Right) && ((this.Designer.SelectedObjects.Count > 0) && (this.Designer.SelectedObjects[0] is BandBase))))
            {
                ContextMenuBar contextMenu = this.Designer.SelectedObjects[0].GetContextMenu();
                if (contextMenu != null)
                {
                    (contextMenu.get_Items().get_Item(0) as PopupItem).PopupMenu(base.PointToScreen( .Location));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            if (!this.aRX29ADRYJH.JEw2oejS3TK())
            {
                this.TAl29YbCclx.wTb29MXPxyU();
                this.rDA2UJ93B8c();
                this.sRk29ZJLX6t( .Graphics);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void po729IXsKLC()
        {
            this.Pda29kIAYxr.Text = Res.Get("Designer,Workspace,Report,ConfigureBands");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rDA2UJ93B8c()
        {
            if (this.Page != null)
            {
                if (this.Page.TitleBeforeHeader)
                {
                    this.IQl2UyQHyem(this.Page.ReportTitle, this.TAl29YbCclx);
                    this.IQl2UyQHyem(this.Page.PageHeader, this.TAl29YbCclx);
                }
                else
                {
                    this.IQl2UyQHyem(this.Page.PageHeader, this.TAl29YbCclx);
                    this.IQl2UyQHyem(this.Page.ReportTitle, this.TAl29YbCclx);
                }
                this.IQl2UyQHyem(this.Page.ColumnHeader, this.TAl29YbCclx);
                foreach (BandBase base2 in this.Page.Bands)
                {
                    this.kjg2UcVFkj3(base2, this.TAl29YbCclx);
                }
                this.IQl2UyQHyem(this.Page.ColumnFooter, this.TAl29YbCclx);
                this.IQl2UyQHyem(this.Page.ReportSummary, this.TAl29YbCclx);
                this.IQl2UyQHyem(this.Page.PageFooter, this.TAl29YbCclx);
                this.IQl2UyQHyem(this.Page.Overlay, this.TAl29YbCclx);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sRk29ZJLX6t(Graphics  )
        {
            List<cyUdhBAxh2XHCWoMFxm> list = new List<cyUdhBAxh2XHCWoMFxm>();
            this.XaE2Uz4c241(list, this.TAl29YbCclx);
            foreach (cyUdhBAxh2XHCWoMFxm fxm in list)
            {
                int num = (0x18 + this.Offset) - 2;
                RectangleF ef = new RectangleF(fxm.F7n29iLl5jt, fxm.kr429Sx1OyT + num, (base.Width - fxm.F7n29iLl5jt) - 1f, fxm.woU297CoN1D);
                BandBase base2 = null;
                foreach (BandBase base3 in fxm.SZD294FyhQT)
                {
                    base2 = base3;
                    if ((base3 is GroupHeaderBand) || (base3 is DataBand))
                    {
                        break;
                    }
                }
                base2.kZs2oBhBTVW( , ef, false);
                 .DrawRectangle(SystemPens.ControlDark, fxm.F7n29iLl5jt, fxm.kr429Sx1OyT + num, (base.Width - fxm.F7n29iLl5jt) - 1f, fxm.woU297CoN1D);
                float num2 = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                using (StringFormat format = new StringFormat())
                {
                    foreach (BandBase base4 in fxm.SZD294FyhQT)
                    {
                         .DrawLine(SystemPens.ControlDark, fxm.F7n29iLl5jt + 8f, (base4.Top * num2) + num, (float) base.Width, (base4.Top * num2) + num);
                        RectangleF ef2 = new RectangleF(fxm.F7n29iLl5jt + 4f, ((base4.Top * num2) + num) + 4f, (base.Width - (fxm.F7n29iLl5jt + 4f)) - 4f, (base4.Height * num2) - 4f);
                        ObjectInfo info = RegisteredObjects.H3oIAMctmIp(base4);
                        string str = Res.Get(info.Text);
                        if (base4.GetInfoText() != "")
                        {
                            str = str + ": " + base4.GetInfoText();
                        }
                        TextFormatFlags flags = (FNF0rwJJ4ldsuMELpeu.xrpISRc09fX( , str, FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q(), ef2, format).Height > ef2.Height) ? TextFormatFlags.WordBreak : (TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter);
                        TextRenderer.DrawText( , str, FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q(), new Rectangle((int) ef2.Left, (int) ef2.Top, (int) ef2.Width, (int) ef2.Height), SystemColors.WindowText, flags);
                        if (base4.IsAncestor)
                        {
                             .DrawImage(Res.GetImage(0x63), (int) ((fxm.F7n29iLl5jt + base.Width) - 10f), (int) (((base4.Top * num2) + num) + 3f));
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void u7n2UuBJ1Qw(DataBand  , cyUdhBAxh2XHCWoMFxm  )
        {
            if (  != null)
            {
                cyUdhBAxh2XHCWoMFxm fxm =  .lAQ295pQBFf();
                fxm.n7Y29nYVeGg( .Header);
                fxm.n7Y29nYVeGg( );
                foreach (BandBase base2 in  .Bands)
                {
                    this.kjg2UcVFkj3(base2, fxm);
                }
                fxm.n7Y29nYVeGg( .Footer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XaE2Uz4c241(List<cyUdhBAxh2XHCWoMFxm> ohHr52AsPlvlAPQjHXu, cyUdhBAxh2XHCWoMFxm  )
        {
            if (!ReferenceEquals( , this.TAl29YbCclx))
            {
                ohHr52AsPlvlAPQjHXu.Add( );
            }
            foreach (cyUdhBAxh2XHCWoMFxm fxm in  .OBp291cFSQT)
            {
                this.XaE2Uz4c241(ohHr52AsPlvlAPQjHXu, fxm);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void z9U2UBOYMAu(object  , EventArgs  )
        {
            using (FmvSKnFQmVGWNh4sHiD id = new FmvSKnFQmVGWNh4sHiD(this.Designer))
            {
                id.Page = this.Page;
                id.ShowDialog();
            }
        }

        public ReportPage Page =>
            this.aRX29ADRYJH.Page as ReportPage;

        public FastReport.Design.Designer Designer =>
            this.aRX29ADRYJH.Designer;

        public int Offset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Tqv29lEJiPb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Tqv29lEJiPb = value;
        }

        private class cyUdhBAxh2XHCWoMFxm
        {
            public float F7n29iLl5jt = -9f;
            public float kr429Sx1OyT;
            public float woU297CoN1D;
            public List<BandBase> SZD294FyhQT = new List<BandBase>();
            public List<TFEpMXPhQPjGb2K5AXP.cyUdhBAxh2XHCWoMFxm> OBp291cFSQT = new List<TFEpMXPhQPjGb2K5AXP.cyUdhBAxh2XHCWoMFxm>();
            public TFEpMXPhQPjGb2K5AXP.cyUdhBAxh2XHCWoMFxm jrS29O0sYG7;

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void Ff029XIJVaA(BandBase  )
            {
                if (  != null)
                {
                    this.SZD294FyhQT.Add( );
                    float num = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                    if (this.SZD294FyhQT.Count == 1)
                    {
                        this.kr429Sx1OyT =  .Top * num;
                    }
                    float num2 = ( .Height * num) + 4f;
                    this.pBP298QnTrc(num2);
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public TFEpMXPhQPjGb2K5AXP.cyUdhBAxh2XHCWoMFxm lAQ295pQBFf()
            {
                TFEpMXPhQPjGb2K5AXP.cyUdhBAxh2XHCWoMFxm item = new TFEpMXPhQPjGb2K5AXP.cyUdhBAxh2XHCWoMFxm();
                this.OBp291cFSQT.Add(item);
                item.jrS29O0sYG7 = this;
                item.F7n29iLl5jt = (this.F7n29iLl5jt != -1f) ? (this.F7n29iLl5jt + 8f) : 7f;
                return item;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void n7Y29nYVeGg(BandBase  )
            {
                if (  != null)
                {
                    if (( .Child != null) &&  .Child.FillUnusedSpace)
                    {
                        this.n7Y29nYVeGg( .Child);
                        this.Ff029XIJVaA( );
                    }
                    else
                    {
                        this.Ff029XIJVaA( );
                        this.n7Y29nYVeGg( .Child);
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void pBP298QnTrc(float  )
            {
                this.woU297CoN1D +=  ;
                if (this.jrS29O0sYG7 != null)
                {
                    this.jrS29O0sYG7.pBP298QnTrc( );
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void wTb29MXPxyU()
            {
                this.SZD294FyhQT.Clear();
                while (this.OBp291cFSQT.Count > 0)
                {
                    this.OBp291cFSQT[0].wTb29MXPxyU();
                    this.OBp291cFSQT.RemoveAt(0);
                }
            }
        }
    }
}

