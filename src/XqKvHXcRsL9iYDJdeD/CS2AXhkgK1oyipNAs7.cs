namespace XqKvHXcRsL9iYDJdeD
{
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class CS2AXhkgK1oyipNAs7 : BaseDialogForm
    {
        private IContainer jIUkfHaVdL;
        private PictureBox JNvkQLHRj4;
        private TextBox WBpkd0U2J6;
        private Label Vs7k6bTRxu;
        private Label VDckB9nyWO;
        private TextBox rV3kymhjKf;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CS2AXhkgK1oyipNAs7()
        {
            this.yjkkPGTkQo();
            this.JNvkQLHRj4.Image = ResourceLoader.GetBitmap("password.png");
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.jIUkfHaVdL != null))
            {
                this.jIUkfHaVdL.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,AskLoginPassword");
            this.Text = res.Get("");
            this.Vs7k6bTRxu.Text = res.Get("Login");
            this.VDckB9nyWO.Text = res.Get("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yjkkPGTkQo()
        {
            this.JNvkQLHRj4 = new PictureBox();
            this.WBpkd0U2J6 = new TextBox();
            this.Vs7k6bTRxu = new Label();
            this.VDckB9nyWO = new Label();
            this.rV3kymhjKf = new TextBox();
            ((ISupportInitialize) this.JNvkQLHRj4).BeginInit();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x90, 0x54);
            base.btnOk.TabIndex = 2;
            base.btnCancel.Location = new Point(0xe0, 0x54);
            base.btnCancel.TabIndex = 3;
            this.JNvkQLHRj4.Location = new Point(12, 12);
            this.JNvkQLHRj4.Name = "pbPicture";
            this.JNvkQLHRj4.Size = new Size(0x34, 80);
            this.JNvkQLHRj4.SizeMode = PictureBoxSizeMode.AutoSize;
            this.JNvkQLHRj4.TabIndex = 4;
            this.JNvkQLHRj4.TabStop = false;
            this.WBpkd0U2J6.Location = new Point(0xc4, 40);
            this.WBpkd0U2J6.Name = "tbPassword";
            this.WBpkd0U2J6.Size = new Size(100, 20);
            this.WBpkd0U2J6.TabIndex = 1;
            this.WBpkd0U2J6.UseSystemPasswordChar = true;
            this.Vs7k6bTRxu.AutoSize = true;
            this.Vs7k6bTRxu.Location = new Point(80, 0x10);
            this.Vs7k6bTRxu.Name = "lblLogin";
            this.Vs7k6bTRxu.Size = new Size(0x23, 13);
            this.Vs7k6bTRxu.TabIndex = 7;
            this.Vs7k6bTRxu.Text = "label1";
            this.VDckB9nyWO.AutoSize = true;
            this.VDckB9nyWO.Location = new Point(80, 0x2c);
            this.VDckB9nyWO.Name = "lblPassword";
            this.VDckB9nyWO.Size = new Size(0x23, 13);
            this.VDckB9nyWO.TabIndex = 8;
            this.VDckB9nyWO.Text = "label2";
            this.rV3kymhjKf.Location = new Point(0xc4, 12);
            this.rV3kymhjKf.Name = "tbLogin";
            this.rV3kymhjKf.Size = new Size(100, 20);
            this.rV3kymhjKf.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x135, 0x76);
            base.Controls.Add(this.rV3kymhjKf);
            base.Controls.Add(this.VDckB9nyWO);
            base.Controls.Add(this.Vs7k6bTRxu);
            base.Controls.Add(this.JNvkQLHRj4);
            base.Controls.Add(this.WBpkd0U2J6);
            base.Name = "AskLoginPasswordForm";
            this.Text = "Database Login";
            base.TopMost = true;
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.WBpkd0U2J6, 0);
            base.Controls.SetChildIndex(this.JNvkQLHRj4, 0);
            base.Controls.SetChildIndex(this.Vs7k6bTRxu, 0);
            base.Controls.SetChildIndex(this.VDckB9nyWO, 0);
            base.Controls.SetChildIndex(this.rV3kymhjKf, 0);
            ((ISupportInitialize) this.JNvkQLHRj4).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        public string Login =>
            this.rV3kymhjKf.Text;

        public string Password =>
            this.WBpkd0U2J6.Text;
    }
}

