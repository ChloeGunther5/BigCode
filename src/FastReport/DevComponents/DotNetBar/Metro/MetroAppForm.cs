namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.Metro.ColorTables;
    using FastReport.DevComponents.DotNetBar.Metro.Rendering;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    public class MetroAppForm : Form
    {
        private const string SysMenuRestore = "restore";
        private const string SysMenuMove = "move";
        private const string SysMenuSize = "size";
        private const string SysMenuMinimize = "minimize";
        private const string SysMenuMaximize = "maximize";
        private const string SysMenuClose = "close";
        private const string SysMenu = "sysMenu";
        private ModalPanelBoundsEventHandler PrepareModalPanelBounds;
        private System.Windows.Forms.Padding GlassDefaultPadding = new System.Windows.Forms.Padding(1, 1, 1, 1);
        private System.Windows.Forms.Padding PlainDefaultPadding = new System.Windows.Forms.Padding(1, 1, 1, 1);
        private bool _PreRenderShell = true;
        private bool _ModalPanelBoundsExcludeStatusBar;
        private List<Control> _ModalPanels = new List<Control>();
        private List<long> _DisabledItemIds = new List<long>();
        private bool _IsGlassEnabled;
        private FastReport.DevComponents.DotNetBar.Metro.MetroShell _MetroTab;
        private bool _Sizable = true;
        private Thickness _BorderThickness = new Thickness();
        private BorderColors _BorderColor;
        private bool _IsActive;
        private bool _Minimized;
        private bool _Maximized;
        private bool _ChangingSize;
        private bool _TrackSetBoundsCore;
        private Thickness _FormResizeBorder = new Thickness(5.0);
        private bool _CloseBoxVisible = true;
        private ContextMenuBar _ContextMenuBar;
        private string _SystemMenuRestore = "Restore";
        private string _SystemMenuMove = "Move";
        private string _SystemMenuSize = "Size";
        private string _SystemMenuMinimize = "Minimize";
        private string _SystemMenuMaximize = "Maximize";
        private string _SystemMenuClose = "Close";

        [Description("Occurs before modal panel is shown and allows change of modal panel bounds.")]
        public event ModalPanelBoundsEventHandler PrepareModalPanelBounds
        {
            add
            {
                ModalPanelBoundsEventHandler prepareModalPanelBounds = this.PrepareModalPanelBounds;
                while (true)
                {
                    ModalPanelBoundsEventHandler comparand = prepareModalPanelBounds;
                    ModalPanelBoundsEventHandler handler3 = comparand + value;
                    prepareModalPanelBounds = Interlocked.CompareExchange<ModalPanelBoundsEventHandler>(ref this.PrepareModalPanelBounds, handler3, comparand);
                    if (ReferenceEquals(prepareModalPanelBounds, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ModalPanelBoundsEventHandler prepareModalPanelBounds = this.PrepareModalPanelBounds;
                while (true)
                {
                    ModalPanelBoundsEventHandler comparand = prepareModalPanelBounds;
                    ModalPanelBoundsEventHandler handler3 = comparand - value;
                    prepareModalPanelBounds = Interlocked.CompareExchange<ModalPanelBoundsEventHandler>(ref this.PrepareModalPanelBounds, handler3, comparand);
                    if (ReferenceEquals(prepareModalPanelBounds, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public MetroAppForm()
        {
            if (!StyleManager.IsMetro(StyleManager.Style))
            {
                StyleManager.Style = eStyle.Metro;
            }
            StyleManager.Register(this);
            this._IsGlassEnabled = WinApi.IsGlassEnabled;
            base.ControlBox = false;
            if (this._IsGlassEnabled)
            {
                base.Padding = this.GlassDefaultPadding;
            }
            else
            {
                base.Padding = this.PlainDefaultPadding;
            }
        }

        protected virtual void AdjustBounds(ref int width, ref int height)
        {
            this.AdjustBounds(ref width, ref height, BoundsSpecified.Size);
        }

        protected virtual void AdjustBounds(ref int width, ref int height, BoundsSpecified specified)
        {
            WinApi.RECT lpRect = new WinApi.RECT(0, 0, width, height);
            CreateParams createParams = this.CreateParams;
            WinApi.AdjustWindowRectEx(ref lpRect, createParams.Style, false, createParams.ExStyle);
            if ((specified & BoundsSpecified.Height) == BoundsSpecified.Height)
            {
                height -= lpRect.Height - height;
            }
            if ((specified & BoundsSpecified.Width) == BoundsSpecified.Width)
            {
                width -= lpRect.Width - width;
            }
        }

        public void CloseModalPanel(Control panel)
        {
            this.CloseModalPanel(panel, false, eSlideSide.Left);
        }

        public void CloseModalPanel(Control panel, eSlideSide slideOutToSide)
        {
            this.CloseModalPanel(panel, true, slideOutToSide);
        }

        private void CloseModalPanel(Control panel, bool slideOut, eSlideSide slideOutToSide)
        {
            SlidePanel panel2 = null;
            foreach (Control control in this._ModalPanels)
            {
                if (control.Contains(panel))
                {
                    panel2 = (SlidePanel) control;
                    break;
                }
            }
            if (panel2 == null)
            {
                throw new ArgumentException("panel was not shown previously using ShowModalPanel method");
            }
            if (!slideOut)
            {
                panel2.Visible = false;
            }
            else
            {
                panel2.SlideSide = slideOutToSide;
                panel2.IsOpen = false;
                DateTime now = DateTime.Now;
                while (panel2.IsAnimating)
                {
                    Application.DoEvents();
                    TimeSpan span = DateTime.Now.Subtract(now);
                    if (span.TotalMilliseconds > 950.0)
                    {
                        panel2.AbortAnimation();
                        panel2.Visible = false;
                        break;
                    }
                }
            }
            panel2.Controls.Remove(panel);
            if (panel2.Parent != null)
            {
                panel2.Parent.Controls.Remove(panel2);
            }
            if (this._ModalPanels.Contains(panel2))
            {
                this._ModalPanels.Remove(panel2);
            }
            if (!panel2.IsDisposed)
            {
                panel2.Dispose();
            }
            if ((this._ModalPanels.Count == 0) && (this._MetroTab != null))
            {
                this._MetroTab.MetroTabStrip.StripContainerItem.Enabled = true;
                int num = 0;
                while (true)
                {
                    if (num >= this._MetroTab.MetroTabStrip.CaptionContainerItem.SubItems.Count)
                    {
                        this._MetroTab.MetroTabStrip.Refresh();
                        break;
                    }
                    BaseItem item = this._MetroTab.MetroTabStrip.CaptionContainerItem.SubItems[num];
                    if (!item.SystemItem && this._DisabledItemIds.Contains(item.Id))
                    {
                        item.Enabled = true;
                    }
                    num++;
                }
            }
        }

        private void CreateContextMenuBar()
        {
            if ((this._ContextMenuBar == null) && !base.DesignMode)
            {
                this._ContextMenuBar = new ContextMenuBar();
                this._ContextMenuBar.Style = eDotNetBarStyle.StyleManagerControlled;
                base.Controls.Add(this._ContextMenuBar);
                ButtonItem item = new ButtonItem("sysMenu");
                this._ContextMenuBar.Items.Add(item);
                ButtonItem item2 = new ButtonItem("restore", this.GetLocalizedString(LocalizationKeys.FormSystemMenuRestore)) {
                    Image = BarFunctions.LoadBitmap("SystemImages.WinRestore.png")
                };
                item2.Click += new EventHandler(this.SysItemClick);
                item.SubItems.Add(item2);
                item2 = new ButtonItem("move", this.GetLocalizedString(LocalizationKeys.FormSystemMenuMove));
                item2.Click += new EventHandler(this.SysItemClick);
                item.SubItems.Add(item2);
                item2 = new ButtonItem("size", this.GetLocalizedString(LocalizationKeys.FormSystemMenuSize));
                item2.Click += new EventHandler(this.SysItemClick);
                item.SubItems.Add(item2);
                item2 = new ButtonItem("minimize", this.GetLocalizedString(LocalizationKeys.FormSystemMenuMinimize));
                item2.Click += new EventHandler(this.SysItemClick);
                item2.Image = BarFunctions.LoadBitmap("SystemImages.WinMin.png");
                item.SubItems.Add(item2);
                item2 = new ButtonItem("maximize", this.GetLocalizedString(LocalizationKeys.FormSystemMenuMaximize));
                item2.Click += new EventHandler(this.SysItemClick);
                item2.Image = BarFunctions.LoadBitmap("SystemImages.WinMax.png");
                item.SubItems.Add(item2);
                item2 = new ButtonItem("close", this.GetLocalizedString(LocalizationKeys.FormSystemMenuClose));
                item2.Click += new EventHandler(this.SysItemClick);
                item2.Image = BarFunctions.LoadBitmap("SystemImages.WinClose.png");
                item2.BeginGroup = true;
                item2.FontBold = true;
                item2.HotFontBold = true;
                item2.Shortcuts.Add(eShortcut.CtrlF4);
                item.SubItems.Add(item2);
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

        private void ExtendGlass()
        {
            if (WinApi.IsGlassEnabled)
            {
                WinApi.MARGINS pMargins = new WinApi.MARGINS {
                    cyTopHeight = 0,
                    cxLeftWidth = 0,
                    cxRightWidth = 0,
                    cyBottomHeight = NativeFunctions.IsTerminalSession() ? 0 : 1
                };
                WinApi.DwmExtendFrameIntoClientArea(base.Handle, ref pMargins);
            }
        }

        public Thickness GetBorderThickness()
        {
            if (!this._BorderThickness.IsZero)
            {
                return this._BorderThickness;
            }
            MetroAppFormColorTable formColorTable = this.GetFormColorTable();
            return (this.IsGlassEnabled ? formColorTable.BorderThickness : formColorTable.BorderPlainThickness);
        }

        private MetroAppFormColorTable GetFormColorTable() => 
            MetroRender.GetColorTable().MetroAppForm;

        private string GetLocalizedString(string key)
        {
            string defaultValue = "";
            if (key == LocalizationKeys.FormSystemMenuRestore)
            {
                defaultValue = this._SystemMenuRestore;
            }
            else if (key == LocalizationKeys.FormSystemMenuMove)
            {
                defaultValue = this._SystemMenuMove;
            }
            else if (key == LocalizationKeys.FormSystemMenuSize)
            {
                defaultValue = this._SystemMenuSize;
            }
            else if (key == LocalizationKeys.FormSystemMenuMinimize)
            {
                defaultValue = this._SystemMenuMinimize;
            }
            else if (key == LocalizationKeys.FormSystemMenuMaximize)
            {
                defaultValue = this._SystemMenuMaximize;
            }
            else if (key == LocalizationKeys.FormSystemMenuClose)
            {
                defaultValue = this._SystemMenuClose;
            }
            return LocalizationManager.GetLocalizedString(key, defaultValue);
        }

        private Rectangle GetModalPanelBounds()
        {
            Thickness borderThickness = this.GetBorderThickness();
            int height = 0;
            if (this._ModalPanelBoundsExcludeStatusBar)
            {
                foreach (Control control in base.Controls)
                {
                    if ((control is MetroStatusBar) && (control.Dock == DockStyle.Bottom))
                    {
                        height = control.Height;
                        break;
                    }
                }
            }
            Rectangle empty = Rectangle.Empty;
            if ((this._MetroTab == null) || !this._MetroTab.CaptionVisible)
            {
                empty = new Rectangle((int) borderThickness.Left, (int) borderThickness.Top, base.Width - ((int) borderThickness.Horizontal), (base.Height - ((int) borderThickness.Vertical)) - height);
            }
            else
            {
                int y = this._MetroTab.MetroTabStrip.GetCaptionHeight() + 2;
                empty = new Rectangle((int) borderThickness.Left, y, base.Width - ((int) borderThickness.Horizontal), ((base.Height - y) - ((int) borderThickness.Bottom)) - height);
            }
            ModalPanelBoundsEventArgs e = new ModalPanelBoundsEventArgs(empty);
            this.OnPrepareModalPanelBounds(e);
            return e.ModalPanelBounds;
        }

        internal NonClientInfo GetNonClientInfo()
        {
            WinApi.RECT lpRect = new WinApi.RECT(0, 0, 200, 200);
            CreateParams createParams = this.CreateParams;
            WinApi.AdjustWindowRectEx(ref lpRect, createParams.Style, false, createParams.ExStyle);
            NonClientInfo info = new NonClientInfo {
                CaptionTotalHeight = Math.Abs(lpRect.Top)
            };
            info.BottomBorder = (lpRect.Height - 200) - info.CaptionTotalHeight;
            info.LeftBorder = Math.Abs(lpRect.Left);
            info.RightBorder = (lpRect.Width - 200) - info.LeftBorder;
            return info;
        }

        private Region GetPlainFormRegion() => 
            new Region(new Rectangle(0, 0, base.Width, base.Height));

        private SystemCaptionItem GetSystemCaptionItem() => 
            this._MetroTab?.MetroTabStrip.SystemCaptionItem;

        private FormWindowState GetWindowState()
        {
            WinApi.WINDOWPLACEMENT lpwndpl = new WinApi.WINDOWPLACEMENT();
            if (WinApi.GetWindowPlacement(base.Handle, out lpwndpl))
            {
                if (lpwndpl.showCmd == 3)
                {
                    return FormWindowState.Maximized;
                }
                if (lpwndpl.showCmd == 6)
                {
                    return FormWindowState.Minimized;
                }
                if (lpwndpl.showCmd == 1)
                {
                    return FormWindowState.Normal;
                }
            }
            return base.WindowState;
        }

        protected override void OnActivated(EventArgs e)
        {
            this.ExtendGlass();
            base.Invalidate();
            base.OnActivated(e);
        }

        protected virtual void OnBorderColorChanged(BorderColors oldValue, BorderColors newValue)
        {
            base.Invalidate();
        }

        protected virtual void OnBorderThicknessChanged(Thickness oldValue, Thickness newValue)
        {
            base.Invalidate();
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            if (e.Control is FastReport.DevComponents.DotNetBar.Metro.MetroShell)
            {
                this._MetroTab = e.Control as FastReport.DevComponents.DotNetBar.Metro.MetroShell;
                this.UpdateMetroSystemCaptionItem();
            }
            base.OnControlAdded(e);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            if (ReferenceEquals(e.Control, this._MetroTab))
            {
                this._MetroTab = null;
            }
            base.OnControlRemoved(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.Invalidate();
            base.OnDeactivate(e);
        }

        private void OnGlassEnabledChanged()
        {
            base.Padding = !this._IsGlassEnabled ? this.PlainDefaultPadding : this.GlassDefaultPadding;
            base.Region = (!this._IsGlassEnabled || (base.Region == null)) ? this.GetPlainFormRegion() : null;
            this.Refresh();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            this.UpdateColorScheme();
            base.OnHandleCreated(e);
        }

        private void OnIsActiveChanged()
        {
            if (this._MetroTab != null)
            {
                this._MetroTab.MetroTabStrip.Invalidate(this._MetroTab.MetroTabStrip.CaptionBounds);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!this._IsGlassEnabled)
            {
                base.Region ??= this.GetPlainFormRegion();
            }
            MetroRender.Paint(this, e);
            base.OnPaint(e);
        }

        protected virtual void OnPrepareModalPanelBounds(ModalPanelBoundsEventArgs e)
        {
            ModalPanelBoundsEventHandler prepareModalPanelBounds = this.PrepareModalPanelBounds;
            if (prepareModalPanelBounds != null)
            {
                prepareModalPanelBounds(this, e);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            if (!this._IsGlassEnabled)
            {
                base.Region = this.GetPlainFormRegion();
                base.Invalidate();
            }
            this.UpdateModalPanelsSize();
            base.OnResize(e);
        }

        protected override void OnShown(EventArgs e)
        {
            if (base.DesignMode)
            {
                this.UpdateColorScheme();
            }
            else if (this._PreRenderShell && (this._MetroTab != null))
            {
                using (Bitmap bitmap = new Bitmap(0x10, 0x10))
                {
                    this._MetroTab.DrawToBitmap(bitmap, new Rectangle(0, 0, base.Width, base.Height));
                }
            }
            base.OnShown(e);
        }

        protected override void OnStyleChanged(EventArgs e)
        {
            this.UpdateMetroSystemCaptionItem();
            base.OnStyleChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (base.DesignMode && (this._MetroTab != null))
            {
                this._MetroTab.Refresh();
            }
            base.OnTextChanged(e);
        }

        private bool PreProcessWndProc(ref Message m) => 
            true;

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                FastReport.DevComponents.DotNetBar.Metro.MetroShell metroShell = this.MetroShell;
                if (metroShell != null)
                {
                    MetroAppButton applicationButton = metroShell.GetApplicationButton() as MetroAppButton;
                    if ((applicationButton != null) && applicationButton.ProcessEscapeKey(keyData))
                    {
                        return true;
                    }
                }
            }
            return base.ProcessDialogKey(keyData);
        }

        private void RefreshAll()
        {
            if (base.IsHandleCreated)
            {
                base.Invalidate(true);
                this.Refresh();
            }
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this._TrackSetBoundsCore || (base.DesignMode && (((specified & BoundsSpecified.Height) == BoundsSpecified.Height) || ((specified & BoundsSpecified.Width) == BoundsSpecified.Width))))
            {
                if ((width != base.Width) || (height != base.Height))
                {
                    this.AdjustBounds(ref width, ref height, specified);
                }
                this._TrackSetBoundsCore = false;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        protected override void SetClientSizeCore(int x, int y)
        {
            if (base.DesignMode)
            {
                base.SetClientSizeCore(x, y);
            }
            else
            {
                base.Size = new Size(x, y);
                System.Type type = typeof(Control);
                try
                {
                    object[] args = new object[] { x };
                    type.InvokeMember("clientWidth", BindingFlags.SetField | BindingFlags.NonPublic | BindingFlags.Instance, null, this, args);
                    object[] objArray2 = new object[] { y };
                    type.InvokeMember("clientHeight", BindingFlags.SetField | BindingFlags.NonPublic | BindingFlags.Instance, null, this, objArray2);
                }
                catch
                {
                }
                this.OnClientSizeChanged(EventArgs.Empty);
            }
        }

        public void ShowModalPanel(Control panel)
        {
            this.ShowModalPanel(panel, false, eSlideSide.Left, 500);
        }

        public void ShowModalPanel(Control panel, eSlideSide slideFromSide)
        {
            this.ShowModalPanel(panel, true, slideFromSide, 500);
        }

        public void ShowModalPanel(Control panel, eSlideSide slideFromSide, int animationTimeMilliseconds)
        {
            this.ShowModalPanel(panel, true, slideFromSide, 500);
        }

        private void ShowModalPanel(Control panel, bool slideIn, eSlideSide slideFromSide, int animationTimeMilliseconds)
        {
            StyleManager.UpdateAmbientColors(panel);
            SlidePanel panel2 = new SlidePanel {
                CenterContent = true,
                AnimationTime = animationTimeMilliseconds,
                SlideSide = slideFromSide,
                SlideOutButtonVisible = false
            };
            if (!slideIn)
            {
                panel2.Bounds = this.GetModalPanelBounds();
            }
            else
            {
                panel2.Bounds = this.GetModalPanelBounds();
                panel2.SlideOutOfViewSilent(this);
            }
            panel2.Controls.Add(panel);
            base.Controls.Add(panel2);
            base.Controls.SetChildIndex(panel2, 0);
            this._ModalPanels.Add(panel2);
            if ((this._ModalPanels.Count == 1) && (this._MetroTab != null))
            {
                this._MetroTab.MetroTabStrip.StripContainerItem.Enabled = false;
                int num = 0;
                while (true)
                {
                    if (num >= this._MetroTab.MetroTabStrip.CaptionContainerItem.SubItems.Count)
                    {
                        this._MetroTab.MetroTabStrip.Invalidate();
                        break;
                    }
                    BaseItem item = this._MetroTab.MetroTabStrip.CaptionContainerItem.SubItems[num];
                    if (!item.SystemItem || (item is QatCustomizeItem))
                    {
                        item.Enabled = false;
                        this._DisabledItemIds.Add(item.Id);
                    }
                    num++;
                }
            }
            base.Update();
            if (slideIn)
            {
                panel2.IsOpen = true;
            }
        }

        internal void ShowSystemWindowMenu()
        {
            this.ShowSystemWindowMenu(Control.MousePosition);
        }

        internal void ShowSystemWindowMenu(Point p)
        {
            if (!base.DesignMode)
            {
                this.CreateContextMenuBar();
                ButtonItem item = (ButtonItem) this._ContextMenuBar.Items["sysMenu"];
                item.SubItems["restore"].Enabled = base.WindowState != FormWindowState.Normal;
                item.SubItems["move"].Enabled = base.WindowState == FormWindowState.Normal;
                item.SubItems["size"].Enabled = (base.WindowState == FormWindowState.Normal) && this.Sizable;
                item.SubItems["minimize"].Enabled = (base.WindowState != FormWindowState.Minimized) && base.MinimizeBox;
                item.SubItems["maximize"].Enabled = ((base.WindowState != FormWindowState.Maximized) && this.Sizable) && base.MaximizeBox;
                item.SubItems["close"].Enabled = true;
                item.Popup(p);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            this.UpdateColorScheme();
        }

        private void SysItemClick(object sender, EventArgs e)
        {
            BaseItem item = sender as BaseItem;
            if (item != null)
            {
                if (item.Name == "restore")
                {
                    NativeFunctions.PostMessage(base.Handle, 0x112, 0xf120, 0);
                }
                else if (item.Name == "move")
                {
                    NativeFunctions.PostMessage(base.Handle, 0x112, 0xf010, 0);
                }
                else if (item.Name == "size")
                {
                    NativeFunctions.PostMessage(base.Handle, 0x112, 0xf000, 0);
                }
                else if (item.Name == "minimize")
                {
                    NativeFunctions.PostMessage(base.Handle, 0x112, 0xf020, 0);
                }
                else if (item.Name == "maximize")
                {
                    NativeFunctions.PostMessage(base.Handle, 0x112, 0xf030, 0);
                }
                else if (item.Name == "close")
                {
                    NativeFunctions.PostMessage(base.Handle, 0x112, 0xf060, 0);
                }
            }
        }

        private void UpdateColorScheme()
        {
            StyleManager.UpdateMetroAmbientColors(this);
        }

        private void UpdateIsGlassEnabled()
        {
            bool isGlassEnabled = WinApi.IsGlassEnabled;
            if (isGlassEnabled != this._IsGlassEnabled)
            {
                this._IsGlassEnabled = isGlassEnabled;
                this.OnGlassEnabledChanged();
            }
        }

        private void UpdateMetroSystemCaptionItem()
        {
            SystemCaptionItem systemCaptionItem = this.GetSystemCaptionItem();
            if (systemCaptionItem != null)
            {
                systemCaptionItem.MinimizeVisible = base.MinimizeBox;
                systemCaptionItem.RestoreMaximizeVisible = base.MaximizeBox;
                systemCaptionItem.CloseVisible = this.CloseBoxVisible;
                systemCaptionItem.HelpVisible = base.HelpButton;
                systemCaptionItem.Visible = base.MaximizeBox || (base.MinimizeBox || this.CloseBoxVisible);
                if (this._MetroTab != null)
                {
                    this._MetroTab.RecalcLayout();
                }
            }
        }

        private void UpdateModalPanelsSize()
        {
            foreach (Control control in this._ModalPanels)
            {
                control.Bounds = this.GetModalPanelBounds();
                if (base.WindowState == FormWindowState.Maximized)
                {
                    control.Padding = new System.Windows.Forms.Padding(this.GetNonClientInfo().LeftBorder + 1);
                    continue;
                }
                System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding();
                control.Padding = padding;
            }
        }

        protected virtual bool WindowsMessageDwmCompositionChanged(ref Message m)
        {
            this.UpdateIsGlassEnabled();
            this.ExtendGlass();
            return true;
        }

        protected virtual bool WindowsMessageNCActivate(ref Message m)
        {
            this.IsActive = m.WParam != IntPtr.Zero;
            m.Result = WinApi.DefWindowProc(m.HWnd, WinApi.WindowsMessages.WM_NCACTIVATE, m.WParam, new IntPtr(-1));
            if (base.DesignMode)
            {
                this.RefreshAll();
            }
            return false;
        }

        protected virtual unsafe bool WindowsMessageNCCalcSize(ref Message m)
        {
            if (!(m.WParam != IntPtr.Zero) || (this.GetWindowState() != FormWindowState.Maximized))
            {
                m.Result = IntPtr.Zero;
                base.Invalidate();
                return false;
            }
            WinApi.NCCALCSIZE_PARAMS structure = (WinApi.NCCALCSIZE_PARAMS) Marshal.PtrToStructure(m.LParam, typeof(WinApi.NCCALCSIZE_PARAMS));
            NonClientInfo nonClientInfo = this.GetNonClientInfo();
            Size size = new Size(nonClientInfo.LeftBorder, nonClientInfo.BottomBorder);
            Size size2 = size;
            if (size.Width > 2)
            {
                Size* sizePtr1 = &size;
                sizePtr1.Width -= size.Width - 2;
            }
            if (size.Height > 2)
            {
                Size* sizePtr2 = &size;
                sizePtr2.Height -= size.Height - 2;
            }
            WinApi.WINDOWPOS windowpos = (WinApi.WINDOWPOS) Marshal.PtrToStructure(structure.lppos, typeof(WinApi.WINDOWPOS));
            WinApi.RECT rect = WinApi.RECT.FromRectangle(new Rectangle((windowpos.x + size2.Width) - 1, windowpos.y + size.Height, (windowpos.cx - (size2.Width * 2)) + 3, (windowpos.cy - size2.Height) - 1));
            structure.rgrc0 = rect;
            structure.rgrc1 = rect;
            Marshal.StructureToPtr(structure, m.LParam, false);
            m.Result = new IntPtr(0x400);
            base.Invalidate();
            return false;
        }

        protected virtual bool WindowsMessageNCHitTest(ref Message m)
        {
            int x = WinApi.LOWORD(m.LParam);
            int y = WinApi.HIWORD(m.LParam);
            Point pt = base.PointToClient(new Point(x, y));
            Thickness formResizeBorder = this.FormResizeBorder;
            if (this.Sizable && (!formResizeBorder.IsZero && (base.WindowState == FormWindowState.Normal)))
            {
                Rectangle rectangle = new Rectangle(0, 0, (int) formResizeBorder.Left, (int) formResizeBorder.Top);
                rectangle.Inflate(1, 1);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(13);
                    return false;
                }
                rectangle = new Rectangle(base.Width - ((int) formResizeBorder.Right), 0, (int) formResizeBorder.Right, (int) formResizeBorder.Top);
                rectangle.Inflate(1, 1);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(14);
                    return false;
                }
                rectangle = new Rectangle(base.Width - ((int) formResizeBorder.Right), base.Height - ((int) formResizeBorder.Bottom), (int) formResizeBorder.Right, (int) formResizeBorder.Bottom);
                rectangle.Inflate(2, 2);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(0x11);
                    return false;
                }
                rectangle = new Rectangle(0, base.Height - ((int) formResizeBorder.Bottom), (int) formResizeBorder.Left, (int) formResizeBorder.Bottom);
                rectangle.Inflate(1, 1);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(0x10);
                    return false;
                }
                rectangle = new Rectangle(0, 0, (int) formResizeBorder.Left, base.Height);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(10);
                    return false;
                }
                rectangle = new Rectangle(0, 0, base.Width, (int) formResizeBorder.Top);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(12);
                    return false;
                }
                rectangle = new Rectangle(base.Width - ((int) formResizeBorder.Right), 0, (int) formResizeBorder.Right, base.Height);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(11);
                    return false;
                }
                rectangle = new Rectangle(0, base.Height - ((int) formResizeBorder.Bottom), base.Width, (int) formResizeBorder.Bottom);
                if (rectangle.Contains(pt))
                {
                    m.Result = new IntPtr(15);
                    return false;
                }
            }
            FastReport.DevComponents.DotNetBar.Metro.MetroShell shell = this._MetroTab;
            if (shell != null)
            {
                Rectangle rectangle2 = new Rectangle((this.RightToLeft == RightToLeft.No) ? ((int) formResizeBorder.Left) : ((base.Width - ((int) formResizeBorder.Right)) - 0x18), (int) formResizeBorder.Left, 0x18, 0x18);
                if (rectangle2.Contains(pt))
                {
                    m.Result = new IntPtr(5);
                    return false;
                }
            }
            if ((!BarFunctions.IsWindows7 || ((base.WindowState != FormWindowState.Maximized) || ((shell == null) || !shell.CaptionVisible))) || !shell.MetroTabStrip.CaptionBounds.Contains(shell.MetroTabStrip.PointToClient(new Point(x, y))))
            {
                return true;
            }
            m.Result = new IntPtr(2);
            return false;
        }

        protected virtual bool WindowsMessageNCPaint(ref Message m)
        {
            if (WinApi.IsGlassEnabled)
            {
                return true;
            }
            m.Result = IntPtr.Zero;
            return false;
        }

        protected virtual bool WindowsMessageSetCursor(ref Message m)
        {
            if ((((!this._IsActive && ((WinApi.HIWORD(m.LParam) == 0x202) || (WinApi.HIWORD(m.LParam) == 0x201))) && (WinApi.LOWORD(m.LParam) == -2)) || !base.Enabled) || BarUtilities.IsModalFormOpen)
            {
                return true;
            }
            bool flag = WinApi.ModifyHwndStyle(m.HWnd, 0x10000000, 0);
            base.DefWndProc(ref m);
            if ((this._MetroTab != null) && base.DesignMode)
            {
                this._MetroTab.Refresh();
            }
            if (flag)
            {
                WinApi.ModifyHwndStyle(m.HWnd, 0, 0x10000000);
            }
            return false;
        }

        protected virtual bool WindowsMessageSetIcon(ref Message m)
        {
            bool flag = WinApi.ModifyHwndStyle(m.HWnd, 0x10000000, 0);
            base.DefWndProc(ref m);
            if (this._MetroTab != null)
            {
                this._MetroTab.Refresh();
            }
            if (flag)
            {
                WinApi.ModifyHwndStyle(m.HWnd, 0, 0x10000000);
            }
            return false;
        }

        protected virtual bool WindowsMessageSetText(ref Message m)
        {
            if (WinApi.IsGlassEnabled)
            {
                return true;
            }
            bool flag = WinApi.ModifyHwndStyle(m.HWnd, 0x10000000, 0);
            base.DefWndProc(ref m);
            if (this._MetroTab != null)
            {
                this._MetroTab.Refresh();
            }
            if (flag)
            {
                WinApi.ModifyHwndStyle(m.HWnd, 0, 0x10000000);
            }
            return false;
        }

        protected virtual bool WindowsMessageWindowsPosChanged(ref Message m)
        {
            if ((base.WindowState != FormWindowState.Minimized) && (base.WindowState != FormWindowState.Maximized))
            {
                return true;
            }
            this._TrackSetBoundsCore = true;
            base.WndProc(ref m);
            this._TrackSetBoundsCore = true;
            return false;
        }

        protected override void WndProc(ref Message m)
        {
            bool flag = true;
            if (this.PreProcessWndProc(ref m))
            {
                if (m.Msg == 0x83)
                {
                    flag = this.WindowsMessageNCCalcSize(ref m);
                }
                else if (m.Msg == 0x86)
                {
                    flag = this.WindowsMessageNCActivate(ref m);
                }
                else if (m.Msg == 0x31e)
                {
                    flag = this.WindowsMessageDwmCompositionChanged(ref m);
                }
                else if (m.Msg == 0x84)
                {
                    flag = this.WindowsMessageNCHitTest(ref m);
                }
                else if (m.Msg == 12)
                {
                    flag = this.WindowsMessageSetText(ref m);
                }
                else if (m.Msg == 0x85)
                {
                    flag = this.WindowsMessageNCPaint(ref m);
                }
                else if (m.Msg == 20)
                {
                    if (!WinApi.IsGlassEnabled)
                    {
                        flag = false;
                        m.Result = new IntPtr(1);
                    }
                }
                else if (m.Msg == 0x80)
                {
                    flag = this.WindowsMessageSetIcon(ref m);
                }
                else if (m.Msg == 12)
                {
                    flag = this.WindowsMessageSetText(ref m);
                }
                else if (m.Msg == 0x20)
                {
                    flag = this.WindowsMessageSetCursor(ref m);
                }
                else if (m.Msg == 0x47)
                {
                    flag = this.WindowsMessageWindowsPosChanged(ref m);
                }
                if (flag)
                {
                    base.WndProc(ref m);
                }
            }
        }

        [DefaultValue(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool PreRenderShell
        {
            get => 
                this._PreRenderShell;
            set => 
                this._PreRenderShell = value;
        }

        [Browsable(false)]
        public bool IsModalPanelDisplayed =>
            this._ModalPanels.Count > 0;

        [Category("Appearance"), Description("Indicates whether modal panel when displayed shows MetroStatusBar."), DefaultValue(false)]
        public bool ModalPanelBoundsExcludeStatusBar
        {
            get => 
                this._ModalPanelBoundsExcludeStatusBar;
            set => 
                this._ModalPanelBoundsExcludeStatusBar = value;
        }

        [Browsable(false)]
        public bool IsGlassEnabled =>
            this._IsGlassEnabled;

        [Browsable(false)]
        public virtual FastReport.DevComponents.DotNetBar.Metro.MetroShell MetroShell
        {
            get => 
                this._MetroTab;
            internal set => 
                this._MetroTab = value;
        }

        [Description("Indicates whether form can be resized."), DefaultValue(true), Category("Behavior")]
        public bool Sizable
        {
            get => 
                this._Sizable;
            set => 
                this._Sizable = value;
        }

        [Category("Appearance"), Description("Indicates form border thickness.")]
        public Thickness BorderThickness
        {
            get => 
                this._BorderThickness;
            set
            {
                if (value != this._BorderThickness)
                {
                    Thickness oldValue = this._BorderThickness;
                    this._BorderThickness = value;
                    this.OnBorderThicknessChanged(oldValue, value);
                }
            }
        }

        public BorderColors BorderColor
        {
            get => 
                this._BorderColor;
            set
            {
                if (value != this._BorderColor)
                {
                    BorderColors oldValue = this._BorderColor;
                    this._BorderColor = value;
                    this.OnBorderColorChanged(oldValue, value);
                }
            }
        }

        [Browsable(false)]
        public bool IsActive
        {
            get => 
                this._IsActive;
            internal set
            {
                if (this._IsActive != value)
                {
                    this._IsActive = value;
                    this.OnIsActiveChanged();
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.FormBorderStyle FormBorderStyle
        {
            get => 
                base.FormBorderStyle;
            set => 
                base.FormBorderStyle = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Thickness FormResizeBorder
        {
            get => 
                this._FormResizeBorder;
            set => 
                this._FormResizeBorder = value;
        }

        [Description("Indicates whether Close button in top-right corner of the form is visible."), Category("Appearance"), DefaultValue(true)]
        public bool CloseBoxVisible
        {
            get => 
                this._CloseBoxVisible;
            set
            {
                this._CloseBoxVisible = value;
                this.UpdateMetroSystemCaptionItem();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override bool AutoScroll
        {
            get => 
                base.AutoScroll;
            set
            {
                if (value)
                {
                    value = false;
                }
                base.AutoScroll = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override Point AutoScrollOffset
        {
            get => 
                base.AutoScrollOffset;
            set => 
                base.AutoScrollOffset = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Size AutoScrollMargin
        {
            get => 
                base.AutoScrollMargin;
            set => 
                base.AutoScrollMargin = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Size AutoScrollMinSize
        {
            get => 
                base.AutoScrollMinSize;
            set => 
                base.AutoScrollMinSize = value;
        }

        [Description("Indicates text for form system menu Restore item."), Category("System Menu"), DefaultValue("Restore"), Localizable(true)]
        public string SystemMenuRestore
        {
            get => 
                this._SystemMenuRestore;
            set => 
                this._SystemMenuRestore = value;
        }

        [DefaultValue("Move"), Localizable(true), Category("System Menu"), Description("Indicates text for form system menu Move item.")]
        public string SystemMenuMove
        {
            get => 
                this._SystemMenuMove;
            set => 
                this._SystemMenuMove = value;
        }

        [Localizable(true), Category("System Menu"), DefaultValue("Size"), Description("Indicates text for form system menu Size item.")]
        public string SystemMenuSize
        {
            get => 
                this._SystemMenuSize;
            set => 
                this._SystemMenuSize = value;
        }

        [Description("Indicates text for form system menu Minimize item."), Category("System Menu"), DefaultValue("Minimize"), Localizable(true)]
        public string SystemMenuMinimize
        {
            get => 
                this._SystemMenuMinimize;
            set => 
                this._SystemMenuMinimize = value;
        }

        [Localizable(true), DefaultValue("Maximize"), Category("System Menu"), Description("Indicates text for form system menu Maximize item.")]
        public string SystemMenuMaximize
        {
            get => 
                this._SystemMenuMaximize;
            set => 
                this._SystemMenuMaximize = value;
        }

        [DefaultValue("Close"), Description("Indicates text for form system menu Close item."), Localizable(true), Category("System Menu")]
        public string SystemMenuClose
        {
            get => 
                this._SystemMenuClose;
            set => 
                this._SystemMenuClose = value;
        }
    }
}

