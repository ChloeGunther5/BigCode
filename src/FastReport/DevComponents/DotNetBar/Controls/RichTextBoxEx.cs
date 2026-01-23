namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.IO;
    using System.Threading;
    using System.Windows.Forms;

    [Description("Provides rich-text, RTF text editing."), ToolboxBitmap(typeof(RichTextBoxEx), "Controls.RichTextBoxEx.ico"), ToolboxItem(true), Docking(DockingBehavior.Ask), DefaultProperty("Text"), Designer("FastReport.DevComponents.DotNetBar.Design.RichTextBoxExDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("TextChanged"), DefaultBindingProperty("Text")]
    public class RichTextBoxEx : ScrollbarControl
    {
        private System.Windows.Forms.RichTextBox _RichTextBox;
        private EventHandler AcceptsTabChanged;
        private EventHandler HideSelectionChanged;
        private EventHandler ModifiedChanged;
        private EventHandler MultilineChanged;
        private EventHandler ReadOnlyChanged;
        private LinkClickedEventHandler LinkClicked;
        private EventHandler Protected;
        private EventHandler SelectionChanged;
        private EventHandler HScroll;
        private EventHandler VScroll;
        private Color _BackColorRichTextBox = SystemColors.Window;
        private System.Windows.Forms.BorderStyle _BorderStyle;

        [Description("Occurs when the value of the AcceptsTab property changes.")]
        public event EventHandler AcceptsTabChanged
        {
            add
            {
                EventHandler acceptsTabChanged = this.AcceptsTabChanged;
                while (true)
                {
                    EventHandler comparand = acceptsTabChanged;
                    EventHandler handler3 = comparand + value;
                    acceptsTabChanged = Interlocked.CompareExchange<EventHandler>(ref this.AcceptsTabChanged, handler3, comparand);
                    if (ReferenceEquals(acceptsTabChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler acceptsTabChanged = this.AcceptsTabChanged;
                while (true)
                {
                    EventHandler comparand = acceptsTabChanged;
                    EventHandler handler3 = comparand - value;
                    acceptsTabChanged = Interlocked.CompareExchange<EventHandler>(ref this.AcceptsTabChanged, handler3, comparand);
                    if (ReferenceEquals(acceptsTabChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the value of the HideSelection property changes.")]
        public event EventHandler HideSelectionChanged
        {
            add
            {
                EventHandler hideSelectionChanged = this.HideSelectionChanged;
                while (true)
                {
                    EventHandler comparand = hideSelectionChanged;
                    EventHandler handler3 = comparand + value;
                    hideSelectionChanged = Interlocked.CompareExchange<EventHandler>(ref this.HideSelectionChanged, handler3, comparand);
                    if (ReferenceEquals(hideSelectionChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler hideSelectionChanged = this.HideSelectionChanged;
                while (true)
                {
                    EventHandler comparand = hideSelectionChanged;
                    EventHandler handler3 = comparand - value;
                    hideSelectionChanged = Interlocked.CompareExchange<EventHandler>(ref this.HideSelectionChanged, handler3, comparand);
                    if (ReferenceEquals(hideSelectionChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the horizontal scroll bar is clicked."), Category("Behavior")]
        public event EventHandler HScroll
        {
            add
            {
                EventHandler hScroll = this.HScroll;
                while (true)
                {
                    EventHandler comparand = hScroll;
                    EventHandler handler3 = comparand + value;
                    hScroll = Interlocked.CompareExchange<EventHandler>(ref this.HScroll, handler3, comparand);
                    if (ReferenceEquals(hScroll, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler hScroll = this.HScroll;
                while (true)
                {
                    EventHandler comparand = hScroll;
                    EventHandler handler3 = comparand - value;
                    hScroll = Interlocked.CompareExchange<EventHandler>(ref this.HScroll, handler3, comparand);
                    if (ReferenceEquals(hScroll, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Category("Behavior"), Description("Occurs when a hyperlink in the text is clicked.")]
        public event LinkClickedEventHandler LinkClicked
        {
            add
            {
                LinkClickedEventHandler linkClicked = this.LinkClicked;
                while (true)
                {
                    LinkClickedEventHandler comparand = linkClicked;
                    LinkClickedEventHandler handler3 = comparand + value;
                    linkClicked = Interlocked.CompareExchange<LinkClickedEventHandler>(ref this.LinkClicked, handler3, comparand);
                    if (ReferenceEquals(linkClicked, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                LinkClickedEventHandler linkClicked = this.LinkClicked;
                while (true)
                {
                    LinkClickedEventHandler comparand = linkClicked;
                    LinkClickedEventHandler handler3 = comparand - value;
                    linkClicked = Interlocked.CompareExchange<LinkClickedEventHandler>(ref this.LinkClicked, handler3, comparand);
                    if (ReferenceEquals(linkClicked, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the value of the Modified property changes.")]
        public event EventHandler ModifiedChanged
        {
            add
            {
                EventHandler modifiedChanged = this.ModifiedChanged;
                while (true)
                {
                    EventHandler comparand = modifiedChanged;
                    EventHandler handler3 = comparand + value;
                    modifiedChanged = Interlocked.CompareExchange<EventHandler>(ref this.ModifiedChanged, handler3, comparand);
                    if (ReferenceEquals(modifiedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler modifiedChanged = this.ModifiedChanged;
                while (true)
                {
                    EventHandler comparand = modifiedChanged;
                    EventHandler handler3 = comparand - value;
                    modifiedChanged = Interlocked.CompareExchange<EventHandler>(ref this.ModifiedChanged, handler3, comparand);
                    if (ReferenceEquals(modifiedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the value of the Multiline property changes.")]
        public event EventHandler MultilineChanged
        {
            add
            {
                EventHandler multilineChanged = this.MultilineChanged;
                while (true)
                {
                    EventHandler comparand = multilineChanged;
                    EventHandler handler3 = comparand + value;
                    multilineChanged = Interlocked.CompareExchange<EventHandler>(ref this.MultilineChanged, handler3, comparand);
                    if (ReferenceEquals(multilineChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler multilineChanged = this.MultilineChanged;
                while (true)
                {
                    EventHandler comparand = multilineChanged;
                    EventHandler handler3 = comparand - value;
                    multilineChanged = Interlocked.CompareExchange<EventHandler>(ref this.MultilineChanged, handler3, comparand);
                    if (ReferenceEquals(multilineChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the user takes an action that would change a protected range of text."), Category("Behavior")]
        public event EventHandler Protected
        {
            add
            {
                EventHandler @protected = this.Protected;
                while (true)
                {
                    EventHandler comparand = @protected;
                    EventHandler handler3 = comparand + value;
                    @protected = Interlocked.CompareExchange<EventHandler>(ref this.Protected, handler3, comparand);
                    if (ReferenceEquals(@protected, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler @protected = this.Protected;
                while (true)
                {
                    EventHandler comparand = @protected;
                    EventHandler handler3 = comparand - value;
                    @protected = Interlocked.CompareExchange<EventHandler>(ref this.Protected, handler3, comparand);
                    if (ReferenceEquals(@protected, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the value of the ReadOnly property changes.")]
        public event EventHandler ReadOnlyChanged
        {
            add
            {
                EventHandler readOnlyChanged = this.ReadOnlyChanged;
                while (true)
                {
                    EventHandler comparand = readOnlyChanged;
                    EventHandler handler3 = comparand + value;
                    readOnlyChanged = Interlocked.CompareExchange<EventHandler>(ref this.ReadOnlyChanged, handler3, comparand);
                    if (ReferenceEquals(readOnlyChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler readOnlyChanged = this.ReadOnlyChanged;
                while (true)
                {
                    EventHandler comparand = readOnlyChanged;
                    EventHandler handler3 = comparand - value;
                    readOnlyChanged = Interlocked.CompareExchange<EventHandler>(ref this.ReadOnlyChanged, handler3, comparand);
                    if (ReferenceEquals(readOnlyChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the current selection has changed."), Category("Behavior")]
        public event EventHandler SelectionChanged
        {
            add
            {
                EventHandler selectionChanged = this.SelectionChanged;
                while (true)
                {
                    EventHandler comparand = selectionChanged;
                    EventHandler handler3 = comparand + value;
                    selectionChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectionChanged, handler3, comparand);
                    if (ReferenceEquals(selectionChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler selectionChanged = this.SelectionChanged;
                while (true)
                {
                    EventHandler comparand = selectionChanged;
                    EventHandler handler3 = comparand - value;
                    selectionChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectionChanged, handler3, comparand);
                    if (ReferenceEquals(selectionChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Category("Behavior"), Description("Occurs when the vertical scroll bar is clicked.")]
        public event EventHandler VScroll
        {
            add
            {
                EventHandler vScroll = this.VScroll;
                while (true)
                {
                    EventHandler comparand = vScroll;
                    EventHandler handler3 = comparand + value;
                    vScroll = Interlocked.CompareExchange<EventHandler>(ref this.VScroll, handler3, comparand);
                    if (ReferenceEquals(vScroll, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler vScroll = this.VScroll;
                while (true)
                {
                    EventHandler comparand = vScroll;
                    EventHandler handler3 = comparand - value;
                    vScroll = Interlocked.CompareExchange<EventHandler>(ref this.VScroll, handler3, comparand);
                    if (ReferenceEquals(vScroll, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public RichTextBoxEx()
        {
            RichTextBoxScrollEx ex = new RichTextBoxScrollEx();
            base.SetStyle(ControlStyles.Selectable, false);
            ex.AcceptsTabChanged += new EventHandler(this.OnRichTextBoxAcceptsTabChanged);
            ex.TextChanged += new EventHandler(this.OnRichTextBoxTextChanged);
            ex.HideSelectionChanged += new EventHandler(this.OnRichTextBoxHideSelectionChanged);
            ex.ModifiedChanged += new EventHandler(this.OnRichTextBoxModifiedChanged);
            ex.MultilineChanged += new EventHandler(this.OnRichTextBoxMultilineChanged);
            ex.ReadOnlyChanged += new EventHandler(this.OnRichTextBoxReadOnlyChanged);
            ex.GotFocus += new EventHandler(this.OnRichTextBoxGotFocus);
            ex.LostFocus += new EventHandler(this.OnRichTextBoxLostFocus);
            ex.KeyDown += new KeyEventHandler(this.OnRichTextBoxKeyDown);
            ex.KeyUp += new KeyEventHandler(this.OnRichTextBoxKeyUp);
            ex.KeyPress += new KeyPressEventHandler(this.OnRichTextBoxKeyPress);
            ex.PreviewKeyDown += new PreviewKeyDownEventHandler(this.OnRichTextBoxPreviewKeyDown);
            ex.LinkClicked += new LinkClickedEventHandler(this.OnRichTextBoxLinkClicked);
            ex.Protected += new EventHandler(this.OnRichTextBoxProtected);
            ex.SelectionChanged += new EventHandler(this.OnRichTextBoxSelectionChanged);
            ex.HScroll += new EventHandler(this.OnRichTextBoxHScroll);
            ex.VScroll += new EventHandler(this.OnRichTextBoxVScroll);
            ex.Validating += new CancelEventHandler(this.OnRichTextBoxValidating);
            ex.Validated += new EventHandler(this.OnRichTextBoxValidated);
            this.RichTextBox = ex;
            ex.BorderStyle = System.Windows.Forms.BorderStyle.None;
            base.ScrollOverrideControl = ex;
        }

        public void AppendText(string text)
        {
            this._RichTextBox.AppendText(text);
            this.UpdateScrollBarsDelayed();
        }

        public bool CanPaste(DataFormats.Format clipFormat) => 
            this._RichTextBox.CanPaste(clipFormat);

        public void Clear()
        {
            this._RichTextBox.Clear();
            this.UpdateScrollBarsDelayed();
        }

        public void ClearUndo()
        {
            this._RichTextBox.ClearUndo();
            this.UpdateScrollBarsDelayed();
        }

        public void Copy()
        {
            this._RichTextBox.Copy();
        }

        public void Cut()
        {
            this._RichTextBox.Cut();
            this.UpdateScrollBarsDelayed();
        }

        public void DeselectAll()
        {
            this._RichTextBox.DeselectAll();
        }

        public int Find(string str) => 
            this._RichTextBox.Find(str);

        public int Find(char[] characterSet) => 
            this._RichTextBox.Find(characterSet);

        public int Find(char[] characterSet, int start) => 
            this._RichTextBox.Find(characterSet, start);

        public int Find(string str, RichTextBoxFinds options) => 
            this._RichTextBox.Find(str, options);

        public int Find(char[] characterSet, int start, int end) => 
            this._RichTextBox.Find(characterSet, start, end);

        public int Find(string str, int start, RichTextBoxFinds options) => 
            this._RichTextBox.Find(str, start, options);

        public int Find(string str, int start, int end, RichTextBoxFinds options) => 
            this._RichTextBox.Find(str, start, end, options);

        public bool Focus() => 
            (this.RichTextBox != null) && this.RichTextBox.Focus();

        public int GetCharFromPosition(Point pt) => 
            this._RichTextBox.GetCharFromPosition(pt);

        public int GetCharIndexFromPosition(Point pt) => 
            this._RichTextBox.GetCharIndexFromPosition(pt);

        public int GetFirstCharIndexFromLine(int lineNumber) => 
            this._RichTextBox.GetFirstCharIndexFromLine(lineNumber);

        public int GetFirstCharIndexOfCurrentLine() => 
            this._RichTextBox.GetFirstCharIndexOfCurrentLine();

        public int GetLineFromCharIndex(int index) => 
            this._RichTextBox.GetLineFromCharIndex(index);

        public Point GetPositionFromCharIndex(int index) => 
            this._RichTextBox.GetPositionFromCharIndex(index);

        public void LoadFile(string path)
        {
            this._RichTextBox.LoadFile(path);
            this.UpdateScrollBarsDelayed();
        }

        public void LoadFile(Stream data, RichTextBoxStreamType fileType)
        {
            this._RichTextBox.LoadFile(data, fileType);
            this.UpdateScrollBarsDelayed();
        }

        public void LoadFile(string path, RichTextBoxStreamType fileType)
        {
            this._RichTextBox.LoadFile(path, fileType);
            this.UpdateScrollBarsDelayed();
        }

        protected virtual void OnAcceptsTabChanged(EventArgs e)
        {
            EventHandler acceptsTabChanged = this.AcceptsTabChanged;
            if (acceptsTabChanged != null)
            {
                acceptsTabChanged(this, e);
            }
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            this._RichTextBox.ForeColor = this.ForeColor;
            base.OnForeColorChanged(e);
        }

        protected virtual void OnHideSelectionChanged(EventArgs e)
        {
            EventHandler hideSelectionChanged = this.HideSelectionChanged;
            if (hideSelectionChanged != null)
            {
                hideSelectionChanged(this, e);
            }
        }

        protected virtual void OnHScroll(EventArgs e)
        {
            EventHandler hScroll = this.HScroll;
            if (hScroll != null)
            {
                hScroll(this, e);
            }
        }

        protected virtual void OnLinkClicked(LinkClickedEventArgs e)
        {
            LinkClickedEventHandler linkClicked = this.LinkClicked;
            if (linkClicked != null)
            {
                linkClicked(this, e);
            }
        }

        protected virtual void OnModifiedChanged(EventArgs e)
        {
            EventHandler modifiedChanged = this.ModifiedChanged;
            if (modifiedChanged != null)
            {
                modifiedChanged(this, e);
            }
        }

        protected virtual void OnMultilineChanged(EventArgs e)
        {
            EventHandler multilineChanged = this.MultilineChanged;
            if (multilineChanged != null)
            {
                multilineChanged(this, e);
            }
        }

        protected virtual void OnProtected(EventArgs e)
        {
            EventHandler @protected = this.Protected;
            if (@protected != null)
            {
                @protected(this, e);
            }
        }

        protected virtual void OnReadOnlyChanged(EventArgs e)
        {
            EventHandler readOnlyChanged = this.ReadOnlyChanged;
            if (readOnlyChanged != null)
            {
                readOnlyChanged(this, e);
            }
        }

        private void OnRichTextBoxAcceptsTabChanged(object sender, EventArgs e)
        {
            this.OnAcceptsTabChanged(e);
        }

        private void OnRichTextBoxGotFocus(object sender, EventArgs e)
        {
            this.OnGotFocus(e);
        }

        private void OnRichTextBoxHideSelectionChanged(object sender, EventArgs e)
        {
            this.OnHideSelectionChanged(e);
        }

        private void OnRichTextBoxHScroll(object sender, EventArgs e)
        {
            this.OnHScroll(e);
        }

        private void OnRichTextBoxKeyDown(object sender, KeyEventArgs e)
        {
            this.OnKeyDown(e);
        }

        private void OnRichTextBoxKeyPress(object sender, KeyPressEventArgs e)
        {
            this.OnKeyPress(e);
        }

        private void OnRichTextBoxKeyUp(object sender, KeyEventArgs e)
        {
            this.OnKeyUp(e);
        }

        private void OnRichTextBoxLinkClicked(object sender, LinkClickedEventArgs e)
        {
            this.OnLinkClicked(e);
        }

        private void OnRichTextBoxLostFocus(object sender, EventArgs e)
        {
            this.OnLostFocus(e);
        }

        private void OnRichTextBoxModifiedChanged(object sender, EventArgs e)
        {
            this.OnModifiedChanged(e);
        }

        private void OnRichTextBoxMultilineChanged(object sender, EventArgs e)
        {
            this.OnMultilineChanged(e);
        }

        private void OnRichTextBoxPreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            this.OnPreviewKeyDown(e);
        }

        private void OnRichTextBoxProtected(object sender, EventArgs e)
        {
            this.OnProtected(e);
        }

        private void OnRichTextBoxReadOnlyChanged(object sender, EventArgs e)
        {
            this.OnReadOnlyChanged(e);
        }

        private void OnRichTextBoxSelectionChanged(object sender, EventArgs e)
        {
            this.OnSelectionChanged(e);
        }

        private void OnRichTextBoxTextChanged(object sender, EventArgs e)
        {
            this.OnTextChanged(e);
        }

        private void OnRichTextBoxValidated(object sender, EventArgs e)
        {
            this.OnValidated(e);
        }

        private void OnRichTextBoxValidating(object sender, CancelEventArgs e)
        {
            this.OnValidating(e);
        }

        private void OnRichTextBoxVScroll(object sender, EventArgs e)
        {
            this.OnVScroll(e);
        }

        protected virtual void OnSelectionChanged(EventArgs e)
        {
            EventHandler selectionChanged = this.SelectionChanged;
            if (selectionChanged != null)
            {
                selectionChanged(this, e);
            }
        }

        protected virtual void OnVScroll(EventArgs e)
        {
            EventHandler vScroll = this.VScroll;
            if (vScroll != null)
            {
                vScroll(this, e);
            }
        }

        public void Paste()
        {
            this._RichTextBox.Paste();
            this.UpdateScrollBarsDelayed();
        }

        public void Paste(DataFormats.Format clipFormat)
        {
            this._RichTextBox.Paste(clipFormat);
            this.UpdateScrollBarsDelayed();
        }

        public void Redo()
        {
            this._RichTextBox.Redo();
            this.UpdateScrollBarsDelayed();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColorRichTextBox()
        {
            this.BackColorRichTextBox = SystemColors.Window;
        }

        public void SaveFile(string path)
        {
            this._RichTextBox.SaveFile(path);
        }

        public void SaveFile(Stream data, RichTextBoxStreamType fileType)
        {
            this._RichTextBox.SaveFile(data, fileType);
        }

        public void SaveFile(string path, RichTextBoxStreamType fileType)
        {
            this._RichTextBox.SaveFile(path, fileType);
        }

        public void ScrollToCaret()
        {
            this._RichTextBox.ScrollToCaret();
        }

        public void Select()
        {
            this._RichTextBox.Select();
        }

        public void Select(int start, int length)
        {
            this._RichTextBox.Select(start, length);
        }

        public void SelectAll()
        {
            this._RichTextBox.SelectAll();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColorRichTextBox() => 
            !this._BackColorRichTextBox.Equals(SystemColors.Window);

        public void Undo()
        {
            this._RichTextBox.Undo();
            this.UpdateScrollBarsDelayed();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.RichTextBox RichTextBox
        {
            get => 
                this._RichTextBox;
            internal set => 
                this._RichTextBox = value;
        }

        [DefaultValue(true), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting."), Browsable(false)]
        public override bool AntiAlias
        {
            get => 
                base.AntiAlias;
            set => 
                base.AntiAlias = value;
        }

        [Category("Columns"), Description("Indicates back color of RichTextBox.")]
        public Color BackColorRichTextBox
        {
            get => 
                this._BackColorRichTextBox;
            set
            {
                this._BackColorRichTextBox = value;
                this._RichTextBox.BackColor = value;
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.BorderStyle BorderStyle
        {
            get => 
                this._BorderStyle;
            set => 
                this._BorderStyle = value;
        }

        [Description("Indicates whether tab characters are accepted as input."), DefaultValue(false), Category("Behavior")]
        public bool AcceptsTab
        {
            get => 
                this._RichTextBox.AcceptsTab;
            set => 
                this._RichTextBox.AcceptsTab = value;
        }

        [Browsable(false)]
        public override bool AllowDrop
        {
            get => 
                base.AllowDrop;
            set => 
                base.AllowDrop = value;
        }

        [Category("Behavior"), DefaultValue(false), Description("Indicates whether automatic word selection is enabled.")]
        public bool AutoWordSelection
        {
            get => 
                this._RichTextBox.AutoWordSelection;
            set => 
                this._RichTextBox.AutoWordSelection = value;
        }

        [Bindable(false), Browsable(false)]
        public override Color BackColor
        {
            get => 
                base.BackColor;
            set => 
                base.BackColor = value;
        }

        [DefaultValue(0), Category("Behavior"), Description("Indicates the indent for bullets in the control."), Localizable(true)]
        public int BulletIndent
        {
            get => 
                this._RichTextBox.BulletIndent;
            set => 
                this._RichTextBox.BulletIndent = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CanRedo =>
            this._RichTextBox.CanRedo;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CanUndo =>
            this._RichTextBox.CanUndo;

        public override System.Windows.Forms.ContextMenuStrip ContextMenuStrip
        {
            get => 
                base.ContextMenuStrip;
            set
            {
                base.ContextMenuStrip = value;
                this._RichTextBox.ContextMenuStrip = value;
            }
        }

        protected override Size DefaultSize =>
            new Size(100, 100);

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether URLs are automatically formatted as links.")]
        public bool DetectUrls
        {
            get => 
                this._RichTextBox.DetectUrls;
            set => 
                this._RichTextBox.DetectUrls = value;
        }

        [Category("Behavior"), DefaultValue(false), Description("Indicates whether drag/drop of text, pictures and other data is enabled.")]
        public bool EnableAutoDragDrop
        {
            get => 
                this._RichTextBox.EnableAutoDragDrop;
            set => 
                this._RichTextBox.EnableAutoDragDrop = value;
        }

        [Browsable(false)]
        public override bool Focused =>
            this._RichTextBox.Focused;

        [Description("Indicates whether selection should be hidden when the edit control loses focus."), Category("Behavior"), DefaultValue(true)]
        public bool HideSelection
        {
            get => 
                this._RichTextBox.HideSelection;
            set => 
                this._RichTextBox.HideSelection = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public RichTextBoxLanguageOptions LanguageOption
        {
            get => 
                this._RichTextBox.LanguageOption;
            set => 
                this._RichTextBox.LanguageOption = value;
        }

        [Description("Indicates lines of text in a multi-line edit, as an array of String values."), Editor("System.Windows.Forms.Design.StringArrayEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), MergableProperty(false), Localizable(true), Category("Appearance")]
        public string[] Lines
        {
            get => 
                this._RichTextBox.Lines;
            set => 
                this._RichTextBox.Lines = value;
        }

        [Description("Indicates maximum number of characters that can be entered into the edit control."), Localizable(true), Category("Behavior"), DefaultValue(0x7fffffff)]
        public int MaxLength
        {
            get => 
                this._RichTextBox.MaxLength;
            set => 
                this._RichTextBox.MaxLength = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Modified =>
            this._RichTextBox.Modified;

        [RefreshProperties(RefreshProperties.All), Localizable(true), Description("Indicates whether the text in the control can span more than one line."), DefaultValue(true), Category("Behavior")]
        public bool Multiline
        {
            get => 
                this._RichTextBox.Multiline;
            set => 
                this._RichTextBox.Multiline = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Localizable(false), Browsable(false)]
        public System.Windows.Forms.Padding Padding
        {
            get => 
                base.Padding;
            set => 
                base.Padding = value;
        }

        [DefaultValue(false), RefreshProperties(RefreshProperties.Repaint), Category("Behavior"), Description("Indicates whether the text in the edit control can be changed or not.")]
        public bool ReadOnly
        {
            get => 
                this._RichTextBox.ReadOnly;
            set => 
                this._RichTextBox.ReadOnly = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string RedoActionName =>
            this._RichTextBox.RedoActionName;

        [DefaultValue(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool RichTextShortcutsEnabled
        {
            get => 
                this._RichTextBox.RichTextShortcutsEnabled;
            set => 
                this._RichTextBox.RichTextShortcutsEnabled = value;
        }

        [DefaultValue(0), Description("Indicates the right margin dimensions."), Localizable(true), Category("Behavior")]
        public int RightMargin
        {
            get => 
                this._RichTextBox.RightMargin;
            set => 
                this._RichTextBox.RightMargin = value;
        }

        [DefaultValue(""), Bindable(true), RefreshProperties(RefreshProperties.All), SettingsBindable(true), Category("Appearance"), Description("Gets or sets the text of the RichTextBox control, including all rich text format (RTF) codes.")]
        public string Rtf
        {
            get => 
                this._RichTextBox.Rtf;
            set
            {
                this._RichTextBox.Rtf = value;
                this.UpdateScrollBarsDelayed();
            }
        }

        [Localizable(true), DefaultValue(typeof(RichTextBoxScrollBars), "Both"), Description("Indicates, for multi-line edit control, which scroll bars will be shown."), Category("Appearance")]
        public RichTextBoxScrollBars ScrollBars
        {
            get => 
                this._RichTextBox.ScrollBars;
            set => 
                this._RichTextBox.ScrollBars = value;
        }

        [DefaultValue(""), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedRtf
        {
            get => 
                this._RichTextBox.SelectedRtf;
            set => 
                this._RichTextBox.SelectedRtf = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string SelectedText
        {
            get => 
                this._RichTextBox.SelectedText;
            set => 
                this._RichTextBox.SelectedText = value;
        }

        [DefaultValue(typeof(HorizontalAlignment), "Left"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public HorizontalAlignment SelectionAlignment
        {
            get => 
                this._RichTextBox.SelectionAlignment;
            set => 
                this._RichTextBox.SelectionAlignment = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SelectionBackColor
        {
            get => 
                this._RichTextBox.SelectionBackColor;
            set => 
                this._RichTextBox.SelectionBackColor = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool SelectionBullet
        {
            get => 
                this._RichTextBox.SelectionBullet;
            set => 
                this._RichTextBox.SelectionBullet = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int SelectionCharOffset
        {
            get => 
                this._RichTextBox.SelectionCharOffset;
            set => 
                this._RichTextBox.SelectionCharOffset = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SelectionColor
        {
            get => 
                this._RichTextBox.SelectionColor;
            set => 
                this._RichTextBox.SelectionColor = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Font SelectionFont
        {
            get => 
                this._RichTextBox.SelectionFont;
            set => 
                this._RichTextBox.SelectionFont = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionHangingIndent
        {
            get => 
                this._RichTextBox.SelectionHangingIndent;
            set => 
                this._RichTextBox.SelectionHangingIndent = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionIndent
        {
            get => 
                this._RichTextBox.SelectionIndent;
            set => 
                this._RichTextBox.SelectionIndent = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionLength
        {
            get => 
                this._RichTextBox.SelectionLength;
            set => 
                this._RichTextBox.SelectionLength = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int SelectionProtected
        {
            get => 
                this._RichTextBox.SelectionLength;
            set => 
                this._RichTextBox.SelectionLength = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionRightIndent
        {
            get => 
                this._RichTextBox.SelectionRightIndent;
            set => 
                this._RichTextBox.SelectionRightIndent = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionStart
        {
            get => 
                this._RichTextBox.SelectionStart;
            set => 
                this._RichTextBox.SelectionStart = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int[] SelectionTabs
        {
            get => 
                this._RichTextBox.SelectionTabs;
            set => 
                this._RichTextBox.SelectionTabs = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public RichTextBoxSelectionTypes SelectionType =>
            this._RichTextBox.SelectionType;

        [Description("Indicates whether shortcuts defined for the control are enabled."), DefaultValue(true), Category("Behavior")]
        public bool ShortcutsEnabled
        {
            get => 
                this._RichTextBox.ShortcutsEnabled;
            set => 
                this._RichTextBox.ShortcutsEnabled = value;
        }

        [DefaultValue(false), Description("Indicates whether selection margin is visible."), Category("Behavior")]
        public bool ShowSelectionMargin
        {
            get => 
                this._RichTextBox.ShowSelectionMargin;
            set => 
                this._RichTextBox.ShowSelectionMargin = value;
        }

        public bool TabStop
        {
            get => 
                this._RichTextBox.TabStop;
            set => 
                this._RichTextBox.TabStop = value;
        }

        [Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=12.0.0.4, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        public override string Text
        {
            get => 
                this._RichTextBox.Text;
            set
            {
                this._RichTextBox.Text = value;
                this.UpdateScrollBarsDelayed();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TextLength =>
            this._RichTextBox.TextLength;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UndoActionName =>
            this._RichTextBox.UndoActionName;

        [Localizable(true), Description("Indicates whether lines are automatically word-wrapped."), DefaultValue(true), Category("Behavior")]
        public bool WordWrap
        {
            get => 
                this._RichTextBox.WordWrap;
            set => 
                this._RichTextBox.WordWrap = value;
        }

        [Localizable(true), DefaultValue((float) 1f), Category("Behavior"), Description("Indicates current zoom factor for the control content.")]
        public float ZoomFactor
        {
            get => 
                this._RichTextBox.ZoomFactor;
            set => 
                this._RichTextBox.ZoomFactor = value;
        }

        public override System.Windows.Forms.ContextMenu ContextMenu
        {
            get => 
                this._RichTextBox.ContextMenu;
            set => 
                this._RichTextBox.ContextMenu = value;
        }
    }
}

