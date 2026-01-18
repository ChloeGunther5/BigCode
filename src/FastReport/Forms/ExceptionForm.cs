namespace FastReport.Forms
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ExceptionForm : BaseDialogForm
    {
        private IContainer O1uaeuAxIF;
        private Label sBQabbMibX;
        private Label u0GawNC7Th;
        private TextBox ns7ah2BYed;
        private Label lUlaFPxMSe;
        private Button FpPaD4U0jv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ExceptionForm(Exception ex)
        {
            this.E4ZaGrCEv8();
            this.Localize();
            this.lUlaFPxMSe.Text = ex.Message;
            this.ns7ah2BYed.Text = ex.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.O1uaeuAxIF != null))
            {
                this.O1uaeuAxIF.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void E4ZaGrCEv8()
        {
            this.sBQabbMibX = new Label();
            this.u0GawNC7Th = new Label();
            this.ns7ah2BYed = new TextBox();
            this.lUlaFPxMSe = new Label();
            this.FpPaD4U0jv = new Button();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            base.btnOk.Location = new Point(0xfc, 0x5c);
            base.btnCancel.Location = new Point(8, 0xe8);
            base.btnCancel.Visible = false;
            this.sBQabbMibX.AutoSize = true;
            this.sBQabbMibX.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.sBQabbMibX.Location = new Point(12, 12);
            this.sBQabbMibX.Name = "lblHint";
            this.sBQabbMibX.Size = new Size(0x113, 13);
            this.sBQabbMibX.TabIndex = 1;
            this.sBQabbMibX.Text = "Your report has thrown the following exception:";
            this.u0GawNC7Th.AutoSize = true;
            this.u0GawNC7Th.Location = new Point(12, 0x6c);
            this.u0GawNC7Th.Name = "lblStack";
            this.u0GawNC7Th.Size = new Size(0x41, 13);
            this.u0GawNC7Th.TabIndex = 2;
            this.u0GawNC7Th.Text = "Stack trace:";
            this.ns7ah2BYed.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.ns7ah2BYed.Location = new Point(12, 0x80);
            this.ns7ah2BYed.Multiline = true;
            this.ns7ah2BYed.Name = "tbStack";
            this.ns7ah2BYed.ReadOnly = true;
            this.ns7ah2BYed.ScrollBars = ScrollBars.Both;
            this.ns7ah2BYed.Size = new Size(0x1b1, 0x92);
            this.ns7ah2BYed.TabIndex = 3;
            this.ns7ah2BYed.WordWrap = false;
            this.lUlaFPxMSe.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.lUlaFPxMSe.Location = new Point(12, 0x20);
            this.lUlaFPxMSe.Name = "lblException";
            this.lUlaFPxMSe.Size = new Size(0x1b1, 0x34);
            this.lUlaFPxMSe.TabIndex = 4;
            this.lUlaFPxMSe.Text = "label3";
            this.FpPaD4U0jv.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.FpPaD4U0jv.Location = new Point(0x14c, 0x5c);
            this.FpPaD4U0jv.Name = "btnCopyToClipboard";
            this.FpPaD4U0jv.Size = new Size(0x72, 0x17);
            this.FpPaD4U0jv.TabIndex = 5;
            this.FpPaD4U0jv.Text = "Copy to clipboard";
            this.FpPaD4U0jv.UseVisualStyleBackColor = true;
            this.FpPaD4U0jv.Click += new EventHandler(this.TmpaWiZ8JW);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1c9, 0x11e);
            base.Controls.Add(this.FpPaD4U0jv);
            base.Controls.Add(this.lUlaFPxMSe);
            base.Controls.Add(this.ns7ah2BYed);
            base.Controls.Add(this.sBQabbMibX);
            base.Controls.Add(this.u0GawNC7Th);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(320, 320);
            base.Name = "ExceptionForm";
            base.ShowIcon = false;
            this.Text = "Exception";
            base.Shown += new EventHandler(this.yesa3KsrGC);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.u0GawNC7Th, 0);
            base.Controls.SetChildIndex(this.sBQabbMibX, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.ns7ah2BYed, 0);
            base.Controls.SetChildIndex(this.lUlaFPxMSe, 0);
            base.Controls.SetChildIndex(this.FpPaD4U0jv, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,Exception");
            this.Text = res.Get("");
            this.sBQabbMibX.Text = res.Get("Hint");
            this.u0GawNC7Th.Text = res.Get("Stack");
            this.FpPaD4U0jv.Text = res.Get("Copy");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TmpaWiZ8JW(object  , EventArgs  )
        {
            Clipboard.SetText((("FastReport.Net v" + Config.Version + "\r\n") + this.lUlaFPxMSe.Text + "\r\n") + this.ns7ah2BYed.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yesa3KsrGC(object  , EventArgs  )
        {
            this.lUlaFPxMSe.Width = base.ClientSize.Width - (this.lUlaFPxMSe.Left * 2);
        }
    }
}

