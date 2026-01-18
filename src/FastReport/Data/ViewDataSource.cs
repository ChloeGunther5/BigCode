namespace FastReport.Data
{
    using System;
    using System.Collections;
    using System.Data;
    using System.Runtime.CompilerServices;

    public class ViewDataSource : DataSourceBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue(Column column)
        {
            column.zQPh5COC3f ??= this.View.Table.Columns.IndexOf(column.Name);
            return ((base.CurrentRow == null) ? null : ((DataRowView) base.CurrentRow)[(int) column.zQPh5COC3f]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitSchema()
        {
            if (base.Columns.Count == 0)
            {
                this.OgZ2MSmC3Gg();
            }
            foreach (Column column in base.Columns)
            {
                column.zQPh5COC3f = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void JOf2M7BN3AI()
        {
            if (this.View != null)
            {
                foreach (DataColumn column in this.View.Table.Columns)
                {
                    if (base.Columns.FindByName(column.ColumnName) == null)
                    {
                        Column column2 = this.KUC2MiUaLqO(column);
                        column2.Enabled = true;
                        base.Columns.Add(column2);
                    }
                }
                int num = 0;
                while (num < base.Columns.Count)
                {
                    Column column3 = base.Columns[num];
                    if (!column3.Calculated && !this.View.Table.Columns.Contains(column3.Name))
                    {
                        column3.Dispose();
                        continue;
                    }
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Column KUC2MiUaLqO(DataColumn  )
        {
            Column column = new Column {
                Name =  .ColumnName,
                Alias =  .Caption,
                DataType =  .DataType
            };
            if (column.DataType == typeof(byte[]))
            {
                column.BindableControl = ColumnBindableControl.Picture;
            }
            else if (column.DataType == typeof(bool))
            {
                column.BindableControl = ColumnBindableControl.CheckBox;
            }
            return column;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void LoadData(ArrayList rows)
        {
            base.ewphj7kvpk();
            if (base.ForceLoadData || (rows.Count == 0))
            {
                rows.Clear();
                for (int i = 0; i < this.View.Count; i++)
                {
                    rows.Add(this.View[i]);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OgZ2MSmC3Gg()
        {
            base.Columns.Clear();
            if (this.View != null)
            {
                foreach (DataColumn column in this.View.Table.Columns)
                {
                    Column column2 = this.KUC2MiUaLqO(column);
                    base.Columns.Add(column2);
                }
            }
        }

        public DataView View =>
            base.Reference as DataView;
    }
}

