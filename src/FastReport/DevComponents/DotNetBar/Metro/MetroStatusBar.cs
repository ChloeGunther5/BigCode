namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(MetroShell), "MetroStatusBar.ico"), ToolboxItem(true), ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.MetroStatusBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class MetroStatusBar : ItemControl
    {
        private GenericItemContainer _ItemContainer;
        private readonly int ResizeHandleWidth;
        private bool _ResizeHandleVisible;
        private string _LicenseKey;

        public MetroStatusBar();
        private void ChildItemAdded(object sender, EventArgs e);
        private void ChildItemRemoved(object sender, ItemRemovedEventArgs e);
        protected override void Dispose(bool disposing);
        protected override Rectangle GetItemContainerRectangle();
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnResizeHandleVisibleChanged(bool oldValue, bool newValue);
        protected override void PaintControlBackground(ItemPaintArgs pa);
        protected override void WndProc(ref Message m);

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether items that cannot fit are displayed on popup.")]
        public bool OverflowEnabled { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public SubItemsCollection Items { get; }

        [DefaultValue(true), Description("Indicates whether resize handle used to resize the parent form is visible."), Category("Appearance")]
        public bool ResizeHandleVisible { get; set; }

        [DefaultValue(2), Category("Appearance"), Description("Gets or sets spacing between items.")]
        public int ItemSpacing { get; set; }

        protected override Size DefaultSize { get; }

        [DefaultValue(""), Browsable(false)]
        public string LicenseKey { get; set; }
    }
}

