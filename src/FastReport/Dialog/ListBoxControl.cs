namespace FastReport.Dialog
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ListBoxControl : ListBoxBaseControl
    {
        private System.Windows.Forms.ListBox W6WViVqAef = new System.Windows.Forms.ListBox();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ListBoxControl()
        {
            base.Control = this.W6WViVqAef;
            this.ListBox.IntegralHeight = false;
            base.BindableProperty = base.GetType().GetProperty("SelectedItem");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue()
        {
            List<string> list = new List<string>();
            foreach (object obj2 in base.SelectedItems)
            {
                list.Add((string) obj2);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnFilterChanged();
            base.OnSelectedIndexChanged(e);
        }

        [Browsable(false)]
        public System.Windows.Forms.ListBox ListBox =>
            this.W6WViVqAef;
    }
}

