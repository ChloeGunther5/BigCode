namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class CalendarBase : ImageItem, IDesignTimeProvider
    {
        private ElementStyle _BackgroundStyle;
        private ItemDisplay _ItemDisplay;

        public CalendarBase();
        private void BackgroundStyleChanged(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem c);
        protected override void Dispose(bool disposing);
        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool Before);
        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem dragItem);
        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool Before);
        protected virtual Rectangle GetClipRectangle();
        protected virtual InsertPosition GetContainerInsertPosition(Point pScreen, BaseItem dragItem);
        internal ItemDisplay GetItemDisplay();
        protected virtual ElementStyle GetRenderBackgroundStyle(out bool disposeStyle);
        public override void Paint(ItemPaintArgs p);
        protected virtual void PaintBackground(ItemPaintArgs p);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Style"), Description("Gets or sets container background style.")]
        public ElementStyle BackgroundStyle { get; }

        [DefaultValue(""), Description("Indicates the name used to identify item."), Category("Design")]
        public override string Name { get; set; }

        [DefaultValue(20), DevCoBrowsable(true), Browsable(true), Category("Accessibility"), Description("Gets or sets the accessible role of the item.")]
        public override System.Windows.Forms.AccessibleRole AccessibleRole { get; set; }

        [Description("Indicates the Key Tips access key or keys for the item when on Ribbon Control or Ribbon Bar."), DefaultValue(""), Browsable(false), Category("Appearance")]
        public override string KeyTips { get; set; }

        [Browsable(false), Description("Indicates whether the item will auto-collapse (fold) when clicked."), DevCoBrowsable(false), Category("Behavior"), DefaultValue(true)]
        public override bool AutoCollapseOnClick { get; set; }

        [DevCoBrowsable(false), Description("Indicates whether item can be customized by user."), Category("Behavior"), Browsable(false), DefaultValue(true)]
        public override bool CanCustomize { get; set; }

        [Browsable(false), Description("Indicates item category used to group similar items at design-time."), DevCoBrowsable(false), DefaultValue(""), Category("Design")]
        public override string Category { get; set; }

        [Description("Gets or sets whether Click event will be auto repeated when mouse button is kept pressed over the item."), Browsable(false), DevCoBrowsable(false), DefaultValue(false), Category("Behavior")]
        public override bool ClickAutoRepeat { get; set; }

        [Browsable(false), DefaultValue(600), Category("Behavior"), Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item."), DevCoBrowsable(false)]
        public override int ClickRepeatInterval { get; set; }

        [Browsable(false), DefaultValue((string) null), Description("Specifies the mouse cursor displayed when mouse is over the item."), DevCoBrowsable(false), Category("Appearance")]
        public override System.Windows.Forms.Cursor Cursor { get; set; }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(""), Description("Indicates description of the item that is displayed during design."), Category("Design")]
        public override string Description { get; set; }

        [Description("Indicates whether certain global properties are propagated to all items with the same name when changed."), Browsable(false), DevCoBrowsable(false), DefaultValue(true), Category("Behavior")]
        public override bool GlobalItem { get; set; }

        [DefaultValue(0), Description("Determines alignment of the item inside the container."), Browsable(false), DevCoBrowsable(false), Category("Appearance")]
        public override eItemAlignment ItemAlignment { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false), DevCoBrowsable(false), Category("Design"), Description("Indicates list of shortcut keys for this item."), Editor("FastReport.DevComponents.DotNetBar.Design.ShortcutsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShortcutsConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
        public override ShortcutsCollection Shortcuts { get; set; }

        [Browsable(false), Description("Determines whether sub-items are displayed."), DevCoBrowsable(false), DefaultValue(true), Category("Behavior")]
        public override bool ShowSubItems { get; set; }

        [DevCoBrowsable(false), Category("Appearance"), Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only."), DefaultValue(false), Browsable(false)]
        public override bool Stretch { get; set; }

        [Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(false), DevCoBrowsable(false), DefaultValue(false), Category("Appearance")]
        public override bool ThemeAware { get; set; }

        [Localizable(true), DefaultValue(""), Description("Indicates the text that is displayed when mouse hovers over the item."), Category("Appearance"), Browsable(false), DevCoBrowsable(false)]
        public override string Tooltip { get; set; }

        [Browsable(false)]
        public override string Text { get; set; }
    }
}

