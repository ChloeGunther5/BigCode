namespace vkSAXfPejUUT1waclxh
{
    using aNn3gBGZCPBLPyCWBKT;
    using CaVHnuGuR2Amac2JK8K;
    using CKM4QjaEgevI8H0plMT;
    using Dn6Mdt6fkGlal8GFf0V;
    using FastReport.Data;
    using FastReport.FastQueryBuilder;
    using iJ6ypYajHiE4uqbuJeE;
    using jEIRibGwIrs9hkKwLK2;
    using o6Uw4oaNAesuUKElNjo;
    using sY6GSyallrZJHVQrbRm;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using TN3ctr3mcnV0YvVAEF;
    using v7rn0uaIZlJUsj82fhO;
    using VBYFE5xCqCvCQE06HOF;
    using zH4GEya58nqpZV3qh0I;
    using zHcr4NGXbW9JAw9GWby;

    internal class HZHVYvPvocS4ktRp0Iw
    {
        private sd4ZQOxc2AC3c9Qm5BR rW92LDujxjx;
        private ainl2J6JpXqsvRTEdS0 dsb2LqBj6Ww;
        private List<XTWjO8GrnwrfoY6Xr3j> aFA2LKVMIqb = new List<XTWjO8GrnwrfoY6Xr3j>();
        private DialogResult a3n2LaALQqr;
        public sG37D7GNMDFEOWHBaXk lg52LmLfKL0 = new sG37D7GNMDFEOWHBaXk();
        private bool h802L0PTHeo = true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HZHVYvPvocS4ktRp0Iw(sd4ZQOxc2AC3c9Qm5BR  , ainl2J6JpXqsvRTEdS0  )
        {
            this.dsb2LqBj6Ww =  ;
            this.rW92LDujxjx =  ;
            this.rW92LDujxjx.OnOk += new EventHandler(this.mje2LTyxy9r);
            this.rW92LDujxjx.OnCancel += new EventHandler(this.UiP2Lss6q3k);
            this.rW92LDujxjx.OnGetTableList += new EventHandler(this.oJQ2Lt0rTgh);
            this.rW92LDujxjx.OnAddTable += new WxOSOYaZNyUFcKHEKS7(this.P4H2LR9png6);
            this.rW92LDujxjx.OnGenerateSQL += new EventHandler(this.HBS2LWJeBOg);
            this.rW92LDujxjx.OnRunSQL += new EventHandler(this.Af52LeMcuaZ);
            this.rW92LDujxjx.Fields = this.lg52LmLfKL0.llngZgSQsI2;
            this.rW92LDujxjx.Groups = this.lg52LmLfKL0.kRYgZVEEwKg;
            this.rW92LDujxjx.Links = this.lg52LmLfKL0.EJUgZIHkaNN;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aDn2L3tSEHm(object  , vrpxHbabZWOXJkqJIE3  )
        {
            if ( .qkCIgCYm1tL)
            {
                this.lg52LmLfKL0.llngZgSQsI2.Add( .kTFIgRiChdX);
                this.rW92LDujxjx.Fields = this.lg52LmLfKL0.llngZgSQsI2;
            }
            else
            {
                this.lg52LmLfKL0.llngZgSQsI2.Remove( .kTFIgRiChdX);
                this.rW92LDujxjx.Fields = this.lg52LmLfKL0.llngZgSQsI2;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Af52LeMcuaZ(object  , EventArgs  )
        {
            HTPwgTGQOhYYwcBCGc4 gc = new HTPwgTGQOhYYwcBCGc4(this.lg52LmLfKL0) {
                EGQIzttQDB5 = this.dsb2LqBj6Ww.XTr25wk0seE()
            };
            string selectCommand = (this.rW92LDujxjx.SQLText != string.Empty) ? this.rW92LDujxjx.SQLText : gc.wkwIzSJwaCw();
            DataTable dataTable = new DataTable();
            DataConnectionBase base2 = this.dsb2LqBj6Ww.TXR25DOGItT;
            DbConnection connection = base2.GetConnection();
            try
            {
                base2.OpenConnection(connection);
                using (DbDataAdapter adapter = base2.GetAdapter(selectCommand, connection, new CommandParameterCollection(null)))
                {
                    dataTable.Clear();
                    adapter.Fill(dataTable);
                }
            }
            finally
            {
                base2.DisposeConnection(connection);
            }
            this.rW92LDujxjx.DataSource = dataTable;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string cJh2Ljh9LUh(XTWjO8GrnwrfoY6Xr3j  )
        {
            string str =  .Name[0].ToString().ToUpper();
            if ((str[0] < 'A') || (str[0] > 'Z'))
            {
                str = "A";
            }
            for (int i = 1; this.zF32LC3VwfQ(str); i++)
            {
                str =  .Name[0] + i.ToString();
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string h2L2Lbxe4iH()
        {
            this.HBS2LWJeBOg(null, null);
            return this.rW92LDujxjx.SQLText;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DialogResult haB2LLjAaAd()
        {
            this.rW92LDujxjx.DesignQuery();
            return this.a3n2LaALQqr;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HBS2LWJeBOg(object  , EventArgs  )
        {
            this.rW92LDujxjx.SQLText = new HTPwgTGQOhYYwcBCGc4(this.lg52LmLfKL0) { EGQIzttQDB5 = this.dsb2LqBj6Ww.XTr25wk0seE() }.wkwIzSJwaCw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool IlC2Lwv6LsZ() => 
            this.h802L0PTHeo;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mje2LTyxy9r(object  , EventArgs  )
        {
            this.a3n2LaALQqr = DialogResult.OK;
            this.rW92LDujxjx.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool NWE2LGf0q4O(List<Link> yRnJEPPQy6bGgRf7idO, XTWjO8GrnwrfoY6Xr3j  )
        {
            bool flag;
            using (List<Link>.Enumerator enumerator = yRnJEPPQy6bGgRf7idO.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Link current = enumerator.Current;
                        if (!ReferenceEquals(current.hovIzr4ITw2.JhbIzFLAgVW,  ))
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
        private void oJQ2Lt0rTgh(object  , EventArgs  )
        {
            List<XTWjO8GrnwrfoY6Xr3j> list = this.dsb2LqBj6Ww.dh725h8i80x();
            this.rW92LDujxjx.DoFillTableList(list);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void P4H2LR9png6(object  , Y7EQtXaX5N1dcAHeOFT  )
        {
            XTWjO8GrnwrfoY6Xr3j xrj = (XTWjO8GrnwrfoY6Xr3j)  .asmIgL5E27m.Clone();
            xrj.Alias = this.cJh2Ljh9LUh(xrj);
            WOokqCIeD8pLYsMyuq myuq = this.rW92LDujxjx.DoAddTable(xrj,  .zvYIgT0iouw);
            myuq.OnAddLink += new yuKfmRa3C2jHhtLHpdK(this.yj82LUMm4MN);
            myuq.OnSelectField += new LcSO6damWFOAioYErH6(this.aDn2L3tSEHm);
            myuq.OnDeleteTable += new WxOSOYaZNyUFcKHEKS7(this.U8p2LE1wcm3);
            this.lg52LmLfKL0.fdqgZ2yKOwJ.Add(xrj);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void U8p2LE1wcm3(object  , Y7EQtXaX5N1dcAHeOFT  )
        {
            for (int i = this.lg52LmLfKL0.llngZgSQsI2.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(this.lg52LmLfKL0.llngZgSQsI2[i].JhbIzFLAgVW,  .asmIgL5E27m))
                {
                    this.lg52LmLfKL0.llngZgSQsI2.RemoveAt(i);
                }
            }
            this.lg52LmLfKL0.RhqgZZTt7Qs( .asmIgL5E27m);
            this.rW92LDujxjx.Fields = this.lg52LmLfKL0.llngZgSQsI2;
            this.rW92LDujxjx.DoRefreshLinks();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UiP2Lss6q3k(object  , EventArgs  )
        {
            this.a3n2LaALQqr = DialogResult.Cancel;
            this.rW92LDujxjx.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool xGv2L9UqvAY(List<Link> m9AGjEPBeL56uAoVk5h, Link  )
        {
            bool flag;
            using (List<Link>.Enumerator enumerator = m9AGjEPBeL56uAoVk5h.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Link current = enumerator.Current;
                        if (!ReferenceEquals(current.hovIzr4ITw2,  .hovIzr4ITw2) || !ReferenceEquals(current.MAQIzcKMq1a,  .MAQIzcKMq1a))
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
        public void XZN2LhU42T8(bool  )
        {
            this.h802L0PTHeo =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yj82LUMm4MN(object  , ynQY59aKxobgUGlPUUb  )
        {
            Link link = !this.NWE2LGf0q4O(this.lg52LmLfKL0.EJUgZIHkaNN,  .zWwIgtdsGDR.JhbIzFLAgVW) ? new Link( .rQQIgsKfxRL,  .zWwIgtdsGDR) : new Link( .zWwIgtdsGDR,  .rQQIgsKfxRL);
            if (!this.xGv2L9UqvAY(this.lg52LmLfKL0.EJUgZIHkaNN, link))
            {
                link.OOWIzJD8rhH = !this.IlC2Lwv6LsZ() ? ((vht1LHGoVM3Igg7cLKy.ghCdINGLxWtb7Ad6piU) 0) : ((vht1LHGoVM3Igg7cLKy.ghCdINGLxWtb7Ad6piU) 1);
                link.aQKIzzr1wKI = (vht1LHGoVM3Igg7cLKy.GeZYT8G93Lsiil45gvP) 0;
                this.lg52LmLfKL0.EJUgZIHkaNN.Add(link);
                this.rW92LDujxjx.DoRefreshLinks();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool zF32LC3VwfQ(string  )
        {
            bool flag;
            using (List<XTWjO8GrnwrfoY6Xr3j>.Enumerator enumerator = this.lg52LmLfKL0.fdqgZ2yKOwJ.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        XTWjO8GrnwrfoY6Xr3j current = enumerator.Current;
                        if (current.Alias !=  )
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
    }
}

