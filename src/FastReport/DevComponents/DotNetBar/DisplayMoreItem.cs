namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public class DisplayMoreItem : PopupItem
    {
        private const int FIXED_SIZE = 14;
        private bool m_MouseOver;
        private bool m_PopupSubItemsOnMenu;
        private eOrientation m_OldOrientation;
        private bool m_Localized;

        public DisplayMoreItem();
        protected virtual void AddItems();
        public override void ClosePopup();
        public override BaseItem Copy();
        protected virtual int GetReInsertIndex();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseDown(MouseEventArgs objArg);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseEnter();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseLeave();
        protected internal override void OnContainerChanged(object objOldContainer);
        protected internal override void OnExpandChange();
        public override void Paint(ItemPaintArgs pa);
        private void PaintDotNet(ItemPaintArgs pa);
        private void PaintOffice(ItemPaintArgs pa);
        private void PaintOffice2003(ItemPaintArgs pa);
        private void PaintThemed(ItemPaintArgs pa);
        public override void Popup(Point p);
        public override void Popup(int x, int y);
        public override void PopupBar(int x, int y);
        public override void PopupMenu(int x, int y);
        public override void RecalcSize();
        public override void Refresh();
        protected virtual void RemoveItems();

        public static int FixedSize { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override bool NeedRecalcSize { get; set; }

        [Browsable(false)]
        public bool IsMouseOver { get; }
    }
}

