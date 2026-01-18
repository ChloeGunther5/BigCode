namespace lmb5ZnqVOgWWlyoge4T
{
    using FastReport.Map;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class ajNJ42q5lXA0qTZREAA : TypeConverter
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
            ShapeSpatialData data = new ShapeSpatialData();
            data.lBZ20r35U2r((string)  );
            return data;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  )
        {
            if (!(  == typeof(string)))
            {
                return base.ConvertTo( ,  ,  ,  );
            }
            ShapeSpatialData data =   as ShapeSpatialData;
            return ((data != null) ? data.Sdw20us3aq2() : "");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext  , object  , Attribute[]  ) => 
            TypeDescriptor.GetProperties( ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetPropertiesSupported(ITypeDescriptorContext  ) => 
            true;
    }
}

