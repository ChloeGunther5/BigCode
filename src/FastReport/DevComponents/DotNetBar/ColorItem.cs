namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Xml;

    public class ColorItem : BaseItem
    {
        private System.Drawing.Color m_Color;
        private Size m_DesiredSize;
        private bool m_MouseOver;
        private eColorItemBorder m_Border;

        public ColorItem() : this("", "")
        {
        }

        public ColorItem(string sName) : this(sName, "")
        {
        }

        public ColorItem(string sName, string ItemText) : base(sName, ItemText)
        {
            this.m_Color = System.Drawing.Color.Black;
            this.m_DesiredSize = new Size(13, 13);
            this.m_Border = eColorItemBorder.All;
            this.IsAccessible = false;
            this.CanCustomize = false;
        }

        public ColorItem(string sName, string ItemText, System.Drawing.Color color) : base(sName, ItemText)
        {
            this.m_Color = System.Drawing.Color.Black;
            this.m_DesiredSize = new Size(13, 13);
            this.m_Border = eColorItemBorder.All;
            this.IsAccessible = false;
            this.CanCustomize = false;
            this.m_Color = color;
        }

        public override BaseItem Copy()
        {
            ColorItem objCopy = new ColorItem(base.m_Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            ColorItem objCopy = copy as ColorItem;
            base.CopyToItem(objCopy);
            objCopy.DesiredSize = this.DesiredSize;
            objCopy.Color = this.Color;
            objCopy.Border = this.Border;
        }

        public override void Deserialize(ItemSerializationContext context)
        {
            base.Deserialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            ElementSerializer.Deserialize(this, itemXmlElement);
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseEnter()
        {
            base.InternalMouseEnter();
            this.SetMouseOver(true);
            BaseItem parent = this.Parent;
            while ((parent != null) && !(parent is ColorPickerDropDown))
            {
                parent = parent.Parent;
            }
            if ((parent != null) && (parent is ColorPickerDropDown))
            {
                ((ColorPickerDropDown) parent).InvokeColorPreview(new ColorPreviewEventArgs(this.Color, this));
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            this.SetMouseOver(false);
        }

        public override void Paint(ItemPaintArgs p)
        {
            BaseRenderer renderer = p.Renderer;
            if (renderer != null)
            {
                renderer.DrawColorItem(new ColorItemRendererEventArgs(p.Graphics, this));
            }
            else
            {
                ColorItemPainter painter = PainterFactory.CreateColorItemPainter(this);
                if (painter != null)
                {
                    painter.PaintColorItem(new ColorItemRendererEventArgs(p.Graphics, this));
                }
            }
        }

        public override void RecalcSize()
        {
            base.m_Rect.Size = this.m_DesiredSize;
            base.RecalcSize();
        }

        protected internal override void Serialize(ItemSerializationContext context)
        {
            base.Serialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            ElementSerializer.Serialize(this, itemXmlElement);
        }

        private void SetMouseOver(bool value)
        {
            if (value != this.m_MouseOver)
            {
                this.m_MouseOver = value;
                this.Refresh();
            }
        }

        private bool ShouldSerializeColor() => 
            this.m_Color != System.Drawing.Color.Black;

        private bool ShouldSerializeDesiredSize() => 
            (this.m_DesiredSize.Width != 13) || (this.m_DesiredSize.Height != 13);

        [DevCoSerialize, DevCoBrowsable(true), Description("Indicates the color represented by this item."), Browsable(true), Category("Appearance")]
        public System.Drawing.Color Color
        {
            get => 
                this.m_Color;
            set
            {
                this.m_Color = value;
                base.OnAppearanceChanged();
            }
        }

        [DevCoSerialize, DevCoBrowsable(true), Description("Indicates the size of the item when displayed."), Browsable(true), Category("Appearance")]
        public Size DesiredSize
        {
            get => 
                this.m_DesiredSize;
            set
            {
                if ((value.Width > 0) && (value.Height > 0))
                {
                    this.m_DesiredSize = value;
                    this.NeedRecalcSize = true;
                    base.OnAppearanceChanged();
                }
            }
        }

        [Browsable(true), Description("Indicate border drawn around the item"), DefaultValue(15), DevCoSerialize, DevCoBrowsable(true)]
        public eColorItemBorder Border
        {
            get => 
                this.m_Border;
            set
            {
                this.m_Border = value;
                base.OnAppearanceChanged();
            }
        }

        public bool IsMouseOver =>
            this.m_MouseOver;
    }
}

