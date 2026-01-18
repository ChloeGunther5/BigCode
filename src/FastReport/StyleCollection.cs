namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class StyleCollection : CollectionBase, IFRSerializable
    {
        private string XxSItt4ljhG = "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(Style value) => 
            base.List.Add(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(Style[] range)
        {
            foreach (Style style in range)
            {
                this.Add(style);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public StyleCollection Clone()
        {
            StyleCollection styles = new StyleCollection();
            foreach (Style style in this)
            {
                styles.Add(style.Clone());
            }
            return styles;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(Style value) => 
            this.IndexOf(value) != -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(string value) => 
            this.IndexOf(value) != -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            base.Clear();
            this.Name = "";
            reader.ReadProperties(this);
            while (reader.NextItem())
            {
                Style style = new Style();
                reader.Read(style);
                this.Add(style);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(Style value) => 
            base.List.IndexOf(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(string value)
        {
            for (int i = 0; i < base.Count; i++)
            {
                Style style = this[i];
                if (string.Compare(style.Name, value, true) == 0)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, Style value)
        {
            base.List.Insert(index, value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream)
        {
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
        public void Remove(Style value)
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
            writer.ItemName = "Styles";
            if (!string.IsNullOrEmpty(this.Name))
            {
                writer.WriteStr("Name", this.Name);
            }
            foreach (Style style in this)
            {
                writer.Write(style);
            }
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XxSItt4ljhG;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.XxSItt4ljhG = value;
        }

        public Style this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as Style;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

