namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.Windows.Forms;

    public class TreeConvertEventArgs : ConvertEventArgs
    {
        private object _ListItem;
        private string _FieldName;

        public TreeConvertEventArgs(object value, Type desiredType, object listItem, string fieldName);

        public object ListItem { get; }

        public string FieldName { get; }
    }
}

