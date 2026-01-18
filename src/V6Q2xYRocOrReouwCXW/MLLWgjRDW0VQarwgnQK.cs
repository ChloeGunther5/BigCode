namespace V6Q2xYRocOrReouwCXW
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Utils;
    using l6dw3jFN8ce8Ay9fMLK;
    using ModmpPA2fBRVaYmgeGH;
    using mVVNk5xpFyB5oHAVQCo;
    using nwV2t3b72kGcqBS23p;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using x7HQU9derdhatLMLIDd;
    using zbdOy6HPjx2ovuB9XIx;

    internal class MLLWgjRDW0VQarwgnQK : LBme08jQSO1lXNR03Q
    {
        private Report Pr1IaKEUMKk;
        private cEG5VdRwsl7qdTlygFX ecOIaaul70p;
        private DataConnectionBase EaeIamnf33t;
        private bool iswIa0xHvsd;
        private bool fNLIaPoYHhh;
        private IContainer cSlIaHYmgvt;
        private TextBox JsfIax4ucV8;
        private Label GAfIaf7l4Px;
        private Label o9WIaQTWvIP;
        private Button qhoIadoEqEo;
        private TextBox VqnIa6MNsI3;
        private Label SL1IaBxqtrL;
        private Button emLIayrdyrQ;
        private ComboBox gQhIauFlJ0G;
        private Label CfgIarWWUse;
        private TreeView FqBIacyDJXT;
        private LabelLine TByIaJLB4Su;
        private Button HFvIazfnmgr;
        private Label nMiImZ665tY;
        private Button E9FIm2yRWc1;
        private Panel cj7ImIgImmM;
        private Panel ykAImgNuHve;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MLLWgjRDW0VQarwgnQK(Report  )
        {
            this.Pr1IaKEUMKk =  ;
            this.ecOIaaul70p = new cEG5VdRwsl7qdTlygFX();
            this.YW6IaWnqCvR();
            this.Localize();
            this.GuXIaG8DLwG();
            Config.RestoreFormState(this);
            this.SL1IaBxqtrL.Font = new Font(FNF0rwJJ4ldsuMELpeu.zbAISGfteaM(), FontStyle.Bold);
            this.CfgIarWWUse.Font = this.SL1IaBxqtrL.Font;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d0WIavOOIAy(object  , EventArgs  )
        {
            if (!this.iswIa0xHvsd)
            {
                this.iswIa0xHvsd = true;
                this.Connection = this.gQhIauFlJ0G.SelectedItem as DataConnectionBase;
                this.iswIa0xHvsd = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.cSlIaHYmgvt != null))
            {
                this.cSlIaHYmgvt.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void flcIaORhR3d()
        {
            this.iswIa0xHvsd = true;
            this.gQhIauFlJ0G.Items.Clear();
            this.gQhIauFlJ0G.Items.AddRange(this.ecOIaaul70p.Qd1ImYn1Lc2());
            if (this.gQhIauFlJ0G.Items.Count > 0)
            {
                this.gQhIauFlJ0G.SelectedIndex = 0;
            }
            this.iswIa0xHvsd = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FPYIaTYb7Eq(TreeNode  )
        {
            TableDataSource tag =  .Tag as TableDataSource;
            if ((tag != null) && (tag.Columns.Count == 0))
            {
                try
                {
                    tag.InitSchema();
                }
                catch (Exception exception1)
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(exception1.Message);
                }
                finally
                {
                     .Nodes.Clear();
                    wXqfWTdvpfEAS2Z8h5t.SYYejHODnf( .Nodes, tag.Columns, false, true);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gGWIa1bLKlT(object  , EventArgs  )
        {
            if (!this.VqnIa6MNsI3.Visible)
            {
                this.emLIayrdyrQ.Image = Res.GetImage(0xb8);
                this.VqnIa6MNsI3.Visible = true;
            }
            else
            {
                this.emLIayrdyrQ.Image = Res.GetImage(0xb7);
                this.VqnIa6MNsI3.Visible = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GuXIaG8DLwG()
        {
            base.J7BACWRMg1.Image = ResourceLoader.GetBitmap("datawizard.png");
            this.emLIayrdyrQ.Image = Res.GetImage(0xb7);
            this.FqBIacyDJXT.ImageList = Res.GetImages();
            if (!this.q6GIaDRwZ69())
            {
                this.VisiblePanelIndex = 0;
                this.JsfIax4ucV8.Text = this.Pr1IaKEUMKk.Dictionary.CreateUniqueName("Connection");
                this.VCYIa91JR95();
            }
            else
            {
                if (this.Pr1IaKEUMKk.Dictionary.Connections.Count != 0)
                {
                    this.Connection = this.Pr1IaKEUMKk.Dictionary.Connections[0];
                }
                else
                {
                    this.Connection = Activator.CreateInstance(Config.DesignerSettings.kCxmxPX7B9()) as DataConnectionBase;
                    this.Connection.Name = this.Pr1IaKEUMKk.Dictionary.CreateUniqueName("Connection");
                }
                this.Connection.ConnectionString = Config.DesignerSettings.ApplicationConnection.ConnectionString;
                this.KVIIah3faxD(true);
                this.VisiblePanelIndex = 1;
                base.QUvAGJNhEE.Visible = false;
                base.f5QA9vD80B.Visible = false;
            }
            this.R6eIaUFv04w();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hBnIa4vCJMS(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                try
                {
                    TextRenderer.DrawText( .Graphics, (this.gQhIauFlJ0G.Items[ .Index] as DataConnectionBase).GetConnectionId(),  .Font,  .Bounds.Location,  .ForeColor);
                }
                catch
                {
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hviIaLktiUd(object  , EventArgs  )
        {
            using (maRSbJFXiToJMB3MlgE ge = new maRSbJFXiToJMB3MlgE())
            {
                ge.Connection = this.Connection;
                ge.AWiI8QEPwpL(true);
                if (ge.ShowDialog() == DialogResult.OK)
                {
                    this.Connection = ge.Connection;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool IJ6IawUyDbt() => 
            this.fNLIaPoYHhh;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kihIaRloujC(object  , EventArgs  )
        {
            TableDataSource source = new TableDataSource {
                Name = this.Pr1IaKEUMKk.Dictionary.CreateUniqueName("Table")
            };
            source.Alias = this.Pr1IaKEUMKk.Dictionary.CreateUniqueAlias(source.Alias);
            source.Connection = this.Connection;
            using (qxfwFPAfQC6OAwL3RXj xj = new qxfwFPAfQC6OAwL3RXj(source))
            {
                if (xj.ShowDialog() != DialogResult.OK)
                {
                    source.Dispose();
                }
                else
                {
                    this.njOIaC3TQjs();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void KVIIah3faxD(bool  )
        {
            this.fNLIaPoYHhh =  ;
            if ( )
            {
                this.gQhIauFlJ0G.Enabled = false;
                this.qhoIadoEqEo.Enabled = false;
                this.JsfIax4ucV8.Text = this.Connection.Name;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,DataWizard");
            this.Text = res.Get("");
            this.cj7ImIgImmM.Text = res.Get("Page1");
            this.ykAImgNuHve.Text = res.Get("Page2");
            this.SL1IaBxqtrL.Text = res.Get("WhichData");
            this.o9WIaQTWvIP.Text = res.Get("Hint");
            this.qhoIadoEqEo.Text = res.Get("NewConnection");
            this.HFvIazfnmgr.Text = res.Get("EditConnection");
            this.GAfIaf7l4Px.Text = res.Get("ConnectionName");
            this.TByIaJLB4Su.Text = res.Get("ConnectionString");
            this.CfgIarWWUse.Text = res.Get("WhichTables");
            this.nMiImZ665tY.Text = res.Get("Wait");
            this.E9FIm2yRWc1.Text = res.Get("AddQuery");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mJ8IaE15Jh8(object  , FormClosedEventArgs  )
        {
            this.pWIIa3rEpNA();
            Config.SaveFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void njOIaC3TQjs()
        {
            this.iswIa0xHvsd = true;
            this.FqBIacyDJXT.BeginUpdate();
            this.FqBIacyDJXT.Nodes.Clear();
            this.FqBIacyDJXT.Sorted = false;
            this.nMiImZ665tY.Location = new Point(this.FqBIacyDJXT.Left + 1, (this.FqBIacyDJXT.Top + (this.FqBIacyDJXT.Height / 2)) - 0x20);
            this.nMiImZ665tY.Size = new Size(this.FqBIacyDJXT.Width - 2, 0x20);
            this.nMiImZ665tY.Visible = true;
            this.nMiImZ665tY.Refresh();
            try
            {
                this.EaeIamnf33t.CreateAllTables(false);
            }
            catch
            {
            }
            this.nMiImZ665tY.Visible = false;
            this.E9FIm2yRWc1.Enabled = this.Connection.IsSqlBased;
            wXqfWTdvpfEAS2Z8h5t.JIjeeRujLl(this.Pr1IaKEUMKk.Dictionary, this.Connection, this.FqBIacyDJXT.Nodes);
            this.FqBIacyDJXT.EndUpdate();
            this.iswIa0xHvsd = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PqvIas0jiQR(object  , TreeViewCancelEventArgs  )
        {
            this.FPYIaTYb7Eq( .Node);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pWIIa3rEpNA()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.Connection.Name = this.JsfIax4ucV8.Text;
                foreach (TreeNode node in this.FqBIacyDJXT.Nodes)
                {
                    TableDataSource tag = node.Tag as TableDataSource;
                    if (tag != null)
                    {
                        tag.Enabled = node.Checked;
                        foreach (TreeNode node2 in node.Nodes)
                        {
                            Column column = node2.Tag as Column;
                            if (column != null)
                            {
                                column.Enabled = node2.Checked;
                            }
                        }
                    }
                }
                this.Connection.CreateRelations();
                XmlItem root = Config.Root.FindItem("Designer").FindItem("LastConnections");
                using (FRWriter writer = new FRWriter(root))
                {
                    root.Clear();
                    writer.Write(this.ecOIaaul70p);
                }
            }
            if (this.q6GIaDRwZ69())
            {
                this.Connection.ConnectionString = "";
            }
            if ((base.DialogResult == DialogResult.OK) || this.IJ6IawUyDbt())
            {
                this.ecOIaaul70p.yohImpD6Y25(this.Connection);
            }
            this.ecOIaaul70p.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool q6GIaDRwZ69() => 
            !ReferenceEquals(Config.DesignerSettings.ApplicationConnection, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R6eIaUFv04w()
        {
            bool flag = !ReferenceEquals(this.Connection, null);
            this.HFvIazfnmgr.Enabled = flag;
            base.f5QA9vD80B.Enabled = flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SOFIaj8bbnp(object  , EventArgs  )
        {
            this.VqnIa6MNsI3.Height = (this.cj7ImIgImmM.Height - this.VqnIa6MNsI3.Top) - 12;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void USiIatOVhRR(object  , TreeViewEventArgs  )
        {
            if (!this.iswIa0xHvsd)
            {
                this.FPYIaTYb7Eq( .Node);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VCYIa91JR95()
        {
            if (Config.DesignerSettings.y2MmQiTS7c().Count > 0)
            {
                this.ecOIaaul70p.F4oImVqo8Be(Config.DesignerSettings.y2MmQiTS7c());
            }
            else
            {
                XmlItem root = Config.Root.FindItem("Designer").FindItem("LastConnections");
                using (FRReader reader = new FRReader(null, root))
                {
                    reader.Read(this.ecOIaaul70p);
                }
            }
            if (this.ecOIaaul70p.Count > 0)
            {
                this.Connection = this.ecOIaaul70p.sJAImAyDRvZ(0);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wr4IaNocqic(object  , EventArgs  )
        {
            using (maRSbJFXiToJMB3MlgE ge = new maRSbJFXiToJMB3MlgE())
            {
                if (ge.ShowDialog() == DialogResult.OK)
                {
                    this.Connection = ge.Connection;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YW6IaWnqCvR()
        {
            this.HFvIazfnmgr = new Button();
            this.TByIaJLB4Su = new LabelLine();
            this.JsfIax4ucV8 = new TextBox();
            this.GAfIaf7l4Px = new Label();
            this.o9WIaQTWvIP = new Label();
            this.qhoIadoEqEo = new Button();
            this.VqnIa6MNsI3 = new TextBox();
            this.SL1IaBxqtrL = new Label();
            this.emLIayrdyrQ = new Button();
            this.gQhIauFlJ0G = new ComboBox();
            this.E9FIm2yRWc1 = new Button();
            this.nMiImZ665tY = new Label();
            this.CfgIarWWUse = new Label();
            this.FqBIacyDJXT = new TreeView();
            this.cj7ImIgImmM = new Panel();
            this.ykAImgNuHve = new Panel();
            base.NCBAt3fSMb.SuspendLayout();
            ((ISupportInitialize) base.J7BACWRMg1).BeginInit();
            base.xkFAjmZNWu.SuspendLayout();
            base.PofA3nfX37.SuspendLayout();
            this.cj7ImIgImmM.SuspendLayout();
            this.ykAImgNuHve.SuspendLayout();
            base.SuspendLayout();
            base.PofA3nfX37.Controls.Add(this.cj7ImIgImmM);
            base.PofA3nfX37.Controls.Add(this.ykAImgNuHve);
            this.HFvIazfnmgr.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.HFvIazfnmgr.Location = new Point(0x134, 0x99);
            this.HFvIazfnmgr.Name = "btnEditConnection";
            this.HFvIazfnmgr.Size = new Size(0x90, 0x17);
            this.HFvIazfnmgr.TabIndex = 10;
            this.HFvIazfnmgr.Text = "Edit connection...";
            this.HFvIazfnmgr.UseVisualStyleBackColor = true;
            this.HFvIazfnmgr.Click += new EventHandler(this.hviIaLktiUd);
            this.TByIaJLB4Su.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.TByIaJLB4Su.Location = new Point(0x20, 0xca);
            this.TByIaJLB4Su.Name = "lblConnString";
            this.TByIaJLB4Su.Size = new Size(420, 14);
            this.TByIaJLB4Su.TabIndex = 9;
            this.TByIaJLB4Su.Text = "Connection String";
            this.JsfIax4ucV8.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.JsfIax4ucV8.Location = new Point(12, 0x9a);
            this.JsfIax4ucV8.Name = "tbConnName";
            this.JsfIax4ucV8.Size = new Size(0x120, 20);
            this.JsfIax4ucV8.TabIndex = 8;
            this.JsfIax4ucV8.Text = "Connection1";
            this.GAfIaf7l4Px.AutoSize = true;
            this.GAfIaf7l4Px.Location = new Point(12, 0x86);
            this.GAfIaf7l4Px.Name = "lblConnName";
            this.GAfIaf7l4Px.Size = new Size(140, 13);
            this.GAfIaf7l4Px.TabIndex = 7;
            this.GAfIaf7l4Px.Text = "Enter the connection name:";
            this.o9WIaQTWvIP.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.o9WIaQTWvIP.Location = new Point(12, 0x36);
            this.o9WIaQTWvIP.Name = "lblHint";
            this.o9WIaQTWvIP.Size = new Size(0x1b4, 0x20);
            this.o9WIaQTWvIP.TabIndex = 6;
            this.o9WIaQTWvIP.Text = "Select from list of last used connections, or press \"New connection...\" button to create new connection.";
            this.qhoIadoEqEo.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.qhoIadoEqEo.Location = new Point(0x134, 0x59);
            this.qhoIadoEqEo.Name = "btnNewConnection";
            this.qhoIadoEqEo.Size = new Size(0x90, 0x17);
            this.qhoIadoEqEo.TabIndex = 5;
            this.qhoIadoEqEo.Text = "New connection...";
            this.qhoIadoEqEo.UseVisualStyleBackColor = true;
            this.qhoIadoEqEo.Click += new EventHandler(this.wr4IaNocqic);
            this.VqnIa6MNsI3.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.VqnIa6MNsI3.Location = new Point(12, 0xe2);
            this.VqnIa6MNsI3.Multiline = true;
            this.VqnIa6MNsI3.Name = "tbConnString";
            this.VqnIa6MNsI3.ReadOnly = true;
            this.VqnIa6MNsI3.Size = new Size(440, 0x66);
            this.VqnIa6MNsI3.TabIndex = 4;
            this.VqnIa6MNsI3.Visible = false;
            this.SL1IaBxqtrL.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.SL1IaBxqtrL.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.SL1IaBxqtrL.Location = new Point(12, 14);
            this.SL1IaBxqtrL.Name = "lblWhichData";
            this.SL1IaBxqtrL.Size = new Size(0x1b4, 0x1c);
            this.SL1IaBxqtrL.TabIndex = 3;
            this.SL1IaBxqtrL.Text = "Which data connection should your report use to connect to the database?";
            this.emLIayrdyrQ.Font = new Font("Tahoma", 8f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.emLIayrdyrQ.Location = new Point(12, 0xca);
            this.emLIayrdyrQ.Name = "btnConnString";
            this.emLIayrdyrQ.Size = new Size(15, 15);
            this.emLIayrdyrQ.TabIndex = 2;
            this.emLIayrdyrQ.UseCompatibleTextRendering = true;
            this.emLIayrdyrQ.UseVisualStyleBackColor = true;
            this.emLIayrdyrQ.Click += new EventHandler(this.gGWIa1bLKlT);
            this.gQhIauFlJ0G.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.gQhIauFlJ0G.DrawMode = DrawMode.OwnerDrawFixed;
            this.gQhIauFlJ0G.DropDownStyle = ComboBoxStyle.DropDownList;
            this.gQhIauFlJ0G.FormattingEnabled = true;
            this.gQhIauFlJ0G.Location = new Point(12, 90);
            this.gQhIauFlJ0G.Name = "cbxConnections";
            this.gQhIauFlJ0G.Size = new Size(0x120, 0x15);
            this.gQhIauFlJ0G.TabIndex = 0;
            this.gQhIauFlJ0G.DrawItem += new DrawItemEventHandler(this.hBnIa4vCJMS);
            this.gQhIauFlJ0G.SelectedIndexChanged += new EventHandler(this.d0WIavOOIAy);
            this.E9FIm2yRWc1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.E9FIm2yRWc1.AutoSize = true;
            this.E9FIm2yRWc1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.E9FIm2yRWc1.Location = new Point(0x15f, 0x130);
            this.E9FIm2yRWc1.Name = "btnAddQuery";
            this.E9FIm2yRWc1.Size = new Size(0x65, 0x17);
            this.E9FIm2yRWc1.TabIndex = 3;
            this.E9FIm2yRWc1.Text = "Add SQL query...";
            this.E9FIm2yRWc1.UseVisualStyleBackColor = true;
            this.E9FIm2yRWc1.Click += new EventHandler(this.kihIaRloujC);
            this.nMiImZ665tY.BackColor = SystemColors.Window;
            this.nMiImZ665tY.Location = new Point(0x15c, 14);
            this.nMiImZ665tY.Name = "lblWait";
            this.nMiImZ665tY.Size = new Size(100, 0x17);
            this.nMiImZ665tY.TabIndex = 2;
            this.nMiImZ665tY.Text = "Wait";
            this.nMiImZ665tY.TextAlign = ContentAlignment.MiddleCenter;
            this.CfgIarWWUse.AutoSize = true;
            this.CfgIarWWUse.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.CfgIarWWUse.Location = new Point(12, 14);
            this.CfgIarWWUse.Name = "lblWhichTables";
            this.CfgIarWWUse.Size = new Size(0xdd, 13);
            this.CfgIarWWUse.TabIndex = 1;
            this.CfgIarWWUse.Text = "Which tables you want in your report?";
            this.FqBIacyDJXT.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.FqBIacyDJXT.CheckBoxes = true;
            this.FqBIacyDJXT.Location = new Point(12, 0x2a);
            this.FqBIacyDJXT.Name = "tvTables";
            this.FqBIacyDJXT.ShowLines = false;
            this.FqBIacyDJXT.Size = new Size(440, 250);
            this.FqBIacyDJXT.TabIndex = 0;
            this.FqBIacyDJXT.AfterCheck += new TreeViewEventHandler(this.USiIatOVhRR);
            this.FqBIacyDJXT.BeforeExpand += new TreeViewCancelEventHandler(this.PqvIas0jiQR);
            this.cj7ImIgImmM.Controls.Add(this.HFvIazfnmgr);
            this.cj7ImIgImmM.Controls.Add(this.SL1IaBxqtrL);
            this.cj7ImIgImmM.Controls.Add(this.TByIaJLB4Su);
            this.cj7ImIgImmM.Controls.Add(this.gQhIauFlJ0G);
            this.cj7ImIgImmM.Controls.Add(this.JsfIax4ucV8);
            this.cj7ImIgImmM.Controls.Add(this.emLIayrdyrQ);
            this.cj7ImIgImmM.Controls.Add(this.GAfIaf7l4Px);
            this.cj7ImIgImmM.Controls.Add(this.VqnIa6MNsI3);
            this.cj7ImIgImmM.Controls.Add(this.o9WIaQTWvIP);
            this.cj7ImIgImmM.Controls.Add(this.qhoIadoEqEo);
            this.cj7ImIgImmM.Dock = DockStyle.Fill;
            this.cj7ImIgImmM.Location = new Point(0, 0);
            this.cj7ImIgImmM.Name = "pnDatabase";
            this.cj7ImIgImmM.Size = new Size(0x1cf, 340);
            this.cj7ImIgImmM.TabIndex = 0;
            this.ykAImgNuHve.Controls.Add(this.nMiImZ665tY);
            this.ykAImgNuHve.Controls.Add(this.E9FIm2yRWc1);
            this.ykAImgNuHve.Controls.Add(this.FqBIacyDJXT);
            this.ykAImgNuHve.Controls.Add(this.CfgIarWWUse);
            this.ykAImgNuHve.Dock = DockStyle.Fill;
            this.ykAImgNuHve.Location = new Point(0, 0);
            this.ykAImgNuHve.Name = "pnTables";
            this.ykAImgNuHve.Size = new Size(0x1cf, 340);
            this.ykAImgNuHve.TabIndex = 1;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1cf, 0x1c5);
            base.Name = "DataWizardForm";
            this.Text = "Data Wizard";
            base.Shown += new EventHandler(this.SOFIaj8bbnp);
            base.FormClosed += new FormClosedEventHandler(this.mJ8IaE15Jh8);
            base.NCBAt3fSMb.ResumeLayout(false);
            base.NCBAt3fSMb.PerformLayout();
            ((ISupportInitialize) base.J7BACWRMg1).EndInit();
            base.xkFAjmZNWu.ResumeLayout(false);
            base.PofA3nfX37.ResumeLayout(false);
            this.cj7ImIgImmM.ResumeLayout(false);
            this.cj7ImIgImmM.PerformLayout();
            this.ykAImgNuHve.ResumeLayout(false);
            this.ykAImgNuHve.PerformLayout();
            base.ResumeLayout(false);
        }

        public DataConnectionBase Connection
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EaeIamnf33t;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(value, this.EaeIamnf33t))
                {
                    if (this.EaeIamnf33t != null)
                    {
                        this.Pr1IaKEUMKk.Dictionary.Connections.Remove(this.EaeIamnf33t);
                        this.EaeIamnf33t.Clear();
                    }
                    this.EaeIamnf33t = value;
                    if (value != null)
                    {
                        this.ecOIaaul70p.NDBImoF1rKP(this.EaeIamnf33t);
                        this.Pr1IaKEUMKk.Dictionary.Connections.Add(this.EaeIamnf33t);
                        this.flcIaORhR3d();
                    }
                }
                if (value != null)
                {
                    this.VqnIa6MNsI3.Text = value.ConnectionString;
                }
                this.R6eIaUFv04w();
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
                    this.njOIaC3TQjs();
                }
            }
        }

        [DefaultMember("Item")]
        private class cEG5VdRwsl7qdTlygFX : IFRSerializable, IDisposable
        {
            private List<DataConnectionBase> UycIm8YyZQ5 = new List<DataConnectionBase>();

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void Deserialize(FRReader  )
            {
                while ( .NextItem())
                {
                    try
                    {
                        DataConnectionBase item =  .Read() as DataConnectionBase;
                        if (item != null)
                        {
                            this.UycIm8YyZQ5.Add(item);
                        }
                    }
                    catch
                    {
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void Dispose()
            {
                foreach (DataConnectionBase base2 in this.UycIm8YyZQ5)
                {
                    base2.Dispose();
                }
                this.UycIm8YyZQ5.Clear();
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void F4oImVqo8Be(List<L6b0jHH6NHGfbBMTVaZ> uYq028RLoF7Rv0c3eF1)
            {
                foreach (L6b0jHH6NHGfbBMTVaZ az in uYq028RLoF7Rv0c3eF1)
                {
                    try
                    {
                        DataConnectionBase item = Activator.CreateInstance(az.jCb0ncwXC1) as DataConnectionBase;
                        item.ConnectionString = az.uXi0XF5s2S;
                        this.UycIm8YyZQ5.Add(item);
                    }
                    catch
                    {
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void NDBImoF1rKP(DataConnectionBase  )
            {
                for (int i = 0; i < this.UycIm8YyZQ5.Count; i++)
                {
                    try
                    {
                        if (this.UycIm8YyZQ5[i].GetConnectionId() ==  .GetConnectionId())
                        {
                            this.UycIm8YyZQ5.RemoveAt(i);
                            break;
                        }
                    }
                    catch
                    {
                    }
                }
                this.UycIm8YyZQ5.Insert(0,  );
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public DataConnectionBase[] Qd1ImYn1Lc2() => 
                this.UycIm8YyZQ5.ToArray();

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void Serialize(FRWriter  )
            {
                List<string> list = new List<string>();
                 .ItemName = "LastConnections";
                foreach (DataConnectionBase base2 in this.UycIm8YyZQ5)
                {
                    if (list.IndexOf(base2.GetConnectionId()) == -1)
                    {
                         .SaveChildren = false;
                         .Write(base2);
                        list.Add(base2.GetConnectionId());
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public DataConnectionBase sJAImAyDRvZ(int  ) => 
                this.UycIm8YyZQ5[ ];

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void yohImpD6Y25(DataConnectionBase  )
            {
                if (this.UycIm8YyZQ5.Contains( ))
                {
                    this.UycIm8YyZQ5.Remove( );
                }
            }

            public int Count =>
                this.UycIm8YyZQ5.Count;
        }
    }
}

