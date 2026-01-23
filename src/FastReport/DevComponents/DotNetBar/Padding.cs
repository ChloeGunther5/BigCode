namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Threading;

    [TypeConverter(typeof(PaddingConvertor))]
    public class Padding : INotifyPropertyChanged
    {
        private int _Left;
        private int _Right;
        private int _Top;
        private int _Bottom;
        public static Padding Empty = new Padding(0);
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

        public Padding(int all)
        {
            this._Left = all;
            this._Right = all;
            this._Top = all;
            this._Bottom = all;
        }

        public Padding(int left, int right, int top, int bottom)
        {
            this._Left = left;
            this._Right = right;
            this._Top = top;
            this._Bottom = bottom;
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
            if (propertyChanged != null)
            {
                propertyChanged(this, e);
            }
        }

        [Description("Indicates the amount of Top padding."), NotifyParentProperty(true), Browsable(true), DefaultValue(0)]
        public int Top
        {
            get => 
                this._Top;
            set
            {
                this._Top = value;
                this.OnPropertyChanged(new PropertyChangedEventArgs("Top"));
            }
        }

        [DefaultValue(0), NotifyParentProperty(true), Description("Indicates the amount of Left padding."), Browsable(true)]
        public int Left
        {
            get => 
                this._Left;
            set
            {
                this._Left = value;
                this.OnPropertyChanged(new PropertyChangedEventArgs("Left"));
            }
        }

        [Description("Indicates the amount of Bottom padding."), DefaultValue(0), Browsable(true), NotifyParentProperty(true)]
        public int Bottom
        {
            get => 
                this._Bottom;
            set
            {
                this._Bottom = value;
                this.OnPropertyChanged(new PropertyChangedEventArgs("Bottom"));
            }
        }

        [NotifyParentProperty(true), Description("Indicates the amount of Right padding."), Browsable(true), DefaultValue(0)]
        public int Right
        {
            get => 
                this._Right;
            set
            {
                this._Right = value;
                this.OnPropertyChanged(new PropertyChangedEventArgs("Right"));
            }
        }

        [Browsable(false)]
        public int Horizontal =>
            this._Left + this._Right;

        [Browsable(false)]
        public int Vertical =>
            this._Top + this._Bottom;

        [Browsable(false)]
        public bool IsEmpty =>
            (this._Left == 0) && ((this._Right == 0) && ((this._Top == 0) && (this._Bottom == 0)));

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int All
        {
            get => 
                this._Top;
            set
            {
                this.Top = value;
                this.Bottom = value;
                this.Left = value;
                this.Right = value;
            }
        }
    }
}

