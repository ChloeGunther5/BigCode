namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class PanelPopupEventArgs : EventArgs
    {
        public bool Cancel;
        public Rectangle PopupBounds;

        public PanelPopupEventArgs(Rectangle popupBounds);
    }
}

