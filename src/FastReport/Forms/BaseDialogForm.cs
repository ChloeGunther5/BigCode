namespace FastReport.Forms
{
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class BaseDialogForm : Form
    {
        private IContainer XttIgGWtFO;
        public Button btnOk;
        public Button btnCancel;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BaseDialogForm()
        {
            this.wbiII9cwrl();
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.XttIgGWtFO != null))
            {
                this.XttIgGWtFO.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Localize()
        {
            this.btnOk.Text = Res.Get("Buttons,Ok");
            this.btnCancel.Text = Res.Get("Buttons,Cancel");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wbiII9cwrl()
        {
            this.btnOk = new Button();
            this.btnCancel = new Button();
            base.SuspendLayout();
            this.btnOk.DialogResult = DialogResult.OK;
            this.btnOk.Location = new Point(0x7c, 0xe8);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new Size(0x4b, 0x17);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new Point(0xcc, 0xe8);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(0x4b, 0x17);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            base.AcceptButton = this.btnOk;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.CancelButton = this.btnCancel;
            base.ClientSize = new Size(0x124, 0x10a);
            base.Controls.Add(this.btnCancel);
            base.Controls.Add(this.btnOk);
            this.Font = new Font("Tahoma", 8f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "BaseDialogForm";
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "BaseEditorForm";
            base.ResumeLayout(false);
        }
    }
}

