namespace FastReport.DevComponents.DotNetBar.Validator
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.Editors;
    using FastReport.DevComponents.Editors.DateTimeAdv;
    using System;
    using System.ComponentModel;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public abstract class ValidatorBase : Component
    {
        private ValidatorGetValueEventHandler GetValue;
        private string _ErrorMessage = "";
        private bool _LastValidationResult = true;
        private FastReport.DevComponents.DotNetBar.Validator.SuperValidator _SuperValidator;
        private bool _DisplayError = true;
        private bool _Enabled = true;
        private string _OptionalValidationGroup = "";
        private eHighlightColor _HighlightColor;
        private string _ValuePropertyName = "";

        public event ValidatorGetValueEventHandler GetValue
        {
            add
            {
                ValidatorGetValueEventHandler getValue = this.GetValue;
                while (true)
                {
                    ValidatorGetValueEventHandler comparand = getValue;
                    ValidatorGetValueEventHandler handler3 = comparand + value;
                    getValue = Interlocked.CompareExchange<ValidatorGetValueEventHandler>(ref this.GetValue, handler3, comparand);
                    if (ReferenceEquals(getValue, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ValidatorGetValueEventHandler getValue = this.GetValue;
                while (true)
                {
                    ValidatorGetValueEventHandler comparand = getValue;
                    ValidatorGetValueEventHandler handler3 = comparand - value;
                    getValue = Interlocked.CompareExchange<ValidatorGetValueEventHandler>(ref this.GetValue, handler3, comparand);
                    if (ReferenceEquals(getValue, comparand))
                    {
                        return;
                    }
                }
            }
        }

        protected ValidatorBase()
        {
        }

        protected virtual object GetControlValue(Control input) => 
            this.GetControlValue(input, this._ValuePropertyName);

        protected virtual object GetControlValue(Control input, string valuePropertyName)
        {
            ValidatorGetValueEventArgs e = new ValidatorGetValueEventArgs(input, this);
            this.OnGetValue(e);
            if (e.ValueSet)
            {
                return e.Value;
            }
            if (this._SuperValidator != null)
            {
                this._SuperValidator.InvokeGetValue(e);
                if (e.ValueSet)
                {
                    return e.Value;
                }
            }
            if (!string.IsNullOrEmpty(valuePropertyName))
            {
                return TypeDescriptor.GetProperties(input)[valuePropertyName].GetValue(input);
            }
            switch (input)
            {
                case (ComboBox _):
                    return ((ComboBox) input).SelectedIndex;
                    break;
            }
            if (input is ComboTree)
            {
                return ((ComboTree) input).SelectedIndex;
            }
            if (input is DoubleInput)
            {
                return ((DoubleInput) input).ValueObject;
            }
            if (input is IntegerInput)
            {
                return ((IntegerInput) input).ValueObject;
            }
            if (input is DateTimeInput)
            {
                return ((DateTimeInput) input).ValueObject;
            }
            object text = input.Text;
            string s = input.Text;
            long result = 0L;
            int num2 = 0;
            double num3 = 0.0;
            if (long.TryParse(s, out result))
            {
                text = result;
            }
            else if (int.TryParse(s, out num2))
            {
                text = num2;
            }
            else if (double.TryParse(s, out num3))
            {
                text = num3;
            }
            return text;
        }

        protected virtual void OnGetValue(ValidatorGetValueEventArgs e)
        {
            ValidatorGetValueEventHandler getValue = this.GetValue;
            if (getValue != null)
            {
                getValue(this, e);
            }
        }

        public abstract bool Validate(Control input);

        [Description("Indicates error message that is displayed when validation fails."), Localizable(true), Category("Appearance"), DefaultValue("")]
        public virtual string ErrorMessage
        {
            get => 
                this._ErrorMessage;
            set => 
                this._ErrorMessage = value;
        }

        [Browsable(false)]
        public bool LastValidationResult
        {
            get => 
                this._LastValidationResult;
            internal set => 
                this._LastValidationResult = value;
        }

        [Browsable(false)]
        public FastReport.DevComponents.DotNetBar.Validator.SuperValidator SuperValidator
        {
            get => 
                this._SuperValidator;
            internal set => 
                this._SuperValidator = value;
        }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether error is displayed using the error provider on SuperValidator when validation fails.")]
        public bool DisplayError
        {
            get => 
                this._DisplayError;
            set => 
                this._DisplayError = value;
        }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether validator is enabled.")]
        public bool Enabled
        {
            get => 
                this._Enabled;
            set => 
                this._Enabled = value;
        }

        [Category("Behavior"), DefaultValue(""), Description("Specifies group name validation belongs to. When control belongs to optional validation group the validation is considered successful when any of the controls in the group validates.")]
        public string OptionalValidationGroup
        {
            get => 
                this._OptionalValidationGroup;
            set
            {
                value ??= "";
                this._OptionalValidationGroup = value;
            }
        }

        [DefaultValue(0), Description("Indicates highlight color for control when validation fails if Highlighter component is used on SuperValidator."), Category("Appearance")]
        public eHighlightColor HighlightColor
        {
            get => 
                this._HighlightColor;
            set => 
                this._HighlightColor = value;
        }

        [Description("Indicates value property name for the control to validate."), DefaultValue(""), Category("Behavior")]
        public string ValuePropertyName
        {
            get => 
                this._ValuePropertyName;
            set => 
                this._ValuePropertyName = value;
        }
    }
}

