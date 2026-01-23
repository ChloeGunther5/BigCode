namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.SliderDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("ValueChanged"), ComVisible(false), ToolboxBitmap(typeof(Slider), "Controls.Slider.ico")]
    public class Slider : BaseItemControl, ICommandSource
    {
        private FastReport.DevComponents.DotNetBar.SliderItem m_Slider = new FastReport.DevComponents.DotNetBar.SliderItem();
        private EventHandler ValueChanged;
        private CancelIntValueEventHandler ValueChanging;
        private EventHandler IncreaseButtonClick;
        private EventHandler DecreaseButtonClick;
        private ICommand _Command;
        private object _CommandParameter;

        public event EventHandler DecreaseButtonClick
        {
            add
            {
                EventHandler decreaseButtonClick = this.DecreaseButtonClick;
                while (true)
                {
                    EventHandler comparand = decreaseButtonClick;
                    EventHandler handler3 = comparand + value;
                    decreaseButtonClick = Interlocked.CompareExchange<EventHandler>(ref this.DecreaseButtonClick, handler3, comparand);
                    if (ReferenceEquals(decreaseButtonClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler decreaseButtonClick = this.DecreaseButtonClick;
                while (true)
                {
                    EventHandler comparand = decreaseButtonClick;
                    EventHandler handler3 = comparand - value;
                    decreaseButtonClick = Interlocked.CompareExchange<EventHandler>(ref this.DecreaseButtonClick, handler3, comparand);
                    if (ReferenceEquals(decreaseButtonClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler IncreaseButtonClick
        {
            add
            {
                EventHandler increaseButtonClick = this.IncreaseButtonClick;
                while (true)
                {
                    EventHandler comparand = increaseButtonClick;
                    EventHandler handler3 = comparand + value;
                    increaseButtonClick = Interlocked.CompareExchange<EventHandler>(ref this.IncreaseButtonClick, handler3, comparand);
                    if (ReferenceEquals(increaseButtonClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler increaseButtonClick = this.IncreaseButtonClick;
                while (true)
                {
                    EventHandler comparand = increaseButtonClick;
                    EventHandler handler3 = comparand - value;
                    increaseButtonClick = Interlocked.CompareExchange<EventHandler>(ref this.IncreaseButtonClick, handler3, comparand);
                    if (ReferenceEquals(increaseButtonClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ValueChanged
        {
            add
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand + value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand - value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CancelIntValueEventHandler ValueChanging
        {
            add
            {
                CancelIntValueEventHandler valueChanging = this.ValueChanging;
                while (true)
                {
                    CancelIntValueEventHandler comparand = valueChanging;
                    CancelIntValueEventHandler handler3 = comparand + value;
                    valueChanging = Interlocked.CompareExchange<CancelIntValueEventHandler>(ref this.ValueChanging, handler3, comparand);
                    if (ReferenceEquals(valueChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelIntValueEventHandler valueChanging = this.ValueChanging;
                while (true)
                {
                    CancelIntValueEventHandler comparand = valueChanging;
                    CancelIntValueEventHandler handler3 = comparand - value;
                    valueChanging = Interlocked.CompareExchange<CancelIntValueEventHandler>(ref this.ValueChanging, handler3, comparand);
                    if (ReferenceEquals(valueChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public Slider()
        {
            this.m_Slider.Style = eDotNetBarStyle.Office2007;
            this.m_Slider.ValueChanged += new EventHandler(this.SliderValueChanged);
            this.m_Slider.ValueChanging += new CancelIntValueEventHandler(this.SliderValueChanging);
            this.m_Slider.IncreaseButtonClick += new EventHandler(this.SliderIncreaseButtonClick);
            this.m_Slider.DecreaseButtonClick += new EventHandler(this.SliderDecreaseButtonClick);
            this.HostItem = this.m_Slider;
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        protected virtual void OnCommandChanged()
        {
        }

        protected virtual void OnDecreaseButtonClick(EventArgs e)
        {
            EventHandler decreaseButtonClick = this.DecreaseButtonClick;
            if (decreaseButtonClick != null)
            {
                decreaseButtonClick(this, e);
            }
        }

        protected virtual void OnIncreaseButtonClick(EventArgs e)
        {
            EventHandler increaseButtonClick = this.IncreaseButtonClick;
            if (increaseButtonClick != null)
            {
                increaseButtonClick(this, e);
            }
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            if (this.ValueChanged != null)
            {
                this.ValueChanged(this, e);
            }
        }

        protected virtual void OnValueChanging(CancelIntValueEventArgs e)
        {
            if (this.ValueChanging != null)
            {
                this.ValueChanging(this, e);
            }
        }

        public void PerformStep()
        {
            this.m_Slider.PerformStep();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left)
            {
                this.m_Slider.Increment(-this.m_Slider.Step, eEventSource.Keyboard);
                return true;
            }
            if (keyData != Keys.Right)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }
            this.m_Slider.Increment(this.m_Slider.Step, eEventSource.Keyboard);
            return true;
        }

        public override void RecalcLayout()
        {
            Rectangle itemBounds = this.GetItemBounds();
            this.m_Slider.Width = Math.Max(itemBounds.Width - (this.m_Slider.LabelVisible ? this.m_Slider.LabelWidth : 0), 30);
            base.RecalcLayout();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.m_Slider.ResetTextColor();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            this.m_Slider.ShouldSerializeTextColor();

        private void SliderDecreaseButtonClick(object sender, EventArgs e)
        {
            this.OnDecreaseButtonClick(e);
        }

        private void SliderIncreaseButtonClick(object sender, EventArgs e)
        {
            this.OnIncreaseButtonClick(e);
        }

        private void SliderValueChanged(object sender, EventArgs e)
        {
            this.OnValueChanged(e);
            this.ExecuteCommand();
        }

        private void SliderValueChanging(object sender, CancelIntValueEventArgs e)
        {
            this.OnValueChanging(e);
        }

        [Description("Indicates whether text-markup support is enabled for controls Text property."), DefaultValue(true), Category("Appearance")]
        public bool EnableMarkup
        {
            get => 
                this.m_Slider.EnableMarkup;
            set => 
                this.m_Slider.EnableMarkup = value;
        }

        [Browsable(true), Category("Layout"), Description("Indicates text label position in relationship to the slider"), DefaultValue(0)]
        public eSliderLabelPosition LabelPosition
        {
            get => 
                this.m_Slider.LabelPosition;
            set => 
                this.m_Slider.LabelPosition = value;
        }

        [Category("Behavior"), DefaultValue(true), Browsable(true), Description("Gets or sets whether the label text is displayed."), DevCoBrowsable(true)]
        public bool LabelVisible
        {
            get => 
                this.m_Slider.LabelVisible;
            set => 
                this.m_Slider.LabelVisible = value;
        }

        [DevCoBrowsable(true), Description("Indicates width of the label part of the item in pixels."), Browsable(true), DefaultValue(0x26), Category("Layout")]
        public int LabelWidth
        {
            get => 
                this.m_Slider.LabelWidth;
            set => 
                this.m_Slider.LabelWidth = value;
        }

        [Category("Behavior"), DefaultValue(100), DevCoBrowsable(true), Browsable(true), Description("Gets or sets the maximum value of the range of the control.")]
        public int Maximum
        {
            get => 
                this.m_Slider.Maximum;
            set => 
                this.m_Slider.Maximum = value;
        }

        [Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Behavior"), Description("Gets or sets the minimum value of the range of the control.")]
        public int Minimum
        {
            get => 
                this.m_Slider.Minimum;
            set => 
                this.m_Slider.Minimum = value;
        }

        [DevCoBrowsable(true), Browsable(true), Description("Gets or sets the current position of the slider."), Category("Behavior")]
        public int Value
        {
            get => 
                this.m_Slider.Value;
            set => 
                this.m_Slider.Value = value;
        }

        [Description("Gets or sets the amount by which a call to the PerformStep method increases the current position of the slider."), DefaultValue(1), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public int Step
        {
            get => 
                this.m_Slider.Step;
            set => 
                this.m_Slider.Step = value;
        }

        [Browsable(true), Description("Indicates color of the label text."), Category("Appearance")]
        public Color TextColor
        {
            get => 
                this.m_Slider.TextColor;
            set => 
                this.m_Slider.TextColor = value;
        }

        [Browsable(false)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [DefaultValue(true), Description("Indicates whether vertical line track marker is displayed on the slide line."), Browsable(true), Category("Appearance")]
        public virtual bool TrackMarker
        {
            get => 
                this.m_Slider.TrackMarker;
            set => 
                this.m_Slider.TrackMarker = value;
        }

        [Browsable(true), Description("Indicates tooltip for the Increase button of the slider."), DefaultValue(""), Localizable(true), Category("Appearance")]
        public string IncreaseTooltip
        {
            get => 
                this.m_Slider.IncreaseTooltip;
            set => 
                this.m_Slider.IncreaseTooltip = value;
        }

        [Browsable(true), DefaultValue(""), Description("Indicates tooltip for the Increase button of the slider."), Localizable(true), Category("Appearance")]
        public string DecreaseTooltip
        {
            get => 
                this.m_Slider.DecreaseTooltip;
            set => 
                this.m_Slider.DecreaseTooltip = value;
        }

        [Description("Indicates slider orientation."), DefaultValue(0), Category("Appearance")]
        public eOrientation SliderOrientation
        {
            get => 
                this.m_Slider.SliderOrientation;
            set
            {
                this.m_Slider.SliderOrientation = value;
                this.RecalcLayout();
            }
        }

        internal FastReport.DevComponents.DotNetBar.SliderItem SliderItem =>
            this.m_Slider;

        [Description("Indicates the command assigned to the item."), DefaultValue((string) null), Category("Commands")]
        public FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                (FastReport.DevComponents.DotNetBar.Command) ((ICommandSource) this).Command;
            set => 
                ((ICommandSource) this).Command = value;
        }

        ICommand ICommandSource.Command
        {
            get => 
                this._Command;
            set
            {
                bool flag = false;
                if (!ReferenceEquals(this._Command, value))
                {
                    flag = true;
                }
                if (this._Command != null)
                {
                    CommandManager.UnRegisterCommandSource(this, this._Command);
                }
                this._Command = value;
                if (value != null)
                {
                    CommandManager.RegisterCommand(this, value);
                }
                if (flag)
                {
                    this.OnCommandChanged();
                }
            }
        }

        [Localizable(true), TypeConverter(typeof(StringConverter)), Description("Indicates user defined data value that can be passed to the command when it is executed."), Category("Commands"), DefaultValue((string) null), Browsable(true)]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }
    }
}

