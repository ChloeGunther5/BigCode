namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class CrumbBarOverflowButton : ButtonItem
    {
        public CrumbBarOverflowButton();
        public CrumbBarOverflowButton(string sItemName);
        public CrumbBarOverflowButton(string itemName, string itemText);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        public override void InternalMouseEnter();
        public override void RecalcSize();
        protected override void RenderButton(ItemPaintArgs p);
    }
}

