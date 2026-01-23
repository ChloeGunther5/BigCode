namespace FastReport.DevComponents.Editors
{
    using System;

    public class ParseDoubleValueEventArgs : EventArgs
    {
        public readonly object ValueObject;
        public bool IsParsed;
        private double _ParsedValue;

        public ParseDoubleValueEventArgs(object valueObject);

        public double ParsedValue { get; set; }
    }
}

