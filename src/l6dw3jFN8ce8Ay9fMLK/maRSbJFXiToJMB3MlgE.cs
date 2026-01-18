namespace l6dw3jFN8ce8Ay9fMLK
{
    using FastReport.Data;
    using FastReport.Data.ConnectionEditors;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class maRSbJFXiToJMB3MlgE : BaseDialogForm
    {
        private IContainer M81I86MaDQZ;
        private GroupBox CI8I8BD7yST;
        private ComboBox uZ6I8yihblJ;
        private CheckBox qlUI8uuVvD6;
        private Button cbuI8rSa6ut;
        private CheckBox MbaI8cA3A5F;
        private DataConnectionBase tZFI8J233Vt;
        private ConnectionEditorBase AXZI8zgnoS8;
        private bool EfWI5ZbiVpB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public maRSbJFXiToJMB3MlgE()
        {
            this.JARI8F1clgK();
            this.Localize();
            this.HNgI8DkptWU();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ARfI8PX1ZT5(object  , EventArgs  )
        {
            this.hkwI8qfnyha(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AWiI8QEPwpL(bool  )
        {
            this.EfWI5ZbiVpB =  ;
            if ( )
            {
                this.uZ6I8yihblJ.Items.Clear();
                this.uZ6I8yihblJ.Items.Add(RegisteredObjects.H3oIAMctmIp(this.Connection));
                this.uZ6I8yihblJ.SelectedIndex = 0;
                this.uZ6I8yihblJ.Enabled = false;
                this.qlUI8uuVvD6.Enabled = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.M81I86MaDQZ != null))
            {
                this.M81I86MaDQZ.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool hkwI8qfnyha(bool  )
        {
            string connectionString = this.tZFI8J233Vt.ConnectionString;
            this.tZFI8J233Vt.ConnectionString = this.AXZI8zgnoS8.ConnectionString;
            bool flag = true;
            string message = "";
            try
            {
                this.tZFI8J233Vt.TestConnection();
            }
            catch (Exception exception1)
            {
                flag = false;
                message = exception1.Message;
            }
            this.tZFI8J233Vt.ConnectionString = connectionString;
            if (flag &&  )
            {
                Dyta3Wx934djXSeCRgt.aejS9l8u7M(Res.Get("Forms,Connection,TestSuccesful"));
            }
            else if (!flag)
            {
                Dyta3Wx934djXSeCRgt.trRSE409WX(message);
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HNgI8DkptWU()
        {
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            string prop = Config.Root.FindItem("Forms").FindItem(base.Name).GetProp("ConnectionType");
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && info.Object.IsSubclassOf(typeof(DataConnectionBase)))
                {
                    this.uZ6I8yihblJ.Items.Add(info);
                    if (info.Object.Name == prop)
                    {
                        this.uZ6I8yihblJ.SelectedIndex = this.uZ6I8yihblJ.Items.Count - 1;
                        this.qlUI8uuVvD6.Checked = true;
                    }
                }
            }
            if (this.uZ6I8yihblJ.SelectedIndex == -1)
            {
                this.uZ6I8yihblJ.SelectedIndex = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool j30I8fIiDXS() => 
            this.EfWI5ZbiVpB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JARI8F1clgK()
        {
            this.CI8I8BD7yST = new GroupBox();
            this.qlUI8uuVvD6 = new CheckBox();
            this.uZ6I8yihblJ = new ComboBox();
            this.cbuI8rSa6ut = new Button();
            this.MbaI8cA3A5F = new CheckBox();
            this.CI8I8BD7yST.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0xac, 0x77);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0xfc, 0x77);
            this.CI8I8BD7yST.Controls.Add(this.qlUI8uuVvD6);
            this.CI8I8BD7yST.Controls.Add(this.uZ6I8yihblJ);
            this.CI8I8BD7yST.Location = new Point(8, 4);
            this.CI8I8BD7yST.Name = "gbSelect";
            this.CI8I8BD7yST.Size = new Size(320, 0x4c);
            this.CI8I8BD7yST.TabIndex = 1;
            this.CI8I8BD7yST.TabStop = false;
            this.CI8I8BD7yST.Text = "Select connection type";
            this.qlUI8uuVvD6.AutoSize = true;
            this.qlUI8uuVvD6.Location = new Point(12, 0x30);
            this.qlUI8uuVvD6.Name = "cbAlwaysUse";
            this.qlUI8uuVvD6.Size = new Size(0x9b, 0x11);
            this.qlUI8uuVvD6.TabIndex = 1;
            this.qlUI8uuVvD6.Text = "Always use this connection";
            this.qlUI8uuVvD6.UseVisualStyleBackColor = true;
            this.uZ6I8yihblJ.DrawMode = DrawMode.OwnerDrawFixed;
            this.uZ6I8yihblJ.DropDownStyle = ComboBoxStyle.DropDownList;
            this.uZ6I8yihblJ.FormattingEnabled = true;
            this.uZ6I8yihblJ.Location = new Point(12, 20);
            this.uZ6I8yihblJ.Name = "cbxConnections";
            this.uZ6I8yihblJ.Size = new Size(0x128, 0x15);
            this.uZ6I8yihblJ.TabIndex = 0;
            this.uZ6I8yihblJ.DrawItem += new DrawItemEventHandler(this.o8fI8KJARA7);
            this.uZ6I8yihblJ.SelectedIndexChanged += new EventHandler(this.RkJI80YVSyV);
            this.cbuI8rSa6ut.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.cbuI8rSa6ut.AutoSize = true;
            this.cbuI8rSa6ut.Enabled = false;
            this.cbuI8rSa6ut.Location = new Point(8, 0x76);
            this.cbuI8rSa6ut.Name = "btnTest";
            this.cbuI8rSa6ut.Size = new Size(0x5d, 0x17);
            this.cbuI8rSa6ut.TabIndex = 2;
            this.cbuI8rSa6ut.Text = "Test connection";
            this.cbuI8rSa6ut.UseVisualStyleBackColor = true;
            this.cbuI8rSa6ut.Click += new EventHandler(this.ARfI8PX1ZT5);
            this.MbaI8cA3A5F.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.MbaI8cA3A5F.AutoSize = true;
            this.MbaI8cA3A5F.Location = new Point(8, 0x5c);
            this.MbaI8cA3A5F.Name = "cbLoginPrompt";
            this.MbaI8cA3A5F.Size = new Size(0x58, 0x11);
            this.MbaI8cA3A5F.TabIndex = 3;
            this.MbaI8cA3A5F.Text = "Login prompt";
            this.MbaI8cA3A5F.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x151, 0x97);
            base.Controls.Add(this.MbaI8cA3A5F);
            base.Controls.Add(this.cbuI8rSa6ut);
            base.Controls.Add(this.CI8I8BD7yST);
            base.Name = "ConnectionForm";
            this.Text = "Connection";
            base.FormClosed += new FormClosedEventHandler(this.kj1I8aHtaje);
            base.FormClosing += new FormClosingEventHandler(this.ndCI8mdH3FX);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.CI8I8BD7yST, 0);
            base.Controls.SetChildIndex(this.cbuI8rSa6ut, 0);
            base.Controls.SetChildIndex(this.MbaI8cA3A5F, 0);
            this.CI8I8BD7yST.ResumeLayout(false);
            this.CI8I8BD7yST.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kj1I8aHtaje(object  , FormClosedEventArgs  )
        {
            if (this.qlUI8uuVvD6.Checked)
            {
                Config.Root.FindItem("Forms").FindItem(base.Name).SetProp("ConnectionType", (this.uZ6I8yihblJ.SelectedItem as ObjectInfo).Object.Name);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,Connection");
            this.Text = res.Get("");
            this.CI8I8BD7yST.Text = res.Get("Select");
            this.qlUI8uuVvD6.Text = res.Get("AlwaysUse");
            this.MbaI8cA3A5F.Text = res.Get("LoginPrompt");
            this.cbuI8rSa6ut.Text = res.Get("Test");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ndCI8mdH3FX(object  , FormClosingEventArgs  )
        {
            if ((base.DialogResult == DialogResult.OK) && ((this.tZFI8J233Vt != null) && (this.AXZI8zgnoS8 != null)))
            {
                this.tZFI8J233Vt.LoginPrompt = this.MbaI8cA3A5F.Checked;
                if (this.tZFI8J233Vt.LoginPrompt || this.hkwI8qfnyha(false))
                {
                    this.tZFI8J233Vt.ConnectionString = this.AXZI8zgnoS8.ConnectionString;
                }
                else
                {
                     .Cancel = true;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o8fI8KJARA7(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                ObjectInfo info = this.uZ6I8yihblJ.Items[ .Index] as ObjectInfo;
                TextRenderer.DrawText( .Graphics, Res.TryGet(info.Text),  .Font,  .Bounds.Location,  .ForeColor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RkJI80YVSyV(object  , EventArgs  )
        {
            this.qlUI8uuVvD6.Checked = false;
            base.SuspendLayout();
            if (this.AXZI8zgnoS8 != null)
            {
                this.AXZI8zgnoS8.Dispose();
            }
            if (!this.EfWI5ZbiVpB)
            {
                if (this.tZFI8J233Vt != null)
                {
                    this.tZFI8J233Vt.Dispose();
                }
                this.tZFI8J233Vt = null;
                Type type = (this.uZ6I8yihblJ.SelectedItem as ObjectInfo).Object;
                this.tZFI8J233Vt = Activator.CreateInstance(type) as DataConnectionBase;
            }
            this.AXZI8zgnoS8 = this.tZFI8J233Vt.GetEditor();
            if (this.AXZI8zgnoS8 == null)
            {
                base.ClientSize = new Size(base.ClientSize.Width, ((this.CI8I8BD7yST.Bottom + this.MbaI8cA3A5F.Height) + base.btnOk.Height) + (this.CI8I8BD7yST.Top * 5));
            }
            else
            {
                this.AXZI8zgnoS8.Parent = this;
                this.AXZI8zgnoS8.Location = new Point(0, this.CI8I8BD7yST.Bottom);
                this.AXZI8zgnoS8.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
                base.PerformAutoScale();
                this.AXZI8zgnoS8.UpdateLayout();
                base.ClientSize = new Size(base.ClientSize.Width, ((this.AXZI8zgnoS8.Bottom + this.MbaI8cA3A5F.Height) + base.btnOk.Height) + (this.CI8I8BD7yST.Top * 5));
            }
            base.ResumeLayout();
            this.Refresh();
            if ((this.tZFI8J233Vt != null) && (this.AXZI8zgnoS8 != null))
            {
                this.AXZI8zgnoS8.ConnectionString = this.tZFI8J233Vt.ConnectionString;
                this.MbaI8cA3A5F.Checked = this.tZFI8J233Vt.LoginPrompt;
            }
            this.cbuI8rSa6ut.Enabled = !ReferenceEquals(this.tZFI8J233Vt, null);
        }

        public DataConnectionBase Connection
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tZFI8J233Vt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tZFI8J233Vt = value;
        }
    }
}

