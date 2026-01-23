namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;

    public class HeadersCollection : CollectionBase
    {
        private FastReport.DevComponents.AdvTree.AdvTree m_Parent;

        public int Add(HeaderDefinition ch);
        public bool Contains(HeaderDefinition value);
        internal void CopyTo(HeaderDefinition[] array);
        public void CopyTo(HeaderDefinition[] array, int index);
        public HeaderDefinition GetByName(string name);
        public int IndexOf(HeaderDefinition value);
        public void Insert(int index, HeaderDefinition value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(HeaderDefinition value);
        internal void SetParent(FastReport.DevComponents.AdvTree.AdvTree parent);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.DevComponents.AdvTree.AdvTree Parent { get; }

        public HeaderDefinition this[int index] { get; set; }
    }
}

