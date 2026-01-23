namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.AdvTree.Design.ColumnHeaderDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class ColumnHeader : Component
    {
        private string m_Text;
        private ColumnWidth m_Width;
        private bool m_Sortable;
        private eStyleTextAlignment m_TextAlign;
        private string m_StyleNormal;
        private string m_StyleMouseDown;
        private string m_StyleMouseOver;
        private string m_ColumnName;
        private bool m_Visible;
        private Rectangle m_Bounds;
        private bool m_SizeChanged;
        private string m_Name;
        private EventHandler HeaderSizeChanged;
        private SortCellsEventHandler SortCells;
        private MouseEventHandler MouseDown;
        private MouseEventHandler MouseUp;
        private EventHandler DoubleClick;
        private EventHandler Click;
        private FastReport.DevComponents.AdvTree.ColumnHeaderCollection _Parent;
        private bool _Editable;
        private int _MaxInputLength;
        private int _MinimumWidth;
        private bool _StretchToFill;
        private System.Drawing.Image _Image;
        private eColumnImageAlignment _ImageAlignment;
        private string _DataFieldName;
        private object _Tag;
        private Color _CellsBackColor;
        private int _DisplayIndex;
        private bool _SortingEnabled;
        private eSortDirection _SortDirection;
        private string _Tooltip;
        private FastReport.DevComponents.DotNetBar.ToolTip _ToolTipWnd;
        private EventHandler ToolTipVisibleChanged;
        private bool _ShowToolTips;
        private bool _DoubleClickAutoSize;
        private bool _IsMouseDown;
        private bool _IsMouseOver;
        internal bool IsLastVisible;
        internal bool IsFirstVisible;
        private MouseEventHandler MouseMove;
        private EventHandler MouseEnter;
        private EventHandler MouseLeave;
        private EventHandler MouseHover;
        private eCellEditorType _EditorType;
        private bool _LastSortReverse;
        private IComparer _SortComparer;
        private IComparer _SortComparerReverse;

        public event EventHandler Click
        {
            add
            {
                EventHandler click = this.Click;
                while (true)
                {
                    EventHandler comparand = click;
                    EventHandler handler3 = comparand + value;
                    click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler click = this.Click;
                while (true)
                {
                    EventHandler comparand = click;
                    EventHandler handler3 = comparand - value;
                    click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler DoubleClick
        {
            add
            {
                EventHandler doubleClick = this.DoubleClick;
                while (true)
                {
                    EventHandler comparand = doubleClick;
                    EventHandler handler3 = comparand + value;
                    doubleClick = Interlocked.CompareExchange<EventHandler>(ref this.DoubleClick, handler3, comparand);
                    if (ReferenceEquals(doubleClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler doubleClick = this.DoubleClick;
                while (true)
                {
                    EventHandler comparand = doubleClick;
                    EventHandler handler3 = comparand - value;
                    doubleClick = Interlocked.CompareExchange<EventHandler>(ref this.DoubleClick, handler3, comparand);
                    if (ReferenceEquals(doubleClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler HeaderSizeChanged
        {
            add
            {
                EventHandler headerSizeChanged = this.HeaderSizeChanged;
                while (true)
                {
                    EventHandler comparand = headerSizeChanged;
                    EventHandler handler3 = comparand + value;
                    headerSizeChanged = Interlocked.CompareExchange<EventHandler>(ref this.HeaderSizeChanged, handler3, comparand);
                    if (ReferenceEquals(headerSizeChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler headerSizeChanged = this.HeaderSizeChanged;
                while (true)
                {
                    EventHandler comparand = headerSizeChanged;
                    EventHandler handler3 = comparand - value;
                    headerSizeChanged = Interlocked.CompareExchange<EventHandler>(ref this.HeaderSizeChanged, handler3, comparand);
                    if (ReferenceEquals(headerSizeChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseDown
        {
            add
            {
                MouseEventHandler mouseDown = this.MouseDown;
                while (true)
                {
                    MouseEventHandler comparand = mouseDown;
                    MouseEventHandler handler3 = comparand + value;
                    mouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseDown, handler3, comparand);
                    if (ReferenceEquals(mouseDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseDown = this.MouseDown;
                while (true)
                {
                    MouseEventHandler comparand = mouseDown;
                    MouseEventHandler handler3 = comparand - value;
                    mouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseDown, handler3, comparand);
                    if (ReferenceEquals(mouseDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse enters column header.")]
        public event EventHandler MouseEnter
        {
            add
            {
                EventHandler mouseEnter = this.MouseEnter;
                while (true)
                {
                    EventHandler comparand = mouseEnter;
                    EventHandler handler3 = comparand + value;
                    mouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.MouseEnter, handler3, comparand);
                    if (ReferenceEquals(mouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler mouseEnter = this.MouseEnter;
                while (true)
                {
                    EventHandler comparand = mouseEnter;
                    EventHandler handler3 = comparand - value;
                    mouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.MouseEnter, handler3, comparand);
                    if (ReferenceEquals(mouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse hovers over the column.")]
        public event EventHandler MouseHover
        {
            add
            {
                EventHandler mouseHover = this.MouseHover;
                while (true)
                {
                    EventHandler comparand = mouseHover;
                    EventHandler handler3 = comparand + value;
                    mouseHover = Interlocked.CompareExchange<EventHandler>(ref this.MouseHover, handler3, comparand);
                    if (ReferenceEquals(mouseHover, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler mouseHover = this.MouseHover;
                while (true)
                {
                    EventHandler comparand = mouseHover;
                    EventHandler handler3 = comparand - value;
                    mouseHover = Interlocked.CompareExchange<EventHandler>(ref this.MouseHover, handler3, comparand);
                    if (ReferenceEquals(mouseHover, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse leaves the column header.")]
        public event EventHandler MouseLeave
        {
            add
            {
                EventHandler mouseLeave = this.MouseLeave;
                while (true)
                {
                    EventHandler comparand = mouseLeave;
                    EventHandler handler3 = comparand + value;
                    mouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.MouseLeave, handler3, comparand);
                    if (ReferenceEquals(mouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler mouseLeave = this.MouseLeave;
                while (true)
                {
                    EventHandler comparand = mouseLeave;
                    EventHandler handler3 = comparand - value;
                    mouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.MouseLeave, handler3, comparand);
                    if (ReferenceEquals(mouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse is moving over the column header")]
        public event MouseEventHandler MouseMove
        {
            add
            {
                MouseEventHandler mouseMove = this.MouseMove;
                while (true)
                {
                    MouseEventHandler comparand = mouseMove;
                    MouseEventHandler handler3 = comparand + value;
                    mouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseMove, handler3, comparand);
                    if (ReferenceEquals(mouseMove, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseMove = this.MouseMove;
                while (true)
                {
                    MouseEventHandler comparand = mouseMove;
                    MouseEventHandler handler3 = comparand - value;
                    mouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseMove, handler3, comparand);
                    if (ReferenceEquals(mouseMove, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseUp
        {
            add
            {
                MouseEventHandler mouseUp = this.MouseUp;
                while (true)
                {
                    MouseEventHandler comparand = mouseUp;
                    MouseEventHandler handler3 = comparand + value;
                    mouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseUp, handler3, comparand);
                    if (ReferenceEquals(mouseUp, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseUp = this.MouseUp;
                while (true)
                {
                    MouseEventHandler comparand = mouseUp;
                    MouseEventHandler handler3 = comparand - value;
                    mouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseUp, handler3, comparand);
                    if (ReferenceEquals(mouseUp, comparand))
                    {
                        return;
                    }
                }
            }
        }

        internal event SortCellsEventHandler SortCells
        {
            add
            {
                SortCellsEventHandler sortCells = this.SortCells;
                while (true)
                {
                    SortCellsEventHandler comparand = sortCells;
                    SortCellsEventHandler handler3 = comparand + value;
                    sortCells = Interlocked.CompareExchange<SortCellsEventHandler>(ref this.SortCells, handler3, comparand);
                    if (ReferenceEquals(sortCells, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SortCellsEventHandler sortCells = this.SortCells;
                while (true)
                {
                    SortCellsEventHandler comparand = sortCells;
                    SortCellsEventHandler handler3 = comparand - value;
                    sortCells = Interlocked.CompareExchange<SortCellsEventHandler>(ref this.SortCells, handler3, comparand);
                    if (ReferenceEquals(sortCells, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when item's tooltip visibility has changed.")]
        public event EventHandler ToolTipVisibleChanged
        {
            add
            {
                EventHandler toolTipVisibleChanged = this.ToolTipVisibleChanged;
                while (true)
                {
                    EventHandler comparand = toolTipVisibleChanged;
                    EventHandler handler3 = comparand + value;
                    toolTipVisibleChanged = Interlocked.CompareExchange<EventHandler>(ref this.ToolTipVisibleChanged, handler3, comparand);
                    if (ReferenceEquals(toolTipVisibleChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler toolTipVisibleChanged = this.ToolTipVisibleChanged;
                while (true)
                {
                    EventHandler comparand = toolTipVisibleChanged;
                    EventHandler handler3 = comparand - value;
                    toolTipVisibleChanged = Interlocked.CompareExchange<EventHandler>(ref this.ToolTipVisibleChanged, handler3, comparand);
                    if (ReferenceEquals(toolTipVisibleChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ColumnHeader() : this("")
        {
        }

        public ColumnHeader(string text)
        {
            this.m_Text = "";
            this.m_Sortable = true;
            this.m_StyleNormal = "";
            this.m_StyleMouseDown = "";
            this.m_StyleMouseOver = "";
            this.m_ColumnName = "";
            this.m_Visible = true;
            this.m_Bounds = Rectangle.Empty;
            this.m_SizeChanged = true;
            this.m_Name = "";
            this._Editable = true;
            this._DataFieldName = "";
            this._CellsBackColor = Color.Empty;
            this._DisplayIndex = -1;
            this._SortingEnabled = true;
            this._Tooltip = "";
            this._ShowToolTips = true;
            this._DoubleClickAutoSize = true;
            this.m_Text = text;
            this.m_Width = new ColumnWidth();
            this.m_Width.WidthChanged += new EventHandler(this.WidthChanged);
        }

        public void AutoSize()
        {
            if (this._Parent == null)
            {
                throw new InvalidOperationException("ColumnHeader is not parented.");
            }
            FastReport.DevComponents.AdvTree.AdvTree advTree = this.AdvTree;
            if (advTree == null)
            {
                throw new InvalidOperationException("Cannot obtain reference to parent tree control, column might not be parented.");
            }
            this.Width.AutoSize = true;
            advTree.RecalcLayout();
            advTree.Invalidate();
            this.Width.SetAutoSize(false);
            this.Width.SetAbsolute(this.Width.AutoSizeWidth);
            this.OnHeaderSizeChanged(EventArgs.Empty);
        }

        public virtual FastReport.DevComponents.AdvTree.ColumnHeader Copy() => 
            new FastReport.DevComponents.AdvTree.ColumnHeader { 
                ColumnName = this.ColumnName,
                StyleMouseDown = this.StyleMouseDown,
                StyleMouseOver = this.StyleMouseOver,
                StyleNormal = this.StyleNormal,
                Text = this.Text,
                Visible = this.Visible,
                Width = { 
                    Absolute = this.Width.Absolute,
                    Relative = this.Width.Relative,
                    AutoSize = this.Width.AutoSize,
                    AutoSizeMinHeader = this.Width.AutoSizeMinHeader
                },
                DisplayIndex = this.DisplayIndex,
                SortDirection = this.SortDirection,
                SortingEnabled = this.SortingEnabled,
                StretchToFill = this.StretchToFill,
                Tag = this.Tag,
                DataFieldName = this.DataFieldName,
                DoubleClickAutoSize = this.DoubleClickAutoSize,
                Editable = this.Editable,
                EditorType = this.EditorType,
                Image = this.Image,
                ImageAlignment = this.ImageAlignment,
                MaxInputLength = this.MaxInputLength,
                MinimumWidth = this.MinimumWidth,
                SortComparer = this.SortComparer,
                SortComparerReverse = this.SortComparerReverse
            };

        protected override void Dispose(bool disposing)
        {
            if (BarUtilities.DisposeItemImages)
            {
                BarUtilities.DisposeImage(ref this._Image);
            }
            base.Dispose(disposing);
        }

        protected internal unsafe void HideToolTip()
        {
            if (this._ToolTipWnd != null)
            {
                Rectangle bounds = this._ToolTipWnd.Bounds;
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.Width += 5;
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.Height += 6;
                this.OnTooltip(false);
                this.OnToolTipVisibleChanged(new EventArgs());
                try
                {
                    if (this._ToolTipWnd != null)
                    {
                        this._ToolTipWnd.Hide();
                        this._ToolTipWnd.Dispose();
                        this._ToolTipWnd = null;
                    }
                }
                catch
                {
                }
                FastReport.DevComponents.AdvTree.AdvTree advTree = this.AdvTree;
                if (advTree != null)
                {
                    advTree.Invalidate(advTree.RectangleToClient(bounds), false);
                }
            }
        }

        internal void InternalMouseEnter(EventArgs e)
        {
            this.IsMouseOver = true;
            this.OnMouseEnter(e);
        }

        internal void InternalMouseHover(EventArgs e)
        {
            this.ShowToolTip();
            this.OnMouseHover(e);
        }

        internal void InternalMouseLeave(EventArgs e)
        {
            this.HideToolTip();
            this.IsMouseOver = false;
            this.OnMouseLeave(e);
        }

        internal void InternalMouseMove(MouseEventArgs e)
        {
            this.OnMouseMove(e);
        }

        private unsafe void Invalidate()
        {
            if (this._Parent != null)
            {
                if (this._Parent.Parent == null)
                {
                    if (this._Parent.ParentNode != null)
                    {
                        this._Parent.ParentNode.Invalidate();
                    }
                }
                else if (this._Parent.Parent.ColumnHeaderControl != null)
                {
                    Rectangle bounds = this.Bounds;
                    if (!this.IsFirstVisible)
                    {
                        int cellHorizontalSpacing = this._Parent.Parent.CellHorizontalSpacing;
                        Rectangle* rectanglePtr1 = &bounds;
                        rectanglePtr1.Width += cellHorizontalSpacing;
                        Rectangle* rectanglePtr2 = &bounds;
                        rectanglePtr2.X -= cellHorizontalSpacing;
                    }
                    this._Parent.Parent.ColumnHeaderControl.Invalidate(bounds);
                }
            }
        }

        internal virtual void OnClick(EventArgs e)
        {
            EventHandler click = this.Click;
            if (click != null)
            {
                click(this, e);
            }
        }

        protected virtual void OnDataFieldNameChanged()
        {
        }

        private void OnDisplayIndexChanged(int oldValue, int newValue)
        {
            if (this._Parent != null)
            {
                this._Parent.DisplayIndexChanged(this, newValue, oldValue);
            }
        }

        internal virtual void OnDoubleClick(EventArgs e)
        {
            EventHandler doubleClick = this.DoubleClick;
            if (doubleClick != null)
            {
                doubleClick(this, e);
            }
        }

        private void OnHeaderSizeChanged(EventArgs e)
        {
            EventHandler headerSizeChanged = this.HeaderSizeChanged;
            if (headerSizeChanged != null)
            {
                headerSizeChanged(this, e);
            }
        }

        private void OnImageChanged()
        {
            this.OnSizeChanged();
        }

        private void OnIsMouseDownChanged()
        {
            if ((this._Parent != null) && (this._Parent.ParentNode != null))
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this._Parent.ParentNode.TreeControl;
                if (treeControl != null)
                {
                    treeControl.Invalidate(this.Bounds);
                }
            }
        }

        internal virtual void OnMouseDown(MouseEventArgs e)
        {
            this.HideToolTip();
            if (e.Button == MouseButtons.Left)
            {
                this.IsMouseDown = true;
            }
            MouseEventHandler mouseDown = this.MouseDown;
            if (mouseDown != null)
            {
                mouseDown(this, e);
            }
        }

        protected virtual void OnMouseEnter(EventArgs e)
        {
            EventHandler mouseEnter = this.MouseEnter;
            if (mouseEnter != null)
            {
                mouseEnter(this, e);
            }
        }

        protected virtual void OnMouseHover(EventArgs e)
        {
            EventHandler mouseHover = this.MouseHover;
            if (mouseHover != null)
            {
                mouseHover(this, e);
            }
        }

        protected virtual void OnMouseLeave(EventArgs e)
        {
            EventHandler mouseLeave = this.MouseLeave;
            if (mouseLeave != null)
            {
                mouseLeave(this, e);
            }
        }

        protected virtual void OnMouseMove(MouseEventArgs e)
        {
            MouseEventHandler mouseMove = this.MouseMove;
            if (mouseMove != null)
            {
                mouseMove(this, e);
            }
        }

        internal virtual void OnMouseUp(MouseEventArgs e)
        {
            bool isMouseDown = this.IsMouseDown;
            if (e.Button == MouseButtons.Left)
            {
                this.IsMouseDown = false;
            }
            if (this._SortingEnabled && isMouseDown)
            {
                if ((e.Button == MouseButtons.Middle) && (this._SortDirection != eSortDirection.None))
                {
                    this.SortDirection = eSortDirection.None;
                }
                else if (e.Button == MouseButtons.Left)
                {
                    this.SortDirection = ((this._SortDirection == eSortDirection.None) || (this._SortDirection == eSortDirection.Descending)) ? eSortDirection.Ascending : eSortDirection.Descending;
                }
            }
            MouseEventHandler mouseUp = this.MouseUp;
            if (mouseUp != null)
            {
                mouseUp(this, e);
            }
        }

        private void OnSizeChanged()
        {
            this.m_SizeChanged = true;
            this.OnHeaderSizeChanged(EventArgs.Empty);
        }

        protected virtual void OnSortComparerChanged(IComparer oldValue, IComparer newValue)
        {
        }

        protected virtual void OnSortComparerReverseChanged(IComparer oldValue, IComparer newValue)
        {
        }

        protected virtual void OnSortDirectionChanged(eSortDirection oldValue, eSortDirection newValue)
        {
            this.Invalidate();
            if (this._SortingEnabled)
            {
                if (this._Parent != null)
                {
                    this._Parent.SortDirectionUpdated(this);
                }
                if (newValue == eSortDirection.Ascending)
                {
                    this.Sort(false);
                }
                else if (newValue == eSortDirection.Descending)
                {
                    this.Sort(true);
                }
            }
        }

        protected virtual void OnSortingEnabledChanged(bool oldValue, bool newValue)
        {
        }

        protected virtual void OnTooltip(bool isShown)
        {
        }

        protected virtual void OnTooltipChanged()
        {
        }

        private void OnToolTipVisibleChanged(EventArgs eventArgs)
        {
            if (this.ToolTipVisibleChanged != null)
            {
                this.ToolTipVisibleChanged(this, eventArgs);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCellsBackColor()
        {
            this.CellsBackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImage()
        {
            TypeDescriptor.GetProperties(this)["Image"].SetValue(this, null);
        }

        internal void SetBounds(Rectangle bounds)
        {
            this.m_Bounds = bounds;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCellsBackColor() => 
            !this._CellsBackColor.IsEmpty;

        public virtual void ShowToolTip()
        {
            if (!base.DesignMode && this.Visible)
            {
                FastReport.DevComponents.AdvTree.AdvTree advTree = this.AdvTree;
                if (((advTree == null) || advTree.ShowToolTips) && this.ShowToolTips)
                {
                    this.OnTooltip(true);
                    if (this._Tooltip != "")
                    {
                        this._ToolTipWnd ??= new FastReport.DevComponents.DotNetBar.ToolTip();
                        this._ToolTipWnd.Style = StyleManager.GetEffectiveStyle();
                        this._ToolTipWnd.Text = this._Tooltip;
                        this._ToolTipWnd.ReferenceRectangle = this.ScreenRectangle;
                        this.OnToolTipVisibleChanged(new EventArgs());
                        this._ToolTipWnd.ShowToolTip();
                    }
                }
            }
        }

        public void Sort()
        {
            this.Sort(this._LastSortReverse);
            this._LastSortReverse = !this._LastSortReverse;
        }

        public void Sort(bool reverse)
        {
            if (this.SortCells != null)
            {
                this.SortCells(this, new SortEventArgs(reverse, this));
            }
        }

        private void WidthChanged(object sender, EventArgs e)
        {
            this.OnSizeChanged();
        }

        internal FastReport.DevComponents.AdvTree.ColumnHeaderCollection Parent
        {
            get => 
                this._Parent;
            set => 
                this._Parent = value;
        }

        [Description("Indicates whether cells content in this column is editable when cell editing is enabled on tree control."), DefaultValue(true), Category("Behavior")]
        public bool Editable
        {
            get => 
                this._Editable;
            set => 
                this._Editable = value;
        }

        [DefaultValue(0), Category("Behavior"), Description("Indicates maximum number of characters the user can type or paste when editing cells in this column.")]
        public int MaxInputLength
        {
            get => 
                this._MaxInputLength;
            set => 
                this._MaxInputLength = value;
        }

        [Description("Indicates the name used to identify column header."), Category("Design"), Browsable(false)]
        public string Name
        {
            get
            {
                if (this.Site != null)
                {
                    this.m_Name = this.Site.Name;
                }
                return this.m_Name;
            }
            set
            {
                if (this.Site != null)
                {
                    this.Site.Name = value;
                }
                if (value == null)
                {
                    this.m_Name = "";
                }
                else
                {
                    this.m_Name = value;
                }
            }
        }

        [Browsable(false)]
        public Rectangle Bounds =>
            this.m_Bounds;

        [Category("Layout"), Description("Gets or sets the width of the column."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public ColumnWidth Width =>
            this.m_Width;

        [Description("Indicates minimum column width in pixels that is enforced when user is resizing the columns using mouse"), Category("Layout"), DefaultValue(0)]
        public int MinimumWidth
        {
            get => 
                this._MinimumWidth;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this._MinimumWidth = value;
            }
        }

        [Category("Layout"), DefaultValue(false), Description("Indicates whether column is stretched to fill any empty space horizontally in tree when all columns consume less width than available. Only one column in tree may have this property set to true and only last column with this property set will be stretched. You should always set the Width for the column since Width will be used when columns consume more space in tree horizontally than available. Applies to top-level columns only.")]
        public bool StretchToFill
        {
            get => 
                this._StretchToFill;
            set
            {
                if (this._StretchToFill != value)
                {
                    this._StretchToFill = value;
                    this.OnSizeChanged();
                }
            }
        }

        [Description("Indicates the style class assigned to the column."), Browsable(true), DefaultValue(""), Category("Style")]
        public string StyleNormal
        {
            get => 
                this.m_StyleNormal;
            set
            {
                value ??= "";
                this.m_StyleNormal = value;
                this.OnSizeChanged();
            }
        }

        [Description("Indicates the style class assigned to the column when mouse is down."), Browsable(true), DefaultValue(""), Category("Style")]
        public string StyleMouseDown
        {
            get => 
                this.m_StyleMouseDown;
            set
            {
                value ??= "";
                this.m_StyleMouseDown = value;
                this.OnSizeChanged();
            }
        }

        [Browsable(true), DefaultValue(""), Category("Style"), Description("Indicates the style class assigned to the cell when mouse is over the column.")]
        public string StyleMouseOver
        {
            get => 
                this.m_StyleMouseOver;
            set
            {
                value ??= "";
                this.m_StyleMouseOver = value;
                this.OnSizeChanged();
            }
        }

        [Browsable(true), DefaultValue(""), Category("Data"), Description("Indicates the name of the column in the ColumnHeaderCollection.")]
        public string ColumnName
        {
            get => 
                this.m_ColumnName;
            set => 
                this.m_ColumnName = value;
        }

        [DefaultValue(""), Browsable(true), Category("Appearance"), Description("Indicates column caption."), Localizable(true)]
        public string Text
        {
            get => 
                this.m_Text;
            set => 
                this.m_Text = value;
        }

        [Description("Indicates whether column is visible."), DefaultValue(true), Category("Behavior"), Browsable(true)]
        public bool Visible
        {
            get => 
                this.m_Visible;
            set
            {
                if (this.m_Visible != value)
                {
                    this.m_Visible = value;
                    this.OnSizeChanged();
                }
            }
        }

        [Category("Images"), Description("Indicates column image"), Browsable(true), DevCoSerialize, DefaultValue((string) null)]
        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                this._Image = value;
                this.OnImageChanged();
            }
        }

        [DefaultValue(0), Category("Images"), DevCoSerialize, Description("Indicates image alignment.")]
        public eColumnImageAlignment ImageAlignment
        {
            get => 
                this._ImageAlignment;
            set
            {
                this._ImageAlignment = value;
                this.OnSizeChanged();
            }
        }

        [Description("Indicates data-field or property name that is used as source of data for this column when data-binding is used."), Category("Data"), DefaultValue("")]
        public string DataFieldName
        {
            get => 
                this._DataFieldName;
            set
            {
                value ??= "";
                if (this._DataFieldName != value)
                {
                    this._DataFieldName = value;
                    this.OnDataFieldNameChanged();
                }
            }
        }

        [Browsable(false), DefaultValue((string) null)]
        public object Tag
        {
            get => 
                this._Tag;
            set => 
                this._Tag = value;
        }

        [Description("Indicates color of cells background for this column."), Category("Columns")]
        public Color CellsBackColor
        {
            get => 
                this._CellsBackColor;
            set
            {
                if (this._CellsBackColor != value)
                {
                    this._CellsBackColor = value;
                    if ((this._Parent != null) && (this._Parent.Parent != null))
                    {
                        this._Parent.Parent.Invalidate();
                    }
                }
            }
        }

        [Category("Appearance"), DefaultValue(-1), Description("Indicates display index of the column. -1 indicates default value and is modified to actual display index when the column is added to a ColumnHeaderCollection.")]
        public int DisplayIndex
        {
            get => 
                this._DisplayIndex;
            set
            {
                if (value != this._DisplayIndex)
                {
                    int oldValue = this._DisplayIndex;
                    this._DisplayIndex = value;
                    this.OnDisplayIndexChanged(oldValue, value);
                }
            }
        }

        [Category("Behavior"), Description("Indicates whether user can sort by this column by clicking it."), DefaultValue(true)]
        public bool SortingEnabled
        {
            get => 
                this._SortingEnabled;
            set
            {
                if (value != this._SortingEnabled)
                {
                    bool oldValue = this._SortingEnabled;
                    this._SortingEnabled = value;
                    this.OnSortingEnabledChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(0), Category("Behavior"), Description("Indicates sort direction. Sort direction can be changed by clicking the column header if SortingEnabled=true.")]
        public eSortDirection SortDirection
        {
            get => 
                this._SortDirection;
            set
            {
                if (value != this._SortDirection)
                {
                    eSortDirection oldValue = this._SortDirection;
                    this._SortDirection = value;
                    this.OnSortDirectionChanged(oldValue, value);
                }
            }
        }

        [Description("Indicates the text that is displayed when mouse hovers over the cell."), DefaultValue(""), Localizable(true), Browsable(true), Category("Appearance")]
        public string Tooltip
        {
            get => 
                this._Tooltip;
            set
            {
                if (this._Tooltip != value)
                {
                    value ??= "";
                    this._Tooltip = value;
                    if (this.ToolTipVisible)
                    {
                        if (string.IsNullOrEmpty(this._Tooltip))
                        {
                            this.HideToolTip();
                        }
                        else
                        {
                            FastReport.DevComponents.DotNetBar.ToolTip tip = this._ToolTipWnd;
                            tip.Text = this._Tooltip;
                            tip.ShowToolTip();
                            tip.Invalidate();
                        }
                    }
                    this.OnTooltipChanged();
                }
            }
        }

        protected internal bool ToolTipVisible =>
            !ReferenceEquals(this._ToolTipWnd, null);

        private Rectangle ScreenRectangle
        {
            get
            {
                FastReport.DevComponents.AdvTree.AdvTree advTree = this.AdvTree;
                return ((advTree != null) ? new Rectangle(advTree.PointToScreen(this.Bounds.Location), this.Bounds.Size) : Rectangle.Empty);
            }
        }

        [Description("Indicates whether tooltips are shown when mouse is over the cell when Tooltip property is set."), Category("Behavior"), DefaultValue(true)]
        public bool ShowToolTips
        {
            get => 
                this._ShowToolTips;
            set => 
                this._ShowToolTips = value;
        }

        [Browsable(false)]
        public FastReport.DevComponents.AdvTree.AdvTree AdvTree =>
            (this._Parent?.ParentNode == null) ? this._Parent.Parent : this._Parent?.ParentNode.TreeControl;

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether column is automatically sized to content when user double-clicks the column resize marker.")]
        public bool DoubleClickAutoSize
        {
            get => 
                this._DoubleClickAutoSize;
            set => 
                this._DoubleClickAutoSize = value;
        }

        internal bool SizeChanged
        {
            get => 
                this.m_SizeChanged;
            set => 
                this.m_SizeChanged = value;
        }

        [Browsable(false)]
        public bool IsMouseDown
        {
            get => 
                this._IsMouseDown;
            internal set
            {
                if (this._IsMouseDown != value)
                {
                    this._IsMouseDown = value;
                    this.OnIsMouseDownChanged();
                }
            }
        }

        [Browsable(false)]
        public bool IsMouseOver
        {
            get => 
                this._IsMouseOver;
            internal set
            {
                this._IsMouseOver = value;
                this.Invalidate();
            }
        }

        [Category("Behavior"), DefaultValue(0), Description("Indicates editor type used to edit the cell.")]
        public eCellEditorType EditorType
        {
            get => 
                this._EditorType;
            set => 
                this._EditorType = value;
        }

        [DefaultValue((string) null), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IComparer SortComparer
        {
            get => 
                this._SortComparer;
            set
            {
                if (!ReferenceEquals(value, this._SortComparer))
                {
                    IComparer oldValue = this._SortComparer;
                    this._SortComparer = value;
                    this.OnSortComparerChanged(oldValue, value);
                }
            }
        }

        [Browsable(false), DefaultValue((string) null), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IComparer SortComparerReverse
        {
            get => 
                this._SortComparerReverse;
            set
            {
                if (!ReferenceEquals(value, this._SortComparerReverse))
                {
                    IComparer oldValue = this._SortComparerReverse;
                    this._SortComparerReverse = value;
                    this.OnSortComparerReverseChanged(oldValue, value);
                }
            }
        }
    }
}

