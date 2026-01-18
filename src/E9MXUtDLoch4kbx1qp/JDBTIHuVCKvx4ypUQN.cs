namespace E9MXUtDLoch4kbx1qp
{
    using FastReport.Preview;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class JDBTIHuVCKvx4ypUQN : Form
    {
        private IContainer OsVVQofO20;
        public PreviewControl FbRVdcTxg9;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public JDBTIHuVCKvx4ypUQN()
        {
            this.eCKVmDp6Ny();
            this.ItdVxManAI();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.OsVVQofO20 != null))
            {
                this.OsVVQofO20.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eCKVmDp6Ny()
        {
            this.FbRVdcTxg9 = new PreviewControl();
            base.SuspendLayout();
            this.FbRVdcTxg9.BackColor = SystemColors.AppWorkspace;
            this.FbRVdcTxg9.Dock = DockStyle.Fill;
            this.FbRVdcTxg9.Font = new Font("Tahoma", 8f);
            this.FbRVdcTxg9.Location = new Point(0, 0);
            this.FbRVdcTxg9.Name = "Preview";
            this.FbRVdcTxg9.Size = new Size(0x1a2, 0x13c);
            this.FbRVdcTxg9.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x1a2, 0x13c);
            base.Controls.Add(this.FbRVdcTxg9);
            this.Font = new Font("Tahoma", 8f);
            base.KeyPreview = true;
            base.Name = "PreviewForm";
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.Manual;
            this.Text = "PreviewForm";
            base.Shown += new EventHandler(this.g3DVHp2nn5);
            base.FormClosed += new FormClosedEventHandler(this.m7PV0NSybv);
            base.KeyDown += new KeyEventHandler(this.zkMVPnS0pJ);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void g3DVHp2nn5(object  , EventArgs  )
        {
            this.FbRVdcTxg9.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ItdVxManAI()
        {
            Config.RestoreFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IXeVftLh7R()
        {
            Config.SaveFormState(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m7PV0NSybv(object  , FormClosedEventArgs  )
        {
            this.IXeVftLh7R();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zkMVPnS0pJ(object  , KeyEventArgs  )
        {
            if ( .KeyData == Keys.Escape)
            {
                base.Close();
            }
        }
    }
}

