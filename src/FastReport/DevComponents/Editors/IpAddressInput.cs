namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.IpAddressInputDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true), ToolboxBitmap(typeof(DotNetBarManager), "IpAddressInput.ico")]
    public class IpAddressInput : VisualControlBase, ICommandSource
    {
        private CancelEventHandler ButtonClearClick;
        private CancelEventHandler ButtonDropDownClick;
        private EventHandler LockUpdateChanged;
        private EventHandler ValueChanged;
        private IpAddressGroup _IpGroup;
        private InputButtonSettings _ButtonDropDown;
        private InputButtonSettings _ButtonClear;
        private InputButtonSettings _ButtonFreeText;
        private Control _DropDownControl;
        private ButtonItem _PopupItem;
        private Control _PreviousDropDownControlParent;
        private static string _DropDownControlContainerName;
        private static string _DropDownItemContainerName;
        private DateTime _CloseTime;
        private bool _ShowCheckBox;
        private bool _LockUpdateChecked;
        private string _Value;
        private FreeTextEntryConversionEventHandler ConvertFreeTextEntry;
        private CancelEventHandler ButtonFreeTextClick;
        private bool _AutoResolveFreeTextEntries;
        private bool _AutoOffFreeTextEntry;
        private bool _FreeTextEntryMode;
        private FreeTextEntryBox _FreeTextEntryBox;
        private ICommand _Command;
        private object _CommandParameter;

        public event CancelEventHandler ButtonClearClick;

        public event CancelEventHandler ButtonDropDownClick;

        public event CancelEventHandler ButtonFreeTextClick;

        [Category("Free-Text"), Description("Occurs if Free-Text entry value is not natively recognized by the control and provides you with opportunity to convert that value to the value control expects.")]
        public event FreeTextEntryConversionEventHandler ConvertFreeTextEntry;

        public event EventHandler LockUpdateChanged;

        public event EventHandler ValueChanged;

        static IpAddressInput();
        public IpAddressInput();
        private void ApplyFreeTextValue(object sender, EventArgs e);
        private void ClearButtonClick(object sender, EventArgs e);
        public void CloseDropDown();
        public virtual void Copy();
        protected override VisualItem CreateButton(InputButtonSettings buttonSettings);
        protected override PopupItem CreatePopupItem();
        protected override VisualItem CreateRootVisual();
        protected override SortedList CreateSortedButtonList();
        public virtual void Cut();
        private void DropDownButtonMouseDown(object sender, MouseEventArgs e);
        private void DropDownPopupClose(object sender, EventArgs e);
        protected virtual void ExecuteCommand();
        private void FreeTextButtonClick(object sender, EventArgs e);
        private void FreeTextLostFocus(object sender, EventArgs e);
        protected override Control GetFreeTextBox();
        protected override void HideFreeTextBoxEntry();
        private void InputItemValueChanged(object sender, EventArgs e);
        private void InternalValueChanged();
        private void LockCheckedChanged(object sender, EventArgs e);
        protected virtual void OnButtonClearClick(CancelEventArgs e);
        protected virtual void OnButtonDropDownClick(CancelEventArgs e);
        protected virtual void OnButtonFreeTextClick(CancelEventArgs e);
        protected virtual void OnCommandChanged();
        protected virtual void OnConvertFreeTextEntry(FreeTextEntryConversionEventArgs e);
        private void OnFreeTextEntryModeChanged();
        protected override void OnIsKeyboardFocusWithinChanged();
        protected virtual void OnLockUpdateChanged(EventArgs e);
        protected virtual void OnShowCheckBoxChanged();
        protected virtual void OnValueChanged(EventArgs eventArgs);
        public virtual void Paste();
        private void RevertFreeTextValue(object sender, EventArgs e);
        public void ShowDropDown();
        private void UpdateFreeTextBoxVisibility();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the button that shows drop-down when clicked.")]
        public InputButtonSettings ButtonDropDown { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the button that clears the content of the control when clicked.")]
        public InputButtonSettings ButtonClear { get; }

        [Category("Buttons"), Description("Describes the settings for the button that switches the control into the free-text entry mode when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonFreeText { get; }

        [DefaultValue(false), Description("Indicates whether auto-overwrite functionality for input is enabled.")]
        public bool AutoOverwrite { get; set; }

        [Description("Indicates whether empty null/nothing state of the control is allowed."), DefaultValue(true)]
        public bool AllowEmptyState { get; set; }

        [DefaultValue((string) null), Description("Indicates reference of the control that will be displayed on popup that is shown when drop-down button is clicked.")]
        public Control DropDownControl { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SubItemsCollection DropDownItems { get; }

        [DefaultValue(false), Description("Indicates whether input part of the control is read-only.")]
        public bool IsInputReadOnly { get; set; }

        [Description("Indicates whether a check box is displayed to the left of the input value which allows locking of the control."), DefaultValue(false)]
        public bool ShowCheckBox { get; set; }

        private FastReport.DevComponents.Editors.LockUpdateCheckBox LockUpdateCheckBox { get; }

        [DefaultValue(false), Description("Indicates whether check box shown using ShowCheckBox property which locks/unlocks the control update is checked.")]
        public bool LockUpdateChecked { get; set; }

        [Description("List of characters that when pressed would select next input field."), DefaultValue("."), Category("Behavior")]
        public string SelectNextInputCharacters { get; set; }

        [Description("Gets or sets the IP Address value."), Bindable(true), DefaultValue((string) null)]
        public string Value { get; set; }

        protected override bool IsWatermarkRendered { get; }

        [Description("Indicates whether free text entries are attempted to be auto-resolved to IP address as host/domain names."), DefaultValue(true), Category("Free-Text")]
        public bool AutoResolveFreeTextEntries { get; set; }

        [DefaultValue(false), Description("Indicates whether free-text entry is automatically turned off when control loses input focus."), Category("Free-Text")]
        public bool AutoOffFreeTextEntry { get; set; }

        [DefaultValue(false), Category("Free-Text"), Description("Indicates whether control input is in free-text input mode.")]
        public bool FreeTextEntryMode { get; set; }

        protected override bool SupportsFreeTextEntry { get; }

        protected override bool IsFreeTextEntryVisible { get; }

        [Category("Commands"), Description("Indicates the command assigned to the item."), DefaultValue((string) null)]
        public FastReport.DevComponents.DotNetBar.Command Command { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        ICommand ICommandSource.Command { get; set; }

        [Browsable(true), TypeConverter(typeof(StringConverter)), Localizable(true), DefaultValue((string) null), Category("Commands"), Description("Indicates user defined data value that can be passed to the command when it is executed.")]
        public object CommandParameter { get; set; }
    }
}

