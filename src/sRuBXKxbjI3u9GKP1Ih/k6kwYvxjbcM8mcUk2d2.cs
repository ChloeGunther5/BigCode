namespace sRuBXKxbjI3u9GKP1Ih
{
    using FastReport;
    using FastReport.Preview;
    using FastReport.Table;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class k6kwYvxjbcM8mcUk2d2
    {
        private SortedDictionary<string, riWVrQxlcpJODG9224I> wgXNXCqmrJ;
        private Hashtable OZMNMYb3dr;
        private PreparedPages jKPNijLj8H;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public k6kwYvxjbcM8mcUk2d2(PreparedPages  )
        {
            this.jKPNijLj8H =  ;
            this.wgXNXCqmrJ = new SortedDictionary<string, riWVrQxlcpJODG9224I>();
            this.OZMNMYb3dr = new Hashtable();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aDCNYXwEcq(string  , string  , Base  )
        {
            this.wgXNXCqmrJ.Add( , new riWVrQxlcpJODG9224I( ,  ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AguN5iO2ij(XmlItem  )
        {
             .Clear();
            foreach (KeyValuePair<string, riWVrQxlcpJODG9224I> pair in this.wgXNXCqmrJ)
            {
                XmlItem item =  .Add();
                item.Name = pair.Key;
                item.Text = "name=\"" + pair.Value.kX3N7umd3d() + "\"";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Base gPDNlDkJMa(string  )
        {
            riWVrQxlcpJODG9224I pjodgi;
            return (!this.wgXNXCqmrJ.TryGetValue( , out pjodgi) ? null : pjodgi.St5NSE8DI0( ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LZPNnRhsSh(XmlItem  )
        {
            this.o9cN8gHooh();
            for (int i = 0; i <  .Count; i++)
            {
                string prop =  [i].GetProp("name");
                char[] separator = new char[] { '.' };
                string[] strArray = prop.Split(separator);
                int num2 = int.Parse(strArray[0].Substring(4));
                Base base2 = null;
                base2 = (strArray.Length != 2) ? this.jKPNijLj8H.qjpI2elPExE().ORnN2RrKrl(num2) : this.jKPNijLj8H.qjpI2elPExE().ORnN2RrKrl(num2).FindObject(strArray[1]);
                string name =  [i].Name;
                this.aDCNYXwEcq(name, prop, base2);
                this.VttNoFLQBW(name);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void o9cN8gHooh()
        {
            this.wgXNXCqmrJ.Clear();
            this.OZMNMYb3dr.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Base ouENkCA4g3(string  )
        {
            riWVrQxlcpJODG9224I pjodgi;
            return (!this.wgXNXCqmrJ.TryGetValue( , out pjodgi) ? null : pjodgi.YIPN1h8wW2());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string Sw7NAsIWjZ(string  , string  , Base  )
        {
            string str = this.x17NpaD8sU( );
            this.aDCNYXwEcq(str,  ,  );
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VttNoFLQBW(string  )
        {
            for (int i = 0; i <  .Length; i++)
            {
                if (( [i] >= '0') && ( [i] <= '9'))
                {
                    string key =  .Substring(0, i);
                    int num2 = int.Parse( .Substring(i));
                    if (this.OZMNMYb3dr.ContainsKey(key))
                    {
                        int num3 = (int) this.OZMNMYb3dr[key];
                        if (num2 < num3)
                        {
                            num2 = num3;
                        }
                    }
                    this.OZMNMYb3dr[key] = num2;
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string x17NpaD8sU(string  )
        {
            int num = 1;
            if (this.OZMNMYb3dr.ContainsKey( ))
            {
                num = ((int) this.OZMNMYb3dr[ ]) + 1;
            }
            this.OZMNMYb3dr[ ] = num;
            return (  + num.ToString());
        }

        private class riWVrQxlcpJODG9224I
        {
            private string druNvvh9k1;
            private Base jdVNNOK2FJ;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public riWVrQxlcpJODG9224I(string  , Base  )
            {
                this.druNvvh9k1 =  ;
                this.jdVNNOK2FJ =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public string kX3N7umd3d() => 
                this.druNvvh9k1;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public Base St5NSE8DI0(string  )
            {
                Base base2 = null;
                Type type = this.jdVNNOK2FJ.GetType();
                base2 = !(type == typeof(TextObject)) ? (!(type == typeof(TableCell)) ? (!(type == typeof(DataBand)) ? (Activator.CreateInstance(type) as Base) : new DataBand()) : new TableCell()) : new TextObject();
                base2.Assign(this.jdVNNOK2FJ);
                base2.OriginalComponent = this.jdVNNOK2FJ;
                base2.Alias =  ;
                base2.SetName(this.jdVNNOK2FJ.Name);
                if (base2 is ReportComponentBase)
                {
                    (base2 as ReportComponentBase).AssignPreviewEvents(this.jdVNNOK2FJ);
                }
                return base2;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public Base YIPN1h8wW2() => 
                this.jdVNNOK2FJ;
        }
    }
}

