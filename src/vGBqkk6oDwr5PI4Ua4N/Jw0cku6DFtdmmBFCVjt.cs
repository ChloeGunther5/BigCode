namespace vGBqkk6oDwr5PI4Ua4N
{
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class Jw0cku6DFtdmmBFCVjt : BaseDialogForm
    {
        private IContainer H9H2X6i5aKX;
        private PictureBox yWH2XBFkSqs;
        private Label FmM2Xy3KrQ1;
        private Label iVQ2Xu5Tntw;
        private Label R2W2Xr7WoO9;
        private LabelLine Blf2XcQSK9j;
        private Label qXt2XJUUsyS;
        private Label yvX2Xzgq4sp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Jw0cku6DFtdmmBFCVjt()
        {
            this.NIN2XxxLupZ();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a9J2XQt6MbG(object  , EventArgs  )
        {
            int num = base.ClientSize.Width - (this.R2W2Xr7WoO9.Left * 2);
            this.R2W2Xr7WoO9.Width = num;
            this.qXt2XJUUsyS.Width = num;
            this.yvX2Xzgq4sp.Width = num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.H9H2X6i5aKX != null))
            {
                this.H9H2X6i5aKX.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Jrb2Xd43uO1(object  , KeyEventArgs  )
        {
            if ( .KeyData == Keys.Escape)
            {
                base.DialogResult = DialogResult.Cancel;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,About");
            this.Text = res.Get("");
            this.iVQ2Xu5Tntw.Text = res.Get("Version") + " " + Config.Version;
            this.R2W2Xr7WoO9.Text = "\x00a9 2008-" + DateTime.Now.Year.ToString() + " Fast Reports Inc.";
            this.qXt2XJUUsyS.Text = res.Get("Visit");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NIN2XxxLupZ()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Jw0cku6DFtdmmBFCVjt));
            this.yWH2XBFkSqs = new PictureBox();
            this.FmM2Xy3KrQ1 = new Label();
            this.iVQ2Xu5Tntw = new Label();
            this.R2W2Xr7WoO9 = new Label();
            this.Blf2XcQSK9j = new LabelLine();
            this.qXt2XJUUsyS = new Label();
            this.yvX2Xzgq4sp = new Label();
            ((ISupportInitialize) this.yWH2XBFkSqs).BeginInit();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x68, 0xc0);
            base.btnCancel.Visible = false;
            this.yWH2XBFkSqs.Image = (Image) manager.GetObject("pictureBox1.Image");
            this.yWH2XBFkSqs.Location = new Point(0x10, 0x10);
            this.yWH2XBFkSqs.Name = "pictureBox1";
            this.yWH2XBFkSqs.Size = new Size(0x30, 0x30);
            this.yWH2XBFkSqs.SizeMode = PictureBoxSizeMode.AutoSize;
            this.yWH2XBFkSqs.TabIndex = 1;
            this.yWH2XBFkSqs.TabStop = false;
            this.FmM2Xy3KrQ1.AutoSize = true;
            this.FmM2Xy3KrQ1.Font = new Font("Verdana", 15.75f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.FmM2Xy3KrQ1.Location = new Point(80, 12);
            this.FmM2Xy3KrQ1.Name = "label1";
            this.FmM2Xy3KrQ1.Size = new Size(0xbf, 0x19);
            this.FmM2Xy3KrQ1.TabIndex = 2;
            this.FmM2Xy3KrQ1.Text = "FastReport.Net";
            this.iVQ2Xu5Tntw.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.iVQ2Xu5Tntw.Location = new Point(100, 0x30);
            this.iVQ2Xu5Tntw.Name = "label2";
            this.iVQ2Xu5Tntw.Size = new Size(0xa4, 0x17);
            this.iVQ2Xu5Tntw.TabIndex = 3;
            this.iVQ2Xu5Tntw.Text = "Version";
            this.iVQ2Xu5Tntw.TextAlign = ContentAlignment.TopRight;
            this.R2W2Xr7WoO9.Location = new Point(0x10, 0x54);
            this.R2W2Xr7WoO9.Name = "label3";
            this.R2W2Xr7WoO9.Size = new Size(0xf8, 0x20);
            this.R2W2Xr7WoO9.TabIndex = 4;
            this.R2W2Xr7WoO9.Text = "(c) 2008-2016 Fast Reports Inc.";
            this.R2W2Xr7WoO9.TextAlign = ContentAlignment.TopCenter;
            this.Blf2XcQSK9j.Location = new Point(12, 0x74);
            this.Blf2XcQSK9j.Name = "labelLine1";
            this.Blf2XcQSK9j.Size = new Size(0xfc, 0x17);
            this.Blf2XcQSK9j.TabIndex = 5;
            this.qXt2XJUUsyS.Location = new Point(0x10, 140);
            this.qXt2XJUUsyS.Name = "label4";
            this.qXt2XJUUsyS.Size = new Size(0xf8, 0x10);
            this.qXt2XJUUsyS.TabIndex = 6;
            this.qXt2XJUUsyS.Text = "Visit our webpage for more info:";
            this.qXt2XJUUsyS.TextAlign = ContentAlignment.TopCenter;
            this.yvX2Xzgq4sp.Cursor = Cursors.Hand;
            this.yvX2Xzgq4sp.Font = new Font("Tahoma", 8f, FontStyle.Underline, GraphicsUnit.Point, 0xcc);
            this.yvX2Xzgq4sp.ForeColor = Color.Blue;
            this.yvX2Xzgq4sp.Location = new Point(0x10, 0x9c);
            this.yvX2Xzgq4sp.Name = "label5";
            this.yvX2Xzgq4sp.Size = new Size(0xf8, 20);
            this.yvX2Xzgq4sp.TabIndex = 6;
            this.yvX2Xzgq4sp.Text = "https://www.fast-report.com";
            this.yvX2Xzgq4sp.TextAlign = ContentAlignment.TopCenter;
            this.yvX2Xzgq4sp.Click += new EventHandler(this.rDQ2Xf7BqN3);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            this.BackColor = SystemColors.Window;
            base.CancelButton = null;
            base.ClientSize = new Size(0x117, 0xe1);
            base.Controls.Add(this.yWH2XBFkSqs);
            base.Controls.Add(this.iVQ2Xu5Tntw);
            base.Controls.Add(this.R2W2Xr7WoO9);
            base.Controls.Add(this.FmM2Xy3KrQ1);
            base.Controls.Add(this.Blf2XcQSK9j);
            base.Controls.Add(this.qXt2XJUUsyS);
            base.Controls.Add(this.yvX2Xzgq4sp);
            base.KeyPreview = true;
            base.Name = "AboutForm";
            this.Text = "About";
            base.Shown += new EventHandler(this.a9J2XQt6MbG);
            base.KeyDown += new KeyEventHandler(this.Jrb2Xd43uO1);
            base.Controls.SetChildIndex(this.yvX2Xzgq4sp, 0);
            base.Controls.SetChildIndex(this.qXt2XJUUsyS, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.Blf2XcQSK9j, 0);
            base.Controls.SetChildIndex(this.FmM2Xy3KrQ1, 0);
            base.Controls.SetChildIndex(this.R2W2Xr7WoO9, 0);
            base.Controls.SetChildIndex(this.iVQ2Xu5Tntw, 0);
            base.Controls.SetChildIndex(this.yWH2XBFkSqs, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            ((ISupportInitialize) this.yWH2XBFkSqs).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rDQ2Xf7BqN3(object  , EventArgs  )
        {
            Process.Start(this.yvX2Xzgq4sp.Text);
        }
    }
}

