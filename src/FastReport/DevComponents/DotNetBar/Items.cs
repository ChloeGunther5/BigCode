namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class Items : IEnumerable, IDisposable
    {
        private SortedList m_Items;
        private DotNetBarManager m_Owner;

        internal Items(DotNetBarManager objOwner);
        public void Add(BaseItem objItem);
        public void AddCopy(BaseItem objItem);
        public void Clear();
        public bool Contains(BaseItem objItem);
        public bool Contains(string sName);
        public void Dispose();
        public IEnumerator GetEnumerator();
        private BaseItem GetItem(string sName, BaseItem objParent);
        public void Remove(BaseItem objItemToRemove);
        public void Remove(string sItemName);
        private bool RemoveItem(string sName, BaseItem objParent);

        public BaseItem this[string sItemName] { get; }

        public BaseItem this[int iIndex] { get; }

        public int Count { get; }
    }
}

