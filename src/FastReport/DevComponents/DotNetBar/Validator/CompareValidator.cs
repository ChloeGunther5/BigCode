namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.ComponentModel;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class CompareValidator : ValidatorBase
    {
        private Control _ControlToCompare;
        private string _ControlToCompareValuePropertyName;
        private object _ValueToCompare;
        private eValidationCompareOperator _Operator;

        public CompareValidator();
        public CompareValidator(string errorMessage);
        public CompareValidator(string errorMessage, string optionalValidationGroup);
        public CompareValidator(string errorMessage, object valueToCompare, eValidationCompareOperator compareOperator);
        public CompareValidator(string errorMessage, Control controlToCompare, eValidationCompareOperator compareOperator);
        public CompareValidator(string errorMessage, string optionalValidationGroup, object valueToCompare, eValidationCompareOperator compareOperator);
        public CompareValidator(string errorMessage, string optionalValidationGroup, Control controlToCompare, eValidationCompareOperator compareOperator);
        public CompareValidator(string errorMessage, string optionalValidationGroup, Control controlToCompare, object valueToCompare, eValidationCompareOperator compareOperator);
        internal static bool Compare(object leftValue, object rightValue, eValidationCompareOperator compareOperator);
        internal static bool ConvertRightToLeftType(object leftValue, object rightValue, out object temp);
        public override bool Validate(Control input);

        [Category("Behavior"), Description("Indicates control to compare validated control to."), DefaultValue((string) null)]
        public Control ControlToCompare { get; set; }

        [DefaultValue(""), Description("Indicates Value property name for the ControlToCompare control."), Category("Behavior")]
        public string ControlToCompareValuePropertyName { get; set; }

        [Description("Indicates value to compare to the validation control."), DefaultValue((string) null), TypeConverter(typeof(StringConverter)), Category("Behavior")]
        public object ValueToCompare { get; set; }

        [Description("Indicates operator used for comparison"), Category("Behavior"), DefaultValue(0)]
        public eValidationCompareOperator Operator { get; set; }
    }
}

