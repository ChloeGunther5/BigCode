namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), ComVisible(false), ToolboxBitmap(typeof(DataGridViewButtonXColumn), "ButtonX.ButtonX.ico")]
    public class DataGridViewButtonXColumn : DataGridViewButtonColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<EventArgs> Click;
        private FastReport.DevComponents.DotNetBar.ButtonX _ButtonX;
        private int _ActiveRowIndex = -1;
        private int _CurrentRowIndex = -1;
        private bool _ExpandClosed;
        private bool _InCellCallBack;
        private Bitmap _CellBitmap;

        [Description("Occurs right before a Button Cell is painted.")]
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

        [Description("Occurs when a Button Cell is Clicked.")]
        public event EventHandler<EventArgs> Click
        {
            add
            {
                EventHandler<EventArgs> click = this.Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = click;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    click = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> click = this.Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = click;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    click = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public DataGridViewButtonXColumn()
        {
            this.CellTemplate = new DataGridViewButtonXCell();
            this._ButtonX = new FastReport.DevComponents.DotNetBar.ButtonX();
            this._ButtonX.Visible = false;
            this._ButtonX.FadeEffect = false;
            this.HookEvents(true);
        }

        private void ButtonItem_Click(object sender, EventArgs e)
        {
            if (this.Click != null)
            {
                this.Click(sender, e);
            }
        }

        private void ButtonItem_ExpandChange(object sender, EventArgs e)
        {
            if (!this._ButtonX.ButtonItem.Expanded)
            {
                base.DataGridView.InvalidateCell(base.Index, this.ActiveRowIndex);
                this._ExpandClosed = this._ActiveRowIndex == this._CurrentRowIndex;
                this._ActiveRowIndex = -1;
                if (this._CurrentRowIndex >= 0)
                {
                    DataGridViewButtonXCell cell = base.DataGridView.Rows[this._CurrentRowIndex].Cells[base.Index] as DataGridViewButtonXCell;
                    if (cell != null)
                    {
                        cell.DoMouseEnter(this._CurrentRowIndex);
                    }
                }
            }
        }

        public override object Clone()
        {
            DataGridViewButtonXColumn column = base.Clone() as DataGridViewButtonXColumn;
            if (column != null)
            {
                this._ButtonX.ButtonItem.InternalCopyToItem(column.ButtonX.ButtonItem);
                column.Enabled = this.Enabled;
                column.TextAlignment = this.TextAlignment;
                column.ImageTextSpacing = this.ImageTextSpacing;
                column.Shape = this.Shape;
            }
            return column;
        }

        protected override void Dispose(bool disposing)
        {
            this.HookEvents(false);
            if (disposing)
            {
                this._ButtonX.Dispose();
            }
            if (this._CellBitmap != null)
            {
                this._CellBitmap.Dispose();
                this._CellBitmap = null;
            }
            base.Dispose(disposing);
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

        private void HookEvents(bool hook)
        {
            if (hook)
            {
                this._ButtonX.ButtonItem.Click += new EventHandler(this.ButtonItem_Click);
                this._ButtonX.ButtonItem.ExpandChange += new EventHandler(this.ButtonItem_ExpandChange);
            }
            else
            {
                this._ButtonX.ButtonItem.Click -= new EventHandler(this.ButtonItem_Click);
                this._ButtonX.ButtonItem.ExpandChange -= new EventHandler(this.ButtonItem_ExpandChange);
            }
        }

        internal void OnBeforeCellPaint(int rowIndex, int columnIndex)
        {
            if (this.BeforeCellPaint != null)
            {
                this.BeforeCellPaint(this, new BeforeCellPaintEventArgs(rowIndex, columnIndex));
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageFixedSize() => 
            this._ButtonX.ShouldSerializeImageFixedSize();

        internal int ActiveRowIndex
        {
            get => 
                this._ActiveRowIndex;
            set => 
                this._ActiveRowIndex = value;
        }

        internal FastReport.DevComponents.DotNetBar.ButtonX ButtonX =>
            this._ButtonX;

        internal int CurrentRowIndex
        {
            get => 
                this._CurrentRowIndex;
            set => 
                this._CurrentRowIndex = value;
        }

        internal bool ExpandClosed
        {
            get => 
                this._ExpandClosed;
            set => 
                this._ExpandClosed = value;
        }

        internal bool InCellCallBack
        {
            get => 
                this._InCellCallBack;
            set => 
                this._InCellCallBack = value;
        }

        [Category("Behavior"), DefaultValue(false), Browsable(true), Description("Indicates whether Checked property is automatically inverted when button is clicked.")]
        public bool AutoCheckOnClick
        {
            get => 
                this._ButtonX.AutoCheckOnClick;
            set => 
                this._ButtonX.AutoCheckOnClick = value;
        }

        [DevCoBrowsable(true), Category("Behavior"), Browsable(true), Description("Indicates whether the button will auto-expand (display pop-up menu or toolbar) when clicked."), DefaultValue(false)]
        public virtual bool AutoExpandOnClick
        {
            get => 
                this._ButtonX.AutoExpandOnClick;
            set => 
                this._ButtonX.AutoExpandOnClick = value;
        }

        [DefaultValue(false), Description("Indicates whether item is checked or not."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public virtual bool Checked
        {
            get => 
                this._ButtonX.Checked;
            set => 
                this._ButtonX.Checked = value;
        }

        [DevCoBrowsable(false), Browsable(false), Description("Gets or sets Bar Color Scheme."), Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme
        {
            get => 
                this._ButtonX.ColorScheme;
            set => 
                this._ButtonX.ColorScheme = value;
        }

        [Category("Appearance"), NotifyParentProperty(true), Browsable(true), DefaultValue(1), DevCoBrowsable(false), Description("Indicates predefined color of button when Office 2007 style is used.")]
        public eButtonColor ColorTable
        {
            get => 
                this._ButtonX.ColorTable;
            set => 
                this._ButtonX.ColorTable = value;
        }

        [Browsable(true), DefaultValue(""), Description("Indicates custom color table name for the button when Office 2007 style is used."), DevCoBrowsable(false), Category("Appearance")]
        public string CustomColorName
        {
            get => 
                this._ButtonX.CustomColorName;
            set => 
                this._ButtonX.CustomColorName = value;
        }

        [Description("The image that will be displayed when item is disabled."), DevCoBrowsable(true), Category("Appearance"), Browsable(true), DefaultValue((string) null)]
        public System.Drawing.Image DisabledImage
        {
            get => 
                this._ButtonX.DisabledImage;
            set => 
                this._ButtonX.DisabledImage = value;
        }

        [Category("Appearance"), Browsable(true), DefaultValue(true), Description("Indicates whether text-markup support is enabled for items Text property.")]
        public bool EnableMarkup
        {
            get => 
                this._ButtonX.EnableMarkup;
            set => 
                this._ButtonX.EnableMarkup = value;
        }

        [DefaultValue(true), Description("Indicates whether the control can respond to user interaction."), Browsable(true), Category("Behavior")]
        public bool Enabled
        {
            get => 
                this._ButtonX.Enabled;
            set => 
                this._ButtonX.Enabled = value;
        }

        [Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Appearance"), Description("Indicates the button mouse over tracking style. Setting the value to Color will render the image in gray-scale when mouse is not over the item.")]
        public eHotTrackingStyle HotTrackingStyle
        {
            get => 
                this._ButtonX.HotTrackingStyle;
            set => 
                this._ButtonX.HotTrackingStyle = value;
        }

        [Description("The image that will be displayed when mouse hovers over the item."), Category("Appearance"), DefaultValue((string) null), Browsable(true), DevCoBrowsable(true)]
        public System.Drawing.Image HoverImage
        {
            get => 
                this._ButtonX.HoverImage;
            set => 
                this._ButtonX.HoverImage = value;
        }

        [Category("Appearance"), DefaultValue((string) null), Description("The image that will be displayed on the face of the button."), Browsable(true), DevCoBrowsable(true)]
        public System.Drawing.Image Image
        {
            get => 
                this._ButtonX.Image;
            set => 
                this._ButtonX.Image = value;
        }

        [Browsable(true)]
        public Size ImageFixedSize
        {
            get => 
                this._ButtonX.ImageFixedSize;
            set => 
                this._ButtonX.ImageFixedSize = value;
        }

        [DefaultValue(0), DevCoBrowsable(true), Description("The alignment of the image in relation to text displayed by this item."), Browsable(true), Category("Appearance")]
        public eImagePosition ImagePosition
        {
            get => 
                this._ButtonX.ImagePosition;
            set => 
                this._ButtonX.ImagePosition = value;
        }

        [Description("Indicates amount of spacing between button image if specified and text."), Browsable(true), DefaultValue(0), Category("Layout")]
        public int ImageTextSpacing
        {
            get => 
                this._ButtonX.ImageTextSpacing;
            set => 
                this._ButtonX.ImageTextSpacing = value;
        }

        [DefaultValue(0), Description("Indicates location of popup in relation to it's parent."), DevCoBrowsable(false), Browsable(true)]
        public ePopupSide PopupSide
        {
            get => 
                this._ButtonX.PopupSide;
            set => 
                this._ButtonX.PopupSide = value;
        }

        [Category("Appearance"), DevCoBrowsable(true), Browsable(true), Description("The image that will be displayed when item is pressed."), DefaultValue((string) null)]
        public System.Drawing.Image PressedImage
        {
            get => 
                this._ButtonX.PressedImage;
            set => 
                this._ButtonX.PressedImage = value;
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ShapeTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue((string) null), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShapeStringConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
        public ShapeDescriptor Shape
        {
            get => 
                this._ButtonX.Shape;
            set => 
                this._ButtonX.Shape = value;
        }

        [Category("Behavior"), Description("Determines whether sub-items are displayed."), DevCoBrowsable(true), DefaultValue(true), Browsable(true)]
        public bool ShowSubItems
        {
            get => 
                this._ButtonX.ShowSubItems;
            set => 
                this._ButtonX.ShowSubItems = value;
        }

        [Category("Appearance"), Browsable(true), Description("Indicates whether button appears as split button."), DefaultValue(false)]
        public bool SplitButton
        {
            get => 
                this._ButtonX.SplitButton;
            set => 
                this._ButtonX.SplitButton = value;
        }

        [DefaultValue(4), Description("Specifies the visual style of the button."), Category("Appearance")]
        public eDotNetBarStyle Style
        {
            get => 
                this._ButtonX.Style;
            set => 
                this._ButtonX.Style = value;
        }

        [DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SubItemsCollection SubItems =>
            this._ButtonX.SubItems;

        [DefaultValue(12), Browsable(true), DevCoBrowsable(true), Description("Indicates the width of the expand part of the button item."), Category("Behavior")]
        public int SubItemsExpandWidth
        {
            get => 
                this._ButtonX.SubItemsExpandWidth;
            set => 
                this._ButtonX.SubItemsExpandWidth = value;
        }

        [Browsable(true), Category("Appearance"), DefaultValue(""), Description("Indicates the default Text to display on the Button.")]
        public string Text
        {
            get => 
                this._InCellCallBack ? this._ButtonX.Text : base.Text;
            set
            {
                if (this._InCellCallBack)
                {
                    this._ButtonX.Text = value;
                }
                else
                {
                    base.Text = value;
                }
            }
        }

        [DefaultValue(1), Category("Appearance"), Description("Indicates text alignment. Applies only when button text is not composed using text markup. Default value is center."), Browsable(true)]
        public eButtonTextAlignment TextAlignment
        {
            get => 
                this._ButtonX.TextAlignment;
            set => 
                this._ButtonX.TextAlignment = value;
        }

        [Browsable(false)]
        public bool OwnerPaintCell =>
            true;
    }
}

