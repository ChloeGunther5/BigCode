namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Globalization;

    internal class FormatHelper
    {
        private static Type stringType;
        private static Type checkStateType;
        private static Type booleanType;

        static FormatHelper();
        private static object ChangeType(object value, Type type, IFormatProvider formatInfo);
        internal static object FormatObject(object value, Type targetType, TypeConverter sourceConverter, TypeConverter targetConverter, string formatString, IFormatProvider formatInfo, object formattedNullValue, object dataSourceNullValue);
        private static object FormatObjectInternal(object value, Type targetType, TypeConverter sourceConverter, TypeConverter targetConverter, string formatString, IFormatProvider formatInfo, object formattedNullValue);
        private static string GetCantConvertMessage(object value, Type targetType);
        private static CultureInfo GetFormatterCulture(IFormatProvider formatInfo);
        internal static bool IsNullData(object value, object dataSourceNullValue);
        private static TypeConverter NullableUnwrap(TypeConverter typeConverter);
        private static Type NullableUnwrap(Type type);
        internal static object NullData(Type type, object dataSourceNullValue);
    }
}

