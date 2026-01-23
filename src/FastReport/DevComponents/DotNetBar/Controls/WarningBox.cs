namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [DefaultEvent("OptionsClick"), ToolboxBitmap(typeof(WarningBox), "Controls.WarningBox.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.WarningBoxDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false), ToolboxItem(true)]
    public class WarningBox : UserControl
    {
        private IContainer components;
        internal PanelEx PanelWarning;
        internal Panel PanelClose;
        internal ButtonX CloseButton;
        private PanelEx OptionsButton;
        private LabelX WarningLabel;
        private EventHandler CloseClick;
        private EventHandler OptionsClick;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private bool _OptionsButtonVisible = true;
        private bool _CloseButtonVisible = true;
        private int _AutoCloseTimeout;
        private System.Windows.Forms.Timer _AutoCloseTimer;
        private eWarningBoxColorScheme _ColorScheme;
        private bool _AntiAlias = true;

        [Description("Occurs when Close button is clicked.")]
        public event EventHandler CloseClick
        {
            add
            {
                EventHandler closeClick = this.CloseClick;
                while (true)
                {
                    EventHandler comparand = closeClick;
                    EventHandler handler3 = comparand + value;
                    closeClick = Interlocked.CompareExchange<EventHandler>(ref this.CloseClick, handler3, comparand);
                    if (ReferenceEquals(closeClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler closeClick = this.CloseClick;
                while (true)
                {
                    EventHandler comparand = closeClick;
                    EventHandler handler3 = comparand - value;
                    closeClick = Interlocked.CompareExchange<EventHandler>(ref this.CloseClick, handler3, comparand);
                    if (ReferenceEquals(closeClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MarkupLinkClickEventHandler MarkupLinkClick
        {
            add
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand + value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand - value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Options button is clicked.")]
        public event EventHandler OptionsClick
        {
            add
            {
                EventHandler optionsClick = this.OptionsClick;
                while (true)
                {
                    EventHandler comparand = optionsClick;
                    EventHandler handler3 = comparand + value;
                    optionsClick = Interlocked.CompareExchange<EventHandler>(ref this.OptionsClick, handler3, comparand);
                    if (ReferenceEquals(optionsClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler optionsClick = this.OptionsClick;
                while (true)
                {
                    EventHandler comparand = optionsClick;
                    EventHandler handler3 = comparand - value;
                    optionsClick = Interlocked.CompareExchange<EventHandler>(ref this.OptionsClick, handler3, comparand);
                    if (ReferenceEquals(optionsClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public WarningBox()
        {
            this.InitializeComponent();
            this.CloseButton.Image = BarFunctions.LoadBitmap("SystemImages.CloseButton.png");
            StyleManager.Register(this);
        }

        private void AutoClose()
        {
            this.OnCloseClick(EventArgs.Empty);
            base.Visible = false;
        }

        private void AutoCloseTimerTick(object sender, EventArgs e)
        {
            this._AutoCloseTimer.Stop();
            this.DestroyAutoCloseTimer();
            this.AutoClose();
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            this.OnCloseClick(e);
        }

        private void DestroyAutoCloseTimer()
        {
            System.Windows.Forms.Timer timer = this._AutoCloseTimer;
            this._AutoCloseTimer = null;
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StyleManager.Unregister(this);
            }
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.OptionsButton = new PanelEx();
            this.PanelWarning = new PanelEx();
            this.WarningLabel = new LabelX();
            this.PanelClose = new Panel();
            this.CloseButton = new ButtonX();
            this.PanelWarning.SuspendLayout();
            this.PanelClose.SuspendLayout();
            base.SuspendLayout();
            this.OptionsButton.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.OptionsButton.CanvasColor = SystemColors.Control;
            this.OptionsButton.ColorSchemeStyle = eDotNetBarStyle.Office2007;
            this.OptionsButton.Location = new Point(0x137, 5);
            this.OptionsButton.Name = "OptionsButton";
            this.OptionsButton.Size = new Size(0x58, 0x17);
            this.OptionsButton.Style.Alignment = StringAlignment.Center;
            this.OptionsButton.Style.BackColor1.Color = Color.White;
            this.OptionsButton.Style.BackColor2.Color = Color.FromArgb(0xe5, 0xf4, 0xfe);
            this.OptionsButton.Style.Border = eBorderType.SingleLine;
            this.OptionsButton.Style.BorderColor.ColorSchemePart = eColorSchemePart.Custom;
            this.OptionsButton.Style.BorderColor.Color = Color.FromArgb(0xa2, 0xbc, 0xd5);
            this.OptionsButton.Style.ForeColor.ColorSchemePart = eColorSchemePart.ItemText;
            this.OptionsButton.Style.GradientAngle = 90;
            this.OptionsButton.StyleMouseDown.Alignment = StringAlignment.Center;
            this.OptionsButton.StyleMouseDown.BackColor1.ColorSchemePart = eColorSchemePart.ItemPressedBackground;
            this.OptionsButton.StyleMouseDown.BackColor2.ColorSchemePart = eColorSchemePart.ItemPressedBackground2;
            this.OptionsButton.StyleMouseDown.BorderColor.ColorSchemePart = eColorSchemePart.ItemPressedBorder;
            this.OptionsButton.StyleMouseDown.ForeColor.ColorSchemePart = eColorSchemePart.ItemPressedText;
            this.OptionsButton.StyleMouseOver.Alignment = StringAlignment.Center;
            this.OptionsButton.StyleMouseOver.BackColor1.ColorSchemePart = eColorSchemePart.ItemHotBackground;
            this.OptionsButton.StyleMouseOver.BackColor2.ColorSchemePart = eColorSchemePart.ItemHotBackground2;
            this.OptionsButton.StyleMouseOver.BorderColor.ColorSchemePart = eColorSchemePart.ItemHotBorder;
            this.OptionsButton.StyleMouseOver.ForeColor.ColorSchemePart = eColorSchemePart.ItemHotText;
            this.OptionsButton.TabIndex = 1;
            this.OptionsButton.Text = "Options...";
            this.OptionsButton.Click += new EventHandler(this.OptionsButton_Click);
            this.PanelWarning.CanvasColor = SystemColors.Control;
            this.PanelWarning.ColorSchemeStyle = eDotNetBarStyle.Office2007;
            this.PanelWarning.Controls.Add(this.WarningLabel);
            this.PanelWarning.Controls.Add(this.OptionsButton);
            this.PanelWarning.Dock = DockStyle.Fill;
            this.PanelWarning.Location = new Point(0, 0);
            this.PanelWarning.Name = "PanelWarning";
            this.PanelWarning.Padding = new System.Windows.Forms.Padding(4);
            this.PanelWarning.Size = new Size(0x195, 0x21);
            this.PanelWarning.Style.BackColor1.Color = Color.White;
            this.PanelWarning.Style.BackColor2.Color = Color.FromArgb(0xe5, 0xf4, 0xfe);
            this.PanelWarning.Style.Border = eBorderType.SingleLine;
            this.PanelWarning.Style.BorderColor.Color = Color.FromArgb(0xa2, 0xbc, 0xd5);
            this.PanelWarning.Style.ForeColor.ColorSchemePart = eColorSchemePart.PanelText;
            this.PanelWarning.Style.GradientAngle = 90;
            this.PanelWarning.Style.MarginLeft = 5;
            this.PanelWarning.TabIndex = 11;
            this.WarningLabel.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.WarningLabel.ForeColor = Color.FromArgb(50, 50, 50);
            this.WarningLabel.Location = new Point(4, 5);
            this.WarningLabel.Margin = new System.Windows.Forms.Padding(5);
            this.WarningLabel.Name = "WarningLabel";
            this.WarningLabel.PaddingLeft = 2;
            this.WarningLabel.Size = new Size(0x130, 0x16);
            this.WarningLabel.TabIndex = 0;
            this.WarningLabel.MarkupLinkClick += new MarkupLinkClickEventHandler(this.WarningLabel_MarkupLinkClick);
            this.PanelClose.BackColor = Color.Transparent;
            this.PanelClose.Controls.Add(this.CloseButton);
            this.PanelClose.Dock = DockStyle.Right;
            this.PanelClose.Location = new Point(0x195, 0);
            this.PanelClose.Name = "PanelClose";
            this.PanelClose.Size = new Size(0x16, 0x21);
            this.PanelClose.TabIndex = 12;
            this.CloseButton.AccessibleRole = AccessibleRole.PushButton;
            this.CloseButton.ColorTable = eButtonColor.Flat;
            this.CloseButton.Dock = DockStyle.Top;
            this.CloseButton.FocusCuesEnabled = false;
            this.CloseButton.Location = new Point(0, 0);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new Size(0x16, 0x11);
            this.CloseButton.TabIndex = 1;
            this.CloseButton.Tooltip = "Close";
            this.CloseButton.AntiAlias = true;
            this.CloseButton.Click += new EventHandler(this.CloseButton_Click);
            base.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(0xc4, 0xdb, 0xf9);
            base.Controls.Add(this.PanelWarning);
            base.Controls.Add(this.PanelClose);
            base.Name = "WarningBox";
            base.Size = new Size(0x1ab, 0x21);
            this.PanelWarning.ResumeLayout(false);
            this.PanelClose.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        protected virtual void OnAntiAliasChanged(bool oldValue, bool newValue)
        {
            this.PanelWarning.AntiAlias = newValue;
            this.CloseButton.AntiAlias = newValue;
            this.OptionsButton.AntiAlias = newValue;
            this.WarningLabel.AntiAlias = newValue;
            base.Invalidate(true);
        }

        private void OnAutoCloseTimeoutChanged()
        {
            if (this._AutoCloseTimeout == 0)
            {
                this.DestroyAutoCloseTimer();
            }
            else if (base.Visible)
            {
                this.SetupAutoCloseTimer();
            }
        }

        protected virtual void OnCloseClick(EventArgs e)
        {
            EventHandler closeClick = this.CloseClick;
            if (closeClick != null)
            {
                closeClick(this, e);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (this._ColorScheme == eWarningBoxColorScheme.Default)
            {
                this.UpdateColorScheme();
            }
            base.OnHandleCreated(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            this.DestroyAutoCloseTimer();
            base.OnHandleDestroyed(e);
        }

        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e)
        {
            if (this.MarkupLinkClick != null)
            {
                this.MarkupLinkClick(this, e);
            }
        }

        private void OnOptionsButtonVisibleChanged()
        {
            if (this._OptionsButtonVisible)
            {
                this.WarningLabel.Width = this.PanelWarning.Width - ((this.OptionsButton.Width + 3) + this.PanelWarning.Padding.Horizontal);
            }
            else
            {
                this.WarningLabel.Width = this.PanelWarning.Width - (this.PanelWarning.Padding.Right + this.WarningLabel.Left);
            }
        }

        protected virtual void OnOptionsClick(EventArgs e)
        {
            EventHandler optionsClick = this.OptionsClick;
            if (optionsClick != null)
            {
                optionsClick(this, e);
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            this.WarningLabel.Text = this.Text;
            base.OnTextChanged(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if (!base.Visible)
            {
                this.DestroyAutoCloseTimer();
            }
            else if (this._AutoCloseTimeout > 0)
            {
                this.SetupAutoCloseTimer();
            }
            base.OnVisibleChanged(e);
        }

        private void OptionsButton_Click(object sender, EventArgs e)
        {
            this.OnOptionsClick(e);
        }

        private void SetupAutoCloseTimer()
        {
            if ((this._AutoCloseTimeout != 0) && ((this._AutoCloseTimer == null) && !base.DesignMode))
            {
                this._AutoCloseTimer = new System.Windows.Forms.Timer();
                this._AutoCloseTimer.Interval = this._AutoCloseTimeout * 0x3e8;
                this._AutoCloseTimer.Tick += new EventHandler(this.AutoCloseTimerTick);
                this._AutoCloseTimer.Start();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            this.UpdateColorScheme();
        }

        public void UpdateColorScheme()
        {
            Office2007Renderer renderer = (Office2007Renderer) GlobalManager.Renderer;
            Office2007WarningBoxColorTable table = null;
            table = (renderer != null) ? renderer.ColorTable.WarningBox : new Office2007WarningBoxColorTable();
            if (this._ColorScheme == eWarningBoxColorScheme.Default)
            {
                this.BackColor = table.BackColor;
                this.PanelWarning.Style.BorderColor.Color = table.WarningBorderColor;
                this.PanelWarning.Style.BackColor1.Color = table.WarningBackColor1;
                this.PanelWarning.Style.BackColor2.Color = table.WarningBackColor2;
                this.OptionsButton.Style.BackColor1.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor1.Color = table.WarningBackColor1;
                this.OptionsButton.Style.BackColor2.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor2.Color = table.WarningBackColor2;
                this.OptionsButton.Style.BorderColor.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BorderColor.Color = table.WarningBorderColor;
            }
            else if (this._ColorScheme == eWarningBoxColorScheme.Green)
            {
                this.BackColor = table.GreenBackColor;
                this.PanelWarning.Style.BorderColor.Color = table.GreenWarningBorderColor;
                this.PanelWarning.Style.BackColor1.Color = table.GreenWarningBackColor1;
                this.PanelWarning.Style.BackColor2.Color = table.GreenWarningBackColor2;
                this.OptionsButton.Style.BackColor1.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor1.Color = table.GreenWarningBackColor1;
                this.OptionsButton.Style.BackColor2.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor2.Color = table.GreenWarningBackColor2;
                this.OptionsButton.Style.BorderColor.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BorderColor.Color = table.GreenWarningBorderColor;
            }
            else if (this._ColorScheme == eWarningBoxColorScheme.Yellow)
            {
                this.BackColor = table.YellowBackColor;
                this.PanelWarning.Style.BorderColor.Color = table.YellowWarningBorderColor;
                this.PanelWarning.Style.BackColor1.Color = table.YellowWarningBackColor1;
                this.PanelWarning.Style.BackColor2.Color = table.YellowWarningBackColor2;
                this.OptionsButton.Style.BackColor1.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor1.Color = table.YellowWarningBackColor1;
                this.OptionsButton.Style.BackColor2.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor2.Color = table.YellowWarningBackColor2;
                this.OptionsButton.Style.BorderColor.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BorderColor.Color = table.YellowWarningBorderColor;
            }
            else if (this._ColorScheme == eWarningBoxColorScheme.Red)
            {
                this.BackColor = table.RedBackColor;
                this.PanelWarning.Style.BorderColor.Color = table.RedWarningBorderColor;
                this.PanelWarning.Style.BackColor1.Color = table.RedWarningBackColor1;
                this.PanelWarning.Style.BackColor2.Color = table.RedWarningBackColor2;
                this.OptionsButton.Style.BackColor1.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor1.Color = table.RedWarningBackColor1;
                this.OptionsButton.Style.BackColor2.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BackColor2.Color = table.RedWarningBackColor2;
                this.OptionsButton.Style.BorderColor.ColorSchemePart = eColorSchemePart.Custom;
                this.OptionsButton.Style.BorderColor.Color = table.RedWarningBorderColor;
            }
            base.Invalidate(true);
        }

        private void WarningLabel_MarkupLinkClick(object sender, MarkupLinkClickEventArgs e)
        {
            this.OnMarkupLinkClick(e);
        }

        [Localizable(true), Category("Warning"), Browsable(true), DefaultValue("Close")]
        public string CloseButtonTooltip
        {
            get => 
                this.CloseButton.Tooltip;
            set => 
                this.CloseButton.Tooltip = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(""), Localizable(true), Browsable(true), Category("Warning"), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Description("Indicates whether text is wrapped on multiple lines if it cannot fit the space allocated to the control."), DefaultValue(false), Category("Appearance")]
        public bool WordWrap
        {
            get => 
                this.WarningLabel.WordWrap;
            set => 
                this.WarningLabel.WordWrap = value;
        }

        [DefaultValue((string) null), Category("Warning"), Browsable(true), Localizable(true)]
        public System.Drawing.Image Image
        {
            get => 
                this.WarningLabel.Image;
            set => 
                this.WarningLabel.Image = value;
        }

        [Localizable(true), Category("Warning"), Browsable(true), DefaultValue("Options...")]
        public string OptionsText
        {
            get => 
                this.OptionsButton.Text;
            set => 
                this.OptionsButton.Text = value;
        }

        [DefaultValue(true), Browsable(true), Category("Warning")]
        public bool OptionsButtonVisible
        {
            get => 
                this._OptionsButtonVisible;
            set
            {
                if (this._OptionsButtonVisible != value)
                {
                    this._OptionsButtonVisible = value;
                    this.OptionsButton.Visible = this._OptionsButtonVisible;
                    this.OnOptionsButtonVisibleChanged();
                }
            }
        }

        [Browsable(true), DefaultValue(true), Category("Warning")]
        public bool CloseButtonVisible
        {
            get => 
                this._CloseButtonVisible;
            set
            {
                if (this._CloseButtonVisible != value)
                {
                    this._CloseButtonVisible = value;
                    this.PanelClose.Visible = this._CloseButtonVisible;
                }
            }
        }

        [Description("Indicates timeout in seconds after which the control automatically closes itself."), DefaultValue(0), Category("Behavior")]
        public int AutoCloseTimeout
        {
            get => 
                this._AutoCloseTimeout;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                this._AutoCloseTimeout = value;
                this.OnAutoCloseTimeoutChanged();
            }
        }

        [Description("Indicates control's color scheme."), DefaultValue(0), Category("Appearance")]
        public eWarningBoxColorScheme ColorScheme
        {
            get => 
                this._ColorScheme;
            set
            {
                this._ColorScheme = value;
                this.UpdateColorScheme();
                base.Invalidate(true);
            }
        }

        [Category("Appearance"), DefaultValue(true)]
        public bool AntiAlias
        {
            get => 
                this._AntiAlias;
            set
            {
                if (value != this._AntiAlias)
                {
                    bool oldValue = this._AntiAlias;
                    this._AntiAlias = value;
                    this.OnAntiAliasChanged(oldValue, value);
                }
            }
        }
    }
}

