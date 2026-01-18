namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class DataSourceCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataSourceCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataSourceBase FindByAlias(string alias)
        {
            DataSourceBase base3;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        DataSourceBase current = (DataSourceBase) enumerator.Current;
                        if (current.Alias != alias)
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
        public DataSourceBase FindByName(string name)
        {
            DataSourceBase base3;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        DataSourceBase current = (DataSourceBase) enumerator.Current;
                        if (current.Name != name)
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

        public DataSourceBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as DataSourceBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

