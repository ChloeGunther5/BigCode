namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.Windows.Forms;

    internal class ItemsListBox : ListBox
    {
        private ArrayList m_Items;
        internal eDotNetBarStyle Style;

        internal ItemsListBox();
        private BaseRenderer GetRenderer();
        protected override void OnDrawItem(DrawItemEventArgs e);
        internal void SetItems(ArrayList DotNetBarItems);
    }
}

