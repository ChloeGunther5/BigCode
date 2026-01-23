namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;

    public class HourPeriodLabel : VisualLabel
    {
        private NumericHourInput _HourInput;
        private string _AMText;
        private string _PMText;
        private bool _UseSingleLetterLabel;

        public HourPeriodLabel();
        private void HourChanged(object sender, EventArgs e);

        public NumericHourInput HourInput { get; set; }

        [DefaultValue("")]
        public string AMText { get; set; }

        [DefaultValue("")]
        public string PMText { get; set; }

        public bool UseSingleLetterLabel { get; set; }
    }
}

