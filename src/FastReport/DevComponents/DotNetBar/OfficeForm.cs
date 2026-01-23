namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Threading;
    using System.Windows.Forms;

    public class OfficeForm : RibbonForm
    {
        private int m_BorderWidth = 2;
        private int m_CornerSize = 5;
        private GenericItemContainer m_Caption;
        private ColorScheme m_ColorScheme;
        private LabelItem m_TitleLabel;
        private SystemCaptionItem m_SystemIcon;
        private SystemCaptionItem m_SystemButtons;
        private System.Windows.Forms.Timer m_MouseTimer;
        private Font m_CaptionFont;
        private string m_TitleText = "";
        private MarkupLinkClickEventHandler TitleTextMarkupLinkClick;
        private bool _WasMdiChild;
        private bool _UpdateFromGlassStateOnHandleCreated;
        private BufferedBitmap m_CashedCaptionBitmap;
        private Point m_CashedCaptionBitmapLocation = Point.Empty;
        private System.Windows.Forms.Timer _CaptionNCMouseTimer;
        private DateTime _LastNCMouseMove = DateTime.MinValue;
        private bool _CaptionNCMouseInside;
        private bool _IsActive;
        private System.Windows.Forms.Timer m_HoverTimer;
        private Point _NcMouseDownPoint = Point.Empty;
        private bool _HideMdiSystemMenu = true;
        private MDIClientMsgHandler _MdiHandler;
        private bool m_AntiAlias = true;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode = eRenderMode.Global;

        public event MarkupLinkClickEventHandler TitleTextMarkupLinkClick
        {
            add
            {
                MarkupLinkClickEventHandler titleTextMarkupLinkClick = this.TitleTextMarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = titleTextMarkupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand + value;
                    titleTextMarkupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.TitleTextMarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(titleTextMarkupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MarkupLinkClickEventHandler titleTextMarkupLinkClick = this.TitleTextMarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = titleTextMarkupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand - value;
                    titleTextMarkupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.TitleTextMarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(titleTextMarkupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public OfficeForm()
        {
            BaseRenderer renderer = GlobalManager.Renderer;
            this.m_BorderWidth = SystemInformation.Border3DSize.Width + NativeFunctions.BorderMultiplierFactor;
            base.DockPadding.All = 0;
            this.m_Caption = new GenericItemContainer();
            this.m_Caption.GlobalItem = false;
            this.m_Caption.ContainerControl = this;
            this.m_Caption.WrapItems = false;
            this.m_Caption.EventHeight = false;
            this.m_Caption.UseMoreItemsButton = false;
            this.m_Caption.Stretch = true;
            this.m_Caption.Displayed = true;
            this.m_Caption.SystemContainer = true;
            this.m_Caption.PaddingTop = 0;
            this.m_Caption.PaddingBottom = 0;
            this.m_Caption.PaddingLeft = 2;
            this.m_Caption.ItemSpacing = 1;
            this.m_Caption.SetOwner(this);
            this.m_Caption.Style = eDotNetBarStyle.StyleManagerControlled;
            this.m_Caption.ToolbarItemsAlign = eContainerVerticalAlignment.Top;
            this.m_SystemIcon = new SystemCaptionItem();
            this.m_SystemIcon.GlobalItem = false;
            this.m_SystemIcon.Enabled = false;
            this.m_Caption.SubItems.Add(this.m_SystemIcon);
            this.m_SystemIcon.IsSystemIcon = true;
            this.m_SystemIcon.Icon = this.Icon;
            this.m_TitleLabel = this.CreateTitleLabel();
            this.m_Caption.SubItems.Add(this.m_TitleLabel);
            this.CreateAdditionalCaptionItems(this.m_Caption);
            this.m_SystemButtons = new SystemCaptionItem();
            this.m_SystemButtons.GlobalItem = false;
            this.m_SystemButtons.Click += new EventHandler(this.SystemButtons_Click);
            this.m_SystemButtons.MouseEnter += new EventHandler(this.SystemButtons_MouseEnter);
            this.m_Caption.SubItems.Add(this.m_SystemButtons);
        }

        protected override void AdjustBounds(ref int width, ref int height, BoundsSpecified specified)
        {
        }

        private void CleanupMdiClientHandler()
        {
            if (this._MdiHandler != null)
            {
                this._MdiHandler.MdiSetMenu -= new EventHandler(this.OnMdiSetMenu);
                this._MdiHandler.ReleaseHandle();
                this._MdiHandler = null;
            }
        }

        protected virtual void CreateAdditionalCaptionItems(GenericItemContainer captionContainer)
        {
        }

        private void CreateCashedCaptionBitmap()
        {
            if (this.m_CashedCaptionBitmap != null)
            {
                this.m_CashedCaptionBitmap.Dispose();
                this.m_CashedCaptionBitmap = null;
            }
            if ((this.m_Caption.DisplayRectangle.Width > 0) && ((this.m_Caption.DisplayRectangle.Height > 0) && (base.IsHandleCreated && !base.IsDisposed)))
            {
                IntPtr windowDC = WinApi.GetWindowDC(base.Handle);
                try
                {
                    this.m_CashedCaptionBitmap = new BufferedBitmap(windowDC, new Rectangle(this.m_CashedCaptionBitmapLocation.X, this.m_CashedCaptionBitmapLocation.Y, this.m_Caption.DisplayRectangle.Width, this.m_Caption.DisplayRectangle.Height));
                }
                finally
                {
                    WinApi.ReleaseDC(base.Handle, windowDC);
                }
                this.PaintFormCaptionTo(this.m_CashedCaptionBitmap.Graphics);
            }
        }

        protected virtual LabelItem CreateTitleLabel()
        {
            LabelItem item = new LabelItem {
                GlobalItem = false,
                Font = SystemFonts.CaptionFont,
                Stretch = true,
                TextLineAlignment = StringAlignment.Center,
                Text = this.Text,
                PaddingLeft = 3,
                PaddingRight = 3
            };
            item.MarkupLinkClick += new MarkupLinkClickEventHandler(this.TitleLabelMarkupLinkClick);
            return item;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.CleanupMdiClientHandler();
                this.StopCaptionNCMouseTimer();
                this.m_SystemButtons.Click -= new EventHandler(this.SystemButtons_Click);
                this.m_SystemButtons.MouseEnter -= new EventHandler(this.SystemButtons_MouseEnter);
                this.m_TitleLabel.MarkupLinkClick -= new MarkupLinkClickEventHandler(this.TitleLabelMarkupLinkClick);
                this.m_Caption.Dispose();
            }
            base.Dispose(disposing);
        }

        private void DrawCashedCaptionBitmap()
        {
            if (this.m_CashedCaptionBitmap != null)
            {
                IntPtr windowDC = WinApi.GetWindowDC(base.Handle);
                using (Graphics graphics = Graphics.FromHdc(windowDC))
                {
                    this.m_CashedCaptionBitmap.Render(graphics);
                }
                WinApi.ReleaseDC(base.Handle, windowDC);
                this.m_CashedCaptionBitmap.Dispose();
                this.m_CashedCaptionBitmap = null;
            }
        }

        protected override Rectangle GetClientRectangle(Rectangle rect)
        {
            NonClientInfo nonClientInfo = base.GetNonClientInfo();
            return (((base.WindowState != FormWindowState.Minimized) || !base.IsMdiChild) ? new Rectangle(rect.X + nonClientInfo.LeftBorder, rect.Y + nonClientInfo.CaptionTotalHeight, rect.Width - (nonClientInfo.LeftBorder + nonClientInfo.RightBorder), rect.Height - (nonClientInfo.CaptionTotalHeight + nonClientInfo.BottomBorder)) : new Rectangle(rect.X + nonClientInfo.LeftBorder, rect.Y + nonClientInfo.CaptionTotalHeight, rect.Width - (nonClientInfo.LeftBorder + nonClientInfo.RightBorder), 0));
        }

        protected virtual ColorScheme GetColorScheme() => 
            (this.m_ColorScheme != null) ? this.m_ColorScheme : (!(GlobalManager.Renderer is Office2007Renderer) ? new ColorScheme(eDotNetBarStyle.Office2007) : ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors);

        protected override GraphicsPath GetFormPath(Rectangle bounds)
        {
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = bounds;
            if ((base.TopLeftCornerSize == 0) && (base.TopRightCornerSize == 0))
            {
                path.AddRectangle(rect);
                return path;
            }
            ArcData data = ElementStyleDisplay.GetCornerArc(rect, this.m_CornerSize, eCornerArc.TopLeft);
            path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            data = ElementStyleDisplay.GetCornerArc(rect, this.m_CornerSize, eCornerArc.TopRight);
            path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            path.AddLine(rect.Right, rect.Bottom - 3, rect.Right, rect.Bottom);
            path.AddLine(rect.Right, rect.Bottom, rect.Right - 3, rect.Bottom);
            path.AddLine(rect.X + 3, rect.Bottom, rect.X, rect.Bottom);
            path.AddLine(rect.X, rect.Bottom, rect.X, rect.Bottom - 3);
            path.CloseAllFigures();
            return path;
        }

        protected virtual Rectangle GetInnerFormBounds()
        {
            Rectangle rectangle = new Rectangle(1, 1, base.Width - 3, base.Height - 1);
            if (this.RightToLeftLayout)
            {
                rectangle = new Rectangle(1, 1, base.Width - 2, base.Height - 1);
            }
            return rectangle;
        }

        private ItemPaintArgs GetItemPaintArgs(Graphics g) => 
            new ItemPaintArgs(null, this, g, this.GetColorScheme()) { Renderer = this.GetRenderer() };

        private unsafe Point GetMousePosition()
        {
            if (base.IsDisposed)
            {
                return Point.Empty;
            }
            Point point = base.PointToClient(Control.MousePosition);
            Point* pointPtr1 = &point;
            pointPtr1.X += this.m_BorderWidth;
            Point* pointPtr2 = &point;
            pointPtr2.Y += this.m_Caption.HeightInternal;
            return point;
        }

        public virtual BaseRenderer GetRenderer()
        {
            if ((this.m_RenderMode == eRenderMode.Global) && (GlobalManager.Renderer != null))
            {
                return GlobalManager.Renderer;
            }
            if ((this.m_RenderMode != eRenderMode.Custom) || (this.m_Renderer == null))
            {
                this.m_DefaultRenderer ??= new Office2007Renderer();
            }
            return this.m_Renderer;
        }

        private void HoverTimer_Tick(object sender, EventArgs e)
        {
            this.m_HoverTimer.Stop();
            if ((this.m_SystemIcon != null) && ((this.m_SystemIcon.Tooltip != "") && ((this.m_Caption != null) && ReferenceEquals(this.m_Caption.HotSubItem, this.m_SystemIcon))))
            {
                this.m_Caption.InternalMouseHover();
            }
            this.StopHoverTimer();
        }

        public void InvalidateNonClient(bool invalidateForm)
        {
            if (BarFunctions.IsHandleValid(this))
            {
                NativeFunctions.RECT lprcUpdate = new NativeFunctions.RECT(0, 0, base.Width, this.m_Caption.HeightInternal);
                if (invalidateForm)
                {
                    lprcUpdate = new NativeFunctions.RECT(0, 0, base.Width, base.Height);
                }
                NativeFunctions.RedrawWindow(base.Handle, ref lprcUpdate, IntPtr.Zero, 0x401);
            }
        }

        protected override bool IsCustomFormStyleEnabled() => 
            base.IsCustomFormStyleEnabled() && (!WinApi.IsGlassEnabled || (!this.EnableGlass || (base.DesignMode || base.IsMdiChild)));

        private void MdiChildResize(object sender, EventArgs e)
        {
            base.InvokeDelayed(() => this.UpdateFormText());
        }

        private void MdiClientControlAdded(object sender, ControlEventArgs e)
        {
            e.Control.Resize += new EventHandler(this.MdiChildResize);
        }

        private void MdiClientControlRemoved(object sender, ControlEventArgs e)
        {
            e.Control.Resize -= new EventHandler(this.MdiChildResize);
        }

        private void MdiClientHandleCreated(object sender, EventArgs e)
        {
            this.SubclassMdiClient((MdiClient) sender);
        }

        private void MouseTimer_Tick(object sender, EventArgs e)
        {
            Point mousePosition = this.GetMousePosition();
            if ((this.m_SystemButtons != null) && !this.m_SystemButtons.DisplayRectangle.Contains(mousePosition))
            {
                this.m_MouseTimer.Enabled = false;
                this.StopMouseTimer();
                this.m_SystemButtons.InternalMouseLeave();
            }
        }

        private void NCMouseTimerTick(object sender, EventArgs e)
        {
            if (!this.m_Caption.Bounds.Contains(this.GetMousePosition()))
            {
                this.CaptionNCMouseInside = false;
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            this._IsActive = true;
            base.OnActivated(e);
        }

        private void OnCaptionFontChanged()
        {
            if (this.m_TitleLabel != null)
            {
                this.m_TitleLabel.Font = (this.m_CaptionFont == null) ? SystemFonts.CaptionFont : this.m_CaptionFont;
                base.Invalidate(this.m_Caption.DisplayRectangle);
            }
            this.InvalidateNonClient(false);
        }

        protected override void OnClosed(EventArgs e)
        {
            this.StopMouseTimer();
            base.OnClosed(e);
        }

        protected virtual void OnCloseEnabledChanged()
        {
            if (BarFunctions.IsHandleValid(this))
            {
                IntPtr systemMenu = NativeFunctions.GetSystemMenu(base.Handle, false);
                uint uEnable = 0;
                uEnable = !this.CloseEnabled ? 1 : 0xfffffffe;
                WinApi.EnableMenuItem(systemMenu, 0xf060, uEnable);
            }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            if (e.Control is MdiClient)
            {
                e.Control.ControlRemoved += new ControlEventHandler(this.MdiClientControlRemoved);
                e.Control.ControlAdded += new ControlEventHandler(this.MdiClientControlAdded);
                e.Control.HandleCreated += new EventHandler(this.MdiClientHandleCreated);
                this.SetupMdiClientHandler((MdiClient) e.Control);
            }
            base.OnControlAdded(e);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            if (e.Control is MdiClient)
            {
                e.Control.ControlRemoved -= new ControlEventHandler(this.MdiClientControlRemoved);
                e.Control.ControlAdded -= new ControlEventHandler(this.MdiClientControlAdded);
                e.Control.HandleCreated -= new EventHandler(this.MdiClientHandleCreated);
                this.CleanupMdiClientHandler();
            }
            base.OnControlRemoved(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            this._IsActive = false;
            base.OnDeactivate(e);
            this.StopMouseTimer();
            this.m_Caption.InternalMouseLeave();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            this.InvalidateNonClient(false);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            this.UpdateSystemButton();
            if (this._UpdateFromGlassStateOnHandleCreated)
            {
                this._UpdateFromGlassStateOnHandleCreated = false;
                base.UpdateFormGlassState();
            }
            base.OnHandleCreated(e);
        }

        protected override void OnMdiChildActivate(EventArgs e)
        {
            this.UpdateFormText();
            base.OnMdiChildActivate(e);
        }

        private void OnMdiSetMenu(object sender, EventArgs e)
        {
            MDIClientMsgHandler handler = sender as MDIClientMsgHandler;
            if (this._HideMdiSystemMenu)
            {
                handler.EatMessage = true;
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            this.m_Caption.InternalMouseLeave();
            base.OnMouseLeave(e);
        }

        protected override void OnParentChanged(EventArgs e)
        {
            if (this.EnableGlass && WinApi.IsGlassEnabled)
            {
                if (base.IsHandleCreated)
                {
                    base.UpdateFormGlassState();
                }
                else if (this._WasMdiChild)
                {
                    this._UpdateFromGlassStateOnHandleCreated = true;
                }
            }
            this._WasMdiChild = base.IsMdiChild;
        }

        protected override void OnRenderFormIconChanged(bool oldValue, bool newValue)
        {
            this.UpdateSystemButton();
            base.OnRenderFormIconChanged(oldValue, newValue);
        }

        protected override void OnRenderFormTextChanged(bool oldValue, bool newValue)
        {
            this.UpdateSystemButton();
            base.OnRenderFormTextChanged(oldValue, newValue);
        }

        protected override void OnResize(EventArgs e)
        {
            this.RecalcSize();
            base.OnResize(e);
        }

        protected override void OnStyleChanged(EventArgs e)
        {
            this.UpdateSystemButton();
            this.InvalidateNonClient(false);
            base.OnStyleChanged(e);
        }

        protected override void OnSystemColorsChanged(EventArgs e)
        {
            this.OnCaptionFontChanged();
            base.OnSystemColorsChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            this.UpdateFormText();
        }

        protected virtual void OnTitleTextMarkupLinkClick(MarkupLinkClickEventArgs e)
        {
            MarkupLinkClickEventHandler titleTextMarkupLinkClick = this.TitleTextMarkupLinkClick;
            if (titleTextMarkupLinkClick != null)
            {
                titleTextMarkupLinkClick(this, e);
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if (!base.Visible)
            {
                this.StopMouseTimer();
                this.StopCaptionNCMouseTimer();
            }
            base.OnVisibleChanged(e);
        }

        private void PaintFormCaptionTo(Graphics g)
        {
            ItemPaintArgs itemPaintArgs = this.GetItemPaintArgs(g);
            SmoothingMode smoothingMode = g.SmoothingMode;
            TextRenderingHint textRenderingHint = g.TextRenderingHint;
            if (this.m_AntiAlias)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
            }
            if (itemPaintArgs.Renderer != null)
            {
                if (itemPaintArgs.Renderer is Office2007Renderer)
                {
                    this.m_TitleLabel.ForeColor = !base.NonClientActive ? ((Office2007Renderer) itemPaintArgs.Renderer).ColorTable.Form.Inactive.CaptionText : ((Office2007Renderer) itemPaintArgs.Renderer).ColorTable.Form.Active.CaptionText;
                }
                itemPaintArgs.Renderer.DrawFormCaptionBackground(new FormCaptionRendererEventArgs(g, this.m_Caption.DisplayRectangle, this));
            }
            this.PaintNonClientBackgroundImage(g, base.ClientRectangle);
            this.m_Caption.Paint(itemPaintArgs);
            g.SmoothingMode = smoothingMode;
        }

        protected virtual void PaintNonClientArea(Graphics g)
        {
            NonClientInfo nonClientInfo = base.GetNonClientInfo();
            this.PaintFormBorder(g, nonClientInfo.LeftBorder);
            Rectangle innerFormBounds = this.GetInnerFormBounds();
            if (this.m_CornerSize > 1)
            {
                this.m_CornerSize--;
            }
            using (GraphicsPath path = this.GetFormPath(innerFormBounds))
            {
                if (this.m_CornerSize > 0)
                {
                    this.m_CornerSize++;
                }
                Region region = new Region();
                region.MakeEmpty();
                region.Union(path);
                path.Widen(SystemPens.Control);
                Region region1 = new Region(path);
                region.Union(path);
                g.SetClip(region, CombineMode.Replace);
                this.PaintFormCaptionTo(g);
            }
            g.ResetClip();
        }

        protected virtual void PaintNonClientAreaBuffered()
        {
            IntPtr windowDC = WinApi.GetWindowDC(base.Handle);
            try
            {
                using (Graphics graphics = Graphics.FromHdc(windowDC))
                {
                    this.PaintNonClientAreaBuffered(graphics);
                }
            }
            finally
            {
                WinApi.ReleaseDC(base.Handle, windowDC);
            }
        }

        protected virtual void PaintNonClientAreaBuffered(Graphics targetGraphics)
        {
            using (BufferedBitmap bitmap = new BufferedBitmap(targetGraphics, new Rectangle(0, 0, base.Width, base.Height)))
            {
                bitmap.Graphics.SetClip(this.GetClientRectangle(new Rectangle(0, 0, base.Width, base.Height)), CombineMode.Exclude);
                this.PaintNonClientArea(bitmap.Graphics);
                bitmap.Render(targetGraphics, this.GetClientRectangle(new Rectangle(0, 0, base.Width, base.Height)));
            }
        }

        internal void RecalcSize()
        {
            if (base.IsHandleCreated)
            {
                if (this.m_Caption != null)
                {
                    NonClientInfo nonClientInfo = base.GetNonClientInfo();
                    this.m_Caption.LeftInternal = 1;
                    this.m_Caption.TopInternal = 0;
                    this.m_Caption.PaddingLeft = nonClientInfo.LeftBorder;
                    this.m_Caption.PaddingRight = nonClientInfo.RightBorder;
                    this.m_Caption.PaddingTop = nonClientInfo.BottomBorder;
                    this.m_Caption.WidthInternal = base.Width - 1;
                    this.m_Caption.HeightInternal = nonClientInfo.CaptionTotalHeight - (nonClientInfo.BottomBorder / 2);
                    this.m_Caption.IsRightToLeft = this.RightToLeft == RightToLeft.Yes;
                    this.m_Caption.OverflowEnabled = false;
                    if (this.m_TitleLabel != null)
                    {
                        this.m_TitleLabel.Height = (this.m_Caption.HeightInternal - nonClientInfo.BottomBorder) - 2;
                        this.m_TitleLabel.Width = (this.m_TitleText == "") ? 0x10 : 0;
                        this.m_TitleLabel.TextLineAlignment = StringAlignment.Center;
                    }
                    this.m_Caption.RecalcSize();
                    this.m_Caption.HeightInternal = nonClientInfo.CaptionTotalHeight;
                    if (this.m_SystemIcon != null)
                    {
                        this.m_SystemIcon.TopInternal += ((this.m_Caption.HeightInternal - this.m_SystemIcon.HeightInternal) - (nonClientInfo.BottomBorder * 2)) / 2;
                    }
                    if (base.FormBorderStyle != FormBorderStyle.FixedSingle)
                    {
                        this.m_SystemButtons.TopInternal -= 2;
                    }
                }
                if ((base.WindowState != FormWindowState.Maximized) && (base.WindowState != FormWindowState.Minimized))
                {
                    this.m_SystemButtons.RestoreEnabled = false;
                }
                else
                {
                    this.m_SystemButtons.RestoreEnabled = true;
                }
            }
        }

        protected override Rectangle ReduceDisplayRectangle(Rectangle r) => 
            r;

        protected override bool SetClientSizeCoreCustom(int x, int y)
        {
            base.TrackSetBoundsCore = true;
            this.AdjustBounds(ref x, ref y);
            return true;
        }

        private void SetupHoverTimer()
        {
            if (this.m_HoverTimer != null)
            {
                this.m_HoverTimer.Stop();
                this.m_HoverTimer.Start();
            }
            else
            {
                this.m_HoverTimer = new System.Windows.Forms.Timer();
                this.m_HoverTimer.Interval = Math.Max(500, SystemInformation.MouseHoverTime);
                this.m_HoverTimer.Tick += new EventHandler(this.HoverTimer_Tick);
                this.m_HoverTimer.Start();
            }
        }

        private void SetupMdiClientHandler(MdiClient mdiClient)
        {
            if (mdiClient.IsHandleCreated)
            {
                this.SubclassMdiClient(mdiClient);
            }
        }

        private void SetupMouseTimer()
        {
            this.m_MouseTimer = new System.Windows.Forms.Timer();
            this.m_MouseTimer.Interval = 200;
            this.m_MouseTimer.Tick += new EventHandler(this.MouseTimer_Tick);
            this.m_MouseTimer.Start();
        }

        private void StartCaptionNCMouseTimer()
        {
            if (this._CaptionNCMouseTimer == null)
            {
                this._CaptionNCMouseTimer = new System.Windows.Forms.Timer();
                this._CaptionNCMouseTimer.Interval = 300;
                this._CaptionNCMouseTimer.Tick += new EventHandler(this.NCMouseTimerTick);
                this._CaptionNCMouseTimer.Start();
            }
        }

        private void StopCaptionNCMouseTimer()
        {
            System.Windows.Forms.Timer timer = this._CaptionNCMouseTimer;
            this._CaptionNCMouseTimer = null;
            if (timer != null)
            {
                timer.Stop();
                timer.Tick -= new EventHandler(this.NCMouseTimerTick);
                timer.Dispose();
            }
        }

        private void StopHoverTimer()
        {
            System.Windows.Forms.Timer hoverTimer = this.m_HoverTimer;
            if (this.m_HoverTimer != null)
            {
                this.m_HoverTimer = null;
                hoverTimer.Stop();
                hoverTimer.Tick -= new EventHandler(this.HoverTimer_Tick);
            }
        }

        private void StopMouseTimer()
        {
            if (this.m_MouseTimer != null)
            {
                this.m_MouseTimer.Enabled = false;
                this.m_MouseTimer.Tick -= new EventHandler(this.MouseTimer_Tick);
                this.m_MouseTimer.Dispose();
                this.m_MouseTimer = null;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            base.StyleManagerStyleChanged(newStyle);
            this.InvalidateNonClient(true);
        }

        private void SubclassMdiClient(MdiClient client)
        {
            this.CleanupMdiClientHandler();
            this._MdiHandler = new MDIClientMsgHandler();
            this._MdiHandler.MdiSetMenu += new EventHandler(this.OnMdiSetMenu);
            this._MdiHandler.AssignHandle(client.Handle);
        }

        private void SystemButtons_Click(object sender, EventArgs e)
        {
            SystemCaptionItem item = sender as SystemCaptionItem;
            Form form = this;
            if (item.MouseDownButton == SystemButton.Minimize)
            {
                NativeFunctions.PostMessage(form.Handle, 0x112, 0xf020, 0);
                this.m_Caption.InternalMouseLeave();
            }
            else if (item.MouseDownButton == SystemButton.Maximize)
            {
                NativeFunctions.PostMessage(form.Handle, 0x112, 0xf030, 0);
                this.m_Caption.InternalMouseLeave();
            }
            else if (item.MouseDownButton == SystemButton.Restore)
            {
                NativeFunctions.PostMessage(form.Handle, 0x112, 0xf120, 0);
                this.m_Caption.InternalMouseLeave();
            }
            else if (item.MouseDownButton == SystemButton.Close)
            {
                NativeFunctions.PostMessage(form.Handle, 0x112, 0xf060, 0);
                this.m_Caption.InternalMouseLeave();
            }
            else if (item.MouseDownButton == SystemButton.Help)
            {
                NativeFunctions.PostMessage(form.Handle, 0x112, 0xf180, 0);
                this.m_Caption.InternalMouseLeave();
            }
        }

        private void SystemButtons_MouseEnter(object sender, EventArgs e)
        {
            if (this.m_MouseTimer == null)
            {
                this.SetupMouseTimer();
            }
        }

        private void TitleLabelMarkupLinkClick(object sender, MarkupLinkClickEventArgs e)
        {
            this.OnTitleTextMarkupLinkClick(e);
        }

        public void UpdateFormText()
        {
            bool flag = false;
            if ((this.m_TitleLabel != null) && (this.m_TitleText == ""))
            {
                flag = this.m_TitleLabel.Text != this.Text;
                this.m_TitleLabel.Text = this.Text;
            }
            if (flag)
            {
                if (base.IsMdiChild && (base.MdiParent is RibbonForm))
                {
                    ((RibbonForm) base.MdiParent).InvalidateRibbonCaption();
                }
                this.InvalidateNonClient(false);
            }
        }

        private void UpdateSystemButton()
        {
            if (this.m_SystemButtons != null)
            {
                this.m_SystemButtons.MinimizeVisible = base.MinimizeBox;
                this.m_SystemButtons.RestoreMaximizeVisible = base.MaximizeBox;
                this.m_SystemButtons.Visible = base.ControlBox;
                this.m_SystemIcon.Visible = base.ControlBox;
                this.m_SystemButtons.HelpVisible = base.HelpButton;
            }
            if (this.m_SystemIcon != null)
            {
                this.m_SystemIcon.Visible = base.ShowIcon && base.RenderFormIcon;
            }
            if (base.FormBorderStyle == FormBorderStyle.FixedDialog)
            {
                this.m_SystemIcon.Visible = false;
            }
            if (this.m_TitleLabel != null)
            {
                this.m_TitleLabel.IsRendered = base.RenderFormText;
            }
            if (base.IsHandleCreated)
            {
                this.RecalcSize();
            }
        }

        protected override bool WindowsMessageDwmCompositionChanged(ref Message m)
        {
            bool flag = base.WindowsMessageDwmCompositionChanged(ref m);
            this.UpdateFormControlStyle();
            return flag;
        }

        protected override bool WindowsMessageNCActivate(ref Message m)
        {
            if (m.WParam != IntPtr.Zero)
            {
                base.NonClientActive = true;
            }
            else
            {
                base.NonClientActive = false;
                this._LastNCMouseMove = DateTime.MinValue;
            }
            this.CreateCashedCaptionBitmap();
            this.BaseWndProc(ref m);
            this.DrawCashedCaptionBitmap();
            if (base.NonClientPaintEnabled)
            {
                this.PaintNonClientAreaBuffered();
                this.Redraw();
            }
            return false;
        }

        protected override bool WindowsMessageNCCalcSize(ref Message m)
        {
            if (this.m_SystemButtons != null)
            {
                this.m_SystemButtons.ToolWindowButtons = (base.FormBorderStyle == FormBorderStyle.FixedToolWindow) || (base.FormBorderStyle == FormBorderStyle.SizableToolWindow);
            }
            return true;
        }

        protected override unsafe bool WindowsMessageNCHitTest(ref Message m)
        {
            int x = WinApi.LOWORD(m.LParam);
            Point pt = base.PointToClient(new Point(x, WinApi.HIWORD(m.LParam)));
            Point* pointPtr1 = &pt;
            pointPtr1.X += this.m_BorderWidth;
            Point* pointPtr2 = &pt;
            pointPtr2.Y += this.m_BorderWidth + SystemInformation.CaptionHeight;
            int borderWidth = this.m_BorderWidth;
            int num4 = 2;
            if (this.IsSizable)
            {
                if (this.RightToLeftLayout && (this.RightToLeft == RightToLeft.Yes))
                {
                    Rectangle rectangle = new Rectangle(base.Width - (this.m_CornerSize + num4), 0, this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle.Contains(pt))
                    {
                        m.Result = new IntPtr(13);
                        return false;
                    }
                    rectangle = new Rectangle(0, 0, this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle.Contains(pt))
                    {
                        m.Result = new IntPtr(14);
                        return false;
                    }
                    rectangle = new Rectangle(base.Width - (this.m_CornerSize + num4), base.Height - (this.m_CornerSize + num4), this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle.Contains(pt))
                    {
                        m.Result = new IntPtr(0x10);
                        return false;
                    }
                    rectangle = new Rectangle(0, base.Height - (this.m_CornerSize + num4), this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle.Contains(pt))
                    {
                        m.Result = new IntPtr(0x11);
                        return false;
                    }
                    rectangle = new Rectangle(base.Width - borderWidth, 0, borderWidth, base.Height);
                    if (rectangle.Contains(pt))
                    {
                        m.Result = new IntPtr(10);
                        return false;
                    }
                    rectangle = new Rectangle(0, 0, borderWidth, base.Height);
                    if (rectangle.Contains(pt))
                    {
                        m.Result = new IntPtr(11);
                        return false;
                    }
                }
                else
                {
                    Rectangle rectangle2 = new Rectangle(0, 0, this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(13);
                        return false;
                    }
                    rectangle2 = new Rectangle(base.Width - (this.m_CornerSize + num4), 0, this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(14);
                        return false;
                    }
                    rectangle2 = new Rectangle(0, base.Height - this.m_CornerSize, this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(0x10);
                        return false;
                    }
                    rectangle2 = new Rectangle(base.Width - this.m_CornerSize, base.Height - this.m_CornerSize, this.m_CornerSize + num4, this.m_CornerSize + num4);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(0x11);
                        return false;
                    }
                    rectangle2 = new Rectangle(0, 0, base.Width, borderWidth);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(12);
                        return false;
                    }
                    rectangle2 = new Rectangle(0, base.Height - borderWidth, base.Width, borderWidth);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(15);
                        return false;
                    }
                    rectangle2 = new Rectangle(0, 0, borderWidth, base.Height);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(10);
                        return false;
                    }
                    rectangle2 = new Rectangle(base.Width - borderWidth, 0, borderWidth, base.Height);
                    if (rectangle2.Contains(pt))
                    {
                        m.Result = new IntPtr(11);
                        return false;
                    }
                }
            }
            BaseItem objA = this.m_Caption.ItemAtLocation(pt.X, pt.Y);
            if (ReferenceEquals(objA, this.m_TitleLabel))
            {
                m.Result = new IntPtr(2);
                return false;
            }
            if (ReferenceEquals(objA, this.m_SystemIcon))
            {
                m.Result = new IntPtr(5);
                return false;
            }
            if (!ReferenceEquals(objA, this.m_SystemButtons))
            {
                if (!(objA is ButtonItem))
                {
                    return true;
                }
                m.Result = new IntPtr(0x13);
                return false;
            }
            SystemButton button = this.m_SystemButtons.GetButton(pt.X, pt.Y);
            if (button == SystemButton.Minimize)
            {
                m.Result = new IntPtr(8);
            }
            else if (button == SystemButton.Maximize)
            {
                m.Result = new IntPtr(9);
            }
            else if (button == SystemButton.Close)
            {
                m.Result = new IntPtr(20);
            }
            else if (button == SystemButton.Restore)
            {
                m.Result = new IntPtr(9);
            }
            else if (button == SystemButton.Help)
            {
                m.Result = new IntPtr(0x15);
            }
            return false;
        }

        protected override bool WindowsMessageNCLButtonDown(ref Message m)
        {
            int num = WinApi.ToInt(m.WParam);
            if ((num == 12) || (num == 14))
            {
                return true;
            }
            Point mousePosition = this.GetMousePosition();
            this._NcMouseDownPoint = mousePosition;
            this.m_Caption.InternalMouseDown(new MouseEventArgs(MouseButtons.Left, 0, mousePosition.X, mousePosition.Y, 0));
            BaseItem objA = this.m_Caption.ItemAtLocation(mousePosition.X, mousePosition.Y);
            if ((objA == null) || ((!ReferenceEquals(objA, this.m_SystemButtons) && !ReferenceEquals(objA, this.m_TitleLabel)) && ((mousePosition.X < this.m_SystemButtons.DisplayRectangle.X) || (mousePosition.X > this.m_SystemButtons.DisplayRectangle.Right))))
            {
                return true;
            }
            if (!base.NonClientActive)
            {
                base.Activate();
            }
            return false;
        }

        protected override bool WindowsMessageNCLButtonUp(ref Message m)
        {
            Point mousePosition = this.GetMousePosition();
            BaseItem objA = this.m_Caption.ItemAtLocation(mousePosition.X, mousePosition.Y);
            this.m_Caption.InternalMouseUp(new MouseEventArgs(MouseButtons.Left, 0, mousePosition.X, mousePosition.Y, 0));
            if ((mousePosition == this._NcMouseDownPoint) && !string.IsNullOrEmpty(this.TitleText))
            {
                this.m_Caption.InternalClick(MouseButtons.Left, mousePosition);
            }
            return !ReferenceEquals(objA, this.m_SystemButtons);
        }

        protected override bool WindowsMessageNCMouseLeave(ref Message m)
        {
            this.StopHoverTimer();
            this.m_Caption.InternalMouseLeave();
            this.CaptionNCMouseInside = false;
            return true;
        }

        protected override bool WindowsMessageNCMouseMove(ref Message m)
        {
            Point mousePosition = this.GetMousePosition();
            this.m_Caption.InternalMouseMove(new MouseEventArgs(Control.MouseButtons, 0, mousePosition.X, mousePosition.Y, 0));
            this.CaptionNCMouseInside = true;
            if ((this.m_SystemIcon.Tooltip != "") && ReferenceEquals(this.m_Caption.HotSubItem, this.m_SystemIcon))
            {
                this.SetupHoverTimer();
            }
            if (Control.MouseButtons == MouseButtons.Left)
            {
                BaseItem objA = this.m_Caption.ItemAtLocation(mousePosition.X, mousePosition.Y);
                if (ReferenceEquals(objA, this.m_TitleLabel) && ReferenceEquals(this.m_Caption.ItemAtLocation(this._NcMouseDownPoint.X, this._NcMouseDownPoint.Y), objA))
                {
                    if ((base.WindowState == FormWindowState.Normal) || ((base.WindowState == FormWindowState.Minimized) && base.IsMdiChild))
                    {
                        byte[] bytes = BitConverter.GetBytes(mousePosition.X);
                        byte[] buffer2 = BitConverter.GetBytes(mousePosition.Y);
                        int lParam = BitConverter.ToInt32(new byte[] { bytes[0], bytes[1], buffer2[0], buffer2[1] }, 0);
                        base.Capture = false;
                        PopupManager.CloseAllPopups();
                        NativeFunctions.SendMessage(base.Handle, 0x112, 0xf012, lParam);
                        return false;
                    }
                    if ((base.WindowState == FormWindowState.Maximized) && (BarFunctions.IsWindows7 && this._IsActive))
                    {
                        if (!(this._LastNCMouseMove != DateTime.MinValue))
                        {
                            this._LastNCMouseMove = DateTime.Now;
                        }
                        else if (DateTime.Now.Subtract(this._LastNCMouseMove).TotalSeconds > 0.0)
                        {
                            base.WindowState = FormWindowState.Normal;
                            this._LastNCMouseMove = DateTime.MinValue;
                        }
                    }
                }
            }
            return true;
        }

        protected override bool WindowsMessageNCPaint(ref Message m)
        {
            m.Result = IntPtr.Zero;
            if (base.IsHandleCreated && (!base.IsDisposed && ((base.Handle != IntPtr.Zero) && (base.EnableCustomStyle && base.NonClientPaintEnabled))))
            {
                this.PaintNonClientAreaBuffered();
            }
            return false;
        }

        protected override bool WindowsMessageSetIcon(ref Message m)
        {
            this.UpdateSystemButton();
            return base.WindowsMessageSetIcon(ref m);
        }

        [Category("Appearance"), Browsable(true), Description("Indicates text displayed in form caption instead of the Form.Text property."), DefaultValue(""), EditorBrowsable(EditorBrowsableState.Always), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string TitleText
        {
            get => 
                this.m_TitleText;
            set
            {
                value ??= "";
                this.m_TitleText = value;
                this.m_TitleLabel.Text = (value != "") ? value : this.Text;
                if (base.IsHandleCreated)
                {
                    this.RecalcSize();
                }
                this.InvalidateNonClient(false);
            }
        }

        [Browsable(true), DefaultValue((string) null), Category("Caption"), Description("Indicates font for the form caption text when CaptionVisible=true.")]
        public Font CaptionFont
        {
            get => 
                this.m_CaptionFont;
            set
            {
                this.m_CaptionFont = value;
                this.OnCaptionFontChanged();
            }
        }

        protected override bool EnableGlassExtend =>
            false;

        private bool CaptionNCMouseInside
        {
            get => 
                this._CaptionNCMouseInside;
            set
            {
                if (this._CaptionNCMouseInside != value)
                {
                    this._CaptionNCMouseInside = value;
                    if (!this._CaptionNCMouseInside)
                    {
                        this.StopCaptionNCMouseTimer();
                        this.m_Caption.InternalMouseLeave();
                    }
                    else
                    {
                        this.StartCaptionNCMouseTimer();
                    }
                }
            }
        }

        [Browsable(false), DefaultValue(true)]
        public bool HideMdiSystemMenu
        {
            get => 
                this._HideMdiSystemMenu;
            set => 
                this._HideMdiSystemMenu = value;
        }

        [Browsable(true)]
        public System.Drawing.Icon Icon
        {
            get => 
                base.Icon;
            set
            {
                base.Icon = value;
                this.m_SystemIcon.Icon = value;
                this.UpdateSystemButton();
            }
        }

        [DefaultValue(false), Browsable(false)]
        public override bool AutoScroll
        {
            get => 
                base.AutoScroll;
            set => 
                base.AutoScroll = value;
        }

        protected bool CloseEnabled
        {
            get => 
                this.m_SystemButtons.CloseEnabled;
            set
            {
                if (this.m_SystemButtons.CloseEnabled != value)
                {
                    this.m_SystemButtons.CloseEnabled = value;
                    this.OnCloseEnabledChanged();
                }
            }
        }

        [Category("Appearance"), Browsable(false), Description("Indicates the Office 2007 Renderer global Color Table."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eOffice2007ColorScheme Office2007ColorTable
        {
            get
            {
                Office2007Renderer renderer = this.GetRenderer() as Office2007Renderer;
                return ((renderer == null) ? eOffice2007ColorScheme.Blue : renderer.ColorTable.InitialColorScheme);
            }
            set => 
                RibbonPredefinedColorSchemes.ChangeOffice2007ColorTable(value);
        }

        protected override bool PaintClientBorder =>
            false;

        protected override bool PaintRibbonCaption =>
            false;

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting form caption.")]
        public bool CaptionAntiAlias
        {
            get => 
                this.m_AntiAlias;
            set
            {
                if (this.m_AntiAlias != value)
                {
                    this.m_AntiAlias = value;
                }
            }
        }

        [DefaultValue(1), Browsable(false)]
        public eRenderMode RenderMode
        {
            get => 
                this.m_RenderMode;
            set
            {
                if (this.m_RenderMode != value)
                {
                    this.m_RenderMode = value;
                    base.Invalidate(true);
                }
            }
        }

        [Browsable(false), DefaultValue((string) null)]
        public BaseRenderer Renderer
        {
            get => 
                this.m_Renderer;
            set => 
                this.m_Renderer = value;
        }

        [DefaultValue(""), Localizable(true), Description("Indicates tooltip for the form system icon."), Browsable(true)]
        public string IconTooltip
        {
            get => 
                this.m_SystemIcon.Tooltip;
            set => 
                this.m_SystemIcon.Tooltip = value;
        }
    }
}

