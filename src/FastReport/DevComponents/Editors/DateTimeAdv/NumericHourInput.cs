namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;

    public class NumericHourInput : VisualIntegerInput, IDateTimePartInput
    {
        private bool _Is24HourFormat = true;
        private eHourPeriod _Period;

        public NumericHourInput()
        {
            this.UpdateRange();
        }

        private void OnIs24HourFormatChanged()
        {
            if (!this._Is24HourFormat && (this.Value > 12))
            {
                this.Value = this.Value;
            }
            this.UpdateRange();
        }

        protected override void OnIsEmptyChanged()
        {
            if (this.IsEmpty)
            {
                this._Period = eHourPeriod.AM;
                this.UpdateRange();
            }
            base.OnIsEmptyChanged();
        }

        protected override void OnValueChanged()
        {
            if (this._Is24HourFormat)
            {
                this.Period = ((this.Value < 0) || (this.Value > 12)) ? eHourPeriod.PM : eHourPeriod.AM;
            }
            base.OnValueChanged();
        }

        private void UpdateRange()
        {
            if (this._Is24HourFormat)
            {
                base.MinValue = 0;
                base.MaxValue = 0x17;
            }
            else if (this._Period == eHourPeriod.AM)
            {
                base.MinValue = 1;
                base.MaxValue = 12;
            }
            else
            {
                base.MinValue = 1;
                base.MaxValue = 12;
            }
        }

        protected override bool ValidateNewInputStack(string s)
        {
            if (!this._Is24HourFormat && (s.Length > 0))
            {
                int result = 0;
                if (int.TryParse(s, out result) && ((result > 12) && (result < 0x18)))
                {
                    this.SetInputStack("");
                    base.SetInputPosition(0);
                    this.Value = result;
                    return false;
                }
            }
            return base.ValidateNewInputStack(s);
        }

        public bool Is24HourFormat
        {
            get => 
                this._Is24HourFormat;
            set
            {
                if (this._Is24HourFormat != value)
                {
                    this._Is24HourFormat = value;
                    this.OnIs24HourFormatChanged();
                }
            }
        }

        public eHourPeriod Period
        {
            get => 
                this._Period;
            set
            {
                if (this._Period != value)
                {
                    this._Period = value;
                    if (!this._Is24HourFormat)
                    {
                        this.UpdateRange();
                        this.Value = this.Value;
                    }
                }
            }
        }

        public override int Value
        {
            get => 
                base.Value;
            set
            {
                if (!this._Is24HourFormat)
                {
                    if (value == 0)
                    {
                        value = 12;
                        this._Period = eHourPeriod.AM;
                    }
                    else if (value > 12)
                    {
                        this._Period = eHourPeriod.PM;
                        value -= 12;
                    }
                    this.UpdateRange();
                }
                base.Value = value;
            }
        }

        eDateTimePart IDateTimePartInput.Part =>
            eDateTimePart.Hour;
    }
}

