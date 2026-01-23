namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;

    internal class TextBoxAutoCompleteSourceConverter : EnumConverter
    {
        public TextBoxAutoCompleteSourceConverter(Type type);
        public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context);
    }
}

