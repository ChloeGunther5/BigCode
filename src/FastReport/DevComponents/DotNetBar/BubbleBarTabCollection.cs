namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Reflection;

    public class BubbleBarTabCollection : CollectionBase
    {
        private BubbleBar m_Owner;

        public BubbleBarTabCollection(BubbleBar owner);
        public int Add(BubbleBarTab tab);
        public bool Contains(BubbleBarTab value);
        internal void CopyTo(ISimpleTab[] array);
        internal void CopyTo(IBlock[] array);
        public void CopyTo(BubbleBarTab[] array, int index);
        internal BubbleBarTab GetNextVisibleTab(BubbleBarTab tabFrom);
        internal BubbleBarTab GetPreviousVisibleTab(BubbleBarTab tabFrom);
        public int IndexOf(BubbleBarTab value);
        public void Insert(int index, BubbleBarTab value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(BubbleBarTab value);

        public BubbleBarTab this[int index] { get; set; }
    }
}

