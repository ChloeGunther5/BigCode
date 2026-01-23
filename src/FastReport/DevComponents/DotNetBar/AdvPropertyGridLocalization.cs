namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Threading;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false)]
    public class AdvPropertyGridLocalization : INotifyPropertyChanged
    {
        private string _CategorizeToolbarTooltip = "Categorized";
        private string _AlphabeticalToolbarTooltip = "Alphabetical";
        private string _ErrorSettingPropertyValueTooltip = "Error setting the value. ";
        private string _SearchBoxWatermarkText = "Quick Search";
        private PropertyChangedEventHandler PropertyChanged;

        public event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
                while (true)
                {
                    PropertyChangedEventHandler comparand = propertyChanged;
                    PropertyChangedEventHandler handler3 = comparand + value;
                    propertyChanged = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, handler3, comparand);
                    if (ReferenceEquals(propertyChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
                while (true)
                {
                    PropertyChangedEventHandler comparand = propertyChanged;
                    PropertyChangedEventHandler handler3 = comparand - value;
                    propertyChanged = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, handler3, comparand);
                    if (ReferenceEquals(propertyChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        private void OnAplhabeticalToolbarTooltipChanged(string oldValue, string newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("AlphabeticalToolbarTooltip"));
        }

        private void OnCategorizeToolbarTooltipChanged(string oldValue, string newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("CategorizeToolbarTooltip"));
        }

        private void OnErrorSettingPropertyValueTooltipChanged(string oldValue, string newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("ErrorSettingPropertyValueTooltip"));
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
            if (propertyChanged != null)
            {
                propertyChanged(this, e);
            }
        }

        private void OnSearchBoxWatermarkTextChanged(string oldValue, string newValue)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs("SearchBoxWatermarkText"));
        }

        [DefaultValue("Categorized"), Localizable(true), Description("Tooltip used by Categorize toolbar button")]
        public string CategorizeToolbarTooltip
        {
            get => 
                this._CategorizeToolbarTooltip;
            set
            {
                if (value != this._CategorizeToolbarTooltip)
                {
                    string oldValue = this._CategorizeToolbarTooltip;
                    this._CategorizeToolbarTooltip = value;
                    this.OnCategorizeToolbarTooltipChanged(oldValue, value);
                }
            }
        }

        [Localizable(true), DefaultValue("Alphabetical"), Description("Tooltip used by Alphabetical toolbar button")]
        public string AlphabeticalToolbarTooltip
        {
            get => 
                this._AlphabeticalToolbarTooltip;
            set
            {
                if (value != this._AlphabeticalToolbarTooltip)
                {
                    string oldValue = this._AlphabeticalToolbarTooltip;
                    this._AlphabeticalToolbarTooltip = value;
                    this.OnAplhabeticalToolbarTooltipChanged(oldValue, value);
                }
            }
        }

        [Description(""), Localizable(true), DefaultValue("Error setting the value. ")]
        public string ErrorSettingPropertyValueTooltip
        {
            get => 
                this._ErrorSettingPropertyValueTooltip;
            set
            {
                if (value != this._ErrorSettingPropertyValueTooltip)
                {
                    string oldValue = this._ErrorSettingPropertyValueTooltip;
                    this._ErrorSettingPropertyValueTooltip = value;
                    this.OnErrorSettingPropertyValueTooltipChanged(oldValue, value);
                }
            }
        }

        [Localizable(true), Description("Indicates watermark text displayed in search text-box."), DefaultValue("Quick Search")]
        public string SearchBoxWatermarkText
        {
            get => 
                this._SearchBoxWatermarkText;
            set
            {
                if (value != this._SearchBoxWatermarkText)
                {
                    string oldValue = this._SearchBoxWatermarkText;
                    this._SearchBoxWatermarkText = value;
                    this.OnSearchBoxWatermarkTextChanged(oldValue, value);
                }
            }
        }
    }
}

