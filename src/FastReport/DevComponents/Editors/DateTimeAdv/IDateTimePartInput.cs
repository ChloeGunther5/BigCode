namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;

    public interface IDateTimePartInput
    {
        void UndoInput();

        int Value { get; set; }

        int MinValue { get; set; }

        int MaxValue { get; set; }

        eDateTimePart Part { get; }

        bool IsEmpty { get; set; }
    }
}

