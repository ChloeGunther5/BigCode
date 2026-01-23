namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Windows.Forms;

    public interface IOwnerBarSupport
    {
        void AddShortcutsFromBar(Bar bar);
        void BarContextMenu(Control bar, MouseEventArgs e);
        void DockComplete();
        DockSiteInfo GetDockInfo(IDockInfo pDock, int x, int y);
        void InvokeAutoHideChanged(Bar bar, EventArgs e);
        void InvokeAutoHideDisplay(Bar bar, AutoHideDisplayEventArgs e);
        void InvokeBarClosing(Bar bar, BarClosingEventArgs e);
        void InvokeBarDock(Bar bar, EventArgs e);
        void InvokeBarTearOff(Bar bar, EventArgs e);
        void InvokeBarUndock(Bar bar, EventArgs e);
        void InvokeBeforeDockTabDisplay(BaseItem item, EventArgs e);
        void InvokeDockTabChange(Bar bar, DockTabChangeEventArgs e);
        void RemoveShortcutsFromBar(Bar bar);

        ArrayList WereVisible { get; }

        DockSite LeftDockSite { get; set; }

        DockSite RightDockSite { get; set; }

        DockSite TopDockSite { get; set; }

        DockSite BottomDockSite { get; set; }

        DockSite FillDockSite { get; set; }

        DockSite ToolbarLeftDockSite { get; set; }

        DockSite ToolbarRightDockSite { get; set; }

        DockSite ToolbarTopDockSite { get; set; }

        DockSite ToolbarBottomDockSite { get; set; }

        bool ApplyDocumentBarStyle { get; set; }
    }
}

