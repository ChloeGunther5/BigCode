namespace dX2a2G0m63mZdLGv1mL
{
    using FastReport.Controls;
    using FastReport.Data.ConnectionEditors;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Sql;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class q5lpQu0lcfMmai7Etey : ConnectionEditorBase
    {
        private IContainer HFq2ytkySFv;
        private GroupBox ty82yRj9El1;
        private TextBoxButton NF52yClDaru;
        private RadioButton Foc2yjCHsfO;
        private ComboBox pGm2yEnm3p1;
        private RadioButton vfJ2yU8ANP7;
        private ComboBox kXy2y9j8qcu;
        private Label EvI2yGpA3Ah;
        private GroupBox mdv2y3bA5fH;
        private CheckBox fSp2yWMaNWY;
        private TextBox hxR2yed40kI;
        private TextBox jiB2ybpE06v;
        private Label NQq2ywKw4h9;
        private Label Id32yh1C9xY;
        private RadioButton Qxw2yFEatgM;
        private RadioButton xSp2yDriv3r;
        private LabelLine iA62yq1K3gp;
        private Button qlj2yKbVKAj;
        private string ab62yamaJmV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public q5lpQu0lcfMmai7Etey()
        {
            this.UvH2yiFIV65();
            this.nTp2ySjbCMP();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.HFq2ytkySFv != null))
            {
                this.HFq2ytkySFv.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ehN2yOws5G3(object  , EventArgs  )
        {
            this.pGm2yEnm3p1.Items.Clear();
            this.xRb2yvP17w8( ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionString()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(this.ab62yamaJmV) {
                DataSource = this.kXy2y9j8qcu.Text,
                IntegratedSecurity = this.xSp2yDriv3r.Checked
            };
            if (builder.IntegratedSecurity)
            {
                builder.UserID = "";
                builder.Password = "";
            }
            else
            {
                builder.UserID = this.jiB2ybpE06v.Text;
                builder.Password = this.hxR2yed40kI.Text;
            }
            builder.PersistSecurityInfo = this.fSp2yWMaNWY.Checked;
            if (this.vfJ2yU8ANP7.Checked)
            {
                builder.InitialCatalog = this.pGm2yEnm3p1.Text;
                builder.AttachDBFilename = "";
            }
            else
            {
                builder.AttachDBFilename = this.NF52yClDaru.Text;
                builder.InitialCatalog = "";
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hlt2y4L9h6V()
        {
            DataTable table = null;
            IDbConnection connection = null;
            IDataReader reader = null;
            Cursor current = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                connection = this.NKm2y1xIfoS();
                IDbCommand command = connection.CreateCommand();
                command.CommandText = "SELECT name FROM master.dbo.sysdatabases WHERE HAS_DBACCESS(name) = 1 ORDER BY name";
                connection.Open();
                table = new DataTable {
                    Locale = CultureInfo.CurrentCulture
                };
                table.Load(command.ExecuteReader());
            }
            catch
            {
                return;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Dispose();
                }
                if (connection != null)
                {
                    connection.Dispose();
                }
                Cursor.Current = current;
            }
            foreach (DataRow row in table.Rows)
            {
                this.pGm2yEnm3p1.Items.Add(row["name"]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Lqk2yNX6qKC(object  , EventArgs  )
        {
            if (this.kXy2y9j8qcu.Items.Count == 0)
            {
                this.sUH2y74ZUnl();
            }
            if (this.kXy2y9j8qcu.Items.Count == 0)
            {
                this.kXy2y9j8qcu.Items.Add("");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private SqlConnection NKm2y1xIfoS()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder {
                DataSource = this.kXy2y9j8qcu.Text
            };
            if (this.xSp2yDriv3r.Checked)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.UserID = this.jiB2ybpE06v.Text;
                builder.Password = this.hxR2yed40kI.Text;
            }
            builder.Pooling = false;
            return new SqlConnection(builder.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nTp2ySjbCMP()
        {
            MyRes res = new MyRes("ConnectionEditors,Common");
            this.EvI2yGpA3Ah.Text = res.Get("Server");
            this.mdv2y3bA5fH.Text = res.Get("ServerLogon");
            this.Id32yh1C9xY.Text = res.Get("UserName");
            this.NQq2ywKw4h9.Text = res.Get("Password");
            this.ty82yRj9El1.Text = res.Get("Database");
            this.vfJ2yU8ANP7.Text = res.Get("DatabaseName");
            this.Foc2yjCHsfO.Text = res.Get("DatabaseFile");
            res = new MyRes("ConnectionEditors,MsSql");
            this.xSp2yDriv3r.Text = res.Get("UseWindows");
            this.Qxw2yFEatgM.Text = res.Get("UseSql");
            this.fSp2yWMaNWY.Text = res.Get("SavePassword");
            this.qlj2yKbVKAj.Text = Res.Get("Buttons,Advanced");
            this.NF52yClDaru.Image = Res.GetImage(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OuO2ys8WGUe(object  , EventArgs  )
        {
            using (AdvancedConnectionPropertiesForm form = new AdvancedConnectionPropertiesForm())
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(base.ConnectionString) {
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
        private void Q7U2yLxHDn8(object  , EventArgs  )
        {
            if (this.pGm2yEnm3p1.Items.Count == 0)
            {
                this.hlt2y4L9h6V();
            }
            if (this.pGm2yEnm3p1.Items.Count == 0)
            {
                this.pGm2yEnm3p1.Items.Add("");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetConnectionString(string  )
        {
            this.ab62yamaJmV =  ;
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder( );
            if (string.IsNullOrEmpty( ))
            {
                builder.IntegratedSecurity = true;
            }
            this.kXy2y9j8qcu.Text = builder.DataSource;
            this.xSp2yDriv3r.Checked = builder.IntegratedSecurity;
            this.Qxw2yFEatgM.Checked = !this.xSp2yDriv3r.Checked;
            this.jiB2ybpE06v.Text = builder.UserID;
            this.hxR2yed40kI.Text = builder.Password;
            this.fSp2yWMaNWY.Checked = builder.PersistSecurityInfo;
            if (string.IsNullOrEmpty(builder.AttachDBFilename))
            {
                this.vfJ2yU8ANP7.Checked = true;
                this.pGm2yEnm3p1.Text = builder.InitialCatalog;
            }
            else
            {
                this.Foc2yjCHsfO.Checked = true;
                this.NF52yClDaru.Text = builder.AttachDBFilename;
            }
            this.xRb2yvP17w8(this, EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sUH2y74ZUnl()
        {
            DataTable dataSources = null;
            Cursor current = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                dataSources = SqlDataSourceEnumerator.Instance.GetDataSources();
            }
            catch
            {
                return;
            }
            finally
            {
                Cursor.Current = current;
            }
            List<string> list = new List<string>();
            foreach (DataRow row in dataSources.Rows)
            {
                string str = row["ServerName"].ToString();
                string str2 = row["InstanceName"].ToString();
                list.Add(string.IsNullOrEmpty(str2) ? str : (str + @"\" + str2));
            }
            list.Sort();
            foreach (string str3 in list)
            {
                this.kXy2y9j8qcu.Items.Add(str3);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void u052yTl6Com(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,MdfFile");
                dialog.DefaultExt = ".mdf";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.NF52yClDaru.Text = dialog.FileName;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UvH2yiFIV65()
        {
            this.ty82yRj9El1 = new GroupBox();
            this.NF52yClDaru = new TextBoxButton();
            this.Foc2yjCHsfO = new RadioButton();
            this.pGm2yEnm3p1 = new ComboBox();
            this.vfJ2yU8ANP7 = new RadioButton();
            this.kXy2y9j8qcu = new ComboBox();
            this.EvI2yGpA3Ah = new Label();
            this.mdv2y3bA5fH = new GroupBox();
            this.fSp2yWMaNWY = new CheckBox();
            this.hxR2yed40kI = new TextBox();
            this.jiB2ybpE06v = new TextBox();
            this.NQq2ywKw4h9 = new Label();
            this.Id32yh1C9xY = new Label();
            this.Qxw2yFEatgM = new RadioButton();
            this.xSp2yDriv3r = new RadioButton();
            this.iA62yq1K3gp = new LabelLine();
            this.qlj2yKbVKAj = new Button();
            this.ty82yRj9El1.SuspendLayout();
            this.mdv2y3bA5fH.SuspendLayout();
            base.SuspendLayout();
            this.ty82yRj9El1.Controls.Add(this.NF52yClDaru);
            this.ty82yRj9El1.Controls.Add(this.Foc2yjCHsfO);
            this.ty82yRj9El1.Controls.Add(this.pGm2yEnm3p1);
            this.ty82yRj9El1.Controls.Add(this.vfJ2yU8ANP7);
            this.ty82yRj9El1.Location = new Point(8, 200);
            this.ty82yRj9El1.Name = "gbDatabase";
            this.ty82yRj9El1.Size = new Size(320, 0x80);
            this.ty82yRj9El1.TabIndex = 7;
            this.ty82yRj9El1.TabStop = false;
            this.ty82yRj9El1.Text = "Connect to a database";
            this.NF52yClDaru.Image = null;
            this.NF52yClDaru.Location = new Point(0x20, 0x5c);
            this.NF52yClDaru.Name = "tbDatabaseFile";
            this.NF52yClDaru.Size = new Size(0x114, 0x15);
            this.NF52yClDaru.TabIndex = 3;
            this.NF52yClDaru.ButtonClick += new EventHandler(this.u052yTl6Com);
            this.Foc2yjCHsfO.AutoSize = true;
            this.Foc2yjCHsfO.Location = new Point(12, 0x48);
            this.Foc2yjCHsfO.Name = "rbDatabaseFile";
            this.Foc2yjCHsfO.Size = new Size(0x87, 0x11);
            this.Foc2yjCHsfO.TabIndex = 2;
            this.Foc2yjCHsfO.TabStop = true;
            this.Foc2yjCHsfO.Text = "Attach a database file:";
            this.Foc2yjCHsfO.UseVisualStyleBackColor = true;
            this.Foc2yjCHsfO.CheckedChanged += new EventHandler(this.xRb2yvP17w8);
            this.pGm2yEnm3p1.FormattingEnabled = true;
            this.pGm2yEnm3p1.Location = new Point(0x20, 40);
            this.pGm2yEnm3p1.Name = "cbxDatabaseName";
            this.pGm2yEnm3p1.Size = new Size(0x114, 0x15);
            this.pGm2yEnm3p1.TabIndex = 1;
            this.pGm2yEnm3p1.DropDown += new EventHandler(this.Q7U2yLxHDn8);
            this.vfJ2yU8ANP7.AutoSize = true;
            this.vfJ2yU8ANP7.Location = new Point(12, 20);
            this.vfJ2yU8ANP7.Name = "rbDatabaseName";
            this.vfJ2yU8ANP7.Size = new Size(0xba, 0x11);
            this.vfJ2yU8ANP7.TabIndex = 0;
            this.vfJ2yU8ANP7.TabStop = true;
            this.vfJ2yU8ANP7.Text = "Select or enter a database name:";
            this.vfJ2yU8ANP7.UseVisualStyleBackColor = true;
            this.vfJ2yU8ANP7.CheckedChanged += new EventHandler(this.xRb2yvP17w8);
            this.kXy2y9j8qcu.FormattingEnabled = true;
            this.kXy2y9j8qcu.Location = new Point(8, 0x18);
            this.kXy2y9j8qcu.Name = "cbxServer";
            this.kXy2y9j8qcu.Size = new Size(320, 0x15);
            this.kXy2y9j8qcu.TabIndex = 6;
            this.kXy2y9j8qcu.TextChanged += new EventHandler(this.ehN2yOws5G3);
            this.kXy2y9j8qcu.DropDown += new EventHandler(this.Lqk2yNX6qKC);
            this.EvI2yGpA3Ah.AutoSize = true;
            this.EvI2yGpA3Ah.Location = new Point(8, 8);
            this.EvI2yGpA3Ah.Name = "lblServer";
            this.EvI2yGpA3Ah.Size = new Size(0x48, 13);
            this.EvI2yGpA3Ah.TabIndex = 5;
            this.EvI2yGpA3Ah.Text = "Server name:";
            this.mdv2y3bA5fH.Controls.Add(this.fSp2yWMaNWY);
            this.mdv2y3bA5fH.Controls.Add(this.hxR2yed40kI);
            this.mdv2y3bA5fH.Controls.Add(this.jiB2ybpE06v);
            this.mdv2y3bA5fH.Controls.Add(this.NQq2ywKw4h9);
            this.mdv2y3bA5fH.Controls.Add(this.Id32yh1C9xY);
            this.mdv2y3bA5fH.Controls.Add(this.Qxw2yFEatgM);
            this.mdv2y3bA5fH.Controls.Add(this.xSp2yDriv3r);
            this.mdv2y3bA5fH.Location = new Point(8, 0x34);
            this.mdv2y3bA5fH.Name = "gbServerLogon";
            this.mdv2y3bA5fH.Size = new Size(320, 0x90);
            this.mdv2y3bA5fH.TabIndex = 4;
            this.mdv2y3bA5fH.TabStop = false;
            this.mdv2y3bA5fH.Text = "Log on to the server";
            this.fSp2yWMaNWY.AutoSize = true;
            this.fSp2yWMaNWY.Location = new Point(120, 0x74);
            this.fSp2yWMaNWY.Name = "cbSavePassword";
            this.fSp2yWMaNWY.Size = new Size(0x74, 0x11);
            this.fSp2yWMaNWY.TabIndex = 4;
            this.fSp2yWMaNWY.Text = "Save my password";
            this.fSp2yWMaNWY.UseVisualStyleBackColor = true;
            this.hxR2yed40kI.Location = new Point(120, 0x5c);
            this.hxR2yed40kI.Name = "tbPassword";
            this.hxR2yed40kI.Size = new Size(0xbc, 20);
            this.hxR2yed40kI.TabIndex = 3;
            this.hxR2yed40kI.UseSystemPasswordChar = true;
            this.hxR2yed40kI.TextChanged += new EventHandler(this.ehN2yOws5G3);
            this.jiB2ybpE06v.Location = new Point(120, 0x44);
            this.jiB2ybpE06v.Name = "tbUserName";
            this.jiB2ybpE06v.Size = new Size(0xbc, 20);
            this.jiB2ybpE06v.TabIndex = 3;
            this.jiB2ybpE06v.TextChanged += new EventHandler(this.ehN2yOws5G3);
            this.NQq2ywKw4h9.AutoSize = true;
            this.NQq2ywKw4h9.Location = new Point(0x1c, 0x60);
            this.NQq2ywKw4h9.Name = "lblPassword";
            this.NQq2ywKw4h9.Size = new Size(0x39, 13);
            this.NQq2ywKw4h9.TabIndex = 2;
            this.NQq2ywKw4h9.Text = "Password:";
            this.Id32yh1C9xY.AutoSize = true;
            this.Id32yh1C9xY.Location = new Point(0x1c, 0x48);
            this.Id32yh1C9xY.Name = "lblUserName";
            this.Id32yh1C9xY.Size = new Size(0x3e, 13);
            this.Id32yh1C9xY.TabIndex = 1;
            this.Id32yh1C9xY.Text = "User name:";
            this.Qxw2yFEatgM.AutoSize = true;
            this.Qxw2yFEatgM.Location = new Point(12, 0x2c);
            this.Qxw2yFEatgM.Name = "rbUseSql";
            this.Qxw2yFEatgM.Size = new Size(0xad, 0x11);
            this.Qxw2yFEatgM.TabIndex = 0;
            this.Qxw2yFEatgM.TabStop = true;
            this.Qxw2yFEatgM.Text = "Use SQL Server Authentication";
            this.Qxw2yFEatgM.UseVisualStyleBackColor = true;
            this.Qxw2yFEatgM.CheckedChanged += new EventHandler(this.ehN2yOws5G3);
            this.xSp2yDriv3r.AutoSize = true;
            this.xSp2yDriv3r.Location = new Point(12, 20);
            this.xSp2yDriv3r.Name = "rbUseWindows";
            this.xSp2yDriv3r.Size = new Size(0xa2, 0x11);
            this.xSp2yDriv3r.TabIndex = 0;
            this.xSp2yDriv3r.TabStop = true;
            this.xSp2yDriv3r.Text = "Use Windows Authentication";
            this.xSp2yDriv3r.UseVisualStyleBackColor = true;
            this.xSp2yDriv3r.CheckedChanged += new EventHandler(this.ehN2yOws5G3);
            this.iA62yq1K3gp.Location = new Point(8, 360);
            this.iA62yq1K3gp.Name = "labelLine1";
            this.iA62yq1K3gp.Size = new Size(320, 0x10);
            this.iA62yq1K3gp.TabIndex = 9;
            this.qlj2yKbVKAj.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.qlj2yKbVKAj.AutoSize = true;
            this.qlj2yKbVKAj.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.qlj2yKbVKAj.Location = new Point(250, 0x150);
            this.qlj2yKbVKAj.Name = "btnAdvanced";
            this.qlj2yKbVKAj.Size = new Size(0x4d, 0x17);
            this.qlj2yKbVKAj.TabIndex = 8;
            this.qlj2yKbVKAj.Text = "Advanced...";
            this.qlj2yKbVKAj.UseVisualStyleBackColor = true;
            this.qlj2yKbVKAj.Click += new EventHandler(this.OuO2ys8WGUe);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.Controls.Add(this.iA62yq1K3gp);
            base.Controls.Add(this.qlj2yKbVKAj);
            base.Controls.Add(this.ty82yRj9El1);
            base.Controls.Add(this.kXy2y9j8qcu);
            base.Controls.Add(this.EvI2yGpA3Ah);
            base.Controls.Add(this.mdv2y3bA5fH);
            base.Name = "MsSqlConnectionEditor";
            base.Size = new Size(0x150, 0x17a);
            this.ty82yRj9El1.ResumeLayout(false);
            this.ty82yRj9El1.PerformLayout();
            this.mdv2y3bA5fH.ResumeLayout(false);
            this.mdv2y3bA5fH.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xRb2yvP17w8(object  , EventArgs  )
        {
            bool flag = this.Qxw2yFEatgM.Checked;
            this.Id32yh1C9xY.Enabled = flag;
            this.NQq2ywKw4h9.Enabled = flag;
            this.jiB2ybpE06v.Enabled = flag;
            this.hxR2yed40kI.Enabled = flag;
            this.fSp2yWMaNWY.Enabled = flag;
            this.ty82yRj9El1.Enabled = (this.kXy2y9j8qcu.Text != "") && (this.xSp2yDriv3r.Checked || (this.jiB2ybpE06v.Text != ""));
            this.pGm2yEnm3p1.Enabled = this.vfJ2yU8ANP7.Checked;
            this.NF52yClDaru.Enabled = this.Foc2yjCHsfO.Checked;
        }
    }
}

