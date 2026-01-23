namespace FastReport.DevComponents.Editors
{
    using System;

    public class IpAddressGroup : VisualInputGroup
    {
        private EventHandler ValueChanged;
        private string _Value;
        private bool _UpdatingInputItems;
        private bool _ResettingValue;

        public event EventHandler ValueChanged;

        public IpAddressGroup();
        private string GetCurrentInputValue();
        private bool IsInputValid();
        internal bool IsValueValid(string ipValue);
        protected override void OnInputChanged(VisualInputBase input);
        protected override void OnLostFocus();
        private void OnValueChanged(EventArgs e);
        private int[] ParseIPv4Value(string ipValue);
        protected override void ResetValue();
        private void UpdateInputItems();
        private void UpdateValue();

        public string Value { get; set; }
    }
}

