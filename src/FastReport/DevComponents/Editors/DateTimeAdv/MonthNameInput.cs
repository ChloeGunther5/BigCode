namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;

    public class MonthNameInput : VisualStringListInput, IDateTimePartInput
    {
        private List<string> _Months;
        private int _MinValue = 1;
        private int _MaxValue = 12;
        private bool _UseAbbreviatedNames;

        protected override List<string> GetItems()
        {
            if (base.Items.Count == 12)
            {
                return base.GetItems();
            }
            if (this._Months == null)
            {
                this._Months = new List<string>(12);
                if (this._UseAbbreviatedNames)
                {
                    this._Months.AddRange(DateTimeInput.GetActiveCulture().DateTimeFormat.AbbreviatedMonthNames);
                }
                else
                {
                    this._Months.AddRange(DateTimeInput.GetActiveCulture().DateTimeFormat.MonthNames);
                }
                if ((this._Months.Count == 13) && (this._Months[12] == ""))
                {
                    this._Months.RemoveAt(12);
                }
            }
            return this._Months;
        }

        protected override bool ValidateNewInputStack(string s)
        {
            if (s.Length > 0)
            {
                int result = 0;
                int.TryParse(s, out result);
                if ((result > 0) && ((result >= this._MinValue) && (result <= this._MaxValue)))
                {
                    List<string> items = this.GetItems();
                    base.LastMatch = items[result - 1];
                    base.LastValidatedInputStack = s;
                    if (result > 1)
                    {
                        base.LastMatchComplete = true;
                    }
                    return true;
                }
            }
            bool flag = base.ValidateNewInputStack(s);
            if (flag && (base.LastValidatedInputStack.Length > 0))
            {
                int num2 = this.GetItems().IndexOf(base.LastMatch) + 1;
                if ((num2 < this._MinValue) || (num2 > this._MaxValue))
                {
                    return false;
                }
            }
            return flag;
        }

        int IDateTimePartInput.Value
        {
            get => 
                base.SelectedIndex + 1;
            set => 
                base.SelectedIndex = value - 1;
        }

        int IDateTimePartInput.MinValue
        {
            get => 
                this._MinValue;
            set
            {
                if (this._MinValue != value)
                {
                    this._MinValue = value;
                    if (!this.IsEmpty && (base.SelectedIndex < this._MinValue))
                    {
                        base.SelectedIndex = this._MinValue;
                    }
                }
            }
        }

        int IDateTimePartInput.MaxValue
        {
            get => 
                this._MaxValue;
            set
            {
                if (this._MaxValue != value)
                {
                    this._MaxValue = value;
                    if (!this.IsEmpty && (base.SelectedIndex > this._MaxValue))
                    {
                        base.SelectedIndex = this._MaxValue;
                    }
                }
            }
        }

        eDateTimePart IDateTimePartInput.Part =>
            eDateTimePart.Month;

        [DefaultValue(false)]
        public bool UseAbbreviatedNames
        {
            get => 
                this._UseAbbreviatedNames;
            set
            {
                if (this._UseAbbreviatedNames != value)
                {
                    this._UseAbbreviatedNames = value;
                    this._Months = null;
                    this.InvalidateArrange();
                }
            }
        }
    }
}

