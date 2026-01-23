namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using System;

    public class ParseDateTimeValueEventArgs : EventArgs
    {
        public readonly object ValueObject;
        public bool IsParsed;
        private DateTime _ParsedValue = DateTimeGroup.MinDateTime;

        public ParseDateTimeValueEventArgs(object valueObject)
        {
            this.ValueObject = valueObject;
        }

        public DateTime ParsedValue
        {
            get => 
                this._ParsedValue;
            set
            {
                this._ParsedValue = value;
                this.IsParsed = true;
            }
        }
    }
}

