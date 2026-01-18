namespace niPOhBd7Yogxwelk7SX
{
    using FastReport.Controls;
    using FastReport.Data.ConnectionEditors;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Odbc;
    using System.Data.OleDb;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Windows.Forms;

    internal class UpYVAZdTPj7Kdy0hfkx : ConnectionEditorBase
    {
        private IContainer TjxeSaaTvx;
        private LabelLine eJ2e7tA5Be;
        private Button DmMe4hA7lk;
        private GroupBox wHVe1c85hj;
        private TextBoxButton KkReOpLhFs;
        private RadioButton YcVevKa1gt;
        private ComboBox mMweNfhWF0;
        private RadioButton QOSeLUZwfH;
        private GroupBox NJceTksnHq;
        private TextBox J3wesJOvtu;
        private TextBox JYretJVCwd;
        private Label kRheR5wX5w;
        private Label HrHeClN3Te;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public UpYVAZdTPj7Kdy0hfkx()
        {
            this.MRleiJIkS0();
            this.m9OeM9jwEB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void c3eenoxVOT(object  , EventArgs  )
        {
            string str = this.g7felUGUNI(base.ConnectionString);
            if (!string.IsNullOrEmpty(str))
            {
                base.ConnectionString = str;
            }
        }

        [DllImport("odbc32.dll", EntryPoint="SQLDisconnect")]
        private static extern short D81eo7oGpW(IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.TjxeSaaTvx != null))
            {
                this.TjxeSaaTvx.Dispose();
            }
            base.Dispose( );
        }

        [DllImport("odbc32.dll", EntryPoint="SQLAllocConnect")]
        private static extern short ENweggLtpQ(IntPtr  , out IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool g5BeA3XPwP(short  ) => 
            (  & -2) == 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string g7felUGUNI(string  )
        {
            string str;
            IntPtr handle = base.FindForm().Handle;
            IntPtr zero = IntPtr.Zero;
            IntPtr ptr3 = IntPtr.Zero;
            StringBuilder builder = new StringBuilder(0x400);
            short num = 0;
            short num2 = 0;
            try
            {
                if (!g5BeA3XPwP(KZXeI94DL5(out zero)))
                {
                    throw new Exception("ODBC SQLAllocEnv Failed");
                }
                if (!g5BeA3XPwP(ENweggLtpQ(zero, out ptr3)))
                {
                    throw new Exception("ODBC SQLAllocConnect Failed");
                }
                num2 = oqpeVKdGQS(ptr3, handle,  , (short)  .Length, builder, 0x400, out num, 2);
                if (!g5BeA3XPwP(num2) && (num2 != 100))
                {
                    num2 = oqpeVKdGQS(ptr3, handle, null, 0, builder, 0x400, out num, 2);
                }
                if (!g5BeA3XPwP(num2) && (num2 != 100))
                {
                    throw new Exception("ODBC Connection Failed");
                }
                D81eo7oGpW(ptr3);
                str = builder.ToString();
            }
            finally
            {
                if (ptr3 != IntPtr.Zero)
                {
                    Nnbep5j9C0(ptr3);
                }
                if (zero != IntPtr.Zero)
                {
                    GgXeYeZBdJ(zero);
                }
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionString()
        {
            OdbcConnectionStringBuilder builder = new OdbcConnectionStringBuilder(this.KkReOpLhFs.Text);
            if (!string.IsNullOrEmpty(this.JYretJVCwd.Text))
            {
                builder.Add("uid", this.JYretJVCwd.Text);
            }
            else
            {
                builder.Remove("uid");
            }
            if (!string.IsNullOrEmpty(this.J3wesJOvtu.Text))
            {
                builder.Add("pwd", this.J3wesJOvtu.Text);
            }
            else
            {
                builder.Remove("pwd");
            }
            return builder.ToString();
        }

        [DllImport("odbc32.dll", EntryPoint="SQLFreeEnv")]
        private static extern short GgXeYeZBdJ(IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kPOeXpqjX7(object  , EventArgs  )
        {
            using (AdvancedConnectionPropertiesForm form = new AdvancedConnectionPropertiesForm())
            {
                OdbcConnectionStringBuilder builder = new OdbcConnectionStringBuilder(base.ConnectionString) {
                    BrowsableConnectionString = false
                };
                form.AdvancedProperties = builder;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    base.ConnectionString = form.AdvancedProperties.ToString();
                }
            }
        }

        [DllImport("odbc32.dll", EntryPoint="SQLAllocEnv")]
        private static extern short KZXeI94DL5(out IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m9OeM9jwEB()
        {
            MyRes res = new MyRes("ConnectionEditors,Odbc");
            this.wHVe1c85hj.Text = res.Get("DataSource");
            this.QOSeLUZwfH.Text = res.Get("DsName");
            this.YcVevKa1gt.Text = res.Get("ConnString");
            this.NJceTksnHq.Text = res.Get("Login");
            res = new MyRes("ConnectionEditors,Common");
            this.HrHeClN3Te.Text = res.Get("UserName");
            this.kRheR5wX5w.Text = res.Get("Password");
            this.DmMe4hA7lk.Text = Res.Get("Buttons,Advanced");
            this.KkReOpLhFs.Image = Res.GetImage(0x44);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MRleiJIkS0()
        {
            this.eJ2e7tA5Be = new LabelLine();
            this.DmMe4hA7lk = new Button();
            this.wHVe1c85hj = new GroupBox();
            this.KkReOpLhFs = new TextBoxButton();
            this.YcVevKa1gt = new RadioButton();
            this.mMweNfhWF0 = new ComboBox();
            this.QOSeLUZwfH = new RadioButton();
            this.NJceTksnHq = new GroupBox();
            this.J3wesJOvtu = new TextBox();
            this.JYretJVCwd = new TextBox();
            this.kRheR5wX5w = new Label();
            this.HrHeClN3Te = new Label();
            this.wHVe1c85hj.SuspendLayout();
            this.NJceTksnHq.SuspendLayout();
            base.SuspendLayout();
            this.eJ2e7tA5Be.Location = new Point(10, 0xf8);
            this.eJ2e7tA5Be.Name = "labelLine1";
            this.eJ2e7tA5Be.Size = new Size(320, 0x10);
            this.eJ2e7tA5Be.TabIndex = 13;
            this.DmMe4hA7lk.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.DmMe4hA7lk.AutoSize = true;
            this.DmMe4hA7lk.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.DmMe4hA7lk.Location = new Point(0xfc, 0xe0);
            this.DmMe4hA7lk.Name = "btnAdvanced";
            this.DmMe4hA7lk.Size = new Size(0x4d, 0x17);
            this.DmMe4hA7lk.TabIndex = 12;
            this.DmMe4hA7lk.Text = "Advanced...";
            this.DmMe4hA7lk.UseVisualStyleBackColor = true;
            this.DmMe4hA7lk.Click += new EventHandler(this.kPOeXpqjX7);
            this.wHVe1c85hj.Controls.Add(this.KkReOpLhFs);
            this.wHVe1c85hj.Controls.Add(this.YcVevKa1gt);
            this.wHVe1c85hj.Controls.Add(this.mMweNfhWF0);
            this.wHVe1c85hj.Controls.Add(this.QOSeLUZwfH);
            this.wHVe1c85hj.Location = new Point(8, 4);
            this.wHVe1c85hj.Name = "gbDatasource";
            this.wHVe1c85hj.Size = new Size(320, 0x80);
            this.wHVe1c85hj.TabIndex = 11;
            this.wHVe1c85hj.TabStop = false;
            this.wHVe1c85hj.Text = "Data source";
            this.KkReOpLhFs.Image = null;
            this.KkReOpLhFs.Location = new Point(0x20, 0x5c);
            this.KkReOpLhFs.Name = "tbConnectionString";
            this.KkReOpLhFs.Size = new Size(0x114, 0x15);
            this.KkReOpLhFs.TabIndex = 3;
            this.KkReOpLhFs.ButtonClick += new EventHandler(this.c3eenoxVOT);
            this.YcVevKa1gt.AutoSize = true;
            this.YcVevKa1gt.Location = new Point(12, 0x48);
            this.YcVevKa1gt.Name = "rbConnectionString";
            this.YcVevKa1gt.Size = new Size(0x84, 0x11);
            this.YcVevKa1gt.TabIndex = 2;
            this.YcVevKa1gt.TabStop = true;
            this.YcVevKa1gt.Text = "Use connection string:";
            this.YcVevKa1gt.UseVisualStyleBackColor = true;
            this.YcVevKa1gt.CheckedChanged += new EventHandler(this.V5ie8sgcPX);
            this.mMweNfhWF0.DropDownStyle = ComboBoxStyle.DropDownList;
            this.mMweNfhWF0.FormattingEnabled = true;
            this.mMweNfhWF0.Location = new Point(0x20, 40);
            this.mMweNfhWF0.Name = "cbxDsName";
            this.mMweNfhWF0.Size = new Size(0x114, 0x15);
            this.mMweNfhWF0.TabIndex = 1;
            this.mMweNfhWF0.SelectedIndexChanged += new EventHandler(this.pSYe5i4SOb);
            this.QOSeLUZwfH.AutoSize = true;
            this.QOSeLUZwfH.Location = new Point(12, 20);
            this.QOSeLUZwfH.Name = "rbDsName";
            this.QOSeLUZwfH.Size = new Size(210, 0x11);
            this.QOSeLUZwfH.TabIndex = 0;
            this.QOSeLUZwfH.TabStop = true;
            this.QOSeLUZwfH.Text = "Use user or system data source name:";
            this.QOSeLUZwfH.UseVisualStyleBackColor = true;
            this.QOSeLUZwfH.CheckedChanged += new EventHandler(this.V5ie8sgcPX);
            this.NJceTksnHq.Controls.Add(this.J3wesJOvtu);
            this.NJceTksnHq.Controls.Add(this.JYretJVCwd);
            this.NJceTksnHq.Controls.Add(this.kRheR5wX5w);
            this.NJceTksnHq.Controls.Add(this.HrHeClN3Te);
            this.NJceTksnHq.Location = new Point(8, 0x88);
            this.NJceTksnHq.Name = "gbLogin";
            this.NJceTksnHq.Size = new Size(320, 80);
            this.NJceTksnHq.TabIndex = 10;
            this.NJceTksnHq.TabStop = false;
            this.NJceTksnHq.Text = "Login";
            this.J3wesJOvtu.Location = new Point(120, 0x2c);
            this.J3wesJOvtu.Name = "tbPassword";
            this.J3wesJOvtu.Size = new Size(0xbc, 20);
            this.J3wesJOvtu.TabIndex = 3;
            this.J3wesJOvtu.UseSystemPasswordChar = true;
            this.JYretJVCwd.Location = new Point(120, 20);
            this.JYretJVCwd.Name = "tbUserName";
            this.JYretJVCwd.Size = new Size(0xbc, 20);
            this.JYretJVCwd.TabIndex = 3;
            this.kRheR5wX5w.AutoSize = true;
            this.kRheR5wX5w.Location = new Point(12, 0x30);
            this.kRheR5wX5w.Name = "lblPassword";
            this.kRheR5wX5w.Size = new Size(0x39, 13);
            this.kRheR5wX5w.TabIndex = 2;
            this.kRheR5wX5w.Text = "Password:";
            this.HrHeClN3Te.AutoSize = true;
            this.HrHeClN3Te.Location = new Point(12, 0x18);
            this.HrHeClN3Te.Name = "lblUserName";
            this.HrHeClN3Te.Size = new Size(0x3e, 13);
            this.HrHeClN3Te.TabIndex = 1;
            this.HrHeClN3Te.Text = "User name:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.Controls.Add(this.eJ2e7tA5Be);
            base.Controls.Add(this.DmMe4hA7lk);
            base.Controls.Add(this.wHVe1c85hj);
            base.Controls.Add(this.NJceTksnHq);
            base.Name = "OdbcConnectionEditor";
            base.Size = new Size(0x150, 0x10a);
            this.wHVe1c85hj.ResumeLayout(false);
            this.wHVe1c85hj.PerformLayout();
            this.NJceTksnHq.ResumeLayout(false);
            this.NJceTksnHq.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [DllImport("odbc32.dll", EntryPoint="SQLFreeConnect")]
        private static extern short Nnbep5j9C0(IntPtr  );
        [DllImport("odbc32.dll", EntryPoint="SQLDriverConnect", CharSet=CharSet.Ansi)]
        private static extern short oqpeVKdGQS(IntPtr  , IntPtr  , string  , short  , StringBuilder  , short  , out short  , ushort  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PNnekKQ9pV()
        {
            DataTable table = new DataTable {
                Locale = CultureInfo.InvariantCulture
            };
            try
            {
                OleDbDataReader enumerator = OleDbEnumerator.GetEnumerator(Type.GetTypeFromCLSID(new Guid("C8B522CD-5CF3-11ce-ADE5-00AA0044773D")));
                using (enumerator)
                {
                    table.Load(enumerator);
                }
            }
            catch
            {
            }
            this.mMweNfhWF0.Items.Clear();
            foreach (DataRow row in table.Rows)
            {
                this.mMweNfhWF0.Items.Add(row["SOURCES_NAME"].ToString());
            }
            this.mMweNfhWF0.Sorted = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pSYe5i4SOb(object  , EventArgs  )
        {
            this.KkReOpLhFs.Text = new OdbcConnectionStringBuilder(this.KkReOpLhFs.Text) { ["Dsn"] = this.mMweNfhWF0.SelectedItem as string }.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetConnectionString(string  )
        {
            OdbcConnectionStringBuilder builder = new OdbcConnectionStringBuilder( );
            this.PNnekKQ9pV();
            if (string.IsNullOrEmpty( ))
            {
                this.QOSeLUZwfH.Checked = true;
            }
            else if (builder.ContainsKey("Dsn"))
            {
                string str = builder["Dsn"] as string;
                if (!this.mMweNfhWF0.Items.Contains(str) || (builder.Count != 1))
                {
                    this.YcVevKa1gt.Checked = true;
                }
                else
                {
                    this.mMweNfhWF0.SelectedIndex = this.mMweNfhWF0.Items.IndexOf(str);
                    this.QOSeLUZwfH.Checked = true;
                }
            }
            if (builder.ContainsKey("uid"))
            {
                this.JYretJVCwd.Text = builder["uid"] as string;
                builder.Remove("uid");
            }
            if (builder.ContainsKey("pwd"))
            {
                this.J3wesJOvtu.Text = builder["pwd"] as string;
                builder.Remove("pwd");
            }
            this.KkReOpLhFs.Text = builder.ToString();
            this.V5ie8sgcPX(this, EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V5ie8sgcPX(object  , EventArgs  )
        {
            this.mMweNfhWF0.Enabled = this.QOSeLUZwfH.Checked;
            this.KkReOpLhFs.Enabled = this.YcVevKa1gt.Checked;
        }
    }
}

