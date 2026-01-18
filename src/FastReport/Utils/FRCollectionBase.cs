namespace FastReport.Utils
{
    using FastReport;
    using System;
    using System.Collections;
    using System.Runtime.CompilerServices;

    public class FRCollectionBase : CollectionBase
    {
        private Base Vfxlt9Dv6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FRCollectionBase() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FRCollectionBase(Base owner)
        {
            this.Vfxlt9Dv6 = owner;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(Base value) => 
            (value != null) ? base.List.Add(value) : -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(Base[] range)
        {
            foreach (Base base2 in range)
            {
                this.Add(base2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(ObjectCollection range)
        {
            foreach (Base base2 in range)
            {
                this.Add(base2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(Base value) => 
            base.List.Contains(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CopyTo(FRCollectionBase list)
        {
            list.Clear();
            for (int i = 0; i < base.Count; i++)
            {
                list.Add(base.List[i] as Base);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Equals(FRCollectionBase list)
        {
            bool flag = base.Count == list.Count;
            if (flag)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (base.List[i] != list.List[i])
                    {
                        flag = false;
                        break;
                    }
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(Base value) => 
            base.List.IndexOf(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, Base value)
        {
            if (value != null)
            {
                base.List.Insert(index, value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnClear()
        {
            if (this.Vfxlt9Dv6 != null)
            {
                while (base.Count > 0)
                {
                    (base.List[0] as Base).Dispose();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnInsert(int index, object value)
        {
            if (this.Owner != null)
            {
                Base base2 = value as Base;
                base2.Parent = null;
                base2.SetParent(this.Owner);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnRemove(int index, object value)
        {
            if (this.Owner != null)
            {
                (value as Base).SetParent(null);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Remove(Base value)
        {
            if (this.Contains(value))
            {
                base.List.Remove(value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object[] ToArray() => 
            base.InnerList.ToArray();

        public Base Owner =>
            this.Vfxlt9Dv6;
    }
}

