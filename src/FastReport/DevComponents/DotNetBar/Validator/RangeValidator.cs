namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    public class RangeValidator : ValidatorBase
    {
        private object _MaximumValue;
        private object _MinimumValue;

        public RangeValidator()
        {
        }

        public RangeValidator(string errorMessage, object minimumValue, object maximumValue)
        {
            this.ErrorMessage = errorMessage;
            this.MinimumValue = minimumValue;
            this.MaximumValue = maximumValue;
        }

        public RangeValidator(string errorMessage, string optionalValidationGroup, object minimumValue, object maximumValue)
        {
            this.ErrorMessage = errorMessage;
            base.OptionalValidationGroup = optionalValidationGroup;
            this.MinimumValue = minimumValue;
            this.MaximumValue = maximumValue;
        }

        public override bool Validate(Control input)
        {
            if ((this._MaximumValue == null) && (this._MinimumValue == null))
            {
                return true;
            }
            object controlValue = this.GetControlValue(input);
            if (controlValue == null)
            {
                return (this._MinimumValue == null);
            }
            bool flag = true;
            if (this._MinimumValue != null)
            {
                flag = CompareValidator.Compare(controlValue, this._MinimumValue, eValidationCompareOperator.GreaterThanEqual);
                if (!flag)
                {
                    return false;
                }
            }
            bool flag2 = true;
            if (this._MaximumValue != null)
            {
                flag2 = CompareValidator.Compare(controlValue, this._MaximumValue, eValidationCompareOperator.LessThanEqual);
            }
            base.LastValidationResult = flag & flag2;
            return base.LastValidationResult;
        }

        [TypeConverter(typeof(StringConverter)), Description("Indicates maximum value control may have."), Category("Behavior"), DefaultValue((string) null)]
        public object MaximumValue
        {
            get => 
                this._MaximumValue;
            set => 
                this._MaximumValue = value;
        }

        [TypeConverter(typeof(StringConverter)), Description("Indicates minimum value control may have."), DefaultValue((string) null), Category("Behavior")]
        public object MinimumValue
        {
            get => 
                this._MinimumValue;
            set => 
                this._MinimumValue = value;
        }
    }
}

