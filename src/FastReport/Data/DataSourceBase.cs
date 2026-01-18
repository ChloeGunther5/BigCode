namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using jjJ5lZGaPSeRPfVC3cS;
    using K6Eys8WX7kW1nZoPMoU;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using xmMGH30B4FxxsKbHetg;

    [Editor(typeof(FwbWZCG08VuraKyMuyh), typeof(UITypeEditor)), TypeConverter(typeof(BpOIRC0emwLC7RnPF67))]
    public abstract class DataSourceBase : Column
    {
        private ArrayList jcfhF2WnE4 = new ArrayList();
        private ArrayList wbnhDNo5hG = new ArrayList();
        private int HFehq6TTUx;
        private object MoMhKyFaT7;
        private Hashtable urPhahRxQZ = new Hashtable();
        private bool PwjhmWc1pO;
        private Hashtable Fh5h014doa = new Hashtable();
        private Hashtable T2dhPZUcco = new Hashtable();
        private Hashtable v9GhHmCwMn;
        private static bool NXBhxEi72r;
        private EventHandler I9ahfEr57y;

        public event EventHandler Load
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.I9ahfEr57y;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.I9ahfEr57y, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.I9ahfEr57y;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.I9ahfEr57y, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataSourceBase()
        {
            base.SetFlags(Flags.HasGlobalName, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void a32hEK55dL(object  )
        {
            this.MoMhKyFaT7 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void D5qhG2eBo4(Relation  , string  , SortCollection  , bool  )
        {
            if (NXBhxEi72r)
            {
                Config.ReportSettings.s4q23deTZ5J(base.Report, Res.Get("Messages,AccessingData"));
            }
            try
            {
                this.InitSchema();
            }
            catch
            {
            }
            this.jDQhCflmVe();
            this.wbnhDNo5hG.Clear();
            if ((  != null) &&  .Enabled)
            {
                if (! )
                {
                    this.NwwhtroLWv( );
                }
                else
                {
                    DataSourceBase parentDataSource =  .ParentDataSource;
                    parentDataSource.First();
                    while (parentDataSource.HasMoreRows)
                    {
                        this.NwwhtroLWv( );
                        parentDataSource.Next();
                    }
                }
            }
            else
            {
                foreach (object obj2 in this.i6GhwpCPxo())
                {
                    this.wbnhDNo5hG.Add(obj2);
                }
            }
            if (NXBhxEi72r && (this.wbnhDNo5hG.Count > 0x2710))
            {
                Config.ReportSettings.s4q23deTZ5J(base.Report, Res.Get("Messages,PreparingData"));
            }
            if ((  != null) && ( .Trim() != ""))
            {
                for (int i = 0; i < this.wbnhDNo5hG.Count; i++)
                {
                    this.CurrentRowNo = i;
                    object obj3 = base.Report.Calc( );
                    if ((obj3 as bool) && !((bool) obj3))
                    {
                        this.wbnhDNo5hG.RemoveAt(i);
                        i--;
                    }
                }
            }
            if (this.OsIhWQlrj3().Count > 0)
            {
                this.NsChRoGTIg();
            }
            if ((  != null) && ( .Count > 0))
            {
                string[] strArray = new string[ .Count];
                bool[] flagArray = new bool[ .Count];
                int index = 0;
                while (true)
                {
                    if (index >=  .Count)
                    {
                        this.wbnhDNo5hG.Sort(new kodSkPdN0jWiYNxnM5c(base.Report, this, strArray, flagArray));
                        break;
                    }
                    strArray[index] =  [index].Expression;
                    flagArray[index] =  [index].Descending;
                    index++;
                }
            }
            NXBhxEi72r = false;
            this.First();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader)
        {
            this.Clear();
            base.Deserialize(reader);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EnsureInit()
        {
            if (this.i6GhwpCPxo().Count == 0)
            {
                this.Init();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ewphj7kvpk()
        {
            if (this.I9ahfEr57y != null)
            {
                this.i6GhwpCPxo().Clear();
                this.I9ahfEr57y(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void First()
        {
            this.CurrentRowNo = 0;
        }

        protected abstract object GetValue(Column column);
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual object GetValue(string alias)
        {
            Column column = this.Fh5h014doa[alias] as Column;
            if (column == null)
            {
                column = base.Columns.FindByAlias(alias);
                this.Fh5h014doa[alias] = column;
            }
            return this.GetValue(column);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ArrayList i6GhwpCPxo() => 
            this.jcfhF2WnE4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Init()
        {
            this.Init("");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Init(DataSourceBase parentData)
        {
            this.Init(parentData, "", null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Init(string filter)
        {
            this.Init(filter, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Init(string filter, SortCollection sort)
        {
            DataSourceBase parentData = null;
            this.Init(parentData, filter, sort);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Init(DataSourceBase parentData, string filter, SortCollection sort)
        {
            this.ONSh9IHlK3(parentData, filter, sort, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Init(Relation relation, string filter, SortCollection sort)
        {
            this.D5qhG2eBo4(relation, filter, sort, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            this.MGYh3Z3HJW();
        }

        public abstract void InitSchema();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void jDQhCflmVe()
        {
            this.LoadData(this.i6GhwpCPxo());
        }

        public abstract void LoadData(ArrayList rows);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void MGYh3Z3HJW()
        {
            this.Fh5h014doa.Clear();
            this.T2dhPZUcco.Clear();
            this.i6GhwpCPxo().Clear();
            this.Rows.Clear();
            this.urPhahRxQZ.Clear();
            this.v9GhHmCwMn = null;
            NXBhxEi72r = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Next()
        {
            this.CurrentRowNo++;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void NgUhU3vf90(Relation  )
        {
            object obj2;
            this.InitSchema();
            this.jDQhCflmVe();
            int length =  .ChildColumns.Length;
            object[] objArray = new object[length];
            int index = 0;
            while (true)
            {
                if (index < length)
                {
                    objArray[index] =  .ChildDataSource[ .ChildColumns[index]];
                    index++;
                    continue;
                }
                obj2 = null;
                if (objArray[0] == null)
                {
                    this.a32hEK55dL(null);
                    return;
                }
                if (length == 1)
                {
                    if (this.T2dhPZUcco.Count == 0)
                    {
                        foreach (object obj3 in this.i6GhwpCPxo())
                        {
                            this.a32hEK55dL(obj3);
                            this.T2dhPZUcco[this[ .ParentColumns[0]]] = obj3;
                        }
                    }
                    obj2 = this.T2dhPZUcco[objArray[0]];
                    if (obj2 != null)
                    {
                        this.a32hEK55dL(obj2);
                        return;
                    }
                }
                using (IEnumerator enumerator2 = this.i6GhwpCPxo().GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator2.MoveNext())
                        {
                            break;
                        }
                        object current = enumerator2.Current;
                        this.a32hEK55dL(current);
                        bool flag = true;
                        int num3 = 0;
                        while (true)
                        {
                            if (num3 < length)
                            {
                                if (this[ .ParentColumns[num3]].Equals(objArray[num3]))
                                {
                                    num3++;
                                    continue;
                                }
                                flag = false;
                            }
                            if (flag)
                            {
                                obj2 = current;
                            }
                            break;
                        }
                    }
                }
                break;
            }
            if (length == 1)
            {
                this.T2dhPZUcco[objArray[0]] = obj2;
            }
            this.a32hEK55dL(obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NsChRoGTIg()
        {
            for (int i = 0; i < this.wbnhDNo5hG.Count; i++)
            {
                this.CurrentRowNo = i;
                foreach (DictionaryEntry entry in this.OsIhWQlrj3())
                {
                    object columnValueNullable = base.Report.GetColumnValueNullable((string) entry.Key);
                    zCL6E7Wr1ehc59YPGvf gvf = entry.Value as zCL6E7Wr1ehc59YPGvf;
                    if (!gvf.RLsIdm3YsV2(columnValueNullable))
                    {
                        this.wbnhDNo5hG.RemoveAt(i);
                        i--;
                        break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NwwhtroLWv(Relation  )
        {
            object currentRow =  .ParentDataSource.CurrentRow;
            int length =  .ParentColumns.Length;
            object[] objArray = new object[length];
            Column[] columnArray = new Column[length];
            for (int i = 0; i < length; i++)
            {
                objArray[i] =  .ParentDataSource[ .ParentColumns[i]];
                columnArray[i] = base.Columns.FindByAlias( .ChildColumns[i]);
            }
            this.v9GhHmCwMn ??= new Hashtable();
            SortedList<leepQ7dZRAVXtLpWLew, ArrayList> list = this.v9GhHmCwMn[ ] as SortedList<leepQ7dZRAVXtLpWLew, ArrayList>;
            if (list == null)
            {
                list = new SortedList<leepQ7dZRAVXtLpWLew, ArrayList>();
                this.v9GhHmCwMn[ ] = list;
                foreach (object obj2 in this.i6GhwpCPxo())
                {
                    this.a32hEK55dL(obj2);
                    object[] objArray2 = new object[length];
                    int index = 0;
                    while (true)
                    {
                        if (index >= length)
                        {
                            leepQ7dZRAVXtLpWLew key = new leepQ7dZRAVXtLpWLew(objArray2);
                            ArrayList list2 = null;
                            int num4 = list.IndexOfKey(key);
                            if (num4 != -1)
                            {
                                list2 = list.Values[num4];
                            }
                            else
                            {
                                list2 = new ArrayList();
                                list.Add(key, list2);
                            }
                            list2.Add(obj2);
                            break;
                        }
                        objArray2[index] = this[columnArray[index]];
                        index++;
                    }
                }
            }
            int num5 = list.IndexOfKey(new leepQ7dZRAVXtLpWLew(objArray));
            if (num5 != -1)
            {
                foreach (object obj3 in list.Values[num5])
                {
                    this.wbnhDNo5hG.Add(obj3);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ONSh9IHlK3(DataSourceBase  , string  , SortCollection  , bool  )
        {
            Relation relation = (  != null) ? waqwZJPTj7IgHv4T2gk.pux2L2PGtBn(base.Report.Dictionary,  , this) : null;
            this.D5qhG2eBo4(relation,  ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Hashtable OsIhWQlrj3() => 
            this.urPhahRxQZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Prior()
        {
            this.CurrentRowNo--;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            if (base.Enabled)
            {
                writer.WriteBool("Enabled", base.Enabled);
            }
            if (this.ForceLoadData)
            {
                writer.WriteBool("ForceLoadData", this.ForceLoadData);
            }
        }

        [Browsable(false)]
        public int RowCount =>
            this.wbnhDNo5hG.Count;

        [Browsable(false)]
        public bool HasMoreRows =>
            this.CurrentRowNo < this.RowCount;

        [Browsable(false)]
        public object CurrentRow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.i6GhwpCPxo().Count == 0)
                {
                    this.Init();
                }
                return this.MoMhKyFaT7;
            }
        }

        [Browsable(false)]
        public int CurrentRowNo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HFehq6TTUx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.HFehq6TTUx = value;
                if ((value >= 0) && (value < this.wbnhDNo5hG.Count))
                {
                    this.MoMhKyFaT7 = this.wbnhDNo5hG[value];
                }
                else
                {
                    this.MoMhKyFaT7 = null;
                }
            }
        }

        [Browsable(false)]
        public object this[string columnAlias] =>
            this.GetValue(columnAlias);

        [Browsable(false)]
        public object this[Column column]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.i6GhwpCPxo().Count == 0)
                {
                    this.Init();
                }
                return (!column.Calculated ? this.GetValue(column) : column.Value);
            }
        }

        [DefaultValue(false)]
        public bool ForceLoadData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PwjhmWc1pO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PwjhmWc1pO = value;
        }

        [Browsable(false)]
        public Type DataType
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.DataType;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.DataType = value;
        }

        [Browsable(false)]
        public ColumnBindableControl BindableControl
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.BindableControl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.BindableControl = value;
        }

        [Browsable(false)]
        public string CustomBindableControl
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.CustomBindableControl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.CustomBindableControl = value;
        }

        [Browsable(false)]
        public ColumnFormat Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Format;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Format = value;
        }

        [Browsable(false)]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Expression;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Expression = value;
        }

        [Browsable(false)]
        public bool Calculated
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Calculated;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Calculated = value;
        }

        internal ArrayList Rows =>
            this.wbnhDNo5hG;

        private class kodSkPdN0jWiYNxnM5c : IComparer
        {
            private Report leihQk8V1N;
            private DataSourceBase FjAhd8Vf6U;
            private string[] MHsh67q0i4;
            private bool[] rQ5hBhOCiR;
            private Column[] mhFhyjsQe0;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public kodSkPdN0jWiYNxnM5c(Report  , DataSourceBase  , string[]  , bool[]  )
            {
                this.leihQk8V1N =  ;
                this.FjAhd8Vf6U =  ;
                this.MHsh67q0i4 =  ;
                this.rQ5hBhOCiR =  ;
                this.mhFhyjsQe0 = new Column[ .Length];
                for (int i = 0; i <  .Length; i++)
                {
                    string str =  [i];
                    if (str.StartsWith("[") && str.EndsWith("]"))
                    {
                        str = str.Substring(1, str.Length - 2);
                    }
                    Column column = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(this.leihQk8V1N.Dictionary, str);
                    DataSourceBase objB = waqwZJPTj7IgHv4T2gk.ctv2NQQHT7t(this.leihQk8V1N.Dictionary, str);
                    this.mhFhyjsQe0[i] = ((column == null) || !ReferenceEquals(column.Parent, objB)) ? null : column;
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public int Compare(object  , object  )
            {
                int num = 0;
                for (int i = 0; i < this.MHsh67q0i4.Length; i++)
                {
                    IComparable comparable;
                    IComparable comparable2;
                    if (this.mhFhyjsQe0[i] == null)
                    {
                        this.FjAhd8Vf6U.a32hEK55dL( );
                        comparable = this.leihQk8V1N.Calc(this.MHsh67q0i4[i]) as IComparable;
                        this.FjAhd8Vf6U.a32hEK55dL( );
                        comparable2 = this.leihQk8V1N.Calc(this.MHsh67q0i4[i]) as IComparable;
                    }
                    else
                    {
                        this.FjAhd8Vf6U.a32hEK55dL( );
                        comparable = this.mhFhyjsQe0[i].Value as IComparable;
                        this.FjAhd8Vf6U.a32hEK55dL( );
                        comparable2 = this.mhFhyjsQe0[i].Value as IComparable;
                    }
                    if (comparable != null)
                    {
                        num = comparable.CompareTo(comparable2);
                    }
                    else if (comparable2 != null)
                    {
                        num = -1;
                    }
                    if (this.rQ5hBhOCiR[i])
                    {
                        num = -num;
                    }
                    if (num != 0)
                    {
                        break;
                    }
                }
                return num;
            }
        }

        private class leepQ7dZRAVXtLpWLew : IComparable
        {
            private object[] o42hueiBKP;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public leepQ7dZRAVXtLpWLew(object[]  )
            {
                this.o42hueiBKP =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public int CompareTo(object  )
            {
                DataSourceBase.leepQ7dZRAVXtLpWLew lew =   as DataSourceBase.leepQ7dZRAVXtLpWLew;
                int num = 0;
                for (int i = 0; i < this.o42hueiBKP.Length; i++)
                {
                    IComparable comparable = lew.o42hueiBKP[i] as IComparable;
                    IComparable comparable2 = this.o42hueiBKP[i] as IComparable;
                    if (comparable != null)
                    {
                        num = comparable.CompareTo(comparable2);
                    }
                    else if (comparable2 != null)
                    {
                        num = -1;
                    }
                    if (num != 0)
                    {
                        break;
                    }
                }
                return num;
            }
        }
    }
}

