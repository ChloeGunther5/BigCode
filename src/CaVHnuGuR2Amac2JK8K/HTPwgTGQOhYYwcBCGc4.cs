namespace CaVHnuGuR2Amac2JK8K
{
    using aNn3gBGZCPBLPyCWBKT;
    using FastReport.FastQueryBuilder;
    using jEIRibGwIrs9hkKwLK2;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using zHcr4NGXbW9JAw9GWby;

    internal class HTPwgTGQOhYYwcBCGc4
    {
        private sG37D7GNMDFEOWHBaXk ySjIzTY5PrW;
        private List<XTWjO8GrnwrfoY6Xr3j> dQvIzsUruH6 = new List<XTWjO8GrnwrfoY6Xr3j>();
        public string EGQIzttQDB5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HTPwgTGQOhYYwcBCGc4(sG37D7GNMDFEOWHBaXk  )
        {
            this.ySjIzTY5PrW =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string C4LIz4mldxi()
        {
            string str = string.Empty;
            foreach (Field field in this.ySjIzTY5PrW.llngZgSQsI2)
            {
                if (field.Order != null)
                {
                    string[] strArray = new string[] { str, field.cvuIzjeqaWG(this.EGQIzttQDB5), " ", field.Order, ", " };
                    str = string.Concat(strArray);
                }
            }
            return ((str.Length <= 0) ? string.Empty : ("ORDER BY " + str.Substring(0, str.Length - 2) + "\r\n"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string CekIz7f6RF6()
        {
            string str = string.Empty;
            foreach (Field field in this.ySjIzTY5PrW.kRYgZVEEwKg)
            {
                str = str + field.cvuIzjeqaWG(this.EGQIzttQDB5) + ", ";
            }
            return ((str.Length <= 0) ? string.Empty : ("GROUP BY " + str.Substring(0, str.Length - 2) + "\r\n"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string dT4IzNE7VcE()
        {
            if (this.ySjIzTY5PrW.fdqgZ2yKOwJ.Count == 0)
            {
                return string.Empty;
            }
            string str = "";
            List<XTWjO8GrnwrfoY6Xr3j> list = new List<XTWjO8GrnwrfoY6Xr3j>();
            foreach (XTWjO8GrnwrfoY6Xr3j xrj in this.ySjIzTY5PrW.fdqgZ2yKOwJ)
            {
                list.Add(xrj);
            }
            foreach (Link link in this.ySjIzTY5PrW.EJUgZIHkaNN)
            {
                if (link.OOWIzJD8rhH == ((vht1LHGoVM3Igg7cLKy.ghCdINGLxWtb7Ad6piU) 0))
                {
                    if (str != string.Empty)
                    {
                        str = str + ", ";
                    }
                    if (!list.Contains(link.MAQIzcKMq1a.JhbIzFLAgVW))
                    {
                        str = str + link.MAQIzcKMq1a.JhbIzFLAgVW.e2KIzKeJtLP(this.EGQIzttQDB5);
                        list.Remove(link.MAQIzcKMq1a.JhbIzFLAgVW);
                    }
                    continue;
                }
                if (str != string.Empty)
                {
                    str = "(" + str + ") " + this.S7qIzv8bFPN(link);
                }
                else
                {
                    str = str + link.hovIzr4ITw2.JhbIzFLAgVW.e2KIzKeJtLP(this.EGQIzttQDB5) + " ";
                    list.Remove(link.hovIzr4ITw2.JhbIzFLAgVW);
                    str = str + this.S7qIzv8bFPN(link);
                }
                list.Remove(link.MAQIzcKMq1a.JhbIzFLAgVW);
            }
            foreach (XTWjO8GrnwrfoY6Xr3j xrj2 in list)
            {
                if (str != string.Empty)
                {
                    str = str + ", ";
                }
                str = str + xrj2.e2KIzKeJtLP(this.EGQIzttQDB5);
            }
            return ("FROM " + str + "\r\n");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool ITDIzOE6bJ1(XTWjO8GrnwrfoY6Xr3j  , List<Link> zjiKE8GDmhA5Crxfipv)
        {
            bool flag;
            using (List<Link>.Enumerator enumerator = zjiKE8GDmhA5Crxfipv.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Link current = enumerator.Current;
                        if (!ReferenceEquals(current.hovIzr4ITw2.JhbIzFLAgVW,  ) && !ReferenceEquals(current.MAQIzcKMq1a.JhbIzFLAgVW,  ))
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string ljIIz1DB1vu()
        {
            if (this.ySjIzTY5PrW.llngZgSQsI2.Count == 0)
            {
                return string.Empty;
            }
            string str = "";
            foreach (Field field in this.ySjIzTY5PrW.llngZgSQsI2)
            {
                string str2;
                if (field.Func == null)
                {
                    str2 = field.cvuIzjeqaWG(this.EGQIzttQDB5);
                }
                else
                {
                    object[] objArray = new object[] { field.Func, '(', field.cvuIzjeqaWG(this.EGQIzttQDB5), ')' };
                    str2 = string.Concat(objArray);
                }
                str = str + str2;
                if (field.Alias.Length != 0)
                {
                    str = str + " AS " + field.Alias;
                }
                str = str + ", ";
            }
            return ("SELECT " + str.Remove(str.Length - 2) + "\r\n");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string qlfIzLilBSQ()
        {
            string str = string.Empty;
            foreach (Field field in this.ySjIzTY5PrW.llngZgSQsI2)
            {
                if (field.Filter != string.Empty)
                {
                    str = str + field.cvuIzjeqaWG(this.EGQIzttQDB5) + field.Filter + " AND ";
                }
            }
            if (this.ySjIzTY5PrW.EJUgZIHkaNN.Count != 0)
            {
                foreach (Link link in this.ySjIzTY5PrW.EJUgZIHkaNN)
                {
                    if (link.OOWIzJD8rhH == ((vht1LHGoVM3Igg7cLKy.ghCdINGLxWtb7Ad6piU) 0))
                    {
                        string[] strArray = new string[] { str, link.hovIzr4ITw2.cvuIzjeqaWG(this.EGQIzttQDB5), " ", vht1LHGoVM3Igg7cLKy.P78IzCZYv5O[1][(int) link.aQKIzzr1wKI], " ", link.MAQIzcKMq1a.cvuIzjeqaWG(this.EGQIzttQDB5), " AND " };
                        str = string.Concat(strArray);
                    }
                }
            }
            if (str == string.Empty)
            {
                return string.Empty;
            }
            str = str.Substring(0, str.Length - 5);
            return ("WHERE " + str + "\r\n");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string S7qIzv8bFPN(Link  )
        {
            string[] strArray = new string[] { vht1LHGoVM3Igg7cLKy.UrpIzRC6y1a[(int)  .OOWIzJD8rhH], " ",  .MAQIzcKMq1a.JhbIzFLAgVW.zEEIza30WeM(this.EGQIzttQDB5, !this.dQvIzsUruH6.Contains( .MAQIzcKMq1a.JhbIzFLAgVW)), " ON ",  .hovIzr4ITw2.Pb7IzE0uoCA(this.EGQIzttQDB5, !this.dQvIzsUruH6.Contains( .hovIzr4ITw2.JhbIzFLAgVW)), " ", vht1LHGoVM3Igg7cLKy.P78IzCZYv5O[1][(int)  .aQKIzzr1wKI], " ",  .MAQIzcKMq1a.Pb7IzE0uoCA(this.EGQIzttQDB5, !this.dQvIzsUruH6.Contains( .MAQIzcKMq1a.JhbIzFLAgVW)) };
            strArray[9] = " \r\n";
            string str = string.Concat(strArray);
            this.dQvIzsUruH6.Add( .MAQIzcKMq1a.JhbIzFLAgVW);
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string wkwIzSJwaCw()
        {
            this.dQvIzsUruH6.Clear();
            return ((("" + this.ljIIz1DB1vu()) + this.dT4IzNE7VcE() + this.qlfIzLilBSQ()) + this.CekIz7f6RF6() + this.C4LIz4mldxi());
        }
    }
}

