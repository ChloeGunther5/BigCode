namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    [Localizable(true), DesignTimeVisible(false), ToolboxItem(false), TypeConverter("FastReport.DevComponents.DotNetBar.Design.RequiredFieldValidatorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class RequiredFieldValidator : ValidatorBase
    {
        private EvaluateIsEmptyEventHandler EvaluateIsEmpty;
        private bool _IsEmptyStringValid;

        public event EvaluateIsEmptyEventHandler EvaluateIsEmpty;

        public RequiredFieldValidator();
        public RequiredFieldValidator(string errorMessage);
        public RequiredFieldValidator(string errorMessage, string optionalValidationGroup);
        protected virtual bool IsEmpty(Control input, object value);
        protected virtual void OnEvaluateIsEmpty(EvaluateIsEmptyEventArgs args);
        public override bool Validate(Control input);

        [Category("Behavior"), DefaultValue(false), Description("Indicates whether empty string of zero length is considered valid input.")]
        public bool IsEmptyStringValid { get; set; }
    }
}

