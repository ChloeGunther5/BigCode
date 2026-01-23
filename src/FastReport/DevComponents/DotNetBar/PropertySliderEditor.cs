namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    public class PropertySliderEditor : PropertyValueEditor
    {
        public int MinValue;
        public int MaxValue;
        public bool LabelVisible;
        public int LabelWidth;
        public Color TextColor;

        public PropertySliderEditor(int minValue, int maxValue)
        {
            this.MaxValue = 100;
            this.LabelVisible = true;
            this.LabelWidth = 0x16;
            this.TextColor = Color.Black;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
        }

        public PropertySliderEditor(int minValue, int maxValue, bool labelVisible)
        {
            this.MaxValue = 100;
            this.LabelVisible = true;
            this.LabelWidth = 0x16;
            this.TextColor = Color.Black;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
            this.LabelVisible = labelVisible;
        }

        public PropertySliderEditor(int minValue, int maxValue, Color textColor)
        {
            this.MaxValue = 100;
            this.LabelVisible = true;
            this.LabelWidth = 0x16;
            this.TextColor = Color.Black;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
            this.TextColor = textColor;
        }

        public PropertySliderEditor(int minValue, int maxValue, bool labelVisible, int labelWidth)
        {
            this.MaxValue = 100;
            this.LabelVisible = true;
            this.LabelWidth = 0x16;
            this.TextColor = Color.Black;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
            this.LabelVisible = labelVisible;
            this.LabelWidth = labelWidth;
        }

        public PropertySliderEditor(int minValue, int maxValue, bool labelVisible, int labelWidth, Color textColor)
        {
            this.MaxValue = 100;
            this.LabelVisible = true;
            this.LabelWidth = 0x16;
            this.TextColor = Color.Black;
            this.MinValue = minValue;
            this.MaxValue = maxValue;
            this.LabelVisible = labelVisible;
            this.LabelWidth = labelWidth;
            this.TextColor = textColor;
        }

        public override IPropertyValueEditor CreateEditor(PropertyDescriptor propertyDescriptor, object targetObject)
        {
            SliderPropertyEditor editor = new SliderPropertyEditor {
                Style = eDotNetBarStyle.StyleManagerControlled,
                LabelVisible = this.LabelVisible,
                LabelWidth = this.LabelWidth,
                Minimum = this.MinValue,
                Maximum = this.MaxValue,
                Height = 0x10,
                FocusCuesEnabled = false
            };
            if (!this.TextColor.IsEmpty)
            {
                editor.TextColor = this.TextColor;
            }
            return editor;
        }

        private class SliderPropertyEditor : Slider, IPropertyValueEditor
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
                this.Text = base.Value.ToString();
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
                    base.Value;
                set
                {
                    switch (value)
                    {
                        case (int _):
                            base.Value = (int) value;
                            break;

                        case (double _):
                            base.Value = (int) ((double) value);
                            break;

                        case (float _):
                            base.Value = (int) ((float) value);
                            break;

                        case (decimal _):
                            base.Value = (int) ((decimal) value);
                            break;

                        case (byte _):
                            base.Value = (byte) value;
                            break;

                        case (long _):
                            base.Value = (int) ((long) value);
                            break;

                        case (float _):
                            base.Value = (int) ((float) value);
                            break;
                    }
                    this.Text = base.Value.ToString();
                }
            }
        }
    }
}

