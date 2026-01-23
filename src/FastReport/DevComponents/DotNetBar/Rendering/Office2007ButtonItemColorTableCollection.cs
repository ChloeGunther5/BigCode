namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class Office2007ButtonItemColorTableCollection : CollectionBase
    {
        private Hashtable m_Keys;

        public Office2007ButtonItemColorTableCollection();
        public int Add(Office2007ButtonItemColorTable colorTable);
        public bool Contains(Office2007ButtonItemColorTable value);
        public bool Contains(string name);
        internal void CopyTo(Office2007ButtonItemColorTable[] array);
        public void CopyTo(Office2007ButtonItemColorTable[] array, int index);
        public int IndexOf(Office2007ButtonItemColorTable value);
        public void Insert(int index, Office2007ButtonItemColorTable value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(Office2007ButtonItemColorTable value);

        public Office2007ButtonItemColorTable this[int index] { get; set; }

        public Office2007ButtonItemColorTable this[string name] { get; }
    }
}

