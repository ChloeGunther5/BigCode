namespace FastReport.DevComponents.DotNetBar.Ribbon
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class QatCustomizeDialog : OfficeForm
    {
        private FastReport.DevComponents.DotNetBar.Ribbon.QatCustomizePanel qatCustomizePanel1;
        internal ButtonX buttonOK;
        internal ButtonX buttonCancel;
        private IContainer components;

        public QatCustomizeDialog()
        {
            this.InitializeComponent();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.qatCustomizePanel1 = new FastReport.DevComponents.DotNetBar.Ribbon.QatCustomizePanel();
            this.buttonOK = new ButtonX();
            this.buttonCancel = new ButtonX();
            base.SuspendLayout();
            this.qatCustomizePanel1.BackColor = Color.Transparent;
            this.qatCustomizePanel1.Location = new Point(0, 0);
            this.qatCustomizePanel1.Name = "qatCustomizePanel1";
            this.qatCustomizePanel1.Size = new Size(0x1bc, 0x12a);
            this.qatCustomizePanel1.TabIndex = 0;
            this.buttonOK.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonOK.DialogResult = DialogResult.OK;
            this.buttonOK.Location = new Point(0x11d, 0x129);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new Size(0x49, 0x15);
            this.buttonOK.TabIndex = 1;
            this.buttonOK.Text = "OK";
            this.buttonCancel.ColorTable = eButtonColor.OrangeWithBackground;
            this.buttonCancel.DialogResult = DialogResult.Cancel;
            this.buttonCancel.Location = new Point(0x16c, 0x129);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new Size(0x49, 0x15);
            this.buttonCancel.TabIndex = 2;
            this.buttonCancel.Text = "Cancel";
            base.ClientSize = new Size(0x1bd, 0x144);
            base.Controls.Add(this.buttonCancel);
            base.Controls.Add(this.buttonOK);
            base.Controls.Add(this.qatCustomizePanel1);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.ShowInTaskbar = false;
            base.Name = "QatCustomizeDialog";
            this.Text = "Customize";
            base.ResumeLayout(false);
        }

        public void LoadItems(MetroShell tab)
        {
            this.qatCustomizePanel1.LoadItems(tab);
        }

        public void LoadItems(RibbonControl rc)
        {
            this.qatCustomizePanel1.LoadItems(rc);
        }

        public FastReport.DevComponents.DotNetBar.Ribbon.QatCustomizePanel QatCustomizePanel =>
            this.qatCustomizePanel1;
    }
}

