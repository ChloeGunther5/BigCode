namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    internal class ToolbarName : Form
    {
        public bool RenameDialog;
        public TextBox txtName;
        private Label label1;
        private Button cmdOK;
        private Button cmdCancel;
        private Container components;

        public ToolbarName()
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
            this.cmdOK = new Button();
            this.cmdCancel = new Button();
            this.label1 = new Label();
            this.txtName = new TextBox();
            base.SuspendLayout();
            this.cmdOK.DialogResult = DialogResult.OK;
            this.cmdOK.FlatStyle = FlatStyle.System;
            this.cmdOK.Location = new Point(0x71, 0x38);
            this.cmdOK.Name = "cmdOK";
            this.cmdOK.Size = new Size(80, 0x18);
            this.cmdOK.TabIndex = 2;
            this.cmdOK.Text = "barname_ok";
            this.cmdCancel.CausesValidation = false;
            this.cmdCancel.DialogResult = DialogResult.Cancel;
            this.cmdCancel.FlatStyle = FlatStyle.System;
            this.cmdCancel.Location = new Point(0xc5, 0x38);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new Size(80, 0x18);
            this.cmdCancel.TabIndex = 3;
            this.cmdCancel.Text = "barname_cancel";
            this.label1.Location = new Point(8, 8);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x110, 0x10);
            this.label1.TabIndex = 0;
            this.label1.Text = "barname_name";
            this.txtName.Location = new Point(8, 0x1c);
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(0x10c, 20);
            this.txtName.TabIndex = 1;
            this.txtName.Text = "";
            this.txtName.Validating += new CancelEventHandler(this.OnOK);
            base.AcceptButton = this.cmdOK;
            this.AutoScaleBaseSize = new Size(5, 13);
            base.CancelButton = this.cmdCancel;
            base.ClientSize = new Size(0x11e, 0x57);
            Control[] controls = new Control[] { this.cmdCancel, this.cmdOK, this.label1, this.txtName };
            base.Controls.AddRange(controls);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "ToolbarName";
            base.ShowInTaskbar = false;
            this.Text = "barname_caption";
            base.Load += new EventHandler(this.OnLoad);
            base.ResumeLayout(false);
        }

        private void OnLoad(object sender, EventArgs e)
        {
            DotNetBarManager dotNetBarManager = null;
            if (base.Owner is frmCustomize)
            {
                dotNetBarManager = ((frmCustomize) base.Owner).GetDotNetBarManager();
            }
            using (LocalizationManager manager2 = new LocalizationManager(dotNetBarManager))
            {
                foreach (Control control in base.Controls)
                {
                    if (!(control is TextBox))
                    {
                        control.Text = manager2.GetLocalizedString(control.Text);
                    }
                }
                this.Text = !this.RenameDialog ? manager2.GetLocalizedString(this.Text) : manager2.GetLocalizedString(LocalizationKeys.RenameBarDialogCaption);
            }
            dotNetBarManager = null;
        }

        private void OnOK(object sender, CancelEventArgs e)
        {
            if (this.txtName.Text.Trim() == "")
            {
                DotNetBarManager dotNetBarManager = null;
                if (base.Owner is frmCustomize)
                {
                    dotNetBarManager = ((frmCustomize) base.Owner).GetDotNetBarManager();
                }
                using (LocalizationManager manager2 = new LocalizationManager(dotNetBarManager))
                {
                    MessageBox.Show(manager2.GetLocalizedString(LocalizationKeys.BarEditDialogInvalidNameMessage));
                }
                dotNetBarManager = null;
                e.Cancel = true;
            }
        }
    }
}

