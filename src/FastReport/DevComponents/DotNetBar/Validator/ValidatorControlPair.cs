namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [StructLayout(LayoutKind.Sequential)]
    public struct ValidatorControlPair
    {
        public readonly ValidatorBase Validator;
        public readonly System.Windows.Forms.Control Control;
        public ValidatorControlPair(ValidatorBase validator, System.Windows.Forms.Control control);
    }
}

