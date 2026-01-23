namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;

    public class NumericYearInput : VisualIntegerInput, IDateTimePartInput
    {
        private eYearDisplayFormat _YearDisplayFormat;

        public NumericYearInput()
        {
            base.MinValue = DateTime.MinValue.Year;
            base.MaxValue = DateTime.MaxValue.Year;
        }

        private string GetFormattedYear(string s) => 
            (base.IsFocused || ((s.Length < 4) || (this._YearDisplayFormat == eYearDisplayFormat.FourDigit))) ? s : ((this._YearDisplayFormat != eYearDisplayFormat.TwoDigit) ? s.Substring(3) : s.Substring(2));

        protected override string GetMeasureString() => 
            this.GetFormattedYear(base.GetMeasureString());

        protected override string GetRenderString() => 
            this.GetFormattedYear(base.GetRenderString());

        protected override void InputComplete(bool sendNotification)
        {
            this.UpdateYearValue();
            base.InputComplete(sendNotification);
        }

        protected override void OnInputLostFocus()
        {
            this.UpdateYearValue();
            base.OnInputLostFocus();
        }

        private void UpdateYearValue()
        {
            if (!this.IsEmpty && (this.Value < 100))
            {
                this.Value = int.Parse(DateTime.Now.Year.ToString().Substring(0, 2) + this.Value.ToString("00"));
            }
        }

        [DefaultValue(0)]
        public eYearDisplayFormat YearDisplayFormat
        {
            get => 
                this._YearDisplayFormat;
            set
            {
                if (this._YearDisplayFormat != value)
                {
                    this._YearDisplayFormat = value;
                    this.InvalidateArrange();
                }
            }
        }

        eDateTimePart IDateTimePartInput.Part =>
            eDateTimePart.Year;
    }
}

