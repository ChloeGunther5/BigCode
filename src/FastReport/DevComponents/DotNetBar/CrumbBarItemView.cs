namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    public class CrumbBarItemView : ButtonItem
    {
        private CrumbBarItem _AttachedItem;
        private DateTime _PopupCloseTime;
        private bool _Expanded;

        public CrumbBarItemView();
        private void AttachedItemPopupClose(object sender, EventArgs e);
        private void AttachedItemSubItemsChanged(object sender, CollectionChangeEventArgs e);
        private void AttachedItemTextChanged(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        internal static object CreateViewForItem(CrumbBarItem item);
        protected override void Dispose(bool disposing);
        private void InternalExpandedChanged();
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseEnter();
        protected override void OnClick();
        protected override void OnParentChanged();
        protected override void RenderButton(ItemPaintArgs p);
        private void UpdatePopupType();

        public CrumbBarItem AttachedItem { get; internal set; }

        private bool AnyVisibleItems { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded { get; set; }
    }
}

