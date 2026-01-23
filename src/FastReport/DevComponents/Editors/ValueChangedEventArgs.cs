namespace FastReport.DevComponents.Editors
{
    using System;

    public class ValueChangedEventArgs : EventArgs
    {
        private double _Value;
        private string _SValue;

        public ValueChangedEventArgs(string svalue, double value)
        {
            this._Value = value;
            this._SValue = svalue;
        }

        public string SValue =>
            this._SValue;

        public double Value
        {
            get => 
                this._Value;
            set => 
                this._Value = value;
        }
    }
}

