namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;

    public class NodeComparer : IComparer
    {
        private int _ColumnIndex;

        public NodeComparer()
        {
        }

        public NodeComparer(int columnIndex)
        {
            this._ColumnIndex = columnIndex;
        }

        public virtual int Compare(object x, object y)
        {
            Node node = (Node) x;
            Node node2 = (Node) y;
            return (((this._ColumnIndex >= node.Cells.Count) || (this._ColumnIndex >= node2.Cells.Count)) ? 0 : (!AdvTreeSettings.UseSortAlphaComparer ? Utilities.CompareAlphaNumeric(node.Cells[this._ColumnIndex].Text, node2.Cells[this._ColumnIndex].Text) : Utilities.CompareAlpha(node.Cells[this._ColumnIndex].Text, node2.Cells[this._ColumnIndex].Text)));
        }

        public int ColumnIndex
        {
            get => 
                this._ColumnIndex;
            set => 
                this._ColumnIndex = value;
        }
    }
}

