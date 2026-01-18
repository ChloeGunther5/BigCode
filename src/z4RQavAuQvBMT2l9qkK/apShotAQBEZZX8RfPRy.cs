namespace z4RQavAuQvBMT2l9qkK
{
    using FastReport.Data;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class apShotAQBEZZX8RfPRy : TypeConverter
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
            if ((  != null) && (( .Instance is CommandParameter) && (  is string)))
            {
                Type enumType = ( .Instance as CommandParameter).TmwgVH9JoAW();
                if (enumType != null)
                {
                    return (int) Enum.Parse(enumType, (string)  );
                }
            }
            return base.ConvertFrom( ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  )
        {
            if ((  != null) && (( .Instance is CommandParameter) && (  == typeof(string))))
            {
                Type enumType = ( .Instance as CommandParameter).TmwgVH9JoAW();
                if (enumType != null)
                {
                    return Enum.Format(enumType,  , "G");
                }
            }
            return base.ConvertTo( ,  ,  ,  );
        }
    }
}

