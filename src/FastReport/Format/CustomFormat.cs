namespace FastReport.Format
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class CustomFormat : FormatBase
    {
        private string KRb2moIKwfe;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CustomFormat()
        {
            this.Format = "G";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone() => 
            new CustomFormat { Format = this.Format };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            CustomFormat format = obj as CustomFormat;
            return ((format != null) && (this.Format == format.Format));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string FormatValue(object value)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            return string.Format("{0:" + this.Format + "}", value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, FormatBase format)
        {
            base.Serialize(writer, prefix, format);
            CustomFormat format2 = format as CustomFormat;
            if ((format2 == null) || (this.Format != format2.Format))
            {
                writer.WriteStr(prefix + "Format", this.Format);
            }
        }

        public string Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KRb2moIKwfe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KRb2moIKwfe = value;
        }
    }
}

