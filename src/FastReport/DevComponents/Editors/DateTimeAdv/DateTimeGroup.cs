namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    public class DateTimeGroup : VisualInputGroup
    {
        private IDateTimePartInput _DayInput;
        private IDateTimePartInput _MonthInput;
        private IDateTimePartInput _YearInput;
        private IDateTimePartInput _HourInput;
        private IDateTimePartInput _MinuteInput;
        private IDateTimePartInput _SecondInput;
        private IDateTimePartInput _DayOfYearInput;
        public static readonly DateTime MinDateTime;
        public static readonly DateTime MaxDateTime;
        private EventHandler ValueChanged;
        private bool _ProcessingInputChanged;
        private DateTime _Value;
        private bool _InValueChanged;
        private bool _ResettingDateValue;
        private DateTime _MinDate;
        private DateTime _MaxDate;
        private bool _DefaultInputValues;

        public event EventHandler ValueChanged;

        static DateTimeGroup();
        public DateTimeGroup();
        internal static DateTime CreateDateTime(int year, int dayOfYear);
        private DateTime GetCurrentInputValue();
        private bool IsCurrentInputValid();
        protected override void OnAllowEmptyStateChanged();
        protected override void OnFocusedItemChanged(VisualItem previousFocus);
        protected override void OnGroupInputComplete();
        protected override void OnInputChanged(VisualInputBase input);
        protected override void OnInputComplete();
        protected override void OnItemsCollectionChanged(CollectionChangedInfo collectionChangedInfo);
        protected override void OnLostFocus();
        private void OnMaxDateChanged();
        private void OnMinDateChanged();
        protected virtual void OnValueChanged();
        internal override bool ProcessCmdKey(ref Message msg, Keys keyData);
        internal override void ProcessKeyDown(KeyEventArgs e);
        internal override void ProcessKeyPress(KeyPressEventArgs e);
        internal override void ProcessMouseWheel(MouseEventArgs e);
        protected override void ResetValue();
        private void SetNonEmptyValue();
        private void SyncValues(VisualItem visualItem);
        private void UpdateDayMaxValue();
        private void UpdateDayOfYearMaxValue();
        private void UpdateInnerDateTimeGroupMinMax();
        private void UpdateInputItems();
        protected internal void UpdateValue(bool updateDirect);

        private bool HasNestedGroups { get; }

        public DateTime Value { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public DateTime[] Values { get; set; }

        public DateTime MinDate { get; set; }

        public DateTime MaxDate { get; set; }

        public bool DefaultInputValues { get; set; }
    }
}

