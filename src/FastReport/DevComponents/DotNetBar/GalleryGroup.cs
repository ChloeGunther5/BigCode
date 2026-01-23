namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;

    [DesignTimeVisible(false), TypeConverter("FastReport.DevComponents.DotNetBar.Design.GalleryGroupConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class GalleryGroup : Component
    {
        private string m_Text;
        private string m_Name;
        private GalleryContainer m_ParentGallery;
        private int m_DisplayOrder;
        private SubItemsCollection m_Items;

        public GalleryGroup();
        internal void SetParentGallery(GalleryContainer value);
        public override string ToString();

        [Localizable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates title of the group that will be displayed on the group label when on popup gallery."), DefaultValue(""), Browsable(true)]
        public string Text { get; set; }

        [Description("Indicates the name used to identify the group."), Browsable(false), Category("Design")]
        public string Name { get; set; }

        [Browsable(false)]
        public GalleryContainer ParentGallery { get; }

        [Category("Layout"), Browsable(true), DefaultValue(0), Description("Indicates display order for the group when displayed on the popup.")]
        public int DisplayOrder { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SubItemsCollection Items { get; }
    }
}

