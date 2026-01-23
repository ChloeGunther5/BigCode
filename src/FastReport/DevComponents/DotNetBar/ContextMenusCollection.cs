namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class ContextMenusCollection : CollectionBase
    {
        private DotNetBarManager m_Owner;

        public ContextMenusCollection(DotNetBarManager owner);
        public int Add(BaseItem item);
        public bool Contains(BaseItem value);
        public bool Contains(string name);
        public void CopyTo(BaseItem[] array, int index);
        public int IndexOf(BaseItem value);
        public int IndexOf(string name);
        public void Insert(int index, BaseItem value);
        protected override void OnClear();
        public void Remove(BaseItem value);
        internal void SetOwner(DotNetBarManager owner);

        public BaseItem this[int index] { get; set; }

        public BaseItem this[string name] { get; set; }
    }
}

