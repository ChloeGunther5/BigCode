namespace FastReport.Format
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public class CurrencyFormat : FormatBase
    {
        private bool U3EI1KbnUvP;
        private int Hi3I1aJ3m4b;
        private string jN0I1mMD8BO;
        private string RnBI10fwWcS;
        private string gTsI1P9lLxc;
        private int gU1I1HN47Pn;
        private int MeqI1xt3Pqo;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CurrencyFormat()
        {
            this.UseLocale = true;
            this.DecimalDigits = 2;
            this.DecimalSeparator = ".";
            this.GroupSeparator = ",";
            this.CurrencySymbol = "$";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE() => 
            this.FormatValue(-12345);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone() => 
            new CurrencyFormat { 
                UseLocale = this.UseLocale,
                DecimalDigits = this.DecimalDigits,
                DecimalSeparator = this.DecimalSeparator,
                GroupSeparator = this.GroupSeparator,
                CurrencySymbol = this.CurrencySymbol,
                PositivePattern = this.PositivePattern,
                NegativePattern = this.NegativePattern
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            CurrencyFormat format = obj as CurrencyFormat;
            return ((format != null) && ((this.UseLocale == format.UseLocale) && ((this.DecimalDigits == format.DecimalDigits) && ((this.DecimalSeparator == format.DecimalSeparator) && ((this.GroupSeparator == format.GroupSeparator) && ((this.CurrencySymbol == format.CurrencySymbol) && ((this.PositivePattern == format.PositivePattern) && (this.NegativePattern == format.NegativePattern))))))));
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
                return $"{value:c}";
            }
            object[] args = new object[] { value };
            return string.Format(this.WUOI1qUH4mg(), "{0:c}", args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, FormatBase format)
        {
            base.Serialize(writer, prefix, format);
            CurrencyFormat format2 = format as CurrencyFormat;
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
                if ((format2 == null) || (this.CurrencySymbol != format2.CurrencySymbol))
                {
                    writer.WriteStr(prefix + "CurrencySymbol", this.CurrencySymbol);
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

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal NumberFormatInfo WUOI1qUH4mg()
        {
            if (this.UseLocale)
            {
                return NumberFormatInfo.CurrentInfo;
            }
            return new NumberFormatInfo { 
                CurrencyDecimalDigits = this.DecimalDigits,
                CurrencyDecimalSeparator = this.DecimalSeparator,
                CurrencyGroupSizes = new int[] { 3 },
                CurrencyGroupSeparator = this.GroupSeparator,
                CurrencySymbol = this.CurrencySymbol,
                CurrencyPositivePattern = this.PositivePattern,
                CurrencyNegativePattern = this.NegativePattern
            };
        }

        [DefaultValue(true)]
        public bool UseLocale
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U3EI1KbnUvP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U3EI1KbnUvP = value;
        }

        [DefaultValue(2)]
        public int DecimalDigits
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Hi3I1aJ3m4b;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Hi3I1aJ3m4b = value;
        }

        public string DecimalSeparator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jN0I1mMD8BO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jN0I1mMD8BO = value;
        }

        public string GroupSeparator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RnBI10fwWcS;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RnBI10fwWcS = value;
        }

        public string CurrencySymbol
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gTsI1P9lLxc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gTsI1P9lLxc = value;
        }

        [DefaultValue(0)]
        public int PositivePattern
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gU1I1HN47Pn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gU1I1HN47Pn = value;
        }

        [DefaultValue(0)]
        public int NegativePattern
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MeqI1xt3Pqo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MeqI1xt3Pqo = value;
        }
    }
}

