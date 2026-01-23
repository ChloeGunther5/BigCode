namespace FastReport.DevComponents.DotNetBar.Ribbon
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class SubItemsQatCollection : SubItemsCollection
    {
        private QatToolbar m_QatToolbar;

        public SubItemsQatCollection(QatToolbar qatToolbar);
        protected override void OnInsert(int index, object value);
        protected override void OnInsertComplete(int index, object value);
        protected override void RemoveCompleteInternal(int index, object value);
        protected override void RemoveInternal(int index, object value);
    }
}

