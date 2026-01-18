namespace FastReport.Format
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class FormatCollection : CollectionBase, IFRSerializable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(FormatBase value) => 
            (value != null) ? base.List.Add(value) : -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(FormatBase[] range)
        {
            foreach (FormatBase base2 in range)
            {
                this.Add(base2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(FormatCollection collection)
        {
            base.Clear();
            foreach (FormatBase base2 in collection)
            {
                this.Add(base2.Clone());
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(FormatBase value) => 
            base.List.Contains(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            base.Clear();
            while (reader.NextItem())
            {
                FormatBase base2 = reader.Read() as FormatBase;
                this.Add(base2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            FormatCollection formats = obj as FormatCollection;
            if ((formats == null) || (base.Count != formats.Count))
            {
                return false;
            }
            for (int i = 0; i < base.Count; i++)
            {
                if (!this[i].Equals(formats[i]))
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(FormatBase value) => 
            base.List.IndexOf(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, FormatBase value)
        {
            if (value != null)
            {
                base.List.Insert(index, value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Remove(FormatBase value)
        {
            if (this.Contains(value))
            {
                base.List.Remove(value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer)
        {
            writer.ItemName = "Formats";
            foreach (FormatBase base2 in this)
            {
                writer.Write(base2);
            }
        }

        public FormatBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as FormatBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

