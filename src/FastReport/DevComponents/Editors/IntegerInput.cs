namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [DefaultBindingProperty("ValueObject"), ToolboxItem(true), ToolboxBitmap(typeof(DotNetBarManager), "IntegerInput.ico"), DefaultProperty("ValueObject"), Designer("FastReport.DevComponents.DotNetBar.Design.NumericInputBaseDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class IntegerInput : NumericInputBase
    {
        private VisualIntegerInput _IntegerInput;
        private VisualInputGroup _InputGroup;
        private ParseIntegerValueEventHandler ParseValue;

        public event ParseIntegerValueEventHandler ParseValue
        {
            add
            {
                ParseIntegerValueEventHandler parseValue = this.ParseValue;
                while (true)
                {
                    ParseIntegerValueEventHandler comparand = parseValue;
                    ParseIntegerValueEventHandler handler3 = comparand + value;
                    parseValue = Interlocked.CompareExchange<ParseIntegerValueEventHandler>(ref this.ParseValue, handler3, comparand);
                    if (ReferenceEquals(parseValue, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ParseIntegerValueEventHandler parseValue = this.ParseValue;
                while (true)
                {
                    ParseIntegerValueEventHandler comparand = parseValue;
                    ParseIntegerValueEventHandler handler3 = comparand - value;
                    parseValue = Interlocked.CompareExchange<ParseIntegerValueEventHandler>(ref this.ParseValue, handler3, comparand);
                    if (ReferenceEquals(parseValue, comparand))
                    {
                        return;
                    }
                }
            }
        }

        private bool AcceptCustomValueObject(object value)
        {
            ParseIntegerValueEventArgs e = new ParseIntegerValueEventArgs(value);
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
                    int num;
                    if (int.TryParse(base._FreeTextEntryBox.Text, out num) && base.AutoResolveFreeTextEntries)
                    {
                        this.Value = num;
                    }
                    else
                    {
                        FreeTextEntryConversionEventArgs e = new FreeTextEntryConversionEventArgs(base._FreeTextEntryBox.Text);
                        this.OnConvertFreeTextEntry(e);
                        if (!e.IsValueConverted)
                        {
                            this.Value = 0;
                        }
                        else if (e.ControlValue is int)
                        {
                            this.Value = (int) e.ControlValue;
                        }
                        else
                        {
                            if (e.ControlValue != null)
                            {
                                throw new ArgumentException("ControlValue assigned is not int type.");
                            }
                            this.ValueObject = null;
                        }
                    }
                }
            }
        }

        public virtual void Copy()
        {
            if (this._IntegerInput != null)
            {
                this._IntegerInput.ProcessClipboardCopy();
            }
        }

        protected override VisualItem CreateRootVisual()
        {
            VisualInputGroup group = new VisualInputGroup();
            VisualIntegerInput item = new VisualIntegerInput();
            item.ValueChanged += new EventHandler(this.InputItemValueChanged);
            group.Items.Add(item);
            this._InputGroup = group;
            this._IntegerInput = item;
            return group;
        }

        public virtual void Cut()
        {
            if (this._IntegerInput != null)
            {
                this._IntegerInput.ProcessClipboardCut();
            }
        }

        public override void DecreaseValue()
        {
            if (base.FreeTextEntryMode)
            {
                this.ApplyFreeTextValue();
            }
            this._IntegerInput.DecreaseValue();
            if (base.FreeTextEntryMode && (base._FreeTextEntryBox != null))
            {
                base._FreeTextEntryBox.Text = this.Text;
            }
        }

        protected override void DropDownCalculatorValueChanged(object sender, ValueChangedEventArgs e)
        {
            this.Value = (int) e.Value;
            base.DropDownCalculatorValueChanged(sender, e);
        }

        public override void IncreaseValue()
        {
            if (base.FreeTextEntryMode)
            {
                this.ApplyFreeTextValue();
            }
            this._IntegerInput.IncreaseValue();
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
            this._IntegerInput.DisplayFormat = base.DisplayFormat;
        }

        protected override void OnDropDownCalculatorCreated(Calculator calculator)
        {
            base.OnDropDownCalculatorCreated(calculator);
            calculator.IsIntValue = true;
        }

        protected virtual void OnParseValue(ParseIntegerValueEventArgs e)
        {
            if (this.ParseValue != null)
            {
                this.ParseValue(this, e);
            }
        }

        public virtual void Paste()
        {
            if (this._IntegerInput != null)
            {
                this._IntegerInput.ProcessClipboardPaste();
            }
        }

        protected override void UpdateCalculatorValue(Calculator calculator)
        {
            calculator.Value = this.Value;
        }

        protected override void UpdateInputFieldAlignment()
        {
            this._IntegerInput.Alignment = (this.InputHorizontalAlignment != eHorizontalAlignment.Right) ? FastReport.DevComponents.Editors.eItemAlignment.Left : ((base.ButtonClear.Visible || (base.ButtonDropDown.Visible || (base.ButtonFreeText.Visible || (base.ButtonCustom.Visible || (base.ButtonCustom2.Visible || (base.ButtonCalculator.Visible || base.ShowUpDown)))))) ? FastReport.DevComponents.Editors.eItemAlignment.Left : FastReport.DevComponents.Editors.eItemAlignment.Right);
            base.UpdateInputFieldAlignment();
        }

        [Category("Behavior"), Description("Indicates whether mouse wheel increases or decreases the input value when used."), DefaultValue(true)]
        public bool MouseWheelValueChangeEnabled
        {
            get => 
                this._IntegerInput.MouseWheelValueChangeEnabled;
            set => 
                this._IntegerInput.MouseWheelValueChangeEnabled = value;
        }

        [Description("Indicates value displayed in the control."), DefaultValue(0)]
        public int Value
        {
            get => 
                this._IntegerInput.Value;
            set
            {
                if ((this.Value != value) || this._IntegerInput.IsEmpty)
                {
                    this._IntegerInput.Value = value;
                }
            }
        }

        [RefreshProperties(RefreshProperties.All), TypeConverter(typeof(StringConverter)), DefaultValue((string) null), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Bindable(true)]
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
                    else if (value is int)
                    {
                        this.Value = (int) value;
                    }
                    else if ((value is byte) || (value is short))
                    {
                        this.Value = (int) value;
                    }
                    else
                    {
                        if (!(value is string))
                        {
                            throw new ArgumentException("ValueObject property expects either null/nothing value or int type.");
                        }
                        int result = 0;
                        if (!int.TryParse(value.ToString(), out result))
                        {
                            throw new ArgumentException("ValueObject property expects either null/nothing value or int type.");
                        }
                        this.Value = result;
                    }
                }
            }
        }

        [DefaultValue(0x7fffffff), Description("Indicates maximum value that can be entered.")]
        public int MaxValue
        {
            get => 
                this._IntegerInput.MaxValue;
            set => 
                this._IntegerInput.MaxValue = value;
        }

        [DefaultValue(-2147483648), Description("Indicates minimum value that can be entered.")]
        public int MinValue
        {
            get => 
                this._IntegerInput.MinValue;
            set => 
                this._IntegerInput.MinValue = value;
        }

        [Description("Indicates value to increment or decrement the value of the control when the up or down buttons are clicked. "), DefaultValue(1)]
        public int Increment
        {
            get => 
                this._IntegerInput.Increment;
            set => 
                this._IntegerInput.Increment = value;
        }

        protected override bool IsWatermarkRendered =>
            !this.Focused && (((base._FreeTextEntryBox == null) || !base._FreeTextEntryBox.Focused) && this._IntegerInput.IsEmpty);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get => 
                this._IntegerInput.Text;
            set => 
                this.ValueObject = value;
        }
    }
}

