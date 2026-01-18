namespace FastReport.Utils
{
    using G5x16hdUvTsuQ17Nnc3;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(rXRNIgdMkBKpCkG2fuC))]
    public class FloatCollection : CollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(float value) => 
            base.List.Add(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(float[] range)
        {
            foreach (float num in range)
            {
                this.Add(num);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(FloatCollection source)
        {
            base.Clear();
            foreach (float num in source)
            {
                this.Add(num);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(float value) => 
            this.IndexOf(value) != -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(float value)
        {
            for (int i = 0; i < base.Count; i++)
            {
                if (Math.Abs((float) (this[i] - value)) < 0.01)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, float value)
        {
            base.List.Insert(index, value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Remove(float value)
        {
            int index = this.IndexOf(value);
            if (index != -1)
            {
                base.List.RemoveAt(index);
            }
        }

        public float this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) base.List[index];
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

