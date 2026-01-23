namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class NavPaneOptions : Form
    {
        internal Label labelListCaption;
        private NavigationBarContainer m_NavBar;
        private CheckedListBox lbButtons;
        internal Button cmdMoveUp;
        internal Button cmdMoveDown;
        internal Button cmdReset;
        internal Button cmdOK;
        internal Button cmdCancel;
        private Container components;

        public NavPaneOptions()
        {
            this.InitializeComponent();
            this.cmdReset.Visible = false;
        }

        private void cmdMoveDown_Click(object sender, EventArgs e)
        {
            if (this.lbButtons.SelectedIndex >= 0)
            {
                int selectedIndex = this.lbButtons.SelectedIndex;
                this.lbButtons.Items.RemoveAt(selectedIndex);
                selectedIndex++;
                this.lbButtons.Items.Insert(selectedIndex, this.lbButtons.SelectedItem as BaseItem);
                this.lbButtons.SetItemChecked(selectedIndex, this.lbButtons.GetItemChecked(selectedIndex));
                this.lbButtons.SelectedIndex = selectedIndex;
            }
        }

        private void cmdMoveUp_Click(object sender, EventArgs e)
        {
            if (this.lbButtons.SelectedIndex >= 0)
            {
                int selectedIndex = this.lbButtons.SelectedIndex;
                this.lbButtons.Items.RemoveAt(selectedIndex);
                selectedIndex--;
                this.lbButtons.Items.Insert(selectedIndex, this.lbButtons.SelectedItem as BaseItem);
                this.lbButtons.SetItemChecked(selectedIndex, this.lbButtons.GetItemChecked(selectedIndex));
                this.lbButtons.SelectedIndex = selectedIndex;
            }
        }

        private void cmdOK_Click(object sender, EventArgs e)
        {
            this.m_NavBar.SuspendLayout = true;
            this.m_NavBar.SubItems._Clear();
            for (int i = 0; i < this.lbButtons.Items.Count; i++)
            {
                BaseItem item = this.lbButtons.Items[i] as BaseItem;
                item.Visible = this.lbButtons.GetItemChecked(i);
                this.m_NavBar.SubItems._Add(item);
            }
            this.m_NavBar.SuspendLayout = false;
            if (this.m_NavBar.ContainerControl is BarBaseControl)
            {
                ((BarBaseControl) this.m_NavBar.ContainerControl).RecalcLayout();
            }
            this.m_NavBar.OptionsDialogClosed();
        }

        private void cmdReset_Click(object sender, EventArgs e)
        {
        }

        private void ContainerChanged()
        {
            this.lbButtons.Items.Clear();
            if (this.m_NavBar != null)
            {
                foreach (BaseItem item in this.m_NavBar.SubItems)
                {
                    this.lbButtons.Items.Add(item, item.Visible);
                }
            }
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
            this.labelListCaption = new Label();
            this.lbButtons = new CheckedListBox();
            this.cmdMoveUp = new Button();
            this.cmdMoveDown = new Button();
            this.cmdReset = new Button();
            this.cmdOK = new Button();
            this.cmdCancel = new Button();
            base.SuspendLayout();
            this.labelListCaption.AutoSize = true;
            this.labelListCaption.Location = new Point(8, 8);
            this.labelListCaption.Name = "labelListCaption";
            this.labelListCaption.Size = new Size(0x90, 13);
            this.labelListCaption.TabIndex = 0;
            this.labelListCaption.Text = "Display &buttons in this order";
            this.lbButtons.Location = new Point(8, 0x20);
            this.lbButtons.Name = "lbButtons";
            this.lbButtons.Size = new Size(210, 0x6d);
            this.lbButtons.TabIndex = 1;
            this.lbButtons.SelectedIndexChanged += new EventHandler(this.lbButtons_SelectedIndexChanged);
            this.cmdMoveUp.FlatStyle = FlatStyle.System;
            this.cmdMoveUp.Location = new Point(0xe0, 0x20);
            this.cmdMoveUp.Name = "cmdMoveUp";
            this.cmdMoveUp.TabIndex = 2;
            this.cmdMoveUp.Text = "Move &Up";
            this.cmdMoveUp.Click += new EventHandler(this.cmdMoveUp_Click);
            this.cmdMoveDown.FlatStyle = FlatStyle.System;
            this.cmdMoveDown.Location = new Point(0xe0, 0x40);
            this.cmdMoveDown.Name = "cmdMoveDown";
            this.cmdMoveDown.TabIndex = 3;
            this.cmdMoveDown.Text = "Move &Down";
            this.cmdMoveDown.Click += new EventHandler(this.cmdMoveDown_Click);
            this.cmdReset.FlatStyle = FlatStyle.System;
            this.cmdReset.Location = new Point(0xe0, 0x68);
            this.cmdReset.Name = "cmdReset";
            this.cmdReset.TabIndex = 4;
            this.cmdReset.Text = "&Reset";
            this.cmdReset.Click += new EventHandler(this.cmdReset_Click);
            this.cmdOK.DialogResult = DialogResult.OK;
            this.cmdOK.FlatStyle = FlatStyle.System;
            this.cmdOK.Location = new Point(0x90, 0x98);
            this.cmdOK.Name = "cmdOK";
            this.cmdOK.TabIndex = 5;
            this.cmdOK.Text = "OK";
            this.cmdOK.Click += new EventHandler(this.cmdOK_Click);
            this.cmdCancel.DialogResult = DialogResult.Cancel;
            this.cmdCancel.FlatStyle = FlatStyle.System;
            this.cmdCancel.Location = new Point(0xe0, 0x98);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.TabIndex = 6;
            this.cmdCancel.Text = "Cancel";
            this.AutoScaleBaseSize = new Size(5, 13);
            base.ClientSize = new Size(0x130, 0xb6);
            Control[] controls = new Control[] { this.cmdCancel, this.cmdOK, this.cmdReset, this.cmdMoveDown, this.cmdMoveUp, this.lbButtons, this.labelListCaption };
            base.Controls.AddRange(controls);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "NavPaneOptions";
            base.ShowInTaskbar = false;
            this.Text = "Navigation Pane Options";
            base.ResumeLayout(false);
        }

        private void lbButtons_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cmdMoveUp.Enabled = this.lbButtons.SelectedIndex != 0;
            if (this.lbButtons.SelectedIndex == (this.lbButtons.Items.Count - 1))
            {
                this.cmdMoveDown.Enabled = false;
            }
            else
            {
                this.cmdMoveDown.Enabled = true;
            }
        }

        public NavigationBarContainer NavBarContainer
        {
            get => 
                this.m_NavBar;
            set
            {
                this.m_NavBar = value;
                this.ContainerChanged();
            }
        }
    }
}

