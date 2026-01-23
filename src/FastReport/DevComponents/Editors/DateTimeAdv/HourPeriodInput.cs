namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;

    public class HourPeriodInput : VisualStringListInput
    {
        private NumericHourInput _HourInput;
        private bool _UseSingleLetterLabel;
        private string _AMText;
        private string _PMText;

        public HourPeriodInput();
        private string GetAMLabel();
        protected override List<string> GetItems();
        private string GetPMLabel();
        private void HourChanged(object sender, EventArgs e);
        private void HourIsEmptyChanged(object sender, EventArgs e);
        protected override void OnSelectedIndexChanged(EventArgs eventArgs);

        public NumericHourInput HourInput { get; set; }

        public bool UseSingleLetterLabel { get; set; }

        [DefaultValue("")]
        public string AMText { get; set; }

        [DefaultValue("")]
        public string PMText { get; set; }
    }
}

