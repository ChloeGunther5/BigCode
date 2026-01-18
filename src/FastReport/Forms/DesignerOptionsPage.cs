namespace FastReport.Forms
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class DesignerOptionsPage : Form
    {
        private Label omRkTgsIua;
        public TabControl tc1;
        public TabPage tab1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerOptionsPage()
        {
            this.MkJkLunJS4();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Done(DialogResult result)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Init()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MkJkLunJS4()
        {
            this.tc1 = new TabControl();
            this.tab1 = new TabPage();
            this.omRkTgsIua = new Label();
            this.tc1.SuspendLayout();
            base.SuspendLayout();
            this.tc1.Controls.Add(this.tab1);
            this.tc1.Location = new Point(12, 12);
            this.tc1.Name = "tc1";
            this.tc1.SelectedIndex = 0;
            this.tc1.Size = new Size(0x178, 0x114);
            this.tc1.TabIndex = 0;
            this.tab1.Location = new Point(4, 0x16);
            this.tab1.Name = "tab1";
            this.tab1.Padding = new Padding(3);
            this.tab1.Size = new Size(0x170, 250);
            this.tab1.TabIndex = 0;
            this.tab1.Text = "tabPage1";
            this.tab1.UseVisualStyleBackColor = true;
            this.omRkTgsIua.AutoSize = true;
            this.omRkTgsIua.Location = new Point(8, 300);
            this.omRkTgsIua.Name = "lblWarn";
            this.omRkTgsIua.Size = new Size(0x148, 13);
            this.omRkTgsIua.TabIndex = 1;
            this.omRkTgsIua.Text = "Place your controls on tab page only! Add new pages if necessary.";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x18e, 0x143);
            base.Controls.Add(this.omRkTgsIua);
            base.Controls.Add(this.tc1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            base.Name = "DesignerOptionsPage";
            this.tc1.ResumeLayout(false);
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

