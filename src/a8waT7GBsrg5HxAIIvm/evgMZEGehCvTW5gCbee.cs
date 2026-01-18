namespace a8waT7GBsrg5HxAIIvm
{
    using FastReport.Barcode;
    using jk9JCEWEYuQTqAPlfXM;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class evgMZEGehCvTW5gCbee : TypeConverter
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
            Type type = fX3jFhWZvaZoFmgpUtb.LZJI6XLOV22((string)  );
            return ((type == null) ? null : Activator.CreateInstance(type));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  )
        {
            if (!(  == typeof(string)))
            {
                return base.ConvertTo( ,  ,  ,  );
            }
            BarcodeBase base2 =   as BarcodeBase;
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

