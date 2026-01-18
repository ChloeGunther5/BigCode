namespace FastReport.Dialog
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class GroupBoxControl : ParentControl
    {
        private System.Windows.Forms.GroupBox guTOXApVs9 = new System.Windows.Forms.GroupBox();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GroupBoxControl()
        {
            base.Control = this.guTOXApVs9;
        }

        [Browsable(false)]
        public System.Windows.Forms.GroupBox GroupBox =>
            this.guTOXApVs9;
    }
}

