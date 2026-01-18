namespace FastReport.Matrix
{
    using FastReport;
    using FastReport.Table;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class MatrixHeaderDescriptor : MatrixDescriptor
    {
        private SortOrder U9xIEpfTIva;
        private bool tBZIEY9DG23;
        private bool kV2IEA85GZg;
        private bool WiTIElxrTuE;
        private bool ck9IEkcKZ8R;
        private TableColumn tCEIE8SLnlN;
        private TableRow camIE5yFnVb;
        private TableCell CUAIEnIW4JX;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixHeaderDescriptor() : this("", SortOrder.Ascending, true)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixHeaderDescriptor(string expression) : this(expression, SortOrder.Ascending, true)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixHeaderDescriptor(string expression, bool totals) : this(expression, SortOrder.Ascending, totals)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixHeaderDescriptor(string expression, SortOrder sort, bool totals)
        {
            base.Expression = expression;
            this.U9xIEpfTIva = sort;
            this.tBZIEY9DG23 = totals;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(MatrixDescriptor source)
        {
            base.Assign(source);
            MatrixHeaderDescriptor descriptor = source as MatrixHeaderDescriptor;
            if (descriptor != null)
            {
                this.Sort = descriptor.Sort;
                this.Totals = descriptor.Totals;
                this.TotalsFirst = descriptor.TotalsFirst;
                this.PageBreak = descriptor.PageBreak;
                this.SuppressTotals = descriptor.SuppressTotals;
                this.TemplateTotalCell = descriptor.TemplateTotalCell;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MatrixHeaderDescriptor diffObject = writer.DiffObject as MatrixHeaderDescriptor;
            base.Serialize(writer);
            writer.ItemName = "Header";
            if (this.Sort != diffObject.Sort)
            {
                writer.WriteValue("Sort", this.Sort);
            }
            if (this.Totals != diffObject.Totals)
            {
                writer.WriteBool("Totals", this.Totals);
            }
            if (this.TotalsFirst != diffObject.TotalsFirst)
            {
                writer.WriteBool("TotalsFirst", this.TotalsFirst);
            }
            if (this.PageBreak != diffObject.PageBreak)
            {
                writer.WriteBool("PageBreak", this.PageBreak);
            }
            if (this.SuppressTotals != diffObject.SuppressTotals)
            {
                writer.WriteBool("SuppressTotals", this.SuppressTotals);
            }
        }

        public SortOrder Sort
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U9xIEpfTIva;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U9xIEpfTIva = value;
        }

        public bool Totals
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tBZIEY9DG23;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tBZIEY9DG23 = value;
        }

        public bool TotalsFirst
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kV2IEA85GZg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kV2IEA85GZg = value;
        }

        public bool PageBreak
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WiTIElxrTuE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WiTIElxrTuE = value;
        }

        public bool SuppressTotals
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ck9IEkcKZ8R;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ck9IEkcKZ8R = value;
        }

        public TableColumn TemplateTotalColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tCEIE8SLnlN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tCEIE8SLnlN = value;
        }

        public TableRow TemplateTotalRow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.camIE5yFnVb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.camIE5yFnVb = value;
        }

        public TableCell TemplateTotalCell
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CUAIEnIW4JX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CUAIEnIW4JX = value;
        }
    }
}

