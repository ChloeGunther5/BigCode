namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.Editors.DateTimeAdv;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Windows.Forms;

    public class VisualIntegerInput : VisualNumericInput
    {
        private int _Value;
        private int _MinValue = -2147483648;
        private int _MaxValue = 0x7fffffff;
        private int _Increment = 1;
        private string _DisplayFormat = "";

        private void CheckInputComplete(bool sendNotification)
        {
            int nextPredictedValue = this.GetNextPredictedValue(this._Value);
            if (((this._Value == this._MaxValue) || ((this.ConvertToString(this._Value).Length >= this.ConvertToString(this._MaxValue).Length) && (this.ConvertToString(this._Value).Length >= this.ConvertToString(this._MinValue).Length))) || (nextPredictedValue > this._MaxValue))
            {
                this.InputComplete(sendNotification);
            }
            else if (this.IsLeadingZero && ((this.ConvertToString(this._Value).Length + 1) >= this.ConvertToString(this._MaxValue).Length))
            {
                this.InputComplete(sendNotification);
            }
        }

        private string ConvertToString(int i) => 
            this.ConvertToString(i, false);

        private string ConvertToString(int i, bool useFormat) => 
            this.ConvertToString(i, useFormat, false);

        private string ConvertToString(int i, bool useFormat, bool forceFormat)
        {
            if ((!forceFormat && (!useFormat || base.IsFocused)) || (this._DisplayFormat.Length == 0))
            {
                return this.FormatNumber(i);
            }
            IFormatProvider format = DateTimeInput.GetActiveCulture().GetFormat(typeof(NumberFormatInfo)) as IFormatProvider;
            return ((format == null) ? i.ToString(this._DisplayFormat) : i.ToString(this._DisplayFormat, format));
        }

        public override void DecreaseValue()
        {
            int i = this._Value - this._Increment;
            if (i > this._MaxValue)
            {
                i = this._MaxValue;
            }
            else if (i < this._MinValue)
            {
                i = this._MinValue;
            }
            if ((this._Value > this._MinValue) && (i < this._MinValue))
            {
                i = this._MinValue;
            }
            if (i >= this._MinValue)
            {
                this.SetValueDirect(this.FormatNumber(i));
                this.CheckInputComplete(false);
            }
            base.DecreaseValue();
        }

        private string FormatNumber(int i)
        {
            IFormatProvider format = DateTimeInput.GetActiveCulture().GetFormat(typeof(NumberFormatInfo)) as IFormatProvider;
            return ((format == null) ? i.ToString() : i.ToString(format));
        }

        protected override string GetInputStringValue() => 
            this.ConvertToString(this._Value);

        protected override string GetMeasureString()
        {
            string str = this.ConvertToString(this._Value, true);
            if (this.IsEmpty && base.AllowEmptyState)
            {
                str = "T";
            }
            else if ((base.InputStack == "-") && (this._Value == 0))
            {
                str = "-";
            }
            return str;
        }

        private int GetNextPredictedValue(int value)
        {
            string s = "";
            s = (value != 0) ? (this.ConvertToString(value) + "0") : "1";
            int result = value;
            int.TryParse(s, out result);
            return result;
        }

        protected override string GetRenderString() => 
            ((base.InputStack != "-") || (this._Value != 0)) ? ((!this.IsEmpty || !base.AllowEmptyState) ? this.ConvertToString(this._Value, true) : "") : "-";

        public override void IncreaseValue()
        {
            int i = this._Value + this._Increment;
            if (i > this._MaxValue)
            {
                i = this._MaxValue;
            }
            else if (i < this._MinValue)
            {
                i = this._MinValue;
            }
            if ((this._Value < this._MaxValue) && (i > this._MaxValue))
            {
                i = this._MaxValue;
            }
            if (i <= this._MaxValue)
            {
                if (this.IsEmpty && base.AllowEmptyState)
                {
                    i = Math.Max(0, this._MinValue);
                }
                this.SetValueDirect(this.FormatNumber(i));
                this.CheckInputComplete(false);
            }
            base.IncreaseValue();
        }

        protected override void NegateValue()
        {
            if (!this.IsEmpty && (this._MaxValue >= 0))
            {
                int i = -this._Value;
                this.SetValueDirect(this.FormatNumber(i));
            }
        }

        protected override void OnClipboardPaste()
        {
            if (!Clipboard.ContainsText())
            {
                base.OnClipboardPaste();
            }
            else
            {
                int result = 0;
                if ((int.TryParse(this.StripNonNumeric(Clipboard.GetText().Replace(" ", "")), out result) && ((result <= this._MaxValue) && (result >= this._MinValue))) && this.SetInputStack(result.ToString()))
                {
                    base.SetInputPosition(base.InputStack.Length);
                    this.OnInputKeyAccepted();
                }
            }
        }

        protected override void OnInputKeyAccepted()
        {
            this.CheckInputComplete(true);
            base.OnInputKeyAccepted();
        }

        protected override void OnInputStackChanged()
        {
            if (base.InputStack.Length <= 0)
            {
                if (base.AllowEmptyState)
                {
                    this.IsEmpty = true;
                }
                this.SetValue(0, true);
            }
            else
            {
                this.IsEmpty = false;
                if (base.InputStack == "-")
                {
                    this.SetValue(0, true);
                    return;
                }
                int i = int.Parse(base.InputStack);
                this.SetValue(i, true);
            }
            base.OnInputStackChanged();
        }

        protected override void OnLostFocus()
        {
            this.ValidateValue();
            base.OnLostFocus();
        }

        protected override void ResetValue()
        {
            int i = 0;
            if (this._MinValue > i)
            {
                i = this._MinValue;
            }
            if (i > this._MaxValue)
            {
                i = this._MaxValue;
            }
            this.SetValue(i);
            this.InvalidateArrange();
        }

        private void SetValue(int i)
        {
            this.SetValue(i, false);
        }

        private void SetValue(int i, bool raiseValueChanged)
        {
            bool flag = (this._Value != i) || raiseValueChanged;
            this._Value = i;
            if (flag)
            {
                this.OnValueChanged();
            }
            this.InvalidateArrange();
        }

        private void SetValueDirect(string s)
        {
            if (this.SetInputStack(s))
            {
                base.SetInputPosition(base.InputStack.Length);
            }
        }

        private string StripNonNumeric(string p)
        {
            string str = "";
            for (int i = 0; i < p.Length; i++)
            {
                char ch = p[i];
                if (ch.ToString() == this.NumberDecimalSeparator)
                {
                    break;
                }
                if (((p[i] >= '0') && (p[i] <= '9')) || ((i == 0) && (p[i] == '-')))
                {
                    str = str + p[i];
                }
                else if ((str.Length > 0) && (p[i].ToString() != this.NumberThousandsSeparator))
                {
                    break;
                }
            }
            return str;
        }

        protected override bool ValidateNewInputStack(string s)
        {
            if (s.Length <= 0)
            {
                return base.ValidateNewInputStack(s);
            }
            if ((s == "-") && base.AllowsNegativeValue)
            {
                return true;
            }
            int result = 0;
            return (int.TryParse(s, out result) && (((result <= this._MaxValue) || (this._MaxValue < 0)) ? ((result >= this._MinValue) || (this._MinValue >= 0)) : false));
        }

        protected virtual void ValidateValue()
        {
            if ((this._Value < this._MinValue) && !this.IsEmpty)
            {
                this.Value = this._MinValue;
            }
            else if ((this._Value > this._MaxValue) && !this.IsEmpty)
            {
                this.Value = this._MaxValue;
            }
        }

        public int MinValue
        {
            get => 
                this._MinValue;
            set
            {
                if (this._MinValue != value)
                {
                    this._MinValue = value;
                    base.AllowsNegativeValue = this._MinValue < 0;
                    if ((this._Value < this._MinValue) && (!this.IsEmpty || (this.IsEmpty && !base.AllowEmptyState)))
                    {
                        if (base.IsFocused)
                        {
                            this.SetValueDirect(this.FormatNumber(this._MinValue));
                        }
                        else
                        {
                            this.SetValue(this._MinValue);
                        }
                    }
                }
            }
        }

        public int MaxValue
        {
            get => 
                this._MaxValue;
            set
            {
                if (this._MaxValue != value)
                {
                    this._MaxValue = value;
                    if ((this._Value > this._MaxValue) && (!this.IsEmpty || (this.IsEmpty && !base.AllowEmptyState)))
                    {
                        if (base.IsFocused)
                        {
                            this.SetValueDirect(this.FormatNumber(this._MaxValue));
                        }
                        else
                        {
                            this.SetValue(this._MaxValue);
                        }
                    }
                }
            }
        }

        private string NumberDecimalSeparator =>
            DateTimeInput.GetActiveCulture().NumberFormat.NumberDecimalSeparator;

        private string NumberThousandsSeparator =>
            DateTimeInput.GetActiveCulture().NumberFormat.NumberGroupSeparator;

        [DefaultValue(1)]
        public int Increment
        {
            get => 
                this._Increment;
            set
            {
                value = Math.Abs(value);
                if (this._Increment != value)
                {
                    this._Increment = value;
                }
            }
        }

        [Browsable(false)]
        public virtual string Text =>
            (!this.IsEmpty || !base.AllowEmptyState) ? this.ConvertToString(this._Value, true, true) : "";

        public virtual int Value
        {
            get => 
                (this._Value >= this._MinValue) ? ((this._Value <= this._MaxValue) ? this._Value : this._MaxValue) : this._MinValue;
            set
            {
                if (value < this._MinValue)
                {
                    value = this._MinValue;
                }
                if (value > this._MaxValue)
                {
                    value = this._MaxValue;
                }
                this.SetValueDirect(this.ConvertToString(value));
                if (base.IsFocused)
                {
                    this.InputComplete(false);
                }
            }
        }

        [Description("Indicates Numeric String Format that is used to format the numeric value entered for display purpose.")]
        public string DisplayFormat
        {
            get => 
                this._DisplayFormat;
            set
            {
                if (value != null)
                {
                    this._DisplayFormat = value;
                }
            }
        }
    }
}

