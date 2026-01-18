namespace FastReport.Utils
{
    using FastReport;
    using iIKuw8aQyPQUQw2v0tJ;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using U8N1IcHDaXBr0HWKs8x;

    public class FRReader : IDisposable
    {
        private XmlDocument nfYSi5uAa4;
        private XmlItem lj8SSA9WFK;
        private XmlItem cppS7SZx5I;
        private XmlItem xjPS4J7TDo;
        private List<A9lEYVxLDY08hPsPijj> KoGS108cBb;
        private string WpaSOguZua;
        private List<OL77r6xwdSvApA2J64m> a5nSvYNrVK;
        private Report NoHSN7DPBA;
        private RP0G8DaBTa41UJ0lTb8 urqSLTkMao;
        private bool O74STkDit7;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FRReader(Report report)
        {
            this.nfYSi5uAa4 = new XmlDocument();
            this.lj8SSA9WFK = this.nfYSi5uAa4.Root;
            this.a5nSvYNrVK = new List<OL77r6xwdSvApA2J64m>();
            this.WpaSOguZua = "";
            this.NoHSN7DPBA = report;
            this.O74STkDit7 = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FRReader(Report report, XmlItem root) : this(report)
        {
            this.lj8SSA9WFK = root;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.wbWS5m8eDq();
            this.nfYSi5uAa4.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RP0G8DaBTa41UJ0lTb8 Ha1Sn4OdSq() => 
            this.urqSLTkMao;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool HasProperty(string name) => 
            this.REFS8fRwf4(name) != -1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string JwhSkNDxc1(string  )
        {
            int num = this.REFS8fRwf4( );
            return ((num == -1) ? "" : this.KoGS108cBb[num].RU2SjuA3nX);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string KqpSl4hy4H(string  ) => 
            aQdpH0HutBfgPRVVmbd.V872IgkT0MJ( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream)
        {
            this.nfYSi5uAa4.Load(stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool NextItem()
        {
            if (ReferenceEquals(this.cppS7SZx5I, this.xjPS4J7TDo))
            {
                if (this.xjPS4J7TDo.Count <= 0)
                {
                    return false;
                }
                this.cppS7SZx5I = this.xjPS4J7TDo[0];
                return true;
            }
            int index = this.xjPS4J7TDo.IndexOf(this.cppS7SZx5I);
            if (index >= (this.xjPS4J7TDo.Count - 1))
            {
                return false;
            }
            this.cppS7SZx5I = this.xjPS4J7TDo[index + 1];
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void r8wSA6yo1G()
        {
            this.KoGS108cBb = new List<A9lEYVxLDY08hPsPijj>();
            if (this.xjPS4J7TDo != null)
            {
                string text = this.xjPS4J7TDo.Text;
                int length = text.Length;
                int num2 = 0;
                while (num2 < length)
                {
                    while (true)
                    {
                        if ((num2 >= length) || (text[num2] != ' '))
                        {
                            int startIndex = num2;
                            while (true)
                            {
                                if ((num2 >= length) || (text[num2] == '='))
                                {
                                    if (num2 < length)
                                    {
                                        string str2 = text.Substring(startIndex, num2 - startIndex);
                                        if (str2 == "")
                                        {
                                            return;
                                        }
                                        while (true)
                                        {
                                            if ((num2 >= length) || (text[num2] == '"'))
                                            {
                                                startIndex = num2 + 1;
                                                num2++;
                                                while (true)
                                                {
                                                    if ((num2 >= length) || (text[num2] == '"'))
                                                    {
                                                        this.KoGS108cBb.Add(new A9lEYVxLDY08hPsPijj(str2, text.Substring(startIndex, num2 - startIndex)));
                                                        num2++;
                                                        break;
                                                    }
                                                    num2++;
                                                }
                                                break;
                                            }
                                            num2++;
                                        }
                                    }
                                    break;
                                }
                                num2++;
                            }
                            break;
                        }
                        num2++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public IFRSerializable Read()
        {
            XmlItem item = this.cppS7SZx5I;
            XmlItem item2 = this.xjPS4J7TDo;
            List<A9lEYVxLDY08hPsPijj> list = this.KoGS108cBb;
            IFRSerializable serializable = null;
            try
            {
                this.cppS7SZx5I ??= this.lj8SSA9WFK;
                this.xjPS4J7TDo = this.cppS7SZx5I;
                this.r8wSA6yo1G();
                if ((this.NoHSN7DPBA != null) && this.NoHSN7DPBA.IsAncestor)
                {
                    serializable = this.NoHSN7DPBA.FindObject(this.ReadStr("Name"));
                }
                if ((serializable == null) && (this.cppS7SZx5I.Name != "inherited"))
                {
                    Type type = RegisteredObjects.kiKIAXOoZfS(this.cppS7SZx5I.Name);
                    if (type != null)
                    {
                        serializable = Activator.CreateInstance(type) as IFRSerializable;
                        if (serializable is Report)
                        {
                            this.NoHSN7DPBA = serializable as Report;
                        }
                    }
                    else
                    {
                        if (Config.WebMode)
                        {
                            throw new ClassException(this.cppS7SZx5I.Name);
                        }
                        MessageBox.Show(Res.Get("Messages,CantFindObject") + " " + this.cppS7SZx5I.Name);
                    }
                }
                if (serializable != null)
                {
                    serializable.Deserialize(this);
                }
            }
            finally
            {
                this.cppS7SZx5I = item;
                this.xjPS4J7TDo = item2;
                this.KoGS108cBb = list;
            }
            return serializable;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Read(IFRSerializable obj)
        {
            XmlItem item = this.cppS7SZx5I;
            XmlItem item2 = this.xjPS4J7TDo;
            List<A9lEYVxLDY08hPsPijj> list = this.KoGS108cBb;
            try
            {
                this.cppS7SZx5I ??= this.lj8SSA9WFK;
                this.xjPS4J7TDo = this.cppS7SZx5I;
                this.r8wSA6yo1G();
                obj.Deserialize(this);
            }
            finally
            {
                this.cppS7SZx5I = item;
                this.xjPS4J7TDo = item2;
                this.KoGS108cBb = list;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool ReadBool(string name) => 
            this.JwhSkNDxc1(name) == "1";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public double ReadDouble(string name) => 
            (double) Converter.FromString(typeof(double), this.JwhSkNDxc1(name));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float ReadFloat(string name) => 
            (float) Converter.FromString(typeof(float), this.JwhSkNDxc1(name));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int ReadInt(string name) => 
            int.Parse(this.JwhSkNDxc1(name));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ReadProperties(object obj)
        {
            if ((obj is TextObject) && ((this.KoGS108cBb.Count == 1) && (this.KoGS108cBb[0].aBPSClulX6 == "x")))
            {
                (obj as TextObject).Text = Converter.FromXml(this.KoGS108cBb[0].RU2SjuA3nX);
            }
            else
            {
                int num = 0;
                while (num < this.KoGS108cBb.Count)
                {
                    string str = this.KoGS108cBb[num].aBPSClulX6;
                    string s = this.KoGS108cBb[num].RU2SjuA3nX;
                    object obj2 = obj;
                    int length = str.Length;
                    int startIndex = 0;
                    int num4 = 0;
                    while (true)
                    {
                        if ((num4 >= length) || (str[num4] == '.'))
                        {
                            if (num4 < length)
                            {
                                while (true)
                                {
                                    if (num4 < length)
                                    {
                                        PropertyInfo property = obj2.GetType().GetProperty(str.Substring(startIndex, num4 - startIndex));
                                        if (property != null)
                                        {
                                            obj2 = property.GetValue(obj2, null);
                                            startIndex = num4 + 1;
                                            num4++;
                                            while ((num4 < length) && (str[num4] != '.'))
                                            {
                                                num4++;
                                            }
                                            continue;
                                        }
                                    }
                                    str = str.Substring(startIndex);
                                    break;
                                }
                            }
                            try
                            {
                                str = this.KqpSl4hy4H(str);
                                PropertyInfo property = obj2.GetType().GetProperty(str);
                                if (property != null)
                                {
                                    if (s == "null")
                                    {
                                        property.SetValue(obj2, null, null);
                                    }
                                    else if (property.PropertyType == typeof(string))
                                    {
                                        property.SetValue(obj2, Converter.FromXml(s), null);
                                    }
                                    else if (property.PropertyType.IsClass && property.PropertyType.IsSubclassOf(typeof(Base)))
                                    {
                                        this.a5nSvYNrVK.Add(new OL77r6xwdSvApA2J64m(obj2 as Base, str, Converter.FromXml(s)));
                                    }
                                    else
                                    {
                                        property.SetValue(obj2, Converter.FromString(property.PropertyType, Converter.FromXml(s)), null);
                                    }
                                }
                            }
                            catch (Exception exception)
                            {
                                this.WpaSOguZua = this.WpaSOguZua + exception.Message + "\r\n";
                            }
                            num++;
                            break;
                        }
                        num4++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ReadPropertyValue() => 
            Converter.FromXml(this.cppS7SZx5I.Value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ReadStr(string name) => 
            Converter.FromXml(this.JwhSkNDxc1(name));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object ReadValue(string name, Type typ)
        {
            string s = this.JwhSkNDxc1(name);
            return ((s != "null") ? Converter.FromString(typ, Converter.FromXml(s)) : null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int REFS8fRwf4(string  )
        {
            int num = -1;
            int num2 = 0;
            while (true)
            {
                if (num2 < this.KoGS108cBb.Count)
                {
                    if (string.Compare(this.KoGS108cBb[num2].aBPSClulX6,  , true) != 0)
                    {
                        num2++;
                        continue;
                    }
                    num = num2;
                }
                return num;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void st9SXc9m05(RP0G8DaBTa41UJ0lTb8 value)
        {
            this.urqSLTkMao = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wbWS5m8eDq()
        {
            if (this.NoHSN7DPBA != null)
            {
                foreach (OL77r6xwdSvApA2J64m pajm in this.a5nSvYNrVK)
                {
                    PropertyInfo property = pajm.IJ9SsV4if5.GetType().GetProperty(pajm.svRSt0JUjg);
                    if (property != null)
                    {
                        property.SetValue(pajm.IJ9SsV4if5, this.NoHSN7DPBA.FindObject(pajm.kQiSRyqGRq), null);
                    }
                }
                this.a5nSvYNrVK.Clear();
            }
        }

        public string Errors =>
            this.WpaSOguZua;

        public string ItemName =>
            this.cppS7SZx5I.Name;

        public bool ReadChildren
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.O74STkDit7;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.O74STkDit7 = value;
        }

        private class A9lEYVxLDY08hPsPijj
        {
            public string aBPSClulX6;
            public string RU2SjuA3nX;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public A9lEYVxLDY08hPsPijj(string  , string  )
            {
                this.aBPSClulX6 =  ;
                this.RU2SjuA3nX =  ;
            }
        }

        private class OL77r6xwdSvApA2J64m
        {
            public Base IJ9SsV4if5;
            public string svRSt0JUjg;
            public string kQiSRyqGRq;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public OL77r6xwdSvApA2J64m(Base  , string  , string  )
            {
                this.IJ9SsV4if5 =  ;
                this.svRSt0JUjg =  ;
                this.kQiSRyqGRq =  ;
            }
        }
    }
}

