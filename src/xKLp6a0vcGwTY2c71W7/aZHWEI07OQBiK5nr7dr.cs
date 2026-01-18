namespace xKLp6a0vcGwTY2c71W7
{
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    internal class aZHWEI07OQBiK5nr7dr : TypeConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertFrom(ITypeDescriptorContext  , Type  ) => 
            !(  == typeof(string)) ? base.CanConvertFrom( ,  ) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanConvertTo(ITypeDescriptorContext  , Type  ) => 
            !(  == typeof(string)) ? base.CanConvertTo( ,  ) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertFrom(ITypeDescriptorContext  , CultureInfo  , object  ) => 
            !(  is string) ? base.ConvertFrom( ,  ,  ) : ((string)  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object ConvertTo(ITypeDescriptorContext  , CultureInfo  , object  , Type  ) => 
            !(  == typeof(string)) ? base.ConvertTo( ,  ,  ,  ) : ((  != null) ? ((string)  ) : "");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext  )
        {
            if ((  != null) && ( .Instance != null))
            {
                Base instance = null;
                if ( .Instance is Base)
                {
                    instance =  .Instance as Base;
                }
                else if ( .Instance is object[])
                {
                    instance = ((object[])  .Instance)[0] as Base;
                }
                Report report = instance.Report;
                if (report.Designer.Restrictions.DontEditCode)
                {
                    return base.GetStandardValues( );
                }
                report.Designer.hAp27oTompN().IlF2Vh7kYZT();
                string name =  .PropertyDescriptor.Name.Replace("Event", "");
                EventInfo info = instance.GetType().GetEvent(name);
                string str2 =  .PropertyDescriptor.GetValue( .Instance) as string;
                if ((str2 != null) && (str2 != ""))
                {
                    report.RdWgMqf6b8O().DNujmlZcj7j(str2);
                }
                else
                {
                    string str3 = instance.Name + "_" + name;
                    if (report.RdWgMqf6b8O().oXxjmnDuISb(info.EventHandlerType, str3))
                    {
                         .PropertyDescriptor.SetValue( .Instance, str3);
                        report.Designer.SetModified(null, "Change");
                        report.RdWgMqf6b8O().Editor.Focus();
                    }
                }
            }
            return base.GetStandardValues( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext  ) => 
            false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetStandardValuesSupported(ITypeDescriptorContext  ) => 
            true;
    }
}

