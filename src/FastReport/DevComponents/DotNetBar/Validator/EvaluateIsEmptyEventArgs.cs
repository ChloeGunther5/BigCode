namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;
    using System.Windows.Forms;

    public class EvaluateIsEmptyEventArgs : EventArgs
    {
        public readonly object Control;
        public readonly object Value;
        public readonly ValidatorBase Validator;
        private bool _IsEmpty;
        internal bool IsEmptySet;

        public EvaluateIsEmptyEventArgs(System.Windows.Forms.Control control, object value, ValidatorBase validator);
        public void ResetIsEmpty();

        public bool IsEmpty { get; set; }
    }
}

