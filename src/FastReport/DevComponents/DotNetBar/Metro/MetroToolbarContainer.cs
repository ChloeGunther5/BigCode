namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public class MetroToolbarContainer : ImageItem, IDesignTimeProvider
    {
        private SimpleItemContainer _MainItemsContainer;
        private ButtonItem _ExpandButton;
        private ItemContainer _ExtraItemsContainer;
        private MetroToolbar _MetroToolbar;
        private bool _ExpandButtonVisible;

        public MetroToolbarContainer(MetroToolbar parent);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        public void DrawReversibleMarker(int iPos, bool Before);
        private void ExpandButtonClick(object sender, EventArgs e);
        public InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem);
        public void InsertItemAt(BaseItem objItem, int iPos, bool Before);
        protected virtual void OnExpandButtonVisibleChanged(bool oldValue, bool newValue);
        public override void Paint(ItemPaintArgs pa);
        public override void RecalcSize();
        private void UpdateExpandButtonImage();
        public void UpdateSystemColors();

        [DefaultValue(true)]
        public bool ExpandButtonVisible { get; set; }

        public SimpleItemContainer MainItemsContainer { get; }

        public ItemContainer ExtraItemsContainer { get; }

        [DefaultValue(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool Expanded { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override Size SubItemsImageSize { get; set; }
    }
}

