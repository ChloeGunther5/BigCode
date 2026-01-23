namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [DefaultEvent("ExpandedChanged"), ComVisible(false), ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.ExpandableSplitterDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class ExpandableSplitter : Splitter, IMessageHandlerClient
    {
        private int m_AnimationTime = 100;
        private Control m_ExpandableControl;
        private bool m_Expanded = true;
        private eSplitterStyle m_Style;
        private bool m_Expandable = true;
        private eShortcut m_Shortcut;
        private bool m_FilterInstalled;
        private bool m_MouseOver;
        private bool m_MouseDown;
        private bool m_Resized;
        private Point m_MouseDownPoint = Point.Empty;
        private ColorScheme m_ColorScheme;
        private eColorSchemePart m_BackColorSchemePart = eColorSchemePart.None;
        private Color m_BackColor2 = Color.Empty;
        private eColorSchemePart m_BackColor2SchemePart = eColorSchemePart.None;
        private int m_BackColorGradientAngle;
        private Color m_ExpandFillColor = Color.Empty;
        private eColorSchemePart m_ExpandFillColorSchemePart = eColorSchemePart.None;
        private Color m_ExpandLineColor = Color.Empty;
        private eColorSchemePart m_ExpandLineColorSchemePart = eColorSchemePart.None;
        private Color m_GripDarkColor = Color.Empty;
        private eColorSchemePart m_GripDarkColorSchemePart = eColorSchemePart.None;
        private Color m_GripLightColor = Color.Empty;
        private eColorSchemePart m_GripLightColorSchemePart = eColorSchemePart.None;
        private Color m_HotBackColor = Color.Empty;
        private eColorSchemePart m_HotBackColorSchemePart = eColorSchemePart.None;
        private Color m_HotBackColor2 = Color.Empty;
        private eColorSchemePart m_HotBackColor2SchemePart = eColorSchemePart.None;
        private int m_HotBackColorGradientAngle;
        private Color m_HotExpandFillColor = Color.Empty;
        private eColorSchemePart m_HotExpandFillColorSchemePart = eColorSchemePart.None;
        private Color m_HotExpandLineColor = Color.Empty;
        private eColorSchemePart m_HotExpandLineColorSchemePart = eColorSchemePart.None;
        private Color m_HotGripDarkColor = Color.Empty;
        private eColorSchemePart m_HotGripDarkColorSchemePart = eColorSchemePart.None;
        private Color m_HotGripLightColor = Color.Empty;
        private eColorSchemePart m_HotGripLightColorSchemePart = eColorSchemePart.None;
        private SplitterPainter m_Painter;
        private SplitterPaintInfo m_SplitterPaintInfo = new SplitterPaintInfo();
        private bool m_ExpandActionClick = true;
        private bool m_ExpandActionDoubleClick;
        private ExpandChangeEventHandler ExpandedChanging;
        private ExpandChangeEventHandler ExpandedChanged;

        public event ExpandChangeEventHandler ExpandedChanged
        {
            add
            {
                ExpandChangeEventHandler expandedChanged = this.ExpandedChanged;
                while (true)
                {
                    ExpandChangeEventHandler comparand = expandedChanged;
                    ExpandChangeEventHandler handler3 = comparand + value;
                    expandedChanged = Interlocked.CompareExchange<ExpandChangeEventHandler>(ref this.ExpandedChanged, handler3, comparand);
                    if (ReferenceEquals(expandedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ExpandChangeEventHandler expandedChanged = this.ExpandedChanged;
                while (true)
                {
                    ExpandChangeEventHandler comparand = expandedChanged;
                    ExpandChangeEventHandler handler3 = comparand - value;
                    expandedChanged = Interlocked.CompareExchange<ExpandChangeEventHandler>(ref this.ExpandedChanged, handler3, comparand);
                    if (ReferenceEquals(expandedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ExpandChangeEventHandler ExpandedChanging
        {
            add
            {
                ExpandChangeEventHandler expandedChanging = this.ExpandedChanging;
                while (true)
                {
                    ExpandChangeEventHandler comparand = expandedChanging;
                    ExpandChangeEventHandler handler3 = comparand + value;
                    expandedChanging = Interlocked.CompareExchange<ExpandChangeEventHandler>(ref this.ExpandedChanging, handler3, comparand);
                    if (ReferenceEquals(expandedChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ExpandChangeEventHandler expandedChanging = this.ExpandedChanging;
                while (true)
                {
                    ExpandChangeEventHandler comparand = expandedChanging;
                    ExpandChangeEventHandler handler3 = comparand - value;
                    expandedChanging = Interlocked.CompareExchange<ExpandChangeEventHandler>(ref this.ExpandedChanging, handler3, comparand);
                    if (ReferenceEquals(expandedChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ExpandableSplitter()
        {
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            if (!ColorFunctions.ColorsLoaded)
            {
                NativeFunctions.RefreshSettings();
                NativeFunctions.OnDisplayChange();
                ColorFunctions.LoadColors();
            }
            this.m_ColorScheme = new ColorScheme(eDotNetBarStyle.Office2003);
            this.ApplyStyle(eSplitterStyle.Office2003);
            StyleManager.Register(this);
        }

        public void ApplyStyle(eSplitterStyle style)
        {
            if (style == eSplitterStyle.Office2003)
            {
                this.m_ColorScheme = new ColorScheme(eDotNetBarStyle.Office2003);
                this.BackColorSchemePart = eColorSchemePart.PanelBackground;
                this.BackColor2SchemePart = eColorSchemePart.PanelBorder;
                this.GripLightColorSchemePart = eColorSchemePart.BarBackground;
                this.GripDarkColorSchemePart = eColorSchemePart.ItemText;
                this.ExpandFillColorSchemePart = eColorSchemePart.PanelBorder;
                this.ExpandLineColorSchemePart = eColorSchemePart.ItemText;
                this.HotBackColorSchemePart = eColorSchemePart.ItemPressedBackground;
                this.HotBackColor2SchemePart = eColorSchemePart.ItemPressedBackground2;
                this.HotGripLightColorSchemePart = eColorSchemePart.BarBackground;
                this.HotGripDarkColorSchemePart = eColorSchemePart.PanelBorder;
                this.HotExpandFillColorSchemePart = eColorSchemePart.PanelBorder;
                this.HotExpandLineColorSchemePart = eColorSchemePart.ItemText;
            }
            else if (style == eSplitterStyle.Office2007)
            {
                this.m_ColorScheme = new ColorScheme(eDotNetBarStyle.Office2007);
                this.BackColorSchemePart = eColorSchemePart.PanelBackground;
                this.BackColor2SchemePart = eColorSchemePart.PanelBorder;
                this.GripLightColorSchemePart = eColorSchemePart.BarBackground;
                this.GripDarkColorSchemePart = eColorSchemePart.ItemText;
                this.ExpandFillColorSchemePart = eColorSchemePart.PanelBorder;
                this.ExpandLineColorSchemePart = eColorSchemePart.ItemText;
                this.HotBackColorSchemePart = eColorSchemePart.ItemPressedBackground;
                this.HotBackColor2SchemePart = eColorSchemePart.ItemPressedBackground2;
                this.HotGripLightColorSchemePart = eColorSchemePart.BarBackground;
                this.HotGripDarkColorSchemePart = eColorSchemePart.PanelBorder;
                this.HotExpandFillColorSchemePart = eColorSchemePart.PanelBorder;
                this.HotExpandLineColorSchemePart = eColorSchemePart.ItemText;
            }
            else if (style == eSplitterStyle.Mozilla)
            {
                this.m_ColorScheme = new ColorScheme(eDotNetBarStyle.VS2005);
                this.BackColorSchemePart = eColorSchemePart.None;
                this.BackColor = SystemColors.ControlLight;
                this.BackColor2SchemePart = eColorSchemePart.None;
                this.BackColor2 = Color.Empty;
                this.GripLightColorSchemePart = eColorSchemePart.MenuBackground;
                this.GripDarkColorSchemePart = eColorSchemePart.ItemPressedBorder;
                this.ExpandFillColorSchemePart = eColorSchemePart.ItemPressedBackground;
                this.ExpandLineColorSchemePart = eColorSchemePart.ItemPressedBorder;
                this.HotBackColorSchemePart = eColorSchemePart.ItemCheckedBackground;
                this.HotBackColor2 = Color.Empty;
                this.HotBackColor2SchemePart = eColorSchemePart.None;
                this.HotGripLightColorSchemePart = eColorSchemePart.MenuBackground;
                this.HotGripDarkColorSchemePart = eColorSchemePart.ItemPressedBorder;
                this.HotExpandFillColorSchemePart = eColorSchemePart.ItemPressedBackground;
                this.HotExpandLineColorSchemePart = eColorSchemePart.ItemPressedBorder;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StyleManager.Unregister(this);
            }
            base.Dispose(disposing);
        }

        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            int num = WinApi.ToInt(wParam);
            if ((Control.ModifierKeys == Keys.None) && ((num < 0x70) || (num > 0x7b)))
            {
                return false;
            }
            int num2 = ((int) Control.ModifierKeys) | num;
            return this.ProcessShortcut((eShortcut) num2);
        }

        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        bool IMessageHandlerClient.OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        bool IMessageHandlerClient.OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        bool IMessageHandlerClient.OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (!base.DesignMode)
            {
                int num = WinApi.ToInt(wParam);
                if ((Control.ModifierKeys != Keys.None) || ((num >= 0x70) && (num <= 0x7b)))
                {
                    int num2 = ((int) Control.ModifierKeys) | num;
                    return this.ProcessShortcut((eShortcut) num2);
                }
            }
            return false;
        }

        bool IMessageHandlerClient.OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        private Rectangle GetAnimationTarget(Control c, bool showControl)
        {
            Rectangle empty = Rectangle.Empty;
            DockStyle controlDock = this.GetControlDock(c);
            if (!showControl)
            {
                if (controlDock == DockStyle.Left)
                {
                    empty = new Rectangle(c.Left, c.Top, 0, c.Height);
                }
                else if (controlDock == DockStyle.Right)
                {
                    empty = new Rectangle(c.Right, c.Top, 0, c.Height);
                }
                else if (controlDock == DockStyle.Top)
                {
                    empty = new Rectangle(c.Left, c.Top, c.Width, 0);
                }
                else if (controlDock == DockStyle.Bottom)
                {
                    empty = new Rectangle(c.Left, c.Bottom, c.Width, 0);
                }
            }
            else if (controlDock == DockStyle.Left)
            {
                empty = new Rectangle(c.Left, c.Top, c.Width, c.Height);
            }
            else if (controlDock == DockStyle.Right)
            {
                empty = new Rectangle(c.Left - c.Width, c.Top, c.Width, c.Height);
            }
            else if (controlDock == DockStyle.Top)
            {
                empty = new Rectangle(c.Left, c.Top, c.Width, c.Height);
            }
            else if (controlDock == DockStyle.Bottom)
            {
                empty = new Rectangle(c.Left, c.Top - c.Height, c.Width, c.Height);
            }
            return empty;
        }

        private Color GetColor(Color color, eColorSchemePart p)
        {
            if ((p == eColorSchemePart.None) || (p == eColorSchemePart.Custom))
            {
                return color;
            }
            ColorScheme colorScheme = this.GetColorScheme();
            return ((colorScheme != null) ? ((Color) colorScheme.GetType().GetProperty(p.ToString()).GetValue(colorScheme, null)) : color);
        }

        private SplitterColors GetColors()
        {
            SplitterColors colors = new SplitterColors();
            if (this.m_MouseOver && !this.HotBackColor.IsEmpty)
            {
                colors.BackColor = this.HotBackColor;
                colors.BackColor2 = this.HotBackColor2;
                colors.BackColorGradientAngle = this.HotBackColorGradientAngle;
                colors.ExpandFillColor = this.HotExpandFillColor;
                colors.ExpandLineColor = this.HotExpandLineColor;
                colors.GripDarkColor = this.HotGripDarkColor;
                colors.GripLightColor = this.HotGripLightColor;
            }
            else
            {
                colors.BackColor = this.BackColor;
                colors.BackColor2 = this.BackColor2;
                colors.BackColorGradientAngle = this.BackColorGradientAngle;
                colors.ExpandFillColor = this.ExpandFillColor;
                colors.ExpandLineColor = this.ExpandLineColor;
                colors.GripDarkColor = this.GripDarkColor;
                colors.GripLightColor = this.GripLightColor;
            }
            return colors;
        }

        private ColorScheme GetColorScheme() => 
            ((this.Style != eSplitterStyle.Office2007) || !(GlobalManager.Renderer is Office2007Renderer)) ? this.m_ColorScheme : ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors;

        private DockStyle GetControlDock(Control c) => 
            (c.Dock != DockStyle.None) ? ((c.Dock != DockStyle.Fill) ? c.Dock : DockStyle.Left) : ((c.Right >= base.Left) ? ((c.Left <= base.Right) ? ((c.Bottom >= base.Top) ? ((c.Top <= base.Bottom) ? DockStyle.Left : DockStyle.Bottom) : DockStyle.Top) : DockStyle.Right) : DockStyle.Left);

        private SplitterPainter GetPainter()
        {
            if (this.m_Painter == null)
            {
                switch (this.m_Style)
                {
                    case eSplitterStyle.Office2003:
                    case eSplitterStyle.Office2007:
                        this.m_Painter = new SplitterOffice2003Painter();
                        break;

                    case eSplitterStyle.Mozilla:
                        this.m_Painter = new SplitterMozillaPainter();
                        break;

                    default:
                        break;
                }
            }
            return this.m_Painter;
        }

        private SplitterPaintInfo GetSplitterPaintInfo(Graphics g)
        {
            this.m_SplitterPaintInfo.Graphics = g;
            this.m_SplitterPaintInfo.Colors = this.GetColors();
            this.m_SplitterPaintInfo.Expandable = this.m_Expandable;
            this.m_SplitterPaintInfo.Expanded = this.m_Expanded;
            this.m_SplitterPaintInfo.Dock = this.Dock;
            this.m_SplitterPaintInfo.DisplayRectangle = this.DisplayRectangle;
            return this.m_SplitterPaintInfo;
        }

        private void InstallIMessageHandlerClient()
        {
            if (!this.m_FilterInstalled && (!base.DesignMode && (this.m_Shortcut != eShortcut.None)))
            {
                MessageHandler.RegisterMessageClient(this);
                this.m_FilterInstalled = true;
            }
        }

        private void InvokeExpandedChanged(ExpandedChangeEventArgs e)
        {
            if (this.ExpandedChanged != null)
            {
                this.ExpandedChanged(this, e);
            }
        }

        private void InvokeExpandedChanging(ExpandedChangeEventArgs e)
        {
            if (this.ExpandedChanging != null)
            {
                this.ExpandedChanging(this, e);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (this.Expandable && (this.m_MouseOver && (!this.m_Resized && this.m_ExpandActionClick)))
            {
                this.SetExpanded(!this.Expanded, eEventSource.Mouse);
            }
            this.m_Resized = false;
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            if (this.Expandable && (this.m_MouseOver && this.m_ExpandActionDoubleClick))
            {
                this.SetExpanded(!this.Expanded, eEventSource.Mouse);
            }
        }

        private void OnExpandableControlChanged()
        {
        }

        private void OnExpandedChanged()
        {
            if (this.ExpandableControl != null)
            {
                if (this.Expanded)
                {
                    if (!this.ExpandableControl.Visible)
                    {
                        if ((this.AnimationTime != 0) && !base.DesignMode)
                        {
                            Rectangle animationTarget = this.GetAnimationTarget(this.ExpandableControl, false);
                            BarFunctions.AnimateControl(this.ExpandableControl, true, this.m_AnimationTime, animationTarget, this.ExpandableControl.Bounds);
                        }
                        else
                        {
                            if (base.DesignMode)
                            {
                                TypeDescriptor.GetProperties(this.ExpandableControl)["Visible"].SetValue(this.ExpandableControl, true);
                            }
                            this.ExpandableControl.Visible = true;
                        }
                    }
                }
                else if (this.ExpandableControl.Visible || !base.IsHandleCreated)
                {
                    if ((this.AnimationTime != 0) && (!base.DesignMode && base.IsHandleCreated))
                    {
                        Rectangle bounds = this.ExpandableControl.Bounds;
                        BarFunctions.AnimateControl(this.ExpandableControl, false, this.m_AnimationTime, bounds, this.GetAnimationTarget(this.ExpandableControl, false));
                        this.ExpandableControl.Visible = false;
                        this.ExpandableControl.Bounds = bounds;
                    }
                    else
                    {
                        if (base.DesignMode)
                        {
                            TypeDescriptor.GetProperties(this.ExpandableControl)["Visible"].SetValue(this.ExpandableControl, false);
                        }
                        this.ExpandableControl.Visible = false;
                    }
                }
                this.Refresh();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.InstallIMessageHandlerClient();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            base.OnHandleDestroyed(e);
            this.UninstallIMessageHandlerClient();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (this.m_MouseDown)
            {
                base.OnMouseDown(e);
            }
            else
            {
                this.m_Resized = false;
                this.m_MouseDownPoint = new Point(e.X, e.Y);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.m_MouseOver = true;
            this.Refresh();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.m_MouseOver = false;
            this.Refresh();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!this.DisplayRectangle.Contains(e.X, e.Y) && (!this.m_MouseDown && (e.Button == MouseButtons.Left)))
            {
                this.m_MouseDown = true;
                this.m_Resized = true;
                this.OnMouseDown(new MouseEventArgs(e.Button, 1, this.m_MouseDownPoint.X, this.m_MouseDownPoint.Y, e.Delta));
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            this.m_MouseDown = false;
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            this.GetPainter().Paint(this.GetSplitterPaintInfo(e.Graphics));
        }

        private void OnStyleChanged()
        {
            this.m_Painter = null;
            base.Invalidate();
        }

        private bool ProcessShortcut(eShortcut key)
        {
            if ((key == this.m_Shortcut) && this.Expandable)
            {
                this.SetExpanded(!this.Expanded, eEventSource.Keyboard);
            }
            return false;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor()
        {
            base.BackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor2()
        {
            this.m_BackColor2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetExpandFillColor()
        {
            this.m_ExpandFillColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetExpandLineColor()
        {
            this.m_ExpandLineColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetGripDarkColor()
        {
            this.m_GripDarkColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetGripLightColor()
        {
            this.m_GripLightColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHotBackColor()
        {
            this.m_HotBackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHotBackColor2()
        {
            this.m_HotBackColor2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHotExpandFillColor()
        {
            this.m_HotExpandFillColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHotExpandLineColor()
        {
            this.m_HotExpandLineColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHotGripDarkColor()
        {
            this.m_HotGripDarkColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHotGripLightColor()
        {
            this.m_HotGripLightColor = Color.Empty;
        }

        private void SetExpanded(bool expanded, eEventSource action)
        {
            ExpandedChangeEventArgs e = new ExpandedChangeEventArgs(action, expanded);
            this.InvokeExpandedChanging(e);
            if (!e.Cancel)
            {
                this.m_Expanded = expanded;
                this.OnExpandedChanged();
                this.InvokeExpandedChanged(e);
            }
        }

        private void UninstallIMessageHandlerClient()
        {
            if (this.m_FilterInstalled)
            {
                MessageHandler.UnregisterMessageClient(this);
                this.m_FilterInstalled = false;
            }
        }

        [Category("Expand"), Browsable(true), Description("Indicates whether expandable control ExpandableControl assigned to this splitter is expaned or not. Default value is true."), DefaultValue(true)]
        public bool Expanded
        {
            get => 
                this.m_Expanded;
            set
            {
                if (this.m_Expanded != value)
                {
                    this.SetExpanded(value, eEventSource.Code);
                }
            }
        }

        [DefaultValue(true), Description("Indicates whether Click event is triggering expand/collapse of the splitter. Default value is true."), Category("Expand"), Browsable(true)]
        public bool ExpandActionClick
        {
            get => 
                this.m_ExpandActionClick;
            set => 
                this.m_ExpandActionClick = value;
        }

        [Browsable(true), Description("Indicates whether DoubleClick event is triggering expand/collapse of the splitter. Default value is false."), Category("Expand"), DefaultValue(false)]
        public bool ExpandActionDoubleClick
        {
            get => 
                this.m_ExpandActionDoubleClick;
            set => 
                this.m_ExpandActionDoubleClick = value;
        }

        [Description("Indicates whether splitter will act as expandable splitter. Default value is true."), Browsable(true), Category("Expand"), DefaultValue(true)]
        public bool Expandable
        {
            get => 
                this.m_Expandable;
            set
            {
                this.m_Expandable = value;
                this.Refresh();
            }
        }

        [DefaultValue((string) null), Description("Indicates control that will be expanded/collapsed by the splitter."), Browsable(true), Category("Expand")]
        public Control ExpandableControl
        {
            get => 
                this.m_ExpandableControl;
            set
            {
                if (!ReferenceEquals(value, this))
                {
                    this.m_ExpandableControl = value;
                    this.OnExpandableControlChanged();
                }
            }
        }

        [DefaultValue(0), Description("Indicates visual style of the control."), Browsable(true), Category("Appearance")]
        public eSplitterStyle Style
        {
            get => 
                this.m_Style;
            set
            {
                this.m_Style = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(true), Category("Expand"), Description("Indicates animation time in milliseconds, default value is 100."), DefaultValue(100)]
        public int AnimationTime
        {
            get => 
                this.m_AnimationTime;
            set
            {
                if (this.m_AnimationTime >= 0)
                {
                    this.m_AnimationTime = value;
                }
            }
        }

        [Description("Indicates shortcut key to expand/collapse splitter."), DefaultValue(0), Browsable(true), Category("Expand")]
        public eShortcut Shortcut
        {
            get => 
                this.m_Shortcut;
            set
            {
                this.m_Shortcut = value;
                if ((this.m_Shortcut != eShortcut.None) && base.IsHandleCreated)
                {
                    this.InstallIMessageHandlerClient();
                }
            }
        }

        [Category("Colors"), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Browsable(true), Description("Gets or sets the background color for UI element.")]
        public Color BackColor
        {
            get => 
                this.GetColor(base.BackColor, this.m_BackColorSchemePart);
            set
            {
                if ((this.m_BackColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.BackColorSchemePart = eColorSchemePart.None;
                }
                base.BackColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart BackColorSchemePart
        {
            get => 
                this.m_BackColorSchemePart;
            set
            {
                this.m_BackColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Description("Gets or sets the target gradient background color for UI element."), Browsable(true), Category("Colors")]
        public Color BackColor2
        {
            get => 
                this.GetColor(this.m_BackColor2, this.m_BackColor2SchemePart);
            set
            {
                if ((this.m_BackColor2SchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.BackColor2SchemePart = eColorSchemePart.None;
                }
                this.m_BackColor2 = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart BackColor2SchemePart
        {
            get => 
                this.m_BackColor2SchemePart;
            set
            {
                this.m_BackColor2SchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(true), DefaultValue(0), Description("Gets or sets the background gradient angle."), Category("Background")]
        public int BackColorGradientAngle
        {
            get => 
                this.m_BackColorGradientAngle;
            set
            {
                if (this.m_BackColorGradientAngle != value)
                {
                    this.m_BackColorGradientAngle = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Browsable(true), Category("Colors"), Description("Indicates expand part fill color.")]
        public Color ExpandFillColor
        {
            get => 
                this.GetColor(this.m_ExpandFillColor, this.m_ExpandFillColorSchemePart);
            set
            {
                if ((this.m_ExpandFillColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.ExpandFillColorSchemePart = eColorSchemePart.None;
                }
                this.m_ExpandFillColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart ExpandFillColorSchemePart
        {
            get => 
                this.m_ExpandFillColorSchemePart;
            set
            {
                this.m_ExpandFillColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Category("Colors"), Description("Indicates expand part line color."), Browsable(true)]
        public Color ExpandLineColor
        {
            get => 
                this.GetColor(this.m_ExpandLineColor, this.m_ExpandLineColorSchemePart);
            set
            {
                if ((this.m_ExpandLineColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.ExpandLineColorSchemePart = eColorSchemePart.None;
                }
                this.m_ExpandLineColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart ExpandLineColorSchemePart
        {
            get => 
                this.m_ExpandLineColorSchemePart;
            set
            {
                this.m_ExpandLineColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(true), Category("Colors"), Description("Indicates expand part line color.")]
        public Color GripDarkColor
        {
            get => 
                this.GetColor(this.m_GripDarkColor, this.m_GripDarkColorSchemePart);
            set
            {
                if ((this.m_GripDarkColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.GripDarkColorSchemePart = eColorSchemePart.None;
                }
                this.m_GripDarkColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart GripDarkColorSchemePart
        {
            get => 
                this.m_GripDarkColorSchemePart;
            set
            {
                this.m_GripDarkColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Category("Colors"), Browsable(true), Description("Indicates expand part line color.")]
        public Color GripLightColor
        {
            get => 
                this.GetColor(this.m_GripLightColor, this.m_GripLightColorSchemePart);
            set
            {
                if ((this.m_GripLightColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.GripLightColorSchemePart = eColorSchemePart.None;
                }
                this.m_GripLightColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart GripLightColorSchemePart
        {
            get => 
                this.m_GripLightColorSchemePart;
            set
            {
                this.m_GripLightColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Category("Colors"), Description("Gets or sets the background color for UI element when mouse is over the element."), Browsable(true)]
        public Color HotBackColor
        {
            get => 
                this.GetColor(this.m_HotBackColor, this.m_HotBackColorSchemePart);
            set
            {
                if ((this.m_HotBackColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.HotBackColorSchemePart = eColorSchemePart.None;
                }
                this.m_HotBackColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart HotBackColorSchemePart
        {
            get => 
                this.m_HotBackColorSchemePart;
            set
            {
                this.m_HotBackColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(true), Category("Colors"), Description("Gets or sets the target gradient background color for UI element when mouse is over the element.")]
        public Color HotBackColor2
        {
            get => 
                this.GetColor(this.m_HotBackColor2, this.m_HotBackColor2SchemePart);
            set
            {
                if ((this.m_HotBackColor2SchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.HotBackColor2SchemePart = eColorSchemePart.None;
                }
                this.m_HotBackColor2 = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart HotBackColor2SchemePart
        {
            get => 
                this.m_HotBackColor2SchemePart;
            set
            {
                this.m_HotBackColor2SchemePart = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(0), Category("Background"), Description("Gets or sets the background gradient angle when mouse is over the element."), Browsable(true)]
        public int HotBackColorGradientAngle
        {
            get => 
                this.m_HotBackColorGradientAngle;
            set
            {
                if (this.m_HotBackColorGradientAngle != value)
                {
                    this.m_HotBackColorGradientAngle = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Description("Indicates expand part fill color when mouse is over the element."), Category("Colors"), Browsable(true)]
        public Color HotExpandFillColor
        {
            get => 
                this.GetColor(this.m_HotExpandFillColor, this.m_HotExpandFillColorSchemePart);
            set
            {
                if ((this.m_HotExpandFillColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.HotExpandFillColorSchemePart = eColorSchemePart.None;
                }
                this.m_HotExpandFillColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart HotExpandFillColorSchemePart
        {
            get => 
                this.m_HotExpandFillColorSchemePart;
            set
            {
                this.m_HotExpandFillColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Description("Indicates expand part line color when mouse is over the element."), Browsable(true), Category("Colors")]
        public Color HotExpandLineColor
        {
            get => 
                this.GetColor(this.m_HotExpandLineColor, this.m_HotExpandLineColorSchemePart);
            set
            {
                if ((this.m_HotExpandLineColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.HotExpandLineColorSchemePart = eColorSchemePart.None;
                }
                this.m_HotExpandLineColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart HotExpandLineColorSchemePart
        {
            get => 
                this.m_HotExpandLineColorSchemePart;
            set
            {
                this.m_HotExpandLineColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Description("Indicates expand part line color when mouse is over the element."), Category("Colors"), Browsable(true)]
        public Color HotGripDarkColor
        {
            get => 
                this.GetColor(this.m_HotGripDarkColor, this.m_HotGripDarkColorSchemePart);
            set
            {
                if ((this.m_HotGripDarkColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.HotGripDarkColorSchemePart = eColorSchemePart.None;
                }
                this.m_HotGripDarkColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart HotGripDarkColorSchemePart
        {
            get => 
                this.m_HotGripDarkColorSchemePart;
            set
            {
                this.m_HotGripDarkColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Description("Indicates grip part light color when mouse is over the element."), Browsable(true), Category("Colors")]
        public Color HotGripLightColor
        {
            get => 
                this.GetColor(this.m_HotGripLightColor, this.m_HotGripLightColorSchemePart);
            set
            {
                if ((this.m_HotGripLightColorSchemePart != eColorSchemePart.None) && !value.IsEmpty)
                {
                    this.HotGripLightColorSchemePart = eColorSchemePart.None;
                }
                this.m_HotGripLightColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public eColorSchemePart HotGripLightColorSchemePart
        {
            get => 
                this.m_HotGripLightColorSchemePart;
            set
            {
                this.m_HotGripLightColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        bool IMessageHandlerClient.IsModal
        {
            get
            {
                Form form = base.FindForm();
                return ((form != null) && form.Modal);
            }
        }
    }
}

