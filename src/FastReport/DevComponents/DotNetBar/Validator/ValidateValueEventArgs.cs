namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.Windows.Forms;

    public class ValidateValueEventArgs : EventArgs
    {
        public readonly Control ControlToValidate;
        public bool IsValid;

        public ValidateValueEventArgs(Control controlToValidate);
    }
}

