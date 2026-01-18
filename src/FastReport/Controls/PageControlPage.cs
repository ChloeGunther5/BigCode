namespace FastReport.Controls
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class PageControlPage : Panel
    {
        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Category("Appearance")]
        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Text = value;
                if (base.Parent is PageControl)
                {
                    base.Parent.Refresh();
                }
            }
        }
    }
}

