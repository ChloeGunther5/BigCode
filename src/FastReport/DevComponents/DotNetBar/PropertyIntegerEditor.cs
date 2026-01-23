namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class PropertyIntegerEditor : PropertyValueEditor
    {
        public bool ShowUpDownButton;
        public string DisplayFormat;
        public int MinValue;
        public int MaxValue;
        public bool AllowEmptyState;

        public PropertyIntegerEditor();
        public PropertyIntegerEditor(bool showUpDownButton);
        public PropertyIntegerEditor(bool showUpDownButton, string displayFormat);
        public PropertyIntegerEditor(int minValue, int maxValue);
        public PropertyIntegerEditor(bool showUpDownButton, int minValue, int maxValue);
        public PropertyIntegerEditor(bool showUpDownButton, string displayFormat, int minValue, int maxValue);
        public override IPropertyValueEditor CreateEditor(PropertyDescriptor propertyDescriptor, object targetObject);

        private class IntegerValueEditor : IntegerInput, IPropertyValueEditor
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

