namespace FastReport.TypeConverters
{
    using FastReport.Utils;
    using NsBvDvq9yqqmlar8hD0;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public class UnitsConverter : TypeConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) => 
            !(sourceType == typeof(string)) ? base.CanConvertFrom(context, sourceType) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => 
            !(destinationType == typeof(string)) ? base.CanConvertTo(context, destinationType) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (!(value is string))
            {
                return base.ConvertFrom(context, culture, value);
            }
            float num = Converter.StringToFloat((string) value, true);
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    num *= Units.Millimeters;
                    break;

                case PageUnits.Centimeters:
                    num *= Units.Centimeters;
                    break;

                case PageUnits.Inches:
                    num *= Units.Inches;
                    break;

                case PageUnits.HundrethsOfInch:
                    num *= Units.HundrethsOfInch;
                    break;

                default:
                    break;
            }
            return Converter.DecreasePrecision(num, 2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (!(destinationType == typeof(string)))
            {
                return base.ConvertTo(context, culture, value, destinationType);
            }
            float num = (float) value;
            string str = "";
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    num /= Units.Millimeters;
                    str = Res.Get("Misc,ShortUnitsMm");
                    break;

                case PageUnits.Centimeters:
                    num /= Units.Centimeters;
                    str = Res.Get("Misc,ShortUnitsCm");
                    break;

                case PageUnits.Inches:
                    num /= Units.Inches;
                    str = Res.Get("Misc,ShortUnitsIn");
                    break;

                case PageUnits.HundrethsOfInch:
                    num /= Units.HundrethsOfInch;
                    str = Res.Get("Misc,ShortUnitsHi");
                    break;

                default:
                    break;
            }
            return (Converter.DecreasePrecision(num, 2).ToString() + " " + str);
        }
    }
}

