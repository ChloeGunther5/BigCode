namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;

    public class NumericDayOfYearInput : VisualIntegerInput, IDateTimePartInput
    {
        public NumericDayOfYearInput()
        {
            base.MinValue = 1;
            base.MaxValue = 0x16e;
        }

        eDateTimePart IDateTimePartInput.Part =>
            eDateTimePart.DayOfYear;
    }
}

