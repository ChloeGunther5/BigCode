namespace CKIeCBFuLJi9DniutsX
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class FmvSKnFQmVGWNh4sHiD : BaseDialogForm
    {
        private IContainer nJQIk9wy8Lt;
        private TreeView VMWIkGpoNA6;
        private Button awCIk3C1ViE;
        private Button HXyIkWnWQmA;
        private Button AK5IkeMQ7bk;
        private Button DHBIkbydiBb;
        private ContextMenuStrip qNlIkwes7sJ;
        private ToolStripMenuItem NGSIkh5ECHv;
        private ToolStripMenuItem d9VIkFS2kgm;
        private ToolStripMenuItem FvYIkDtZXGt;
        private ToolStripMenuItem RQxIkqWZ7YV;
        private ToolStripMenuItem wmqIkK5oG0q;
        private ToolStripMenuItem djuIkaLHNwH;
        private ToolStripMenuItem A4yIkmyB9gE;
        private ToolStripMenuItem OaKIk0FF1t4;
        private ToolStripMenuItem PXgIkPTRo3m;
        private ToolStripMenuItem nfYIkHme1Jf;
        private ToolStripMenuItem EVUIkxKeZ0M;
        private ToolStripMenuItem dv4IkfOIdhB;
        private ToolStripMenuItem IDhIkQe5N2C;
        private ToolStripMenuItem YhgIkdMHMTM;
        private ToolStripSeparator LbpIk66xXx8;
        private Designer i20IkBltpti;
        private ReportPage f5ZIky9Wit9;
        private BandBase auCIkuiTl97;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FmvSKnFQmVGWNh4sHiD(Designer  )
        {
            this.i20IkBltpti =  ;
            this.JpgIkZcFDxD();
            this.Localize();
            this.VMWIkGpoNA6.ImageList = Res.GetImages();
            this.qNlIkwes7sJ.Renderer = Config.DesignerSettings.ToolStripRenderer;
            Config.RestoreFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BrPIkMbklAq(object  , EventArgs  )
        {
            this.Page.PageHeader = new PageHeaderBand();
            this.kB0IkpYYocU(this.Page.PageHeader);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d4XIk4gjJjb(object  , EventArgs  )
        {
            BandBase base2 = (this.VMWIkGpoNA6.SelectedNode != null) ? (this.VMWIkGpoNA6.SelectedNode.Tag as BandBase) : null;
            DataBand band = new DataBand();
            if (base2 is DataBand)
            {
                (base2 as DataBand).Bands.Add(band);
            }
            else
            {
                this.Page.Bands.Add(band);
            }
            this.kB0IkpYYocU(band);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.nJQIk9wy8Lt != null))
            {
                this.nJQIk9wy8Lt.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DSpIkVjatcT(BandBase  , TreeNodeCollection  )
        {
            if (  is DataBand)
            {
                this.F4aIkIFqIX6(  as DataBand,  );
            }
            else if (  is GroupHeaderBand)
            {
                this.qA1IkgVXEjf(  as GroupHeaderBand,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void F4aIkIFqIX6(DataBand  , TreeNodeCollection  )
        {
            if (  != null)
            {
                this.Y2JIk2OeNVf( .Header,  );
                TreeNodeCollection nodes = this.Y2JIk2OeNVf( ,  );
                foreach (BandBase base2 in  .Bands)
                {
                    this.DSpIkVjatcT(base2, nodes);
                }
                this.Y2JIk2OeNVf( .Footer,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fAiIkniHk5M(object  , MouseEventArgs  )
        {
            this.VMWIkGpoNA6.SelectedNode = this.VMWIkGpoNA6.GetNodeAt( .Location);
            this.fdXIkCeJjPj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fdXIkCeJjPj()
        {
            BandBase base2 = (this.VMWIkGpoNA6.SelectedNode != null) ? (this.VMWIkGpoNA6.SelectedNode.Tag as BandBase) : null;
            bool flag = !ReferenceEquals(this.Page.Subreport, null);
            this.d9VIkFS2kgm.Enabled = (this.Page.PageHeader == null) && !flag;
            this.NGSIkh5ECHv.Enabled = (this.Page.ReportTitle == null) && !flag;
            this.FvYIkDtZXGt.Enabled = (this.Page.ColumnHeader == null) && !flag;
            this.RQxIkqWZ7YV.Enabled = (!(base2 is DataBand) || ((base2 as DataBand).Header != null)) ? ((base2 is GroupHeaderBand) && ReferenceEquals((base2 as GroupHeaderBand).Header, null)) : true;
            this.PXgIkPTRo3m.Enabled = (!(base2 is DataBand) || ((base2 as DataBand).Footer != null)) ? ((base2 is GroupHeaderBand) && ReferenceEquals((base2 as GroupHeaderBand).Footer, null)) : true;
            this.nfYIkHme1Jf.Enabled = (base2 is GroupHeaderBand) && ReferenceEquals((base2 as GroupHeaderBand).GroupFooter, null);
            this.EVUIkxKeZ0M.Enabled = (this.Page.ColumnFooter == null) && !flag;
            this.dv4IkfOIdhB.Enabled = (this.Page.ReportSummary == null) && !flag;
            this.IDhIkQe5N2C.Enabled = (this.Page.PageFooter == null) && !flag;
            this.A4yIkmyB9gE.Enabled = (base2 != null) && ReferenceEquals(base2.Child, null);
            this.OaKIk0FF1t4.Enabled = (this.Page.Overlay == null) && !flag;
            this.AK5IkeMQ7bk.Enabled = ((base2 is GroupHeaderBand) || (base2 is DataBand)) || (base2 is ChildBand);
            this.DHBIkbydiBb.Enabled = this.AK5IkeMQ7bk.Enabled;
            this.HXyIkWnWQmA.Enabled = (base2 != null) && (!(base2 is DataBand) || !(base2.Parent is GroupHeaderBand));
            this.YhgIkdMHMTM.Enabled = this.HXyIkWnWQmA.Enabled;
            this.i20IkBltpti.SelectedObjects.Clear();
            this.i20IkBltpti.SelectedObjects.Add(base2);
            this.i20IkBltpti.SelectionChanged(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FHOIkTWnH8k(object  , EventArgs  )
        {
            this.Page.ReportSummary = new ReportSummaryBand();
            this.kB0IkpYYocU(this.Page.ReportSummary);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gPXIkL3RdFF(object  , EventArgs  )
        {
            this.Page.ColumnFooter = new ColumnFooterBand();
            this.kB0IkpYYocU(this.Page.ColumnFooter);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JpgIkZcFDxD()
        {
            this.nJQIk9wy8Lt = new Container();
            this.VMWIkGpoNA6 = new TreeView();
            this.qNlIkwes7sJ = new ContextMenuStrip(this.nJQIk9wy8Lt);
            this.YhgIkdMHMTM = new ToolStripMenuItem();
            this.LbpIk66xXx8 = new ToolStripSeparator();
            this.NGSIkh5ECHv = new ToolStripMenuItem();
            this.dv4IkfOIdhB = new ToolStripMenuItem();
            this.d9VIkFS2kgm = new ToolStripMenuItem();
            this.IDhIkQe5N2C = new ToolStripMenuItem();
            this.FvYIkDtZXGt = new ToolStripMenuItem();
            this.EVUIkxKeZ0M = new ToolStripMenuItem();
            this.RQxIkqWZ7YV = new ToolStripMenuItem();
            this.wmqIkK5oG0q = new ToolStripMenuItem();
            this.PXgIkPTRo3m = new ToolStripMenuItem();
            this.djuIkaLHNwH = new ToolStripMenuItem();
            this.nfYIkHme1Jf = new ToolStripMenuItem();
            this.A4yIkmyB9gE = new ToolStripMenuItem();
            this.OaKIk0FF1t4 = new ToolStripMenuItem();
            this.awCIk3C1ViE = new Button();
            this.HXyIkWnWQmA = new Button();
            this.AK5IkeMQ7bk = new Button();
            this.DHBIkbydiBb = new Button();
            this.qNlIkwes7sJ.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x120, 0x134);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x120, 280);
            base.btnCancel.Visible = false;
            this.VMWIkGpoNA6.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.VMWIkGpoNA6.HideSelection = false;
            this.VMWIkGpoNA6.Location = new Point(12, 12);
            this.VMWIkGpoNA6.Name = "tvBands";
            this.VMWIkGpoNA6.ShowLines = false;
            this.VMWIkGpoNA6.ShowPlusMinus = false;
            this.VMWIkGpoNA6.ShowRootLines = false;
            this.VMWIkGpoNA6.Size = new Size(0x10c, 320);
            this.VMWIkGpoNA6.TabIndex = 2;
            this.VMWIkGpoNA6.MouseUp += new MouseEventHandler(this.y1pIkXrwACA);
            this.VMWIkGpoNA6.AfterSelect += new TreeViewEventHandler(this.w4aIk5eYARI);
            this.VMWIkGpoNA6.MouseDown += new MouseEventHandler(this.fAiIkniHk5M);
            ToolStripItem[] toolStripItems = new ToolStripItem[] { this.YhgIkdMHMTM, this.LbpIk66xXx8, this.NGSIkh5ECHv, this.dv4IkfOIdhB, this.d9VIkFS2kgm, this.IDhIkQe5N2C, this.FvYIkDtZXGt, this.EVUIkxKeZ0M, this.RQxIkqWZ7YV };
            toolStripItems[9] = this.wmqIkK5oG0q;
            toolStripItems[10] = this.PXgIkPTRo3m;
            toolStripItems[11] = this.djuIkaLHNwH;
            toolStripItems[12] = this.nfYIkHme1Jf;
            toolStripItems[13] = this.A4yIkmyB9gE;
            toolStripItems[14] = this.OaKIk0FF1t4;
            this.qNlIkwes7sJ.Items.AddRange(toolStripItems);
            this.qNlIkwes7sJ.Name = "mnuPopup";
            this.qNlIkwes7sJ.Size = new Size(0x9b, 0x13e);
            this.YhgIkdMHMTM.Name = "miDelete";
            this.YhgIkdMHMTM.Size = new Size(0x9a, 0x16);
            this.YhgIkdMHMTM.Text = "Delete";
            this.YhgIkdMHMTM.Click += new EventHandler(this.V4PIklocQfw);
            this.LbpIk66xXx8.Name = "sep1";
            this.LbpIk66xXx8.Size = new Size(0x97, 6);
            this.NGSIkh5ECHv.Name = "miReportTitle";
            this.NGSIkh5ECHv.Size = new Size(0x9a, 0x16);
            this.NGSIkh5ECHv.Text = "Report Title";
            this.NGSIkh5ECHv.Click += new EventHandler(this.uaxIkiQuodV);
            this.dv4IkfOIdhB.Name = "miReportSummary";
            this.dv4IkfOIdhB.Size = new Size(0x9a, 0x16);
            this.dv4IkfOIdhB.Text = "Report Summary";
            this.dv4IkfOIdhB.Click += new EventHandler(this.FHOIkTWnH8k);
            this.d9VIkFS2kgm.Name = "miPageHeader";
            this.d9VIkFS2kgm.Size = new Size(0x9a, 0x16);
            this.d9VIkFS2kgm.Text = "Page Header";
            this.d9VIkFS2kgm.Click += new EventHandler(this.BrPIkMbklAq);
            this.IDhIkQe5N2C.Name = "miPageFooter";
            this.IDhIkQe5N2C.Size = new Size(0x9a, 0x16);
            this.IDhIkQe5N2C.Text = "Page Footer";
            this.IDhIkQe5N2C.Click += new EventHandler(this.tJaIksaId7y);
            this.FvYIkDtZXGt.Name = "miColumnHeader";
            this.FvYIkDtZXGt.Size = new Size(0x9a, 0x16);
            this.FvYIkDtZXGt.Text = "Column Header";
            this.FvYIkDtZXGt.Click += new EventHandler(this.MigIkSY6gZY);
            this.EVUIkxKeZ0M.Name = "miColumnFooter";
            this.EVUIkxKeZ0M.Size = new Size(0x9a, 0x16);
            this.EVUIkxKeZ0M.Text = "Column Footer";
            this.EVUIkxKeZ0M.Click += new EventHandler(this.gPXIkL3RdFF);
            this.RQxIkqWZ7YV.Name = "miDataHeader";
            this.RQxIkqWZ7YV.Size = new Size(0x9a, 0x16);
            this.RQxIkqWZ7YV.Text = "Data Header";
            this.RQxIkqWZ7YV.Click += new EventHandler(this.tFLIk7X9VyM);
            this.wmqIkK5oG0q.Name = "miData";
            this.wmqIkK5oG0q.Size = new Size(0x9a, 0x16);
            this.wmqIkK5oG0q.Text = "Data";
            this.wmqIkK5oG0q.Click += new EventHandler(this.d4XIk4gjJjb);
            this.PXgIkPTRo3m.Name = "miDataFooter";
            this.PXgIkPTRo3m.Size = new Size(0x9a, 0x16);
            this.PXgIkPTRo3m.Text = "Data Footer";
            this.PXgIkPTRo3m.Click += new EventHandler(this.S8yIkvkJwBT);
            this.djuIkaLHNwH.Name = "miGroup";
            this.djuIkaLHNwH.Size = new Size(0x9a, 0x16);
            this.djuIkaLHNwH.Text = "Group";
            this.djuIkaLHNwH.Click += new EventHandler(this.YDyIk1EgpC1);
            this.nfYIkHme1Jf.Name = "miGroupFooter";
            this.nfYIkHme1Jf.Size = new Size(0x9a, 0x16);
            this.nfYIkHme1Jf.Text = "Group Footer";
            this.nfYIkHme1Jf.Click += new EventHandler(this.MhEIkNjVyLv);
            this.A4yIkmyB9gE.Name = "miChild";
            this.A4yIkmyB9gE.Size = new Size(0x9a, 0x16);
            this.A4yIkmyB9gE.Text = "Child";
            this.A4yIkmyB9gE.Click += new EventHandler(this.TbJIkOemF3G);
            this.OaKIk0FF1t4.Name = "miOverlay";
            this.OaKIk0FF1t4.Size = new Size(0x9a, 0x16);
            this.OaKIk0FF1t4.Text = "Overlay";
            this.OaKIk0FF1t4.Click += new EventHandler(this.leaIktbt4OM);
            this.awCIk3C1ViE.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.awCIk3C1ViE.Location = new Point(0x120, 12);
            this.awCIk3C1ViE.Name = "btnAdd";
            this.awCIk3C1ViE.Size = new Size(0x4b, 0x17);
            this.awCIk3C1ViE.TabIndex = 20;
            this.awCIk3C1ViE.Text = "Add";
            this.awCIk3C1ViE.UseVisualStyleBackColor = true;
            this.awCIk3C1ViE.Click += new EventHandler(this.OikIkAI5F8I);
            this.HXyIkWnWQmA.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.HXyIkWnWQmA.Location = new Point(0x120, 40);
            this.HXyIkWnWQmA.Name = "btnDelete";
            this.HXyIkWnWQmA.Size = new Size(0x4b, 0x17);
            this.HXyIkWnWQmA.TabIndex = 0x15;
            this.HXyIkWnWQmA.Text = "Delete";
            this.HXyIkWnWQmA.UseVisualStyleBackColor = true;
            this.HXyIkWnWQmA.Click += new EventHandler(this.V4PIklocQfw);
            this.AK5IkeMQ7bk.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.AK5IkeMQ7bk.Location = new Point(0x120, 0x48);
            this.AK5IkeMQ7bk.Name = "btnUp";
            this.AK5IkeMQ7bk.Size = new Size(0x18, 0x17);
            this.AK5IkeMQ7bk.TabIndex = 0x16;
            this.AK5IkeMQ7bk.UseVisualStyleBackColor = true;
            this.AK5IkeMQ7bk.Click += new EventHandler(this.PLFIkkHFVjr);
            this.DHBIkbydiBb.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.DHBIkbydiBb.Location = new Point(0x120, 100);
            this.DHBIkbydiBb.Name = "btnDown";
            this.DHBIkbydiBb.Size = new Size(0x18, 0x17);
            this.DHBIkbydiBb.TabIndex = 0x17;
            this.DHBIkbydiBb.UseVisualStyleBackColor = true;
            this.DHBIkbydiBb.Click += new EventHandler(this.pgVIk8kpS5f);
            base.AcceptButton = null;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x174, 0x15a);
            base.ControlBox = false;
            base.Controls.Add(this.DHBIkbydiBb);
            base.Controls.Add(this.AK5IkeMQ7bk);
            base.Controls.Add(this.HXyIkWnWQmA);
            base.Controls.Add(this.awCIk3C1ViE);
            base.Controls.Add(this.VMWIkGpoNA6);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(380, 300);
            base.Name = "ConfigureBandsForm";
            base.ShowIcon = false;
            this.Text = "Configure Bands";
            base.FormClosing += new FormClosingEventHandler(this.u26IkjLLuxL);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.VMWIkGpoNA6, 0);
            base.Controls.SetChildIndex(this.awCIk3C1ViE, 0);
            base.Controls.SetChildIndex(this.HXyIkWnWQmA, 0);
            base.Controls.SetChildIndex(this.AK5IkeMQ7bk, 0);
            base.Controls.SetChildIndex(this.DHBIkbydiBb, 0);
            this.qNlIkwes7sJ.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kB0IkpYYocU(BandBase  )
        {
             .CreateUniqueName();
             .Height =  .GetPreferredSize().Height;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void leaIktbt4OM(object  , EventArgs  )
        {
            this.Page.Overlay = new OverlayBand();
            this.kB0IkpYYocU(this.Page.Overlay);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,ConfigureBands");
            MyRes res2 = new MyRes("Objects,Bands");
            this.Text = res.Get("");
            this.awCIk3C1ViE.Text = res.Get("Add");
            this.HXyIkWnWQmA.Text = res.Get("Delete");
            base.btnOk.Text = Res.Get("Buttons,Close");
            this.YhgIkdMHMTM.Text = res.Get("Delete");
            this.d9VIkFS2kgm.Text = res2.Get("PageHeader");
            this.NGSIkh5ECHv.Text = res2.Get("ReportTitle");
            this.FvYIkDtZXGt.Text = res2.Get("ColumnHeader");
            this.RQxIkqWZ7YV.Text = res2.Get("DataHeader");
            this.wmqIkK5oG0q.Text = res2.Get("Data");
            this.djuIkaLHNwH.Text = res2.Get("GroupHeader");
            this.PXgIkPTRo3m.Text = res2.Get("DataFooter");
            this.nfYIkHme1Jf.Text = res2.Get("GroupFooter");
            this.EVUIkxKeZ0M.Text = res2.Get("ColumnFooter");
            this.dv4IkfOIdhB.Text = res2.Get("ReportSummary");
            this.IDhIkQe5N2C.Text = res2.Get("PageFooter");
            this.A4yIkmyB9gE.Text = res2.Get("Child");
            this.OaKIk0FF1t4.Text = res2.Get("Overlay");
            this.YhgIkdMHMTM.Image = Res.GetImage(0x33);
            this.AK5IkeMQ7bk.Image = Res.GetImage(0xd0);
            this.DHBIkbydiBb.Image = Res.GetImage(0xd1);
            this.d9VIkFS2kgm.Image = Res.GetImage(0x9c);
            this.NGSIkh5ECHv.Image = Res.GetImage(0x9a);
            this.FvYIkDtZXGt.Image = Res.GetImage(0x9e);
            this.RQxIkqWZ7YV.Image = Res.GetImage(160);
            this.wmqIkK5oG0q.Image = Res.GetImage(0xa2);
            this.djuIkaLHNwH.Image = Res.GetImage(0xa3);
            this.PXgIkPTRo3m.Image = Res.GetImage(0xa1);
            this.nfYIkHme1Jf.Image = Res.GetImage(0xa4);
            this.EVUIkxKeZ0M.Image = Res.GetImage(0x9f);
            this.dv4IkfOIdhB.Image = Res.GetImage(0x9b);
            this.IDhIkQe5N2C.Image = Res.GetImage(0x9d);
            this.A4yIkmyB9gE.Image = Res.GetImage(0xa5);
            this.OaKIk0FF1t4.Image = Res.GetImage(0xa6);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MhEIkNjVyLv(object  , EventArgs  )
        {
            GroupHeaderBand tag = this.VMWIkGpoNA6.SelectedNode.Tag as GroupHeaderBand;
            tag.GroupFooter = new GroupFooterBand();
            this.kB0IkpYYocU(tag.GroupFooter);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MigIkSY6gZY(object  , EventArgs  )
        {
            this.Page.ColumnHeader = new ColumnHeaderBand();
            this.kB0IkpYYocU(this.Page.ColumnHeader);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OikIkAI5F8I(object  , EventArgs  )
        {
            this.YhgIkdMHMTM.Visible = false;
            this.LbpIk66xXx8.Visible = false;
            this.qNlIkwes7sJ.Show(this.awCIk3C1ViE.PointToScreen(new Point(0, this.awCIk3C1ViE.Height)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pgVIk8kpS5f(object  , EventArgs  )
        {
            BandBase tag = this.VMWIkGpoNA6.SelectedNode.Tag as BandBase;
            if (ReferenceEquals(tag.Parent, this.Page) || (tag is DataBand))
            {
                tag.ZOrder += 2;
            }
            else if ((tag is ChildBand) && (tag.Child != null))
            {
                ChildBand child = tag.Child;
                tag.Parent = null;
                child.Parent = tag.Parent as BandBase;
                tag.Child = child.Child;
                tag.Parent = child;
            }
            else if ((tag is GroupHeaderBand) && ((tag as GroupHeaderBand).NestedGroup != null))
            {
                GroupHeaderBand band2 = tag as GroupHeaderBand;
                GroupHeaderBand nestedGroup = band2.NestedGroup;
                band2.Parent = null;
                nestedGroup.Parent = tag.Parent;
                nestedGroup.ZOrder = band2.ZOrder;
                if (nestedGroup.Data != null)
                {
                    band2.Data = nestedGroup.Data;
                }
                else
                {
                    band2.NestedGroup = nestedGroup.NestedGroup;
                }
                band2.Parent = nestedGroup;
            }
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PLFIkkHFVjr(object  , EventArgs  )
        {
            BandBase tag = this.VMWIkGpoNA6.SelectedNode.Tag as BandBase;
            if (ReferenceEquals(tag.Parent, this.Page) || (tag is DataBand))
            {
                tag.ZOrder--;
            }
            else if ((tag is ChildBand) && (tag.Parent is ChildBand))
            {
                ChildBand parent = tag.Parent as ChildBand;
                parent.Parent = null;
                tag.Parent = parent.Parent as BandBase;
                parent.Child = tag.Child;
                tag.Child = parent;
            }
            else if ((tag is GroupHeaderBand) && (tag.Parent is GroupHeaderBand))
            {
                GroupHeaderBand band2 = tag as GroupHeaderBand;
                GroupHeaderBand parent = tag.Parent as GroupHeaderBand;
                Base base4 = parent.Parent;
                BandBase base5 = null;
                base5 = (band2.Data == null) ? ((BandBase) band2.NestedGroup) : ((BandBase) band2.Data);
                parent.Parent = null;
                band2.Parent = base4;
                band2.ZOrder = parent.ZOrder;
                base5.Parent = parent;
                parent.Parent = band2;
            }
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q2oIkohO1RN(TreeNodeCollection  )
        {
            if (this.Page.TitleBeforeHeader)
            {
                this.Y2JIk2OeNVf(this.Page.ReportTitle,  );
                this.Y2JIk2OeNVf(this.Page.PageHeader,  );
            }
            else
            {
                this.Y2JIk2OeNVf(this.Page.PageHeader,  );
                this.Y2JIk2OeNVf(this.Page.ReportTitle,  );
            }
            this.Y2JIk2OeNVf(this.Page.ColumnHeader,  );
            foreach (BandBase base2 in this.Page.Bands)
            {
                this.DSpIkVjatcT(base2,  );
            }
            this.Y2JIk2OeNVf(this.Page.ColumnFooter,  );
            this.Y2JIk2OeNVf(this.Page.ReportSummary,  );
            this.Y2JIk2OeNVf(this.Page.PageFooter,  );
            this.Y2JIk2OeNVf(this.Page.Overlay,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qA1IkgVXEjf(GroupHeaderBand  , TreeNodeCollection  )
        {
            if (  != null)
            {
                this.Y2JIk2OeNVf( .Header,  );
                TreeNodeCollection nodes = this.Y2JIk2OeNVf( ,  );
                this.qA1IkgVXEjf( .NestedGroup, nodes);
                this.F4aIkIFqIX6( .Data, nodes);
                this.Y2JIk2OeNVf( .GroupFooter,  );
                this.Y2JIk2OeNVf( .Footer,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RhEIkRrw7bT()
        {
            this.auCIkuiTl97 = (this.VMWIkGpoNA6.SelectedNode != null) ? (this.VMWIkGpoNA6.SelectedNode.Tag as BandBase) : null;
            this.VMWIkGpoNA6.BeginUpdate();
            this.VMWIkGpoNA6.Nodes.Clear();
            this.q2oIkohO1RN(this.VMWIkGpoNA6.Nodes);
            this.VMWIkGpoNA6.ExpandAll();
            this.VMWIkGpoNA6.EndUpdate();
            if ((this.auCIkuiTl97 == null) && (this.VMWIkGpoNA6.Nodes.Count > 0))
            {
                this.VMWIkGpoNA6.SelectedNode = this.VMWIkGpoNA6.Nodes[0];
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void S8yIkvkJwBT(object  , EventArgs  )
        {
            if (this.VMWIkGpoNA6.SelectedNode.Tag is DataBand)
            {
                DataBand tag = this.VMWIkGpoNA6.SelectedNode.Tag as DataBand;
                tag.Footer = new DataFooterBand();
                this.kB0IkpYYocU(tag.Footer);
            }
            else if (this.VMWIkGpoNA6.SelectedNode.Tag is GroupHeaderBand)
            {
                GroupHeaderBand tag = this.VMWIkGpoNA6.SelectedNode.Tag as GroupHeaderBand;
                tag.Footer = new DataFooterBand();
                this.kB0IkpYYocU(tag.Footer);
            }
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TbJIkOemF3G(object  , EventArgs  )
        {
            BandBase tag = this.VMWIkGpoNA6.SelectedNode.Tag as BandBase;
            tag.Child = new ChildBand();
            this.kB0IkpYYocU(tag.Child);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tFLIk7X9VyM(object  , EventArgs  )
        {
            if (this.VMWIkGpoNA6.SelectedNode.Tag is DataBand)
            {
                DataBand tag = this.VMWIkGpoNA6.SelectedNode.Tag as DataBand;
                tag.Header = new DataHeaderBand();
                this.kB0IkpYYocU(tag.Header);
            }
            else if (this.VMWIkGpoNA6.SelectedNode.Tag is GroupHeaderBand)
            {
                GroupHeaderBand tag = this.VMWIkGpoNA6.SelectedNode.Tag as GroupHeaderBand;
                tag.Header = new DataHeaderBand();
                this.kB0IkpYYocU(tag.Header);
            }
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tJaIksaId7y(object  , EventArgs  )
        {
            this.Page.PageFooter = new PageFooterBand();
            this.kB0IkpYYocU(this.Page.PageFooter);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void u26IkjLLuxL(object  , FormClosingEventArgs  )
        {
            Config.SaveFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uaxIkiQuodV(object  , EventArgs  )
        {
            this.Page.ReportTitle = new ReportTitleBand();
            this.kB0IkpYYocU(this.Page.ReportTitle);
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V4PIklocQfw(object  , EventArgs  )
        {
            (this.VMWIkGpoNA6.SelectedNode.Tag as BandBase).Delete();
            this.VMWIkGpoNA6.SelectedNode = this.VMWIkGpoNA6.SelectedNode.NextVisibleNode;
            this.XCiIkYDhRp1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void w4aIk5eYARI(object  , TreeViewEventArgs  )
        {
            this.fdXIkCeJjPj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XCiIkYDhRp1()
        {
            this.RhEIkRrw7bT();
            this.fdXIkCeJjPj();
            this.i20IkBltpti.SetModified(null, "ChangeReport");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y1pIkXrwACA(object  , MouseEventArgs  )
        {
            if ( .Button == MouseButtons.Right)
            {
                this.YhgIkdMHMTM.Visible = true;
                this.LbpIk66xXx8.Visible = true;
                this.qNlIkwes7sJ.Show(this.VMWIkGpoNA6.PointToScreen( .Location));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TreeNodeCollection Y2JIk2OeNVf(BandBase  , TreeNodeCollection  )
        {
            if (  == null)
            {
                return null;
            }
            ObjectInfo info = RegisteredObjects.H3oIAMctmIp( );
            string text = Res.Get(info.Text) + ": " +  .Name;
            if (((  is DataBand) || (  is GroupHeaderBand)) && !string.IsNullOrEmpty( .GetInfoText()))
            {
                text = text + " (" +  .GetInfoText() + ")";
            }
            TreeNode node =  .Add(text);
            int imageIndex = info.ImageIndex;
            node.ImageIndex = imageIndex;
            node.SelectedImageIndex = imageIndex;
            node.Tag =  ;
            if (ReferenceEquals( , this.auCIkuiTl97))
            {
                this.VMWIkGpoNA6.SelectedNode = node;
            }
            this.Y2JIk2OeNVf( .Child, node.Nodes);
            return node.Nodes;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YDyIk1EgpC1(object  , EventArgs  )
        {
            BandBase base2 = (this.VMWIkGpoNA6.SelectedNode != null) ? (this.VMWIkGpoNA6.SelectedNode.Tag as BandBase) : null;
            GroupHeaderBand band = new GroupHeaderBand();
            switch (base2)
            {
                case ((DataBand _) || (GroupHeaderBand _)):
                    break;

                default:
                    foreach (BandBase base3 in this.Page.Bands)
                    {
                        if (base3 is DataBand)
                        {
                            base2 = base3;
                            break;
                        }
                    }
                    break;
            }
            if (base2 is GroupHeaderBand)
            {
                GroupHeaderBand band2 = base2 as GroupHeaderBand;
                if (band2.Data != null)
                {
                    band.Data = band2.Data;
                    band2.NestedGroup = band;
                }
                else if (band2.NestedGroup != null)
                {
                    band.NestedGroup = band2.NestedGroup;
                    band2.NestedGroup = band;
                }
            }
            else if (!(base2 is DataBand))
            {
                this.Page.Bands.Add(band);
                band.Data = new DataBand();
                this.kB0IkpYYocU(band.Data);
            }
            else if (base2.Parent is GroupHeaderBand)
            {
                GroupHeaderBand parent = base2.Parent as GroupHeaderBand;
                band.Data = base2 as DataBand;
                parent.NestedGroup = band;
            }
            else
            {
                band.Data = base2 as DataBand;
                band.Parent = base2.Parent;
                band.ZOrder = base2.ZOrder;
            }
            this.kB0IkpYYocU(band);
            band.GroupFooter = new GroupFooterBand();
            this.kB0IkpYYocU(band.GroupFooter);
            this.XCiIkYDhRp1();
        }

        public ReportPage Page
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.f5ZIky9Wit9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.f5ZIky9Wit9 = value;
                this.RhEIkRrw7bT();
            }
        }
    }
}

