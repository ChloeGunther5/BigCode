namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(MetroTilePanel), "Metro.MetroTilePanel.ico"), ComVisible(false), ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.MetroTilePanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class MetroTilePanel : ItemPanel
    {
        private const int DefaultItemSpacing = 0x20;

        public MetroTilePanel();
        protected override void OnDragInProgressChanged();
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnMouseDragOverProcessed(int x, int y, DragEventArgs dragArgs);

        [Browsable(true), DefaultValue(true)]
        public virtual bool AutoScroll { get; set; }

        [Description("Indicates spacing in pixels between items."), Browsable(true), DefaultValue(0x20), Category("Layout")]
        public override int ItemSpacing { get; set; }

        [Category("Layout"), Browsable(false), DefaultValue(false)]
        public override bool ResizeItemsToFit { get; set; }

        protected override Size DefaultSize { get; }
    }
}

