namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;

    public class NumericDayInput : VisualIntegerInput, IDateTimePartInput
    {
        public NumericDayInput()
        {
            base.MinValue = 1;
            base.MaxValue = 0x1f;
        }

        public eDateTimePart Part =>
            eDateTimePart.Day;
    }
}

