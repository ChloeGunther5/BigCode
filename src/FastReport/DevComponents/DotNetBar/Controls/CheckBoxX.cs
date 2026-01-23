namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Data.SqlTypes;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [DefaultEvent("CheckedChanged"), ToolboxBitmap(typeof(CheckBoxX), "Controls.CheckBoxX.ico"), ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.CheckBoxXDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true)]
    public class CheckBoxX : BaseItemControl, ICommandSource
    {
        private const string DefaultCheckValueUnchecked = "N";
        private const string DefaultCheckValueChecked = "Y";
        private const object DefaultCheckValueIndeterminate = null;
        private FastReport.DevComponents.DotNetBar.CheckBoxItem m_CheckBox;
        private object m_CheckValue = "N";
        private object m_CheckValueUnchecked = "N";
        private object m_CheckValueChecked = "Y";
        private object m_CheckValueIndeterminate;
        private bool m_ConsiderEmptyStringAsNull = true;
        private CheckBoxXChangeEventHandler CheckedChanging;
        private CheckBoxXChangeEventHandler CheckedChangedEx;
        private EventHandler CheckedChanged;
        private EventHandler CheckValueChanged;
        private bool _EnableMnemonicWithAltKeyOnly;
        private ICommand _Command;
        private object _CommandParameter;

        public event EventHandler CheckedChanged
        {
            add
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand + value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand - value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CheckBoxXChangeEventHandler CheckedChangedEx
        {
            add
            {
                CheckBoxXChangeEventHandler checkedChangedEx = this.CheckedChangedEx;
                while (true)
                {
                    CheckBoxXChangeEventHandler comparand = checkedChangedEx;
                    CheckBoxXChangeEventHandler handler3 = comparand + value;
                    checkedChangedEx = Interlocked.CompareExchange<CheckBoxXChangeEventHandler>(ref this.CheckedChangedEx, handler3, comparand);
                    if (ReferenceEquals(checkedChangedEx, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CheckBoxXChangeEventHandler checkedChangedEx = this.CheckedChangedEx;
                while (true)
                {
                    CheckBoxXChangeEventHandler comparand = checkedChangedEx;
                    CheckBoxXChangeEventHandler handler3 = comparand - value;
                    checkedChangedEx = Interlocked.CompareExchange<CheckBoxXChangeEventHandler>(ref this.CheckedChangedEx, handler3, comparand);
                    if (ReferenceEquals(checkedChangedEx, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CheckBoxXChangeEventHandler CheckedChanging
        {
            add
            {
                CheckBoxXChangeEventHandler checkedChanging = this.CheckedChanging;
                while (true)
                {
                    CheckBoxXChangeEventHandler comparand = checkedChanging;
                    CheckBoxXChangeEventHandler handler3 = comparand + value;
                    checkedChanging = Interlocked.CompareExchange<CheckBoxXChangeEventHandler>(ref this.CheckedChanging, handler3, comparand);
                    if (ReferenceEquals(checkedChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CheckBoxXChangeEventHandler checkedChanging = this.CheckedChanging;
                while (true)
                {
                    CheckBoxXChangeEventHandler comparand = checkedChanging;
                    CheckBoxXChangeEventHandler handler3 = comparand - value;
                    checkedChanging = Interlocked.CompareExchange<CheckBoxXChangeEventHandler>(ref this.CheckedChanging, handler3, comparand);
                    if (ReferenceEquals(checkedChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler CheckValueChanged
        {
            add
            {
                EventHandler checkValueChanged = this.CheckValueChanged;
                while (true)
                {
                    EventHandler comparand = checkValueChanged;
                    EventHandler handler3 = comparand + value;
                    checkValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckValueChanged, handler3, comparand);
                    if (ReferenceEquals(checkValueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler checkValueChanged = this.CheckValueChanged;
                while (true)
                {
                    EventHandler comparand = checkValueChanged;
                    EventHandler handler3 = comparand - value;
                    checkValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckValueChanged, handler3, comparand);
                    if (ReferenceEquals(checkValueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public CheckBoxX()
        {
            base.SetStyle(ControlStyles.Selectable, true);
            this.m_CheckBox = new FastReport.DevComponents.DotNetBar.CheckBoxItem();
            this.m_CheckBox.VerticalPadding = 0;
            this.m_CheckBox.Style = eDotNetBarStyle.Office2007;
            this.m_CheckBox.CheckedChanging += new CheckBoxChangeEventHandler(this.OnCheckedChanging);
            this.m_CheckBox.CheckedChanged += new CheckBoxChangeEventHandler(this.OnCheckedChanged);
            this.HostItem = this.m_CheckBox;
        }

        private void AdjustSize()
        {
            if (this.AutoSize)
            {
                base.Size = base.PreferredSize;
            }
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        private System.Windows.Forms.CheckState GetCheckState(object value)
        {
            if (((this.m_CheckValueIndeterminate == null) && this.IsNull(value)) || ((this.m_CheckValueIndeterminate != null) && this.m_CheckValueIndeterminate.Equals(value)))
            {
                return System.Windows.Forms.CheckState.Indeterminate;
            }
            if (((this.m_CheckValueChecked == null) && this.IsNull(value)) || ((this.m_CheckValueChecked != null) && this.m_CheckValueChecked.Equals(value)))
            {
                return System.Windows.Forms.CheckState.Checked;
            }
            if (((this.m_CheckValueUnchecked == null) && this.IsNull(value)) || ((this.m_CheckValueUnchecked != null) && this.m_CheckValueUnchecked.Equals(value)))
            {
                return System.Windows.Forms.CheckState.Unchecked;
            }
            if (!(value is SqlBoolean))
            {
                return ((!(value is int?) || !this.ThreeState) ? (!(value is int) ? (!(value is long) ? (!(value is short) ? (!(value is float) ? (!(value is double) ? (!(value is byte) ? (!(value is uint) ? (!(value is ulong) ? (!(value as bool) ? System.Windows.Forms.CheckState.Indeterminate : (!((bool) value) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked)) : ((((ulong) value) == 0L) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked)) : ((((uint) value) == 0) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked)) : ((((byte) value) == 0) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked)) : ((!this.ThreeState || (((double) value) != -1.0)) ? ((((double) value) == 0.0) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked) : System.Windows.Forms.CheckState.Indeterminate)) : ((!this.ThreeState || (((float) value) != -1f)) ? ((((float) value) == 0f) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked) : System.Windows.Forms.CheckState.Indeterminate)) : ((!this.ThreeState || (((short) value) != -1)) ? ((((short) value) == 0) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked) : System.Windows.Forms.CheckState.Indeterminate)) : ((!this.ThreeState || (((long) value) != -1L)) ? ((((long) value) == 0L) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked) : System.Windows.Forms.CheckState.Indeterminate)) : ((!this.ThreeState || (((int) value) != -1)) ? ((((int) value) == 0) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked) : System.Windows.Forms.CheckState.Indeterminate)) : ((value != null) ? ((((int?) value).Value != 0) ? System.Windows.Forms.CheckState.Checked : System.Windows.Forms.CheckState.Unchecked) : System.Windows.Forms.CheckState.Indeterminate));
            }
            SqlBoolean flag = (SqlBoolean) value;
            return (!flag.IsTrue ? (!flag.IsNull ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Indeterminate) : System.Windows.Forms.CheckState.Checked);
        }

        private object GetCheckValue(System.Windows.Forms.CheckState cs) => 
            (cs != System.Windows.Forms.CheckState.Indeterminate) ? ((cs != System.Windows.Forms.CheckState.Unchecked) ? this.m_CheckValueChecked : this.m_CheckValueUnchecked) : this.m_CheckValueIndeterminate;

        public override unsafe Size GetPreferredSize(Size proposedSize)
        {
            if (!BarFunctions.IsHandleValid(this))
            {
                return base.GetPreferredSize(proposedSize);
            }
            if (this.Text.Length == 0)
            {
                return base.GetPreferredSize(proposedSize);
            }
            this.m_CheckBox.RecalcSize();
            Size size = this.m_CheckBox.Size;
            Size* sizePtr1 = &size;
            sizePtr1.Width += 2;
            Size* sizePtr2 = &size;
            sizePtr2.Height += 2;
            if (!this.TextVisible)
            {
                Size* sizePtr3 = &size;
                sizePtr3.Width += 2;
            }
            this.m_CheckBox.Bounds = this.GetItemBounds();
            return size;
        }

        private bool IsNull(object value) => 
            (value == null) || (((value is string) && ((((string) value) == string.Empty) && this.m_ConsiderEmptyStringAsNull)) || (value == DBNull.Value));

        private void OnCheckedChanged(object sender, CheckBoxChangeEventArgs e)
        {
            CheckBoxX oldchecked = null;
            if ((this.m_CheckBox.CheckBoxStyle == eCheckBoxStyle.RadioButton) && (this.m_CheckBox.Checked && (base.Parent != null)))
            {
                foreach (Control control in base.Parent.Controls)
                {
                    if (!ReferenceEquals(control, this))
                    {
                        CheckBoxX xx2 = control as CheckBoxX;
                        if ((xx2 != null) && (xx2.Checked && (xx2.CheckBoxStyle == eCheckBoxStyle.RadioButton)))
                        {
                            xx2.Checked = false;
                            oldchecked = xx2;
                        }
                    }
                }
            }
            if (this.Command != null)
            {
                this.Command.Checked = this.Checked;
            }
            CheckBoxXChangeEventArgs args = new CheckBoxXChangeEventArgs(oldchecked, this, e.EventSource);
            if (this.CheckedChangedEx != null)
            {
                this.CheckedChangedEx(this, args);
            }
            if (this.CheckedChanged != null)
            {
                this.CheckedChanged(this, new EventArgs());
            }
            if (this.GetCheckState(this.m_CheckValue) != this.CheckState)
            {
                this.m_CheckValue = this.GetCheckValue(this.CheckState);
            }
            if (this.CheckValueChanged != null)
            {
                this.CheckValueChanged(this, new EventArgs());
            }
            this.ExecuteCommand();
        }

        private void OnCheckedChanging(object sender, CheckBoxChangeEventArgs e)
        {
            CheckBoxXChangeEventArgs args = new CheckBoxXChangeEventArgs(null, this, e.EventSource);
            if ((this.m_CheckBox.CheckBoxStyle == eCheckBoxStyle.RadioButton) && (!this.m_CheckBox.Checked && (base.Parent != null)))
            {
                CheckBoxX oldchecked = null;
                foreach (Control control in base.Parent.Controls)
                {
                    if (!ReferenceEquals(control, this))
                    {
                        oldchecked = control as CheckBoxX;
                        if ((oldchecked != null) && (oldchecked.Checked && (oldchecked.CheckBoxStyle == eCheckBoxStyle.RadioButton)))
                        {
                            break;
                        }
                    }
                }
                args = new CheckBoxXChangeEventArgs(oldchecked, this, e.EventSource);
            }
            if (this.CheckedChanging != null)
            {
                this.CheckedChanging(this, args);
                e.Cancel = args.Cancel;
            }
        }

        private void OnCheckValueChanged()
        {
            System.Windows.Forms.CheckState checkState = this.GetCheckState(this.m_CheckValue);
            this.CheckState = checkState;
        }

        protected virtual void OnCommandChanged()
        {
            FastReport.DevComponents.DotNetBar.Command command = this.Command;
            if ((command != null) && (command.Checked != this.Checked))
            {
                this.SetChecked(command.Checked, eEventSource.Code);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (this.AutoSize)
            {
                this.AdjustSize();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space) && (base.Enabled && this.AutoCheck))
            {
                if (this.CheckBoxStyle == eCheckBoxStyle.CheckBox)
                {
                    this.SetChecked(!this.Checked, eEventSource.Keyboard);
                }
                else if (!this.Checked)
                {
                    this.SetChecked(true, eEventSource.Keyboard);
                }
            }
            base.OnKeyDown(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            this.AdjustSize();
        }

        protected override bool ProcessMnemonic(char charCode)
        {
            if (((!this.AutoCheck || (!base.CanSelect || (!IsMnemonic(charCode, this.Text) || (!base.Enabled || (this._EnableMnemonicWithAltKeyOnly && ((Control.ModifierKeys != Keys.Alt) && !this.Focused)))))) || this.m_CheckBox.IsUsingTextMarkup) || !base.Focus())
            {
                return false;
            }
            if (this.CheckBoxStyle == eCheckBoxStyle.CheckBox)
            {
                this.SetChecked(!this.Checked, eEventSource.Keyboard);
            }
            else if (!this.Checked)
            {
                this.SetChecked(true, eEventSource.Keyboard);
            }
            return true;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCheckSignSize()
        {
            this.CheckSignSize = new Size(13, 13);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.TextColor = Color.Empty;
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this.AutoSize)
            {
                Size preferredSize = base.PreferredSize;
                width = preferredSize.Width;
                height = preferredSize.Height;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        private void SetChecked(bool newValue, eEventSource source)
        {
            this.m_CheckBox.SetChecked(newValue, source);
        }

        private void SetChecked(System.Windows.Forms.CheckState newValue, eEventSource source)
        {
            this.m_CheckBox.SetChecked(newValue, source);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCheckSignSize() => 
            this.m_CheckBox.ShouldSerializeCheckSignSize();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            !this.m_CheckBox.TextColor.IsEmpty;

        [Category("Appearance"), Description("Indicates size of the check or radio sign. Default value is 13x13.")]
        public Size CheckSignSize
        {
            get => 
                this.m_CheckBox.CheckSignSize;
            set
            {
                this.m_CheckBox.CheckSignSize = value;
                this.RecalcLayout();
                base.Invalidate();
            }
        }

        [Description("Indicates whether text-markup support is enabled for controls Text property."), DefaultValue(true), Category("Appearance")]
        public bool EnableMarkup
        {
            get => 
                this.m_CheckBox.EnableMarkup;
            set => 
                this.m_CheckBox.EnableMarkup = value;
        }

        protected override MouseButtons MouseDownFocusButtons =>
            MouseButtons.XButton2 | MouseButtons.XButton1 | MouseButtons.Middle | MouseButtons.Right | MouseButtons.Left;

        [Browsable(true), Description("Indicates appearance style of the item. Default value is CheckBox. Item can also assume the style of radio-button."), DefaultValue(0), Category("Appearance")]
        public eCheckBoxStyle CheckBoxStyle
        {
            get => 
                this.m_CheckBox.CheckBoxStyle;
            set => 
                this.m_CheckBox.CheckBoxStyle = value;
        }

        [Description("Indicates the check box position relative to the text."), Browsable(true), DefaultValue(0), Category("Appearance")]
        public eCheckBoxPosition CheckBoxPosition
        {
            get => 
                this.m_CheckBox.CheckBoxPosition;
            set => 
                this.m_CheckBox.CheckBoxPosition = value;
        }

        [Bindable(true), DefaultValue(false), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Indicates whether item is checked or not.")]
        public virtual bool Checked
        {
            get => 
                this.m_CheckBox.Checked;
            set => 
                this.m_CheckBox.Checked = value;
        }

        [Browsable(true), Category("Appearance"), DefaultValue(true), Description("Indicates whether text assigned to the check box is visible.")]
        public bool TextVisible
        {
            get => 
                this.m_CheckBox.TextVisible;
            set
            {
                this.m_CheckBox.TextVisible = value;
                this.RecalcLayout();
            }
        }

        [Description("Indicates text color."), Browsable(true), Category("Appearance")]
        public Color TextColor
        {
            get => 
                this.m_CheckBox.TextColor;
            set => 
                this.m_CheckBox.TextColor = value;
        }

        [Browsable(false)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [DefaultValue(""), Localizable(true), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), Description("Indicates text associated with this button..")]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Localizable(true), Browsable(false)]
        public System.Windows.Forms.Padding Padding
        {
            get => 
                base.Padding;
            set => 
                base.Padding = value;
        }

        [DefaultValue(false), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true)]
        public override bool AutoSize
        {
            get => 
                base.AutoSize;
            set
            {
                if (this.AutoSize != value)
                {
                    base.AutoSize = value;
                    this.AdjustSize();
                }
            }
        }

        [Browsable(true), Description("Indicates whether the CheckBox will allow three check states rather than two."), Category("Behavior"), DefaultValue(false)]
        public bool ThreeState
        {
            get => 
                this.m_CheckBox.ThreeState;
            set => 
                this.m_CheckBox.ThreeState = value;
        }

        [Category("Behavior"), Description("Specifies the state of a control, such as a check box, that can be checked, unchecked, or set to an indeterminate state"), Browsable(true), DefaultValue(0)]
        public System.Windows.Forms.CheckState CheckState
        {
            get => 
                this.m_CheckBox.CheckState;
            set => 
                this.m_CheckBox.CheckState = value;
        }

        internal FastReport.DevComponents.DotNetBar.CheckBoxItem CheckBoxItem =>
            this.m_CheckBox;

        [Category("Behavior"), Description("Indicates whether mnemonic character assigned to control is processed only if Alt key is pressed"), DefaultValue(false)]
        public bool EnableMnemonicWithAltKeyOnly
        {
            get => 
                this._EnableMnemonicWithAltKeyOnly;
            set => 
                this._EnableMnemonicWithAltKeyOnly = value;
        }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether the Checked values and the item appearance are automatically changed when the Check-Box is clicked.")]
        public bool AutoCheck
        {
            get => 
                this.m_CheckBox.AutoCheck;
            set => 
                this.m_CheckBox.AutoCheck = value;
        }

        [Description("Indicates object that represents the Checked state of control."), DefaultValue("N"), Bindable(true), RefreshProperties(RefreshProperties.All), TypeConverter(typeof(StringConverter))]
        public object CheckValue
        {
            get => 
                this.m_CheckValue;
            set
            {
                this.m_CheckValue = value;
                this.OnCheckValueChanged();
            }
        }

        [Browsable(true), Description("Indicates whether empty string is consider as null value during CheckValue value comparison."), DefaultValue(true), Category("Behavior")]
        public bool ConsiderEmptyStringAsNull
        {
            get => 
                this.m_ConsiderEmptyStringAsNull;
            set => 
                this.m_ConsiderEmptyStringAsNull = value;
        }

        [DefaultValue((string) null), TypeConverter(typeof(StringConverter)), Description("Represents the Indeterminate state value of check box when CheckValue property is set to that value"), Browsable(true), Category("Behavior")]
        public object CheckValueIndeterminate
        {
            get => 
                this.m_CheckValueIndeterminate;
            set
            {
                this.m_CheckValueIndeterminate = value;
                this.OnCheckValueChanged();
            }
        }

        [TypeConverter(typeof(StringConverter)), Description("Represents the Checked state value of check box when CheckValue property is set to that value"), Browsable(true), DefaultValue("Y"), Category("Behavior")]
        public object CheckValueChecked
        {
            get => 
                this.m_CheckValueChecked;
            set
            {
                this.m_CheckValueChecked = value;
                this.OnCheckValueChanged();
            }
        }

        [Browsable(true), Category("Behavior"), TypeConverter(typeof(StringConverter)), Description("Represents the Unchecked state value of check box when CheckValue property is set to that value"), DefaultValue("N")]
        public object CheckValueUnchecked
        {
            get => 
                this.m_CheckValueUnchecked;
            set
            {
                this.m_CheckValueUnchecked = value;
                this.OnCheckValueChanged();
            }
        }

        [Description("Indicates custom image that is displayed instead default check box representation when check box is checked"), Category("CheckBox Images"), DefaultValue((string) null)]
        public Image CheckBoxImageChecked
        {
            get => 
                this.m_CheckBox.CheckBoxImageChecked;
            set => 
                this.m_CheckBox.CheckBoxImageChecked = value;
        }

        [Category("CheckBox Images"), Description("Indicates custom image that is displayed instead default check box representation when check box is unchecked"), DefaultValue((string) null)]
        public Image CheckBoxImageUnChecked
        {
            get => 
                this.m_CheckBox.CheckBoxImageUnChecked;
            set => 
                this.m_CheckBox.CheckBoxImageUnChecked = value;
        }

        [DefaultValue((string) null), Category("CheckBox Images"), Description("Indicates custom image that is displayed instead default check box representation when check box is in indeterminate state")]
        public Image CheckBoxImageIndeterminate
        {
            get => 
                this.m_CheckBox.CheckBoxImageIndeterminate;
            set => 
                this.m_CheckBox.CheckBoxImageIndeterminate = value;
        }

        [Description("Indicates the command assigned to the item."), Category("Commands"), DefaultValue((string) null)]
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

        [DefaultValue((string) null), TypeConverter(typeof(StringConverter)), Description("Indicates user defined data value that can be passed to the command when it is executed."), Browsable(true), Localizable(true), Category("Commands")]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }
    }
}

