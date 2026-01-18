namespace ModmpPA2fBRVaYmgeGH
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using nwV2t3b72kGcqBS23p;
    using ORHOkkHwjWkIqZa3x5e;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class qxfwFPAfQC6OAwL3RXj : LBme08jQSO1lXNR03Q
    {
        private IContainer a792GKEDq5K;
        private TextBox tgL2GaS5IZR;
        private Label JI62Gm30AtK;
        private TextBox fdD2G0d1hV5;
        private Button KWi2GPxZGhe;
        private Label rYW2GHrI34f;
        private SplitContainer oIe2Gx4hAOG;
        private ToolStrip EQH2GfZ8nfp;
        private ToolStripButton EQP2GQru0jK;
        private wU9gMoHofwQfPUKlBtk HkG2GdbuZrl;
        private TreeView IMa2G68yYoN;
        private ToolStripButton mV92GBK86QV;
        private Label rVx2Gyhik8X;
        private ToolStripButton yor2GuTeeaH;
        private Panel hHE2GrQKyae;
        private Panel RnG2Gclkx0v;
        private Panel BoU2GJYhcGN;
        private Label xPp2GzjJ63v;
        private Panel dqI23ZubX6a;
        private SplitContainer tDS232Hrr1j;
        private TreeView PWu23IlhnWi;
        private ToolStrip pIs23gvMt8x;
        private ToolStripButton yrB23VTwtC8;
        private ToolStripButton SX523oJtCH5;
        private ToolStripButton reJ23phG3bw;
        private wU9gMoHofwQfPUKlBtk xus23YO1ZnK;
        private ToolStripButton iwl23A1Mnio;
        private TableDataSource JYA23lV1Hcu;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public qxfwFPAfQC6OAwL3RXj(TableDataSource  )
        {
            this.JYA23lV1Hcu =  ;
            this.qKM2GNtAK50();
            this.Localize();
            this.RGb2GFTBEDA();
            Config.RestoreFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aAH2GqOvU8W(object  , FormClosedEventArgs  )
        {
            Config.SaveFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aRX2GRrYi3b(object  , EventArgs  )
        {
            if (this.PWu23IlhnWi.SelectedNode != null)
            {
                Base tag = this.PWu23IlhnWi.SelectedNode.Tag as Base;
                if (tag != null)
                {
                    int index = this.JYA23lV1Hcu.Parameters.IndexOf(tag);
                    this.JYA23lV1Hcu.Parameters.RemoveAt(index);
                    this.JYA23lV1Hcu.Parameters.Insert(index + 1, tag);
                    this.qUS2GwV2CIe(tag);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CJL2GeDc3X6(object  , PropertyValueChangedEventArgs  )
        {
            if ((this.PWu23IlhnWi.SelectedNode != null) && (this.PWu23IlhnWi.SelectedNode.Tag is CommandParameter))
            {
                this.PWu23IlhnWi.SelectedNode.Text = (this.PWu23IlhnWi.SelectedNode.Tag as CommandParameter).Name;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d8O2GtYxw8q(object  , EventArgs  )
        {
            if (this.PWu23IlhnWi.SelectedNode != null)
            {
                Base tag = this.PWu23IlhnWi.SelectedNode.Tag as Base;
                if (tag != null)
                {
                    int index = this.JYA23lV1Hcu.Parameters.IndexOf(tag);
                    this.JYA23lV1Hcu.Parameters.RemoveAt(index);
                    this.JYA23lV1Hcu.Parameters.Insert(index - 1, tag);
                    this.qUS2GwV2CIe(tag);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.a792GKEDq5K != null))
            {
                this.a792GKEDq5K.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void joI2GCRBFJP(object  , KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Delete)
            {
                this.UfP2GsWNux8(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jWE2GLJ4sqD(object  , EventArgs  )
        {
            using (DataConnectionBase base2 = Activator.CreateInstance(this.JYA23lV1Hcu.Connection.GetType()) as DataConnectionBase)
            {
                base2.Assign(this.JYA23lV1Hcu.Connection);
                if (Config.DesignerSettings.ApplicationConnection != null)
                {
                    base2.ConnectionString = Config.DesignerSettings.ApplicationConnection.ConnectionString;
                }
                CustomQueryBuilderEventArgs args = new CustomQueryBuilderEventArgs(base2, this.fdD2G0d1hV5.Text);
                Config.DesignerSettings.iSOmHQaMdU(this, args);
                this.fdD2G0d1hV5.Text = args.SQL;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kvw2GU1QTuM(object  , EventArgs  )
        {
            if (this.IMa2G68yYoN.SelectedNode != null)
            {
                Base tag = this.IMa2G68yYoN.SelectedNode.Tag as Base;
                if (tag != null)
                {
                    this.HkG2GdbuZrl.SelectedObject = null;
                    tag.Dispose();
                    this.oee2GhkYPKg(null);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LFe2G9W1SX6(object  , KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Delete)
            {
                this.kvw2GU1QTuM(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,QueryWizard");
            this.Text = res.Get("");
            this.hHE2GrQKyae.Text = res.Get("Page1");
            this.RnG2Gclkx0v.Text = res.Get("Page2");
            this.dqI23ZubX6a.Text = res.Get("Page3");
            this.BoU2GJYhcGN.Text = res.Get("Page4");
            this.JI62Gm30AtK.Text = res.Get("SetName");
            this.xPp2GzjJ63v.Text = res.Get("NameHint");
            this.rYW2GHrI34f.Text = res.Get("WhatData");
            this.rVx2Gyhik8X.Text = res.Get("TypeSql");
            this.KWi2GPxZGhe.Text = res.Get("QueryBuilder");
            this.iwl23A1Mnio.Text = res.Get("AddParameter");
            this.yrB23VTwtC8.Text = res.Get("Delete");
            this.EQP2GQru0jK.Text = res.Get("Refresh");
            this.mV92GBK86QV.Text = res.Get("AddColumn");
            this.yor2GuTeeaH.Text = res.Get("Delete");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nco2Gb7s4q7(object  , PropertyValueChangedEventArgs  )
        {
            if ((this.IMa2G68yYoN.SelectedNode != null) && (this.IMa2G68yYoN.SelectedNode.Tag is Column))
            {
                this.IMa2G68yYoN.SelectedNode.Text = (this.IMa2G68yYoN.SelectedNode.Tag as Column).Alias;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oee2GhkYPKg(Base  )
        {
            this.IMa2G68yYoN.BeginUpdate();
            this.IMa2G68yYoN.Nodes.Clear();
            this.JYA23lV1Hcu.InitSchema();
            foreach (Column column in this.JYA23lV1Hcu.Columns)
            {
                TreeNode node = this.IMa2G68yYoN.Nodes.Add(column.Alias);
                node.Tag = column;
                node.ImageIndex = column.dNEhobwCZa();
                node.SelectedImageIndex = node.ImageIndex;
                if (ReferenceEquals(column,  ))
                {
                    this.IMa2G68yYoN.SelectedNode = node;
                }
            }
            if ((  == null) && (this.IMa2G68yYoN.Nodes.Count > 0))
            {
                this.IMa2G68yYoN.SelectedNode = this.IMa2G68yYoN.Nodes[0];
            }
            this.IMa2G68yYoN.EndUpdate();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qKM2GNtAK50()
        {
            this.tgL2GaS5IZR = new TextBox();
            this.JI62Gm30AtK = new Label();
            this.rVx2Gyhik8X = new Label();
            this.fdD2G0d1hV5 = new TextBox();
            this.KWi2GPxZGhe = new Button();
            this.rYW2GHrI34f = new Label();
            this.oIe2Gx4hAOG = new SplitContainer();
            this.IMa2G68yYoN = new TreeView();
            this.EQH2GfZ8nfp = new ToolStrip();
            this.EQP2GQru0jK = new ToolStripButton();
            this.mV92GBK86QV = new ToolStripButton();
            this.yor2GuTeeaH = new ToolStripButton();
            this.HkG2GdbuZrl = new wU9gMoHofwQfPUKlBtk();
            this.hHE2GrQKyae = new Panel();
            this.xPp2GzjJ63v = new Label();
            this.RnG2Gclkx0v = new Panel();
            this.BoU2GJYhcGN = new Panel();
            this.dqI23ZubX6a = new Panel();
            this.tDS232Hrr1j = new SplitContainer();
            this.PWu23IlhnWi = new TreeView();
            this.pIs23gvMt8x = new ToolStrip();
            this.iwl23A1Mnio = new ToolStripButton();
            this.yrB23VTwtC8 = new ToolStripButton();
            this.SX523oJtCH5 = new ToolStripButton();
            this.reJ23phG3bw = new ToolStripButton();
            this.xus23YO1ZnK = new wU9gMoHofwQfPUKlBtk();
            base.NCBAt3fSMb.SuspendLayout();
            ((ISupportInitialize) base.J7BACWRMg1).BeginInit();
            base.xkFAjmZNWu.SuspendLayout();
            base.PofA3nfX37.SuspendLayout();
            this.oIe2Gx4hAOG.Panel1.SuspendLayout();
            this.oIe2Gx4hAOG.Panel2.SuspendLayout();
            this.oIe2Gx4hAOG.SuspendLayout();
            this.EQH2GfZ8nfp.SuspendLayout();
            this.hHE2GrQKyae.SuspendLayout();
            this.RnG2Gclkx0v.SuspendLayout();
            this.BoU2GJYhcGN.SuspendLayout();
            this.dqI23ZubX6a.SuspendLayout();
            this.tDS232Hrr1j.Panel1.SuspendLayout();
            this.tDS232Hrr1j.Panel2.SuspendLayout();
            this.tDS232Hrr1j.SuspendLayout();
            this.pIs23gvMt8x.SuspendLayout();
            base.SuspendLayout();
            base.NCBAt3fSMb.Size = new Size(0x1ba, 0x44);
            base.J7BACWRMg1.Location = new Point(0x16b, 8);
            base.xkFAjmZNWu.Location = new Point(0, 0x163);
            base.xkFAjmZNWu.Size = new Size(0x1ba, 0x2d);
            base.uPUAEXNtQA.Location = new Point(0x164, 12);
            base.gGBAUeluIe.Location = new Point(0x110, 12);
            base.f5QA9vD80B.Location = new Point(0xbc, 12);
            base.QUvAGJNhEE.Location = new Point(0x68, 12);
            base.PofA3nfX37.Controls.Add(this.hHE2GrQKyae);
            base.PofA3nfX37.Controls.Add(this.RnG2Gclkx0v);
            base.PofA3nfX37.Controls.Add(this.dqI23ZubX6a);
            base.PofA3nfX37.Controls.Add(this.BoU2GJYhcGN);
            base.PofA3nfX37.Size = new Size(0x1ba, 0x11f);
            this.tgL2GaS5IZR.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.tgL2GaS5IZR.Location = new Point(12, 0x3e);
            this.tgL2GaS5IZR.Name = "tbName";
            this.tgL2GaS5IZR.Size = new Size(0x1a2, 20);
            this.tgL2GaS5IZR.TabIndex = 2;
            this.JI62Gm30AtK.AutoSize = true;
            this.JI62Gm30AtK.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.JI62Gm30AtK.Location = new Point(12, 14);
            this.JI62Gm30AtK.Name = "lblSetName";
            this.JI62Gm30AtK.Size = new Size(0xc1, 13);
            this.JI62Gm30AtK.TabIndex = 4;
            this.JI62Gm30AtK.Text = "Set the name of the table object.";
            this.rVx2Gyhik8X.AutoSize = true;
            this.rVx2Gyhik8X.Location = new Point(12, 0x26);
            this.rVx2Gyhik8X.Name = "lblTypeSql";
            this.rVx2Gyhik8X.Size = new Size(0x144, 13);
            this.rVx2Gyhik8X.TabIndex = 3;
            this.rVx2Gyhik8X.Text = "Type your SQL statement or use the Query Builder to construct it.";
            this.fdD2G0d1hV5.AcceptsReturn = true;
            this.fdD2G0d1hV5.AcceptsTab = true;
            this.fdD2G0d1hV5.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.fdD2G0d1hV5.Location = new Point(12, 0x3e);
            this.fdD2G0d1hV5.MaxLength = 0xf4240;
            this.fdD2G0d1hV5.Multiline = true;
            this.fdD2G0d1hV5.Name = "tbSql";
            this.fdD2G0d1hV5.ScrollBars = ScrollBars.Vertical;
            this.fdD2G0d1hV5.Size = new Size(0x1a2, 0xb2);
            this.fdD2G0d1hV5.TabIndex = 2;
            this.KWi2GPxZGhe.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.KWi2GPxZGhe.AutoSize = true;
            this.KWi2GPxZGhe.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.KWi2GPxZGhe.Location = new Point(0x152, 0xfc);
            this.KWi2GPxZGhe.Name = "btnQueryBuilder";
            this.KWi2GPxZGhe.Size = new Size(0x5e, 0x17);
            this.KWi2GPxZGhe.TabIndex = 1;
            this.KWi2GPxZGhe.Text = "Query builder...";
            this.KWi2GPxZGhe.UseVisualStyleBackColor = true;
            this.KWi2GPxZGhe.Click += new EventHandler(this.jWE2GLJ4sqD);
            this.rYW2GHrI34f.AutoSize = true;
            this.rYW2GHrI34f.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.rYW2GHrI34f.Location = new Point(12, 14);
            this.rYW2GHrI34f.Name = "lblWhatData";
            this.rYW2GHrI34f.Size = new Size(0xf9, 13);
            this.rYW2GHrI34f.TabIndex = 0;
            this.rYW2GHrI34f.Text = "What data should be loaded into the table?";
            this.oIe2Gx4hAOG.Dock = DockStyle.Fill;
            this.oIe2Gx4hAOG.Location = new Point(0, 0);
            this.oIe2Gx4hAOG.Name = "splitContainer1";
            this.oIe2Gx4hAOG.Panel1.Controls.Add(this.IMa2G68yYoN);
            this.oIe2Gx4hAOG.Panel1.Controls.Add(this.EQH2GfZ8nfp);
            this.oIe2Gx4hAOG.Panel1.Padding = new Padding(12, 13, 0, 12);
            this.oIe2Gx4hAOG.Panel2.Controls.Add(this.HkG2GdbuZrl);
            this.oIe2Gx4hAOG.Panel2.Padding = new Padding(0, 12, 12, 12);
            this.oIe2Gx4hAOG.Size = new Size(0x1ba, 0x11f);
            this.oIe2Gx4hAOG.SplitterDistance = 0xdf;
            this.oIe2Gx4hAOG.TabIndex = 0;
            this.IMa2G68yYoN.Dock = DockStyle.Fill;
            this.IMa2G68yYoN.HideSelection = false;
            this.IMa2G68yYoN.Location = new Point(12, 0x26);
            this.IMa2G68yYoN.Name = "tvColumns";
            this.IMa2G68yYoN.ShowLines = false;
            this.IMa2G68yYoN.ShowRootLines = false;
            this.IMa2G68yYoN.Size = new Size(0xd3, 0xed);
            this.IMa2G68yYoN.TabIndex = 1;
            this.IMa2G68yYoN.AfterSelect += new TreeViewEventHandler(this.yko2GWcuVHe);
            this.IMa2G68yYoN.KeyDown += new KeyEventHandler(this.LFe2G9W1SX6);
            ToolStripItem[] toolStripItems = new ToolStripItem[] { this.EQP2GQru0jK, this.mV92GBK86QV, this.yor2GuTeeaH };
            this.EQH2GfZ8nfp.Items.AddRange(toolStripItems);
            this.EQH2GfZ8nfp.Location = new Point(12, 13);
            this.EQH2GfZ8nfp.Name = "tsColumns";
            this.EQH2GfZ8nfp.Size = new Size(0xd3, 0x19);
            this.EQH2GfZ8nfp.TabIndex = 0;
            this.EQH2GfZ8nfp.Text = "toolStrip1";
            this.EQP2GQru0jK.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.EQP2GQru0jK.ImageTransparentColor = Color.Magenta;
            this.EQP2GQru0jK.Name = "btnRefreshColumns";
            this.EQP2GQru0jK.Size = new Size(0x17, 0x16);
            this.EQP2GQru0jK.Click += new EventHandler(this.tRg2GjeJArI);
            this.mV92GBK86QV.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.mV92GBK86QV.ImageTransparentColor = Color.Magenta;
            this.mV92GBK86QV.Name = "btnAddColumn";
            this.mV92GBK86QV.Size = new Size(0x17, 0x16);
            this.mV92GBK86QV.Click += new EventHandler(this.tCj2GEj7J5d);
            this.yor2GuTeeaH.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.yor2GuTeeaH.ImageTransparentColor = Color.Magenta;
            this.yor2GuTeeaH.Name = "btnDeleteColumn";
            this.yor2GuTeeaH.Size = new Size(0x17, 0x16);
            this.yor2GuTeeaH.Click += new EventHandler(this.kvw2GU1QTuM);
            this.HkG2GdbuZrl.CommandsActiveLinkColor = SystemColors.ActiveCaption;
            this.HkG2GdbuZrl.CommandsDisabledLinkColor = SystemColors.ControlDark;
            this.HkG2GdbuZrl.CommandsLinkColor = SystemColors.ActiveCaption;
            this.HkG2GdbuZrl.Dock = DockStyle.Fill;
            this.HkG2GdbuZrl.LineColor = SystemColors.Control;
            this.HkG2GdbuZrl.Location = new Point(0, 12);
            this.HkG2GdbuZrl.Name = "pgColumnProperties";
            this.HkG2GdbuZrl.PropertySort = PropertySort.Alphabetical;
            this.HkG2GdbuZrl.Size = new Size(0xcb, 0x107);
            this.HkG2GdbuZrl.TabIndex = 0;
            this.HkG2GdbuZrl.PropertyValueChanged += new PropertyValueChangedEventHandler(this.nco2Gb7s4q7);
            this.hHE2GrQKyae.Controls.Add(this.xPp2GzjJ63v);
            this.hHE2GrQKyae.Controls.Add(this.JI62Gm30AtK);
            this.hHE2GrQKyae.Controls.Add(this.tgL2GaS5IZR);
            this.hHE2GrQKyae.Dock = DockStyle.Fill;
            this.hHE2GrQKyae.Location = new Point(0, 0);
            this.hHE2GrQKyae.Name = "pnName";
            this.hHE2GrQKyae.Size = new Size(0x1ba, 0x11f);
            this.hHE2GrQKyae.TabIndex = 0;
            this.xPp2GzjJ63v.AutoSize = true;
            this.xPp2GzjJ63v.Location = new Point(12, 0x26);
            this.xPp2GzjJ63v.Name = "lblNameHint";
            this.xPp2GzjJ63v.Size = new Size(0xf2, 13);
            this.xPp2GzjJ63v.TabIndex = 5;
            this.xPp2GzjJ63v.Text = "This name will be displayed in the \"Data\" window.";
            this.RnG2Gclkx0v.Controls.Add(this.rVx2Gyhik8X);
            this.RnG2Gclkx0v.Controls.Add(this.rYW2GHrI34f);
            this.RnG2Gclkx0v.Controls.Add(this.fdD2G0d1hV5);
            this.RnG2Gclkx0v.Controls.Add(this.KWi2GPxZGhe);
            this.RnG2Gclkx0v.Dock = DockStyle.Fill;
            this.RnG2Gclkx0v.Location = new Point(0, 0);
            this.RnG2Gclkx0v.Name = "pnSql";
            this.RnG2Gclkx0v.Size = new Size(0x1ba, 0x11f);
            this.RnG2Gclkx0v.TabIndex = 1;
            this.BoU2GJYhcGN.Controls.Add(this.oIe2Gx4hAOG);
            this.BoU2GJYhcGN.Dock = DockStyle.Fill;
            this.BoU2GJYhcGN.Location = new Point(0, 0);
            this.BoU2GJYhcGN.Name = "pnColumns";
            this.BoU2GJYhcGN.Size = new Size(0x1ba, 0x11f);
            this.BoU2GJYhcGN.TabIndex = 2;
            this.dqI23ZubX6a.Controls.Add(this.tDS232Hrr1j);
            this.dqI23ZubX6a.Dock = DockStyle.Fill;
            this.dqI23ZubX6a.Location = new Point(0, 0);
            this.dqI23ZubX6a.Name = "pnParameters";
            this.dqI23ZubX6a.Size = new Size(0x1ba, 0x11f);
            this.dqI23ZubX6a.TabIndex = 3;
            this.tDS232Hrr1j.Dock = DockStyle.Fill;
            this.tDS232Hrr1j.Location = new Point(0, 0);
            this.tDS232Hrr1j.Name = "splitContainer2";
            this.tDS232Hrr1j.Panel1.Controls.Add(this.PWu23IlhnWi);
            this.tDS232Hrr1j.Panel1.Controls.Add(this.pIs23gvMt8x);
            this.tDS232Hrr1j.Panel1.Padding = new Padding(12, 13, 0, 12);
            this.tDS232Hrr1j.Panel2.Controls.Add(this.xus23YO1ZnK);
            this.tDS232Hrr1j.Panel2.Padding = new Padding(0, 12, 12, 12);
            this.tDS232Hrr1j.Size = new Size(0x1ba, 0x11f);
            this.tDS232Hrr1j.SplitterDistance = 0xdf;
            this.tDS232Hrr1j.TabIndex = 1;
            this.PWu23IlhnWi.Dock = DockStyle.Fill;
            this.PWu23IlhnWi.HideSelection = false;
            this.PWu23IlhnWi.Location = new Point(12, 0x26);
            this.PWu23IlhnWi.Name = "tvParameters";
            this.PWu23IlhnWi.ShowLines = false;
            this.PWu23IlhnWi.ShowRootLines = false;
            this.PWu23IlhnWi.Size = new Size(0xd3, 0xed);
            this.PWu23IlhnWi.TabIndex = 1;
            this.PWu23IlhnWi.AfterSelect += new TreeViewEventHandler(this.Yh22GGmNCs7);
            this.PWu23IlhnWi.KeyDown += new KeyEventHandler(this.joI2GCRBFJP);
            ToolStripItem[] itemArray2 = new ToolStripItem[] { this.iwl23A1Mnio, this.yrB23VTwtC8, this.SX523oJtCH5, this.reJ23phG3bw };
            this.pIs23gvMt8x.Items.AddRange(itemArray2);
            this.pIs23gvMt8x.Location = new Point(12, 13);
            this.pIs23gvMt8x.Name = "tsParameters";
            this.pIs23gvMt8x.Size = new Size(0xd3, 0x19);
            this.pIs23gvMt8x.TabIndex = 0;
            this.pIs23gvMt8x.Text = "toolStrip1";
            this.iwl23A1Mnio.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.iwl23A1Mnio.ImageTransparentColor = Color.Magenta;
            this.iwl23A1Mnio.Name = "btnAddParameter";
            this.iwl23A1Mnio.Size = new Size(0x17, 0x16);
            this.iwl23A1Mnio.Click += new EventHandler(this.REp2GT4nSud);
            this.yrB23VTwtC8.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.yrB23VTwtC8.ImageTransparentColor = Color.Magenta;
            this.yrB23VTwtC8.Name = "btnDeleteParameter";
            this.yrB23VTwtC8.Size = new Size(0x17, 0x16);
            this.yrB23VTwtC8.Click += new EventHandler(this.UfP2GsWNux8);
            this.SX523oJtCH5.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.SX523oJtCH5.ImageTransparentColor = Color.Magenta;
            this.SX523oJtCH5.Name = "btnParameterUp";
            this.SX523oJtCH5.Size = new Size(0x17, 0x16);
            this.SX523oJtCH5.Click += new EventHandler(this.d8O2GtYxw8q);
            this.reJ23phG3bw.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.reJ23phG3bw.ImageTransparentColor = Color.Magenta;
            this.reJ23phG3bw.Name = "btnParameterDown";
            this.reJ23phG3bw.Size = new Size(0x17, 0x16);
            this.reJ23phG3bw.Click += new EventHandler(this.aRX2GRrYi3b);
            this.xus23YO1ZnK.CommandsActiveLinkColor = SystemColors.ActiveCaption;
            this.xus23YO1ZnK.CommandsDisabledLinkColor = SystemColors.ControlDark;
            this.xus23YO1ZnK.CommandsLinkColor = SystemColors.ActiveCaption;
            this.xus23YO1ZnK.Dock = DockStyle.Fill;
            this.xus23YO1ZnK.LineColor = SystemColors.Control;
            this.xus23YO1ZnK.Location = new Point(0, 12);
            this.xus23YO1ZnK.Name = "pgParamProperties";
            this.xus23YO1ZnK.PropertySort = PropertySort.Alphabetical;
            this.xus23YO1ZnK.Size = new Size(0xcb, 0x107);
            this.xus23YO1ZnK.TabIndex = 0;
            this.xus23YO1ZnK.PropertyValueChanged += new PropertyValueChangedEventHandler(this.CJL2GeDc3X6);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1ba, 400);
            this.MinimumSize = new Size(450, 430);
            base.Name = "QueryWizardForm";
            this.Text = "Table";
            base.Shown += new EventHandler(this.wBi2GDF6yvc);
            base.FormClosed += new FormClosedEventHandler(this.aAH2GqOvU8W);
            base.NCBAt3fSMb.ResumeLayout(false);
            base.NCBAt3fSMb.PerformLayout();
            ((ISupportInitialize) base.J7BACWRMg1).EndInit();
            base.xkFAjmZNWu.ResumeLayout(false);
            base.PofA3nfX37.ResumeLayout(false);
            this.oIe2Gx4hAOG.Panel1.ResumeLayout(false);
            this.oIe2Gx4hAOG.Panel1.PerformLayout();
            this.oIe2Gx4hAOG.Panel2.ResumeLayout(false);
            this.oIe2Gx4hAOG.ResumeLayout(false);
            this.EQH2GfZ8nfp.ResumeLayout(false);
            this.EQH2GfZ8nfp.PerformLayout();
            this.hHE2GrQKyae.ResumeLayout(false);
            this.hHE2GrQKyae.PerformLayout();
            this.RnG2Gclkx0v.ResumeLayout(false);
            this.RnG2Gclkx0v.PerformLayout();
            this.BoU2GJYhcGN.ResumeLayout(false);
            this.dqI23ZubX6a.ResumeLayout(false);
            this.tDS232Hrr1j.Panel1.ResumeLayout(false);
            this.tDS232Hrr1j.Panel1.PerformLayout();
            this.tDS232Hrr1j.Panel2.ResumeLayout(false);
            this.tDS232Hrr1j.ResumeLayout(false);
            this.pIs23gvMt8x.ResumeLayout(false);
            this.pIs23gvMt8x.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qUS2GwV2CIe(Base  )
        {
            this.PWu23IlhnWi.BeginUpdate();
            this.PWu23IlhnWi.Nodes.Clear();
            foreach (CommandParameter parameter in this.JYA23lV1Hcu.Parameters)
            {
                TreeNode node = this.PWu23IlhnWi.Nodes.Add(parameter.Name);
                node.Tag = parameter;
                node.ImageIndex = 0xe7;
                node.SelectedImageIndex = node.ImageIndex;
                if (ReferenceEquals(parameter,  ))
                {
                    this.PWu23IlhnWi.SelectedNode = node;
                }
            }
            if ((  == null) && (this.PWu23IlhnWi.Nodes.Count > 0))
            {
                this.PWu23IlhnWi.SelectedNode = this.PWu23IlhnWi.Nodes[0];
            }
            this.PWu23IlhnWi.EndUpdate();
            this.Yxs2G3xhTil();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void REp2GT4nSud(object  , EventArgs  )
        {
            CommandParameter parameter = new CommandParameter {
                Name = this.JYA23lV1Hcu.Parameters.CreateUniqueName("Parameter"),
                DataType = this.JYA23lV1Hcu.Connection.GetDefaultParameterType()
            };
            this.JYA23lV1Hcu.Parameters.Add(parameter);
            this.qUS2GwV2CIe(parameter);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RGb2GFTBEDA()
        {
            this.VisiblePanelIndex = 0;
            base.J7BACWRMg1.Image = ResourceLoader.GetBitmap("querywizard.png");
            this.PWu23IlhnWi.ImageList = Res.GetImages();
            this.IMa2G68yYoN.ImageList = Res.GetImages();
            this.iwl23A1Mnio.Image = Res.GetImage(0x38);
            this.yrB23VTwtC8.Image = Res.GetImage(0x33);
            this.SX523oJtCH5.Image = Res.GetImage(0xd0);
            this.reJ23phG3bw.Image = Res.GetImage(0xd1);
            this.EQP2GQru0jK.Image = Res.GetImage(0xe8);
            this.mV92GBK86QV.Image = Res.GetImage(0x37);
            this.yor2GuTeeaH.Image = Res.GetImage(0x33);
            this.pIs23gvMt8x.Renderer = Config.DesignerSettings.ToolStripRenderer;
            this.EQH2GfZ8nfp.Renderer = Config.DesignerSettings.ToolStripRenderer;
            this.tgL2GaS5IZR.Text = this.JYA23lV1Hcu.Alias;
            this.fdD2G0d1hV5.Text = this.JYA23lV1Hcu.SelectCommand;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tCj2GEj7J5d(object  , EventArgs  )
        {
            Column column = new Column {
                Name = this.JYA23lV1Hcu.Columns.CreateUniqueName("Column")
            };
            column.Alias = this.JYA23lV1Hcu.Columns.CreateUniqueAlias(column.Alias);
            column.Calculated = true;
            this.JYA23lV1Hcu.Columns.Add(column);
            this.oee2GhkYPKg(column);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tRg2GjeJArI(object  , EventArgs  )
        {
            this.JYA23lV1Hcu.lXJIZoi7EKc(true);
            this.oee2GhkYPKg(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UfP2GsWNux8(object  , EventArgs  )
        {
            if (this.PWu23IlhnWi.SelectedNode != null)
            {
                Base tag = this.PWu23IlhnWi.SelectedNode.Tag as Base;
                if (tag != null)
                {
                    this.xus23YO1ZnK.SelectedObject = null;
                    tag.Dispose();
                    this.qUS2GwV2CIe(null);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wBi2GDF6yvc(object  , EventArgs  )
        {
            this.fdD2G0d1hV5.Height = (this.KWi2GPxZGhe.Top - this.fdD2G0d1hV5.Top) - 12;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Yh22GGmNCs7(object  , TreeViewEventArgs  )
        {
            this.Yxs2G3xhTil();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yko2GWcuVHe(object  , TreeViewEventArgs  )
        {
            this.HkG2GdbuZrl.SelectedObject = this.IMa2G68yYoN.SelectedNode.Tag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Yxs2G3xhTil()
        {
            if (this.PWu23IlhnWi.SelectedNode == null)
            {
                this.xus23YO1ZnK.SelectedObject = null;
                this.yrB23VTwtC8.Enabled = false;
                this.SX523oJtCH5.Enabled = false;
                this.reJ23phG3bw.Enabled = false;
            }
            else
            {
                this.xus23YO1ZnK.SelectedObject = this.PWu23IlhnWi.SelectedNode.Tag;
                this.yrB23VTwtC8.Enabled = true;
                this.SX523oJtCH5.Enabled = this.PWu23IlhnWi.SelectedNode.Index > 0;
                this.reJ23phG3bw.Enabled = this.PWu23IlhnWi.SelectedNode.Index < (this.PWu23IlhnWi.Nodes.Count - 1);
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
                if ((this.JYA23lV1Hcu.Connection != null) && !this.JYA23lV1Hcu.Connection.IsSqlBased)
                {
                    if (value == 1)
                    {
                        value = 3;
                    }
                    if (value == 2)
                    {
                        value = 0;
                    }
                }
                if (value == 2)
                {
                    this.qUS2GwV2CIe(null);
                }
                if (value == 3)
                {
                    this.JYA23lV1Hcu.Alias = this.tgL2GaS5IZR.Text;
                    this.JYA23lV1Hcu.SelectCommand = this.fdD2G0d1hV5.Text;
                    try
                    {
                        this.JYA23lV1Hcu.RefreshTable();
                        this.oee2GhkYPKg(null);
                    }
                    catch (Exception exception1)
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(exception1.Message);
                    }
                }
                base.VisiblePanelIndex = value;
            }
        }
    }
}

