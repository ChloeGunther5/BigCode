namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;

    public class CellCollection : CollectionBase
    {
        private Node m_ParentNode;
        private Cell _RootCell;

        public int Add(Cell cell);
        public bool Contains(Cell value);
        internal void CopyTo(Cell[] array);
        public void CopyTo(Cell[] array, int index);
        public Cell GetByColumnName(string columnName);
        public int IndexOf(Cell value);
        public void Insert(int index, Cell value);
        protected override void OnClear();
        protected override void OnClearComplete();
        protected override void OnInsert(int index, object value);
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        protected override void OnSet(int index, object oldValue, object newValue);
        public void Remove(Cell value);
        internal void SetParentNode(Node parent);

        public Cell this[int index] { get; set; }

        public Cell this[string name] { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Node ParentNode { get; }
    }
}

