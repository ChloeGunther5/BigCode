namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class TabsCollection : CollectionBase
    {
        private TabStrip m_Owner;
        private bool m_IgnoreEvents;

        public TabsCollection(TabStrip owner);
        internal void _Insert(int index, TabItem value);
        internal void _Remove(TabItem value);
        public int Add(TabItem item);
        public bool Contains(TabItem value);
        public void CopyTo(TabItem[] array, int index);
        private int GetIndexOf(string name);
        public int IndexOf(TabItem value);
        public void Insert(int index, TabItem value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(TabItem value);

        public TabItem this[int index] { get; set; }

        public TabItem this[string name] { get; set; }
    }
}

