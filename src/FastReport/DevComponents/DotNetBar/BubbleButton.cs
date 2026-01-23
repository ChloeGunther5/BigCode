namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Threading;
    using System.Windows.Forms;

    [DesignTimeVisible(false), DefaultEvent("Click"), ToolboxItem(false)]
    public class BubbleButton : Component, IBlock
    {
        private string m_TooltipText = "";
        private int m_ImageIndex = -1;
        private int m_ImageIndexLarge = -1;
        private bool m_Enabled = true;
        private System.Drawing.Image m_ImageCached;
        private System.Drawing.Image m_ImageLargeCached;
        private System.Drawing.Image m_Image;
        private System.Drawing.Image m_ImageLarge;
        private Rectangle m_DisplayRectangle = Rectangle.Empty;
        private Rectangle m_MagnifiedDisplayRectangle = Rectangle.Empty;
        private bool m_MouseOver;
        private bool m_MouseDown;
        private BubbleButtonCollection m_ParentCollection;
        private string m_Name = "";
        private bool m_Visible = true;
        private object m_Tag;
        private bool m_Focus;
        private eShortcut m_Shortcut;
        private ClickEventHandler Click;
        private EventHandler MouseEnter;
        private EventHandler MouseLeave;
        private System.Windows.Forms.Cursor _OldCursor;
        private System.Windows.Forms.Cursor _Cursor;
        private FastReport.DevComponents.DotNetBar.Padding _Margin = new FastReport.DevComponents.DotNetBar.Padding(0);

        public event ClickEventHandler Click
        {
            add
            {
                ClickEventHandler click = this.Click;
                while (true)
                {
                    ClickEventHandler comparand = click;
                    ClickEventHandler handler3 = comparand + value;
                    click = Interlocked.CompareExchange<ClickEventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ClickEventHandler click = this.Click;
                while (true)
                {
                    ClickEventHandler comparand = click;
                    ClickEventHandler handler3 = comparand - value;
                    click = Interlocked.CompareExchange<ClickEventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
        }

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

        protected override void Dispose(bool disposing)
        {
            if (BarUtilities.DisposeItemImages && !base.DesignMode)
            {
                BarUtilities.DisposeImage(ref this.m_Image);
                BarUtilities.DisposeImage(ref this.m_ImageLarge);
                BarUtilities.DisposeImage(ref this.m_ImageCached);
                BarUtilities.DisposeImage(ref this.m_ImageLargeCached);
            }
            base.Dispose(disposing);
        }

        public BubbleBar GetBubbleBar() => 
            ((this.m_ParentCollection == null) || ((this.m_ParentCollection.Parent == null) || (this.m_ParentCollection.Parent.Parent == null))) ? null : this.m_ParentCollection.Parent.Parent;

        public void InvokeClick(eEventSource source, MouseButtons mouseButton)
        {
            this.OnClick(new ClickEventArgs(source, mouseButton));
        }

        private void OnAppearanceChanged()
        {
            BubbleBar bubbleBar = this.GetBubbleBar();
            if (bubbleBar != null)
            {
                bubbleBar.Refresh();
            }
        }

        protected virtual void OnClick(ClickEventArgs e)
        {
            if (this.Click != null)
            {
                this.Click(this, e);
            }
            BubbleBar bubbleBar = this.GetBubbleBar();
            if (bubbleBar != null)
            {
                bubbleBar.InvokeButtonClick(this, e);
            }
        }

        private void OnImageChanged()
        {
            BubbleBar bubbleBar = this.GetBubbleBar();
            if ((bubbleBar != null) && ((this.Site != null) && this.Site.DesignMode))
            {
                bubbleBar.Refresh();
            }
        }

        private void OnImageIndexChanged()
        {
            BubbleBar bubbleBar = this.GetBubbleBar();
            if (bubbleBar != null)
            {
                if ((this.m_ImageIndex >= 0) && ((this.m_ImageCached == null) && ((bubbleBar.Images != null) && (this.m_ImageIndex < bubbleBar.Images.Images.Count))))
                {
                    this.m_ImageCached = bubbleBar.Images.Images[this.m_ImageIndex];
                }
                if ((this.m_ImageIndexLarge >= 0) && ((this.m_ImageLargeCached == null) && ((bubbleBar.ImagesLarge != null) && (this.m_ImageIndexLarge < bubbleBar.ImagesLarge.Images.Count))))
                {
                    this.m_ImageLargeCached = bubbleBar.ImagesLarge.Images[this.m_ImageIndex];
                }
            }
        }

        protected virtual void OnMouseEnter()
        {
            EventHandler mouseEnter = this.MouseEnter;
            if (mouseEnter != null)
            {
                mouseEnter(this, new EventArgs());
            }
        }

        protected virtual void OnMouseLeave()
        {
            EventHandler mouseLeave = this.MouseLeave;
            if (mouseLeave != null)
            {
                mouseLeave(this, new EventArgs());
            }
        }

        private void OnVisibleChanged()
        {
            BubbleBar bubbleBar = this.GetBubbleBar();
            if (bubbleBar != null)
            {
                bubbleBar.OnButtonVisibleChanged(this);
            }
        }

        internal void SetDisplayRectangle(Rectangle r)
        {
            this.m_DisplayRectangle = r;
        }

        internal void SetMagnifiedDisplayRectangle(Rectangle r)
        {
            this.m_MagnifiedDisplayRectangle = r;
        }

        internal void SetMouseDown(bool value)
        {
            this.m_MouseDown = value;
        }

        internal void SetMouseOver(bool value)
        {
            bool flag = this.m_MouseOver != value;
            this.m_MouseOver = value;
            this.UpdateCursor();
            if (flag)
            {
                if (value)
                {
                    this.OnMouseEnter();
                }
                else
                {
                    this.OnMouseLeave();
                }
            }
        }

        internal void SetParentCollection(BubbleButtonCollection value)
        {
            this.m_ParentCollection = value;
        }

        private void UpdateCursor()
        {
            BubbleBar bubbleBar = this.GetBubbleBar();
            if ((bubbleBar != null) && (this._Cursor != null))
            {
                if (this.m_MouseOver)
                {
                    if (this._OldCursor == null)
                    {
                        this._OldCursor = System.Windows.Forms.Cursor.Current;
                    }
                    bubbleBar.Cursor = this._Cursor;
                }
                else if (this._OldCursor != null)
                {
                    bubbleBar.Cursor = this._OldCursor;
                    this._OldCursor = null;
                }
            }
        }

        [Browsable(true), DefaultValue(0), Description("Indicates shortcut key to expand/collapse splitter."), Category("Expand")]
        public eShortcut Shortcut
        {
            get => 
                this.m_Shortcut;
            set
            {
                this.m_Shortcut = value;
                if ((this.m_Shortcut != eShortcut.None) && (this.GetBubbleBar() != null))
                {
                    this.GetBubbleBar().RefreshHasShortcut();
                }
            }
        }

        [Description("Indicates tooltip for the button."), Localizable(true), DefaultValue(""), Category("Appearance")]
        public string TooltipText
        {
            get => 
                this.m_TooltipText;
            set => 
                this.m_TooltipText = value;
        }

        [DefaultValue(-1), Browsable(true), Category("Images"), Description("Indicates default image used on the button."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter))]
        public int ImageIndex
        {
            get => 
                this.m_ImageIndex;
            set
            {
                this.m_ImageIndex = value;
                this.m_ImageCached = null;
                this.OnImageIndexChanged();
                this.OnAppearanceChanged();
            }
        }

        internal System.Drawing.Image ImageCached =>
            this.m_ImageCached;

        internal System.Drawing.Image ImageLargeCached =>
            this.m_ImageLargeCached;

        [DefaultValue((string) null), Description("The image that will be displayed on the face of the button."), Browsable(true), Category("Images")]
        public System.Drawing.Image Image
        {
            get => 
                this.m_Image;
            set
            {
                this.m_Image = value;
                this.OnImageChanged();
            }
        }

        [Description("Indicates enlarged image that will be displayed on the face of the button."), DefaultValue((string) null), Category("Images"), Browsable(true)]
        public System.Drawing.Image ImageLarge
        {
            get => 
                this.m_ImageLarge;
            set
            {
                this.m_ImageLarge = value;
                this.OnImageChanged();
            }
        }

        [Category("Images"), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), Description("Indicates image index of the enlarged image for the button."), DefaultValue(-1), Browsable(true)]
        public int ImageIndexLarge
        {
            get => 
                this.m_ImageIndexLarge;
            set
            {
                this.m_ImageIndexLarge = value;
                this.m_ImageLargeCached = null;
                this.OnImageIndexChanged();
                this.OnAppearanceChanged();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.ImageList ImageList
        {
            get
            {
                BubbleBar bubbleBar = this.GetBubbleBar();
                return bubbleBar?.Images;
            }
        }

        [Description("Indicates whether button is enabled."), Category("Behavior"), Browsable(true), DefaultValue(true)]
        public bool Enabled
        {
            get => 
                this.m_Enabled;
            set
            {
                if (this.m_Enabled != value)
                {
                    this.m_Enabled = value;
                    this.OnAppearanceChanged();
                }
            }
        }

        [Browsable(false)]
        public Rectangle DisplayRectangle =>
            this.m_DisplayRectangle;

        [Browsable(false)]
        public Rectangle MagnifiedDisplayRectangle =>
            this.m_MagnifiedDisplayRectangle;

        [Browsable(false)]
        public bool MouseOver =>
            this.m_MouseOver;

        [Browsable(false)]
        public bool MouseDown =>
            this.m_MouseDown;

        [Browsable(false), Description("Indicates the name used to identify button."), Category("Design")]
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

        [Browsable(true), Description("Determines whether the button is visible or hidden."), DefaultValue(true), Category("Behavior")]
        public virtual bool Visible
        {
            get => 
                this.m_Visible;
            set
            {
                if (this.m_Visible != value)
                {
                    this.m_Visible = value;
                    this.OnVisibleChanged();
                }
            }
        }

        [Category("Data"), Description("Indicates text that contains data about the cell."), DefaultValue((string) null), Browsable(false)]
        public object Tag
        {
            get => 
                this.m_Tag;
            set => 
                this.m_Tag = value;
        }

        [Browsable(true), Category("Data"), DefaultValue(""), Description("Indicates text that contains data about the cell.")]
        public string TagString
        {
            get => 
                (this.m_Tag != null) ? this.m_Tag.ToString() : "";
            set => 
                this.m_Tag = value;
        }

        [Browsable(false)]
        public BubbleBarTab Parent =>
            this.m_ParentCollection?.Parent;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool Focus
        {
            get => 
                this.m_Focus;
            set => 
                this.m_Focus = value;
        }

        [Category("Appearance"), Description("Indciates mouse cursor that is displayed when mouse is over the button."), DefaultValue((string) null)]
        public System.Windows.Forms.Cursor Cursor
        {
            get => 
                this._Cursor;
            set => 
                this._Cursor = value;
        }

        Rectangle IBlock.Bounds
        {
            get => 
                this.m_DisplayRectangle;
            set => 
                this.m_DisplayRectangle = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        FastReport.DevComponents.DotNetBar.Padding IBlock.Margin
        {
            get => 
                this._Margin;
            set => 
                this._Margin = value;
        }
    }
}

