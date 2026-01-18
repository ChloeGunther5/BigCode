namespace skF0KXmqyF4H0YFaU4
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Utils;
    using nwV2t3b72kGcqBS23p;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using V6Q2xYRocOrReouwCXW;

    internal class LTQHq1lHR7if7cM2Va : LBme08jQSO1lXNR03Q
    {
        private FastReport.Report sIlAdoFIuN;
        private IContainer fTOA6LRaho;
        private Panel Kq8AB60r1k;
        private Button pltAyI3rDN;
        private Label k3HAuM9pXK;
        private DataTreeView TptArs1vP0;
        private Panel sdwAcm21Tl;
        private ListView PrpAJcCIKl;
        private Label MXaAzmwcEf;
        private Button Cg3lZhJ09S;
        private Button Pinl259rnd;
        private Button A7RlI5Xqep;
        private Button PTVlgmBOcZ;
        private Label xr7lVCjRqG;
        private Label X0wloxf0W9;
        private ListView LQNlpPSfWC;
        private Button AL9lYT95o9;
        private Button mvglAYdLNU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LTQHq1lHR7if7cM2Va()
        {
            this.dWaAHU9Qmu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a8YAFf7BGP(object  , EventArgs  )
        {
            this.fAxAhRDqp9();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AUiAeKXKMh(object  , EventArgs  )
        {
            using (MLLWgjRDW0VQarwgnQK nqk = new MLLWgjRDW0VQarwgnQK(this.sIlAdoFIuN))
            {
                if (nqk.ShowDialog() == DialogResult.OK)
                {
                    this.TptArs1vP0.CreateNodes(this.sIlAdoFIuN.Dictionary);
                    string alias = "";
                    foreach (DataSourceBase base3 in nqk.Connection.Tables)
                    {
                        if (base3.Enabled)
                        {
                            alias = base3.Alias;
                            break;
                        }
                    }
                    if (alias != "")
                    {
                        this.TptArs1vP0.SelectedItem = alias;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BmnAaKNgVE(object  , EventArgs  )
        {
            int index = 0;
            while (this.LQNlpPSfWC.SelectedItems.Count > 0)
            {
                ListViewItem item = this.LQNlpPSfWC.SelectedItems[0];
                index = item.Index;
                this.LQNlpPSfWC.Items.Remove(item);
                this.PrpAJcCIKl.Items.Add(item);
                item.Selected = false;
            }
            if (index >= this.LQNlpPSfWC.Items.Count)
            {
                index = this.LQNlpPSfWC.Items.Count - 1;
            }
            if (index < 0)
            {
                index = 0;
            }
            if (index < this.LQNlpPSfWC.Items.Count)
            {
                this.LQNlpPSfWC.Items[index].Selected = true;
            }
            this.ColumnsChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cGmAPjQoYA(object  , EventArgs  )
        {
            ListViewItem item = this.LQNlpPSfWC.SelectedItems[0];
            int index = item.Index;
            this.LQNlpPSfWC.Items.Remove(item);
            this.LQNlpPSfWC.Items.Insert(index + 1, item);
            item.Selected = true;
            this.ColumnsChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void ColumnsChanged()
        {
            this.fAxAhRDqp9();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.fTOA6LRaho != null))
            {
                this.fTOA6LRaho.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dWaAHU9Qmu()
        {
            this.fTOA6LRaho = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(LTQHq1lHR7if7cM2Va));
            this.Kq8AB60r1k = new Panel();
            this.pltAyI3rDN = new Button();
            this.k3HAuM9pXK = new Label();
            this.TptArs1vP0 = new DataTreeView();
            this.sdwAcm21Tl = new Panel();
            this.AL9lYT95o9 = new Button();
            this.mvglAYdLNU = new Button();
            this.Cg3lZhJ09S = new Button();
            this.Pinl259rnd = new Button();
            this.A7RlI5Xqep = new Button();
            this.PTVlgmBOcZ = new Button();
            this.xr7lVCjRqG = new Label();
            this.X0wloxf0W9 = new Label();
            this.LQNlpPSfWC = new ListView();
            this.PrpAJcCIKl = new ListView();
            this.MXaAzmwcEf = new Label();
            base.NCBAt3fSMb.SuspendLayout();
            ((ISupportInitialize) base.J7BACWRMg1).BeginInit();
            base.xkFAjmZNWu.SuspendLayout();
            base.PofA3nfX37.SuspendLayout();
            this.Kq8AB60r1k.SuspendLayout();
            this.sdwAcm21Tl.SuspendLayout();
            base.SuspendLayout();
            base.NCBAt3fSMb.Size = new Size(0x1d1, 0x44);
            base.CDIARtlQ7T.Size = new Size(0, 0x11);
            base.CDIARtlQ7T.Text = "";
            base.xkFAjmZNWu.Location = new Point(0, 0x166);
            base.xkFAjmZNWu.Size = new Size(0x1d1, 0x2d);
            base.uPUAEXNtQA.Location = new Point(380, 12);
            base.gGBAUeluIe.Location = new Point(0x128, 12);
            base.f5QA9vD80B.Location = new Point(0xd4, 12);
            base.QUvAGJNhEE.Location = new Point(0x80, 12);
            base.PofA3nfX37.Controls.Add(this.Kq8AB60r1k);
            base.PofA3nfX37.Controls.Add(this.sdwAcm21Tl);
            base.PofA3nfX37.Size = new Size(0x1d1, 290);
            this.Kq8AB60r1k.Controls.Add(this.pltAyI3rDN);
            this.Kq8AB60r1k.Controls.Add(this.k3HAuM9pXK);
            this.Kq8AB60r1k.Controls.Add(this.TptArs1vP0);
            this.Kq8AB60r1k.Dock = DockStyle.Fill;
            this.Kq8AB60r1k.Location = new Point(0, 0);
            this.Kq8AB60r1k.Name = "panDataSource";
            this.Kq8AB60r1k.Size = new Size(0x1d1, 290);
            this.Kq8AB60r1k.TabIndex = 0;
            this.pltAyI3rDN.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.pltAyI3rDN.AutoSize = true;
            this.pltAyI3rDN.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.pltAyI3rDN.Location = new Point(0x137, 0xfd);
            this.pltAyI3rDN.Name = "btnCreateNewDatasource";
            this.pltAyI3rDN.Size = new Size(0x8e, 0x17);
            this.pltAyI3rDN.TabIndex = 5;
            this.pltAyI3rDN.Text = "Create new datasource...";
            this.pltAyI3rDN.UseVisualStyleBackColor = true;
            this.pltAyI3rDN.Click += new EventHandler(this.AUiAeKXKMh);
            this.k3HAuM9pXK.AutoSize = true;
            this.k3HAuM9pXK.Font = new Font("Tahoma", 8f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.k3HAuM9pXK.Location = new Point(12, 12);
            this.k3HAuM9pXK.Name = "lblSelectDataSource";
            this.k3HAuM9pXK.Size = new Size(0x123, 13);
            this.k3HAuM9pXK.TabIndex = 4;
            this.k3HAuM9pXK.Text = "Select one of the available datasources or create new one:";
            this.TptArs1vP0.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.TptArs1vP0.ExpandedNodes = (List<string>) manager.GetObject("tvDataSources.ExpandedNodes");
            this.TptArs1vP0.HideSelection = false;
            this.TptArs1vP0.ImageIndex = 0;
            this.TptArs1vP0.Location = new Point(12, 0x24);
            this.TptArs1vP0.Name = "tvDataSources";
            this.TptArs1vP0.SelectedImageIndex = 0;
            this.TptArs1vP0.ShowColumns = false;
            this.TptArs1vP0.ShowDataSources = true;
            this.TptArs1vP0.ShowEnabledOnly = true;
            this.TptArs1vP0.ShowNone = false;
            this.TptArs1vP0.ShowParameters = false;
            this.TptArs1vP0.ShowRelations = false;
            this.TptArs1vP0.ShowTotals = false;
            this.TptArs1vP0.ShowVariables = false;
            this.TptArs1vP0.Size = new Size(440, 0xcd);
            this.TptArs1vP0.TabIndex = 3;
            this.TptArs1vP0.AfterSelect += new TreeViewEventHandler(this.RRfAbNmNxY);
            this.sdwAcm21Tl.Controls.Add(this.AL9lYT95o9);
            this.sdwAcm21Tl.Controls.Add(this.mvglAYdLNU);
            this.sdwAcm21Tl.Controls.Add(this.Cg3lZhJ09S);
            this.sdwAcm21Tl.Controls.Add(this.Pinl259rnd);
            this.sdwAcm21Tl.Controls.Add(this.A7RlI5Xqep);
            this.sdwAcm21Tl.Controls.Add(this.PTVlgmBOcZ);
            this.sdwAcm21Tl.Controls.Add(this.xr7lVCjRqG);
            this.sdwAcm21Tl.Controls.Add(this.X0wloxf0W9);
            this.sdwAcm21Tl.Controls.Add(this.LQNlpPSfWC);
            this.sdwAcm21Tl.Controls.Add(this.PrpAJcCIKl);
            this.sdwAcm21Tl.Controls.Add(this.MXaAzmwcEf);
            this.sdwAcm21Tl.Dock = DockStyle.Fill;
            this.sdwAcm21Tl.Location = new Point(0, 0);
            this.sdwAcm21Tl.Name = "panColumns";
            this.sdwAcm21Tl.Size = new Size(0x1d1, 290);
            this.sdwAcm21Tl.TabIndex = 1;
            this.AL9lYT95o9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.AL9lYT95o9.Location = new Point(0xd8, 0xfc);
            this.AL9lYT95o9.Name = "btnColumnDown";
            this.AL9lYT95o9.Size = new Size(0x20, 0x18);
            this.AL9lYT95o9.TabIndex = 4;
            this.AL9lYT95o9.UseVisualStyleBackColor = true;
            this.AL9lYT95o9.Click += new EventHandler(this.cGmAPjQoYA);
            this.mvglAYdLNU.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.mvglAYdLNU.Location = new Point(0xd8, 0xe4);
            this.mvglAYdLNU.Name = "btnColumnUp";
            this.mvglAYdLNU.Size = new Size(0x20, 0x18);
            this.mvglAYdLNU.TabIndex = 4;
            this.mvglAYdLNU.UseVisualStyleBackColor = true;
            this.mvglAYdLNU.Click += new EventHandler(this.fsFA0saN4Z);
            this.Cg3lZhJ09S.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.Cg3lZhJ09S.Location = new Point(0xd8, 160);
            this.Cg3lZhJ09S.Name = "btnRemoveAllColumns";
            this.Cg3lZhJ09S.Size = new Size(0x20, 0x18);
            this.Cg3lZhJ09S.TabIndex = 4;
            this.Cg3lZhJ09S.Text = "<<";
            this.Cg3lZhJ09S.UseVisualStyleBackColor = true;
            this.Cg3lZhJ09S.Click += new EventHandler(this.IwAAmwPxOb);
            this.Pinl259rnd.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.Pinl259rnd.Location = new Point(0xd8, 0x88);
            this.Pinl259rnd.Name = "btnRemoveColumn";
            this.Pinl259rnd.Size = new Size(0x20, 0x18);
            this.Pinl259rnd.TabIndex = 4;
            this.Pinl259rnd.Text = "<";
            this.Pinl259rnd.UseVisualStyleBackColor = true;
            this.Pinl259rnd.Click += new EventHandler(this.BmnAaKNgVE);
            this.A7RlI5Xqep.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.A7RlI5Xqep.Location = new Point(0xd8, 0x58);
            this.A7RlI5Xqep.Name = "btnAddAllColumns";
            this.A7RlI5Xqep.Size = new Size(0x20, 0x18);
            this.A7RlI5Xqep.TabIndex = 4;
            this.A7RlI5Xqep.Text = ">>";
            this.A7RlI5Xqep.UseVisualStyleBackColor = true;
            this.A7RlI5Xqep.Click += new EventHandler(this.HbGAKjw7JG);
            this.PTVlgmBOcZ.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.PTVlgmBOcZ.Location = new Point(0xd8, 0x40);
            this.PTVlgmBOcZ.Name = "btnAddColumn";
            this.PTVlgmBOcZ.Size = new Size(0x20, 0x18);
            this.PTVlgmBOcZ.TabIndex = 4;
            this.PTVlgmBOcZ.Text = ">";
            this.PTVlgmBOcZ.UseVisualStyleBackColor = true;
            this.PTVlgmBOcZ.Click += new EventHandler(this.IFVAqtBt5Q);
            this.xr7lVCjRqG.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.xr7lVCjRqG.AutoSize = true;
            this.xr7lVCjRqG.Location = new Point(260, 0x2c);
            this.xr7lVCjRqG.Name = "lblSelectedColumns";
            this.xr7lVCjRqG.Size = new Size(0x5d, 13);
            this.xr7lVCjRqG.TabIndex = 3;
            this.xr7lVCjRqG.Text = "Selected columns:";
            this.X0wloxf0W9.AutoSize = true;
            this.X0wloxf0W9.Location = new Point(12, 0x2c);
            this.X0wloxf0W9.Name = "lblAvailableColumns";
            this.X0wloxf0W9.Size = new Size(0x5f, 13);
            this.X0wloxf0W9.TabIndex = 3;
            this.X0wloxf0W9.Text = "Available columns:";
            this.LQNlpPSfWC.Anchor = AnchorStyles.Right | AnchorStyles.Bottom | AnchorStyles.Top;
            this.LQNlpPSfWC.HideSelection = false;
            this.LQNlpPSfWC.Location = new Point(260, 0x40);
            this.LQNlpPSfWC.Name = "lvSelectedColumns";
            this.LQNlpPSfWC.Size = new Size(0xc0, 0xd5);
            this.LQNlpPSfWC.TabIndex = 2;
            this.LQNlpPSfWC.UseCompatibleStateImageBehavior = false;
            this.LQNlpPSfWC.View = View.List;
            this.LQNlpPSfWC.SelectedIndexChanged += new EventHandler(this.OdQADBrHjZ);
            this.PrpAJcCIKl.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.PrpAJcCIKl.HideSelection = false;
            this.PrpAJcCIKl.Location = new Point(12, 0x40);
            this.PrpAJcCIKl.Name = "lvAvailableColumns";
            this.PrpAJcCIKl.Size = new Size(0xc0, 0xd5);
            this.PrpAJcCIKl.TabIndex = 2;
            this.PrpAJcCIKl.UseCompatibleStateImageBehavior = false;
            this.PrpAJcCIKl.View = View.List;
            this.PrpAJcCIKl.SelectedIndexChanged += new EventHandler(this.a8YAFf7BGP);
            this.MXaAzmwcEf.AutoSize = true;
            this.MXaAzmwcEf.Font = new Font("Tahoma", 8f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.MXaAzmwcEf.Location = new Point(12, 12);
            this.MXaAzmwcEf.Name = "lblSelectColumns";
            this.MXaAzmwcEf.Size = new Size(0x10f, 13);
            this.MXaAzmwcEf.TabIndex = 1;
            this.MXaAzmwcEf.Text = "Select data columns that you want to show in a report.";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1d1, 0x193);
            base.Name = "BaseReportWizardForm";
            this.Text = "Standard Report Wizard";
            base.NCBAt3fSMb.ResumeLayout(false);
            base.NCBAt3fSMb.PerformLayout();
            ((ISupportInitialize) base.J7BACWRMg1).EndInit();
            base.xkFAjmZNWu.ResumeLayout(false);
            base.PofA3nfX37.ResumeLayout(false);
            this.Kq8AB60r1k.ResumeLayout(false);
            this.Kq8AB60r1k.PerformLayout();
            this.sdwAcm21Tl.ResumeLayout(false);
            this.sdwAcm21Tl.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fAxAhRDqp9()
        {
            this.PTVlgmBOcZ.Enabled = this.PrpAJcCIKl.SelectedItems.Count > 0;
            this.Pinl259rnd.Enabled = this.LQNlpPSfWC.SelectedItems.Count > 0;
            this.A7RlI5Xqep.Enabled = this.PrpAJcCIKl.Items.Count > 0;
            this.Cg3lZhJ09S.Enabled = this.LQNlpPSfWC.Items.Count > 0;
            base.f5QA9vD80B.Enabled = this.LQNlpPSfWC.Items.Count > 0;
            bool flag = this.LQNlpPSfWC.SelectedItems.Count == 1;
            this.mvglAYdLNU.Enabled = flag;
            this.AL9lYT95o9.Enabled = flag;
            if (flag)
            {
                if (this.LQNlpPSfWC.SelectedIndices[0] == 0)
                {
                    this.mvglAYdLNU.Enabled = false;
                }
                if (this.LQNlpPSfWC.SelectedIndices[0] == (this.LQNlpPSfWC.Items.Count - 1))
                {
                    this.AL9lYT95o9.Enabled = false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fsFA0saN4Z(object  , EventArgs  )
        {
            ListViewItem item = this.LQNlpPSfWC.SelectedItems[0];
            int index = item.Index;
            this.LQNlpPSfWC.Items.Remove(item);
            this.LQNlpPSfWC.Items.Insert(index - 1, item);
            item.Selected = true;
            this.ColumnsChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HbGAKjw7JG(object  , EventArgs  )
        {
            while (this.PrpAJcCIKl.Items.Count > 0)
            {
                ListViewItem item = this.PrpAJcCIKl.Items[0];
                this.PrpAJcCIKl.Items.Remove(item);
                this.LQNlpPSfWC.Items.Add(item);
            }
            this.ColumnsChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IFVAqtBt5Q(object  , EventArgs  )
        {
            int index = 0;
            while (this.PrpAJcCIKl.SelectedItems.Count > 0)
            {
                ListViewItem item = this.PrpAJcCIKl.SelectedItems[0];
                index = item.Index;
                this.PrpAJcCIKl.Items.Remove(item);
                this.LQNlpPSfWC.Items.Add(item);
                item.Selected = false;
            }
            if (index >= this.PrpAJcCIKl.Items.Count)
            {
                index = this.PrpAJcCIKl.Items.Count - 1;
            }
            if (index < 0)
            {
                index = 0;
            }
            if (index < this.PrpAJcCIKl.Items.Count)
            {
                this.PrpAJcCIKl.Items[index].Selected = true;
            }
            this.ColumnsChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void InitWizard(FastReport.Report  )
        {
            this.sIlAdoFIuN =  ;
            this.VisiblePanelIndex = 0;
            this.PrpAJcCIKl.SmallImageList = Res.GetImages();
            this.LQNlpPSfWC.SmallImageList = Res.GetImages();
            this.pltAyI3rDN.Enabled = !Config.DesignerSettings.Restrictions.DontCreateData;
            this.lwZAWKemOP();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IwAAmwPxOb(object  , EventArgs  )
        {
            while (this.LQNlpPSfWC.Items.Count > 0)
            {
                ListViewItem item = this.LQNlpPSfWC.Items[0];
                this.LQNlpPSfWC.Items.Remove(item);
                this.PrpAJcCIKl.Items.Add(item);
            }
            this.ColumnsChanged();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IXWAwEUe0H()
        {
            this.PrpAJcCIKl.Items.Clear();
            this.LQNlpPSfWC.Items.Clear();
            if (this.DataSource != null)
            {
                foreach (Column column in this.DataSource.Columns)
                {
                    ListViewItem item = this.PrpAJcCIKl.Items.Add(column.Alias, column.dNEhobwCZa());
                    item.Tag = column;
                }
            }
            if (this.PrpAJcCIKl.Items.Count > 0)
            {
                this.PrpAJcCIKl.Items[0].Selected = true;
            }
            this.fAxAhRDqp9();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,BaseReportWizard");
            this.Kq8AB60r1k.Text = res.Get("SelectDataSourcePage");
            this.k3HAuM9pXK.Text = res.Get("SelectDataSource");
            this.pltAyI3rDN.Text = res.Get("CreateNewDatasource");
            this.sdwAcm21Tl.Text = res.Get("SelectColumnsPage");
            this.MXaAzmwcEf.Text = res.Get("SelectColumns");
            this.X0wloxf0W9.Text = res.Get("AvailableColumns");
            this.xr7lVCjRqG.Text = res.Get("SelectedColumns");
            this.mvglAYdLNU.Image = Res.GetImage(0xd0);
            this.AL9lYT95o9.Image = Res.GetImage(0xd1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lwZAWKemOP()
        {
            foreach (Base base2 in this.sIlAdoFIuN.Dictionary.AllObjects)
            {
                if (base2 is DataSourceBase)
                {
                    (base2 as DataSourceBase).Enabled = true;
                }
            }
            this.TptArs1vP0.CreateNodes(this.sIlAdoFIuN.Dictionary);
            if (this.TptArs1vP0.Nodes.Count > 0)
            {
                this.TptArs1vP0.SelectedNode = this.TptArs1vP0.Nodes[0];
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OdQADBrHjZ(object  , EventArgs  )
        {
            this.fAxAhRDqp9();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RRfAbNmNxY(object  , TreeViewEventArgs  )
        {
            this.IXWAwEUe0H();
            base.f5QA9vD80B.Enabled = !ReferenceEquals(this.DataSource, null);
        }

        public FastReport.Report Report =>
            this.sIlAdoFIuN;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataSourceBase DataSource =>
            (this.TptArs1vP0.SelectedNode == null) ? null : (this.TptArs1vP0.SelectedNode.Tag as DataSourceBase);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Column> SelectedColumns
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                List<Column> list = new List<Column>();
                foreach (ListViewItem item in this.LQNlpPSfWC.Items)
                {
                    list.Add(item.Tag as Column);
                }
                return list;
            }
        }

        public override int VisiblePanelIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.VisiblePanelIndex;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.VisiblePanelIndex = value;
                if (value == 1)
                {
                    this.fAxAhRDqp9();
                }
            }
        }
    }
}

