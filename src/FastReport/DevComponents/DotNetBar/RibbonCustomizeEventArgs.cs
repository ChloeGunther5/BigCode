namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class RibbonCustomizeEventArgs : EventArgs
    {
        public bool Cancel;
        public object ContextObject;
        public BaseItem PopupMenu;

        public RibbonCustomizeEventArgs(object contextObject, BaseItem popupMenuItem);
    }
}

