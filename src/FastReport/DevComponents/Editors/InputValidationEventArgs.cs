namespace FastReport.DevComponents.Editors
{
    using System;

    public class InputValidationEventArgs : EventArgs
    {
        public readonly string Input;
        public bool AcceptInput;

        public InputValidationEventArgs(string input);
    }
}

