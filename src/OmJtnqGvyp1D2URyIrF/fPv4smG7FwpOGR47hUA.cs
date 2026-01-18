namespace OmJtnqGvyp1D2URyIrF
{
    using FastReport;
    using FastReport.Data;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class fPv4smG7FwpOGR47hUA : TypeConverter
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
            if ((  != null) && (( .Instance != null) && !string.IsNullOrEmpty((string)  )))
            {
                Report report = ( .Instance as ComponentBase).Report;
                if (report != null)
                {
                    return report.Dictionary.Relations.FindByAlias((string)  );
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  ) => 
            !(  == typeof(string)) ? base.ConvertTo( ,  ,  ,  ) : ((  != null) ? (  as Relation).Alias : "");
    }
}

