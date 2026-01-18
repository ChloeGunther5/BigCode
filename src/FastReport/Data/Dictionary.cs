namespace FastReport.Data
{
    using cvSFdCyvrMBN3xoYD5d;
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class Dictionary : Base, IParent
    {
        private ConnectionCollection LkL29ytmQ5h;
        private DataSourceCollection K2q29uD41vn;
        private RelationCollection Kr829rS74xO;
        private ParameterCollection Otm29c9EgnN;
        private FastReport.Data.SystemVariables Y7O29JcLtX7;
        private TotalCollection ro829zC1RxW;
        private List<RegDataItem> E9n2GZdwK32;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Dictionary()
        {
            this.LkL29ytmQ5h = new ConnectionCollection(this);
            this.K2q29uD41vn = new DataSourceCollection(this);
            this.Kr829rS74xO = new RelationCollection(this);
            this.Otm29c9EgnN = new ParameterCollection(this);
            this.Y7O29JcLtX7 = new FastReport.Data.SystemVariables(this);
            this.ro829zC1RxW = new TotalCollection(this);
            this.E9n2GZdwK32 = new List<RegDataItem>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            switch (child)
            {
                case (DataConnectionBase _):
                    this.Connections.Add(child as DataConnectionBase);
                    break;

                case (DataSourceBase _):
                    this.DataSources.Add(child as DataSourceBase);
                    break;

                case (Relation _):
                    this.Relations.Add(child as Relation);
                    break;

                case (Parameter _):
                    this.Parameters.Add(child as Parameter);
                    break;

                case (Total _):
                    this.Totals.Add(child as Total);
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child) => 
            (child is DataConnectionBase) || ((child is DataSourceBase) || ((child is Relation) || ((child is Parameter) || (child is Total))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ClearRegisteredData()
        {
            this.E9n2GZdwK32.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string CreateUniqueAlias(string alias)
        {
            string str = alias;
            for (int i = 1; this.FindByAlias(alias) != null; i++)
            {
                alias = str + i.ToString();
            }
            return alias;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string CreateUniqueName(string name)
        {
            string str = name;
            for (int i = 1; (this.FindByName(name) != null) || (base.Report.FindObject(name) != null); i++)
            {
                name = str + i.ToString();
            }
            return name;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader)
        {
            base.Deserialize(reader);
            this.ReRegisterData();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataComponentBase FindByAlias(string alias)
        {
            DataComponentBase base3;
            using (IEnumerator enumerator = base.AllObjects.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Base current = (Base) enumerator.Current;
                        if (!(current is DataConnectionBase) && !(current is Relation))
                        {
                            if (!(current is DataSourceBase) || (alias != (current as DataSourceBase).xtKhMU1j9b()))
                            {
                                continue;
                            }
                            base3 = current as DataSourceBase;
                        }
                        else
                        {
                            if (alias != (current as DataComponentBase).Alias)
                            {
                                continue;
                            }
                            base3 = current as DataComponentBase;
                        }
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return base3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Base FindByName(string name)
        {
            Base base3;
            using (IEnumerator enumerator = base.AllObjects.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Base current = (Base) enumerator.Current;
                        if ((!(current is DataConnectionBase) && (!(current is DataSourceBase) && (!(current is Relation) && (!(current is Parameter) || !ReferenceEquals(current.Parent, this))))) && !(current is Total))
                        {
                            continue;
                        }
                        if (name != current.Name)
                        {
                            continue;
                        }
                        base3 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return base3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataComponentBase FindDataComponent(string referenceName)
        {
            DataComponentBase base4;
            using (IEnumerator enumerator = base.AllObjects.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Base current = (Base) enumerator.Current;
                        DataComponentBase base3 = current as DataComponentBase;
                        if ((base3 == null) || (base3.ReferenceName != referenceName))
                        {
                            continue;
                        }
                        base4 = base3;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return base4;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataSourceBase FindDataTableSource(DataTable table)
        {
            DataSourceBase base3;
            using (IEnumerator enumerator = this.DataSources.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        DataSourceBase current = (DataSourceBase) enumerator.Current;
                        if (!(current is TableDataSource) || (current.Reference != table))
                        {
                            continue;
                        }
                        base3 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return base3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            foreach (DataConnectionBase base2 in this.Connections)
            {
                list.Add(base2);
            }
            foreach (DataSourceBase base3 in this.DataSources)
            {
                list.Add(base3);
            }
            foreach (Relation relation in this.Relations)
            {
                list.Add(relation);
            }
            foreach (Parameter parameter in this.Parameters)
            {
                list.Add(parameter);
            }
            foreach (Total total in this.Totals)
            {
                list.Add(total);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void h2b296P4VZ4(DataRelation  , string  , bool  )
        {
            this.Wuv29f9ZYkd( ,  );
            if (this.FindDataComponent( ) == null)
            {
                Relation relation = new Relation {
                    ReferenceName =  ,
                    Reference =  ,
                    Name =  .RelationName,
                    Enabled =  ,
                    ParentDataSource = this.FindDataTableSource( .ParentTable),
                    ChildDataSource = this.FindDataTableSource( .ChildTable)
                };
                string[] strArray = new string[ .ParentColumns.Length];
                string[] strArray2 = new string[ .ChildColumns.Length];
                for (int i = 0; i <  .ParentColumns.Length; i++)
                {
                    strArray[i] =  .ParentColumns[i].Caption;
                }
                for (int j = 0; j <  .ChildColumns.Length; j++)
                {
                    strArray2[j] =  .ChildColumns[j].Caption;
                }
                relation.ParentColumns = strArray;
                relation.ChildColumns = strArray2;
                this.Relations.Add(relation);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RegDataItem HMq29xfuFF2(string  )
        {
            RegDataItem item2;
            using (List<RegDataItem>.Enumerator enumerator = this.E9n2GZdwK32.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        RegDataItem current = enumerator.Current;
                        if (current.Name !=  )
                        {
                            continue;
                        }
                        item2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return item2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RegDataItem KC229HXp0eH(object  )
        {
            RegDataItem item2;
            using (List<RegDataItem>.Enumerator enumerator = this.E9n2GZdwK32.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        RegDataItem current = enumerator.Current;
                        if (current.Data !=  )
                        {
                            continue;
                        }
                        item2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return item2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream)
        {
            this.Clear();
            using (FRReader reader = new FRReader(base.Report))
            {
                reader.Load(stream);
                reader.Read(this);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(string fileName)
        {
            using (FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                this.Load(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Merge(Dictionary source)
        {
            using (Report report = new Report())
            {
                Dictionary dictionary = report.Dictionary;
                dictionary.RBoiEnv4r(source, true);
                foreach (Base base2 in dictionary.ChildObjects)
                {
                    Base base3 = this.FindByName(base2.Name);
                    if (base3 != null)
                    {
                        base3.Dispose();
                    }
                    base2.Parent = this;
                }
                source.PlZ29BhadV8(this);
                this.ReRegisterData();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void PlZ29BhadV8(Dictionary  )
        {
            foreach (RegDataItem item in this.E9n2GZdwK32)
            {
                 .RegisterData(item.Data, item.Name, false);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterBusinessObject(IEnumerable data, string referenceName, int maxNestingLevel, bool enabled)
        {
            this.Wuv29f9ZYkd(data, referenceName);
            Type type = data.GetType();
            if (data is BindingSource)
            {
                type = !((data as BindingSource).DataSource is Type) ? (data as BindingSource).DataSource.GetType() : ((data as BindingSource).DataSource as Type);
            }
            AfRhdGy7tuoeeVTQwZW wzw = new AfRhdGy7tuoeeVTQwZW(this);
            BusinessObjectDataSource source = this.FindDataComponent(referenceName) as BusinessObjectDataSource;
            if (source != null)
            {
                source.Reference = data;
                source.DataType = type;
                wzw.LMagn6rxdDh(source, maxNestingLevel);
            }
            else
            {
                source = new BusinessObjectDataSource {
                    ReferenceName = referenceName,
                    Reference = data,
                    DataType = type,
                    Name = this.CreateUniqueName(referenceName)
                };
                source.Alias = this.CreateUniqueAlias(source.Alias);
                source.Enabled = enabled;
                this.DataSources.Add(source);
                wzw.QTUgndoZ2Gp(source, maxNestingLevel);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(object data, string name, bool enabled)
        {
            switch (data)
            {
                case (DataSet _):
                    this.TKX29Qk0Lxv(data as DataSet, name, enabled);
                    break;

                case (DataTable _):
                    this.VrE29dyqXi2(data as DataTable, name, enabled);
                    break;

                case (DataView _):
                    this.RegisterDataView(data as DataView, name, enabled);
                    break;

                case (DataRelation _):
                    this.h2b296P4VZ4(data as DataRelation, name, enabled);
                    break;

                case (IEnumerable _):
                    this.RegisterBusinessObject(data as IEnumerable, name, 1, enabled);
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterDataView(DataView view, string referenceName, bool enabled)
        {
            this.Wuv29f9ZYkd(view, referenceName);
            ViewDataSource source = this.FindDataComponent(referenceName) as ViewDataSource;
            if (source != null)
            {
                source.Reference = view;
                source.InitSchema();
                source.JOf2M7BN3AI();
            }
            else
            {
                source = new ViewDataSource {
                    ReferenceName = referenceName,
                    Reference = view,
                    Name = this.CreateUniqueName(referenceName)
                };
                source.Alias = this.CreateUniqueAlias(source.Alias);
                source.Enabled = enabled;
                source.InitSchema();
                this.DataSources.Add(source);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            switch (child)
            {
                case (DataConnectionBase _):
                    this.Connections.Remove(child as DataConnectionBase);
                    break;

                case (DataSourceBase _):
                    this.DataSources.Remove(child as DataSourceBase);
                    break;

                case (Relation _):
                    this.Relations.Remove(child as Relation);
                    break;

                case (Parameter _):
                    this.Parameters.Remove(child as Parameter);
                    break;

                case (Total _):
                    this.Totals.Remove(child as Total);
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ReRegisterData()
        {
            this.PlZ29BhadV8(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(Stream stream)
        {
            using (FRWriter writer = new FRWriter())
            {
                writer.Write(this);
                writer.Save(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(string fileName)
        {
            using (FileStream stream = new FileStream(fileName, FileMode.Create))
            {
                this.Save(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            writer.ItemName = base.ClassName;
            foreach (Base base2 in base.ChildObjects)
            {
                if ((base2 is Parameter) || ((base2 is Total) || ((base2 is DataComponentBase) && (base2 as DataComponentBase).Enabled)))
                {
                    writer.Write(base2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void TKX29Qk0Lxv(DataSet  , string  , bool  )
        {
            foreach (DataTable table in  .Tables)
            {
                this.VrE29dyqXi2(table,   + "." + table.TableName,  );
            }
            foreach (DataRelation relation in  .Relations)
            {
                this.h2b296P4VZ4(relation,   + "." + relation.RelationName,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UnregisterData(object data)
        {
            this.UnregisterData(data, "Data");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UnregisterData(object data, string name)
        {
            int index = 0;
            while (true)
            {
                if (index < this.E9n2GZdwK32.Count)
                {
                    RegDataItem item = this.E9n2GZdwK32[index];
                    if (item.Name != name)
                    {
                        index++;
                        continue;
                    }
                    this.E9n2GZdwK32.RemoveAt(index);
                }
                DataComponentBase base2 = this.FindDataComponent(name);
                if (base2 != null)
                {
                    base2.Dispose();
                }
                if (data is DataSet)
                {
                    foreach (DataTable table in (data as DataSet).Tables)
                    {
                        this.UnregisterData(table, name + "." + table.TableName);
                    }
                    foreach (DataRelation relation in (data as DataSet).Relations)
                    {
                        this.UnregisterData(relation, name + "." + relation.RelationName);
                    }
                }
                return;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateRelations()
        {
            foreach (Relation relation in this.Relations)
            {
                relation.Enabled = ((relation.ParentDataSource != null) && (relation.ParentDataSource.Enabled && (relation.ChildDataSource != null))) && relation.ChildDataSource.Enabled;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void VrE29dyqXi2(DataTable  , string  , bool  )
        {
            this.Wuv29f9ZYkd( ,  );
            TableDataSource source = this.FindDataComponent( ) as TableDataSource;
            if (source != null)
            {
                source.Reference =  ;
                source.InitSchema();
                source.lXJIZoi7EKc(true);
            }
            else
            {
                source = this.FindByAlias( ) as TableDataSource;
                if ((source == null) &&  .StartsWith("Data."))
                {
                    source = this.FindByAlias( .Remove(0, 5)) as TableDataSource;
                }
                if ((source != null) && ((source.Connection != null) || source.mpmIZp0fNvV()))
                {
                    source.W1PIZYf7Cki(true);
                    source.Reference =  ;
                    source.InitSchema();
                    source.lXJIZoi7EKc(true);
                }
                else
                {
                    source = new TableDataSource {
                        ReferenceName =  ,
                        Reference =  ,
                        Name = this.CreateUniqueName( .Contains(".") ?  .TableName :  )
                    };
                    source.Alias = this.CreateUniqueAlias(source.Alias);
                    source.Enabled =  ;
                    source.InitSchema();
                    this.DataSources.Add(source);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Wuv29f9ZYkd(object  , string  )
        {
            if (this.KC229HXp0eH( ) == null)
            {
                this.E9n2GZdwK32.Add(new RegDataItem( ,  ));
            }
        }

        public ConnectionCollection Connections =>
            this.LkL29ytmQ5h;

        public DataSourceCollection DataSources =>
            this.K2q29uD41vn;

        public RelationCollection Relations =>
            this.Kr829rS74xO;

        public ParameterCollection Parameters =>
            this.Otm29c9EgnN;

        public FastReport.Data.SystemVariables SystemVariables =>
            this.Y7O29JcLtX7;

        public TotalCollection Totals =>
            this.ro829zC1RxW;

        public List<RegDataItem> RegisteredItems =>
            this.E9n2GZdwK32;

        public class RegDataItem
        {
            public object Data;
            public string Name;

            [MethodImpl(MethodImplOptions.NoInlining)]
            internal RegDataItem(object data, string name)
            {
                this.Data = data;
                this.Name = name;
            }
        }
    }
}

