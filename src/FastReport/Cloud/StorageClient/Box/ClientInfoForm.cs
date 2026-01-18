namespace FastReport.Cloud.StorageClient.Box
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
        private IContainer BXrMJ9TUA3;
        private Label cGVMzpQUKI;
        private Label CDtiZvaOYd;
        private TextBox Shxi2QKLYD;
        private TextBox SYNiIpXswe;
        private string gXuigvf71i = "";
        private string SD3iV3ds4m = "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ClientInfoForm()
        {
            this.oOIMrxkp5X();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.BXrMJ9TUA3 != null))
            {
                this.BXrMJ9TUA3.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Cloud,Box");
            this.Text = res.Get("ClientInfoDialog");
            this.cGVMzpQUKI.Text = res.Get("ClientId");
            this.CDtiZvaOYd.Text = res.Get("ClientSecret");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oOIMrxkp5X()
        {
            this.cGVMzpQUKI = new Label();
            this.CDtiZvaOYd = new Label();
            this.Shxi2QKLYD = new TextBox();
            this.SYNiIpXswe = new TextBox();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0xe2, 0x40);
            base.btnOk.Click += new EventHandler(this.qHEMcpl2DK);
            base.btnCancel.Location = new Point(0x133, 0x40);
            this.cGVMzpQUKI.AutoSize = true;
            this.cGVMzpQUKI.Location = new Point(12, 15);
            this.cGVMzpQUKI.Name = "labelClientId";
            this.cGVMzpQUKI.Size = new Size(0x34, 13);
            this.cGVMzpQUKI.TabIndex = 1;
            this.cGVMzpQUKI.Text = "Client ID:";
            this.CDtiZvaOYd.AutoSize = true;
            this.CDtiZvaOYd.Location = new Point(12, 0x29);
            this.CDtiZvaOYd.Name = "labelClientSecret";
            this.CDtiZvaOYd.Size = new Size(0x48, 13);
            this.CDtiZvaOYd.TabIndex = 2;
            this.CDtiZvaOYd.Text = "Client Secret:";
            this.Shxi2QKLYD.Location = new Point(0x8e, 12);
            this.Shxi2QKLYD.Name = "tbClientId";
            this.Shxi2QKLYD.Size = new Size(240, 20);
            this.Shxi2QKLYD.TabIndex = 3;
            this.SYNiIpXswe.Location = new Point(0x8e, 0x26);
            this.SYNiIpXswe.Name = "tbClientSecret";
            this.SYNiIpXswe.Size = new Size(240, 20);
            this.SYNiIpXswe.TabIndex = 4;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x18a, 0x63);
            base.Controls.Add(this.SYNiIpXswe);
            base.Controls.Add(this.Shxi2QKLYD);
            base.Controls.Add(this.CDtiZvaOYd);
            base.Controls.Add(this.cGVMzpQUKI);
            base.Name = "ClientInfoForm";
            this.Text = "Client Info";
            base.Controls.SetChildIndex(this.cGVMzpQUKI, 0);
            base.Controls.SetChildIndex(this.CDtiZvaOYd, 0);
            base.Controls.SetChildIndex(this.Shxi2QKLYD, 0);
            base.Controls.SetChildIndex(this.SYNiIpXswe, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qHEMcpl2DK(object  , EventArgs  )
        {
            this.gXuigvf71i = this.Shxi2QKLYD.Text;
            this.SD3iV3ds4m = this.SYNiIpXswe.Text;
            base.Close();
        }

        public string Id =>
            this.gXuigvf71i;

        public string Secret =>
            this.SD3iV3ds4m;
    }
}

