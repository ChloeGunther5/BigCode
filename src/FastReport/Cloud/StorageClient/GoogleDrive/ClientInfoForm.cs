namespace FastReport.Cloud.StorageClient.GoogleDrive
{
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ClientInfoForm : BaseDialogForm
    {
        private string CQSMqRpb7b = "";
        private string Pn5MKHNLOl = "";
        private IContainer JwuMaKuoAE;
        private Label xHbMmF3lPS;
        private Label IscM0bHjb0;
        private TextBox ae9MPR0reF;
        private TextBox VKQMHoF1hx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ClientInfoForm()
        {
            this.ocpMDQH6Zx();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.JwuMaKuoAE != null))
            {
                this.JwuMaKuoAE.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Cloud,SkyDrive");
            this.Text = res.Get("ClientInfoDialog");
            this.xHbMmF3lPS.Text = res.Get("ClientId");
            this.IscM0bHjb0.Text = res.Get("ClientSecret");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ocpMDQH6Zx()
        {
            this.xHbMmF3lPS = new Label();
            this.IscM0bHjb0 = new Label();
            this.ae9MPR0reF = new TextBox();
            this.VKQMHoF1hx = new TextBox();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0xe2, 0x40);
            base.btnOk.Click += new EventHandler(this.Pr2MFmGjf4);
            base.btnCancel.Location = new Point(0x133, 0x40);
            this.xHbMmF3lPS.AutoSize = true;
            this.xHbMmF3lPS.Location = new Point(12, 15);
            this.xHbMmF3lPS.Name = "labelClientId";
            this.xHbMmF3lPS.Size = new Size(0x34, 13);
            this.xHbMmF3lPS.TabIndex = 1;
            this.xHbMmF3lPS.Text = "Client ID:";
            this.IscM0bHjb0.AutoSize = true;
            this.IscM0bHjb0.Location = new Point(12, 0x29);
            this.IscM0bHjb0.Name = "labelClientSecret";
            this.IscM0bHjb0.Size = new Size(0x48, 13);
            this.IscM0bHjb0.TabIndex = 2;
            this.IscM0bHjb0.Text = "Client Secret:";
            this.ae9MPR0reF.Location = new Point(0x8e, 12);
            this.ae9MPR0reF.Name = "tbClientId";
            this.ae9MPR0reF.Size = new Size(240, 20);
            this.ae9MPR0reF.TabIndex = 3;
            this.VKQMHoF1hx.Location = new Point(0x8e, 0x26);
            this.VKQMHoF1hx.Name = "tbClientSecret";
            this.VKQMHoF1hx.Size = new Size(240, 20);
            this.VKQMHoF1hx.TabIndex = 4;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x18a, 0x63);
            base.Controls.Add(this.ae9MPR0reF);
            base.Controls.Add(this.VKQMHoF1hx);
            base.Controls.Add(this.IscM0bHjb0);
            base.Controls.Add(this.xHbMmF3lPS);
            base.Name = "ClientInfoForm";
            this.Text = "Client Info";
            base.Controls.SetChildIndex(this.xHbMmF3lPS, 0);
            base.Controls.SetChildIndex(this.IscM0bHjb0, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.VKQMHoF1hx, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.ae9MPR0reF, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Pr2MFmGjf4(object  , EventArgs  )
        {
            this.CQSMqRpb7b = this.ae9MPR0reF.Text;
            this.Pn5MKHNLOl = this.VKQMHoF1hx.Text;
            base.Close();
        }

        public string Id =>
            this.CQSMqRpb7b;

        public string Secret =>
            this.Pn5MKHNLOl;
    }
}

