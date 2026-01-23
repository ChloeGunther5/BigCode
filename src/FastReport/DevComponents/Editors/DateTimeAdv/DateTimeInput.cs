namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Threading;
    using System.Windows.Forms;

    [DefaultProperty("ValueObject"), Designer("FastReport.DevComponents.DotNetBar.Design.DateTimeInputDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(DotNetBarManager), "DateTimeInput.ico"), ToolboxItem(true), DefaultBindingProperty("ValueObject")]
    public class DateTimeInput : VisualControlBase, ICommandSource
    {
        private DateTimeGroup _DateInputGroup;
        private ButtonItem _PopupItem;
        private MonthCalendarItem _MonthCalendar;
        private TimeSelectorItem _TimeSelector;
        private LabelItem _Spacer;
        private EventHandler ValueChanged;
        private EventHandler ValueObjectChanged;
        private EventHandler FormatChanged;
        private CancelEventHandler ButtonClearClick;
        private CancelEventHandler ButtonDropDownClick;
        private ParseDateTimeValueEventHandler ParseValue;
        private EventHandler LockUpdateChanged;
        private bool _PopupCalendarKeyboardNavigationEnabled = true;
        public static DateTime DateTimeDefaults = DateTime.Today;
        private bool _ShowCheckBox;
        private bool _ShowUpDown;
        private eDateTimePickerFormat _Format = eDateTimePickerFormat.Short;
        private string _CustomFormat = "";
        private static CultureInfo _CurrentCulture = null;
        private bool _LockUpdateChecked = true;
        private InputButtonSettings _ButtonDropDown;
        private InputButtonSettings _ButtonClear;
        private bool _FireValueChangedOnPopupClose;
        private DateTime _CloseTime = DateTime.MinValue;
        private InputButtonSettings _ButtonFreeText;
        private bool _AutoSelectDate;
        private bool _AutoAdvance;
        private eDateTimeSelectorVisibility _DateTimeSelectorVisibility;
        private eTimeSelectorFormat _TimeSelectorTimeFormat;
        private ICommand _Command;
        private object _CommandParameter;
        private FreeTextEntryConversionEventHandler ConvertFreeTextEntry;
        private CancelEventHandler ButtonFreeTextClick;
        private bool _AutoResolveFreeTextEntries = true;
        private bool _AutoOffFreeTextEntry;
        private bool _FreeTextEntryMode;
        private FreeTextEntryBox _FreeTextEntryBox;

        public event CancelEventHandler ButtonClearClick
        {
            add
            {
                CancelEventHandler buttonClearClick = this.ButtonClearClick;
                while (true)
                {
                    CancelEventHandler comparand = buttonClearClick;
                    CancelEventHandler handler3 = comparand + value;
                    buttonClearClick = Interlocked.CompareExchange<CancelEventHandler>(ref this.ButtonClearClick, handler3, comparand);
                    if (ReferenceEquals(buttonClearClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelEventHandler buttonClearClick = this.ButtonClearClick;
                while (true)
                {
                    CancelEventHandler comparand = buttonClearClick;
                    CancelEventHandler handler3 = comparand - value;
                    buttonClearClick = Interlocked.CompareExchange<CancelEventHandler>(ref this.ButtonClearClick, handler3, comparand);
                    if (ReferenceEquals(buttonClearClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CancelEventHandler ButtonDropDownClick
        {
            add
            {
                CancelEventHandler buttonDropDownClick = this.ButtonDropDownClick;
                while (true)
                {
                    CancelEventHandler comparand = buttonDropDownClick;
                    CancelEventHandler handler3 = comparand + value;
                    buttonDropDownClick = Interlocked.CompareExchange<CancelEventHandler>(ref this.ButtonDropDownClick, handler3, comparand);
                    if (ReferenceEquals(buttonDropDownClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelEventHandler buttonDropDownClick = this.ButtonDropDownClick;
                while (true)
                {
                    CancelEventHandler comparand = buttonDropDownClick;
                    CancelEventHandler handler3 = comparand - value;
                    buttonDropDownClick = Interlocked.CompareExchange<CancelEventHandler>(ref this.ButtonDropDownClick, handler3, comparand);
                    if (ReferenceEquals(buttonDropDownClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event CancelEventHandler ButtonFreeTextClick
        {
            add
            {
                CancelEventHandler buttonFreeTextClick = this.ButtonFreeTextClick;
                while (true)
                {
                    CancelEventHandler comparand = buttonFreeTextClick;
                    CancelEventHandler handler3 = comparand + value;
                    buttonFreeTextClick = Interlocked.CompareExchange<CancelEventHandler>(ref this.ButtonFreeTextClick, handler3, comparand);
                    if (ReferenceEquals(buttonFreeTextClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelEventHandler buttonFreeTextClick = this.ButtonFreeTextClick;
                while (true)
                {
                    CancelEventHandler comparand = buttonFreeTextClick;
                    CancelEventHandler handler3 = comparand - value;
                    buttonFreeTextClick = Interlocked.CompareExchange<CancelEventHandler>(ref this.ButtonFreeTextClick, handler3, comparand);
                    if (ReferenceEquals(buttonFreeTextClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs if Free-Text entry value is not natively recognized by the control and provides you with opportunity to convert that value to the value control expects."), Category("Free-Text")]
        public event FreeTextEntryConversionEventHandler ConvertFreeTextEntry
        {
            add
            {
                FreeTextEntryConversionEventHandler convertFreeTextEntry = this.ConvertFreeTextEntry;
                while (true)
                {
                    FreeTextEntryConversionEventHandler comparand = convertFreeTextEntry;
                    FreeTextEntryConversionEventHandler handler3 = comparand + value;
                    convertFreeTextEntry = Interlocked.CompareExchange<FreeTextEntryConversionEventHandler>(ref this.ConvertFreeTextEntry, handler3, comparand);
                    if (ReferenceEquals(convertFreeTextEntry, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                FreeTextEntryConversionEventHandler convertFreeTextEntry = this.ConvertFreeTextEntry;
                while (true)
                {
                    FreeTextEntryConversionEventHandler comparand = convertFreeTextEntry;
                    FreeTextEntryConversionEventHandler handler3 = comparand - value;
                    convertFreeTextEntry = Interlocked.CompareExchange<FreeTextEntryConversionEventHandler>(ref this.ConvertFreeTextEntry, handler3, comparand);
                    if (ReferenceEquals(convertFreeTextEntry, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler FormatChanged
        {
            add
            {
                EventHandler formatChanged = this.FormatChanged;
                while (true)
                {
                    EventHandler comparand = formatChanged;
                    EventHandler handler3 = comparand + value;
                    formatChanged = Interlocked.CompareExchange<EventHandler>(ref this.FormatChanged, handler3, comparand);
                    if (ReferenceEquals(formatChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler formatChanged = this.FormatChanged;
                while (true)
                {
                    EventHandler comparand = formatChanged;
                    EventHandler handler3 = comparand - value;
                    formatChanged = Interlocked.CompareExchange<EventHandler>(ref this.FormatChanged, handler3, comparand);
                    if (ReferenceEquals(formatChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler LockUpdateChanged
        {
            add
            {
                EventHandler lockUpdateChanged = this.LockUpdateChanged;
                while (true)
                {
                    EventHandler comparand = lockUpdateChanged;
                    EventHandler handler3 = comparand + value;
                    lockUpdateChanged = Interlocked.CompareExchange<EventHandler>(ref this.LockUpdateChanged, handler3, comparand);
                    if (ReferenceEquals(lockUpdateChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler lockUpdateChanged = this.LockUpdateChanged;
                while (true)
                {
                    EventHandler comparand = lockUpdateChanged;
                    EventHandler handler3 = comparand - value;
                    lockUpdateChanged = Interlocked.CompareExchange<EventHandler>(ref this.LockUpdateChanged, handler3, comparand);
                    if (ReferenceEquals(lockUpdateChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ParseDateTimeValueEventHandler ParseValue
        {
            add
            {
                ParseDateTimeValueEventHandler parseValue = this.ParseValue;
                while (true)
                {
                    ParseDateTimeValueEventHandler comparand = parseValue;
                    ParseDateTimeValueEventHandler handler3 = comparand + value;
                    parseValue = Interlocked.CompareExchange<ParseDateTimeValueEventHandler>(ref this.ParseValue, handler3, comparand);
                    if (ReferenceEquals(parseValue, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ParseDateTimeValueEventHandler parseValue = this.ParseValue;
                while (true)
                {
                    ParseDateTimeValueEventHandler comparand = parseValue;
                    ParseDateTimeValueEventHandler handler3 = comparand - value;
                    parseValue = Interlocked.CompareExchange<ParseDateTimeValueEventHandler>(ref this.ParseValue, handler3, comparand);
                    if (ReferenceEquals(parseValue, comparand))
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

        private bool AcceptCustomValueObject(object value)
        {
            ParseDateTimeValueEventArgs e = new ParseDateTimeValueEventArgs(value);
            this.OnParseValue(e);
            if (e.IsParsed)
            {
                this.Value = e.ParsedValue;
            }
            return e.IsParsed;
        }

        private void ApplyFreeTextValue(object sender, EventArgs e)
        {
            if (this._FreeTextEntryBox != null)
            {
                if (string.IsNullOrEmpty(this._FreeTextEntryBox.Text))
                {
                    this.ValueObject = null;
                }
                else
                {
                    DateTime minValue;
                    if (this.ParseFreeTextValue(out minValue))
                    {
                        this.Value = minValue;
                    }
                    else
                    {
                        FreeTextEntryConversionEventArgs args = new FreeTextEntryConversionEventArgs(this._FreeTextEntryBox.Text);
                        this.OnConvertFreeTextEntry(args);
                        if (args.IsValueConverted)
                        {
                            if (args.ControlValue is DateTime)
                            {
                                this.Value = (DateTime) args.ControlValue;
                            }
                            else
                            {
                                if (args.ControlValue != null)
                                {
                                    throw new ArgumentException("ControlValue assigned is not DateTime type.");
                                }
                                this.ValueObject = null;
                            }
                        }
                        else if (this._AutoResolveFreeTextEntries)
                        {
                            minValue = DateTime.MinValue;
                            string str = this._FreeTextEntryBox.Text.ToLower();
                            if (str == "now")
                            {
                                minValue = DateTime.Now;
                            }
                            else if (str == "today")
                            {
                                minValue = DateTime.Today;
                            }
                            else if (str == "tomorrow")
                            {
                                minValue = DateTime.Today.AddDays(1.0);
                            }
                            else if (str == "yesterday")
                            {
                                minValue = DateTime.Today.AddDays(-1.0);
                            }
                            if (minValue == DateTime.MinValue)
                            {
                                this.ValueObject = null;
                            }
                            else
                            {
                                this.Value = minValue;
                            }
                        }
                    }
                }
            }
        }

        private void ClearButtonClick(object sender, EventArgs e)
        {
            CancelEventArgs args = new CancelEventArgs();
            this.OnButtonClearClick(args);
            if (!args.Cancel)
            {
                this.IsEmpty = true;
            }
        }

        public virtual void Copy()
        {
            if (this._DateInputGroup != null)
            {
                Clipboard.SetText(this.Text);
            }
        }

        protected override VisualItem CreateButton(InputButtonSettings buttonSettings)
        {
            VisualItem item = null;
            if (!ReferenceEquals(buttonSettings, this._ButtonDropDown))
            {
                item = base.CreateButton(buttonSettings);
            }
            else
            {
                item = new VisualDropDownButton();
                this.ApplyButtonSettings(buttonSettings, item as VisualButton);
            }
            VisualButton button = item as VisualButton;
            button.ClickAutoRepeat = false;
            if (ReferenceEquals(buttonSettings, this._ButtonClear))
            {
                if (buttonSettings.Image == null)
                {
                    button.Image = BarFunctions.LoadBitmap("SystemImages.DateReset.png");
                }
            }
            else if (ReferenceEquals(buttonSettings, this._ButtonFreeText))
            {
                if (buttonSettings.Image == null)
                {
                    button.Image = BarFunctions.LoadBitmap("SystemImages.FreeText.png");
                }
                button.Checked = buttonSettings.Checked;
            }
            return item;
        }

        protected override PopupItem CreatePopupItem()
        {
            ButtonItem item = new ButtonItem("sysPopupProvider");
            item.PopupClose += new EventHandler(this.DropDownPopupClose);
            ItemContainer container = new ItemContainer {
                LayoutOrientation = eOrientation.Horizontal,
                BackgroundStyle = { Padding = 4 }
            };
            MonthCalendarItem item2 = new MonthCalendarItem {
                CalendarDimensions = new Size(1, 1)
            };
            item2.DateChanged += new EventHandler(this.PopupSelectedDateChanged);
            container.SubItems.Add(item2);
            item.SubItems.Add(container);
            LabelItem item3 = new LabelItem {
                Width = 8,
                AutoCollapseOnClick = false,
                Visible = false
            };
            container.SubItems.Add(item3);
            TimeSelectorItem item4 = new TimeSelectorItem {
                SelectorType = eTimeSelectorType.MonthCalendarStyle
            };
            item4.SelectedTimeChanged += new EventHandler(this.TimeSelectorChanged);
            item4.TimeFormat = this._TimeSelectorTimeFormat;
            item4.Visible = false;
            container.SubItems.Add(item4);
            this._PopupItem = item;
            this._MonthCalendar = item2;
            this._TimeSelector = item4;
            this._Spacer = item3;
            this.UpdateTimeSelectorItemSize();
            return item;
        }

        protected override VisualItem CreateRootVisual()
        {
            this._ButtonClear = new InputButtonSettings(this);
            this._ButtonDropDown = new InputButtonSettings(this);
            this._ButtonFreeText = new InputButtonSettings(this);
            this._DateInputGroup = new DateTimeGroup();
            this._DateInputGroup.IsRootVisual = true;
            this._DateInputGroup.ValueChanged += new EventHandler(this.InputGroup_ValueChanged);
            this.FormatToDateTimeGroup();
            return this._DateInputGroup;
        }

        protected override SortedList CreateSortedButtonList()
        {
            SortedList list = base.CreateSortedButtonList();
            if (this._ButtonClear.Visible)
            {
                VisualItem item = this.CreateButton(this._ButtonClear);
                if (this._ButtonClear.ItemReference != null)
                {
                    this._ButtonClear.ItemReference.Click -= new EventHandler(this.ClearButtonClick);
                }
                this._ButtonClear.ItemReference = item;
                item.Click += new EventHandler(this.ClearButtonClick);
                list.Add(this._ButtonClear, item);
            }
            if (this._ButtonDropDown.Visible)
            {
                VisualItem item2 = this.CreateButton(this._ButtonDropDown);
                if (this._ButtonDropDown.ItemReference != null)
                {
                    this._ButtonDropDown.ItemReference.MouseDown -= new MouseEventHandler(this.DropDownButtonMouseDown);
                    this._ButtonDropDown.ItemReference.Click -= new EventHandler(this.DropDownButtonClick);
                }
                this._ButtonDropDown.ItemReference = item2;
                item2.MouseDown += new MouseEventHandler(this.DropDownButtonMouseDown);
                item2.Click += new EventHandler(this.DropDownButtonClick);
                list.Add(this._ButtonDropDown, item2);
            }
            if (this._ButtonFreeText.Visible)
            {
                VisualItem item3 = this.CreateButton(this._ButtonFreeText);
                if (this._ButtonFreeText.ItemReference != null)
                {
                    this._ButtonFreeText.ItemReference.Click -= new EventHandler(this.FreeTextButtonClick);
                }
                this._ButtonFreeText.ItemReference = item3;
                item3.Click += new EventHandler(this.FreeTextButtonClick);
                list.Add(this._ButtonFreeText, item3);
            }
            return list;
        }

        public virtual void Cut()
        {
            if (this._DateInputGroup != null)
            {
                this.Copy();
                if (this.AllowEmptyState)
                {
                    this.ValueObject = null;
                }
            }
        }

        private void DropDownButtonClick(object sender, EventArgs e)
        {
            if (e is KeyEventArgs)
            {
                this.ToggleCalendarPopup();
            }
        }

        private void DropDownButtonMouseDown(object sender, MouseEventArgs e)
        {
            if ((e.Button == MouseButtons.Left) && ((this._CloseTime == DateTime.MinValue) || (DateTime.Now.Subtract(this._CloseTime).TotalMilliseconds >= 150.0)))
            {
                this.ToggleCalendarPopup();
            }
            else
            {
                this._CloseTime = DateTime.MinValue;
            }
        }

        private void DropDownPopupClose(object sender, EventArgs e)
        {
            if (this._FireValueChangedOnPopupClose)
            {
                this.OnValueChanged(EventArgs.Empty);
            }
            this._FireValueChangedOnPopupClose = false;
            this._CloseTime = DateTime.Now;
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        private void FormatToDateTimeGroup()
        {
            if ((this._CustomFormat.Length > 0) && (this._Format == eDateTimePickerFormat.Custom))
            {
                this.ParseFormat(this.CustomFormat);
            }
            else if (this._Format != eDateTimePickerFormat.Custom)
            {
                this.ParseFormat(this.GetSystemFormatString(this._Format));
            }
            else
            {
                this._DateInputGroup.Items.Clear();
            }
        }

        private void FreeTextButtonClick(object sender, EventArgs e)
        {
            CancelEventArgs args = new CancelEventArgs();
            this.OnButtonFreeTextClick(args);
            if (!args.Cancel)
            {
                this.FreeTextEntryMode = !this.FreeTextEntryMode;
                this._ButtonFreeText.Checked = this.FreeTextEntryMode;
                if (this.FreeTextEntryMode && ((this._FreeTextEntryBox != null) && !this._FreeTextEntryBox.Focused))
                {
                    this._FreeTextEntryBox.Focus();
                }
            }
        }

        private void FreeTextLostFocus(object sender, EventArgs e)
        {
            if (this._AutoOffFreeTextEntry && !base.IsKeyboardFocusWithin)
            {
                this.FreeTextEntryMode = false;
            }
        }

        public static CultureInfo GetActiveCulture() => 
            (_CurrentCulture != null) ? _CurrentCulture : CultureInfo.CurrentCulture;

        protected override Control GetFreeTextBox()
        {
            if (this._FreeTextEntryBox == null)
            {
                this._FreeTextEntryBox = new FreeTextEntryBox();
                this._FreeTextEntryBox.ApplyValue += new EventHandler(this.ApplyFreeTextValue);
                this._FreeTextEntryBox.RevertValue += new EventHandler(this.RevertFreeTextValue);
                this._FreeTextEntryBox.LostFocus += new EventHandler(this.FreeTextLostFocus);
                this._FreeTextEntryBox.BorderStyle = BorderStyle.None;
                this._FreeTextEntryBox.ReadOnly = this.IsInputReadOnly;
                base.Controls.Add(this._FreeTextEntryBox);
            }
            return this._FreeTextEntryBox;
        }

        private string GetSystemFormatString(eDateTimePickerFormat format) => 
            (format != eDateTimePickerFormat.Long) ? ((format != eDateTimePickerFormat.Short) ? ((format != eDateTimePickerFormat.ShortTime) ? ((format != eDateTimePickerFormat.LongTime) ? "" : GetActiveCulture().DateTimeFormat.LongTimePattern) : GetActiveCulture().DateTimeFormat.ShortTimePattern) : GetActiveCulture().DateTimeFormat.ShortDatePattern) : GetActiveCulture().DateTimeFormat.LongDatePattern;

        protected override void HideFreeTextBoxEntry()
        {
            if (this._FreeTextEntryBox != null)
            {
                this._FreeTextEntryBox.Visible = false;
            }
        }

        private void InputGroup_ValueChanged(object sender, EventArgs e)
        {
            if (!this.IsPopupCalendarOpen)
            {
                this.OnValueChanged(e);
            }
            else
            {
                this._FireValueChangedOnPopupClose = true;
            }
        }

        private void LockCheckedChanged(object sender, EventArgs e)
        {
            FastReport.DevComponents.Editors.LockUpdateCheckBox lockUpdateCheckBox = this.LockUpdateCheckBox;
            if (lockUpdateCheckBox != null)
            {
                this._LockUpdateChecked = lockUpdateCheckBox.Checked;
            }
            this.OnLockUpdateChanged(e);
        }

        protected virtual void OnButtonClearClick(CancelEventArgs e)
        {
            if (this.ButtonClearClick != null)
            {
                this.ButtonClearClick(this, e);
            }
        }

        protected virtual void OnButtonDropDownClick(CancelEventArgs e)
        {
            if (this.ButtonDropDownClick != null)
            {
                this.ButtonDropDownClick(this, e);
            }
        }

        protected virtual void OnButtonFreeTextClick(CancelEventArgs e)
        {
            CancelEventHandler buttonFreeTextClick = this.ButtonFreeTextClick;
            if (buttonFreeTextClick != null)
            {
                buttonFreeTextClick(this, e);
            }
        }

        protected virtual void OnCommandChanged()
        {
        }

        protected virtual void OnConvertFreeTextEntry(FreeTextEntryConversionEventArgs e)
        {
            FreeTextEntryConversionEventHandler convertFreeTextEntry = this.ConvertFreeTextEntry;
            if (convertFreeTextEntry != null)
            {
                convertFreeTextEntry(this, e);
            }
        }

        protected virtual void OnDateTimeSelectorVisibilityChanged(eDateTimeSelectorVisibility oldValue, eDateTimeSelectorVisibility newValue)
        {
            this.UpdateSelectorVisibility();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            this.UpdateTimeSelectorItemSize();
            base.OnFontChanged(e);
        }

        private void OnFormatChanged()
        {
            this.FormatToDateTimeGroup();
            base.Invalidate();
            this.UpdateSelectorVisibility();
            if (this.FormatChanged != null)
            {
                this.FormatChanged(this, new EventArgs());
            }
        }

        private void OnFreeTextEntryModeChanged()
        {
            if (this._FreeTextEntryMode)
            {
                this.UpdateFreeTextBoxVisibility();
            }
            else if (this._FreeTextEntryBox != null)
            {
                this._FreeTextEntryBox.ApplyValue -= new EventHandler(this.ApplyFreeTextValue);
                this._FreeTextEntryBox.RevertValue -= new EventHandler(this.RevertFreeTextValue);
                this._FreeTextEntryBox.LostFocus -= new EventHandler(this.FreeTextLostFocus);
                base.Controls.Remove(this._FreeTextEntryBox);
                this._FreeTextEntryBox.Dispose();
                this._FreeTextEntryBox = null;
            }
            if (this._ButtonFreeText != null)
            {
                this._ButtonFreeText.Checked = this._FreeTextEntryMode;
            }
        }

        protected override void OnIsKeyboardFocusWithinChanged()
        {
            if (this._FreeTextEntryMode)
            {
                this.UpdateFreeTextBoxVisibility();
                if (!base.IsKeyboardFocusWithin)
                {
                    if (this.FocusHighlightEnabled)
                    {
                        this.GetFreeTextBox().BackColor = SystemColors.Window;
                    }
                }
                else
                {
                    Control freeTextBox = this.GetFreeTextBox();
                    if (!freeTextBox.Focused)
                    {
                        freeTextBox.Focus();
                    }
                    if (this.FocusHighlightEnabled)
                    {
                        freeTextBox.BackColor = this.FocusHighlightColor;
                    }
                }
            }
            base.OnIsKeyboardFocusWithinChanged();
        }

        protected override bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (this.IsPopupCalendarOpen)
            {
                int num = 0;
                int num2 = WinApi.ToInt(wParam);
                if (!this._PopupCalendarKeyboardNavigationEnabled)
                {
                    if ((num2 == 13) && (this._MonthCalendar.SelectedDate != DateTime.MinValue))
                    {
                        this.ToggleCalendarPopup();
                        return true;
                    }
                }
                else if (num2 == 0x25)
                {
                    num = -1;
                }
                else if (num2 == 0x27)
                {
                    num = 1;
                }
                else if (num2 == 40)
                {
                    num = 7;
                }
                else if (num2 == 0x26)
                {
                    num = -7;
                }
                if (num != 0)
                {
                    this._MonthCalendar.SelectedDate = !(this._MonthCalendar.SelectedDate == DateTime.MinValue) ? this._MonthCalendar.SelectedDate.AddDays((double) num) : DateTime.Today;
                    if (this._MonthCalendar.DisplayMonth.Month != this._MonthCalendar.SelectedDate.Month)
                    {
                        this._MonthCalendar.DisplayMonth = this._MonthCalendar.SelectedDate;
                    }
                    return true;
                }
            }
            return base.OnKeyDown(hWnd, wParam, lParam);
        }

        protected virtual void OnLockUpdateChanged(EventArgs e)
        {
            if (this.LockUpdateChanged != null)
            {
                this.LockUpdateChanged(this, e);
            }
        }

        protected virtual void OnParseValue(ParseDateTimeValueEventArgs e)
        {
            if (this.ParseValue != null)
            {
                this.ParseValue(this, e);
            }
        }

        protected virtual void OnTimeSelectorTimeFormatChanged(eTimeSelectorFormat oldValue, eTimeSelectorFormat newValue)
        {
            if (this._TimeSelector != null)
            {
                this._TimeSelector.TimeFormat = this._TimeSelectorTimeFormat;
            }
        }

        protected override void OnValidating(CancelEventArgs e)
        {
            this._DateInputGroup.UpdateValue(false);
            base.OnValidating(e);
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            if (!this.IsInitializing)
            {
                if (this.ValueChanged != null)
                {
                    this.ValueChanged(this, e);
                }
                if (this.ValueObjectChanged != null)
                {
                    this.ValueObjectChanged(this, e);
                }
                if (this.IsEmpty)
                {
                    base.Text = "";
                }
                else
                {
                    string format = "";
                    format = (this.Format != eDateTimePickerFormat.Custom) ? this.GetSystemFormatString(this.Format) : this.CustomFormat;
                    if (format == "")
                    {
                        format = this.GetSystemFormatString(eDateTimePickerFormat.Short);
                    }
                    if (format == "")
                    {
                        base.Text = this.Value.ToString();
                    }
                    else
                    {
                        try
                        {
                            base.Text = this.Value.ToString(format);
                        }
                        catch
                        {
                            base.Text = "";
                        }
                    }
                }
                if (this.FreeTextEntryMode && (this._FreeTextEntryBox != null))
                {
                    this._FreeTextEntryBox.Text = this.Text;
                }
                this.ExecuteCommand();
            }
        }

        private void ParseFormat(string format)
        {
            this._DateInputGroup.Items.Clear();
            if (this._ShowCheckBox)
            {
                FastReport.DevComponents.Editors.LockUpdateCheckBox item = new FastReport.DevComponents.Editors.LockUpdateCheckBox();
                this._DateInputGroup.Items.Add(item);
                item.CheckedChanged += new EventHandler(this.LockCheckedChanged);
            }
            if (format.Length != 0)
            {
                StringBuilder builder = new StringBuilder(format.Length);
                bool flag = false;
                Stack<VisualGroup> stack = new Stack<VisualGroup>();
                VisualGroup group = this._DateInputGroup;
                for (int i = 0; i < format.Length; i++)
                {
                    if (format[i] == '\'')
                    {
                        flag = !flag;
                    }
                    else if (flag)
                    {
                        builder.Append(format[i]);
                    }
                    else
                    {
                        string str = format.Substring(i, Math.Min(4, format.Length - i));
                        bool flag2 = false;
                        if (str == "dddd")
                        {
                            DayLabelItem item = new DayLabelItem();
                            group.Items.Add(item);
                            i += 3;
                            flag2 = true;
                        }
                        else if (str == "MMMM")
                        {
                            MonthNameInput item = new MonthNameInput();
                            group.Items.Add(item);
                            i += 3;
                            flag2 = true;
                        }
                        else if (str == "yyyy")
                        {
                            NumericYearInput item = new NumericYearInput();
                            group.Items.Add(item);
                            i += 3;
                            flag2 = true;
                        }
                        if (!flag2)
                        {
                            str = format.Substring(i, Math.Min(3, format.Length - i));
                            if (str == "ddd")
                            {
                                DayLabelItem item = new DayLabelItem {
                                    UseAbbreviatedNames = true
                                };
                                group.Items.Add(item);
                                i += 2;
                                flag2 = true;
                            }
                            else if (str == "MMM")
                            {
                                MonthNameInput item = new MonthNameInput {
                                    UseAbbreviatedNames = true
                                };
                                group.Items.Add(item);
                                i += 2;
                                flag2 = true;
                            }
                            else if (str == "jjj")
                            {
                                NumericDayOfYearInput item = new NumericDayOfYearInput {
                                    DisplayFormat = "000"
                                };
                                group.Items.Add(item);
                                i += 2;
                                flag2 = true;
                            }
                        }
                        if (!flag2)
                        {
                            str = format.Substring(i, Math.Min(2, format.Length - i));
                            if (str == "dd")
                            {
                                NumericDayInput item = new NumericDayInput {
                                    DisplayFormat = "00"
                                };
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                            else if (str == "hh")
                            {
                                NumericHourInput item = new NumericHourInput {
                                    DisplayFormat = "00",
                                    Is24HourFormat = false
                                };
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                            else if (str == "HH")
                            {
                                NumericHourInput item = new NumericHourInput {
                                    DisplayFormat = "00",
                                    Is24HourFormat = true
                                };
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                            else if (str == "mm")
                            {
                                NumericMinuteInput item = new NumericMinuteInput {
                                    DisplayFormat = "00"
                                };
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                            else if (str == "MM")
                            {
                                NumericMonthInput item = new NumericMonthInput {
                                    DisplayFormat = "00"
                                };
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                            else if (str == "ss")
                            {
                                NumericSecondInput item = new NumericSecondInput {
                                    DisplayFormat = "00"
                                };
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                            else if (str == "tt")
                            {
                                HourPeriodInput item = new HourPeriodInput();
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                            else if (str == "yy")
                            {
                                NumericYearInput item = new NumericYearInput {
                                    YearDisplayFormat = eYearDisplayFormat.TwoDigit
                                };
                                group.Items.Add(item);
                                i++;
                                flag2 = true;
                            }
                        }
                        if (!flag2)
                        {
                            str = format[i].ToString();
                            if (str == "d")
                            {
                                NumericDayInput item = new NumericDayInput();
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "h")
                            {
                                NumericHourInput item = new NumericHourInput {
                                    Is24HourFormat = false
                                };
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "H")
                            {
                                NumericHourInput item = new NumericHourInput {
                                    Is24HourFormat = true
                                };
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "m")
                            {
                                NumericMinuteInput item = new NumericMinuteInput();
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "M")
                            {
                                NumericMonthInput item = new NumericMonthInput();
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "s")
                            {
                                NumericSecondInput item = new NumericSecondInput();
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "t")
                            {
                                HourPeriodInput item = new HourPeriodInput {
                                    UseSingleLetterLabel = true
                                };
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "y")
                            {
                                NumericYearInput item = new NumericYearInput {
                                    YearDisplayFormat = eYearDisplayFormat.OneDigit
                                };
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str == "j")
                            {
                                NumericDayOfYearInput item = new NumericDayOfYearInput();
                                group.Items.Add(item);
                                flag2 = true;
                            }
                            else if (str != "{")
                            {
                                if (str == "}")
                                {
                                    group = stack.Pop();
                                    flag2 = true;
                                }
                            }
                            else
                            {
                                if (builder.Length > 0)
                                {
                                    VisualLabel label = new VisualLabel {
                                        Text = builder.ToString()
                                    };
                                    group.Items.Add(label);
                                    builder = new StringBuilder(format.Length);
                                }
                                DateTimeGroup item = new DateTimeGroup();
                                group.Items.Add(item);
                                stack.Push(group);
                                group = item;
                                flag2 = true;
                            }
                        }
                        if (!flag2)
                        {
                            builder.Append(format[i]);
                        }
                        else if (builder.Length > 0)
                        {
                            VisualLabel label2 = new VisualLabel {
                                Text = builder.ToString()
                            };
                            group.Items.Insert(group.Items.Count - 1, label2);
                            builder = new StringBuilder(format.Length);
                        }
                    }
                }
                if (builder.Length > 0)
                {
                    VisualLabel item = new VisualLabel {
                        Text = builder.ToString()
                    };
                    group.Items.Add(item);
                }
                if (this._ShowUpDown)
                {
                    VisualUpDownButton item = new VisualUpDownButton {
                        Alignment = FastReport.DevComponents.Editors.eItemAlignment.Right,
                        AutoChange = eUpDownButtonAutoChange.FocusedItem
                    };
                    this._DateInputGroup.Items.Add(item);
                }
                this.RecreateButtons();
                if (this._ShowCheckBox)
                {
                    this.LockUpdateCheckBox.Checked = this._LockUpdateChecked;
                }
            }
        }

        private bool ParseFreeTextValue(out DateTime date)
        {
            try
            {
                bool flag1;
                if (((this.Format == eDateTimePickerFormat.Custom) && DateTime.TryParseExact(this._FreeTextEntryBox.Text, this.CustomFormat, null, DateTimeStyles.None, out date)) || DateTime.TryParse(this._FreeTextEntryBox.Text, out date))
                {
                    flag1 = this._AutoResolveFreeTextEntries;
                }
                else
                {
                    flag1 = false;
                }
                return flag1;
            }
            catch
            {
                date = DateTime.MinValue;
                return false;
            }
        }

        public virtual void Paste()
        {
            if (this._DateInputGroup != null)
            {
                this.Text = Clipboard.GetText();
            }
        }

        private void PopupSelectedDateChanged(object sender, EventArgs e)
        {
            if (this._MonthCalendar.SelectedDate == DateTime.MinValue)
            {
                this.IsEmpty = true;
            }
            else
            {
                DateTime selectedDate = this._MonthCalendar.SelectedDate;
                DateTime time2 = this.Value;
                if ((time2 != DateTime.MinValue) && (time2 != DateTime.MaxValue))
                {
                    selectedDate = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, time2.Hour, time2.Minute, time2.Second);
                }
                if ((this.MinDate != DateTime.MinValue) && (selectedDate < this.MinDate))
                {
                    selectedDate = this.MinDate;
                }
                this._DateInputGroup.Value = selectedDate;
            }
        }

        public void ResetMaxDate()
        {
            this.MaxDate = DateTimeGroup.MaxDateTime;
        }

        public void ResetMinDate()
        {
            this.MinDate = DateTimeGroup.MinDateTime;
        }

        public void ResetValue()
        {
            if (this.AllowEmptyState)
            {
                this.IsEmpty = true;
            }
            else
            {
                this.Value = DateTime.Now;
            }
        }

        private void RevertFreeTextValue(object sender, EventArgs e)
        {
            if (this._FreeTextEntryBox != null)
            {
                this._FreeTextEntryBox.Text = this.Text;
            }
        }

        public bool ShouldSerializeMaxDate() => 
            !this._DateInputGroup.MaxDate.Equals(DateTimeGroup.MaxDateTime);

        public bool ShouldSerializeMinDate() => 
            !this.MinDate.Equals(DateTimeGroup.MinDateTime);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeValue() => 
            (this.AllowEmptyState || !(this.Value.Date == DateTime.Today)) ? !this._DateInputGroup.IsEmpty : false;

        private void TimeSelectorChanged(object sender, EventArgs e)
        {
            DateTime dateTimeDefaults = this.Value;
            if (dateTimeDefaults == DateTime.MinValue)
            {
                dateTimeDefaults = DateTimeDefaults;
            }
            if ((dateTimeDefaults != DateTime.MinValue) && (dateTimeDefaults != DateTime.MaxValue))
            {
                dateTimeDefaults = new DateTime(dateTimeDefaults.Year, dateTimeDefaults.Month, dateTimeDefaults.Day, this._TimeSelector.SelectedTime.Hours, this._TimeSelector.SelectedTime.Minutes, this._TimeSelector.SelectedTime.Seconds);
            }
            if ((this.MinDate != DateTime.MinValue) && (dateTimeDefaults < this.MinDate))
            {
                dateTimeDefaults = this.MinDate;
            }
            this._DateInputGroup.Value = dateTimeDefaults;
        }

        private void ToggleCalendarPopup()
        {
            CancelEventArgs e = new CancelEventArgs();
            this.OnButtonDropDownClick(e);
            if (!e.Cancel)
            {
                this._PopupItem.SetDisplayRectangle(base.ClientRectangle);
                this._MonthCalendar.ReloadLocalizedStrings();
                if (this.Font.Height > this._MonthCalendar.DaySize.Height)
                {
                    this._MonthCalendar.DaySize = new Size((int) Math.Ceiling((double) (this.Font.Height * 1.6f)), this.Font.Height + 1);
                }
                if (this.RightToLeft == RightToLeft.No)
                {
                    this._PopupItem.PopupLocation = new Point(base.Width - this._PopupItem.PopupSize.Width, base.Height);
                }
                this._MonthCalendar.MinDate = !(this.MinDate != DateTime.MinValue) ? this.MinDate : this.MinDate.Date;
                this._MonthCalendar.MaxDate = this.MaxDate.Date;
                if (!this.IsEmpty)
                {
                    this._MonthCalendar.SelectedDate = this.Value;
                    this._TimeSelector.SelectedDateTime = this.Value;
                }
                else
                {
                    this._MonthCalendar.SelectedDate = DateTime.MinValue;
                    this._TimeSelector.SelectedTime = TimeSpan.Zero;
                }
                this._MonthCalendar.DisplayMonth = !(this._MonthCalendar.SelectedDate != DateTime.MinValue) ? DateTime.Today : this._MonthCalendar.SelectedDate;
                this._PopupItem.Expanded = !this._PopupItem.Expanded;
            }
        }

        private void UpdateFreeTextBoxVisibility()
        {
            FreeTextEntryBox freeTextBox = (FreeTextEntryBox) this.GetFreeTextBox();
            if (base.IsKeyboardFocusWithin)
            {
                freeTextBox.Visible = true;
                freeTextBox.Text = this.Text;
                this.RootVisualItem.InvalidateArrange();
                base.Invalidate();
            }
            else if (freeTextBox.Visible)
            {
                if (freeTextBox.Focused)
                {
                    freeTextBox.HideOnLostFocus();
                }
                else
                {
                    freeTextBox.Visible = false;
                }
                this.RootVisualItem.InvalidateArrange();
                base.Invalidate();
            }
        }

        private void UpdateSelectorVisibility()
        {
            bool flag = false;
            bool flag2 = true;
            if (this._DateTimeSelectorVisibility == eDateTimeSelectorVisibility.Auto)
            {
                if ((this._Format == eDateTimePickerFormat.LongTime) || (this._Format == eDateTimePickerFormat.ShortTime))
                {
                    flag = true;
                    flag2 = false;
                }
            }
            else if (this._DateTimeSelectorVisibility == eDateTimeSelectorVisibility.TimeSelector)
            {
                flag = true;
                flag2 = false;
            }
            else if (this._DateTimeSelectorVisibility == eDateTimeSelectorVisibility.Both)
            {
                flag = true;
            }
            this._MonthCalendar.Visible = flag2;
            this._TimeSelector.Visible = flag;
            if (flag2 && flag)
            {
                this._Spacer.Visible = true;
                this._MonthCalendar.DayClickAutoClosePopup = false;
            }
            else
            {
                this._Spacer.Visible = false;
                this._MonthCalendar.DayClickAutoClosePopup = true;
            }
        }

        private void UpdateTimeSelectorItemSize()
        {
            if (this._TimeSelector != null)
            {
                this._TimeSelector.HourMinuteButtonSize = new Size(this._TimeSelector.HourMinuteButtonSize.Width, (this.Font.Height <= 15) ? 15 : (this.Font.Height + 1));
            }
        }

        [Browsable(false)]
        public bool IsPopupCalendarOpen
        {
            get => 
                this._PopupItem.Expanded;
            set
            {
                if (this._PopupItem.Expanded != value)
                {
                    this.ToggleCalendarPopup();
                }
            }
        }

        [DefaultValue(true), Browsable(false)]
        public bool PopupCalendarKeyboardNavigationEnabled
        {
            get => 
                this._PopupCalendarKeyboardNavigationEnabled;
            set => 
                this._PopupCalendarKeyboardNavigationEnabled = value;
        }

        protected override bool IsWatermarkRendered =>
            !this.Focused && (((this._FreeTextEntryBox == null) || !this._FreeTextEntryBox.Focused) && this._DateInputGroup.IsEmpty);

        [DefaultValue(false), Description("Indicates whether a check box is displayed to the left of the input value which allows locking of the control.")]
        public bool ShowCheckBox
        {
            get => 
                this._ShowCheckBox;
            set
            {
                this._ShowCheckBox = value;
                this.OnFormatChanged();
            }
        }

        [DefaultValue(false)]
        public bool ShowUpDown
        {
            get => 
                this._ShowUpDown;
            set
            {
                this._ShowUpDown = value;
                this.OnFormatChanged();
            }
        }

        [Bindable(BindableSupport.Yes), Description("Indicates date time value of the control")]
        public DateTime Value
        {
            get => 
                this._DateInputGroup.Value;
            set
            {
                if (this.AllowEmptyState && value.Equals(new DateTime(0L)))
                {
                    this.IsEmpty = true;
                }
                else
                {
                    this._DateInputGroup.Value = value;
                }
            }
        }

        public override string Text
        {
            get => 
                base.Text;
            set => 
                this.ValueObject = value;
        }

        [TypeConverter(typeof(DateTimeConverter)), Bindable(true), RefreshProperties(RefreshProperties.All), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object ValueObject
        {
            get => 
                !this.IsEmpty ? ((object) this.Value) : null;
            set
            {
                if (!this.AcceptCustomValueObject(value))
                {
                    if (this.IsNull(value) || ((value is string) && (value == "")))
                    {
                        this.IsEmpty = true;
                    }
                    else if (value is DateTime)
                    {
                        this.Value = (DateTime) value;
                    }
                    else
                    {
                        if (!(value is string))
                        {
                            throw new ArgumentException("ValueObject property expects either null/nothing value or DateTime type.");
                        }
                        DateTime result = new DateTime();
                        if (!DateTime.TryParse(value.ToString(), out result))
                        {
                            throw new ArgumentException("ValueObject property expects either null/nothing value or DateTime type.");
                        }
                        this.Value = result;
                    }
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime[] Values
        {
            get => 
                this._DateInputGroup.Values;
            set => 
                this._DateInputGroup.Values = value;
        }

        [Description("Indicates whether empty null/nothing state of the control is allowed."), DefaultValue(true)]
        public bool AllowEmptyState
        {
            get => 
                this._DateInputGroup.AllowEmptyState;
            set
            {
                this._DateInputGroup.AllowEmptyState = value;
                base.Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEmpty
        {
            get => 
                this._DateInputGroup.IsEmpty;
            set => 
                this._DateInputGroup.IsEmpty = value;
        }

        [Description("Indicates minimum date and time that can be selected in the control.")]
        public DateTime MinDate
        {
            get => 
                this._DateInputGroup.MinDate;
            set => 
                this._DateInputGroup.MinDate = value;
        }

        [Description("Indicates maximum date and time that can be selected in the control.")]
        public DateTime MaxDate
        {
            get => 
                this._DateInputGroup.MaxDate;
            set => 
                this._DateInputGroup.MaxDate = value;
        }

        [DefaultValue(2)]
        public eDateTimePickerFormat Format
        {
            get => 
                this._Format;
            set
            {
                if (this._Format != value)
                {
                    this._Format = value;
                    this.OnFormatChanged();
                }
            }
        }

        [Localizable(true), DefaultValue(""), Description("Indicates the custom date/time format string. ")]
        public string CustomFormat
        {
            get => 
                this._CustomFormat;
            set
            {
                value ??= "";
                if (value != this._CustomFormat)
                {
                    this._CustomFormat = value;
                    this.OnFormatChanged();
                }
            }
        }

        public static CultureInfo CurrentCulture
        {
            get => 
                _CurrentCulture;
            set => 
                _CurrentCulture = value;
        }

        [DefaultValue(true), Description("Indicates whether auto-overwrite functionality for input is enabled.")]
        public bool AutoOverwrite
        {
            get => 
                this._DateInputGroup.AutoOverwrite;
            set => 
                this._DateInputGroup.AutoOverwrite = value;
        }

        private FastReport.DevComponents.Editors.LockUpdateCheckBox LockUpdateCheckBox =>
            !(this._DateInputGroup.Items[0] is FastReport.DevComponents.Editors.LockUpdateCheckBox) ? null : ((FastReport.DevComponents.Editors.LockUpdateCheckBox) this._DateInputGroup.Items[0]);

        [DefaultValue(true), Description("Indicates whether check box shown using ShowCheckBox property which locks/unlocks the control update is checked.")]
        public bool LockUpdateChecked
        {
            get => 
                this._LockUpdateChecked;
            set
            {
                if (this._LockUpdateChecked != value)
                {
                    this._LockUpdateChecked = value;
                    FastReport.DevComponents.Editors.LockUpdateCheckBox lockUpdateCheckBox = this.LockUpdateCheckBox;
                    if (lockUpdateCheckBox != null)
                    {
                        lockUpdateCheckBox.Checked = this._LockUpdateChecked;
                    }
                }
            }
        }

        [Description("Describes the settings for the button that shows drop-down calendar when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons")]
        public InputButtonSettings ButtonDropDown =>
            this._ButtonDropDown;

        [Category("Buttons"), Description("Describes the settings for the button that clears the content of the control when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonClear =>
            this._ButtonClear;

        [Category("Buttons"), Description("Describes the settings for the button that switches the control into the free-text entry mode when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonFreeText =>
            this._ButtonFreeText;

        [Description("Indicates whether input part of the control is read-only."), DefaultValue(false)]
        public bool IsInputReadOnly
        {
            get => 
                this._DateInputGroup.IsReadOnly;
            set
            {
                this._DateInputGroup.IsReadOnly = value;
                if (this._FreeTextEntryBox != null)
                {
                    this._FreeTextEntryBox.ReadOnly = value;
                }
            }
        }

        [Description("Indicates whether empty input values (year, month or day) are set to defaults while user is entering data"), DefaultValue(true), Category("Behavior")]
        public bool DefaultInputValues
        {
            get => 
                this._DateInputGroup.DefaultInputValues;
            set => 
                this._DateInputGroup.DefaultInputValues = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets the reference to the internal MonthCalendarAdv control which is used to display calendar when drop-down is open.")]
        public MonthCalendarItem MonthCalendar =>
            this._MonthCalendar;

        protected override Size DefaultSize =>
            new Size(200, base.DefaultSize.Height);

        [DefaultValue(false), Description("Indicates whether first day in month is automatically selected on popup date picker when month or year is changed."), Browsable(true), Category("Behavior")]
        public bool AutoSelectDate
        {
            get => 
                this._AutoSelectDate;
            set => 
                this._AutoSelectDate = value;
        }

        [Category("Behavior"), DefaultValue(false), Description("Indicates whether input focus is automatically advanced to next input field when input is complete in current one.")]
        public bool AutoAdvance
        {
            get => 
                this._DateInputGroup.AutoAdvance;
            set
            {
                if (this._DateInputGroup.AutoAdvance != value)
                {
                    this._DateInputGroup.AutoAdvance = value;
                }
            }
        }

        [Category("Behavior"), Description("List of characters that when pressed would select next input field."), DefaultValue("")]
        public string SelectNextInputCharacters
        {
            get => 
                this._DateInputGroup.SelectNextInputCharacters;
            set
            {
                if (this._DateInputGroup.SelectNextInputCharacters != value)
                {
                    this._DateInputGroup.SelectNextInputCharacters = value;
                }
            }
        }

        [DefaultValue(0), Category("Behavior"), Description("")]
        public eDateTimeSelectorVisibility DateTimeSelectorVisibility
        {
            get => 
                this._DateTimeSelectorVisibility;
            set
            {
                if (value != this._DateTimeSelectorVisibility)
                {
                    eDateTimeSelectorVisibility oldValue = this._DateTimeSelectorVisibility;
                    this._DateTimeSelectorVisibility = value;
                    this.OnDateTimeSelectorVisibilityChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(0), Description("Indicates popup time selector time format used to present time by the selector i.e. 12H or 24H format."), Localizable(true), Category("Appearance")]
        public eTimeSelectorFormat TimeSelectorTimeFormat
        {
            get => 
                this._TimeSelectorTimeFormat;
            set
            {
                if (value != this._TimeSelectorTimeFormat)
                {
                    eTimeSelectorFormat oldValue = this._TimeSelectorTimeFormat;
                    this._TimeSelectorTimeFormat = value;
                    this.OnTimeSelectorTimeFormatChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates the command assigned to the item."), DefaultValue((string) null), Category("Commands")]
        public FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                (FastReport.DevComponents.DotNetBar.Command) ((ICommandSource) this).Command;
            set => 
                ((ICommandSource) this).Command = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

        [TypeConverter(typeof(StringConverter)), Description("Indicates user defined data value that can be passed to the command when it is executed."), Browsable(true), Localizable(true), DefaultValue((string) null), Category("Commands")]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }

        [Description("Indicates whether free text entries are attempted to be auto-resolved to dates like Today to today's date or Now to date and time now etc."), DefaultValue(true), Category("Free-Text")]
        public bool AutoResolveFreeTextEntries
        {
            get => 
                this._AutoResolveFreeTextEntries;
            set => 
                this._AutoResolveFreeTextEntries = value;
        }

        [DefaultValue(false), Category("Free-Text"), Description("Indicates whether free-text entry is automatically turned off when control loses input focus.")]
        public bool AutoOffFreeTextEntry
        {
            get => 
                this._AutoOffFreeTextEntry;
            set => 
                this._AutoOffFreeTextEntry = value;
        }

        [Description("Indicates whether control input is in free-text input mode."), Category("Free-Text"), DefaultValue(false)]
        public bool FreeTextEntryMode
        {
            get => 
                this._FreeTextEntryMode;
            set
            {
                this._FreeTextEntryMode = value;
                this.OnFreeTextEntryModeChanged();
            }
        }

        protected override bool SupportsFreeTextEntry =>
            true;

        protected override bool IsFreeTextEntryVisible =>
            this._FreeTextEntryMode && base.IsKeyboardFocusWithin;
    }
}

