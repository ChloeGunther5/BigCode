namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public abstract class ImageItem : BaseItem
    {
        private Size m_SubItemsImageSize;
        private Size m_ImageSize;
        internal static Size _InitalImageSize = new Size(0x10, 0x10);

        public ImageItem() : this("", "")
        {
        }

        public ImageItem(string sName) : this(sName, "")
        {
        }

        public ImageItem(string sName, string ItemText) : base(sName, ItemText)
        {
            this.m_SubItemsImageSize = _InitalImageSize;
            this.m_ImageSize = _InitalImageSize;
        }

        protected internal override void OnAfterItemRemoved(BaseItem item)
        {
            base.OnAfterItemRemoved(item);
            if (item != null)
            {
                this.RefreshSubItemImageSize();
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void OnImageChanged()
        {
        }

        protected override void OnIsOnCustomizeDialogChanged()
        {
            if (base.IsOnCustomizeDialog && ((this.m_ImageSize.Width == _InitalImageSize.Width) && (this.m_ImageSize.Height == _InitalImageSize.Height)))
            {
                this.m_ImageSize = new Size(0x10, 0x10);
            }
            base.OnIsOnCustomizeDialogChanged();
        }

        protected internal override void OnItemAdded(BaseItem objItem)
        {
            base.OnItemAdded(objItem);
            ImageItem item = objItem as ImageItem;
            if (item != null)
            {
                Size subItemsImageSize = this.m_SubItemsImageSize;
                if (item.ImageSize.Width > this.m_SubItemsImageSize.Width)
                {
                    subItemsImageSize.Width = item.ImageSize.Width;
                }
                if (item.ImageSize.Height > this.m_SubItemsImageSize.Height)
                {
                    subItemsImageSize.Height = item.ImageSize.Height;
                }
                this.SubItemsImageSize = subItemsImageSize;
            }
        }

        public virtual void OnSubItemImageSizeChanged(BaseItem objItem)
        {
            ImageItem item = objItem as ImageItem;
            if (item != null)
            {
                if (this.SubItems.Count == 1)
                {
                    this.SubItemsImageSize = new Size(item.ImageSize.Width, item.ImageSize.Height);
                }
                else
                {
                    Size subItemsImageSize = this.m_SubItemsImageSize;
                    if (item.ImageSize.Width > this.m_SubItemsImageSize.Width)
                    {
                        subItemsImageSize.Width = item.ImageSize.Width;
                    }
                    if (item.ImageSize.Height > this.m_SubItemsImageSize.Height)
                    {
                        subItemsImageSize.Height = item.ImageSize.Height;
                    }
                    this.SubItemsImageSize = subItemsImageSize;
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual void RefreshImageSize()
        {
            this.SubItemsImageSize = _InitalImageSize;
            this.m_ImageSize = _InitalImageSize;
            this.OnImageChanged();
            if (base.m_SubItems != null)
            {
                foreach (BaseItem item in this.SubItems)
                {
                    if (item is ImageItem)
                    {
                        ((ImageItem) item).RefreshImageSize();
                    }
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void RefreshSubItemImageSize()
        {
            this.SubItemsImageSize = Size.Empty;
            if (base.m_SubItems != null)
            {
                foreach (BaseItem item in this.SubItems)
                {
                    ImageItem item2 = item as ImageItem;
                    if (item2 != null)
                    {
                        Size subItemsImageSize = this.m_SubItemsImageSize;
                        if (item2.ImageSize.Width > this.m_SubItemsImageSize.Width)
                        {
                            subItemsImageSize.Width = item2.ImageSize.Width;
                        }
                        if (item2.ImageSize.Height > this.m_SubItemsImageSize.Height)
                        {
                            subItemsImageSize.Height = item2.ImageSize.Height;
                        }
                        this.SubItemsImageSize = subItemsImageSize;
                    }
                }
            }
            if (this.SubItemsImageSize.IsEmpty)
            {
                this.SubItemsImageSize = _InitalImageSize;
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual Size ImageSize
        {
            get => 
                this.m_ImageSize;
            set => 
                this.m_ImageSize = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Size SubItemsImageSize
        {
            get => 
                this.m_SubItemsImageSize;
            set => 
                this.m_SubItemsImageSize = value;
        }
    }
}

