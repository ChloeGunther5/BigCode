namespace PVTuSjPY8hRbBB7Blxb
{
    using FastReport.Utils;
    using NsBvDvq9yqqmlar8hD0;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class OuLRV9PODtloBJEc3Kr : TypeConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertFrom(ITypeDescriptorContext  , Type  ) => 
            !(  == typeof(string)) ? base.CanConvertFrom( ,  ) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertTo(ITypeDescriptorContext  , Type  ) => 
            !(  == typeof(string)) ? base.CanConvertTo( ,  ) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertFrom(ITypeDescriptorContext  , CultureInfo  , object  )
        {
            if (!(  is string))
            {
                return base.ConvertFrom( ,  ,  );
            }
            float num = Converter.StringToFloat((string)  , true);
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    num *= 1f;
                    break;

                case PageUnits.Centimeters:
                    num *= 10f;
                    break;

                case PageUnits.Inches:
                    num *= 25.4f;
                    break;

                case PageUnits.HundrethsOfInch:
                    num *= 0.254f;
                    break;

                default:
                    break;
            }
            return Converter.DecreasePrecision(num, 2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  )
        {
            if (!(  == typeof(string)))
            {
                return base.ConvertTo( ,  ,  ,  );
            }
            float num = (float)  ;
            string str = "";
            int precision = 2;
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    num /= 1f;
                    str = Res.Get("Misc,ShortUnitsMm");
                    break;

                case PageUnits.Centimeters:
                    num /= 10f;
                    str = Res.Get("Misc,ShortUnitsCm");
                    break;

                case PageUnits.Inches:
                    num /= 25.4f;
                    str = Res.Get("Misc,ShortUnitsIn");
                    precision = 3;
                    break;

                case PageUnits.HundrethsOfInch:
                    num /= 0.254f;
                    str = Res.Get("Misc,ShortUnitsHi");
                    precision = 1;
                    break;

                default:
                    break;
            }
            return (Converter.DecreasePrecision(num, precision).ToString() + " " + str);
        }
    }
}

