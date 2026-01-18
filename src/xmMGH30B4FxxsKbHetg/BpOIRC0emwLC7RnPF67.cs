namespace xmMGH30B4FxxsKbHetg
{
    using FastReport;
    using FastReport.Data;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    internal class BpOIRC0emwLC7RnPF67 : TypeConverter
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
                    return waqwZJPTj7IgHv4T2gk.ctv2NQQHT7t(report.Dictionary, (string)  );
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  ) => 
            !(  == typeof(string)) ? base.ConvertTo( ,  ,  ,  ) : ((  != null) ? (  as DataSourceBase).xtKhMU1j9b() : "");
    }
}

