namespace FastReport.Format
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class BooleanFormat : FormatBase
    {
        private string gm7IIeGSAgN;
        private string ufeIIbvwCwR;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BooleanFormat()
        {
            this.FalseText = "False";
            this.TrueText = "True";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE() => 
            this.FormatValue(false);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone() => 
            new BooleanFormat { 
                FalseText = this.FalseText,
                TrueText = this.TrueText
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            BooleanFormat format = obj as BooleanFormat;
            return ((format != null) && ((this.FalseText == format.FalseText) && (this.TrueText == format.TrueText)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string FormatValue(object value)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            return ((!(value as bool) || ((bool) value)) ? ((!(value as bool) || !((bool) value)) ? value.ToString() : this.TrueText) : this.FalseText);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, FormatBase format)
        {
            base.Serialize(writer, prefix, format);
            BooleanFormat format2 = format as BooleanFormat;
            if ((format2 == null) || (this.TrueText != format2.TrueText))
            {
                writer.WriteStr(prefix + "TrueText", this.TrueText);
            }
            if ((format2 == null) || (this.FalseText != format2.FalseText))
            {
                writer.WriteStr(prefix + "FalseText", this.FalseText);
            }
        }

        public string FalseText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gm7IIeGSAgN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gm7IIeGSAgN = value;
        }

        public string TrueText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ufeIIbvwCwR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ufeIIbvwCwR = value;
        }
    }
}

