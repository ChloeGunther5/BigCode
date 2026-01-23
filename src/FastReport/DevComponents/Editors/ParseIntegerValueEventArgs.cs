namespace FastReport.DevComponents.Editors
{
    using System;

    public class ParseIntegerValueEventArgs : EventArgs
    {
        public readonly object ValueObject;
        public bool IsParsed;
        private int _ParsedValue;

        public ParseIntegerValueEventArgs(object valueObject);

        public int ParsedValue { get; set; }
    }
}

