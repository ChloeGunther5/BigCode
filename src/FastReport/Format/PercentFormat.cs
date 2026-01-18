namespace FastReport.Format
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public class PercentFormat : FormatBase
    {
        private bool xHMIIjkmuNs;
        private int sDpIIE2socm;
        private string gQcIIUiusdP;
        private string UDqII9xGCbI;
        private string K0YIIGHGbC0;
        private int BljII3f4JI3;
        private int nIpIIWPPAnZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PercentFormat()
        {
            this.UseLocale = true;
            this.DecimalDigits = 2;
            this.DecimalSeparator = ".";
            this.GroupSeparator = ",";
            this.PercentSymbol = "%";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE() => 
            this.FormatValue(1.23f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone() => 
            new PercentFormat { 
                UseLocale = this.UseLocale,
                DecimalDigits = this.DecimalDigits,
                DecimalSeparator = this.DecimalSeparator,
                GroupSeparator = this.GroupSeparator,
                PercentSymbol = this.PercentSymbol,
                PositivePattern = this.PositivePattern,
                NegativePattern = this.NegativePattern
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            PercentFormat format = obj as PercentFormat;
            return ((format != null) && ((this.UseLocale == format.UseLocale) && ((this.DecimalDigits == format.DecimalDigits) && ((this.DecimalSeparator == format.DecimalSeparator) && ((this.GroupSeparator == format.GroupSeparator) && ((this.PercentSymbol == format.PercentSymbol) && ((this.PositivePattern == format.PositivePattern) && (this.NegativePattern == format.NegativePattern))))))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string FormatValue(object value)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            if (this.UseLocale)
            {
                return $"{value:p}";
            }
            NumberFormatInfo provider = new NumberFormatInfo {
                PercentDecimalDigits = this.DecimalDigits,
                PercentDecimalSeparator = this.DecimalSeparator,
                PercentGroupSizes = new int[] { 3 },
                PercentGroupSeparator = this.GroupSeparator,
                PercentSymbol = this.PercentSymbol,
                PercentPositivePattern = this.PositivePattern,
                PercentNegativePattern = this.NegativePattern
            };
            object[] args = new object[] { value };
            return string.Format(provider, "{0:p}", args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, FormatBase format)
        {
            base.Serialize(writer, prefix, format);
            PercentFormat format2 = format as PercentFormat;
            if ((format2 == null) || (this.UseLocale != format2.UseLocale))
            {
                writer.WriteBool(prefix + "UseLocale", this.UseLocale);
            }
            if (!this.UseLocale)
            {
                if ((format2 == null) || (this.DecimalDigits != format2.DecimalDigits))
                {
                    writer.WriteInt(prefix + "DecimalDigits", this.DecimalDigits);
                }
                if ((format2 == null) || (this.DecimalSeparator != format2.DecimalSeparator))
                {
                    writer.WriteStr(prefix + "DecimalSeparator", this.DecimalSeparator);
                }
                if ((format2 == null) || (this.GroupSeparator != format2.GroupSeparator))
                {
                    writer.WriteStr(prefix + "GroupSeparator", this.GroupSeparator);
                }
                if ((format2 == null) || (this.PercentSymbol != format2.PercentSymbol))
                {
                    writer.WriteStr(prefix + "PercentSymbol", this.PercentSymbol);
                }
                if ((format2 == null) || (this.PositivePattern != format2.PositivePattern))
                {
                    writer.WriteInt(prefix + "PositivePattern", this.PositivePattern);
                }
                if ((format2 == null) || (this.NegativePattern != format2.NegativePattern))
                {
                    writer.WriteInt(prefix + "NegativePattern", this.NegativePattern);
                }
            }
        }

        [DefaultValue(true)]
        public bool UseLocale
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xHMIIjkmuNs;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xHMIIjkmuNs = value;
        }

        [DefaultValue(2)]
        public int DecimalDigits
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sDpIIE2socm;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sDpIIE2socm = value;
        }

        public string DecimalSeparator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gQcIIUiusdP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gQcIIUiusdP = value;
        }

        public string GroupSeparator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UDqII9xGCbI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UDqII9xGCbI = value;
        }

        public string PercentSymbol
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.K0YIIGHGbC0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.K0YIIGHGbC0 = value;
        }

        [DefaultValue(0)]
        public int PositivePattern
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BljII3f4JI3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BljII3f4JI3 = value;
        }

        [DefaultValue(0)]
        public int NegativePattern
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nIpIIWPPAnZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nIpIIWPPAnZ = value;
        }
    }
}

