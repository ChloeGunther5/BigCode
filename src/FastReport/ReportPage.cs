namespace FastReport
{
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using HnPHPTFBk6M5FDeE0yb;
    using mZS4nTHnHlKQgjQhPe0;
    using NsBvDvq9yqqmlar8hD0;
    using PVTuSjPY8hRbBB7Blxb;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class ReportPage : PageBase, IHasEditor, IParent
    {
        private float aB7Iq8pp4nf = 210f;
        private float YkiIq5SPkEl = 297f;
        private int NPgIqnMaMAs;
        private bool NnxIqXV8PBO;
        private float r9lIqMuIc49 = 10f;
        private float P0UIqiRgsoq = 10f;
        private float yFnIqSyYnHQ = 10f;
        private float Hq6Iq7HC1NV = 10f;
        private int AUKIq4hKgru = 7;
        private int NZ3Iq1dReXh = 7;
        private System.Drawing.Printing.Duplex e6yIqOZA02S = System.Drawing.Printing.Duplex.Default;
        private bool A81IqvZoiG9;
        private PageColumns AW1IqNGJY1N;
        private FloatCollection KIEIqLfWU5F;
        private FastReport.Border hMtIqTxmmNt;
        private FillBase fmWIqsjab53;
        private FastReport.Watermark uL9IqtvNt8l;
        private bool eQ6IqRsaPFF;
        private string HfuIqCQg1Yk;
        private bool iKgIqj5xr9d;
        private bool WOUIqE9H9QC;
        private bool qJ5IqUYHM2F;
        private bool fKNIq92x0pO;
        private bool qe2IqGvpHdw;
        private SubreportObject LZbIq3cM8Ro;
        private PageHeaderBand iaPIqW2QcEj;
        private ReportTitleBand AeKIqeK7XPO;
        private ColumnHeaderBand z5qIqbtOAme;
        private BandCollection poLIqwYnjI6;
        private ReportSummaryBand GmqIqhmEstR;
        private ColumnFooterBand x8rIqFRdMVl;
        private PageFooterBand oFCIqD3Z1Y4;
        private OverlayBand OMZIqqarXDk;
        private string nMIIqKRtTSy;
        private string DDrIqa9Glo0;
        private string TCOIqmq1ULy;
        private EventHandler J6PIq0ecxAM;
        private EventHandler sYDIqPqnxoL;
        private EventHandler ceHIqHGupZS;

        public event EventHandler FinishPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler sYDIqPqnxoL = this.sYDIqPqnxoL;
                while (true)
                {
                    EventHandler comparand = sYDIqPqnxoL;
                    EventHandler handler3 = comparand + value;
                    sYDIqPqnxoL = Interlocked.CompareExchange<EventHandler>(ref this.sYDIqPqnxoL, handler3, comparand);
                    if (ReferenceEquals(sYDIqPqnxoL, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler sYDIqPqnxoL = this.sYDIqPqnxoL;
                while (true)
                {
                    EventHandler comparand = sYDIqPqnxoL;
                    EventHandler handler3 = comparand - value;
                    sYDIqPqnxoL = Interlocked.CompareExchange<EventHandler>(ref this.sYDIqPqnxoL, handler3, comparand);
                    if (ReferenceEquals(sYDIqPqnxoL, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ManualBuild
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler ceHIqHGupZS = this.ceHIqHGupZS;
                while (true)
                {
                    EventHandler comparand = ceHIqHGupZS;
                    EventHandler handler3 = comparand + value;
                    ceHIqHGupZS = Interlocked.CompareExchange<EventHandler>(ref this.ceHIqHGupZS, handler3, comparand);
                    if (ReferenceEquals(ceHIqHGupZS, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler ceHIqHGupZS = this.ceHIqHGupZS;
                while (true)
                {
                    EventHandler comparand = ceHIqHGupZS;
                    EventHandler handler3 = comparand - value;
                    ceHIqHGupZS = Interlocked.CompareExchange<EventHandler>(ref this.ceHIqHGupZS, handler3, comparand);
                    if (ReferenceEquals(ceHIqHGupZS, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler StartPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.J6PIq0ecxAM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.J6PIq0ecxAM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.J6PIq0ecxAM;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.J6PIq0ecxAM, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportPage()
        {
            this.poLIqwYnjI6 = new BandCollection(this);
            this.KIEIqLfWU5F = new FloatCollection();
            this.AW1IqNGJY1N = new PageColumns(this);
            this.hMtIqTxmmNt = new FastReport.Border();
            this.fmWIqsjab53 = new SolidFill(SystemColors.Window);
            this.uL9IqtvNt8l = new FastReport.Watermark();
            this.eQ6IqRsaPFF = true;
            this.nMIIqKRtTSy = "";
            this.DDrIqa9Glo0 = "";
            this.TCOIqmq1ULy = "";
            base.BaseName = "Page";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ADBIqoxdTKq(FRPaintEventArgs  )
        {
            try
            {
                base.Iv3XF2xKH(true);
                base.DM5nZXCln(false);
                this.Draw( );
            }
            finally
            {
                base.Iv3XF2xKH(false);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void AddChild(Base child)
        {
            if (base.IsRunning)
            {
                this.poLIqwYnjI6.Add(child as BandBase);
            }
            else
            {
                if (child is PageHeaderBand)
                {
                    this.PageHeader = child as PageHeaderBand;
                }
                if (child is ReportTitleBand)
                {
                    this.ReportTitle = child as ReportTitleBand;
                }
                if (child is ColumnHeaderBand)
                {
                    this.ColumnHeader = child as ColumnHeaderBand;
                }
                if ((child is DataBand) || (child is GroupHeaderBand))
                {
                    this.poLIqwYnjI6.Add(child as BandBase);
                }
                if (child is ReportSummaryBand)
                {
                    this.ReportSummary = child as ReportSummaryBand;
                }
                if (child is ColumnFooterBand)
                {
                    this.ColumnFooter = child as ColumnFooterBand;
                }
                if (child is PageFooterBand)
                {
                    this.PageFooter = child as PageFooterBand;
                }
                if (child is OverlayBand)
                {
                    this.Overlay = child as OverlayBand;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ReportPage page = source as ReportPage;
            this.Landscape = page.Landscape;
            this.PaperWidth = page.PaperWidth;
            this.PaperHeight = page.PaperHeight;
            this.RawPaperSize = page.RawPaperSize;
            this.LeftMargin = page.LeftMargin;
            this.TopMargin = page.TopMargin;
            this.RightMargin = page.RightMargin;
            this.BottomMargin = page.BottomMargin;
            this.MirrorMargins = page.MirrorMargins;
            this.FirstPageSource = page.FirstPageSource;
            this.OtherPagesSource = page.OtherPagesSource;
            this.Duplex = page.Duplex;
            this.Columns.Assign(page.Columns);
            this.Guides.Assign(page.Guides);
            this.Border = page.Border.Clone();
            this.Fill = page.Fill.Clone();
            this.Watermark.Assign(page.Watermark);
            this.TitleBeforeHeader = page.TitleBeforeHeader;
            this.OutlineExpression = page.OutlineExpression;
            this.PrintOnPreviousPage = page.PrintOnPreviousPage;
            this.ResetPageNumber = page.ResetPageNumber;
            this.ExtraDesignWidth = page.ExtraDesignWidth;
            this.BackPage = page.BackPage;
            this.StartOnOddPage = page.StartOnOddPage;
            this.StartPageEvent = page.StartPageEvent;
            this.FinishPageEvent = page.FinishPageEvent;
            this.ManualBuildEvent = page.ManualBuildEvent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool aSWIqITDYy5() => 
            !(this.Fill is SolidFill) || ((this.Fill as SolidFill).Color != SystemColors.Window);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Bm5IqA0aCa0()
        {
            foreach (Base base2 in base.AllObjects)
            {
                if (base2 is ReportComponentBase)
                {
                    (base2 as ReportComponentBase).FinalizeComponent();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool CanContain(Base child) => 
            !base.IsRunning ? ((child is PageHeaderBand) || ((child is ReportTitleBand) || ((child is ColumnHeaderBand) || ((child is DataBand) || ((child is GroupHeaderBand) || ((child is ColumnFooterBand) || ((child is ReportSummaryBand) || ((child is PageFooterBand) || (child is OverlayBand))))))))) : (child is BandBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Watermark.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            if (!base.IsDesigning)
            {
                Graphics graphics = e.Graphics;
                RectangleF ef = new RectangleF(0f, 0f, (this.PaperWidth * Units.Millimeters) - (1f / e.ScaleX), (this.PaperHeight * Units.Millimeters) - (1f / e.ScaleY));
                RectangleF rect = new RectangleF(this.LeftMargin * Units.Millimeters, this.TopMargin * Units.Millimeters, ((this.PaperWidth - this.LeftMargin) - this.RightMargin) * Units.Millimeters, ((this.PaperHeight - this.TopMargin) - this.BottomMargin) * Units.Millimeters);
                this.W9jIqgPx2eb(e, ef);
                this.Border.Draw(e, rect);
                if (this.Watermark.Enabled)
                {
                    if (!this.Watermark.ShowImageOnTop)
                    {
                        this.Watermark.qwX22fd3AV9(e, ef, base.Report, base.IsPrinting);
                    }
                    if (!this.Watermark.ShowTextOnTop)
                    {
                        this.Watermark.dOR22QY6Opw(e, ef, base.Report, base.IsPrinting);
                    }
                }
                graphics.TranslateTransform((float) ((int) Math.Round((double) ((this.LeftMargin * Units.Millimeters) * e.ScaleX))), (float) ((int) Math.Round((double) ((this.TopMargin * Units.Millimeters) * e.ScaleY))));
                try
                {
                    foreach (Base base2 in base.AllObjects)
                    {
                        if ((base2 is ReportComponentBase) && base2.HasFlag(Flags.CanDraw))
                        {
                            ReportComponentBase base3 = base2 as ReportComponentBase;
                            if (!base.IsPrinting)
                            {
                                if (!base3.IsVisible(e))
                                {
                                    continue;
                                }
                            }
                            else if (!base3.Printable)
                            {
                                continue;
                            }
                            base3.DM5nZXCln(false);
                            base3.Iv3XF2xKH(base.IsPrinting);
                            base3.Draw(e);
                            base3.Iv3XF2xKH(false);
                        }
                    }
                }
                finally
                {
                    float num;
                    float num2;
                    graphics.TranslateTransform(-num, -num2);
                }
                if (this.Watermark.Enabled)
                {
                    if (this.Watermark.ShowImageOnTop)
                    {
                        this.Watermark.qwX22fd3AV9(e, ef, base.Report, base.IsPrinting);
                    }
                    if (this.Watermark.ShowTextOnTop)
                    {
                        this.Watermark.dOR22QY6Opw(e, ef, base.Report, base.IsPrinting);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawSelection(FRPaintEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void ExtractMacros()
        {
            this.Watermark.Text = base.ExtractDefaultMacros(this.Watermark.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool fyYIq2YZTlG() => 
            !this.Border.Equals(new FastReport.Border());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void GetChildObjects(ObjectCollection list)
        {
            if (this.TitleBeforeHeader)
            {
                list.Add(this.AeKIqeK7XPO);
                list.Add(this.iaPIqW2QcEj);
            }
            else
            {
                list.Add(this.iaPIqW2QcEj);
                list.Add(this.AeKIqeK7XPO);
            }
            list.Add(this.z5qIqbtOAme);
            foreach (BandBase base2 in this.poLIqwYnjI6)
            {
                list.Add(base2);
            }
            list.Add(this.GmqIqhmEstR);
            list.Add(this.x8rIqFRdMVl);
            list.Add(this.oFCIqD3Z1Y4);
            list.Add(this.OMZIqqarXDk);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual int GetChildOrder(Base child) => 
            this.poLIqwYnjI6.IndexOf(child as BandBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            if (!string.IsNullOrEmpty(this.OutlineExpression))
            {
                list.Add(this.OutlineExpression);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetPageDesignerType() => 
            typeof(k90lmsFeeEX6VpLmpu7);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseHover(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseMove(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (pMqXJjHSXVZ9OsDvYko yko = new pMqXJjHSXVZ9OsDvYko())
            {
                yko.Page = this;
                return (yko.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnFinishPage(EventArgs e)
        {
            if (this.sYDIqPqnxoL != null)
            {
                this.sYDIqPqnxoL(this, e);
            }
            base.InvokeEvent(this.FinishPageEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnManualBuild(EventArgs e)
        {
            if (this.ceHIqHGupZS != null)
            {
                this.ceHIqHGupZS(this, e);
            }
            base.InvokeEvent(this.ManualBuildEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnStartPage(EventArgs e)
        {
            if (this.J6PIq0ecxAM != null)
            {
                this.J6PIq0ecxAM(this, e);
            }
            base.InvokeEvent(this.StartPageEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RemoveChild(Base child)
        {
            if (base.IsRunning)
            {
                this.poLIqwYnjI6.Remove(child as BandBase);
            }
            else
            {
                if ((child is PageHeaderBand) && ReferenceEquals(this.iaPIqW2QcEj, child as PageHeaderBand))
                {
                    this.PageHeader = null;
                }
                if ((child is ReportTitleBand) && ReferenceEquals(this.AeKIqeK7XPO, child as ReportTitleBand))
                {
                    this.ReportTitle = null;
                }
                if ((child is ColumnHeaderBand) && ReferenceEquals(this.z5qIqbtOAme, child as ColumnHeaderBand))
                {
                    this.ColumnHeader = null;
                }
                if ((child is DataBand) || (child is GroupHeaderBand))
                {
                    this.poLIqwYnjI6.Remove(child as BandBase);
                }
                if ((child is ReportSummaryBand) && ReferenceEquals(this.GmqIqhmEstR, child as ReportSummaryBand))
                {
                    this.ReportSummary = null;
                }
                if ((child is ColumnFooterBand) && ReferenceEquals(this.x8rIqFRdMVl, child as ColumnFooterBand))
                {
                    this.ColumnFooter = null;
                }
                if ((child is PageFooterBand) && ReferenceEquals(this.oFCIqD3Z1Y4, child as PageFooterBand))
                {
                    this.PageFooter = null;
                }
                if ((child is OverlayBand) && ReferenceEquals(this.OMZIqqarXDk, child as OverlayBand))
                {
                    this.Overlay = null;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ReportPage diffObject = writer.DiffObject as ReportPage;
            base.Serialize(writer);
            if (this.Landscape != diffObject.Landscape)
            {
                writer.WriteBool("Landscape", this.Landscape);
            }
            if (base.FloatDiff(this.PaperWidth, diffObject.PaperWidth))
            {
                writer.WriteFloat("PaperWidth", this.PaperWidth);
            }
            if (base.FloatDiff(this.PaperHeight, diffObject.PaperHeight))
            {
                writer.WriteFloat("PaperHeight", this.PaperHeight);
            }
            if (this.RawPaperSize != diffObject.RawPaperSize)
            {
                writer.WriteInt("RawPaperSize", this.RawPaperSize);
            }
            if (base.FloatDiff(this.LeftMargin, diffObject.LeftMargin))
            {
                writer.WriteFloat("LeftMargin", this.LeftMargin);
            }
            if (base.FloatDiff(this.TopMargin, diffObject.TopMargin))
            {
                writer.WriteFloat("TopMargin", this.TopMargin);
            }
            if (base.FloatDiff(this.RightMargin, diffObject.RightMargin))
            {
                writer.WriteFloat("RightMargin", this.RightMargin);
            }
            if (base.FloatDiff(this.BottomMargin, diffObject.BottomMargin))
            {
                writer.WriteFloat("BottomMargin", this.BottomMargin);
            }
            if (this.MirrorMargins != diffObject.MirrorMargins)
            {
                writer.WriteBool("MirrorMargins", this.MirrorMargins);
            }
            if (this.FirstPageSource != diffObject.FirstPageSource)
            {
                writer.WriteInt("FirstPageSource", this.FirstPageSource);
            }
            if (this.OtherPagesSource != diffObject.OtherPagesSource)
            {
                writer.WriteInt("OtherPagesSource", this.OtherPagesSource);
            }
            if (this.Duplex != diffObject.Duplex)
            {
                writer.WriteValue("Duplex", this.Duplex);
            }
            this.Columns.yWxFXBtrlP(writer, diffObject.Columns);
            if (this.Guides.Count > 0)
            {
                writer.WriteValue("Guides", this.Guides);
            }
            this.Border.Serialize(writer, "Border", diffObject.Border);
            this.Fill.Serialize(writer, "Fill", diffObject.Fill);
            this.Watermark.Serialize(writer, "Watermark", diffObject.Watermark);
            if (this.TitleBeforeHeader != diffObject.TitleBeforeHeader)
            {
                writer.WriteBool("TitleBeforeHeader", this.TitleBeforeHeader);
            }
            if (this.OutlineExpression != diffObject.OutlineExpression)
            {
                writer.WriteStr("OutlineExpression", this.OutlineExpression);
            }
            if (this.PrintOnPreviousPage != diffObject.PrintOnPreviousPage)
            {
                writer.WriteBool("PrintOnPreviousPage", this.PrintOnPreviousPage);
            }
            if (this.ResetPageNumber != diffObject.ResetPageNumber)
            {
                writer.WriteBool("ResetPageNumber", this.ResetPageNumber);
            }
            if (this.ExtraDesignWidth != diffObject.ExtraDesignWidth)
            {
                writer.WriteBool("ExtraDesignWidth", this.ExtraDesignWidth);
            }
            if (this.StartOnOddPage != diffObject.StartOnOddPage)
            {
                writer.WriteBool("StartOnOddPage", this.StartOnOddPage);
            }
            if (this.BackPage != diffObject.BackPage)
            {
                writer.WriteBool("BackPage", this.BackPage);
            }
            if (this.StartPageEvent != diffObject.StartPageEvent)
            {
                writer.WriteStr("StartPageEvent", this.StartPageEvent);
            }
            if (this.FinishPageEvent != diffObject.FinishPageEvent)
            {
                writer.WriteStr("FinishPageEvent", this.FinishPageEvent);
            }
            if (this.ManualBuildEvent != diffObject.ManualBuildEvent)
            {
                writer.WriteStr("ManualBuildEvent", this.ManualBuildEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetChildOrder(Base child, int order)
        {
            if (order > this.poLIqwYnjI6.Count)
            {
                order = this.poLIqwYnjI6.Count;
            }
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
            {
                if (zOrder <= order)
                {
                    order--;
                }
                this.poLIqwYnjI6.Remove(child as BandBase);
                this.poLIqwYnjI6.Insert(order, child as BandBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetDefaults()
        {
            switch (Config.ReportSettings.DefaultPaperSize)
            {
                case DefaultPaperSize.A4:
                    this.PaperWidth = 210f;
                    this.PaperHeight = 297f;
                    break;

                case DefaultPaperSize.Letter:
                    this.PaperWidth = 215.9f;
                    this.PaperHeight = 279.4f;
                    break;

                default:
                    break;
            }
            float num = Units.Millimeters * 10f;
            if ((gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Inches) || (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.HundrethsOfInch))
            {
                num = Units.Inches * 0.4f;
            }
            this.ReportTitle = new ReportTitleBand();
            this.ReportTitle.CreateUniqueName();
            this.ReportTitle.Height = num;
            this.PageHeader = new PageHeaderBand();
            this.PageHeader.CreateUniqueName();
            this.PageHeader.Height = num * 0.75f;
            DataBand band = new DataBand();
            this.Bands.Add(band);
            band.CreateUniqueName();
            band.Height = num * 2f;
            this.PageFooter = new PageFooterBand();
            this.PageFooter.CreateUniqueName();
            this.PageFooter.Height = num * 0.5f;
            base.SetDefaults();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void sw7IqVBpTnp(FRPaintEventArgs  , int  , CharacterRange  )
        {
            Graphics graphics =  .Graphics;
            float dx = (this.LeftMargin * Units.Millimeters) *  .ScaleX;
            float dy = (this.TopMargin * Units.Millimeters) *  .ScaleY;
            ObjectCollection allObjects = base.AllObjects;
            if ((  >= 0) || (  < allObjects.Count))
            {
                ISearchable searchable = allObjects[ ] as ISearchable;
                if (searchable != null)
                {
                    graphics.TranslateTransform(dx, dy);
                    try
                    {
                        searchable.DrawSearchHighlight( ,  );
                    }
                    finally
                    {
                        graphics.TranslateTransform(-dx, -dy);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal unsafe ReportComponentBase vjlIqpVjqUt(PointF  )
        {
            PointF* tfPtr1 = & ;
            tfPtr1.X -= this.LeftMargin * Units.Millimeters;
            PointF* tfPtr2 = & ;
            tfPtr2.Y -= this.TopMargin * Units.Millimeters;
            ObjectCollection allObjects = base.AllObjects;
            for (int i = allObjects.Count - 1; i >= 0; i--)
            {
                ReportComponentBase base2 = allObjects[i] as ReportComponentBase;
                if ((base2 != null) && base2.PointInObject( ))
                {
                    return base2;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void W9jIqgPx2eb(FRPaintEventArgs  , RectangleF  )
        {
            RectangleF* efPtr1 = & ;
            efPtr1.Width *=  .ScaleX;
            RectangleF* efPtr2 = & ;
            efPtr2.Height *=  .ScaleY;
            Brush brush = null;
            brush = !(this.Fill is SolidFill) ? this.Fill.CreateBrush( ) :  .Cache.GetBrush((this.Fill as SolidFill).Color);
             .Graphics.FillRectangle(brush,  .Left,  .Top,  .Width,  .Height);
            if (!(this.Fill is SolidFill))
            {
                brush.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool WgZIql92HnA() => 
            !string.IsNullOrEmpty(this.TCOIqmq1ULy) || !ReferenceEquals(this.ceHIqHGupZS, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void YokIqYLWKyW()
        {
            foreach (Base base2 in base.AllObjects)
            {
                if (base2 is ReportComponentBase)
                {
                    (base2 as ReportComponentBase).InitializeComponent();
                }
            }
        }

        [TypeConverter(typeof(OuLRV9PODtloBJEc3Kr)), Category("Paper")]
        public float PaperWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aB7Iq8pp4nf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aB7Iq8pp4nf = value;
        }

        [TypeConverter(typeof(OuLRV9PODtloBJEc3Kr)), Category("Paper")]
        public float PaperHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YkiIq5SPkEl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YkiIq5SPkEl = value;
        }

        [Category("Paper"), DefaultValue(0)]
        public int RawPaperSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NPgIqnMaMAs;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NPgIqnMaMAs = value;
        }

        [DefaultValue(false), Category("Paper")]
        public bool Landscape
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NnxIqXV8PBO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.NnxIqXV8PBO != value)
                {
                    float num = this.aB7Iq8pp4nf;
                    this.aB7Iq8pp4nf = this.YkiIq5SPkEl;
                    this.YkiIq5SPkEl = num;
                    float num2 = this.r9lIqMuIc49;
                    float yFnIqSyYnHQ = this.yFnIqSyYnHQ;
                    float num4 = this.P0UIqiRgsoq;
                    float num5 = this.Hq6Iq7HC1NV;
                    if (value)
                    {
                        this.r9lIqMuIc49 = num4;
                        this.yFnIqSyYnHQ = num5;
                        this.P0UIqiRgsoq = yFnIqSyYnHQ;
                        this.Hq6Iq7HC1NV = num2;
                    }
                    else
                    {
                        this.r9lIqMuIc49 = num5;
                        this.yFnIqSyYnHQ = num4;
                        this.P0UIqiRgsoq = num2;
                        this.Hq6Iq7HC1NV = yFnIqSyYnHQ;
                    }
                }
                this.NnxIqXV8PBO = value;
            }
        }

        [Category("Paper"), TypeConverter(typeof(OuLRV9PODtloBJEc3Kr))]
        public float LeftMargin
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.r9lIqMuIc49;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.r9lIqMuIc49 = value;
        }

        [Category("Paper"), TypeConverter(typeof(OuLRV9PODtloBJEc3Kr))]
        public float TopMargin
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.P0UIqiRgsoq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.P0UIqiRgsoq = value;
        }

        [Category("Paper"), TypeConverter(typeof(OuLRV9PODtloBJEc3Kr))]
        public float RightMargin
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yFnIqSyYnHQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yFnIqSyYnHQ = value;
        }

        [TypeConverter(typeof(OuLRV9PODtloBJEc3Kr)), Category("Paper")]
        public float BottomMargin
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Hq6Iq7HC1NV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Hq6Iq7HC1NV = value;
        }

        [Category("Print"), DefaultValue(7)]
        public int FirstPageSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.AUKIq4hKgru;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.AUKIq4hKgru = value;
        }

        [Category("Print"), DefaultValue(7)]
        public int OtherPagesSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NZ3Iq1dReXh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NZ3Iq1dReXh = value;
        }

        [Category("Print"), DefaultValue(-1)]
        public System.Drawing.Printing.Duplex Duplex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.e6yIqOZA02S;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.e6yIqOZA02S = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool MirrorMargins
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.A81IqvZoiG9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.A81IqvZoiG9 = value;
        }

        [Category("Appearance")]
        public PageColumns Columns =>
            this.AW1IqNGJY1N;

        [Category("Appearance")]
        public FastReport.Border Border
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hMtIqTxmmNt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hMtIqTxmmNt = value;
        }

        [Editor(typeof(FillEditor), typeof(UITypeEditor)), Category("Appearance")]
        public FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fmWIqsjab53;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Fill");
                }
                this.fmWIqsjab53 = value;
            }
        }

        [Category("Appearance")]
        public FastReport.Watermark Watermark
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uL9IqtvNt8l;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(this.uL9IqtvNt8l, value) && (this.uL9IqtvNt8l != null))
                {
                    this.uL9IqtvNt8l.Dispose();
                }
                this.uL9IqtvNt8l = value;
            }
        }

        [DefaultValue(true), Category("Behavior")]
        public bool TitleBeforeHeader
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eQ6IqRsaPFF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eQ6IqRsaPFF = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string OutlineExpression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HfuIqCQg1Yk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HfuIqCQg1Yk = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool PrintOnPreviousPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iKgIqj5xr9d;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iKgIqj5xr9d = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool ResetPageNumber
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WOUIqE9H9QC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WOUIqE9H9QC = value;
        }

        [DefaultValue(false), Category("Design")]
        public bool ExtraDesignWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qJ5IqUYHM2F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qJ5IqUYHM2F = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool StartOnOddPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fKNIq92x0pO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fKNIq92x0pO = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool BackPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qe2IqGvpHdw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qe2IqGvpHdw = value;
        }

        [Browsable(false)]
        public ReportTitleBand ReportTitle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.AeKIqeK7XPO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.AeKIqeK7XPO, value);
                this.AeKIqeK7XPO = value;
            }
        }

        [Browsable(false)]
        public ReportSummaryBand ReportSummary
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GmqIqhmEstR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.GmqIqhmEstR, value);
                this.GmqIqhmEstR = value;
            }
        }

        [Browsable(false)]
        public PageHeaderBand PageHeader
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iaPIqW2QcEj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.iaPIqW2QcEj, value);
                this.iaPIqW2QcEj = value;
            }
        }

        [Browsable(false)]
        public PageFooterBand PageFooter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oFCIqD3Z1Y4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.oFCIqD3Z1Y4, value);
                this.oFCIqD3Z1Y4 = value;
            }
        }

        [Browsable(false)]
        public ColumnHeaderBand ColumnHeader
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.z5qIqbtOAme;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.z5qIqbtOAme, value);
                this.z5qIqbtOAme = value;
            }
        }

        [Browsable(false)]
        public ColumnFooterBand ColumnFooter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.x8rIqFRdMVl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.x8rIqFRdMVl, value);
                this.x8rIqFRdMVl = value;
            }
        }

        [Browsable(false)]
        public OverlayBand Overlay
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OMZIqqarXDk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.OMZIqqarXDk, value);
                this.OMZIqqarXDk = value;
            }
        }

        [Browsable(false)]
        public BandCollection Bands =>
            this.poLIqwYnjI6;

        [Browsable(false)]
        public FloatCollection Guides
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KIEIqLfWU5F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KIEIqLfWU5F = value;
        }

        [Browsable(false)]
        public SubreportObject Subreport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LZbIq3cM8Ro;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.LZbIq3cM8Ro = value;
        }

        [Category("Build")]
        public string StartPageEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nMIIqKRtTSy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nMIIqKRtTSy = value;
        }

        [Category("Build")]
        public string FinishPageEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DDrIqa9Glo0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DDrIqa9Glo0 = value;
        }

        [Category("Build")]
        public string ManualBuildEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TCOIqmq1ULy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TCOIqmq1ULy = value;
        }

        [Browsable(false)]
        public override float Left
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Left;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Left = value;
        }

        [Browsable(false)]
        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Top;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Top = value;
        }

        [Browsable(false)]
        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Width = value;
        }

        [Browsable(false)]
        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Height = value;
        }

        public override SizeF SnapSize =>
            new SizeF(gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize, gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize);

        [Browsable(false)]
        public bool IsImperialUnitsUsed =>
            (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Inches) || (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.HundrethsOfInch);
    }
}

