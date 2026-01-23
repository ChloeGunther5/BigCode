namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;

    public class DayLabelItem : VisualLabel, IDateTimePartInput
    {
        private int _Day;
        private List<string> _DayNames;
        private bool _UseAbbreviatedNames;

        public DayLabelItem();
        void IDateTimePartInput.UndoInput();
        private void OnDayChanged();
        private void UpdateLabelText();

        [DefaultValue(-1)]
        public int Day { get; set; }

        public List<string> DayNames { get; set; }

        [DefaultValue(false)]
        public bool UseAbbreviatedNames { get; set; }

        int IDateTimePartInput.Value { get; set; }

        int IDateTimePartInput.MinValue { get; set; }

        int IDateTimePartInput.MaxValue { get; set; }

        eDateTimePart IDateTimePartInput.Part { get; }

        bool IDateTimePartInput.IsEmpty { get; set; }
    }
}

