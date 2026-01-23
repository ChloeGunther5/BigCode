namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    public class DockSiteInfo
    {
        public DockStyle DockSide;
        public DockSite objDockSite;
        public int DockOffset;
        public int DockLine;
        public int DockedWidth;
        public int DockedHeight;
        public int InsertPosition;
        public bool NewLine;
        public Bar TabDockContainer;
        public bool UseOutline;
        public bool FullSizeDock;
        public bool PartialSizeDock;
        public int DockSiteZOrderIndex;
        public Bar MouseOverBar;
        public eDockSide MouseOverDockSide;
        public Bar LastRelativeDockToBar;
        public long LastRelativeDocumentId;
        public eDockSide LastDockSiteSide;

        public bool IsEmpty();
    }
}

