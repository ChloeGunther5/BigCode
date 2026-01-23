namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    public class PropertyDoubleEditor : PropertyValueEditor
    {
        public bool ShowUpDownButton;
        public string DisplayFormat;
        public double MinValue;
        public double MaxValue;
        public bool AllowEmptyState;

        public PropertyDoubleEditor()
        {
            this.ShowUpDownButton = true;
            this.DisplayFormat = "";
            this.MinValue = double.MinValue;
            this.MaxValue = double.MaxValue;
        }

        public PropertyDoubleEditor(bool showUpDownButton)
        {
            this.ShowUpDownButton = true;
            this.DisplayFormat = "";
            this.MinValue = double.MinValue;
            this.MaxValue = double.MaxValue;
            this.ShowUpDownButton = showUpDownButton;
        }

        public PropertyDoubleEditor(bool showUpDownButton, string displayFormat)
        {
            this.ShowUpDownButton = true;
            this.DisplayFormat = "";
            this.MinValue = double.MinValue;
            this.MaxValue = double.MaxValue;
            this.ShowUpDownButton = showUpDownButton;
            this.DisplayFormat = displayFormat;
        }

        public PropertyDoubleEditor(double minValue, double maxValue)
        {
            this.ShowUpDownButton = true;
            this.DisplayFormat = "";
            this.MinValue = double.MinValue;
            this.MaxValue = double.MaxValue;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
        }

        public PropertyDoubleEditor(bool showUpDownButton, double minValue, double maxValue)
        {
            this.ShowUpDownButton = true;
            this.DisplayFormat = "";
            this.MinValue = double.MinValue;
            this.MaxValue = double.MaxValue;
            this.ShowUpDownButton = showUpDownButton;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
        }

        public PropertyDoubleEditor(bool showUpDownButton, string displayFormat, double minValue, double maxValue)
        {
            this.ShowUpDownButton = true;
            this.DisplayFormat = "";
            this.MinValue = double.MinValue;
            this.MaxValue = double.MaxValue;
            this.ShowUpDownButton = showUpDownButton;
            this.DisplayFormat = displayFormat;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
        }

        public override IPropertyValueEditor CreateEditor(PropertyDescriptor propertyDescriptor, object targetObject)
        {
            if ((propertyDescriptor.PropertyType != typeof(double)) && (propertyDescriptor.PropertyType != typeof(double?)))
            {
                throw new InvalidOperationException("PropertyDateTimeEditor works only with double type properties");
            }
            DoubleValueEditor editor = new DoubleValueEditor {
                AutoBorderSize = 1
            };
            if (!string.IsNullOrEmpty(this.DisplayFormat))
            {
                editor.DisplayFormat = this.DisplayFormat;
            }
            editor.ShowUpDown = this.ShowUpDownButton;
            editor.Height = 14;
            editor.BackgroundStyle.Class = "";
            editor.BackgroundStyle.BackColor = Color.White;
            editor.MinValue = this.MinValue;
            editor.MaxValue = this.MaxValue;
            editor.AllowEmptyState = this.AllowEmptyState;
            return editor;
        }

        private class DoubleValueEditor : DoubleInput, IPropertyValueEditor
        {
            private EventHandler EditValueChanged;

            public event EventHandler EditValueChanged
            {
                add
                {
                    EventHandler editValueChanged = this.EditValueChanged;
                    while (true)
                    {
                        EventHandler comparand = editValueChanged;
                        EventHandler handler3 = comparand + value;
                        editValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.EditValueChanged, handler3, comparand);
                        if (ReferenceEquals(editValueChanged, comparand))
                        {
                            return;
                        }
                    }
                }
                remove
                {
                    EventHandler editValueChanged = this.EditValueChanged;
                    while (true)
                    {
                        EventHandler comparand = editValueChanged;
                        EventHandler handler3 = comparand - value;
                        editValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.EditValueChanged, handler3, comparand);
                        if (ReferenceEquals(editValueChanged, comparand))
                        {
                            return;
                        }
                    }
                }
            }

            public void FocusEditor()
            {
                base.Focus();
            }

            private void OnEditValueChanged(EventArgs e)
            {
                EventHandler editValueChanged = this.EditValueChanged;
                if (editValueChanged != null)
                {
                    editValueChanged(this, e);
                }
            }

            protected override void OnValueChanged(EventArgs e)
            {
                this.OnEditValueChanged(e);
                base.OnValueChanged(e);
            }

            public Font EditorFont
            {
                get => 
                    this.Font;
                set => 
                    this.Font = value;
            }

            public bool IsEditorFocused =>
                this.Focused;

            public object EditValue
            {
                get => 
                    base.ValueObject;
                set
                {
                    if (value == null)
                    {
                        base.ValueObject = null;
                    }
                    else
                    {
                        base.Value = (double) value;
                    }
                }
            }
        }
    }
}

