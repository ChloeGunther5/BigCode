namespace FastReport.DevComponents.Editors
{
    using System;
    using System.ComponentModel;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class VisualDoubleInput : VisualNumericInput
    {
        private double _Value;
        private double _MinValue;
        private double _MaxValue;
        private double _Increment;
        private string _DisplayFormat;

        public VisualDoubleInput();
        protected override bool AcceptKeyPress(KeyPressEventArgs e);
        private void CheckInputComplete(bool sendNotification);
        private string ConvertToString(double d);
        private string ConvertToString(double d, bool useFormat);
        private string ConvertToString(double d, bool useFormat, bool forceDisplayFormat);
        public override void DecreaseValue();
        private string FormatNumber(double d);
        private int GetDecimalPlaces(double d);
        protected override string GetInputStringValue();
        protected override string GetMeasureString();
        private int GetNumberOfDecimalPlaces();
        protected override string GetRenderString();
        public override void IncreaseValue();
        protected override void NegateValue();
        protected override void OnClipboardPaste();
        protected override void OnInputKeyAccepted();
        protected override void OnInputStackChanged();
        protected override void OnLostFocus();
        private double Parse(string s);
        protected override string ProcessNewInputStack(string s);
        protected override void ResetValue();
        private void SetValue(double i);
        private void SetValue(double i, bool raiseValueChanged);
        private void SetValueDirect(string s);
        private string StripNonNumeric(string p);
        private bool TryParse(string s, out double value);
        protected override bool ValidateNewInputStack(string s);
        protected virtual void ValidateValue();

        public double MinValue { get; set; }

        public double MaxValue { get; set; }

        [DefaultValue(1)]
        public double Increment { get; set; }

        public double Value { get; set; }

        [DefaultValue("")]
        public string DisplayFormat { get; set; }

        private string NumberDecimalSeparator { get; }

        private string NumberThousandsSeparator { get; }

        [Browsable(false)]
        public virtual string Text { get; }
    }
}

