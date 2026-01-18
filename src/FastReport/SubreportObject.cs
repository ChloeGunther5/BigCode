namespace FastReport
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using lHHM4kRN9lrIc1Zh7pX;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using yMFovyJjiFL2ynEsNfy;

    public class SubreportObject : ReportComponentBase
    {
        private FastReport.ReportPage Dr0vCgLM31;
        private bool Tpkvjh5ICU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SubreportObject()
        {
            this.Fill = new SolidFill(SystemColors.Control);
            base.FlagUseBorder = false;
            base.FlagUseFill = false;
            base.FlagPreviewVisible = false;
            base.SetFlags(Flags.CanCopy, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            SubreportObject obj2 = source as SubreportObject;
            this.PrintOnParent = obj2.PrintOnParent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            if (this.ReportPage != null)
            {
                this.ReportPage.Dispose();
                base.Report.Designer.C6h2Suf5Zbw(base.Report.Pages.IndexOf(base.Page) + 1);
            }
            this.ReportPage = null;
            base.Delete();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            Graphics graphics = e.Graphics;
            RectangleF layoutRectangle = new RectangleF((this.AbsLeft + 20f) * e.ScaleX, (this.AbsTop + 2f) * e.ScaleY, (this.Width - 20f) * e.ScaleX, (this.Height - 2f) * e.ScaleY);
            graphics.DrawImage(Res.GetImage(0x68), (int) (((int) (this.AbsLeft * e.ScaleX)) + 2), (int) (((int) (this.AbsTop * e.ScaleY)) + 2));
            graphics.DrawString(this.Name, FNF0rwJJ4ldsuMELpeu.zbAISGfteaM(), Brushes.Black, layoutRectangle);
            base.DrawMarkers(e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new VZM8mnRX2VZEOcqS0uj(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnAfterInsert(InsertFrom source)
        {
            this.ReportPage = new FastReport.ReportPage();
            base.Report.Pages.Add(this.ReportPage);
            this.ReportPage.SetDefaults();
            this.ReportPage.ReportTitle.Dispose();
            this.ReportPage.PageHeader.Dispose();
            this.ReportPage.PageFooter.Dispose();
            this.ReportPage.CreateUniqueName();
            this.Dr0vCgLM31.PageName = this.Name;
            base.Report.Designer.C6h2Suf5Zbw(base.Report.Pages.Count);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            SubreportObject diffObject = writer.DiffObject as SubreportObject;
            base.Serialize(writer);
            writer.WriteRef("ReportPage", this.ReportPage);
            if (this.PrintOnParent != diffObject.PrintOnParent)
            {
                writer.WriteBool("PrintOnParent", this.PrintOnParent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetName(string value)
        {
            base.SetName(value);
            if (base.IsDesigning && (this.ReportPage != null))
            {
                this.ReportPage.PageName = this.Name;
                base.Report.Designer.C6h2Suf5Zbw(base.Report.Pages.IndexOf(base.Page) + 1);
            }
        }

        [Editor(typeof(ljSjeaJ3VRDhm3bRy7q), typeof(UITypeEditor)), TypeConverter(typeof(ComponentRefConverter))]
        public FastReport.ReportPage ReportPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Dr0vCgLM31;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.Dr0vCgLM31 != null)
                {
                    this.Dr0vCgLM31.Subreport = null;
                }
                if (value != null)
                {
                    value.Subreport = this;
                    value.PageName = this.Name;
                }
                this.Dr0vCgLM31 = value;
            }
        }

        [DefaultValue(false), Category("Behavior")]
        public bool PrintOnParent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Tpkvjh5ICU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Tpkvjh5ICU = value;
        }

        [Browsable(false)]
        public bool Printable =>
            base.Printable;

        [Browsable(false)]
        public bool Exportable =>
            base.Exportable;

        [Browsable(false)]
        public override FastReport.Border Border
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Border;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Border = value;
        }

        [Browsable(false)]
        public override FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Fill;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Fill = value;
        }

        [Browsable(false)]
        public System.Windows.Forms.Cursor Cursor =>
            base.Cursor;

        [Browsable(false)]
        public FastReport.Hyperlink Hyperlink =>
            base.Hyperlink;

        [Browsable(false)]
        public bool CanGrow =>
            base.CanGrow;

        [Browsable(false)]
        public bool CanShrink =>
            base.CanShrink;

        [Browsable(false)]
        public string Style =>
            base.Style;

        [Browsable(false)]
        public string BeforePrintEvent =>
            base.BeforePrintEvent;

        [Browsable(false)]
        public string AfterPrintEvent =>
            base.AfterPrintEvent;

        [Browsable(false)]
        public string ClickEvent =>
            base.ClickEvent;
    }
}

