namespace FastReport.Forms
{
    using FastReport.Utils;
    using ORHOkkHwjWkIqZa3x5e;
    using System;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class AdvancedConnectionPropertiesForm : BaseDialogForm
    {
        private DbConnectionStringBuilder SunmRo4avZ;
        private IContainer mg9mCmwBUc;
        private wU9gMoHofwQfPUKlBtk tuMmj4vIjI;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public AdvancedConnectionPropertiesForm()
        {
            this.BJ9mtiQE7x();
            this.Localize();
            this.Text = Res.Get("Forms,AdvancedConnectionProperties");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BJ9mtiQE7x()
        {
            this.tuMmj4vIjI = new wU9gMoHofwQfPUKlBtk();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x84, 0x179);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0xd4, 0x179);
            this.tuMmj4vIjI.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.tuMmj4vIjI.CommandsActiveLinkColor = SystemColors.ActiveCaption;
            this.tuMmj4vIjI.CommandsDisabledLinkColor = SystemColors.ControlDark;
            this.tuMmj4vIjI.CommandsLinkColor = SystemColors.ActiveCaption;
            this.tuMmj4vIjI.LineColor = SystemColors.Control;
            this.tuMmj4vIjI.Location = new Point(8, 8);
            this.tuMmj4vIjI.Name = "frPropertyGrid1";
            this.tuMmj4vIjI.PropertySort = PropertySort.Categorized;
            this.tuMmj4vIjI.Size = new Size(280, 0x165);
            this.tuMmj4vIjI.TabIndex = 1;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x128, 0x19b);
            base.Controls.Add(this.tuMmj4vIjI);
            base.FormBorderStyle = FormBorderStyle.Sizable;
            base.Name = "AdvancedConnectionPropertiesForm";
            base.ShowIcon = false;
            this.Text = "Advanced Properties";
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.tuMmj4vIjI, 0);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.mg9mCmwBUc != null))
            {
                this.mg9mCmwBUc.Dispose();
            }
            base.Dispose(disposing);
        }

        public DbConnectionStringBuilder AdvancedProperties
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SunmRo4avZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.SunmRo4avZ = value;
                this.tuMmj4vIjI.SelectedObject = value;
            }
        }
    }
}

