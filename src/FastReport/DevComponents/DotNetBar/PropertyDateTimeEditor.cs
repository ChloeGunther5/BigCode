namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.Editors;
    using FastReport.DevComponents.Editors.DateTimeAdv;
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class PropertyDateTimeEditor : PropertyValueEditor
    {
        public eDateTimePickerFormat Format;
        public string CustomFormat;
        public bool AllowEmptyState;
        public bool ShowDropDownButton;
        public DateTime MinDate;
        public DateTime MaxDate;

        public PropertyDateTimeEditor();
        public PropertyDateTimeEditor(eDateTimePickerFormat format);
        public PropertyDateTimeEditor(string customFormat);
        public PropertyDateTimeEditor(eDateTimePickerFormat format, bool allowEmptyState);
        public PropertyDateTimeEditor(DateTime minDate, DateTime maxDate);
        public PropertyDateTimeEditor(string customFormat, bool allowEmptyState);
        public PropertyDateTimeEditor(eDateTimePickerFormat format, DateTime minDate, DateTime maxDate);
        public PropertyDateTimeEditor(eDateTimePickerFormat format, string customFormat, bool allowEmptyState, bool showDropDownButton, DateTime minDate, DateTime maxDate);
        public override IPropertyValueEditor CreateEditor(PropertyDescriptor propertyDescriptor, object targetObject);

        private class DateTimeValueEditor : DateTimeInput, IPropertyValueEditor
        {
            private EventHandler EditValueChanged;

            public event EventHandler EditValueChanged;

            public void FocusEditor();
            private void OnEditValueChanged(EventArgs e);
            protected override void OnValueChanged(EventArgs e);

            public Font EditorFont { get; set; }

            public bool IsEditorFocused { get; }

            public object EditValue { get; set; }
        }
    }
}

