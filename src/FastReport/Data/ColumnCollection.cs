namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ColumnCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ColumnCollection(Base owner) : base(owner)
        {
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
            for (int i = 1; this.FindByName(name) != null; i++)
            {
                name = str + i.ToString();
            }
            return name;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Column FindByAlias(string alias)
        {
            Column column2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Column current = (Column) enumerator.Current;
                        if (string.Compare(current.Alias, alias, true) != 0)
                        {
                            continue;
                        }
                        column2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return column2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Column FindByName(string name)
        {
            Column column2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Column current = (Column) enumerator.Current;
                        if (string.Compare(current.Name, name, true) != 0)
                        {
                            continue;
                        }
                        column2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return column2;
        }

        public Column this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as Column;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

