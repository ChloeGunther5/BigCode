namespace FastReport.Engine
{
    using dI2UNUGVvTbS2E7wH6L;
    using FastReport;
    using FastReport.Data;
    using FastReport.Dialog;
    using FastReport.Preview;
    using FastReport.Utils;
    using HgDdJ2Gn25gy9kEdT5I;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;
    using tXlIIDG4QpJJIdiHDOl;
    using U1gsm8GgTBkslndAKGi;

    public class ReportEngine
    {
        private List<BandBase> qGAs6Ojk5k;
        private List<BandBase> J2NsBCVQ9h;
        private List<BandBase> jZ6syBshvl;
        private List<BandBase> nLXsuGKSKY;
        private BandBase Lfysr1nYCI;
        private FastReport.Report UH4scRskrw;
        private float NFHsJOFapR;
        private float fR7szVl5sO;
        private float uQOtZbkQ7x;
        private int oe5t2WBcCY;
        private BandBase qIxtI4mxb8;
        private DateTime aWVtgufkkm;
        private int FTCtVgAc4o;
        private float MKxtokc3kG;
        private string KxWtpXrEUw;
        private bool ChEtYDPPQH;
        private int GJ2tAJ8yEV;
        private bool QJAtlMxjd8;
        private List<ilfsaKxSqrrUmHV79yb> arvtkGRuHM;
        private int ACjt8R3SKU;
        private ReportPage GKpt5Ew4gv;
        private float F2JtnFhDC9;
        private bool kixtXKyTis;
        private int QeGtMsxbiD;
        private XmlItem eRLtiQfFGJ;
        private int G8btSSLwDe;
        private float tXEt7YqVI0;
        private float sq7t4IsqGq;
        private List<SN2jGoG8bNmCIyC3bys> f3at154Eco;
        private xuWocDG1mhmuHCJkBKk TcHtOqJjMA;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ReportEngine(FastReport.Report report)
        {
            this.UH4scRskrw = report;
            this.f3at154Eco = new List<SN2jGoG8bNmCIyC3bys>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddBookmark(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                this.kQssHOgAXU().QdnI2hH3xvY().BjN2QtrESOL(name, this.CurPage, this.CurY);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddOutline(string text)
        {
            this.hYETMctxQl(text, this.CurPage, this.CurY);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Al1swxMy4w(object  , naNwBOG53MRmbMnp21a  )
        {
            this.oixshBSlhX( ,  );
            if (this.TcHtOqJjMA != null)
            {
                this.TcHtOqJjMA( , new GqurWnGS7USZOOjAguZ(this,  ));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void AOZsN8nf3o(bool  )
        {
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 5);
            this.Vqusih94eS();
            if ((this.Report.MaxPages > 0) && (this.kQssHOgAXU().Count >= this.Report.MaxPages))
            {
                this.Report.Abort();
            }
            if ( )
            {
                this.yT9sLbtLrp();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ArHs1Sdmvx(bool  )
        {
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 7);
            if (this.kixtXKyTis)
            {
                this.e8UserLJIt();
            }
            this.fiTTOTuNJR();
            if ( )
            {
                this.ShowBand(this.GKpt5Ew4gv.ColumnFooter);
            }
            this.oe5t2WBcCY++;
            if (this.oe5t2WBcCY >= this.GKpt5Ew4gv.Columns.Count)
            {
                this.oe5t2WBcCY = 0;
            }
            this.NFHsJOFapR = (this.oe5t2WBcCY == 0) ? 0f : (this.GKpt5Ew4gv.Columns.Positions[this.oe5t2WBcCY] * Units.Millimeters);
            if (this.CurColumn == 0)
            {
                this.l43svSTe6Z();
            }
            else
            {
                this.jpxsOW4HL7();
            }
            if (this.kixtXKyTis)
            {
                this.JsLsbE1Nsv();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Av3sY0IOHb(DataBand  , zGHoqGxnn8gIO380kE5  , int  , string  )
        {
            int num = this.FTCtVgAc4o;
            float num2 = this.MKxtokc3kG;
            string kxWtpXrEUw = this.KxWtpXrEUw;
            this.FTCtVgAc4o =  ;
            this.MKxtokc3kG =  .Indent * (  - 1);
            try
            {
                if ( .C3ctsRdyGD.Count > 0)
                {
                    this.ShowBand( .Header);
                    int num3 = 0;
                    foreach (zGHoqGxnn8gIO380kE5 ke in  .C3ctsRdyGD)
                    {
                        num3++;
                         .RowNo = num3;
                         .AbsRowNo++;
                         .DataSource.CurrentRowNo = ke.qm1tT6af1T;
                        this.KxWtpXrEUw =   + num3.ToString();
                        this.ShowBand( );
                        this.volsXIKxPn( .Bands);
                        this.Av3sY0IOHb( , ke,   + 1, this.KxWtpXrEUw + ".");
                        this.hqIT7p9X3C( );
                    }
                    this.ShowBand( .Footer);
                }
            }
            finally
            {
                this.FTCtVgAc4o = num;
                this.MKxtokc3kG = num2;
                this.KxWtpXrEUw = kxWtpXrEUw;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AwYs5ZaSB0(ReportPage  )
        {
            this.GKpt5Ew4gv =  ;
            this.q3qT4dkEKG();
            this.GKpt5Ew4gv.OnStartPage(EventArgs.Empty);
            this.NT6sSQXYam();
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 2);
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 4);
            DataBand band = this.q82s8QhrxM( );
            if (band != null)
            {
                band.sd82aGJKfNj(true);
            }
            if (this.GKpt5Ew4gv.WgZIql92HnA())
            {
                this.GKpt5Ew4gv.OnManualBuild(EventArgs.Empty);
            }
            else
            {
                this.volsXIKxPn( .Bands);
            }
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 5);
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 3);
            this.cb9s79iphp();
            this.GKpt5Ew4gv.OnFinishPage(EventArgs.Empty);
            if (this.GKpt5Ew4gv.BackPage)
            {
                this.kQssHOgAXU().NUtI2NxFPpp(this.kQssHOgAXU().ChSI2fZo0UA());
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BDmsWOiZiP(BandBase  )
        {
            if (!this.kixtXKyTis && ((  == null) || (( .AbsRowNo != 1) ||  .FirstRowStartsNewPage)))
            {
                this.kixtXKyTis = true;
                this.QeGtMsxbiD = this.kQssHOgAXU().ODZI2HtHyLP();
                this.eRLtiQfFGJ = this.kQssHOgAXU().Outline.rvl2AknAfnB();
                this.G8btSSLwDe = this.kQssHOgAXU().QdnI2hH3xvY().fG82Q3TgMOl();
                this.tXEt7YqVI0 = this.CurY;
                this.Report.Dictionary.Totals.EmyIEQaklIu();
                this.cuETTXnWeD();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cb9s79iphp()
        {
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 7);
            if (this.GKpt5Ew4gv.ReportSummary != null)
            {
                this.ShowBand(this.GKpt5Ew4gv.ReportSummary);
            }
            else
            {
                this.ShowBand(this.GKpt5Ew4gv.ColumnFooter);
            }
            this.Vqusih94eS();
            this.OutlineRoot();
            this.GKpt5Ew4gv.Bm5IqA0aCa0();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float CBdsoiAhlA(Hashtable  , int  , int  , int  )
        {
            float num = 0f;
            for (int i = 0; (i <  ) && ((i +  ) <  .Count); i++)
            {
                num += (float)  [(i +  ) +  ];
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float ccjTKksU9c(BandBase  )
        {
            float num = 0f;
            while (true)
            {
                if (  != null)
                {
                    if (this.T5dTRVIn10( ))
                    {
                        num +=  .Height;
                    }
                      =  .Child;
                    if ((  == null) || (!(  as ChildBand).FillUnusedSpace && ((  as ChildBand).CompleteToNRows == 0)))
                    {
                        continue;
                    }
                }
                return num;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool cdfTyiGbOf(DataBand  ) => 
            ( .Header != null) &&  .Header.KeepWithData;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cLbsKsG5Pk(BandBase  , SubreportObject  )
        {
            BandBase base2 = this.Lfysr1nYCI;
            float curX = this.CurX;
            float curY = this.CurY;
            try
            {
                this.Lfysr1nYCI =  ;
                this.CurX =  .Left;
                this.CurY =  .Top;
                this.LIFsaF8SAq( );
            }
            finally
            {
                this.Lfysr1nYCI = base2;
                this.CurX = curX;
                this.CurY = curY;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool cNxTmOcHQ8(bool  , bool  , bool  ) => 
            this.GLLT0UpByo( ,  ,  , null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void crlTEitD3r(BandBase  )
        {
            bool flag =   is ReportSummaryBand;
            BandBase base2 =  ;
            if (  is ChildBand)
            {
                base2 = (  as ChildBand).hwY2aJpIxQj();
            }
            bool flag2 = ((base2 is PageHeaderBand) || (base2 is PageFooterBand)) || (base2 is OverlayBand);
            bool flag3 = (base2 is ColumnHeaderBand) || (base2 is ColumnFooterBand);
            if (((!flag2 && !flag3) &&  .Q8v2pYBVEbr()) && (this.FreeSpace <  .Height))
            {
                if (! .CanBreak && (! .GZW2pkOTHe2() && (( .AbsRowNo != 1) || ( .Height <= (this.PageHeight - this.PageFooterHeight)))))
                {
                    this.Q4xs4AL4UA();
                     .nF42p8K8Z9N(true);
                    this.crlTEitD3r( );
                     .nF42p8K8Z9N(false);
                }
                else
                {
                    if (flag)
                    {
                        this.fiTTOTuNJR();
                        this.ShowBand(this.GKpt5Ew4gv.ColumnFooter);
                    }
                    this.Eq0ssYU5ID( );
                }
            }
            else
            {
                if (flag)
                {
                    if ((  as ReportSummaryBand).KeepWithData)
                    {
                        this.EndKeep();
                    }
                    this.Yg7TvESoif(false);
                    this.ShowBand(this.GKpt5Ew4gv.ColumnFooter);
                }
                if (( .Child != null) &&  .Child.FillUnusedSpace)
                {
                    float height =  .Height;
                    if ( .Repeated)
                    {
                        height = 0f;
                    }
                    while (((this.FreeSpace - height) -  .Child.Height) > 0f)
                    {
                        float curY = this.CurY;
                        this.ShowBand( .Child);
                        if (this.CurY == curY)
                        {
                            break;
                        }
                    }
                }
                if (  is PageFooterBand)
                {
                    this.CurY = this.PageHeight - this.ccjTKksU9c( );
                }
                if (!flag2)
                {
                     .Left += this.fR7szVl5sO + this.CurX;
                }
                if ( .PrintOnBottom)
                {
                    this.CurY = (this.PageHeight - this.PageFooterHeight) - this.ColumnFooterHeight;
                    this.CurY = !(  is ChildBand) ? (this.CurY - this.ccjTKksU9c( )) : (this.CurY -  .Height);
                }
                 .Top = this.CurY;
                float left =  .Left;
                float width =  .Width;
                if (!flag2 && !flag3)
                {
                     .Left += this.MKxtokc3kG;
                     .Width -= this.MKxtokc3kG;
                }
                this.SH8TiBOnKO( );
                 .Tq12oulPswo();
                bool flag5 = true;
                bool flag6 = false;
                if (flag2)
                {
                    flag6 = !(  is ChildBand) ? this.kQssHOgAXU().hHEI2jIbAVg( .GetType()) : this.kQssHOgAXU().PK9I2ETUf93( .Name);
                }
                if (!flag6)
                {
                    flag5 = this.kQssHOgAXU().AddBand( );
                }
                if (flag5 && !(base2 is OverlayBand))
                {
                    this.CurY +=  .Height;
                }
                 .Left = left;
                 .Width = width;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cuETTXnWeD()
        {
            this.J2NsBCVQ9h.Clear();
            this.nLXsuGKSKY.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DCRsG0H1ci(JMPZsHx1jvffoqciUqu  )
        {
            if ( .Band != null)
            {
                 .Band.Bgt2fCLGsVy().DataSource.CurrentRowNo =  .z11tWnDcLc();
                this.XE6sClPEAP( .Band);
            }
            if ( .aqDtjYjsD4().Count == 0)
            {
                if ( .RowCount != 0)
                {
                    int rowCount =  .RowCount;
                    int maxRows =  .Band.Bgt2fCLGsVy().MaxRows;
                    if ((maxRows > 0) && (rowCount > maxRows))
                    {
                        rowCount = maxRows;
                    }
                    this.vuTsZeEnVM( .Band.Bgt2fCLGsVy(), rowCount, this.thGTuh8Byf( .Band), this.mWUTrM7jtI( .Band.Bgt2fCLGsVy()));
                }
            }
            else
            {
                this.jPEsteNhOv( .ERdtUCCJRq().Band);
                int num3 = 0;
                while (true)
                {
                    if (num3 <  .aqDtjYjsD4().Count)
                    {
                        JMPZsHx1jvffoqciUqu uqu =  .aqDtjYjsD4()[num3];
                        uqu.Band.IsFirstRow = num3 == 0;
                        uqu.Band.IsLastRow = num3 == ( .aqDtjYjsD4().Count - 1);
                        this.DCRsG0H1ci(uqu);
                        if (!this.Report.Aborted)
                        {
                            num3++;
                            continue;
                        }
                    }
                    this.tbusRqKKvc( .ERdtUCCJRq().Band);
                    break;
                }
            }
            if ( .Band != null)
            {
                this.YZVsjBdr7a( .Band);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DPcsl66Z7L(DataBand  )
        {
            DataHeaderBand header =  .Header;
            if (header != null)
            {
                this.ShowBand(header);
                if (header.RepeatOnEveryPage)
                {
                    this.riaTNKWnVP(header);
                }
            }
            DataFooterBand footer =  .Footer;
            if ((footer != null) && footer.RepeatOnEveryPage)
            {
                this.riaTNKWnVP(footer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private JMPZsHx1jvffoqciUqu Duos9O8ZcU(GroupHeaderBand  )
        {
            JMPZsHx1jvffoqciUqu uqu = new JMPZsHx1jvffoqciUqu(null);
            DataSourceBase dataSource =  .DataSource;
            bool flag = true;
            dataSource.First();
            while (true)
            {
                if (dataSource.HasMoreRows)
                {
                    if (flag)
                    {
                        this.TTisEZNH9v( , uqu);
                    }
                    else
                    {
                        this.ViisUa4iPj( , uqu);
                    }
                    dataSource.Next();
                    flag = false;
                    if (!this.Report.Aborted)
                    {
                        continue;
                    }
                }
                return uqu;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void e8UserLJIt()
        {
            this.sq7t4IsqGq = this.CurY - this.tXEt7YqVI0;
            this.kQssHOgAXU().YppI2TJNqll(this.QeGtMsxbiD);
            this.CurY = this.tXEt7YqVI0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void E9dsnSVQ9W()
        {
            for (int i = 0; i < this.Report.Pages.Count; i++)
            {
                ReportPage page = this.Report.Pages[i] as ReportPage;
                if ((page != null) && (page.Visible && (page.Subreport == null)))
                {
                    this.AwYs5ZaSB0(page);
                }
                if (this.Report.Aborted)
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ecVsQmJQ8N(xuWocDG1mhmuHCJkBKk value)
        {
            xuWocDG1mhmuHCJkBKk tcHtOqJjMA = this.TcHtOqJjMA;
            while (true)
            {
                xuWocDG1mhmuHCJkBKk comparand = tcHtOqJjMA;
                xuWocDG1mhmuHCJkBKk kk3 = comparand - value;
                tcHtOqJjMA = Interlocked.CompareExchange<xuWocDG1mhmuHCJkBKk>(ref this.TcHtOqJjMA, kk3, comparand);
                if (ReferenceEquals(tcHtOqJjMA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EndKeep()
        {
            if (this.kixtXKyTis)
            {
                this.Report.Dictionary.Totals.tAqIEd3tWOj();
                this.OaITs9kH8J();
                this.kixtXKyTis = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Eq0ssYU5ID(BandBase  )
        {
            BandBase base2 = Activator.CreateInstance( .GetType()) as BandBase;
            base2.Assign( );
            base2.M4BMDHRdt(true);
            base2.nF42p8K8Z9N( .GZW2pkOTHe2());
            foreach (Base base3 in  .Objects)
            {
                if (!(base3 is BandBase) || !(base3 as BandBase).CanBreak)
                {
                    if (base3 is SubreportObject)
                    {
                        continue;
                    }
                    Base base7 = Activator.CreateInstance(base3.GetType()) as Base;
                    base7.AssignAll(base3);
                    base7.Parent = base2;
                    continue;
                }
                BandBase base4 = base3 as BandBase;
                if (base4.edP2orWUhn6() || base4.u9D2oJZvhsp())
                {
                    TextObject obj2 = new TextObject {
                        Bounds = base4.Bounds,
                        Border = base4.Border.Clone(),
                        Fill = base4.Fill.Clone()
                    };
                    base2.Objects.Add(obj2);
                }
                foreach (ReportComponentBase base5 in base4.Objects)
                {
                    if (!(base5 is BandBase))
                    {
                        ReportComponentBase base6 = Activator.CreateInstance(base5.GetType()) as ReportComponentBase;
                        base6.AssignAll(base5);
                        base6.Anchor = AnchorStyles.Left | AnchorStyles.Top;
                        base6.Dock = DockStyle.None;
                        base6.Left = base5.AbsLeft -  .AbsLeft;
                        base6.Top = base5.AbsTop -  .AbsTop;
                        if (base6 is TextObject)
                        {
                            (base6 as TextObject).Highlight.Clear();
                        }
                        base2.Objects.Add(base6);
                    }
                }
            }
            BandBase breakTo = Activator.CreateInstance( .GetType()) as BandBase;
            breakTo.Assign( );
            breakTo.M4BMDHRdt(true);
            breakTo.Child = null;
            breakTo.CanGrow = true;
            breakTo.StartNewPage = false;
            breakTo.OutlineExpression = "";
            breakTo.BeforePrintEvent = "";
            breakTo.BeforeLayoutEvent = "";
            breakTo.AfterPrintEvent = "";
            breakTo.AfterLayoutEvent = "";
            breakTo.nF42p8K8Z9N(true);
            base2.SetReport(this.Report);
            breakTo.SetReport(this.Report);
            try
            {
                base2.Height = this.FreeSpace;
                if (base2.Break(breakTo))
                {
                    this.crlTEitD3r(base2);
                    this.Q4xs4AL4UA();
                    this.xhPTWibP3k(breakTo, false);
                }
                else if (base2.GZW2pkOTHe2())
                {
                    breakTo.KbP2pADLrVB(false);
                    this.crlTEitD3r(breakTo);
                }
                else
                {
                    this.Q4xs4AL4UA();
                    this.xhPTWibP3k(breakTo, false);
                }
            }
            finally
            {
                base2.Dispose();
                breakTo.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eUhTJxHqdB(DataBand  )
        {
            if (this.FreeSpace < this.IBNTcnTP90( ))
            {
                this.Q4xs4AL4UA();
            }
            else
            {
                this.EndKeep();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void F6bTPdm5Wy()
        {
            this.aWVtgufkkm = DateTime.Now;
            this.Report.YkxgMGyiSon(ReportOperation.Running);
            this.t2yTbiPe1S();
            this.v4OTw5nxHC();
            this.Report.OnStartReport(EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fiTTOTuNJR()
        {
            this.Yg7TvESoif(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gAqTL79GNA(BandBase  )
        {
            if (this.J2NsBCVQ9h.Contains( ))
            {
                this.J2NsBCVQ9h.Remove( );
            }
            if (this.qGAs6Ojk5k.Contains( ))
            {
                this.qGAs6Ojk5k.Remove( );
            }
            if (this.nLXsuGKSKY.Contains( ))
            {
                this.nLXsuGKSKY.Remove( );
            }
            if (this.jZ6syBshvl.Contains( ))
            {
                this.jZ6syBshvl.Remove( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gDFsIOQv7k(DataBand  , int  )
        {
            if ( .Columns.Layout == ColumnLayout.AcrossThenDown)
            {
                this.y2esgiEbkp( ,  );
            }
            else
            {
                DataSourceBase dataSource =  .DataSource;
                int currentRowNo = dataSource.CurrentRowNo;
                Hashtable hashtable = new Hashtable();
                for (int i = 0; i <  ; i++)
                {
                    dataSource.CurrentRowNo = i + currentRowNo;
                    hashtable[i + currentRowNo] = this.rHcTjbdB50( );
                }
                dataSource.CurrentRowNo = currentRowNo;
                while (  > 0)
                {
                      = this.o2fsVtJ5bf( ,  , hashtable);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetBookmarkPage(string name) => 
            this.kQssHOgAXU().QdnI2hH3xvY().wQ42QRkWKbM(name);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool GLLT0UpByo(bool  , bool  , bool  , ReportPage  )
        {
            this.aWVtgufkkm = DateTime.Now;
            this.Report.YkxgMGyiSon(ReportOperation.Running);
            this.t2yTbiPe1S();
            if ( )
            {
                this.v4OTw5nxHC();
            }
            this.Report.OnStartReport(EventArgs.Empty);
            try
            {
                if (!  || this.znjs05CCdY())
                {
                    Config.ReportSettings.Di123fOTEjW(this.Report);
                    this.NPnTDODvJh( );
                    this.vr3TayIFd1( );
                    this.ResetLogicalPageNumber();
                    if (this.Report.DoublePass && !this.Report.Aborted)
                    {
                        this.ChEtYDPPQH = true;
                        this.TnhTqoQ2X3();
                        this.vr3TayIFd1( );
                    }
                }
                else
                {
                    return false;
                }
            }
            finally
            {
                this.Report.OnFinishReport(EventArgs.Empty);
                Config.ReportSettings.lwx23QJClUv(this.Report);
                this.Report.YkxgMGyiSon(ReportOperation.None);
                if (this.Report.MaxPages > 0)
                {
                    while (this.kQssHOgAXU().Count > this.Report.MaxPages)
                    {
                        this.kQssHOgAXU().RemovePage(this.kQssHOgAXU().Count - 1);
                    }
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float GRGTty2xLC()
        {
            float num = 0f;
            bool repeated = false;
            foreach (BandBase base2 in this.jZ6syBshvl)
            {
                repeated = base2.Repeated;
                base2.Repeated = true;
                num += this.ccjTKksU9c(base2);
                base2.Repeated = repeated;
            }
            foreach (BandBase base3 in this.nLXsuGKSKY)
            {
                repeated = base3.Repeated;
                base3.Repeated = true;
                num += this.ccjTKksU9c(base3);
                base3.Repeated = repeated;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void HpLTfpClO4()
        {
            this.ACjt8R3SKU++;
            int num = this.CurPage - this.GJ2tAJ8yEV;
            if (this.FirstPass || (num >= this.arvtkGRuHM.Count))
            {
                ilfsaKxSqrrUmHV79yb item = new ilfsaKxSqrrUmHV79yb();
                this.arvtkGRuHM.Add(item);
                item.RvZtvTfSLK = this.ACjt8R3SKU;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hqIT7p9X3C(BandBase  )
        {
            if (((  is DataBand) || (  is GroupHeaderBand)) && !string.IsNullOrEmpty( .OutlineExpression))
            {
                this.OutlineUp();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hYETMctxQl(string  , int  , float  )
        {
            this.kQssHOgAXU().Outline.dGK2YzuVFrR( ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float IBNTcnTP90(DataBand  )
        {
            float num = 0f;
            foreach (HeaderFooterBandBase base2 in this.S7vTBtFADK( ))
            {
                if (!base2.RepeatOnEveryPage)
                {
                    num += this.ccjTKksU9c(base2);
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IPqsAqV8Dg(DataBand  , int  )
        {
            zGHoqGxnn8gIO380kE5 ke = this.v7wspST2rQ( ,  );
            if (ke != null)
            {
                this.Av3sY0IOHb( , ke, 1, "");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jPEsteNhOv(GroupHeaderBand  )
        {
             .RowNo = 0;
            DataHeaderBand header =  .Header;
            if (header != null)
            {
                this.ShowBand(header);
                if (header.RepeatOnEveryPage)
                {
                    this.riaTNKWnVP(header);
                }
            }
            DataFooterBand footer =  .Footer;
            if ((footer != null) && footer.RepeatOnEveryPage)
            {
                this.riaTNKWnVP(footer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jpxsOW4HL7()
        {
            this.uQOtZbkQ7x = this.F2JtnFhDC9;
            this.ShowBand(this.GKpt5Ew4gv.ColumnHeader);
            this.vj8T1ebCvZ();
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 6);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JsLsbE1Nsv()
        {
            this.kQssHOgAXU().ujyI2svfteP(this.CurX, this.CurY);
            this.kQssHOgAXU().Outline.fRp2YJGNZ1s(this.eRLtiQfFGJ, this.CurY);
            this.kQssHOgAXU().QdnI2hH3xvY().BVJ2Qss1FPN(this.G8btSSLwDe, this.CurY);
            this.EndKeep();
            this.CurY += this.sq7t4IsqGq;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k5GTGbUYcA(BandBase  , bool  )
        {
            if (( .StartNewPage && ( .GqX2pVGtSkl() && (( .RowNo != 1) ||  .FirstRowStartsNewPage))) && ! .Repeated)
            {
                this.Q4xs4AL4UA();
            }
             .SaveState();
            try
            {
                this.v13TCEqLCp( ,  );
                if ( .Visible)
                {
                    this.crlTEitD3r( );
                }
            }
            finally
            {
                 .RestoreState();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private PreparedPages kQssHOgAXU() => 
            this.UH4scRskrw.PreparedPages;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int kRwTQNGgSR()
        {
            int num = this.CurPage - this.GJ2tAJ8yEV;
            return ((this.arvtkGRuHM[num].RvZtvTfSLK + this.Report.InitialPageNumber) - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ku2Tz4NbUV(DataBand  )
        {
             .InitDataSource();
             .DataSource.First();
            int rowCount =  .DataSource.RowCount;
            if ( .pUe2abxb4ZF() &&  .PrintIfDatasourceEmpty)
            {
                rowCount = 1;
            }
            if ( .CollectChildRows && (rowCount > 1))
            {
                rowCount = 1;
            }
            if (( .MaxRows > 0) && (rowCount >  .MaxRows))
            {
                rowCount =  .MaxRows;
            }
            this.vuTsZeEnVM( , rowCount, this.cdfTyiGbOf( ), this.mWUTrM7jtI( ));
             .DataSource.Prior();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kxsT9KEKIa(BandBase  , bool  )
        {
             .SaveState();
            try
            {
                this.v13TCEqLCp( ,  );
                if ( .Visible)
                {
                    this.Lfysr1nYCI.M4BMDHRdt(true);
                    BandBase base2 = this.wWaTURPWol( );
                    base2.Left = this.CurX;
                    base2.Top = this.CurY;
                    base2.Parent = this.Lfysr1nYCI;
                    this.CurY += base2.Height;
                }
            }
            finally
            {
                 .RestoreState();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void l43svSTe6Z()
        {
            this.AOZsN8nf3o(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int l8gTdG5U4H()
        {
            int num = this.CurPage - this.GJ2tAJ8yEV;
            return ((this.arvtkGRuHM[num].aLmtN6APcR + this.Report.InitialPageNumber) - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LIFsaF8SAq(SubreportObject  )
        {
            this.volsXIKxPn( .ReportPage.Bands);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void M43THwwvOx()
        {
            try
            {
                Config.ReportSettings.Di123fOTEjW(this.Report);
                this.NPnTDODvJh(false);
                this.E9dsnSVQ9W();
                this.ResetLogicalPageNumber();
                if (this.Report.DoublePass && !this.Report.Aborted)
                {
                    this.ChEtYDPPQH = true;
                    this.TnhTqoQ2X3();
                    this.E9dsnSVQ9W();
                }
            }
            finally
            {
                this.Report.OnFinishReport(EventArgs.Empty);
                Config.ReportSettings.lwx23QJClUv(this.Report);
                this.Report.YkxgMGyiSon(ReportOperation.None);
                if (this.Report.MaxPages > 0)
                {
                    while (this.kQssHOgAXU().Count > this.Report.MaxPages)
                    {
                        this.kQssHOgAXU().RemovePage(this.kQssHOgAXU().Count - 1);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool mFWsmdoxLB(DialogPage  ) => 
             .ShowDialog() == DialogResult.OK;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool mWUTrM7jtI(DataBand  ) => 
            this.S7vTBtFADK( ).Count > 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NNuT6dV3Pu(BandBase  , List<BandBase> yL4swGxVxjYyNcGJ2pQ)
        {
            if (  != null)
            {
                yL4swGxVxjYyNcGJ2pQ.Add( );
                this.NNuT6dV3Pu( .Parent as BandBase, yL4swGxVxjYyNcGJ2pQ);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NPnTDODvJh(bool  )
        {
            this.ChEtYDPPQH = !this.Report.DoublePass;
            if (! )
            {
                this.kQssHOgAXU().Clear();
            }
            else
            {
                this.kQssHOgAXU().QYLI2QmZHCE((this.kQssHOgAXU().Count > 0) ? (this.kQssHOgAXU().Count - 1) : 0);
            }
            this.QJAtlMxjd8 = true;
            this.FTCtVgAc4o = 1;
            this.kQssHOgAXU().PDtI2R3HSW9();
            this.Report.Dictionary.Totals.tLhIEfkF6HK();
            this.f3at154Eco.Clear();
            this.wdxTFxIylF();
            this.VFDTxXy7Xs();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NT6sSQXYam()
        {
            this.GKpt5Ew4gv.YokIqYLWKyW();
            this.CurX = 0f;
            this.CurY = 0f;
            this.oe5t2WBcCY = 0;
            if (this.GKpt5Ew4gv.ResetPageNumber)
            {
                this.ResetLogicalPageNumber();
            }
            bool flag = this.GKpt5Ew4gv.PrintOnPreviousPage && (this.kQssHOgAXU().Count > 0);
            if (flag)
            {
                using (ReportPage page = this.kQssHOgAXU().GetPage(this.kQssHOgAXU().Count - 1))
                {
                    if ((page.PaperWidth != this.GKpt5Ew4gv.PaperWidth) || (page.PaperHeight != this.GKpt5Ew4gv.PaperHeight))
                    {
                        flag = false;
                    }
                }
            }
            if (flag)
            {
                this.CurY = this.kQssHOgAXU().LalI2trbyAR();
            }
            else
            {
                this.kQssHOgAXU().AddPage(this.GKpt5Ew4gv);
                if (this.GKpt5Ew4gv.StartOnOddPage && ((this.CurPage % 2) == 1))
                {
                    this.kQssHOgAXU().AddPage(this.GKpt5Ew4gv);
                }
            }
            if (this.QJAtlMxjd8)
            {
                this.GJ2tAJ8yEV = this.CurPage;
            }
            if (this.QJAtlMxjd8 && flag)
            {
                this.HpLTfpClO4();
            }
            this.QJAtlMxjd8 = false;
            this.OutlineRoot();
            this.qV3TS8dH0I();
            if (flag)
            {
                this.ShowBand(this.GKpt5Ew4gv.ReportTitle);
            }
            else
            {
                if (this.GKpt5Ew4gv.Overlay != null)
                {
                    this.ShowBand(this.GKpt5Ew4gv.Overlay);
                }
                if (this.GKpt5Ew4gv.TitleBeforeHeader)
                {
                    this.ShowBand(this.GKpt5Ew4gv.ReportTitle);
                    this.xlhsMthegD();
                }
                else
                {
                    this.xlhsMthegD();
                    this.ShowBand(this.GKpt5Ew4gv.ReportTitle);
                }
            }
            this.F2JtnFhDC9 = this.CurY;
            this.ShowBand(this.GKpt5Ew4gv.ColumnHeader);
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 6);
            this.wpUsTpcVwr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nwBs2ED83N(DataBand  , int  )
        {
            if ( .Columns.Count > 1)
            {
                 .Width =  .Columns.JZQIQbwq1Nk();
                this.gDFsIOQv7k( ,  );
            }
            else
            {
                if ( .ResetPageNumber && ( .FirstRowStartsNewPage || ( .RowNo > 1)))
                {
                    this.ResetLogicalPageNumber();
                }
                this.ShowBand( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int o2fsVtJ5bf(DataBand  , int  , Hashtable  )
        {
            int minRowCount;
            DataSourceBase dataSource =  .DataSource;
            int currentRowNo = dataSource.CurrentRowNo;
            if (((int) Math.Ceiling((double) (((float)  ) / ((float)  .Columns.Count)))) <  .Columns.MinRowCount)
            {
                minRowCount =  .Columns.MinRowCount;
            }
            float num3 = 0f;
            int num4 = 0;
            while (num4 <  .Columns.Count)
            {
                float num5 = 0f;
                int num6 = 0;
                while (true)
                {
                    if (num6 < minRowCount)
                    {
                        int num7 = (num6 + (num4 * minRowCount)) + currentRowNo;
                        if ( [num7] != null)
                        {
                            num5 += (float)  [num7];
                            num6++;
                            continue;
                        }
                    }
                    if (num5 > num3)
                    {
                        num3 = num5;
                    }
                    num4++;
                    break;
                }
            }
            float curX = this.CurX;
            float curY = this.CurY;
            int num10 = 0;
            if (num3 > this.FreeSpace)
            {
                for (int i = 0; i <  ; i++)
                {
                    dataSource.CurrentRowNo = i + currentRowNo;
                    this.CurX =  .Columns.Positions[num10] + curX;
                    if ((((float)  [i + currentRowNo]) <= this.FreeSpace) || (i == 0))
                    {
                        this.CurX =  .Columns.Positions[num10] + curX;
                        this.ShowBand( );
                         .RowNo++;
                         .AbsRowNo++;
                    }
                    else
                    {
                        num10++;
                        if (num10 ==  .Columns.Count)
                        {
                            num10 = 0;
                            this.CurX = curX;
                            this.l43svSTe6Z();
                              -= i;
                            return  ;
                        }
                        this.CurY = curY;
                        i--;
                    }
                }
            }
            else
            {
                float num12 = this.CurY;
                int num13 = 0;
                bool flag = false;
                if (( .yYv2aE76Z8q() && this.mWUTrM7jtI( )) && (this.IBNTcnTP90( ) > (this.FreeSpace - num3)))
                {
                    flag = true;
                }
                int num15 = 0;
                while (true)
                {
                    if (num15 >=  )
                    {
                        this.CurX = curX;
                        this.CurY = num12;
                        break;
                    }
                    dataSource.CurrentRowNo = num15 + currentRowNo;
                    bool flag2 = num15 == (  - 1);
                    if (flag2 && flag)
                    {
                        this.CurX = curX;
                        this.CurY = num12;
                        this.Q4xs4AL4UA();
                        this.ShowBand( );
                        this.hqIT7p9X3C( );
                        dataSource.CurrentRowNo = currentRowNo +  ;
                        return 0;
                    }
                    this.CurX =  .Columns.Positions[num10] + curX;
                    this.ShowBand( );
                    this.hqIT7p9X3C( );
                    if (this.CurY > num12)
                    {
                        num12 = this.CurY;
                    }
                     .RowNo++;
                     .AbsRowNo++;
                    if ((num13 + 1) >= minRowCount)
                    {
                        num10++;
                        num13 = 0;
                        this.CurY = curY;
                    }
                    num15++;
                }
            }
            dataSource.CurrentRowNo = currentRowNo +  ;
            return 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OaITs9kH8J()
        {
            foreach (BandBase base2 in this.J2NsBCVQ9h)
            {
                this.qGAs6Ojk5k.Add(base2);
            }
            foreach (BandBase base3 in this.nLXsuGKSKY)
            {
                this.jZ6syBshvl.Add(base3);
            }
            this.J2NsBCVQ9h.Clear();
            this.nLXsuGKSKY.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oixshBSlhX(object  , naNwBOG53MRmbMnp21a  )
        {
            for (int i = 0; i < this.f3at154Eco.Count; i++)
            {
                SN2jGoG8bNmCIyC3bys ycbys = this.f3at154Eco[i];
                if (ycbys.OV0gIjRywZB( ,  ))
                {
                    this.f3at154Eco.RemoveAt(i);
                    i--;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OutlineRoot()
        {
            this.kQssHOgAXU().Outline.Oxo2AZ0urku();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OutlineUp()
        {
            this.kQssHOgAXU().Outline.jdF2A2cIjfM();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ProcessObject(TextObjectBase obj)
        {
            for (int i = 0; i < this.f3at154Eco.Count; i++)
            {
                SN2jGoG8bNmCIyC3bys ycbys = this.f3at154Eco[i];
                if (ReferenceEquals(ycbys.qHRgIEK4WyB(), obj))
                {
                    ycbys.cxpgICSlHI1();
                    this.f3at154Eco.RemoveAt(i);
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q3qT4dkEKG()
        {
            this.qGAs6Ojk5k = new List<BandBase>();
            this.J2NsBCVQ9h = new List<BandBase>();
            this.jZ6syBshvl = new List<BandBase>();
            this.nLXsuGKSKY = new List<BandBase>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Q4xs4AL4UA()
        {
            this.ArHs1Sdmvx(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private DataBand q82s8QhrxM(ReportPage  )
        {
            DataBand band = null;
            foreach (Base base2 in  .AllObjects)
            {
                if (base2 is DataBand)
                {
                    band = base2 as DataBand;
                }
            }
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qm2Te3F0AJ(BandBase  )
        {
            this.Report.Dictionary.Totals.rvXIExSCMwu( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QPKsDj28Zq(BandBase  )
        {
            int count =  .Objects.Count;
            for (int i = 0; i < count; i++)
            {
                SubreportObject obj2 =  .Objects[i] as SubreportObject;
                if ((obj2 != null) && (obj2.Visible && obj2.PrintOnParent))
                {
                    this.cLbsKsG5Pk( , obj2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qV3TS8dH0I()
        {
            if (!string.IsNullOrEmpty(this.GKpt5Ew4gv.OutlineExpression))
            {
                this.hYETMctxQl(Converter.ToString(this.Report.Calc(this.GKpt5Ew4gv.OutlineExpression)), this.CurPage, 0f);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ResetLogicalPageNumber()
        {
            if (this.FirstPass)
            {
                int num = this.arvtkGRuHM.Count - 1;
                while (true)
                {
                    if (num >= 0)
                    {
                        ilfsaKxSqrrUmHV79yb mhvyb = this.arvtkGRuHM[num];
                        mhvyb.aLmtN6APcR = this.ACjt8R3SKU;
                        if (mhvyb.RvZtvTfSLK != 1)
                        {
                            num--;
                            continue;
                        }
                    }
                    this.ACjt8R3SKU = 0;
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float rHcTjbdB50(BandBase  )
        {
            float height;
             .SaveState();
            try
            {
                this.v13TCEqLCp( , true);
                height =  .Height;
            }
            finally
            {
                 .RestoreState();
            }
            return height;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void riaTNKWnVP(BandBase  )
        {
             .uow2pX1sRW6(this.fR7szVl5sO);
            if (this.kixtXKyTis)
            {
                if (!(  is DataHeaderBand) && !(  is GroupHeaderBand))
                {
                    this.nLXsuGKSKY.Add( );
                }
                else
                {
                    this.J2NsBCVQ9h.Add( );
                }
            }
            else if (!(  is DataHeaderBand) && !(  is GroupHeaderBand))
            {
                this.jZ6syBshvl.Add( );
            }
            else
            {
                this.qGAs6Ojk5k.Add( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<HeaderFooterBandBase> S7vTBtFADK(DataBand  )
        {
            List<BandBase> list = new List<BandBase>();
            this.NNuT6dV3Pu( , list);
            ReportSummaryBand reportSummary = ( .Page as ReportPage).ReportSummary;
            if ( .WD92a9dy4Bi() && (reportSummary != null))
            {
                list.Add(reportSummary);
            }
            List<HeaderFooterBandBase> list2 = new List<HeaderFooterBandBase>();
            foreach (BandBase base2 in list)
            {
                HeaderFooterBandBase item = null;
                if (base2 is DataBand)
                {
                    item = (base2 as DataBand).Footer;
                }
                else if (base2 is GroupHeaderBand)
                {
                    item = (base2 as GroupHeaderBand).GroupFooter;
                }
                else if (base2 is ReportSummaryBand)
                {
                    item = base2 as ReportSummaryBand;
                }
                if (item != null)
                {
                    list2.Add(item);
                }
                if (!ReferenceEquals(base2,  ) && !base2.IsLastRow)
                {
                    break;
                }
            }
            for (int i = list2.Count - 1; (i >= 0) && !list2[i].KeepWithData; i--)
            {
                list2.RemoveAt(i);
            }
            return list2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SH8TiBOnKO(BandBase  )
        {
            if ( .Visible && (!string.IsNullOrEmpty( .OutlineExpression) && ! .Repeated))
            {
                this.hYETMctxQl(Converter.ToString(this.Report.Calc( .OutlineExpression)), this.CurPage, this.CurY);
                if (!(  is DataBand) && !(  is GroupHeaderBand))
                {
                    this.OutlineUp();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ShowBand(BandBase band)
        {
            this.xhPTWibP3k(band, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void si5sqwudwB(BandBase  )
        {
            float curX = this.CurX;
            float curY = this.CurY;
            float num2 = this.fR7szVl5sO;
            int curPage = this.CurPage;
            float num4 = 0f;
            int num5 = this.CurPage;
            bool flag = false;
            try
            {
                for (int i = 0; i <  .Objects.Count; i++)
                {
                    if (( .Objects[i] is SubreportObject) && (( .Objects[i] as SubreportObject).Visible && !( .Objects[i] as SubreportObject).PrintOnParent))
                    {
                        SubreportObject obj2 =  .Objects[i] as SubreportObject;
                        flag = true;
                        this.CurPage = curPage;
                        this.CurY = curY - obj2.Height;
                        this.fR7szVl5sO = num2 + obj2.Left;
                        this.kQssHOgAXU().CanUploadToCache = false;
                        this.LIFsaF8SAq(obj2);
                        if (this.CurPage == num5)
                        {
                            if (this.CurY > num4)
                            {
                                num4 = this.CurY;
                            }
                        }
                        else if (this.CurPage > num5)
                        {
                            num5 = this.CurPage;
                            num4 = this.CurY;
                        }
                    }
                }
            }
            finally
            {
                if (flag)
                {
                    this.CurPage = num5;
                    this.CurY = num4;
                }
                this.fR7szVl5sO = num2;
                this.kQssHOgAXU().CanUploadToCache = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void StartKeep()
        {
            this.BDmsWOiZiP(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void StartNewColumn()
        {
            this.Q4xs4AL4UA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void StartNewPage()
        {
            this.l43svSTe6Z();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void t2yTbiPe1S()
        {
            foreach (Base base2 in this.Report.AllObjects)
            {
                base2.DM5nZXCln(false);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool T5dTRVIn10(ReportComponentBase  )
        {
            if (! .Visible || ! .FlagPreviewVisible)
            {
                return false;
            }
            bool flag = this.CurPage == this.GJ2tAJ8yEV;
            bool flag2 = this.CurPage == (this.TotalPages - 1);
            bool flag3 = ( .Band != null) &&  .Band.Repeated;
            bool flag4 = false;
            if ((( .PrintOn & PrintOn.OddPages) > PrintOn.None) && ((this.CurPage % 2) == 1))
            {
                flag4 = true;
            }
            if ((( .PrintOn & PrintOn.EvenPages) > PrintOn.None) && ((this.CurPage % 2) == 0))
            {
                flag4 = true;
            }
            if (flag2)
            {
                if (( .PrintOn & PrintOn.LastPage) == PrintOn.None)
                {
                    flag4 = false;
                }
                if (( .PrintOn == PrintOn.LastPage) || (( .PrintOn == (PrintOn.SinglePage | PrintOn.LastPage)) || ( .PrintOn == (PrintOn.LastPage | PrintOn.FirstPage))))
                {
                    flag4 = true;
                }
            }
            if (flag)
            {
                if (( .PrintOn & PrintOn.FirstPage) == PrintOn.None)
                {
                    flag4 = false;
                }
                if (( .PrintOn == PrintOn.FirstPage) || (( .PrintOn == (PrintOn.SinglePage | PrintOn.FirstPage)) || ( .PrintOn == (PrintOn.LastPage | PrintOn.FirstPage))))
                {
                    flag4 = true;
                }
            }
            if (flag && flag2)
            {
                flag4 = ( .PrintOn & PrintOn.SinglePage) > PrintOn.None;
            }
            if (flag3)
            {
                flag4 = ( .PrintOn & PrintOn.RepeatedBand) > PrintOn.None;
            }
            return flag4;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tbusRqKKvc(GroupHeaderBand  )
        {
            DataFooterBand footer =  .Footer;
            this.gAqTL79GNA(footer);
            this.ShowBand(footer);
            this.gAqTL79GNA( .Header);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool thGTuh8Byf(GroupHeaderBand  )
        {
            if (  == null)
            {
                return false;
            }
            if ( .KeepWithData)
            {
                return true;
            }
            DataBand band =  .Bgt2fCLGsVy();
            return (((band.Header == null) || !band.Header.KeepWithData) ? ( .IsFirstRow && this.thGTuh8Byf( .Parent as GroupHeaderBand)) : true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TnhTqoQ2X3()
        {
            this.Report.Dictionary.Totals.tLhIEfkF6HK();
            this.f3at154Eco.Clear();
            this.kQssHOgAXU().MJAI2Ci1T0C();
            this.z9rTh9mRNu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TTisEZNH9v(GroupHeaderBand  , JMPZsHx1jvffoqciUqu  )
        {
            while (  != null)
            {
                 .Sbj2fsJx1ry();
                 .AbsRowNo = 0;
                 .RowNo = 0;
                  =  .NFvtRx8ydb(new JMPZsHx1jvffoqciUqu( ));
                 .g4JteZMEUt( .DataSource.CurrentRowNo);
                 .RowCount++;
                  =  .NestedGroup;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UIYT3bkbCr(BandBase  , BandBase  , float  , float  )
        {
            float curX = this.CurX;
            float curY = this.CurY;
            BandBase base2 = this.Lfysr1nYCI;
            this.CurX =  ;
            this.CurY =  ;
            try
            {
                this.Lfysr1nYCI =  ;
                this.ShowBand( );
            }
            finally
            {
                this.Lfysr1nYCI = base2;
                this.CurX = curX;
                this.CurY = curY;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Uwts3HZh0l(GroupHeaderBand  )
        {
            DataSourceBase dataSource =  .DataSource;
            if (dataSource != null)
            {
                 .xMt2fLKqsq2();
                this.DCRsG0H1ci(this.Duos9O8ZcU( ));
                 .D1p2fTf6tDH();
                dataSource.Prior();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v13TCEqLCp(BandBase  , bool  )
        {
            if ( .Visible)
            {
                if ( )
                {
                     .GetData();
                }
                this.QPKsDj28Zq( );
                 .CalcHeight();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v4OTw5nxHC()
        {
            foreach (Base base2 in this.Report.Dictionary.AllObjects)
            {
                if (base2 is DataComponentBase)
                {
                    (base2 as DataComponentBase).InitializeComponent();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private zGHoqGxnn8gIO380kE5 v7wspST2rQ(DataBand  , int  )
        {
            Dictionary<string, zGHoqGxnn8gIO380kE5> dictionary = new Dictionary<string, zGHoqGxnn8gIO380kE5>();
            Column column = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(this.Report.Dictionary,  .IdColumn);
            if (column == null)
            {
                return null;
            }
            Column column2 = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(this.Report.Dictionary,  .ParentIdColumn);
            if (column2 == null)
            {
                return null;
            }
            for (int i = 0; i <  ; i++)
            {
                string str2;
                object obj2 =  .DataSource[column];
                object obj3 =  .DataSource[column2];
                string key = ((obj2 == null) || (obj2 is DBNull)) ? "" : obj2.ToString();
                if (key == (((obj3 == null) || (obj3 is DBNull)) ? "" : obj3.ToString()))
                {
                    str2 = "";
                }
                zGHoqGxnn8gIO380kE5 ke = null;
                if (dictionary.ContainsKey(key))
                {
                    ke = dictionary[key];
                }
                else
                {
                    ke = new zGHoqGxnn8gIO380kE5();
                    dictionary.Add(key, ke);
                }
                ke.qm1tT6af1T =  .DataSource.CurrentRowNo;
                zGHoqGxnn8gIO380kE5 ke2 = null;
                if (dictionary.ContainsKey(str2))
                {
                    ke2 = dictionary[str2];
                }
                else
                {
                    ke2 = new zGHoqGxnn8gIO380kE5();
                    dictionary.Add(str2, ke2);
                }
                ke2.iuFtLyXqVA(ke);
                 .DataSource.Next();
            }
            zGHoqGxnn8gIO380kE5 ke3 = new zGHoqGxnn8gIO380kE5();
            foreach (zGHoqGxnn8gIO380kE5 ke4 in dictionary.Values)
            {
                if (ke4.gDZttxFw5b == null)
                {
                    foreach (zGHoqGxnn8gIO380kE5 ke5 in ke4.C3ctsRdyGD)
                    {
                        ke3.iuFtLyXqVA(ke5);
                    }
                }
            }
            return ke3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VFDTxXy7Xs()
        {
            this.arvtkGRuHM = new List<ilfsaKxSqrrUmHV79yb>();
            this.ACjt8R3SKU = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ViisUa4iPj(GroupHeaderBand  , JMPZsHx1jvffoqciUqu  )
        {
            while (  != null)
            {
                if ( .fG92ft6DXdf())
                {
                    this.TTisEZNH9v( ,  );
                    return;
                }
                  =  .NestedGroup;
                  =  .LCMtGFX1gl();
                 .RowCount++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vj8T1ebCvZ()
        {
            float num = this.fR7szVl5sO;
            foreach (BandBase base2 in this.qGAs6Ojk5k)
            {
                base2.Repeated = true;
                this.fR7szVl5sO = base2.SnZ2pnqEPel();
                this.ShowBand(base2);
                base2.Repeated = false;
            }
            this.fR7szVl5sO = num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void volsXIKxPn(BandCollection  )
        {
            for (int i = 0; i <  .Count; i++)
            {
                BandBase base2 =  [i];
                if (base2 is DataBand)
                {
                    this.Ku2Tz4NbUV(base2 as DataBand);
                }
                else if (base2 is GroupHeaderBand)
                {
                    this.Uwts3HZh0l(base2 as GroupHeaderBand);
                }
                if (this.Report.Aborted)
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Vqusih94eS()
        {
            this.ShowBand(this.GKpt5Ew4gv.PageFooter);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vr3TayIFd1(ReportPage  )
        {
            this.Al1swxMy4w(this.Report, (naNwBOG53MRmbMnp21a) 0);
            if (  == null)
            {
                this.E9dsnSVQ9W();
            }
            else
            {
                this.AwYs5ZaSB0( );
            }
            this.Al1swxMy4w(this.Report, (naNwBOG53MRmbMnp21a) 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vuTsZeEnVM(DataBand  , int  , bool  , bool  )
        {
            if ( .uor2aWBSaXa())
            {
                this.IPqsAqV8Dg( ,  );
            }
            else
            {
                bool flag = true;
                bool flag2 = false;
                 .RowNo = 0;
                 .IsFirstRow = false;
                 .IsLastRow = false;
                bool flag3 = ((  == 1) &&  ) &&  ;
                for (int i = 0; i <  ; i++)
                {
                    bool flag4 = i == (  - 1);
                    if (! .m592ajWd5hs())
                    {
                         .RowNo++;
                         .AbsRowNo++;
                         .IsFirstRow = flag;
                         .IsLastRow = flag4;
                        if (flag &&  )
                        {
                            this.BDmsWOiZiP( );
                        }
                        if (flag &&  .KeepTogether)
                        {
                            this.BDmsWOiZiP( );
                        }
                        if ( .KeepDetail)
                        {
                            this.BDmsWOiZiP( );
                        }
                        if (flag)
                        {
                            this.DPcsl66Z7L( );
                        }
                        if (flag4 && (  &&  .yYv2aE76Z8q()))
                        {
                            this.BDmsWOiZiP( );
                        }
                        if (flag)
                        {
                            this.Al1swxMy4w( , (naNwBOG53MRmbMnp21a) 8);
                        }
                        this.nwBs2ED83N( ,  );
                        if (flag && (  && !flag3))
                        {
                            this.EndKeep();
                        }
                        if (flag4 && (  &&  .yYv2aE76Z8q()))
                        {
                            this.eUhTJxHqdB( );
                        }
                        this.volsXIKxPn( .Bands);
                        this.hqIT7p9X3C( );
                        if ( .KeepDetail)
                        {
                            this.EndKeep();
                        }
                        flag = false;
                        flag2 = true;
                        if ( .Columns.Count > 1)
                        {
                            break;
                        }
                    }
                     .DataSource.Next();
                    if (this.Report.Aborted)
                    {
                        break;
                    }
                }
                ChildBand child =  .Child;
                if ((child != null) && (child.CompleteToNRows >  ))
                {
                    for (int j = 0; j < (child.CompleteToNRows -  ); j++)
                    {
                        child.RowNo = (  + j) + 1;
                        child.AbsRowNo = (  + j) + 1;
                        this.ShowBand(child);
                    }
                }
                if ((child != null) && (child.PrintIfDatabandEmpty &&  .pUe2abxb4ZF()))
                {
                    this.ShowBand(child);
                }
                if (flag2)
                {
                    this.Al1swxMy4w( , (naNwBOG53MRmbMnp21a) 9);
                    this.ytwskBJFJZ( );
                    if ( .KeepTogether)
                    {
                        this.EndKeep();
                    }
                    if ( )
                    {
                        this.EndKeep();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wdxTFxIylF()
        {
            for (int i = 0; i < this.Report.Pages.Count; i++)
            {
                ReportPage page = this.Report.Pages[i] as ReportPage;
                if (page != null)
                {
                    this.kQssHOgAXU().AddSourcePage(page);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wpUsTpcVwr()
        {
            if (Config.ReportSettings.ShowProgress)
            {
                string format = (!this.Report.DoublePass || !this.FirstPass) ? Res.Get("Messages,GeneratingPage") : Res.Get("Messages,GeneratingPageFirstPass");
                Config.ReportSettings.MoS236G2jHZ(this.Report, string.Format(format, this.CurPage + 1), this.CurPage + 1, this.TotalPages);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void wQ3sfDpHbR(xuWocDG1mhmuHCJkBKk value)
        {
            xuWocDG1mhmuHCJkBKk tcHtOqJjMA = this.TcHtOqJjMA;
            while (true)
            {
                xuWocDG1mhmuHCJkBKk comparand = tcHtOqJjMA;
                xuWocDG1mhmuHCJkBKk kk3 = comparand + value;
                tcHtOqJjMA = Interlocked.CompareExchange<xuWocDG1mhmuHCJkBKk>(ref this.TcHtOqJjMA, kk3, comparand);
                if (ReferenceEquals(tcHtOqJjMA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private BandBase wWaTURPWol(BandBase  )
        {
            BandBase base2 = Activator.CreateInstance( .GetType()) as BandBase;
            base2.Assign( );
            base2.SetReport(this.Report);
            base2.M4BMDHRdt(true);
            foreach (ReportComponentBase base3 in  .Objects)
            {
                ReportComponentBase base4 = Activator.CreateInstance(base3.GetType()) as ReportComponentBase;
                base4.AssignAll(base3);
                base2.Objects.Add(base4);
            }
            return base2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XE6sClPEAP(GroupHeaderBand  )
        {
             .AbsRowNo++;
             .RowNo++;
            if ( .ResetPageNumber && ( .FirstRowStartsNewPage || ( .RowNo > 1)))
            {
                this.ResetLogicalPageNumber();
            }
            if ( .KeepTogether)
            {
                this.BDmsWOiZiP( );
            }
            if ( .KeepWithData)
            {
                this.BDmsWOiZiP( .Bgt2fCLGsVy());
            }
            this.Al1swxMy4w( , (naNwBOG53MRmbMnp21a) 10);
            this.ShowBand( );
            if ( .RepeatOnEveryPage)
            {
                this.riaTNKWnVP( );
            }
            GroupFooterBand groupFooter =  .GroupFooter;
            if ((groupFooter != null) && groupFooter.RepeatOnEveryPage)
            {
                this.riaTNKWnVP(groupFooter);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xhPTWibP3k(BandBase  , bool  )
        {
            if (  != null)
            {
                bool flag1;
                BandBase base2 = this.qIxtI4mxb8;
                this.qIxtI4mxb8 =  ;
                ChildBand child =  .Child;
                if (((child == null) || ((  is DataBand) && (child.CompleteToNRows > 0))) || child.FillUnusedSpace)
                {
                    flag1 = false;
                }
                else
                {
                    flag1 = !(  is DataBand) || !child.PrintIfDatabandEmpty;
                }
                bool flag = flag1;
                if (flag &&  .KeepChild)
                {
                    this.BDmsWOiZiP( );
                }
                if (this.Lfysr1nYCI != null)
                {
                    this.kxsT9KEKIa( ,  );
                }
                else
                {
                    this.k5GTGbUYcA( ,  );
                }
                this.qm2Te3F0AJ( );
                if ( .Visible)
                {
                    this.si5sqwudwB( );
                }
                if (flag)
                {
                    this.ShowBand(child);
                    if ( .KeepChild)
                    {
                        this.EndKeep();
                    }
                }
                this.qIxtI4mxb8 = base2;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xlhsMthegD()
        {
            this.ShowBand(this.GKpt5Ew4gv.PageHeader);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void XVmsFOF0kj(Base  , XmlItem  )
        {
            TextObjectBase base2 =   as TextObjectBase;
            if ((base2 != null) && (base2.ProcessAt != ProcessAt.Default))
            {
                this.f3at154Eco.Add(new SN2jGoG8bNmCIyC3bys(base2,  ));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y2esgiEbkp(DataBand  , int  )
        {
            DataSourceBase dataSource =  .DataSource;
            int currentRowNo = dataSource.CurrentRowNo;
            bool flag = this.mWUTrM7jtI( );
            using (DataBand band = new DataBand())
            {
                band.SetReport(this.Report);
                int num2 = 0;
                for (int i = 0; i <  ; i++)
                {
                    bool flag2 = i == (  - 1);
                    dataSource.CurrentRowNo = i + currentRowNo;
                    if (num2 == 0)
                    {
                        band.Clear();
                        band.Assign( );
                        band.OutlineExpression = "";
                        band.Border = new Border();
                        band.Fill = new SolidFill();
                    }
                    this.UIYT3bkbCr( , band,  .Columns.Positions[num2], 0f);
                    this.SH8TiBOnKO( );
                    this.hqIT7p9X3C( );
                     .RowNo++;
                     .AbsRowNo++;
                    if (((num2 + 1) ==  .Columns.Count) || flag2)
                    {
                        num2 = 0;
                        if (flag2 && (flag &&  .yYv2aE76Z8q()))
                        {
                            this.BDmsWOiZiP(band);
                        }
                        this.xhPTWibP3k(band, false);
                        if (flag2 && (flag &&  .yYv2aE76Z8q()))
                        {
                            this.eUhTJxHqdB( );
                        }
                    }
                }
            }
            dataSource.CurrentRowNo = currentRowNo +  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Yg7TvESoif(bool  )
        {
            float num = this.fR7szVl5sO;
            for (int i = this.jZ6syBshvl.Count - 1; i >= 0; i--)
            {
                BandBase band = this.jZ6syBshvl[i];
                band.Repeated =  ;
                band.KbP2pADLrVB(false);
                this.fR7szVl5sO = band.SnZ2pnqEPel();
                this.ShowBand(band);
                band.Repeated = false;
                band.KbP2pADLrVB(true);
            }
            this.fR7szVl5sO = num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yT9sLbtLrp()
        {
            this.CurX = 0f;
            this.CurY = 0f;
            this.oe5t2WBcCY = 0;
            this.kQssHOgAXU().AddPage(this.GKpt5Ew4gv);
            this.qV3TS8dH0I();
            if (this.GKpt5Ew4gv.Overlay != null)
            {
                this.ShowBand(this.GKpt5Ew4gv.Overlay);
            }
            this.xlhsMthegD();
            this.Al1swxMy4w(this.GKpt5Ew4gv, (naNwBOG53MRmbMnp21a) 4);
            this.F2JtnFhDC9 = this.CurY;
            this.jpxsOW4HL7();
            this.wpUsTpcVwr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ytwskBJFJZ(DataBand  )
        {
             .DataSource.Prior();
            DataFooterBand footer =  .Footer;
            this.gAqTL79GNA(footer);
            this.ShowBand(footer);
            this.gAqTL79GNA( .Header);
             .DataSource.Next();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YZVsjBdr7a(GroupHeaderBand  )
        {
            this.Al1swxMy4w( , (naNwBOG53MRmbMnp21a) 11);
            DataSourceBase dataSource =  .Bgt2fCLGsVy().DataSource;
            dataSource.Prior();
            GroupFooterBand groupFooter =  .GroupFooter;
            if (groupFooter != null)
            {
                groupFooter.AbsRowNo++;
                groupFooter.RowNo++;
            }
            this.gAqTL79GNA(groupFooter);
            this.ShowBand(groupFooter);
            this.gAqTL79GNA( );
            dataSource.Next();
            this.hqIT7p9X3C( );
            if ( .KeepTogether)
            {
                this.EndKeep();
            }
            if ((groupFooter != null) && groupFooter.KeepWithData)
            {
                this.EndKeep();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void z9rTh9mRNu()
        {
            foreach (Base base2 in this.Report.Dictionary.AllObjects)
            {
                if (base2 is DataSourceBase)
                {
                    DataSourceBase base3 = base2 as DataSourceBase;
                    if (base3.RowCount > 0)
                    {
                        base3.First();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool znjs05CCdY()
        {
            bool flag;
            using (IEnumerator enumerator = this.Report.Pages.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        PageBase current = (PageBase) enumerator.Current;
                        if (!(current is DialogPage))
                        {
                            continue;
                        }
                        DialogPage page = current as DialogPage;
                        if (!page.Visible || this.mFWsmdoxLB(page))
                        {
                            continue;
                        }
                        flag = false;
                    }
                    else
                    {
                        return true;
                    }
                    break;
                }
            }
            return flag;
        }

        private FastReport.Report Report =>
            this.UH4scRskrw;

        public float CurX
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NFHsJOFapR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NFHsJOFapR = Converter.DecreasePrecision(value, 2);
        }

        public float CurY
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uQOtZbkQ7x;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uQOtZbkQ7x = Converter.DecreasePrecision(value, 2);
        }

        public int CurColumn =>
            this.oe5t2WBcCY;

        public int CurPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kQssHOgAXU().ChSI2fZo0UA();
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kQssHOgAXU().QYLI2QmZHCE(value);
        }

        public float PageWidth =>
            ((this.GKpt5Ew4gv.PaperWidth - this.GKpt5Ew4gv.LeftMargin) - this.GKpt5Ew4gv.RightMargin) * Units.Millimeters;

        public float PageHeight =>
            ((this.GKpt5Ew4gv.PaperHeight - this.GKpt5Ew4gv.TopMargin) - this.GKpt5Ew4gv.BottomMargin) * Units.Millimeters;

        public float PageFooterHeight =>
            this.ccjTKksU9c(this.GKpt5Ew4gv.PageFooter);

        public float ColumnFooterHeight =>
            this.ccjTKksU9c(this.GKpt5Ew4gv.ColumnFooter);

        public float FreeSpace =>
            Converter.DecreasePrecision((((this.PageHeight - this.PageFooterHeight) - this.ColumnFooterHeight) - this.GRGTty2xLC()) - this.CurY, 2);

        public int PageNo =>
            this.kRwTQNGgSR();

        public int TotalPages =>
            this.l8gTdG5U4H();

        public string PageN =>
            string.Format(Res.Get("Misc,PageN"), this.PageNo);

        public string PageNofM =>
            string.Format(Res.Get("Misc,PageNofM"), this.PageNo, this.TotalPages);

        public int RowNo =>
            (this.qIxtI4mxb8 == null) ? 0 : this.qIxtI4mxb8.RowNo;

        public int AbsRowNo =>
            (this.qIxtI4mxb8 == null) ? 0 : this.qIxtI4mxb8.AbsRowNo;

        public DateTime Date =>
            this.aWVtgufkkm;

        public bool FinalPass =>
            this.ChEtYDPPQH;

        public bool FirstPass =>
            !this.Report.DoublePass || !this.FinalPass;

        public int HierarchyLevel =>
            this.FTCtVgAc4o;

        public string HierarchyRowNo =>
            this.KxWtpXrEUw;

        private class ilfsaKxSqrrUmHV79yb
        {
            public int RvZtvTfSLK;
            public int aLmtN6APcR;
        }

        private class JMPZsHx1jvffoqciUqu
        {
            private GroupHeaderBand WtZtFr147O;
            private List<ReportEngine.JMPZsHx1jvffoqciUqu> M62tDEC5KW;
            private int BdTtqZaaMD;
            private int F5QtKSaHnB;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public JMPZsHx1jvffoqciUqu(GroupHeaderBand  )
            {
                this.WtZtFr147O =  ;
                this.M62tDEC5KW = new List<ReportEngine.JMPZsHx1jvffoqciUqu>();
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public List<ReportEngine.JMPZsHx1jvffoqciUqu> aqDtjYjsD4() => 
                this.M62tDEC5KW;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ReportEngine.JMPZsHx1jvffoqciUqu ERdtUCCJRq() => 
                (this.aqDtjYjsD4().Count == 0) ? null : this.aqDtjYjsD4()[0];

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void g4JteZMEUt(int  )
            {
                this.BdTtqZaaMD =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ReportEngine.JMPZsHx1jvffoqciUqu LCMtGFX1gl() => 
                (this.aqDtjYjsD4().Count == 0) ? null : this.aqDtjYjsD4()[this.aqDtjYjsD4().Count - 1];

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ReportEngine.JMPZsHx1jvffoqciUqu NFvtRx8ydb(ReportEngine.JMPZsHx1jvffoqciUqu  )
            {
                this.aqDtjYjsD4().Add( );
                return  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public int z11tWnDcLc() => 
                this.BdTtqZaaMD;

            public GroupHeaderBand Band =>
                this.WtZtFr147O;

            public int RowCount
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => 
                    this.F5QtKSaHnB;
                [MethodImpl(MethodImplOptions.NoInlining)]
                set => 
                    this.F5QtKSaHnB = value;
            }
        }

        private class zGHoqGxnn8gIO380kE5
        {
            public int qm1tT6af1T;
            public List<ReportEngine.zGHoqGxnn8gIO380kE5> C3ctsRdyGD = new List<ReportEngine.zGHoqGxnn8gIO380kE5>();
            public ReportEngine.zGHoqGxnn8gIO380kE5 gDZttxFw5b;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void iuFtLyXqVA(ReportEngine.zGHoqGxnn8gIO380kE5  )
            {
                this.C3ctsRdyGD.Add( );
                 .gDZttxFw5b = this;
            }
        }
    }
}

