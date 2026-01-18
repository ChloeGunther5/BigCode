namespace FastReport.Utils
{
    using anPQT0xop0OG9bySV9K;
    using FastReport;
    using hXmUqcxuYThRcYx8nsC;
    using iIKuw8aQyPQUQw2v0tJ;
    using System;
    using System.Collections;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading;
    using U8N1IcHDaXBr0HWKs8x;

    public class FRWriter : IDisposable
    {
        private XmlDocument PYmicxC9eE;
        private XmlItem QysiJiGCqk;
        private XmlItem x3Wiz6D8uE;
        private XmlItem XXhSZqW9GY;
        private StringBuilder RAXS2jCdQR;
        private object rhdSIxX7JO;
        private bool L51Sg6h0OW;
        private RP0G8DaBTa41UJ0lTb8 E5BSVGe5fO;
        private FastReport.Utils.SerializeTo u0ESo3Rwp6;
        private Hashtable oHuSpwpoO6;
        private X3ylDpxD730YMMwZRkb KhXSYwNlrO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FRWriter()
        {
            this.PYmicxC9eE = new XmlDocument();
            this.QysiJiGCqk = this.PYmicxC9eE.Root;
            this.RAXS2jCdQR = new StringBuilder();
            this.L51Sg6h0OW = true;
            this.oHuSpwpoO6 = new Hashtable();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FRWriter(XmlItem root) : this()
        {
            this.QysiJiGCqk = root;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool AreEqual(object obj1, object obj2) => 
            (obj1 != obj2) ? (((obj1 != null) && (obj2 != null)) && (Converter.ToString(obj1) == Converter.ToString(obj2))) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.PYmicxC9eE.Dispose();
            foreach (object obj2 in this.oHuSpwpoO6.Values)
            {
                if (obj2 is IDisposable)
                {
                    (obj2 as IDisposable).Dispose();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RP0G8DaBTa41UJ0lTb8 e5JidhExBO() => 
            this.E5BSVGe5fO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void mN4iyRYGxc(X3ylDpxD730YMMwZRkb value)
        {
            X3ylDpxD730YMMwZRkb khXSYwNlrO = this.KhXSYwNlrO;
            while (true)
            {
                X3ylDpxD730YMMwZRkb comparand = khXSYwNlrO;
                X3ylDpxD730YMMwZRkb rkb3 = comparand + value;
                khXSYwNlrO = Interlocked.CompareExchange<X3ylDpxD730YMMwZRkb>(ref this.KhXSYwNlrO, rkb3, comparand);
                if (ReferenceEquals(khXSYwNlrO, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string NBXiQyqQAT(string  ) => 
            (this.u0ESo3Rwp6 == FastReport.Utils.SerializeTo.Preview) ? aQdpH0HutBfgPRVVmbd.gOZ2IVIuYlm( ) :  ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void rwdiuDMMqI(X3ylDpxD730YMMwZRkb value)
        {
            X3ylDpxD730YMMwZRkb khXSYwNlrO = this.KhXSYwNlrO;
            while (true)
            {
                X3ylDpxD730YMMwZRkb comparand = khXSYwNlrO;
                X3ylDpxD730YMMwZRkb rkb3 = comparand - value;
                khXSYwNlrO = Interlocked.CompareExchange<X3ylDpxD730YMMwZRkb>(ref this.KhXSYwNlrO, rkb3, comparand);
                if (ReferenceEquals(khXSYwNlrO, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(Stream stream)
        {
            this.PYmicxC9eE.AutoIndent = this.u0ESo3Rwp6 == FastReport.Utils.SerializeTo.Report;
            this.PYmicxC9eE.Save(stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void slni64enf7(RP0G8DaBTa41UJ0lTb8 value)
        {
            this.E5BSVGe5fO = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Write(IFRSerializable obj)
        {
            this.Write(obj, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Write(IFRSerializable obj, object diff)
        {
            if (obj != null)
            {
                XmlItem item = this.x3Wiz6D8uE;
                XmlItem item2 = this.XXhSZqW9GY;
                StringBuilder builder = this.RAXS2jCdQR;
                object obj2 = this.rhdSIxX7JO;
                try
                {
                    this.RAXS2jCdQR = new StringBuilder();
                    this.x3Wiz6D8uE = (this.x3Wiz6D8uE == null) ? this.QysiJiGCqk : this.x3Wiz6D8uE.Add();
                    this.XXhSZqW9GY = this.x3Wiz6D8uE;
                    this.rhdSIxX7JO = diff;
                    if ((obj is Base) && (this.SerializeTo == FastReport.Utils.SerializeTo.Preview))
                    {
                        this.rhdSIxX7JO = (obj as Base).OriginalComponent;
                        this.x3Wiz6D8uE.Name = (this.rhdSIxX7JO != null) ? (obj as Base).Alias : (obj as Base).ClassName;
                    }
                    if (this.KhXSYwNlrO != null)
                    {
                        SwSdeMxQd4NpSpKTn8L e = new SwSdeMxQd4NpSpKTn8L {
                            k4KixDlgh4 = obj
                        };
                        this.KhXSYwNlrO(this, e);
                        this.rhdSIxX7JO = e.QNwifXe6tO;
                    }
                    if (this.rhdSIxX7JO == null)
                    {
                        try
                        {
                            Type key = obj.GetType();
                            if (!this.oHuSpwpoO6.Contains(key))
                            {
                                this.oHuSpwpoO6[key] = Activator.CreateInstance(key);
                            }
                            this.rhdSIxX7JO = this.oHuSpwpoO6[key];
                        }
                        catch
                        {
                        }
                    }
                    obj.Serialize(this);
                }
                finally
                {
                    if (this.RAXS2jCdQR.Length > 0)
                    {
                        this.RAXS2jCdQR.Remove(this.RAXS2jCdQR.Length - 1, 1);
                    }
                    this.XXhSZqW9GY.Text = this.RAXS2jCdQR.ToString();
                    this.RAXS2jCdQR = builder;
                    this.x3Wiz6D8uE = item;
                    this.XXhSZqW9GY = item2;
                    this.rhdSIxX7JO = obj2;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WriteBool(string name, bool value)
        {
            this.RAXS2jCdQR.Append(this.NBXiQyqQAT(name));
            this.RAXS2jCdQR.Append("=\"");
            this.RAXS2jCdQR.Append(value ? "true" : "false");
            this.RAXS2jCdQR.Append("\" ");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WriteDouble(string name, double value)
        {
            this.RAXS2jCdQR.Append(this.NBXiQyqQAT(name));
            this.RAXS2jCdQR.Append("=\"");
            this.RAXS2jCdQR.Append(value.ToString(CultureInfo.InvariantCulture.NumberFormat));
            this.RAXS2jCdQR.Append("\" ");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WriteFloat(string name, float value)
        {
            this.RAXS2jCdQR.Append(this.NBXiQyqQAT(name));
            this.RAXS2jCdQR.Append("=\"");
            this.RAXS2jCdQR.Append(value.ToString(CultureInfo.InvariantCulture.NumberFormat));
            this.RAXS2jCdQR.Append("\" ");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WriteInt(string name, int value)
        {
            this.RAXS2jCdQR.Append(this.NBXiQyqQAT(name));
            this.RAXS2jCdQR.Append("=\"");
            this.RAXS2jCdQR.Append(value.ToString());
            this.RAXS2jCdQR.Append("\" ");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WritePropertyValue(string name, string value)
        {
            XmlItem item = this.x3Wiz6D8uE.Add();
            item.Name = name;
            item.Value = Converter.ToXml(value, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WriteRef(string name, Base value)
        {
            this.RAXS2jCdQR.Append(this.NBXiQyqQAT(name));
            this.RAXS2jCdQR.Append("=\"");
            this.RAXS2jCdQR.Append((value != null) ? value.Name : "null");
            this.RAXS2jCdQR.Append("\" ");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WriteStr(string name, string value)
        {
            this.RAXS2jCdQR.Append(this.NBXiQyqQAT(name));
            this.RAXS2jCdQR.Append("=\"");
            this.RAXS2jCdQR.Append(Converter.ToXml(value));
            this.RAXS2jCdQR.Append("\" ");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void WriteValue(string name, object value)
        {
            this.RAXS2jCdQR.Append(this.NBXiQyqQAT(name));
            this.RAXS2jCdQR.Append("=\"");
            this.RAXS2jCdQR.Append((value != null) ? Converter.ToXml(value) : "null");
            this.RAXS2jCdQR.Append("\" ");
        }

        public string ItemName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.x3Wiz6D8uE.Name;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.x3Wiz6D8uE.Name = value;
        }

        public FastReport.Utils.SerializeTo SerializeTo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.u0ESo3Rwp6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.u0ESo3Rwp6 = value;
        }

        public object DiffObject =>
            this.rhdSIxX7JO;

        public bool SaveChildren
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.L51Sg6h0OW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.L51Sg6h0OW = value;
        }
    }
}

