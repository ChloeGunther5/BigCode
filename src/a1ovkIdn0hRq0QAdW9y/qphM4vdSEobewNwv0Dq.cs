namespace a1ovkIdn0hRq0QAdW9y
{
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class qphM4vdSEobewNwv0Dq : BaseDialogForm
    {
        private IContainer Kd0qBTNkTX;
        private PictureBox kFpqymTOi1;
        private Label pJFqus61bI;
        private TextBox BCPqr2Xe8K;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public qphM4vdSEobewNwv0Dq()
        {
            this.vRiqdpuJ07();
            this.kFpqymTOi1.Image = ResourceLoader.GetBitmap("password.png");
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.Kd0qBTNkTX != null))
            {
                this.Kd0qBTNkTX.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void J1PqQeAwVa(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult != DialogResult.OK)
            {
                this.BCPqr2Xe8K.Text = "";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,AskPassword");
            this.Text = res.Get("");
            this.pJFqus61bI.Text = res.Get("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vM5qfmpWSO(object  , EventArgs  )
        {
            this.BCPqr2Xe8K.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vRiqdpuJ07()
        {
            this.kFpqymTOi1 = new PictureBox();
            this.pJFqus61bI = new Label();
            this.BCPqr2Xe8K = new TextBox();
            ((ISupportInitialize) this.kFpqymTOi1).BeginInit();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(140, 0x60);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(220, 0x60);
            this.kFpqymTOi1.Location = new Point(12, 12);
            this.kFpqymTOi1.Name = "pbPicture";
            this.kFpqymTOi1.Size = new Size(0x34, 80);
            this.kFpqymTOi1.SizeMode = PictureBoxSizeMode.AutoSize;
            this.kFpqymTOi1.TabIndex = 1;
            this.kFpqymTOi1.TabStop = false;
            this.pJFqus61bI.AutoSize = true;
            this.pJFqus61bI.Location = new Point(0x48, 12);
            this.pJFqus61bI.Name = "lblPassword";
            this.pJFqus61bI.Size = new Size(0xac, 0x27);
            this.pJFqus61bI.TabIndex = 2;
            this.pJFqus61bI.Text = "This report is password protected.\r\n\r\nPlease enter the password:";
            this.BCPqr2Xe8K.Location = new Point(0x4c, 0x38);
            this.BCPqr2Xe8K.Name = "tbPassword";
            this.BCPqr2Xe8K.Size = new Size(0xd8, 20);
            this.BCPqr2Xe8K.TabIndex = 3;
            this.BCPqr2Xe8K.UseSystemPasswordChar = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x130, 0x80);
            base.Controls.Add(this.kFpqymTOi1);
            base.Controls.Add(this.pJFqus61bI);
            base.Controls.Add(this.BCPqr2Xe8K);
            base.Name = "AskPasswordForm";
            this.Text = "Password";
            base.Shown += new EventHandler(this.vM5qfmpWSO);
            base.FormClosed += new FormClosedEventHandler(this.J1PqQeAwVa);
            base.Controls.SetChildIndex(this.BCPqr2Xe8K, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.pJFqus61bI, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.kFpqymTOi1, 0);
            ((ISupportInitialize) this.kFpqymTOi1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        public string Password =>
            this.BCPqr2Xe8K.Text;
    }
}

