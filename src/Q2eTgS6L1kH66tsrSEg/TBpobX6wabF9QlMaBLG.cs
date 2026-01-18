namespace Q2eTgS6L1kH66tsrSEg
{
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Data.ConnectionEditors;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Data.OleDb;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class TBpobX6wabF9QlMaBLG : ConnectionEditorBase
    {
        private IContainer MtS2MNTnftx;
        private GroupBox MBe2MLSENrF;
        private TextBox aAH2MT5EUNL;
        private TextBox gk62MskkMtd;
        private Label PJY2MtFC3YX;
        private Label Yxx2MRGlevb;
        private TextBoxButton qVd2MCqG6nE;
        private Label NQ32Mj6Gv3l;
        private Button FDB2MEHyusb;
        private LabelLine vLT2MUQbXaX;
        private string xfe2M9tPv3T;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TBpobX6wabF9QlMaBLG()
        {
            this.rl22M4f2htm();
            this.TZ52M1CAuwY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.MtS2MNTnftx != null))
            {
                this.MtS2MNTnftx.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionString()
        {
            OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder(this.xfe2M9tPv3T) {
                DataSource = this.qVd2MCqG6nE.Text
            };
            if (!string.IsNullOrEmpty(this.gk62MskkMtd.Text))
            {
                builder.Add(MsAccessDataConnection.oVSI52xPqP5, this.gk62MskkMtd.Text);
            }
            else
            {
                builder.Remove(MsAccessDataConnection.oVSI52xPqP5);
            }
            if (!string.IsNullOrEmpty(this.aAH2MT5EUNL.Text))
            {
                builder.Add(MsAccessDataConnection.NYKI5IT7Cd0, this.aAH2MT5EUNL.Text);
            }
            else
            {
                builder.Remove(MsAccessDataConnection.NYKI5IT7Cd0);
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MVJ2Mv03L99(object  , EventArgs  )
        {
            using (AdvancedConnectionPropertiesForm form = new AdvancedConnectionPropertiesForm())
            {
                OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder(base.ConnectionString) {
                    BrowsableConnectionString = false
                };
                form.AdvancedProperties = builder;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    base.ConnectionString = form.AdvancedProperties.ToString();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pvx2MO5tiWs(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,MdbFile");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.qVd2MCqG6nE.Text = dialog.FileName;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rl22M4f2htm()
        {
            this.MBe2MLSENrF = new GroupBox();
            this.aAH2MT5EUNL = new TextBox();
            this.gk62MskkMtd = new TextBox();
            this.PJY2MtFC3YX = new Label();
            this.Yxx2MRGlevb = new Label();
            this.qVd2MCqG6nE = new TextBoxButton();
            this.NQ32Mj6Gv3l = new Label();
            this.FDB2MEHyusb = new Button();
            this.vLT2MUQbXaX = new LabelLine();
            this.MBe2MLSENrF.SuspendLayout();
            base.SuspendLayout();
            this.MBe2MLSENrF.Controls.Add(this.aAH2MT5EUNL);
            this.MBe2MLSENrF.Controls.Add(this.gk62MskkMtd);
            this.MBe2MLSENrF.Controls.Add(this.PJY2MtFC3YX);
            this.MBe2MLSENrF.Controls.Add(this.Yxx2MRGlevb);
            this.MBe2MLSENrF.Controls.Add(this.qVd2MCqG6nE);
            this.MBe2MLSENrF.Controls.Add(this.NQ32Mj6Gv3l);
            this.MBe2MLSENrF.Location = new Point(8, 4);
            this.MBe2MLSENrF.Name = "gbDatabase";
            this.MBe2MLSENrF.Size = new Size(320, 0x80);
            this.MBe2MLSENrF.TabIndex = 1;
            this.MBe2MLSENrF.TabStop = false;
            this.MBe2MLSENrF.Text = "Database";
            this.aAH2MT5EUNL.Location = new Point(120, 0x60);
            this.aAH2MT5EUNL.Name = "tbPassword";
            this.aAH2MT5EUNL.Size = new Size(0xbc, 20);
            this.aAH2MT5EUNL.TabIndex = 5;
            this.aAH2MT5EUNL.UseSystemPasswordChar = true;
            this.gk62MskkMtd.Location = new Point(120, 0x48);
            this.gk62MskkMtd.Name = "tbUserName";
            this.gk62MskkMtd.Size = new Size(0xbc, 20);
            this.gk62MskkMtd.TabIndex = 4;
            this.PJY2MtFC3YX.AutoSize = true;
            this.PJY2MtFC3YX.Location = new Point(12, 100);
            this.PJY2MtFC3YX.Name = "lblPassword";
            this.PJY2MtFC3YX.Size = new Size(0x39, 13);
            this.PJY2MtFC3YX.TabIndex = 3;
            this.PJY2MtFC3YX.Text = "Password:";
            this.Yxx2MRGlevb.AutoSize = true;
            this.Yxx2MRGlevb.Location = new Point(12, 0x4c);
            this.Yxx2MRGlevb.Name = "lblUserName";
            this.Yxx2MRGlevb.Size = new Size(0x3e, 13);
            this.Yxx2MRGlevb.TabIndex = 2;
            this.Yxx2MRGlevb.Text = "User name:";
            this.qVd2MCqG6nE.Image = null;
            this.qVd2MCqG6nE.Location = new Point(12, 40);
            this.qVd2MCqG6nE.Name = "tbDatabase";
            this.qVd2MCqG6nE.Size = new Size(0x128, 0x15);
            this.qVd2MCqG6nE.TabIndex = 1;
            this.qVd2MCqG6nE.ButtonClick += new EventHandler(this.pvx2MO5tiWs);
            this.NQ32Mj6Gv3l.AutoSize = true;
            this.NQ32Mj6Gv3l.Location = new Point(12, 20);
            this.NQ32Mj6Gv3l.Name = "lblDatabase";
            this.NQ32Mj6Gv3l.Size = new Size(0x67, 13);
            this.NQ32Mj6Gv3l.TabIndex = 0;
            this.NQ32Mj6Gv3l.Text = "Database file name:";
            this.FDB2MEHyusb.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.FDB2MEHyusb.AutoSize = true;
            this.FDB2MEHyusb.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.FDB2MEHyusb.Location = new Point(250, 140);
            this.FDB2MEHyusb.Name = "btnAdvanced";
            this.FDB2MEHyusb.Size = new Size(0x4d, 0x17);
            this.FDB2MEHyusb.TabIndex = 2;
            this.FDB2MEHyusb.Text = "Advanced...";
            this.FDB2MEHyusb.UseVisualStyleBackColor = true;
            this.FDB2MEHyusb.Click += new EventHandler(this.MVJ2Mv03L99);
            this.vLT2MUQbXaX.Location = new Point(8, 0xa4);
            this.vLT2MUQbXaX.Name = "labelLine1";
            this.vLT2MUQbXaX.Size = new Size(320, 0x10);
            this.vLT2MUQbXaX.TabIndex = 3;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.Controls.Add(this.vLT2MUQbXaX);
            base.Controls.Add(this.FDB2MEHyusb);
            base.Controls.Add(this.MBe2MLSENrF);
            base.Name = "MsAccessConnectionEditor";
            base.Size = new Size(0x150, 0xb7);
            this.MBe2MLSENrF.ResumeLayout(false);
            this.MBe2MLSENrF.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetConnectionString(string  )
        {
            object obj2;
            object obj3;
            this.xfe2M9tPv3T =  ;
            OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder( );
            this.qVd2MCqG6nE.Text = builder.DataSource;
            builder.TryGetValue(MsAccessDataConnection.oVSI52xPqP5, out obj2);
            this.gk62MskkMtd.Text = (obj2 == null) ? "" : obj2.ToString();
            builder.TryGetValue(MsAccessDataConnection.NYKI5IT7Cd0, out obj3);
            this.aAH2MT5EUNL.Text = (obj3 == null) ? "" : obj3.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TZ52M1CAuwY()
        {
            MyRes res = new MyRes("ConnectionEditors,Common");
            this.MBe2MLSENrF.Text = res.Get("Database");
            this.NQ32Mj6Gv3l.Text = res.Get("DatabaseFile");
            this.Yxx2MRGlevb.Text = res.Get("UserName");
            this.PJY2MtFC3YX.Text = res.Get("Password");
            this.FDB2MEHyusb.Text = Res.Get("Buttons,Advanced");
            this.qVd2MCqG6nE.Image = Res.GetImage(1);
        }
    }
}

