namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(DataGridViewButtonXColumn), "IntegerInput.ico"), ToolboxItem(false), ComVisible(false)]
    public class DataGridViewIntegerInputColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<CancelEventArgs> ButtonClearClick;
        private EventHandler<EventArgs> ButtonCustomClick;
        private EventHandler<EventArgs> ButtonCustom2Click;
        private EventHandler<CancelEventArgs> ButtonDropDownClick;
        private EventHandler<CancelEventArgs> ButtonFreeTextClick;
        private EventHandler<FreeTextEntryConversionEventArgs> ConvertFreeTextEntry;
        private FastReport.DevComponents.Editors.IntegerInput _IngegerInput;
        private Bitmap _CellBitmap;
        private bool _DisplayControlForCurrentCellOnly = true;

        [Description("Occurs right before an IntegerInput Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint
        {
            add
            {
                EventHandler<BeforeCellPaintEventArgs> beforeCellPaint = this.BeforeCellPaint;
                while (true)
                {
                    EventHandler<BeforeCellPaintEventArgs> comparand = beforeCellPaint;
                    EventHandler<BeforeCellPaintEventArgs> handler3 = comparand + value;
                    beforeCellPaint = Interlocked.CompareExchange<EventHandler<BeforeCellPaintEventArgs>>(ref this.BeforeCellPaint, handler3, comparand);
                    if (ReferenceEquals(beforeCellPaint, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<BeforeCellPaintEventArgs> beforeCellPaint = this.BeforeCellPaint;
                while (true)
                {
                    EventHandler<BeforeCellPaintEventArgs> comparand = beforeCellPaint;
                    EventHandler<BeforeCellPaintEventArgs> handler3 = comparand - value;
                    beforeCellPaint = Interlocked.CompareExchange<EventHandler<BeforeCellPaintEventArgs>>(ref this.BeforeCellPaint, handler3, comparand);
                    if (ReferenceEquals(beforeCellPaint, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Clear button is clicked and allows you to cancel the default action performed by the button.")]
        public event EventHandler<CancelEventArgs> ButtonClearClick
        {
            add
            {
                EventHandler<CancelEventArgs> buttonClearClick = this.ButtonClearClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonClearClick;
                    EventHandler<CancelEventArgs> handler3 = comparand + value;
                    buttonClearClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonClearClick, handler3, comparand);
                    if (ReferenceEquals(buttonClearClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<CancelEventArgs> buttonClearClick = this.ButtonClearClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonClearClick;
                    EventHandler<CancelEventArgs> handler3 = comparand - value;
                    buttonClearClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonClearClick, handler3, comparand);
                    if (ReferenceEquals(buttonClearClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when ButtonCustom2 control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustom2Click
        {
            add
            {
                EventHandler<EventArgs> objA = this.ButtonCustom2Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = objA;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustom2Click, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> objA = this.ButtonCustom2Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = objA;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustom2Click, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when ButtonCustom control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustomClick
        {
            add
            {
                EventHandler<EventArgs> buttonCustomClick = this.ButtonCustomClick;
                while (true)
                {
                    EventHandler<EventArgs> comparand = buttonCustomClick;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    buttonCustomClick = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustomClick, handler3, comparand);
                    if (ReferenceEquals(buttonCustomClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> buttonCustomClick = this.ButtonCustomClick;
                while (true)
                {
                    EventHandler<EventArgs> comparand = buttonCustomClick;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    buttonCustomClick = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustomClick, handler3, comparand);
                    if (ReferenceEquals(buttonCustomClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Drop-Down button that shows calendar is clicked and allows you to cancel showing of the popup.")]
        public event EventHandler<CancelEventArgs> ButtonDropDownClick
        {
            add
            {
                EventHandler<CancelEventArgs> buttonDropDownClick = this.ButtonDropDownClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonDropDownClick;
                    EventHandler<CancelEventArgs> handler3 = comparand + value;
                    buttonDropDownClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonDropDownClick, handler3, comparand);
                    if (ReferenceEquals(buttonDropDownClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<CancelEventArgs> buttonDropDownClick = this.ButtonDropDownClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonDropDownClick;
                    EventHandler<CancelEventArgs> handler3 = comparand - value;
                    buttonDropDownClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonDropDownClick, handler3, comparand);
                    if (ReferenceEquals(buttonDropDownClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Free-Text button is clicked and allows you to cancel its default action.")]
        public event EventHandler<CancelEventArgs> ButtonFreeTextClick
        {
            add
            {
                EventHandler<CancelEventArgs> buttonFreeTextClick = this.ButtonFreeTextClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonFreeTextClick;
                    EventHandler<CancelEventArgs> handler3 = comparand + value;
                    buttonFreeTextClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonFreeTextClick, handler3, comparand);
                    if (ReferenceEquals(buttonFreeTextClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<CancelEventArgs> buttonFreeTextClick = this.ButtonFreeTextClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonFreeTextClick;
                    EventHandler<CancelEventArgs> handler3 = comparand - value;
                    buttonFreeTextClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonFreeTextClick, handler3, comparand);
                    if (ReferenceEquals(buttonFreeTextClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs if Free-Text entry value is not natively recognized by the control and provides you with opportunity to convert that value to the value the control expects.")]
        public event EventHandler<FreeTextEntryConversionEventArgs> ConvertFreeTextEntry
        {
            add
            {
                EventHandler<FreeTextEntryConversionEventArgs> convertFreeTextEntry = this.ConvertFreeTextEntry;
                while (true)
                {
                    EventHandler<FreeTextEntryConversionEventArgs> comparand = convertFreeTextEntry;
                    EventHandler<FreeTextEntryConversionEventArgs> handler3 = comparand + value;
                    convertFreeTextEntry = Interlocked.CompareExchange<EventHandler<FreeTextEntryConversionEventArgs>>(ref this.ConvertFreeTextEntry, handler3, comparand);
                    if (ReferenceEquals(convertFreeTextEntry, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<FreeTextEntryConversionEventArgs> convertFreeTextEntry = this.ConvertFreeTextEntry;
                while (true)
                {
                    EventHandler<FreeTextEntryConversionEventArgs> comparand = convertFreeTextEntry;
                    EventHandler<FreeTextEntryConversionEventArgs> handler3 = comparand - value;
                    convertFreeTextEntry = Interlocked.CompareExchange<EventHandler<FreeTextEntryConversionEventArgs>>(ref this.ConvertFreeTextEntry, handler3, comparand);
                    if (ReferenceEquals(convertFreeTextEntry, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public DataGridViewIntegerInputColumn()
        {
            this.CellTemplate = new DataGridViewIntegerInputCell();
            this._IngegerInput = new FastReport.DevComponents.Editors.IntegerInput();
            this._IngegerInput.BackgroundStyle.Class = ElementStyleClassKeys.DataGridViewNumericBorderKey;
            this._IngegerInput.Visible = false;
        }

        public override object Clone()
        {
            DataGridViewIntegerInputColumn column = base.Clone() as DataGridViewIntegerInputColumn;
            if (column != null)
            {
                column.DisplayFormat = this.DisplayFormat;
                column.Enabled = this.Enabled;
                column.Increment = this.Increment;
                column.InputHorizontalAlignment = this.InputHorizontalAlignment;
                column.LockUpdateChecked = this.LockUpdateChecked;
                column.MaxValue = this.MaxValue;
                column.MinValue = this.MinValue;
                column.ShowCheckBox = this.ShowCheckBox;
                column.ShowUpDown = this.ShowUpDown;
                column.DisplayControlForCurrentCellOnly = this.DisplayControlForCurrentCellOnly;
                column.BackgroundStyle.ApplyStyle(this.IntegerInput.BackgroundStyle);
                column.BackgroundStyle.Class = this.IntegerInput.BackgroundStyle.Class;
                this.IntegerInput.ButtonClear.CopyToItem(column.IntegerInput.ButtonClear);
                this.IntegerInput.ButtonDropDown.CopyToItem(column.IntegerInput.ButtonDropDown);
                this.IntegerInput.ButtonFreeText.CopyToItem(column.IntegerInput.ButtonFreeText);
                this.IntegerInput.ButtonCustom.CopyToItem(column.IntegerInput.ButtonCustom);
                this.IntegerInput.ButtonCustom2.CopyToItem(column.IntegerInput.ButtonCustom2);
            }
            return column;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this._IngegerInput.Dispose();
            }
            if (this._CellBitmap != null)
            {
                this._CellBitmap.Dispose();
                this._CellBitmap = null;
            }
            base.Dispose(disposing);
        }

        internal void DoButtonClearClick(object sender, CancelEventArgs e)
        {
            if (this.ButtonClearClick != null)
            {
                this.ButtonClearClick(this, e);
            }
        }

        internal void DoButtonCustom2Click(object sender, EventArgs e)
        {
            if (this.ButtonCustom2Click != null)
            {
                this.ButtonCustom2Click(this, e);
            }
        }

        internal void DoButtonCustomClick(object sender, EventArgs e)
        {
            if (this.ButtonCustomClick != null)
            {
                this.ButtonCustomClick(this, e);
            }
        }

        internal void DoButtonDropDownClick(object sender, CancelEventArgs e)
        {
            if (this.ButtonDropDownClick != null)
            {
                this.ButtonDropDownClick(this, e);
            }
        }

        internal void DoButtonFreeTextClick(object sender, CancelEventArgs e)
        {
            if (this.ButtonFreeTextClick != null)
            {
                this.ButtonFreeTextClick(this, e);
            }
        }

        internal void DoConvertFreeTextEntry(object sender, FreeTextEntryConversionEventArgs e)
        {
            if (this.ConvertFreeTextEntry != null)
            {
                this.ConvertFreeTextEntry(this, e);
            }
        }

        internal Bitmap GetCellBitmap(Rectangle cellBounds)
        {
            if ((this._CellBitmap == null) || ((this._CellBitmap.Width != cellBounds.Width) || (this._CellBitmap.Height < cellBounds.Height)))
            {
                if (this._CellBitmap != null)
                {
                    this._CellBitmap.Dispose();
                }
                this._CellBitmap = new Bitmap(cellBounds.Width, cellBounds.Height);
            }
            return this._CellBitmap;
        }

        internal void OnBeforeCellPaint(int rowIndex, int columnIndex)
        {
            if (this.BeforeCellPaint != null)
            {
                this.BeforeCellPaint(this, new BeforeCellPaintEventArgs(rowIndex, columnIndex));
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle()
        {
            this._IngegerInput.ResetBackgroundStyle();
            this._IngegerInput.BackgroundStyle.Class = "TextBoxBorder";
            this._IngegerInput.BackgroundStyle.CornerType = eCornerType.Square;
        }

        internal FastReport.DevComponents.Editors.IntegerInput IntegerInput =>
            this._IngegerInput;

        [Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets or sets control background style."), Browsable(true)]
        public ElementStyle BackgroundStyle =>
            this._IngegerInput.BackgroundStyle;

        [Category("Buttons"), Browsable(true), Description("Describes the settings for the button that clears the content of the control when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonClear =>
            this._IngegerInput.ButtonClear;

        [Browsable(true), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonCustom =>
            this._IngegerInput.ButtonCustom;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Browsable(true), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 =>
            this._IngegerInput.ButtonCustom2;

        [Browsable(true), Category("Buttons"), Description("Describes the settings for the button that shows drop-down when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonDropDown =>
            this._IngegerInput.ButtonDropDown;

        [Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the button that switches the control into the free-text entry mode when clicked."), Browsable(true)]
        public InputButtonSettings ButtonFreeText =>
            this._IngegerInput.ButtonFreeText;

        [Description("Indicates Numeric String Format that is used to format the numeric value entered for display purpose."), DefaultValue(""), Browsable(true)]
        public string DisplayFormat
        {
            get => 
                this._IngegerInput.DisplayFormat;
            set => 
                this._IngegerInput.DisplayFormat = value;
        }

        [Category("Appearance"), Browsable(true), DefaultValue(true), Description("Indicates whether the control will be displayed for the current cell only.")]
        public bool DisplayControlForCurrentCellOnly
        {
            get => 
                this._DisplayControlForCurrentCellOnly;
            set
            {
                if (this._DisplayControlForCurrentCellOnly != value)
                {
                    this._DisplayControlForCurrentCellOnly = value;
                    this._IngegerInput.Invalidate();
                }
            }
        }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether the control can respond to user interaction."), Browsable(true)]
        public bool Enabled
        {
            get => 
                this._IngegerInput.Enabled;
            set => 
                this._IngegerInput.Enabled = value;
        }

        [DefaultValue(1), Description("Indicates value to increment or decrement the value of the control when the up or down buttons are clicked. "), Browsable(true)]
        public int Increment
        {
            get => 
                this._IngegerInput.Increment;
            set => 
                this._IngegerInput.Increment = value;
        }

        [Description("Indicates alignment of input fields inside of the control."), Browsable(true), DefaultValue(2), Category("Appearance")]
        public eHorizontalAlignment InputHorizontalAlignment
        {
            get => 
                this._IngegerInput.InputHorizontalAlignment;
            set => 
                this._IngegerInput.InputHorizontalAlignment = value;
        }

        [DefaultValue(true), Description("Indicates whether check box shown using ShowCheckBox property which locks/unlocks the control update is checked."), Browsable(true)]
        public bool LockUpdateChecked
        {
            get => 
                this._IngegerInput.LockUpdateChecked;
            set => 
                this._IngegerInput.LockUpdateChecked = value;
        }

        [DefaultValue(0x7fffffff), Description("Indicates maximum value that can be entered."), Browsable(true)]
        public int MaxValue
        {
            get => 
                this._IngegerInput.MaxValue;
            set => 
                this._IngegerInput.MaxValue = value;
        }

        [Browsable(true), DefaultValue(-2147483648), Description("Indicates minimum value that can be entered.")]
        public int MinValue
        {
            get => 
                this._IngegerInput.MinValue;
            set => 
                this._IngegerInput.MinValue = value;
        }

        [Description("Indicates whether a check box is displayed to the left of the input value which allows locking of the control."), Browsable(true), DefaultValue(false)]
        public bool ShowCheckBox
        {
            get => 
                this._IngegerInput.ShowCheckBox;
            set => 
                this._IngegerInput.ShowCheckBox = value;
        }

        [Browsable(true), DefaultValue(false)]
        public bool ShowUpDown
        {
            get => 
                this._IngegerInput.ShowUpDown;
            set => 
                this._IngegerInput.ShowUpDown = value;
        }

        [Browsable(false)]
        public bool OwnerPaintCell =>
            true;
    }
}

