namespace FastReport
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class BandColumns
    {
        private int unuIQF5ff4X;
        private float a0vIQDWG718;
        private ColumnLayout eTAIQqBkHQF;
        private int eXKIQKmpHR4;
        private DataBand OxfIQaLQr0q;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BandColumns(DataBand band)
        {
            this.OxfIQaLQr0q = band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(BandColumns source)
        {
            this.Count = source.Count;
            this.Width = source.Width;
            this.Layout = source.Layout;
            this.MinRowCount = source.MinRowCount;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float JZQIQbwq1Nk()
        {
            ReportPage page = this.OxfIQaLQr0q.Page as ReportPage;
            return (((this.Width != 0f) || (page == null)) ? this.Width : ((((page.PaperWidth - page.LeftMargin) - page.RightMargin) * Units.Millimeters) / ((this.Count == 0) ? ((float) 1) : ((float) this.Count))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void YA8IQe6MDaf(FRWriter  , BandColumns  )
        {
            if (this.Count !=  .Count)
            {
                 .WriteInt("Columns.Count", this.Count);
            }
            if (this.Width !=  .Width)
            {
                 .WriteFloat("Columns.Width", this.Width);
            }
            if (this.Layout !=  .Layout)
            {
                 .WriteValue("Columns.Layout", this.Layout);
            }
            if (this.MinRowCount !=  .MinRowCount)
            {
                 .WriteInt("Columns.MinRowCount", this.MinRowCount);
            }
        }

        [DefaultValue(0)]
        public int Count
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.unuIQF5ff4X;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Count", "Value must be >= 0");
                }
                this.unuIQF5ff4X = value;
            }
        }

        [DefaultValue((float) 0f), TypeConverter(typeof(UnitsConverter))]
        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a0vIQDWG718;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.a0vIQDWG718 = value;
        }

        [DefaultValue(0)]
        public ColumnLayout Layout
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eTAIQqBkHQF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eTAIQqBkHQF = value;
        }

        [DefaultValue(0)]
        public int MinRowCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eXKIQKmpHR4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eXKIQKmpHR4 = value;
        }

        internal FloatCollection Positions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                FloatCollection floats = new FloatCollection();
                float num = this.JZQIQbwq1Nk();
                for (int i = 0; i < this.Count; i++)
                {
                    floats.Add(i * num);
                }
                return floats;
            }
        }
    }
}

