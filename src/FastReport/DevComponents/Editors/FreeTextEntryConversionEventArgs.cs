namespace FastReport.DevComponents.Editors
{
    using System;

    public class FreeTextEntryConversionEventArgs : EventArgs
    {
        public readonly string ValueEntered;
        public object ControlValue;
        public bool IsValueConverted;

        public FreeTextEntryConversionEventArgs(string valueEntered);
    }
}

