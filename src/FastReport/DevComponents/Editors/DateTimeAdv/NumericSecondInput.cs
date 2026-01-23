namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;

    public class NumericSecondInput : VisualIntegerInput, IDateTimePartInput
    {
        public NumericSecondInput();

        eDateTimePart IDateTimePartInput.Part { get; }
    }
}

