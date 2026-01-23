namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class StepItemContainer : ImageItem, IDesignTimeProvider
    {
        private ItemDisplay m_ItemDisplay;
        private int _PointerSize;
        private int _CalculatedWidth;
        private int _CalculatedHeight;

        public StepItemContainer();
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool Before);
        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem dragItem);
        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool Before);
        protected virtual InsertPosition GetContainerInsertPosition(Point pScreen, BaseItem dragItem);
        internal ItemDisplay GetItemDisplay();
        internal void InternalCopyToItem(StepItemContainer copy);
        protected virtual void OnPointerSizeChanged(int oldValue, int newValue);
        public override void Paint(ItemPaintArgs p);
        public override void RecalcSize();

        [DefaultValue(10), Category("Appearance"), Description("Gets or sets the arrow pointer width for the StepItem objects hosted within this container.")]
        public int PointerSize { get; set; }

        internal int CalculatedWidth { get; set; }

        internal int CalculatedHeight { get; set; }
    }
}

