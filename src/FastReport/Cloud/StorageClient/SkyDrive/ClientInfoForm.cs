namespace FastReport.Cloud.StorageClient.SkyDrive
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
        private IContainer oyj2ELfCN3c;
        private Label GmY2ETyulhu;
        private Label tHW2Es4rD3w;
        private TextBox V8E2Et8oV29;
        private TextBox Oxb2ERk8SnQ;
        private string udI2ECietsj = "";
        private string ghZ2EjR7Q6u = "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ClientInfoForm()
        {
            this.vbw2EvGs8AQ();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BWb2EN2a8nx(object  , EventArgs  )
        {
            this.udI2ECietsj = this.V8E2Et8oV29.Text;
            this.ghZ2EjR7Q6u = this.Oxb2ERk8SnQ.Text;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.oyj2ELfCN3c != null))
            {
                this.oyj2ELfCN3c.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Cloud,SkyDrive");
            this.Text = res.Get("ClientInfoDialog");
            this.GmY2ETyulhu.Text = res.Get("ClientId");
            this.tHW2Es4rD3w.Text = res.Get("ClientSecret");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vbw2EvGs8AQ()
        {
            this.GmY2ETyulhu = new Label();
            this.tHW2Es4rD3w = new Label();
            this.V8E2Et8oV29 = new TextBox();
            this.Oxb2ERk8SnQ = new TextBox();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0xe2, 0x40);
            base.btnOk.Click += new EventHandler(this.BWb2EN2a8nx);
            base.btnCancel.Location = new Point(0x133, 0x40);
            this.GmY2ETyulhu.AutoSize = true;
            this.GmY2ETyulhu.Location = new Point(12, 15);
            this.GmY2ETyulhu.Name = "labelClientId";
            this.GmY2ETyulhu.Size = new Size(0x34, 13);
            this.GmY2ETyulhu.TabIndex = 1;
            this.GmY2ETyulhu.Text = "Client ID:";
            this.tHW2Es4rD3w.AutoSize = true;
            this.tHW2Es4rD3w.Location = new Point(12, 0x29);
            this.tHW2Es4rD3w.Name = "labelClientSecret";
            this.tHW2Es4rD3w.Size = new Size(0x48, 13);
            this.tHW2Es4rD3w.TabIndex = 2;
            this.tHW2Es4rD3w.Text = "Client Secret:";
            this.V8E2Et8oV29.Location = new Point(0x8e, 12);
            this.V8E2Et8oV29.Name = "tbClientId";
            this.V8E2Et8oV29.Size = new Size(240, 20);
            this.V8E2Et8oV29.TabIndex = 3;
            this.Oxb2ERk8SnQ.Location = new Point(0x8e, 0x26);
            this.Oxb2ERk8SnQ.Name = "tbClientSecret";
            this.Oxb2ERk8SnQ.Size = new Size(240, 20);
            this.Oxb2ERk8SnQ.TabIndex = 4;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x18a, 100);
            base.Controls.Add(this.V8E2Et8oV29);
            base.Controls.Add(this.Oxb2ERk8SnQ);
            base.Controls.Add(this.tHW2Es4rD3w);
            base.Controls.Add(this.GmY2ETyulhu);
            base.Name = "ClientInfoForm";
            this.Text = "Client Info";
            base.Controls.SetChildIndex(this.GmY2ETyulhu, 0);
            base.Controls.SetChildIndex(this.tHW2Es4rD3w, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.Oxb2ERk8SnQ, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.V8E2Et8oV29, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        public string Id =>
            this.udI2ECietsj;

        public string Secret =>
            this.ghZ2EjR7Q6u;
    }
}

