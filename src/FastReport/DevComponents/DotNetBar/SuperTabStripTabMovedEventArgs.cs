namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;

    public class SuperTabStripTabMovedEventArgs : SuperTabStripTabActionCancelEventArgs
    {
        private List<BaseItem> _OldOrder;
        private List<BaseItem> _NewOrder;

        public SuperTabStripTabMovedEventArgs(BaseItem tab, List<BaseItem> oldOrder, List<BaseItem> newOrder);

        public List<BaseItem> OldOrder { get; }

        public List<BaseItem> NewOrder { get; set; }
    }
}

