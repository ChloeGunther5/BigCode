namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class SuperTabStripTabMovingEventArgs : EventArgs
    {
        private BaseItem _MoveTab;
        private BaseItem _InsertTab;
        private bool _InsertBefore;
        private bool _CanMove;

        public SuperTabStripTabMovingEventArgs(BaseItem moveTab, BaseItem insertTab, bool insertBefore);

        public BaseItem MoveTab { get; }

        public BaseItem InsertTab { get; }

        public bool InsertBefore { get; }

        public bool CanMove { get; set; }
    }
}

