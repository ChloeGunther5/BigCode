namespace aIJ6d6GRTk7MG9ooFS0
{
    using FastReport;
    using FastReport.Engine;
    using FastReport.Preview;
    using FastReport.Utils;
    using fYbSSRWWU8i5kddnrfJ;
    using ml27g4WJoxAZ25PusbB;
    using System;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using VET6qUR1GxVepoEEOA3;

    internal class OmyPwnG2aqc6CHsjEFe : IDisposable
    {
        private XmlItem LcuIJlgkDoQ;
        private PreparedPages jiXIJkA5raf;
        private SizeF cluIJ8IhxlO;
        private long ShnIJ5U77bc;
        private bool tCNIJnQEoe6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public OmyPwnG2aqc6CHsjEFe(ReportPage  , PreparedPages  )
        {
            this.jiXIJkA5raf =  ;
            this.LcuIJlgkDoQ = new XmlItem();
            if (  != null)
            {
                using (FRWriter writer = new FRWriter(this.LcuIJlgkDoQ))
                {
                    writer.SerializeTo = SerializeTo.Preview;
                    writer.SaveChildren = false;
                    writer.Write( );
                }
                this.cluIJ8IhxlO = new SizeF( .PaperWidth * Units.Millimeters,  .PaperHeight * Units.Millimeters);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SizeF Ac5IJgYdUHB()
        {
            if (this.cluIJ8IhxlO.IsEmpty)
            {
                ReportPage page = this.HFJIcQviA2M(null, this.LcuIJlgkDoQ, false) as ReportPage;
                this.cluIJ8IhxlO = new SizeF(page.PaperWidth * Units.Millimeters, page.PaperHeight * Units.Millimeters);
            }
            return this.cluIJ8IhxlO;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float CRaIcJuifeF()
        {
            float num = 0f;
            for (int i = 0; i < this.LcuIJlgkDoQ.Count; i++)
            {
                XmlItem item = this.LcuIJlgkDoQ[i];
                BandBase base2 = this.jiXIJkA5raf.Dictionary.ouENkCA4g3(item.Name) as BandBase;
                if ((base2 != null) && (!(base2 is PageFooterBand) && !(base2 is OverlayBand)))
                {
                    string prop = item.GetProp("t");
                    float num3 = (prop != "") ? Converter.StringToFloat(prop) : base2.Top;
                    prop = item.GetProp("h");
                    float num4 = (prop != "") ? Converter.StringToFloat(prop) : base2.Height;
                    if ((num3 + num4) > num)
                    {
                        num = num3 + num4;
                    }
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.LcuIJlgkDoQ.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Base HFJIcQviA2M(Base  , XmlItem  , bool  )
        {
            string name =  .Name;
            Base base2 = this.jiXIJkA5raf.Dictionary.gPDNlDkJMa(name);
            if (base2 == null)
            {
                Type type = RegisteredObjects.kiKIAXOoZfS(name);
                if (type == null)
                {
                    return null;
                }
                base2 = Activator.CreateInstance(type) as Base;
            }
            base2.M4BMDHRdt(true);
            if (!string.IsNullOrEmpty( .Text))
            {
                using (FRReader reader = new FRReader(null,  ))
                {
                    reader.ReadChildren = false;
                    reader.st9SXc9m05(this.jiXIJkA5raf.tEII2qab4Ml());
                    lock (reader.Ha1Sn4OdSq())
                    {
                        reader.Read(base2);
                    }
                }
            }
            if ( )
            {
                for (int i = 0; i <  .Count; i++)
                {
                    this.HFJIcQviA2M(base2,  [i], true);
                }
            }
            base2.Parent =  ;
            return base2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool iZeIJZ1ESIn(string  )
        {
            for (int i = 0; i < this.LcuIJlgkDoQ.Count; i++)
            {
                XmlItem item = this.LcuIJlgkDoQ[i];
                BandBase base2 = this.jiXIJkA5raf.Dictionary.ouENkCA4g3(item.Name) as BandBase;
                if ((base2 != null) && (base2.Name ==  ))
                {
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool JZhIcfcYtN3(Base  , XmlItem  )
        {
            if (  == null)
            {
                return false;
            }
            ReportEngine objA = this.Report.Engine;
            bool flag = this.Report.IsRunning && !ReferenceEquals(objA, null);
            if ((  is ReportComponentBase) && (flag && !objA.T5dTRVIn10(  as ReportComponentBase)))
            {
                return false;
            }
              =  .Add();
            using (FRWriter writer = new FRWriter( ))
            {
                writer.SerializeTo = SerializeTo.Preview;
                writer.SaveChildren = false;
                writer.slni64enf7(this.jiXIJkA5raf.tEII2qab4Ml());
                writer.Write( );
            }
            if (flag)
            {
                objA.XVmsFOF0kj( ,  );
            }
            if (( .Flags & Flags.CanWriteChildren) == Flags.None)
            {
                foreach (Base base2 in  .ChildObjects)
                {
                    this.JZhIcfcYtN3(base2,  );
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportPage ljSIc6A0qCb()
        {
            this.rcaIcB5NQb8();
            ReportPage page = this.HFJIcQviA2M(null, this.LcuIJlgkDoQ, true) as ReportPage;
            page.SetReport(this.jiXIJkA5raf.Report);
            new c3lBYkRniS0dNMMswgv().p3QI0TUafRl(page);
            this.OkEIcySQbPU();
            return page;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ndEIccLePgU(XmlItem  , float  , float  )
        {
            if ( .Count > 0)
            {
                float num = ( [0].GetProp("l") != "") ? Converter.StringToFloat( [0].GetProp("l")) : 0f;
                float num2 = ( [0].GetProp("t") != "") ? Converter.StringToFloat( [0].GetProp("t")) : 0f;
                float num3 =   - num;
                float num4 =   - num2;
                while ( .Count > 0)
                {
                    XmlItem item =  [0];
                    float num5 = (item.GetProp("l") != "") ? Converter.StringToFloat(item.GetProp("l")) : 0f;
                    float num6 = (item.GetProp("t") != "") ? Converter.StringToFloat(item.GetProp("t")) : 0f;
                    item.SetProp("l", Converter.ToString(num5 + num3));
                    item.SetProp("t", Converter.ToString(num6 + num4));
                    this.LcuIJlgkDoQ.AddItem(item);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OkEIcySQbPU()
        {
            if (this.UseFileCache && this.tCNIJnQEoe6)
            {
                this.LcuIJlgkDoQ.Clear();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool QvrIczNWtXJ(Type  )
        {
            for (int i = 0; i < this.LcuIJlgkDoQ.Count; i++)
            {
                XmlItem item = this.LcuIJlgkDoQ[i];
                BandBase base2 = this.jiXIJkA5raf.Dictionary.ouENkCA4g3(item.Name) as BandBase;
                if ((base2 != null) && (base2.GetType() ==  ))
                {
                    return true;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rcaIcB5NQb8()
        {
            if (this.UseFileCache && this.tCNIJnQEoe6)
            {
                this.jiXIJkA5raf.s1qI2aafGUv().Position = this.ShnIJ5U77bc;
                new Pkd9g4WFCQ97BjR0nJa(this.jiXIJkA5raf.s1qI2aafGUv()).x1iIfGcj6qK(this.LcuIJlgkDoQ);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool sqbIcddaYdc(BandBase  ) => 
            this.JZhIcfcYtN3( , this.LcuIJlgkDoQ);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void T2sIcuPMp9e()
        {
            if (this.UseFileCache && !this.tCNIJnQEoe6)
            {
                this.jiXIJkA5raf.s1qI2aafGUv().Seek(0L, SeekOrigin.End);
                this.ShnIJ5U77bc = this.jiXIJkA5raf.s1qI2aafGUv().Position;
                new Nib7C4WRde7cnkTGhFR(this.jiXIJkA5raf.s1qI2aafGUv()).rhmIfKheDHs(this.LcuIJlgkDoQ);
                this.LcuIJlgkDoQ.Clear();
                this.tCNIJnQEoe6 = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int uuLIJoqeHin() => 
            this.LcuIJlgkDoQ.Count;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlItem wUGIcrMk6Ue(int  )
        {
            XmlItem item = new XmlItem();
            while (this.LcuIJlgkDoQ.Count >  )
            {
                item.AddItem(this.LcuIJlgkDoQ[ ]);
            }
            return item;
        }

        public XmlItem Xml
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LcuIJlgkDoQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.LcuIJlgkDoQ = value;
                value.Parent = null;
            }
        }

        private FastReport.Report Report =>
            this.jiXIJkA5raf.Report;

        private bool UseFileCache =>
            this.Report.UseFileCache;
    }
}

