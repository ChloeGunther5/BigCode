namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;

    public class RegularExpressionValidator : ValidatorBase
    {
        private string _ValidationExpression;
        private bool _EmptyValueIsValid;

        public RegularExpressionValidator()
        {
            this._ValidationExpression = "";
        }

        public RegularExpressionValidator(string errorMessage, string validationExpression)
        {
            this._ValidationExpression = "";
            this._ValidationExpression = validationExpression;
            this.ErrorMessage = errorMessage;
        }

        public RegularExpressionValidator(string errorMessage, string validationExpression, bool emptyValueIsValid)
        {
            this._ValidationExpression = "";
            this._ValidationExpression = validationExpression;
            this.ErrorMessage = errorMessage;
            this.EmptyValueIsValid = emptyValueIsValid;
        }

        public RegularExpressionValidator(string errorMessage, string validationExpression, string optionalValidationGroup, bool emptyValueIsValid)
        {
            this._ValidationExpression = "";
            this._ValidationExpression = validationExpression;
            this.ErrorMessage = errorMessage;
            base.OptionalValidationGroup = optionalValidationGroup;
        }

        public override bool Validate(Control input)
        {
            if (string.IsNullOrEmpty(this._ValidationExpression))
            {
                base.LastValidationResult = true;
                return true;
            }
            object controlValue = this.GetControlValue(input);
            string str = "";
            if (controlValue != null)
            {
                str = controlValue.ToString();
            }
            if (this._EmptyValueIsValid && string.IsNullOrEmpty(str))
            {
                base.LastValidationResult = true;
                return true;
            }
            base.LastValidationResult = new Regex(this._ValidationExpression).IsMatch(str);
            return base.LastValidationResult;
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ValidationExpressionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue(""), Category("Behavior"), Description("Indicates regular expression used to validate controls value.")]
        public string ValidationExpression
        {
            get => 
                this._ValidationExpression;
            set => 
                this._ValidationExpression = value;
        }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether empty value is considered valid value by the validator")]
        public bool EmptyValueIsValid
        {
            get => 
                this._EmptyValueIsValid;
            set => 
                this._EmptyValueIsValid = value;
        }
    }
}

