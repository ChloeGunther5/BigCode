namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.Windows.Forms;

    public class ValidatorGetValueEventArgs : EventArgs
    {
        public readonly System.Windows.Forms.Control Control;
        public readonly ValidatorBase Validator;
        private object _Value;
        internal bool ValueSet;

        public ValidatorGetValueEventArgs(System.Windows.Forms.Control control, ValidatorBase validator);
        public void ResetValue();

        public object Value { get; set; }
    }
}

