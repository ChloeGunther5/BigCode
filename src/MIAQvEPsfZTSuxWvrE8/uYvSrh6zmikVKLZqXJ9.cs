namespace MIAQvEPsfZTSuxWvrE8
{
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class uYvSrh6zmikVKLZqXJ9 : TypeConverter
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
            FillBase base2 = null;
            string str2 = (string)  ;
            if (str2 != null)
            {
                if (str2 == "Solid")
                {
                    base2 = new SolidFill();
                }
                else if (str2 == "LinearGradient")
                {
                    base2 = new LinearGradientFill();
                }
                else if (str2 == "PathGradient")
                {
                    base2 = new PathGradientFill();
                }
                else if (str2 == "Hatch")
                {
                    base2 = new HatchFill();
                }
                else if (str2 == "Glass")
                {
                    base2 = new GlassFill();
                }
            }
            return base2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  )
        {
            if (!(  == typeof(string)))
            {
                return base.ConvertTo( ,  ,  ,  );
            }
            FillBase base2 =   as FillBase;
            return ((base2 != null) ? base2.Name : "");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext  , object  , Attribute[]  ) => 
            TypeDescriptor.GetProperties( ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetPropertiesSupported(ITypeDescriptorContext  ) => 
            true;
    }
}

