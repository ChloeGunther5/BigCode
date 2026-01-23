namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Windows.Forms;

    public class ColumnHeaderCollection : CollectionBase
    {
        private Node _ParentNode;
        private FastReport.DevComponents.AdvTree.AdvTree _Parent;
        private SortCellsEventHandler SortCells;
        private bool _UpdatingSortDirection;
        private bool _IsSorted;
        private List<int> _DisplayIndexMap;
        private bool _IsDisplayIndexValid;
        private Rectangle _Bounds;
        internal bool UsesRelativeSize;
        private bool _UpdatingDisplayIndexes;

        [Description("Occurs before the cells are sorted.")]
        public event SortCellsEventHandler SortCells;

        public ColumnHeaderCollection();
        public int Add(ColumnHeader ch);
        public ColumnHeader ColumnAtDisplayIndex(int displayIndex);
        [Obfuscation(Exclude=true)]
        private void ColumnMouseDown(object sender, MouseEventArgs e);
        [Obfuscation(Exclude=true)]
        private void ColumnMouseUp(object sender, MouseEventArgs e);
        public bool Contains(ColumnHeader value);
        internal void CopyTo(ColumnHeader[] array);
        public void CopyTo(ColumnHeader[] array, int index);
        internal void DisplayIndexChanged(ColumnHeader column, int newDisplayIndex, int oldDisplayIndex);
        public int GetDisplayIndex(ColumnHeader column);
        private FastReport.DevComponents.AdvTree.AdvTree GetTree();
        private void HeaderSizeChanged(object sender, EventArgs e);
        public int IndexOf(ColumnHeader value);
        public int IndexOf(string name);
        public int IndexOfDataField(string dataFieldName);
        internal int IndexOfField(string fieldName);
        public void Insert(int index, ColumnHeader value);
        public void InvalidateDisplayIndexes();
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        protected override void OnSet(int index, object oldValue, object newValue);
        protected virtual void OnSortCells(SortEventArgs e);
        public void Remove(ColumnHeader value);
        internal void SetBounds(Rectangle totalBounds);
        internal void SetParentNode(Node parent);
        private void SortCellsHandler(object sender, SortEventArgs e);
        internal void SortDirectionUpdated(ColumnHeader header);
        private void UpdateDisplayIndexMap();
        internal void UpdateSort();
        private void UpdateTreeLayout();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Node ParentNode { get; }

        internal FastReport.DevComponents.AdvTree.AdvTree Parent { get; set; }

        public ColumnHeader this[int index] { get; set; }

        public ColumnHeader this[string name] { get; set; }

        public bool IsSorted { get; internal set; }

        internal List<int> DisplayIndexMap { get; }

        public ColumnHeader LastVisibleColumn { get; }

        public ColumnHeader FirstVisibleColumn { get; }

        [Browsable(false)]
        public Rectangle Bounds { get; }

        internal bool UpdatingDisplayIndexes { get; set; }

        private class DisplayIndexComparer : IComparer<ColumnHeaderCollection.IndexToDisplayIndex>
        {
            public int Compare(ColumnHeaderCollection.IndexToDisplayIndex x, ColumnHeaderCollection.IndexToDisplayIndex y);
        }

        private class IndexToDisplayIndex
        {
            public int Index;
            public int DisplayIndex;

            public IndexToDisplayIndex(int index, int displayIndex);
        }
    }
}

