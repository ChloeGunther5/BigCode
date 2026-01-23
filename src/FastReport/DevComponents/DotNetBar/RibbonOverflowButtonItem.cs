namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class RibbonOverflowButtonItem : ButtonItem
    {
        public FastReport.DevComponents.DotNetBar.RibbonBar RibbonBar;

        private void AdjustSubItemsRect();
        protected override void OnCommandChanged();
        protected override void OnExternalSizeChange();
        public override void RecalcSize();
    }
}

