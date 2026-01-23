namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    public class CustomValidator : ValidatorBase
    {
        private ValidateValueEventHandler ValidateValue;
        private object _Tag;

        public event ValidateValueEventHandler ValidateValue;

        protected virtual void OnValidateValue(ValidateValueEventArgs e);
        public override bool Validate(Control input);

        [Description("Custom data associated with the validator"), DefaultValue((string) null), Localizable(false), TypeConverter(typeof(StringConverter)), Category("Data")]
        public object Tag { get; set; }
    }
}

