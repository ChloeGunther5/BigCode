namespace G5x16hdUvTsuQ17Nnc3
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class rXRNIgdMkBKpCkG2fuC : TypeConverter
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
            FloatCollection floats = new FloatCollection();
            foreach (string str in (  as string).Split(new char[] { ',' }))
            {
                floats.Add((float) Converter.FromString(typeof(float), str));
            }
            return floats;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  )
        {
            if (!(  == typeof(string)))
            {
                return base.ConvertTo( ,  ,  ,  );
            }
            if (  == null)
            {
                return "";
            }
            string str = "";
            foreach (float num in   as FloatCollection)
            {
                str = str + Converter.ToString(num) + ",";
            }
            if (str.Length > 0)
            {
                str = str.Remove(str.Length - 1);
            }
            return str;
        }
    }
}

