namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    public class DataConvertEventArgs : ConvertEventArgs
    {
        private object _DataItem;
        private string _FieldName;

        public DataConvertEventArgs(object value, Type desiredType, object dataItem, string fieldName);

        public object DataItem { get; }

        public string FieldName { get; }
    }
}

