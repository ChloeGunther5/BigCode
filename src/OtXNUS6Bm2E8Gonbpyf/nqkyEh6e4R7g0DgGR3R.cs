namespace OtXNUS6Bm2E8Gonbpyf
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class nqkyEh6e4R7g0DgGR3R : Form
    {
        private IContainer e0l2XWeJQtx;
        private Label Ys32XeNsjg9;
        private Button BGh2XbKrgi8;
        private Report mvP2XwWFiB3;
        private bool hrQ2Xhnt9xs = false;
        private long LTL2XFUWZvX;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public nqkyEh6e4R7g0DgGR3R(Report  )
        {
            this.mvP2XwWFiB3 =  ;
            this.rQd2XCTpOjM();
            this.BGh2XbKrgi8.Text = Res.Get("Buttons,Cancel");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool apZ2XG3Ifyb() => 
            this.hrQ2Xhnt9xs;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.e0l2XWeJQtx != null))
            {
                this.e0l2XWeJQtx.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hO32X93rpLv(string  )
        {
            long num;
            this.Ys32XeNsjg9.Text =  ;
            this.Ys32XeNsjg9.Refresh();
            this.LTL2XFUWZvX = (num = this.LTL2XFUWZvX) + 1L;
            if ((num % 500L) == 0L)
            {
                Application.DoEvents();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rQd2XCTpOjM()
        {
            this.Ys32XeNsjg9 = new Label();
            this.BGh2XbKrgi8 = new Button();
            base.SuspendLayout();
            this.Ys32XeNsjg9.Location = new Point(8, 20);
            this.Ys32XeNsjg9.Name = "lblProgress";
            this.Ys32XeNsjg9.Size = new Size(0xfc, 0x17);
            this.Ys32XeNsjg9.TabIndex = 0;
            this.Ys32XeNsjg9.Text = "label1";
            this.Ys32XeNsjg9.TextAlign = ContentAlignment.MiddleCenter;
            this.BGh2XbKrgi8.Location = new Point(0x60, 0x38);
            this.BGh2XbKrgi8.Name = "btnCancel";
            this.BGh2XbKrgi8.Size = new Size(0x4b, 0x17);
            this.BGh2XbKrgi8.TabIndex = 2;
            this.BGh2XbKrgi8.Text = "Cancel";
            this.BGh2XbKrgi8.UseVisualStyleBackColor = true;
            this.BGh2XbKrgi8.Click += new EventHandler(this.TvH2XjuCkUF);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = SystemColors.Window;
            base.ClientSize = new Size(0x10c, 0x5b);
            base.Controls.Add(this.BGh2XbKrgi8);
            base.Controls.Add(this.Ys32XeNsjg9);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            base.FormBorderStyle = FormBorderStyle.None;
            base.Name = "ProgressForm";
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ProgressForm";
            base.TopMost = true;
            base.Paint += new PaintEventHandler(this.zu72XEN5he9);
            base.Shown += new EventHandler(this.WJC2XUmEZJB);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TvH2XjuCkUF(object  , EventArgs  )
        {
            if (this.mvP2XwWFiB3 != null)
            {
                this.mvP2XwWFiB3.Abort();
            }
            this.hrQ2Xhnt9xs = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WJC2XUmEZJB(object  , EventArgs  )
        {
            this.Ys32XeNsjg9.Width = base.Width - (this.Ys32XeNsjg9.Left * 2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zu72XEN5he9(object  , PaintEventArgs  )
        {
            using (Pen pen = new Pen(Color.Gray, 2f))
            {
                pen.Alignment = PenAlignment.Inset;
                 .Graphics.DrawRectangle(pen, this.DisplayRectangle);
            }
        }
    }
}

