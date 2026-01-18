namespace FastReport
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using PVTuSjPY8hRbBB7Blxb;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class PageColumns
    {
        private int HCeFMucotv;
        private float eB7FiThHej;
        private FloatCollection BpPFS8lWXB;
        private ReportPage K0aF7gUVhX;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PageColumns(ReportPage page)
        {
            this.K0aF7gUVhX = page;
            this.BpPFS8lWXB = new FloatCollection();
            this.Count = 1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool aBgFnmtelF() => 
            this.Count > 1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(PageColumns source)
        {
            this.Count = source.Count;
            this.Width = source.Width;
            this.Positions.Assign(source.Positions);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool rZtF5hxr4b() => 
            this.Count > 1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void yWxFXBtrlP(FRWriter  , PageColumns  )
        {
            if (this.Count !=  .Count)
            {
                 .WriteInt("Columns.Count", this.Count);
            }
            if (this.Count > 1)
            {
                 .WriteFloat("Columns.Width", this.Width);
                 .WriteValue("Columns.Positions", this.Positions);
            }
        }

        [DefaultValue(1)]
        public int Count
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HCeFMucotv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("Count", "Value must be greather than 0");
                }
                this.HCeFMucotv = value;
                this.eB7FiThHej = ((this.K0aF7gUVhX.PaperWidth - this.K0aF7gUVhX.LeftMargin) - this.K0aF7gUVhX.RightMargin) / ((float) this.HCeFMucotv);
                this.BpPFS8lWXB.Clear();
                for (int i = 0; i < this.HCeFMucotv; i++)
                {
                    this.BpPFS8lWXB.Add(i * this.Width);
                }
            }
        }

        [TypeConverter(typeof(OuLRV9PODtloBJEc3Kr))]
        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eB7FiThHej;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eB7FiThHej = value;
        }

        public FloatCollection Positions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BpPFS8lWXB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BpPFS8lWXB = value;
        }
    }
}

