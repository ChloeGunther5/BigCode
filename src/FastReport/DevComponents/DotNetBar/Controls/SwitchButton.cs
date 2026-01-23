namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Data.SqlTypes;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(SwitchButton), "Controls.SwitchButton.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.SwitchButtonDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("ValueChanged"), ToolboxItem(true), DefaultBindingProperty("Value"), DefaultProperty("Value"), ComVisible(false)]
    public class SwitchButton : BaseItemControl, ICommandSource
    {
        private const string DefaultValueFalse = "N";
        private const string DefaultValueTrue = "Y";
        private EventHandler ValueChanging;
        private EventHandler ValueChanged;
        private SwitchButtonItem _SwitchButton;
        private object _ValueObject = "N";
        private object _ValueFalse = "N";
        private object _ValueTrue = "Y";
        private EventHandler ValueObjectChanged;
        private ICommand _Command;
        private object _CommandParameter;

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

        public event EventHandler ValueChanging
        {
            add
            {
                EventHandler valueChanging = this.ValueChanging;
                while (true)
                {
                    EventHandler comparand = valueChanging;
                    EventHandler handler3 = comparand + value;
                    valueChanging = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanging, handler3, comparand);
                    if (ReferenceEquals(valueChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler valueChanging = this.ValueChanging;
                while (true)
                {
                    EventHandler comparand = valueChanging;
                    EventHandler handler3 = comparand - value;
                    valueChanging = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanging, handler3, comparand);
                    if (ReferenceEquals(valueChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after ValueObject property changes.")]
        public event EventHandler ValueObjectChanged
        {
            add
            {
                EventHandler valueObjectChanged = this.ValueObjectChanged;
                while (true)
                {
                    EventHandler comparand = valueObjectChanged;
                    EventHandler handler3 = comparand + value;
                    valueObjectChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueObjectChanged, handler3, comparand);
                    if (ReferenceEquals(valueObjectChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler valueObjectChanged = this.ValueObjectChanged;
                while (true)
                {
                    EventHandler comparand = valueObjectChanged;
                    EventHandler handler3 = comparand - value;
                    valueObjectChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueObjectChanged, handler3, comparand);
                    if (ReferenceEquals(valueObjectChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public SwitchButton()
        {
            base.SetStyle(ControlStyles.Selectable, true);
            this._SwitchButton = new SwitchButtonItem();
            this._SwitchButton.TextVisible = false;
            this._SwitchButton.ValueChanging += new EventHandler(this.SwitchButtonItemValueChanging);
            this._SwitchButton.ValueChanged += new EventHandler(this.SwitchButtonItemValueChanged);
            this.HostItem = this._SwitchButton;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void CancelAnimation()
        {
            this._SwitchButton.CancelAnimation();
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        public override Size GetPreferredSize(Size proposedSize) => 
            (this._SwitchButton == null) ? base.GetPreferredSize(proposedSize) : this._SwitchButton.GetPreferredSize();

        private bool GetValue(object value) => 
            ((this._ValueTrue == null) || !this._ValueTrue.Equals(value)) ? (((this._ValueFalse != null) || !this.IsNull(value)) ? (((this._ValueFalse == null) || !this._ValueFalse.Equals(value)) && (!(value is SqlBoolean) ? (!(value is int?) ? (!(value is int) ? (!(value is long) ? (!(value is short) ? (!(value is float) ? (!(value is double) ? (!(value is byte) ? (!(value is uint) ? (!(value is ulong) ? ((value as bool) && ((bool) value)) : (((ulong) value) != 0L)) : (((uint) value) != 0)) : (((byte) value) != 0)) : (((double) value) != 0.0)) : (((float) value) != 0f)) : (((short) value) != 0)) : (((long) value) != 0L)) : (((int) value) != 0)) : ((value != null) ? (((int?) value).Value != 0) : false)) : ((SqlBoolean) value).IsTrue)) : false) : true;

        private object GetValueObject(bool value) => 
            value ? this._ValueTrue : this._ValueFalse;

        private bool IsNull(object value) => 
            (value == null) || (((value is string) && (((string) value) == string.Empty)) || (value == DBNull.Value));

        protected virtual void OnCommandChanged()
        {
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            this.RecalcLayout();
            base.OnHandleCreated(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space) && (base.Enabled && !this.IsReadOnly))
            {
                this._SwitchButton.SetValueAndAnimate(!this._SwitchButton.Value, eEventSource.Keyboard);
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            this._SwitchButton.Margin.Bottom = base.Padding.Bottom;
            this._SwitchButton.Margin.Top = base.Padding.Top;
            this._SwitchButton.Margin.Left = base.Padding.Left;
            this._SwitchButton.Margin.Right = base.Padding.Right;
            base.OnPaddingChanged(e);
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler valueChanged = this.ValueChanged;
            if (valueChanged != null)
            {
                valueChanged(this, e);
            }
        }

        protected virtual void OnValueChanging(EventArgs e)
        {
            EventHandler valueChanging = this.ValueChanging;
            if (valueChanging != null)
            {
                valueChanging(this, e);
            }
        }

        private void OnValueObjectChanged()
        {
            bool flag = this.GetValue(this._ValueObject);
            this.Value = flag;
        }

        protected virtual void OnValueObjectChanged(EventArgs e)
        {
            EventHandler valueObjectChanged = this.ValueObjectChanged;
            if (valueObjectChanged != null)
            {
                valueObjectChanged(this, e);
            }
        }

        public override void RecalcLayout()
        {
            if (this._SwitchButton != null)
            {
                this._SwitchButton.ButtonWidth = Math.Max(4, base.Width - base.Padding.Horizontal);
                this._SwitchButton.ButtonHeight = Math.Max(4, base.Height - base.Padding.Vertical);
                base.RecalcLayout();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderColor()
        {
            this.BorderColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOffBackColor()
        {
            this.OffBackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOffTextColor()
        {
            this.OffTextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOnBackColor()
        {
            this.OnBackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOnTextColor()
        {
            this.OnTextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetReadOnlyMarkerColor()
        {
            this._SwitchButton.ResetReadOnlyMarkerColor();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSwitchBackColor()
        {
            this.SwitchBackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSwitchBorderColor()
        {
            this.SwitchBorderColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.TextColor = Color.Empty;
        }

        public void SetValue(bool newValue, eEventSource source)
        {
            this._SwitchButton.SetValue(newValue, source);
        }

        public void SetValueAndAnimate(bool value, eEventSource source)
        {
            this._SwitchButton.SetValueAndAnimate(value, source);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor() => 
            this._SwitchButton.ShouldSerializeBorderColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOffBackColor() => 
            this._SwitchButton.ShouldSerializeOffBackColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOffTextColor() => 
            this._SwitchButton.ShouldSerializeOffTextColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOnBackColor() => 
            this._SwitchButton.ShouldSerializeOnBackColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOnTextColor() => 
            this._SwitchButton.ShouldSerializeOnTextColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeReadOnlyMarkerColor() => 
            this._SwitchButton.ShouldSerializeReadOnlyMarkerColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSwitchBackColor() => 
            this._SwitchButton.ShouldSerializeSwitchBackColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSwitchBorderColor() => 
            this._SwitchButton.ShouldSerializeSwitchBorderColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            this._SwitchButton.ShouldSerializeTextColor();

        private void SwitchButtonItemValueChanged(object sender, EventArgs e)
        {
            this._ValueObject = this.GetValueObject(this.Value);
            this.ExecuteCommand();
            this.OnValueChanged(e);
            this.OnValueObjectChanged(e);
        }

        private void SwitchButtonItemValueChanging(object sender, EventArgs e)
        {
            this.OnValueChanging(e);
        }

        [DefaultValue(false), Description("Indicates switch value."), Bindable(true), Category("Appearance")]
        public bool Value
        {
            get => 
                this._SwitchButton.Value;
            set => 
                this._SwitchButton.Value = value;
        }

        [Description("Indicates item border color."), Category("Appearance")]
        public Color BorderColor
        {
            get => 
                this._SwitchButton.BorderColor;
            set => 
                this._SwitchButton.BorderColor = value;
        }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether state transition animation is enabled.")]
        public bool AnimationEnabled
        {
            get => 
                this._SwitchButton.AnimationEnabled;
            set => 
                this._SwitchButton.AnimationEnabled = value;
        }

        protected override Size DefaultSize =>
            new Size(0x42, 0x16);

        [Description("Indicates color of OFF state background."), Category("Appearance")]
        public Color OffBackColor
        {
            get => 
                this._SwitchButton.OffBackColor;
            set => 
                this._SwitchButton.OffBackColor = value;
        }

        [Description("Indicates color of ON state background."), Category("Appearance")]
        public Color OnBackColor
        {
            get => 
                this._SwitchButton.OnBackColor;
            set => 
                this._SwitchButton.OnBackColor = value;
        }

        [Category("Appearance"), Description("Indicates color of ON state text.")]
        public Color OnTextColor
        {
            get => 
                this._SwitchButton.OnTextColor;
            set => 
                this._SwitchButton.OnTextColor = value;
        }

        [Category("Appearance"), Description("Indicates color of OFF state text.")]
        public Color OffTextColor
        {
            get => 
                this._SwitchButton.OffTextColor;
            set => 
                this._SwitchButton.OffTextColor = value;
        }

        [Category("Appearance"), Description("Indicates border color of the button switch.")]
        public Color SwitchBorderColor
        {
            get => 
                this._SwitchButton.SwitchBorderColor;
            set => 
                this._SwitchButton.SwitchBorderColor = value;
        }

        [Description("Indicates background color of the switch button."), Category("Appearance")]
        public Color SwitchBackColor
        {
            get => 
                this._SwitchButton.SwitchBackColor;
            set => 
                this._SwitchButton.SwitchBackColor = value;
        }

        [Category("Appearance"), Browsable(false), Description("Indicates text color.")]
        public Color TextColor
        {
            get => 
                this._SwitchButton.TextColor;
            set => 
                this._SwitchButton.TextColor = value;
        }

        [Description("Indicates font that is used to draw ON/OFF text on the switch button."), DefaultValue((string) null), Category("Appearance")]
        public Font SwitchFont
        {
            get => 
                this._SwitchButton.SwitchFont;
            set => 
                this._SwitchButton.SwitchFont = value;
        }

        [Localizable(true), Description("Indicates text that is displayed on switch when Value property is set to true."), DefaultValue("ON"), Category("Appearance")]
        public string OnText
        {
            get => 
                this._SwitchButton.OnText;
            set => 
                this._SwitchButton.OnText = value;
        }

        [DefaultValue("OFF"), Category("Appearance"), Description("Indicates text that is displayed on switch when Value property is set to true."), Localizable(true)]
        public string OffText
        {
            get => 
                this._SwitchButton.OffText;
            set => 
                this._SwitchButton.OffText = value;
        }

        [Browsable(false)]
        public override eDotNetBarStyle Style
        {
            get => 
                base.Style;
            set => 
                base.Style = value;
        }

        [Browsable(false)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Browsable(false)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [Description("Indicates width in pixels of the switch part of the button."), DefaultValue(0x1c), Category("Appearance")]
        public int SwitchWidth
        {
            get => 
                this._SwitchButton.SwitchWidth;
            set => 
                this._SwitchButton.SwitchWidth = value;
        }

        [Browsable(false)]
        public Rectangle SwitchBounds =>
            this._SwitchButton.SwitchBounds;

        [Browsable(false)]
        public Rectangle OnPartBounds =>
            this._SwitchButton.OnPartBounds;

        [Browsable(false)]
        public Rectangle OffPartBounds =>
            this._SwitchButton.OffPartBounds;

        [Category("Behavior"), Description("Indicates whether button is in read-only state meaning that it appears as enabled but user cannot change its state."), DefaultValue(false)]
        public bool IsReadOnly
        {
            get => 
                this._SwitchButton.IsReadOnly;
            set => 
                this._SwitchButton.IsReadOnly = value;
        }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether lock marker is visible on face of the control when IsReadOnly is set to true.")]
        public bool ShowReadOnlyMarker
        {
            get => 
                this._SwitchButton.ShowReadOnlyMarker;
            set => 
                this._SwitchButton.ShowReadOnlyMarker = value;
        }

        [Description("Indicates color of read-only marker."), Category("Appearance")]
        public Color ReadOnlyMarkerColor
        {
            get => 
                this._SwitchButton.ReadOnlyMarkerColor;
            set => 
                this._SwitchButton.ReadOnlyMarkerColor = value;
        }

        [DefaultValue("N"), Description("Indicates object that represents the Value state of control."), Bindable(true), RefreshProperties(RefreshProperties.All), TypeConverter(typeof(StringConverter))]
        public object ValueObject
        {
            get => 
                this._ValueObject;
            set
            {
                this._ValueObject = value;
                this.OnValueObjectChanged();
            }
        }

        [Browsable(true), TypeConverter(typeof(StringConverter)), Category("Behavior"), Description("Represents the True state of Value when ValueObject property is set to that value."), DefaultValue("Y")]
        public object ValueTrue
        {
            get => 
                this._ValueTrue;
            set
            {
                this._ValueTrue = value;
                this.OnValueObjectChanged();
            }
        }

        [Description("Represents the False state of control when ValueObject property is set to that value."), Browsable(true), TypeConverter(typeof(StringConverter)), Category("Behavior"), DefaultValue("N")]
        public object ValueFalse
        {
            get => 
                this._ValueFalse;
            set
            {
                this._ValueFalse = value;
                this.OnValueObjectChanged();
            }
        }

        [Category("Commands"), Description("Indicates the command assigned to the item."), DefaultValue((string) null)]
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

        [TypeConverter(typeof(StringConverter)), DefaultValue((string) null), Category("Commands"), Description("Indicates user defined data value that can be passed to the command when it is executed."), Localizable(true), Browsable(true)]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }
    }
}

