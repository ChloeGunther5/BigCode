namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class StyleSheet : CollectionBase, IFRSerializable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(StyleCollection value) => 
            base.List.Add(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(StyleCollection[] range)
        {
            foreach (StyleCollection styles in range)
            {
                this.Add(styles);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(StyleCollection value) => 
            this.IndexOf(value) != -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(string value) => 
            this.IndexOf(value) != -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            while (reader.NextItem())
            {
                StyleCollection styles = new StyleCollection();
                reader.Read(styles);
                this.Add(styles);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(StyleCollection value) => 
            base.List.IndexOf(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(string value)
        {
            for (int i = 0; i < base.Count; i++)
            {
                StyleCollection styles = this[i];
                if (string.Compare(styles.Name, value, true) == 0)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, StyleCollection value)
        {
            base.List.Insert(index, value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream)
        {
            base.Clear();
            using (FRReader reader = new FRReader(null))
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
        public void Remove(StyleCollection value)
        {
            int index = this.IndexOf(value);
            if (index != -1)
            {
                base.List.RemoveAt(index);
            }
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
        public void Serialize(FRWriter writer)
        {
            writer.ItemName = "StyleSheet";
            foreach (StyleCollection styles in this)
            {
                writer.Write(styles);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object[] ToArray()
        {
            List<string> list = new List<string>();
            foreach (StyleCollection styles in this)
            {
                list.Add(styles.Name);
            }
            return list.ToArray();
        }

        public StyleCollection this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as StyleCollection;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

