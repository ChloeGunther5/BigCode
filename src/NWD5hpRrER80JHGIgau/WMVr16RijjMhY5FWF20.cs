namespace NWD5hpRrER80JHGIgau
{
    using System;
    using System.ComponentModel;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;

    internal class WMVr16RijjMhY5FWF20 : StringConverter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext  ) => 
            new TypeConverter.StandardValuesCollection(PrinterSettings.InstalledPrinters);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext  ) => 
            false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool GetStandardValuesSupported(ITypeDescriptorContext  ) => 
            true;
    }
}

