namespace FastReport.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class XmlItem : IDisposable
    {
        private List<XmlItem> aqUIfv7Goqh;
        private XmlItem iAoIfNrjHS1;
        private string eUJIfL3tQxI = "";
        private string PSgIfTQntrB = "";
        private string IOXIfseeYpK = "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlItem Add()
        {
            XmlItem item = new XmlItem();
            this.AddItem(item);
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddItem(XmlItem item)
        {
            item.Parent = this;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            if (this.aqUIfv7Goqh != null)
            {
                this.Items.Clear();
                this.aqUIfv7Goqh = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.Clear();
            this.Parent = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Find(string name)
        {
            for (int i = 0; i < this.Count; i++)
            {
                if (string.Compare(this.Items[i].Name, name, true) == 0)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlItem FindItem(string name)
        {
            XmlItem item = null;
            int num = this.Find(name);
            if (num != -1)
            {
                item = this.Items[num];
            }
            else
            {
                item = this.Add();
                item.Name = name;
            }
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetProp(string index) => 
            this.LrIIfO826tt(index, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(XmlItem item) => 
            this.Items.IndexOf(item);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void InsertItem(int index, XmlItem item)
        {
            this.AddItem(item);
            this.Items.RemoveAt(this.Count - 1);
            this.Items.Insert(index, item);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string LrIIfO826tt(string  , bool  )
        {
            string s = "";
            int index = this.PSgIfTQntrB.IndexOf(  + "=\"", StringComparison.OrdinalIgnoreCase);
            if ((index == -1) || ((index != 0) && (this.PSgIfTQntrB[index - 1] != ' ')))
            {
                s = "";
            }
            else
            {
                int startIndex = (index +  .Length) + 2;
                s = this.PSgIfTQntrB.Substring(startIndex, this.PSgIfTQntrB.IndexOf("\"", startIndex) - startIndex);
                if ( )
                {
                    s = Converter.FromXml(s);
                }
            }
            return s;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetProp(string index, string value)
        {
            string str = index + "=\"" + Converter.ToXml(value) + "\"";
            int startIndex = this.PSgIfTQntrB.ToUpper().IndexOf(index.ToUpper() + "=\"");
            if ((startIndex == -1) || ((startIndex != 0) && (this.PSgIfTQntrB[startIndex - 1] != ' ')))
            {
                startIndex = this.PSgIfTQntrB.Length + 1;
                str = " " + str;
            }
            else
            {
                int num2 = (startIndex + index.Length) + 2;
                while (true)
                {
                    if ((num2 > this.PSgIfTQntrB.Length) || (this.PSgIfTQntrB[num2] == '"'))
                    {
                        this.PSgIfTQntrB = this.PSgIfTQntrB.Remove(startIndex, (num2 - startIndex) + 1);
                        break;
                    }
                    num2++;
                }
            }
            this.PSgIfTQntrB = (startIndex > this.PSgIfTQntrB.Length) ? (this.PSgIfTQntrB + str) : this.PSgIfTQntrB.Insert(startIndex, str);
        }

        public int Count =>
            (this.aqUIfv7Goqh == null) ? 0 : this.aqUIfv7Goqh.Count;

        public List<XmlItem> Items
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                this.aqUIfv7Goqh ??= new List<XmlItem>();
                return this.aqUIfv7Goqh;
            }
        }

        public XmlItem this[int index] =>
            this.Items[index];

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eUJIfL3tQxI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eUJIfL3tQxI = value;
        }

        public XmlItem Parent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iAoIfNrjHS1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(this.iAoIfNrjHS1, value))
                {
                    if (this.iAoIfNrjHS1 != null)
                    {
                        this.iAoIfNrjHS1.Items.Remove(this);
                    }
                    if (value != null)
                    {
                        value.Items.Add(this);
                    }
                }
                this.iAoIfNrjHS1 = value;
            }
        }

        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PSgIfTQntrB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PSgIfTQntrB = value;
        }

        public string Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IOXIfseeYpK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IOXIfseeYpK = value;
        }

        public XmlItem Root
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                XmlItem parent = this;
                while (parent.Parent != null)
                {
                    parent = parent.Parent;
                }
                return parent;
            }
        }
    }
}

