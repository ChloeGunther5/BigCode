namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class Bars : CollectionBase, IDisposable
    {
        private DotNetBarManager m_Owner;

        internal Bars(DotNetBarManager Owner);
        public void Add(Bar bar);
        internal void ClearNonDocumentBars();
        public bool Contains(Bar bar);
        public bool Contains(string name);
        public void CopyTo(Array array);
        public void Dispose();
        public int IndexOf(Bar bar);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public virtual void Remove(Bar bar);

        internal DotNetBarManager Owner { get; }

        public Bar this[int Index] { get; }

        public Bar this[string Name] { get; }
    }
}

