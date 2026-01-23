namespace FastReport.DevComponents.Editors
{
    using System;
    using System.ComponentModel;

    public class ButtonClickEventArgs : CancelEventArgs
    {
        private object _Button;

        public ButtonClickEventArgs(object button)
        {
            this._Button = button;
        }

        public object Button =>
            this._Button;
    }
}

