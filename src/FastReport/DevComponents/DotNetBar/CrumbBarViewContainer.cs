namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    internal class CrumbBarViewContainer : ImageItem
    {
        private int _CalculatedHeight;
        private bool _InternalRemove;

        public CrumbBarViewContainer();
        internal void ClearViewItems();
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected internal override void OnSubItemExpandChange(BaseItem item);
        public override void Paint(ItemPaintArgs pa);
        public override void RecalcSize();
        internal void RestoreOverflowItems();

        internal int CalculatedHeight { get; }

        internal LabelItem ImageLabel { get; }

        internal CrumbBarOverflowButton OverflowButton { get; }

        [DefaultValue(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool Expanded { get; set; }
    }
}

