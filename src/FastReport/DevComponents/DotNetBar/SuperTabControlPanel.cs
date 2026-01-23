namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.SuperTabControlPanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class SuperTabControlPanel : PanelControl
    {
        private const string InfoText = "Drop controls on this panel to associate them with currently selected tab.";
        private EventHandler<EventArgs> PanelColorChanged;
        private SuperTabItem _Tab;
        private ElementStyle _PanelStyle = new ElementStyle();
        private SuperTabPanelColorTable _PanelColor = new SuperTabPanelColorTable();
        private eStyleBackgroundImage _BackgroundImagePosition;

        [Description("Occurs when the panel colors have changed.")]
        public event EventHandler<EventArgs> PanelColorChanged
        {
            add
            {
                EventHandler<EventArgs> panelColorChanged = this.PanelColorChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = panelColorChanged;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    panelColorChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.PanelColorChanged, handler3, comparand);
                    if (ReferenceEquals(panelColorChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> panelColorChanged = this.PanelColorChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = panelColorChanged;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    panelColorChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.PanelColorChanged, handler3, comparand);
                    if (ReferenceEquals(panelColorChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public SuperTabControlPanel()
        {
            this._PanelColor.ColorTableChanged += new EventHandler<EventArgs>(this.PanelColor_ColorTableChanged);
        }

        protected override ElementStyle GetStyle() => 
            (this._PanelStyle == null) ? this.Style : this._PanelStyle;

        protected override void OnBackgroundImageChanged(EventArgs e)
        {
            this.OnPanelColorChanged();
            base.OnBackgroundImageChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if ((base.ClientRectangle.Width > 0) && (base.ClientRectangle.Height > 0))
            {
                SuperTabControl parent = base.Parent as SuperTabControl;
                if ((parent != null) && ReferenceEquals(parent.SelectedPanel, this))
                {
                    base.OnPaint(e);
                    if (base.DesignMode && ((base.Controls.Count == 0) && (this.Text == "")))
                    {
                        Rectangle clientRectangle = base.ClientRectangle;
                        clientRectangle.Inflate(-2, -2);
                        using (Font font = new Font(this.Font, FontStyle.Bold))
                        {
                            TextDrawing.DrawString(e.Graphics, "Drop controls on this panel to associate them with currently selected tab.", font, ControlPaint.Dark(this.Style.BackColor), clientRectangle, eTextFormat.EndEllipsis | eTextFormat.WordBreak | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
                        }
                    }
                }
            }
        }

        protected void OnPanelColorChanged()
        {
            if (this.PanelColorChanged != null)
            {
                this.PanelColorChanged(this, EventArgs.Empty);
            }
            this.Refresh();
        }

        private void PanelColor_ColorTableChanged(object sender, EventArgs e)
        {
            this.OnPanelColorChanged();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPanelColor()
        {
            this.PanelColor = new SuperTabPanelColorTable();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePanelColor() => 
            !this._PanelColor.IsEmpty;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override ElementStyle Style =>
            base.Style;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override ElementStyle StyleMouseDown =>
            base.Style;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override ElementStyle StyleMouseOver =>
            base.Style;

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override ImageLayout BackgroundImageLayout
        {
            get => 
                base.BackgroundImageLayout;
            set => 
                base.BackgroundImageLayout = value;
        }

        [Browsable(false), DefaultValue(0)]
        public override DockStyle Dock
        {
            get => 
                base.Dock;
            set => 
                base.Dock = value;
        }

        [Description("Contains user specified tab panel display colors."), Browsable(true), Category("Style")]
        public SuperTabPanelColorTable PanelColor
        {
            get => 
                this._PanelColor;
            set
            {
                if (!this._PanelColor.Equals(value))
                {
                    if (this._PanelColor != null)
                    {
                        this._PanelColor.ColorTableChanged -= new EventHandler<EventArgs>(this.PanelColor_ColorTableChanged);
                    }
                    this._PanelColor = value;
                    if (value != null)
                    {
                        this._PanelColor.ColorTableChanged += new EventHandler<EventArgs>(this.PanelColor_ColorTableChanged);
                    }
                    this.OnPanelColorChanged();
                    this.Refresh();
                }
            }
        }

        [Browsable(false)]
        public ElementStyle PanelStyle
        {
            get => 
                this._PanelStyle;
            set
            {
                this._PanelStyle = value;
                this.Refresh();
            }
        }

        [DefaultValue((string) null), Browsable(false)]
        public SuperTabItem TabItem
        {
            get => 
                this._Tab;
            set => 
                this._Tab = value;
        }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override Image BackgroundImage
        {
            get => 
                base.BackgroundImage;
            set => 
                base.BackgroundImage = value;
        }

        [DefaultValue(0), Description("Specifies background image position when container is larger than image."), Browsable(true), Category("Appearance")]
        public eStyleBackgroundImage BackgroundImagePosition
        {
            get => 
                this._BackgroundImagePosition;
            set
            {
                if (this._BackgroundImagePosition != value)
                {
                    this._BackgroundImagePosition = value;
                    this.OnPanelColorChanged();
                }
            }
        }
    }
}

