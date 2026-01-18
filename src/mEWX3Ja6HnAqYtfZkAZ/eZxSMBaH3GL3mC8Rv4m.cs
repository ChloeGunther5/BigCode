namespace mEWX3Ja6HnAqYtfZkAZ
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Table;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using Rd2JGo6HfZ12LJcaxdF;
    using System;
    using System.Runtime.CompilerServices;

    internal class eZxSMBaH3GL3mC8Rv4m : BXVKn86dbkuXWQQ51oV
    {
        private SelectedObjectCollection W4b2cBXcEB9;
        private TableBase gNv2cyAvN9g;
        private TableRow iTN2cumtjgD;
        public ButtonItem i7y2crWaoqi;
        public ButtonItem LSV2ccdpMWT;
        public ButtonItem vOH2cJ8CRG8;
        public ButtonItem a4n2czGcqlT;
        public ButtonItem q2J2JZ6qtte;
        public ButtonItem pjq2J2LrRen;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public eZxSMBaH3GL3mC8Rv4m(Designer  ) : base( )
        {
            this.W4b2cBXcEB9 = base.Designer.SelectedObjects;
            this.iTN2cumtjgD = this.W4b2cBXcEB9[0] as TableRow;
            this.gNv2cyAvN9g = this.iTN2cumtjgD.Parent as TableBase;
            this.i7y2crWaoqi = base.Of728OLOuQA(Res.GetImage(0xda), Res.Get("ComponentMenu,TableRow,InsertAbove"), new EventHandler(this.ot72cHoXQAC));
            this.LSV2ccdpMWT = base.Of728OLOuQA(Res.GetImage(0xdb), Res.Get("ComponentMenu,TableRow,InsertBelow"), new EventHandler(this.O8f2cxRxChI));
            this.vOH2cJ8CRG8 = base.Of728OLOuQA(null, Res.Get("ComponentMenu,TableRow,AutoSize"), new EventHandler(this.uOE2cfpS4Ws));
            this.vOH2cJ8CRG8.set_BeginGroup(true);
            this.vOH2cJ8CRG8.set_AutoCheckOnClick(true);
            this.a4n2czGcqlT = base.Of728OLOuQA(Res.GetImage(5), Res.Get("Designer,Menu,Edit,Cut"), new EventHandler(this.Gou2cQqAiE5));
            this.a4n2czGcqlT.set_BeginGroup(true);
            this.q2J2JZ6qtte = base.Of728OLOuQA(Res.GetImage(7), Res.Get("Designer,Menu,Edit,Paste"), new EventHandler(this.U6F2cdfJ8Lk));
            this.pjq2J2LrRen = base.Of728OLOuQA(Res.GetImage(0x33), Res.Get("Designer,Menu,Edit,Delete"), new EventHandler(this.GeV2c6dIWNx));
            this.vOH2cJ8CRG8.set_Checked(this.iTN2cumtjgD.AutoSize);
            this.a4n2czGcqlT.set_Enabled(this.gNv2cyAvN9g.Rows.Count > 1);
            this.q2J2JZ6qtte.set_Enabled(this.gNv2cyAvN9g.Clipboard.LqVIQ5Zy8Hu());
            this.pjq2J2LrRen.set_Enabled(this.gNv2cyAvN9g.Rows.Count > 1);
            BaseItem[] itemArray = new BaseItem[] { this.i7y2crWaoqi, this.LSV2ccdpMWT, this.vOH2cJ8CRG8, this.a4n2czGcqlT, this.q2J2JZ6qtte, this.pjq2J2LrRen };
            base.jA528NtORh5().AddRange(itemArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GeV2c6dIWNx(object  , EventArgs  )
        {
            for (int i = 0; i < this.W4b2cBXcEB9.Count; i++)
            {
                TableRow row = this.W4b2cBXcEB9[i] as TableRow;
                if (row != null)
                {
                    if (row.IsAncestor)
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(string.Format(Res.Get("Messages,DeleteAncestor"), row.Name));
                        break;
                    }
                    this.gNv2cyAvN9g.Rows.Remove(row);
                }
            }
            this.W4b2cBXcEB9.Clear();
            this.W4b2cBXcEB9.Add(this.gNv2cyAvN9g);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Gou2cQqAiE5(object  , EventArgs  )
        {
            TableRow[] rowArray = new TableRow[this.W4b2cBXcEB9.Count];
            for (int i = 0; i < this.W4b2cBXcEB9.Count; i++)
            {
                rowArray[i] = this.W4b2cBXcEB9[i] as TableRow;
            }
            this.gNv2cyAvN9g.Clipboard.rRTIQopUKgd(rowArray);
            this.W4b2cBXcEB9.Clear();
            this.W4b2cBXcEB9.Add(this.gNv2cyAvN9g);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void O8f2cxRxChI(object  , EventArgs  )
        {
            TableRow row = new TableRow();
            this.gNv2cyAvN9g.Rows.Insert(this.gNv2cyAvN9g.Rows.IndexOf(this.iTN2cumtjgD) + 1, row);
            this.gNv2cyAvN9g.CreateUniqueNames();
            this.W4b2cBXcEB9.Clear();
            this.W4b2cBXcEB9.Add(row);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ot72cHoXQAC(object  , EventArgs  )
        {
            TableRow row = new TableRow();
            this.gNv2cyAvN9g.Rows.Insert(this.gNv2cyAvN9g.Rows.IndexOf(this.iTN2cumtjgD), row);
            this.gNv2cyAvN9g.CreateUniqueNames();
            this.W4b2cBXcEB9.Clear();
            this.W4b2cBXcEB9.Add(row);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void U6F2cdfJ8Lk(object  , EventArgs  )
        {
            this.gNv2cyAvN9g.Clipboard.wpMIQpUQHei(this.gNv2cyAvN9g.Rows.IndexOf(this.iTN2cumtjgD));
            this.W4b2cBXcEB9.Clear();
            this.W4b2cBXcEB9.Add(this.gNv2cyAvN9g);
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uOE2cfpS4Ws(object  , EventArgs  )
        {
            for (int i = 0; i < this.W4b2cBXcEB9.Count; i++)
            {
                (this.W4b2cBXcEB9[i] as TableRow).AutoSize = this.vOH2cJ8CRG8.get_Checked();
            }
            this.Change();
        }
    }
}

