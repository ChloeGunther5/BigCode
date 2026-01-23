namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), DefaultEvent("ValueChanged")]
    public abstract class NumericInputBase : VisualControlBase, ICommandSource
    {
        private VisualInputGroup _InputGroup;
        private ButtonItem _PopupItem;
        private static string _DropDownControlContainerName = "sysPopupControlContainer";
        private static string _DropDownItemContainerName = "sysPopupItemContainer";
        private EventHandler ValueChanged;
        private EventHandler ValueObjectChanged;
        private CancelEventHandler ButtonClearClick;
        private CancelEventHandler ButtonDropDownClick;
        private EventHandler LockUpdateChanged;
        private bool _ShowCheckBox;
        private bool _LockUpdateChecked = true;
        private bool _ShowUpDown;
        private InputButtonSettings _ButtonDropDown;
        private InputButtonSettings _ButtonClear;
        private InputButtonSettings _ButtonFreeText;
        private InputButtonSettings _ButtonCalculator;
        private string _DisplayFormat = "";
        private Calculator _DropDownCalculator;
        private bool _IsCalculatorDisplayed;
        private Control _PreviousDropDownControlParent;
        private DateTime _CloseTime = DateTime.MinValue;
        private Control _DropDownControl;
        private ICommand _Command;
        private object _CommandParameter;
        private Keys _FreeTextEntryToggleKey;
        private FreeTextEntryConversionEventHandler ConvertFreeTextEntry;
        private CancelEventHandler ButtonFreeTextClick;
        private bool _AutoResolveFreeTextEntries = true;
        private bool _AutoOffFreeTextEntry;
        private bool _FreeTextEntryMode;
        internal FreeTextEntryBox _FreeTextEntryBox;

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

        [Category("Free-Text"), Description("Occurs if Free-Text entry value is not natively recognized by the control and provides you with opportunity to convert that value to the value control expects.")]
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

        public NumericInputBase()
        {
            this._ButtonClear = new InputButtonSettings(this);
            this._ButtonDropDown = new InputButtonSettings(this);
            this._ButtonFreeText = new InputButtonSettings(this);
            this._ButtonCalculator = new InputButtonSettings(this);
            this._InputGroup = this.RootVisualItem as VisualInputGroup;
            this._InputGroup.AutoOverwrite = false;
            this.InputHorizontalAlignment = eHorizontalAlignment.Right;
        }

        protected virtual void ApplyFreeTextValue()
        {
        }

        private void ApplyFreeTextValue(object sender, EventArgs e)
        {
            this.ApplyFreeTextValue();
        }

        private void CalculatorButtonClick(object sender, EventArgs e)
        {
            if ((this._CloseTime != DateTime.MinValue) && (DateTime.Now.Subtract(this._CloseTime).TotalMilliseconds < 150.0))
            {
                this._CloseTime = DateTime.MinValue;
            }
            else
            {
                if (this._DropDownCalculator == null)
                {
                    this._DropDownCalculator = new Calculator();
                    this._DropDownCalculator.AutoSize = true;
                    this._DropDownCalculator.FocusButtonsOnMouseDown = false;
                    this._DropDownCalculator.DisplayVisible = false;
                    this._DropDownCalculator.ValueChanged += new EventHandler<ValueChangedEventArgs>(this.DropDownCalculatorValueChanged);
                    this.OnDropDownCalculatorCreated(this._DropDownCalculator);
                }
                this.UpdateCalculatorValue(this._DropDownCalculator);
                this._IsCalculatorDisplayed = true;
                this.ShowDropDown(this._DropDownCalculator);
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

        public void CloseDropDown()
        {
            if (this._PopupItem.Expanded)
            {
                this._PopupItem.Expanded = false;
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
                if ((buttonSettings.Image == null) && string.IsNullOrEmpty(buttonSettings.Text))
                {
                    button.Image = BarFunctions.LoadBitmap("SystemImages.DateReset.png");
                }
            }
            else if (ReferenceEquals(buttonSettings, this._ButtonFreeText))
            {
                if ((buttonSettings.Image == null) && string.IsNullOrEmpty(buttonSettings.Text))
                {
                    button.Image = BarFunctions.LoadBitmap("SystemImages.FreeText.png");
                }
                button.Checked = buttonSettings.Checked;
            }
            else if (ReferenceEquals(buttonSettings, this._ButtonCalculator))
            {
                if ((buttonSettings.Image == null) && string.IsNullOrEmpty(buttonSettings.Text))
                {
                    button.Image = BarFunctions.LoadBitmap("SystemImages.Calculator.png");
                }
                button.Checked = buttonSettings.Checked;
            }
            return item;
        }

        protected override PopupItem CreatePopupItem()
        {
            ButtonItem item = new ButtonItem("sysPopupProvider");
            item.PopupFinalized += new EventHandler(this.DropDownPopupClose);
            this._PopupItem = item;
            return item;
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
                }
                this._ButtonDropDown.ItemReference = item2;
                item2.MouseDown += new MouseEventHandler(this.DropDownButtonMouseDown);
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
            if (this._ButtonCalculator.Visible)
            {
                VisualItem item4 = this.CreateButton(this._ButtonCalculator);
                if (this._ButtonCalculator.ItemReference != null)
                {
                    this._ButtonCalculator.ItemReference.Click -= new EventHandler(this.CalculatorButtonClick);
                }
                this._ButtonCalculator.ItemReference = item4;
                item4.Click += new EventHandler(this.CalculatorButtonClick);
                list.Add(this._ButtonCalculator, item4);
            }
            return list;
        }

        public abstract void DecreaseValue();
        private void DropDownButtonMouseDown(object sender, MouseEventArgs e)
        {
            if ((e.Button == MouseButtons.Left) && ((this._CloseTime == DateTime.MinValue) || (DateTime.Now.Subtract(this._CloseTime).TotalMilliseconds >= 150.0)))
            {
                this.ShowDropDown();
            }
            else
            {
                this._CloseTime = DateTime.MinValue;
            }
        }

        protected virtual void DropDownCalculatorValueChanged(object sender, ValueChangedEventArgs e)
        {
        }

        private void DropDownPopupClose(object sender, EventArgs e)
        {
            this._CloseTime = DateTime.Now;
            ItemContainer container = this._PopupItem.SubItems[_DropDownItemContainerName] as ItemContainer;
            if (container != null)
            {
                ControlContainerItem item = container.SubItems[_DropDownControlContainerName] as ControlContainerItem;
                if (item != null)
                {
                    Control control = item.Control;
                    item.Control = null;
                    container.SubItems.Remove(item);
                    if (control != null)
                    {
                        control.Parent = this._PreviousDropDownControlParent;
                        this._PreviousDropDownControlParent = null;
                    }
                }
                this._PopupItem.SubItems.Remove(container);
            }
            this._IsCalculatorDisplayed = false;
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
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

        private void FreeTextDecreaseValue(object sender, EventArgs e)
        {
            this.ApplyFreeTextValue();
            this.DecreaseValue();
        }

        private void FreeTextIncreaseValue(object sender, EventArgs e)
        {
            this.ApplyFreeTextValue();
            this.IncreaseValue();
        }

        private void FreeTextLostFocus(object sender, EventArgs e)
        {
            if (this._AutoOffFreeTextEntry && !base.IsKeyboardFocusWithin)
            {
                this.FreeTextEntryMode = false;
            }
        }

        protected override Control GetFreeTextBox()
        {
            if (this._FreeTextEntryBox == null)
            {
                this._FreeTextEntryBox = new FreeTextEntryBox();
                this._FreeTextEntryBox.ApplyValue += new EventHandler(this.ApplyFreeTextValue);
                this._FreeTextEntryBox.RevertValue += new EventHandler(this.RevertFreeTextValue);
                this._FreeTextEntryBox.LostFocus += new EventHandler(this.FreeTextLostFocus);
                this._FreeTextEntryBox.IncreaseValue += new EventHandler(this.FreeTextIncreaseValue);
                this._FreeTextEntryBox.DecreaseValue += new EventHandler(this.FreeTextDecreaseValue);
                this._FreeTextEntryBox.BorderStyle = BorderStyle.None;
                this._FreeTextEntryBox.ReadOnly = !this.LockUpdateChecked || this.IsInputReadOnly;
                if (this.InputHorizontalAlignment == eHorizontalAlignment.Right)
                {
                    this._FreeTextEntryBox.TextAlign = HorizontalAlignment.Right;
                }
                else if (this.InputHorizontalAlignment == eHorizontalAlignment.Center)
                {
                    this._FreeTextEntryBox.TextAlign = HorizontalAlignment.Center;
                }
                else if (this.InputHorizontalAlignment == eHorizontalAlignment.Left)
                {
                    this._FreeTextEntryBox.TextAlign = HorizontalAlignment.Left;
                }
                base.Controls.Add(this._FreeTextEntryBox);
            }
            return this._FreeTextEntryBox;
        }

        protected override void HideFreeTextBoxEntry()
        {
            if (this._FreeTextEntryBox != null)
            {
                this._FreeTextEntryBox.Visible = false;
            }
        }

        public abstract void IncreaseValue();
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

        protected abstract void OnDisplayFormatChanged();
        protected virtual void OnDropDownCalculatorCreated(Calculator calculator)
        {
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

        protected override void OnInputButtonSettingsChanged(InputButtonSettings inputButtonSettings)
        {
            this.UpdateInputFieldAlignment();
            base.OnInputButtonSettingsChanged(inputButtonSettings);
        }

        protected override void OnInputHorizontalAlignmentChanged(eHorizontalAlignment oldValue, eHorizontalAlignment newValue)
        {
            this.UpdateInputFieldAlignment();
            base.OnInputHorizontalAlignmentChanged(oldValue, newValue);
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

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (this._IsCalculatorDisplayed && (this._DropDownCalculator != null))
            {
                this._DropDownCalculator.ProcessKeyPress(e);
            }
            base.OnKeyPress(e);
        }

        protected virtual void OnLockUpdateChanged(EventArgs e)
        {
            if (this.LockUpdateChanged != null)
            {
                this.LockUpdateChanged(this, e);
            }
            if (this._FreeTextEntryBox != null)
            {
                this._FreeTextEntryBox.ReadOnly = !this.LockUpdateChecked;
            }
        }

        protected virtual void OnShowCheckBoxChanged()
        {
            this.UpdateInputFieldAlignment();
            FastReport.DevComponents.Editors.LockUpdateCheckBox lockUpdateCheckBox = this.LockUpdateCheckBox;
            if (lockUpdateCheckBox != null)
            {
                this._InputGroup.Items.Remove(lockUpdateCheckBox);
                lockUpdateCheckBox.CheckedChanged -= new EventHandler(this.LockCheckedChanged);
            }
            if (this.ShowCheckBox && !(this._InputGroup.Items[0] is FastReport.DevComponents.Editors.LockUpdateCheckBox))
            {
                lockUpdateCheckBox = new FastReport.DevComponents.Editors.LockUpdateCheckBox {
                    ItemType = eSystemItemType.SystemButton
                };
                lockUpdateCheckBox.CheckedChanged += new EventHandler(this.LockCheckedChanged);
                this._InputGroup.Items.Insert(0, lockUpdateCheckBox);
                lockUpdateCheckBox.Checked = this._LockUpdateChecked;
            }
        }

        protected virtual void OnShowUpDownChanged()
        {
            this.UpdateInputFieldAlignment();
            int index = this._InputGroup.Items.Count - 1;
            while (true)
            {
                if (index >= 0)
                {
                    if (!(this._InputGroup.Items[index] is VisualUpDownButton))
                    {
                        index--;
                        continue;
                    }
                    VisualUpDownButton button1 = (VisualUpDownButton) this._InputGroup.Items[index];
                    this._InputGroup.Items.RemoveAt(index);
                }
                if (this.ShowUpDown)
                {
                    VisualUpDownButton item = new VisualUpDownButton {
                        Alignment = FastReport.DevComponents.Editors.eItemAlignment.Right,
                        AutoChange = eUpDownButtonAutoChange.FocusedItem,
                        ItemType = eSystemItemType.SystemButton,
                        Enabled = this.LockUpdateChecked
                    };
                    this._InputGroup.Items.Add(item);
                }
                return;
            }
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
                this.ExecuteCommand();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((this._FreeTextEntryToggleKey == Keys.None) || (keyData != this._FreeTextEntryToggleKey))
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }
            this.FreeTextEntryMode = !this.FreeTextEntryMode;
            if (this.FreeTextEntryMode && (this._FreeTextEntryBox != null))
            {
                this._FreeTextEntryBox.Focus();
            }
            return true;
        }

        protected override void RecreateButtons()
        {
            base.RecreateButtons();
            this.OnShowUpDownChanged();
            this.OnShowCheckBoxChanged();
        }

        private void RevertFreeTextValue(object sender, EventArgs e)
        {
            if (this._FreeTextEntryBox != null)
            {
                this._FreeTextEntryBox.Text = this.Text;
            }
        }

        public void ShowDropDown()
        {
            this.ShowDropDown(this._DropDownControl);
        }

        private void ShowDropDown(Control dropDownControl)
        {
            if ((dropDownControl != null) || (this._PopupItem.SubItems.Count != 0))
            {
                if (this._PopupItem.Expanded)
                {
                    this._PopupItem.Expanded = false;
                }
                else
                {
                    ControlContainerItem item = null;
                    ItemContainer container = null;
                    if (dropDownControl != null)
                    {
                        container = new ItemContainer {
                            Name = _DropDownItemContainerName
                        };
                        item = new ControlContainerItem(_DropDownControlContainerName);
                        container.SubItems.Add(item);
                        this._PopupItem.SubItems.Insert(0, container);
                    }
                    CancelEventArgs e = new CancelEventArgs();
                    this.OnButtonDropDownClick(e);
                    if (e.Cancel || (this._PopupItem.SubItems.Count == 0))
                    {
                        if (container != null)
                        {
                            this._PopupItem.SubItems.Remove(container);
                        }
                    }
                    else
                    {
                        this._PreviousDropDownControlParent = dropDownControl.Parent;
                        item.Control = dropDownControl;
                        this._PopupItem.SetDisplayRectangle(base.ClientRectangle);
                        if (this.RightToLeft == RightToLeft.No)
                        {
                            Point p = new Point(base.Width - this._PopupItem.PopupSize.Width, base.Height);
                            ScreenInformation information = BarFunctions.ScreenFromControl(this);
                            Point point2 = base.PointToScreen(p);
                            if ((information != null) && (information.WorkingArea.X > point2.X))
                            {
                                p.X = 0;
                            }
                            this._PopupItem.PopupLocation = p;
                        }
                        this._PopupItem.Expanded = !this._PopupItem.Expanded;
                    }
                }
            }
        }

        protected virtual void UpdateCalculatorValue(Calculator calculator)
        {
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

        protected virtual void UpdateInputFieldAlignment()
        {
        }

        [Description("Indicates whether input part of the control is read-only. When set to true the input part of the control becomes read-only and does not allow the typing. However, drop-down and up/down buttons part if visible still allows user to possibly change the value of the control through the method you can provide on drop-down or through up/down buttons. Use this property to allow change of the value through drop-down or up/down buttons only."), DefaultValue(false)]
        public bool IsInputReadOnly
        {
            get => 
                this._InputGroup.IsReadOnly;
            set
            {
                this._InputGroup.IsReadOnly = value;
                if (this._FreeTextEntryBox != null)
                {
                    this._FreeTextEntryBox.ReadOnly = value || !this.LockUpdateChecked;
                }
            }
        }

        [DefaultValue(false), Description("Indicates whether a check box is displayed to the left of the input value which allows locking of the control.")]
        public bool ShowCheckBox
        {
            get => 
                this._ShowCheckBox;
            set
            {
                this._ShowCheckBox = value;
                this.OnShowCheckBoxChanged();
            }
        }

        private FastReport.DevComponents.Editors.LockUpdateCheckBox LockUpdateCheckBox =>
            !(this._InputGroup.Items[0] is FastReport.DevComponents.Editors.LockUpdateCheckBox) ? null : ((FastReport.DevComponents.Editors.LockUpdateCheckBox) this._InputGroup.Items[0]);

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

        [DefaultValue(false)]
        public bool ShowUpDown
        {
            get => 
                this._ShowUpDown;
            set
            {
                this._ShowUpDown = value;
                this.OnShowUpDownChanged();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the button that shows drop-down when clicked.")]
        public InputButtonSettings ButtonDropDown =>
            this._ButtonDropDown;

        [Category("Buttons"), Description("Describes the settings for the button that clears the content of the control when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonClear =>
            this._ButtonClear;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the button that switches the control into the free-text entry mode when clicked.")]
        public InputButtonSettings ButtonFreeText =>
            this._ButtonFreeText;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the button that displays popup calculator."), Category("Buttons")]
        public InputButtonSettings ButtonCalculator =>
            this._ButtonCalculator;

        [DefaultValue(""), Description("Indicates Numeric String Format that is used to format the numeric value entered for display purpose.")]
        public string DisplayFormat
        {
            get => 
                this._DisplayFormat;
            set
            {
                if (value != null)
                {
                    12.ToString(value);
                    this._DisplayFormat = value;
                    this.OnDisplayFormatChanged();
                    base.Invalidate();
                    this.RootVisualItem.InvalidateArrange();
                }
            }
        }

        [DefaultValue(true), Description("Indicates whether empty null/nothing state of the control is allowed.")]
        public bool AllowEmptyState
        {
            get => 
                this._InputGroup.AllowEmptyState;
            set
            {
                this._InputGroup.AllowEmptyState = value;
                base.Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsEmpty
        {
            get => 
                this._InputGroup.IsEmpty;
            set => 
                this._InputGroup.IsEmpty = value;
        }

        protected override bool EatMenuFilterKeyDown =>
            (!this._IsCalculatorDisplayed || (this._DropDownCalculator == null)) ? base.EatMenuFilterKeyDown : false;

        protected bool IsCalculatorDisplayed =>
            this._IsCalculatorDisplayed;

        [Category("Appearance"), Browsable(true), Description("Indicates alignment of input fields inside of the control."), DefaultValue(2)]
        public override eHorizontalAlignment InputHorizontalAlignment
        {
            get => 
                base.InputHorizontalAlignment;
            set => 
                base.InputHorizontalAlignment = value;
        }

        [Description("Indicates reference of the control that will be displayed on popup that is shown when drop-down button is clicked."), DefaultValue((string) null)]
        public Control DropDownControl
        {
            get => 
                this._DropDownControl;
            set => 
                this._DropDownControl = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SubItemsCollection DropDownItems =>
            this._PopupItem.SubItems;

        [DefaultValue(false), Description("Indicates whether auto-overwrite functionality for input is enabled.")]
        public bool AutoOverwrite
        {
            get => 
                this._InputGroup.AutoOverwrite;
            set => 
                this._InputGroup.AutoOverwrite = value;
        }

        [Category("Commands"), Description("Indicates the command assigned to the item."), DefaultValue((string) null)]
        public FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                (FastReport.DevComponents.DotNetBar.Command) ((ICommandSource) this).Command;
            set => 
                ((ICommandSource) this).Command = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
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

        [DefaultValue((string) null), Browsable(true), TypeConverter(typeof(StringConverter)), Localizable(true), Description("Indicates user defined data value that can be passed to the command when it is executed."), Category("Commands")]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }

        [DefaultValue(0), Category("Free-Text"), Description("")]
        public Keys FreeTextEntryToggleKey
        {
            get => 
                this._FreeTextEntryToggleKey;
            set => 
                this._FreeTextEntryToggleKey = value;
        }

        [DefaultValue(true), Description("Indicates whether free text entries are attempted to be auto-resolved to dates like Today to today's date or Now to date and time now etc."), Category("Free-Text")]
        public bool AutoResolveFreeTextEntries
        {
            get => 
                this._AutoResolveFreeTextEntries;
            set => 
                this._AutoResolveFreeTextEntries = value;
        }

        [Description("Indicates whether free-text entry is automatically turned off when control loses input focus."), DefaultValue(false), Category("Free-Text")]
        public bool AutoOffFreeTextEntry
        {
            get => 
                this._AutoOffFreeTextEntry;
            set => 
                this._AutoOffFreeTextEntry = value;
        }

        [Description("Indicates whether control input is in free-text input mode."), DefaultValue(false), Category("Free-Text")]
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

