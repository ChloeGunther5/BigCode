namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class RelationCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public RelationCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Relation FindByAlias(string alias)
        {
            Relation relation2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Relation current = (Relation) enumerator.Current;
                        if (current.Alias != alias)
                        {
                            continue;
                        }
                        relation2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return relation2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Relation FindByName(string name)
        {
            Relation relation2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Relation current = (Relation) enumerator.Current;
                        if (current.Name != name)
                        {
                            continue;
                        }
                        relation2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return relation2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Relation FindEqual(Relation rel)
        {
            Relation relation2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Relation current = (Relation) enumerator.Current;
                        if (!current.Equals(rel))
                        {
                            continue;
                        }
                        relation2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return relation2;
        }

        public Relation this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as Relation;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

