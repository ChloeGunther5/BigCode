namespace FastReport.Data
{
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Threading;

    public class BusinessObjectDataSource : DataSourceBase
    {
        private LoadBusinessObjectEventHandler N7x2MWL2DeQ;

        public event LoadBusinessObjectEventHandler LoadBusinessObject
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                LoadBusinessObjectEventHandler objA = this.N7x2MWL2DeQ;
                while (true)
                {
                    LoadBusinessObjectEventHandler comparand = objA;
                    LoadBusinessObjectEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<LoadBusinessObjectEventHandler>(ref this.N7x2MWL2DeQ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                LoadBusinessObjectEventHandler objA = this.N7x2MWL2DeQ;
                while (true)
                {
                    LoadBusinessObjectEventHandler comparand = objA;
                    LoadBusinessObjectEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<LoadBusinessObjectEventHandler>(ref this.N7x2MWL2DeQ, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader)
        {
            base.Deserialize(reader);
            if (!string.IsNullOrEmpty(base.ReferenceName) && base.ReferenceName.Contains("."))
            {
                string[] strArray = base.ReferenceName.Split(new char[] { '.' });
                base.PropName = strArray[strArray.Length - 1];
                base.ReferenceName = "";
            }
            List<string> list = new List<string>();
            foreach (Column column in base.Columns)
            {
                if (column is BusinessObjectDataSource)
                {
                    list.Add(column.PropName);
                }
            }
            for (int i = 0; i < base.Columns.Count; i++)
            {
                Column column2 = base.Columns[i];
                if (!(column2 is BusinessObjectDataSource) && list.Contains(column2.PropName))
                {
                    column2.Dispose();
                    i--;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FbK2MG50IpW(IEnumerable  , ArrayList  )
        {
            if (  != null)
            {
                this.rPK2M3ImREb();
                IEnumerator enumerator =  .GetEnumerator();
                while (enumerator.MoveNext())
                {
                     .Add(enumerator.Current);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue(Column column)
        {
            if (column == null)
            {
                return null;
            }
            if ((column.PropDescriptor == null) && (column.PropName == "Value"))
            {
                return base.CurrentRow;
            }
            List<Column> list = new List<Column>();
            while (true)
            {
                object obj3;
                if (!ReferenceEquals(column, this))
                {
                    list.Insert(0, column);
                    column = column.Parent as Column;
                    continue;
                }
                object currentRow = base.CurrentRow;
                using (List<Column>.Enumerator enumerator = list.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            Column current = enumerator.Current;
                            if (currentRow != null)
                            {
                                currentRow = current.PropDescriptor.GetValue(currentRow);
                                continue;
                            }
                            obj3 = null;
                        }
                        else
                        {
                            return currentRow;
                        }
                        break;
                    }
                }
                return obj3;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue(string alias)
        {
            Column column = this;
            foreach (string str in alias.Split(new char[] { '.' }))
            {
                column = column.Columns.FindByAlias(str);
                if (column == null)
                {
                    return null;
                }
            }
            return this.GetValue(column);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitSchema()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void LoadData(ArrayList rows)
        {
            rows.Clear();
            base.ewphj7kvpk();
            DataSourceBase parentDataSource = base.ParentDataSource;
            if ((parentDataSource != null) && (parentDataSource.RowCount > 0))
            {
                this.FbK2MG50IpW(base.Value as IEnumerable, rows);
            }
            else
            {
                if ((parentDataSource != null) && (parentDataSource.i6GhwpCPxo().Count == 0))
                {
                    parentDataSource.Init();
                }
                if (parentDataSource == null)
                {
                    this.FbK2MG50IpW(base.Reference as IEnumerable, rows);
                }
                else
                {
                    parentDataSource.First();
                    while (parentDataSource.HasMoreRows)
                    {
                        this.FbK2MG50IpW(base.Value as IEnumerable, rows);
                        parentDataSource.Next();
                    }
                    parentDataSource.MGYh3Z3HJW();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rPK2M3ImREb()
        {
            if (this.N7x2MWL2DeQ != null)
            {
                this.N7x2MWL2DeQ(this, new LoadBusinessObjectEventArgs(base.Value));
            }
        }
    }
}

