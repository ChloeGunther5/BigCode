namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;

    public class NumericMonthInput : VisualIntegerInput, IDateTimePartInput
    {
        public NumericMonthInput()
        {
            base.MinValue = 1;
            base.MaxValue = 12;
        }

        eDateTimePart IDateTimePartInput.Part =>
            eDateTimePart.Month;
    }
}

