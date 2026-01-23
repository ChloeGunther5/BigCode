namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [DefaultProperty("ValueObject"), Designer("FastReport.DevComponents.DotNetBar.Design.NumericInputBaseDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultBindingProperty("ValueObject"), ToolboxItem(true), ToolboxBitmap(typeof(DotNetBarManager), "DoubleInput.ico")]
    public class DoubleInput : NumericInputBase
    {
        private FastReport.DevComponents.Editors.VisualDoubleInput _DoubleInput;
        private VisualInputGroup _InputGroup;
        private ParseDoubleValueEventHandler ParseValue;

        public event ParseDoubleValueEventHandler ParseValue
        {
            add
            {
                ParseDoubleValueEventHandler parseValue = this.ParseValue;
                while (true)
                {
                    ParseDoubleValueEventHandler comparand = parseValue;
                    ParseDoubleValueEventHandler handler3 = comparand + value;
                    parseValue = Interlocked.CompareExchange<ParseDoubleValueEventHandler>(ref this.ParseValue, handler3, comparand);
                    if (ReferenceEquals(parseValue, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ParseDoubleValueEventHandler parseValue = this.ParseValue;
                while (true)
                {
                    ParseDoubleValueEventHandler comparand = parseValue;
                    ParseDoubleValueEventHandler handler3 = comparand - value;
                    parseValue = Interlocked.CompareExchange<ParseDoubleValueEventHandler>(ref this.ParseValue, handler3, comparand);
                    if (ReferenceEquals(parseValue, comparand))
                    {
                        return;
                    }
                }
            }
        }

        private bool AcceptCustomValueObject(object value)
        {
            ParseDoubleValueEventArgs e = new ParseDoubleValueEventArgs(value);
            this.OnParseValue(e);
            if (e.IsParsed)
            {
                this.Value = e.ParsedValue;
            }
            return e.IsParsed;
        }

        protected override void ApplyFreeTextValue()
        {
            if (base._FreeTextEntryBox != null)
            {
                if (string.IsNullOrEmpty(base._FreeTextEntryBox.Text))
                {
                    this.ValueObject = null;
                }
                else
                {
                    double num;
                    if (double.TryParse(base._FreeTextEntryBox.Text, out num) && base.AutoResolveFreeTextEntries)
                    {
                        this.Value = num;
                    }
                    else
                    {
                        FreeTextEntryConversionEventArgs e = new FreeTextEntryConversionEventArgs(base._FreeTextEntryBox.Text);
                        this.OnConvertFreeTextEntry(e);
                        if (!e.IsValueConverted)
                        {
                            this.Value = 0.0;
                        }
                        else if (e.ControlValue is double)
                        {
                            this.Value = (double) e.ControlValue;
                        }
                        else
                        {
                            if (e.ControlValue != null)
                            {
                                throw new ArgumentException("ControlValue assigned is not double type.");
                            }
                            this.ValueObject = null;
                        }
                    }
                }
            }
        }

        public virtual void Copy()
        {
            if (this._DoubleInput != null)
            {
                this._DoubleInput.ProcessClipboardCopy();
            }
        }

        protected override VisualItem CreateRootVisual()
        {
            VisualInputGroup group = new VisualInputGroup();
            FastReport.DevComponents.Editors.VisualDoubleInput item = new FastReport.DevComponents.Editors.VisualDoubleInput();
            item.ValueChanged += new EventHandler(this.InputItemValueChanged);
            group.Items.Add(item);
            this._InputGroup = group;
            this._DoubleInput = item;
            return group;
        }

        public virtual void Cut()
        {
            if (this._DoubleInput != null)
            {
                this._DoubleInput.ProcessClipboardCut();
            }
        }

        public override void DecreaseValue()
        {
            if (base.FreeTextEntryMode)
            {
                this.ApplyFreeTextValue();
            }
            this._DoubleInput.DecreaseValue();
            if (base.FreeTextEntryMode && (base._FreeTextEntryBox != null))
            {
                base._FreeTextEntryBox.Text = this.Text;
            }
        }

        protected override void DropDownCalculatorValueChanged(object sender, ValueChangedEventArgs e)
        {
            this.Value = e.Value;
            base.DropDownCalculatorValueChanged(sender, e);
        }

        public override void IncreaseValue()
        {
            if (base.FreeTextEntryMode)
            {
                this.ApplyFreeTextValue();
            }
            this._DoubleInput.IncreaseValue();
            if (base.FreeTextEntryMode && (base._FreeTextEntryBox != null))
            {
                base._FreeTextEntryBox.Text = this.Text;
            }
        }

        private void InputItemValueChanged(object sender, EventArgs e)
        {
            this.OnValueChanged(e);
            if (base.FreeTextEntryMode && ((base._FreeTextEntryBox != null) && (base._FreeTextEntryBox.Text != this.Text)))
            {
                base._FreeTextEntryBox.Text = this.Text;
            }
        }

        protected override void OnDisplayFormatChanged()
        {
            this._DoubleInput.DisplayFormat = base.DisplayFormat;
        }

        protected virtual void OnParseValue(ParseDoubleValueEventArgs e)
        {
            if (this.ParseValue != null)
            {
                this.ParseValue(this, e);
            }
        }

        public virtual void Paste()
        {
            if (this._DoubleInput != null)
            {
                this._DoubleInput.ProcessClipboardPaste();
            }
        }

        protected override void UpdateCalculatorValue(Calculator calculator)
        {
            calculator.Value = this.Value;
        }

        protected override void UpdateInputFieldAlignment()
        {
            this._DoubleInput.Alignment = (this.InputHorizontalAlignment != eHorizontalAlignment.Right) ? FastReport.DevComponents.Editors.eItemAlignment.Left : ((base.ButtonClear.Visible || (base.ButtonDropDown.Visible || (base.ButtonFreeText.Visible || (base.ButtonCustom.Visible || (base.ButtonCustom2.Visible || (base.ButtonCalculator.Visible || base.ShowUpDown)))))) ? FastReport.DevComponents.Editors.eItemAlignment.Left : FastReport.DevComponents.Editors.eItemAlignment.Right);
            base.UpdateInputFieldAlignment();
        }

        internal VisualInputGroup InputGroup =>
            this._InputGroup;

        [Description("Indicates whether mouse wheel increases or decreases the input value when used."), DefaultValue(true), Category("Behavior")]
        public bool MouseWheelValueChangeEnabled
        {
            get => 
                this._DoubleInput.MouseWheelValueChangeEnabled;
            set => 
                this._DoubleInput.MouseWheelValueChangeEnabled = value;
        }

        [DefaultValue((double) 0.0), Description("Indicates value displayed in the control.")]
        public double Value
        {
            get => 
                this._DoubleInput.Value;
            set
            {
                if ((this.Value != value) || this._DoubleInput.IsEmpty)
                {
                    this._DoubleInput.Value = value;
                }
            }
        }

        [TypeConverter(typeof(StringConverter)), Bindable(true), RefreshProperties(RefreshProperties.All), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object ValueObject
        {
            get => 
                !base.IsEmpty ? ((object) this.Value) : null;
            set
            {
                if (!this.AcceptCustomValueObject(value))
                {
                    if (this.IsNull(value) || ((value is string) && string.IsNullOrEmpty((string) value)))
                    {
                        base.IsEmpty = true;
                    }
                    else if (value is double)
                    {
                        this.Value = (double) value;
                    }
                    else if (value is int)
                    {
                        this.Value = (int) value;
                    }
                    else if (value is float)
                    {
                        this.Value = (float) value;
                    }
                    else if (value is decimal)
                    {
                        this.Value = decimal.ToDouble((decimal) value);
                    }
                    else if (value is long)
                    {
                        string s = value.ToString();
                        this.Value = double.Parse(s);
                    }
                    else
                    {
                        if (!(value is string))
                        {
                            throw new ArgumentException("ValueObject property expects either null/nothing value or double type.");
                        }
                        double result = 0.0;
                        if (!double.TryParse(value.ToString(), out result))
                        {
                            throw new ArgumentException("ValueObject property expects either null/nothing value or double type.");
                        }
                        this.Value = result;
                    }
                }
            }
        }

        [Description("Indicates maximum value that can be entered."), DefaultValue(double.MaxValue)]
        public double MaxValue
        {
            get => 
                this._DoubleInput.MaxValue;
            set => 
                this._DoubleInput.MaxValue = value;
        }

        [DefaultValue(double.MinValue), Description("Indicates minimum value that can be entered.")]
        public double MinValue
        {
            get => 
                this._DoubleInput.MinValue;
            set => 
                this._DoubleInput.MinValue = value;
        }

        [DefaultValue(1), Description("Indicates value to increment or decrement the value of the control when the up or down buttons are clicked. ")]
        public double Increment
        {
            get => 
                this._DoubleInput.Increment;
            set => 
                this._DoubleInput.Increment = value;
        }

        protected override bool IsWatermarkRendered =>
            !this.Focused && (((base._FreeTextEntryBox == null) || !base._FreeTextEntryBox.Focused) && this._DoubleInput.IsEmpty);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get => 
                this._DoubleInput.Text;
            set => 
                this.ValueObject = value;
        }

        internal FastReport.DevComponents.Editors.VisualDoubleInput VisualDoubleInput =>
            this._DoubleInput;
    }
}

