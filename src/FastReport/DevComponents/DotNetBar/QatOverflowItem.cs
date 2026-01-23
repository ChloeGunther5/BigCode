namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class QatOverflowItem : DisplayMoreItem
    {
        public QatOverflowItem();
        public override BaseItem Copy();
        protected override int GetReInsertIndex();
        public override void Paint(ItemPaintArgs p);
    }
}

