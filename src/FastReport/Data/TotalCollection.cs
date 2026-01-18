namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class TotalCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public TotalCollection(Base owner) : base(owner)
        {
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
        internal void EmyIEQaklIu()
        {
            foreach (Total total in this)
            {
                total.xvFUbwAmee();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Total FindByName(string name)
        {
            Total total2;
            using (IEnumerator enumerator = base.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Total current = (Total) enumerator.Current;
                        if (current.Name != name)
                        {
                            continue;
                        }
                        total2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return total2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal object kjfIEHZaSLU(string  ) => 
            this.FindByName( ).Value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void rvXIExSCMwu(BandBase  )
        {
            foreach (Total total in this)
            {
                if (ReferenceEquals(total.Evaluator,  ))
                {
                    total.vgrUW2GaHU();
                    continue;
                }
                if (ReferenceEquals(total.PrintOn,  ) && (total.ResetAfterPrint && (! .Repeated || total.ResetOnReprint)))
                {
                    total.A0gUetolGX();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void tAqIEd3tWOj()
        {
            foreach (Total total in this)
            {
                total.rS2UwfarKq();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void tLhIEfkF6HK()
        {
            foreach (Total total in this)
            {
                total.Clear();
            }
        }

        public Total this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as Total;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

