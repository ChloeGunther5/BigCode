namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;

    public class NumericMinuteInput : VisualIntegerInput, IDateTimePartInput
    {
        public NumericMinuteInput()
        {
            base.MinValue = 0;
            base.MaxValue = 0x3b;
        }

        eDateTimePart IDateTimePartInput.Part =>
            eDateTimePart.Minute;
    }
}

