namespace FastReport.Dialog
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class GridControlColumnCollection : FRCollectionBase, IFRSerializable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public GridControlColumnCollection() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GridControlColumnCollection(GridControl owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            base.Clear();
            while (reader.NextItem())
            {
                GridControlColumn column = new GridControlColumn();
                reader.Read(column);
                base.Add(column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnInsert(int index, object value)
        {
            base.OnInsert(index, value);
            if (base.Owner != null)
            {
                GridControlColumn column = value as GridControlColumn;
                (base.Owner as GridControl).DataGridView.Columns.Insert(index, column.Column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnRemove(int index, object value)
        {
            base.OnRemove(index, value);
            if (base.Owner != null)
            {
                GridControlColumn column = value as GridControlColumn;
                (base.Owner as GridControl).DataGridView.Columns.Remove(column.Column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer)
        {
            writer.ItemName = "Columns";
            foreach (GridControlColumn column in this)
            {
                writer.Write(column);
            }
        }

        public GridControlColumn this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as GridControlColumn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

