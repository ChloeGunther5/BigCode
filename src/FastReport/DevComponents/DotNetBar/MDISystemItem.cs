namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public class MDISystemItem : PopupItem
    {
        private bool m_IsSystemIcon;
        private System.Drawing.Icon m_Icon;
        private bool m_MinimizeEnabled;
        private bool m_RestoreEnabled;
        private bool m_CloseEnabled;
        private SystemButton m_MouseOver;
        private SystemButton m_MouseDown;
        private SystemButton m_LastButtonClick;

        public MDISystemItem() : this("")
        {
        }

        public MDISystemItem(string sName) : base(sName)
        {
            this.GlobalItem = false;
            base.SetSystemItem(true);
            this.m_IsSystemIcon = false;
            this.m_Icon = null;
            this.m_MinimizeEnabled = true;
            this.m_RestoreEnabled = true;
            this.m_CloseEnabled = true;
            this.m_MouseOver = SystemButton.None;
            this.m_MouseDown = SystemButton.None;
            this.m_LastButtonClick = SystemButton.None;
            this.CanCustomize = false;
            this.Tooltip = "";
            this.ShowSubItems = false;
            base.m_ShouldSerialize = false;
            this.IsAccessible = false;
        }

        public override BaseItem Copy()
        {
            MDISystemItem objCopy = new MDISystemItem();
            this.CopyToItem(objCopy);
            objCopy.MinimizeEnabled = this.m_MinimizeEnabled;
            objCopy.RestoreEnabled = this.m_RestoreEnabled;
            objCopy.CloseEnabled = this.m_CloseEnabled;
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            MDISystemItem item = copy as MDISystemItem;
            base.CopyToItem(item);
            item.IsSystemIcon = this.m_IsSystemIcon;
        }

        private void CreateSystemMenu()
        {
            using (LocalizationManager manager = new LocalizationManager(base.GetOwner() as IOwnerLocalize))
            {
                this.SubItems.Clear();
                this.PopupType = ePopupType.Menu;
                ButtonItem item = new ButtonItem("dotnetbarsysmenurestore") {
                    GlobalItem = false,
                    Text = manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuRestore),
                    Image = this.GetSysImage(SystemButton.Restore)
                };
                item.Click += new EventHandler(this.MenuClick);
                item.Enabled = this.m_RestoreEnabled;
                this.SubItems.Add(item);
                item = new ButtonItem {
                    GlobalItem = false,
                    Text = manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuMove),
                    Enabled = false
                };
                this.SubItems.Add(item);
                item = new ButtonItem {
                    GlobalItem = false,
                    Text = manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuSize),
                    Enabled = false
                };
                this.SubItems.Add(item);
                item = new ButtonItem("dotnetbarsysmenuminimize") {
                    GlobalItem = false,
                    Text = manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuMinimize),
                    Image = this.GetSysImage(SystemButton.Minimize)
                };
                item.Click += new EventHandler(this.MenuClick);
                item.Enabled = this.m_MinimizeEnabled;
                this.SubItems.Add(item);
                item = new ButtonItem {
                    GlobalItem = false,
                    Text = manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuMaximize),
                    Image = this.GetSysImage(SystemButton.Maximize),
                    Enabled = false
                };
                this.SubItems.Add(item);
                item = new ButtonItem("dotnetbarsysmenuclose") {
                    GlobalItem = false,
                    Text = manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuClose),
                    Image = this.GetSysImage(SystemButton.Close),
                    BeginGroup = true
                };
                item.Click += new EventHandler(this.MenuClick);
                item.Shortcuts.Add(eShortcut.CtrlF4);
                item.Enabled = this.m_CloseEnabled;
                this.SubItems.Add(item);
                item = new ButtonItem("dotnetbarsysmenunext") {
                    GlobalItem = false,
                    Text = manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuNext),
                    BeginGroup = true
                };
                item.Shortcuts.Add(eShortcut.CtrlF6);
                item.Click += new EventHandler(this.MenuClick);
                this.SubItems.Add(item);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_Icon != null)
            {
                this.m_Icon.Dispose();
                this.m_Icon = null;
            }
            foreach (BaseItem item in this.SubItems)
            {
                ButtonItem item2 = item as ButtonItem;
                if ((item2 != null) && (item2.Image != null))
                {
                    item2.Image.Dispose();
                    item2.Image = null;
                }
            }
            base.Dispose(disposing);
        }

        internal virtual SystemButton GetButton(int x, int y)
        {
            Rectangle rectangle = new Rectangle(this.DisplayRectangle.Location, this.GetButtonSize());
            rectangle.Inflate(-1, -2);
            rectangle.Location = this.DisplayRectangle.Location;
            if (this.Orientation == eOrientation.Horizontal)
            {
                rectangle.Offset(0, (this.DisplayRectangle.Height - rectangle.Height) / 2);
            }
            else
            {
                rectangle.Offset((this.WidthInternal - rectangle.Width) / 2, 0);
            }
            if (rectangle.Contains(x, y))
            {
                return SystemButton.Minimize;
            }
            if (this.Orientation == eOrientation.Horizontal)
            {
                rectangle.Offset(rectangle.Width + 1, 0);
            }
            else
            {
                rectangle.Offset(0, rectangle.Height + 1);
            }
            if (rectangle.Contains(x, y))
            {
                return (!this.m_RestoreEnabled ? SystemButton.Maximize : SystemButton.Restore);
            }
            if (this.Orientation == eOrientation.Horizontal)
            {
                rectangle.Offset(rectangle.Width + 3, 0);
            }
            else
            {
                rectangle.Offset(0, rectangle.Height + 3);
            }
            return (!rectangle.Contains(x, y) ? SystemButton.None : SystemButton.Close);
        }

        internal Bitmap GetButtonBitmap(Graphics g, SystemButton btn, Rectangle r, ColorScheme colorScheme)
        {
            Bitmap image = new Bitmap(r.Width, r.Height, g);
            Graphics graphics = Graphics.FromImage(image);
            Rectangle rectangle = new Rectangle(0, 0, r.Width, r.Height);
            rectangle.Inflate(0, -1);
            Rectangle rect = rectangle;
            rect.Inflate(-1, -1);
            using (SolidBrush brush = new SolidBrush(SystemColors.Control))
            {
                graphics.FillRectangle(brush, 0, 0, r.Width, r.Height);
            }
            graphics.SetClip(rect);
            ControlPaint.DrawCaptionButton(graphics, rectangle, (CaptionButton) btn, ButtonState.Flat);
            graphics.ResetClip();
            graphics.Dispose();
            if (!colorScheme.MdiSystemItemForeground.IsEmpty)
            {
                Bitmap bitmap2 = new Bitmap(image, image.Width, image.Height);
                using (Graphics graphics2 = Graphics.FromImage(bitmap2))
                {
                    graphics2.Clear(Color.Transparent);
                    ImageAttributes imageAttrs = new ImageAttributes();
                    ColorMap map = new ColorMap {
                        OldColor = Color.Black,
                        NewColor = colorScheme.MdiSystemItemForeground
                    };
                    imageAttrs.SetRemapTable(new ColorMap[] { map }, ColorAdjustType.Bitmap);
                    graphics2.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs, null, IntPtr.Zero);
                }
                image.Dispose();
                image = bitmap2;
            }
            image.MakeTransparent(SystemColors.Control);
            return image;
        }

        internal virtual Size GetButtonSize() => 
            SystemInformation.MenuButtonSize;

        private Bitmap GetSysImage(SystemButton btn)
        {
            if (btn == SystemButton.None)
            {
                return null;
            }
            Rectangle rectangle = new Rectangle(0, 0, this.GetButtonSize().Width - 2, this.GetButtonSize().Height - 2);
            Bitmap image = new Bitmap(rectangle.Width, rectangle.Height, PixelFormat.Format24bppRgb);
            Graphics graphics = Graphics.FromImage(image);
            rectangle.Inflate(0, -1);
            Rectangle rect = rectangle;
            rect.Inflate(-1, -1);
            using (SolidBrush brush = new SolidBrush(SystemColors.Control))
            {
                graphics.FillRectangle(brush, 0, 0, image.Width, image.Height);
            }
            graphics.SetClip(rect);
            ControlPaint.DrawCaptionButton(graphics, rectangle, (CaptionButton) btn, ButtonState.Flat);
            graphics.ResetClip();
            graphics.Dispose();
            image.MakeTransparent(SystemColors.Control);
            return image;
        }

        public override void InternalClick(MouseButtons mb, Point mpos)
        {
            if (this.IsSystemIcon)
            {
                this.m_LastButtonClick = SystemButton.None;
                base.InternalClick(mb, mpos);
            }
            else
            {
                Point point = mpos;
                this.m_LastButtonClick = this.GetButton(point.X, point.Y);
                if ((((this.m_LastButtonClick == SystemButton.Close) && !this.m_CloseEnabled) || (((this.m_LastButtonClick == SystemButton.Minimize) && !this.m_MinimizeEnabled) || ((this.m_LastButtonClick == SystemButton.Restore) && !this.m_RestoreEnabled))) || ((this.m_LastButtonClick == SystemButton.Maximize) && this.m_RestoreEnabled))
                {
                    this.m_LastButtonClick = SystemButton.None;
                }
                if (this.m_LastButtonClick != SystemButton.None)
                {
                    base.InternalClick(mb, mpos);
                }
            }
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            base.InternalMouseDown(objArg);
            if ((objArg.Button == MouseButtons.Left) && (!this.DesignMode && base.GetEnabled()))
            {
                if (this.IsSystemIcon)
                {
                    if (base.m_Parent != null)
                    {
                        base.m_Parent.AutoExpand = !this.Expanded;
                    }
                    this.Expanded = !this.Expanded;
                }
                else
                {
                    SystemButton button = this.GetButton(objArg.X, objArg.Y);
                    if (button == SystemButton.Help)
                    {
                        this.m_MouseDown = SystemButton.Help;
                        this.Refresh();
                    }
                    else if (this.m_MinimizeEnabled && (button == SystemButton.Minimize))
                    {
                        this.m_MouseDown = SystemButton.Minimize;
                        this.Refresh();
                    }
                    else if (this.m_RestoreEnabled && (button == SystemButton.Restore))
                    {
                        this.m_MouseDown = SystemButton.Restore;
                        this.Refresh();
                    }
                    else if (!this.m_RestoreEnabled && (button == SystemButton.Maximize))
                    {
                        this.m_MouseDown = SystemButton.Maximize;
                        this.Refresh();
                    }
                    else if (this.m_CloseEnabled && (button == SystemButton.Close))
                    {
                        this.m_MouseDown = SystemButton.Close;
                        this.Refresh();
                    }
                    else
                    {
                        this.m_MouseDown = SystemButton.None;
                        this.Refresh();
                    }
                }
            }
        }

        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            this.m_MouseDown = SystemButton.None;
            this.m_MouseOver = SystemButton.None;
            this.Refresh();
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            base.InternalMouseMove(objArg);
            SystemButton button = this.GetButton(objArg.X, objArg.Y);
            if (button == SystemButton.Help)
            {
                if (this.m_MouseOver != SystemButton.Help)
                {
                    this.m_MouseOver = SystemButton.Help;
                    if (base.ToolTipVisible)
                    {
                        base.HideToolTip();
                        this.ResetHover();
                    }
                    this.Refresh();
                }
            }
            else if (button == SystemButton.Minimize)
            {
                if (this.m_MouseOver != SystemButton.Minimize)
                {
                    this.m_MouseOver = SystemButton.Minimize;
                    if (base.ToolTipVisible)
                    {
                        base.HideToolTip();
                        this.ResetHover();
                    }
                    this.Refresh();
                }
            }
            else if (button == SystemButton.Restore)
            {
                if (this.m_MouseOver != SystemButton.Restore)
                {
                    this.m_MouseOver = SystemButton.Restore;
                    if (base.ToolTipVisible)
                    {
                        base.HideToolTip();
                        this.ResetHover();
                    }
                    this.Refresh();
                }
            }
            else if (button == SystemButton.Maximize)
            {
                if (this.m_MouseOver != SystemButton.Maximize)
                {
                    this.m_MouseOver = SystemButton.Maximize;
                    if (base.ToolTipVisible)
                    {
                        base.HideToolTip();
                        this.ResetHover();
                    }
                    this.Refresh();
                }
            }
            else if (button == SystemButton.Close)
            {
                if (this.m_MouseOver != SystemButton.Close)
                {
                    this.m_MouseOver = SystemButton.Close;
                    if (base.ToolTipVisible)
                    {
                        base.HideToolTip();
                        this.ResetHover();
                    }
                    this.Refresh();
                }
            }
            else if (this.m_MouseOver != SystemButton.None)
            {
                this.m_MouseOver = SystemButton.None;
                if (base.ToolTipVisible)
                {
                    base.HideToolTip();
                    this.ResetHover();
                }
                this.Refresh();
            }
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            base.InternalMouseUp(objArg);
            if (this.m_MouseDown != SystemButton.None)
            {
                this.m_MouseDown = SystemButton.None;
                this.Refresh();
            }
        }

        private void MenuClick(object sender, EventArgs e)
        {
            CollapseAll(this);
            BaseItem item = sender as BaseItem;
            if (item != null)
            {
                this.m_LastButtonClick = SystemButton.None;
                if (item.Name == "dotnetbarsysmenurestore")
                {
                    this.m_LastButtonClick = SystemButton.Restore;
                }
                else if (item.Name == "dotnetbarsysmenuminimize")
                {
                    this.m_LastButtonClick = SystemButton.Minimize;
                }
                else if (item.Name == "dotnetbarsysmenuclose")
                {
                    this.m_LastButtonClick = SystemButton.Close;
                }
                else if (item.Name == "dotnetbarsysmenunext")
                {
                    this.m_LastButtonClick = SystemButton.NextWindow;
                }
                if (this.m_LastButtonClick != SystemButton.None)
                {
                    this.RaiseClick();
                }
            }
        }

        protected override void OnTooltip(bool bShow)
        {
            base.OnTooltip(bShow);
            if (bShow && !this.IsSystemIcon)
            {
                Point mousePosition = Control.MousePosition;
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    mousePosition = containerControl.PointToClient(mousePosition);
                }
                SystemButton button = this.GetButton(mousePosition.X, mousePosition.Y);
                using (LocalizationManager manager = new LocalizationManager(base.GetOwner() as IOwnerLocalize))
                {
                    this.Tooltip = (button != SystemButton.Minimize) ? ((button != SystemButton.Restore) ? ((button != SystemButton.Maximize) ? ((button != SystemButton.Close) ? "" : manager.GetLocalizedString(LocalizationKeys.MdiSystemItemCloseTooltip)) : manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMenuMaximize)) : manager.GetLocalizedString(LocalizationKeys.MdiSystemItemRestoreTooltip)) : manager.GetLocalizedString(LocalizationKeys.MdiSystemItemMinimizeTooltip);
                }
            }
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if (!this.SuspendLayout)
            {
                if (BarFunctions.IsOffice2007Style(this.EffectiveStyle) && (pa.Renderer != null))
                {
                    pa.Renderer.DrawMdiSystemItem(new MdiSystemItemRendererEventArgs(pa.Graphics, this));
                }
                else
                {
                    Rectangle displayRectangle;
                    Graphics graphics = pa.Graphics;
                    if (this.m_IsSystemIcon)
                    {
                        displayRectangle = this.DisplayRectangle;
                        displayRectangle.Offset((displayRectangle.Width - 0x10) / 2, (displayRectangle.Height - 0x10) / 2);
                        if (this.m_Icon != null)
                        {
                            graphics.DrawIconUnstretched(this.m_Icon, displayRectangle);
                        }
                    }
                    else if (this.EffectiveStyle != eDotNetBarStyle.Office2000)
                    {
                        displayRectangle = new Rectangle(this.DisplayRectangle.Location, this.GetButtonSize());
                        displayRectangle.Inflate(-1, -1);
                        if (this.Orientation == eOrientation.Horizontal)
                        {
                            displayRectangle.Offset(0, (this.DisplayRectangle.Height - displayRectangle.Height) / 2);
                        }
                        else
                        {
                            displayRectangle.Offset((this.WidthInternal - displayRectangle.Width) / 2, 0);
                        }
                        this.PaintButton(pa, SystemButton.Minimize, displayRectangle);
                        if (this.Orientation == eOrientation.Horizontal)
                        {
                            displayRectangle.Offset(displayRectangle.Width, 0);
                        }
                        else
                        {
                            displayRectangle.Offset(0, displayRectangle.Height);
                        }
                        this.PaintButton(pa, SystemButton.Restore, displayRectangle);
                        if (this.Orientation == eOrientation.Horizontal)
                        {
                            displayRectangle.Offset(displayRectangle.Width + 2, 0);
                        }
                        else
                        {
                            displayRectangle.Offset(0, displayRectangle.Height + 2);
                        }
                        this.PaintButton(pa, SystemButton.Close, displayRectangle);
                    }
                    else
                    {
                        displayRectangle = new Rectangle(this.DisplayRectangle.Location, this.GetButtonSize());
                        displayRectangle.Inflate(-1, -2);
                        displayRectangle.Location = this.DisplayRectangle.Location;
                        if (this.Orientation == eOrientation.Horizontal)
                        {
                            displayRectangle.Offset(0, (this.DisplayRectangle.Height - displayRectangle.Height) / 2);
                        }
                        else
                        {
                            displayRectangle.Offset((this.WidthInternal - displayRectangle.Width) / 2, 0);
                        }
                        if (!this.m_MinimizeEnabled)
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Minimize, ButtonState.Inactive);
                        }
                        else if (this.m_MouseDown == SystemButton.Minimize)
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Minimize, ButtonState.Pushed);
                        }
                        else
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Minimize, ButtonState.Normal);
                        }
                        if (this.Orientation == eOrientation.Horizontal)
                        {
                            displayRectangle.Offset(displayRectangle.Width + 1, 0);
                        }
                        else
                        {
                            displayRectangle.Offset(0, displayRectangle.Height + 1);
                        }
                        if (!this.m_RestoreEnabled)
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Restore, ButtonState.Inactive);
                        }
                        else if (this.m_MouseDown == SystemButton.Restore)
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Restore, ButtonState.Pushed);
                        }
                        else
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Restore, ButtonState.Normal);
                        }
                        if (this.Orientation == eOrientation.Horizontal)
                        {
                            displayRectangle.Offset(displayRectangle.Width + 3, 0);
                        }
                        else
                        {
                            displayRectangle.Offset(0, displayRectangle.Height + 3);
                        }
                        if (!this.m_CloseEnabled)
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Close, ButtonState.Inactive);
                        }
                        else if (this.m_MouseDown == SystemButton.Close)
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Close, ButtonState.Pushed);
                        }
                        else
                        {
                            ControlPaint.DrawCaptionButton(graphics, displayRectangle, CaptionButton.Close, ButtonState.Normal);
                        }
                    }
                }
            }
        }

        private void PaintButton(ItemPaintArgs pa, SystemButton btn, Rectangle r)
        {
            Graphics g = pa.Graphics;
            if (base.IsThemed && (this.ContainerControl is Control))
            {
                ThemeWindow themeWindow = pa.ThemeWindow;
                ThemeWindowParts mdiMinButton = ThemeWindowParts.MdiMinButton;
                ThemeWindowStates buttonNormal = ThemeWindowStates.ButtonNormal;
                switch (btn)
                {
                    case SystemButton.Close:
                        mdiMinButton = ThemeWindowParts.MdiCloseButton;
                        break;

                    case SystemButton.Restore:
                        mdiMinButton = ThemeWindowParts.MdiRestoreButton;
                        break;

                    case SystemButton.Help:
                        mdiMinButton = ThemeWindowParts.MdiHelpButton;
                        break;

                    default:
                        break;
                }
                if (btn == this.m_MouseDown)
                {
                    buttonNormal = ThemeWindowStates.ButtonPushed;
                }
                else if (btn == this.m_MouseOver)
                {
                    buttonNormal = ThemeWindowStates.ButtonHot;
                }
                themeWindow.DrawBackground(g, mdiMinButton, buttonNormal, r);
            }
            else
            {
                if (btn == this.m_MouseDown)
                {
                    if (pa.Colors.ItemPressedBackground2.IsEmpty)
                    {
                        g.FillRectangle(new SolidBrush(pa.Colors.ItemPressedBackground), r);
                    }
                    else
                    {
                        LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemPressedBackground, pa.Colors.ItemPressedBackground2, (float) pa.Colors.ItemPressedBackgroundGradientAngle);
                        g.FillRectangle(brush, r);
                        brush.Dispose();
                    }
                    NativeFunctions.DrawRectangle(g, SystemPens.Highlight, r);
                }
                else if (btn == this.m_MouseOver)
                {
                    if (pa.Colors.ItemHotBackground2.IsEmpty)
                    {
                        g.FillRectangle(new SolidBrush(pa.Colors.ItemHotBackground), r);
                    }
                    else
                    {
                        LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle);
                        g.FillRectangle(brush, r);
                        brush.Dispose();
                    }
                    NativeFunctions.DrawRectangle(g, new Pen(pa.Colors.ItemHotBorder), r);
                }
                using (Bitmap bitmap = this.GetButtonBitmap(g, btn, r, pa.Colors))
                {
                    if (((btn != SystemButton.Minimize) || this.m_MinimizeEnabled) && (((btn != SystemButton.Restore) || this.m_RestoreEnabled) && ((btn != SystemButton.Close) || this.m_CloseEnabled)))
                    {
                        if (btn == this.m_MouseDown)
                        {
                            r.Offset(1, 1);
                        }
                        g.DrawImageUnscaled(bitmap, r);
                    }
                    else
                    {
                        float[][] newColorMatrix = new float[5][];
                        newColorMatrix[0] = new float[5];
                        newColorMatrix[1] = new float[5];
                        newColorMatrix[2] = new float[5];
                        newColorMatrix[3] = new float[] { 0.5f, 0.5f, 0.5f, 0.5f, 0f };
                        newColorMatrix[4] = new float[5];
                        ImageAttributes imageAttr = new ImageAttributes();
                        imageAttr.ClearColorKey();
                        imageAttr.SetColorMatrix(new ColorMatrix(newColorMatrix));
                        g.DrawImage(bitmap, r, 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, imageAttr);
                    }
                }
            }
        }

        public override void RecalcSize()
        {
            if (!this.SuspendLayout)
            {
                base.m_Rect.Size = !this.m_IsSystemIcon ? ((this.Orientation != eOrientation.Horizontal) ? new Size(this.GetButtonSize().Width, (this.GetButtonSize().Height * 3) + 2) : new Size((this.GetButtonSize().Width * 3) + 2, this.GetButtonSize().Height)) : new Size(0x10, 0x10);
                base.RecalcSize();
            }
        }

        internal void SetIcon(System.Drawing.Icon icon)
        {
            if (this.m_Icon != null)
            {
                this.m_Icon.Dispose();
            }
            if (icon != null)
            {
                this.m_Icon = new System.Drawing.Icon(icon, 0x10, 0x10);
            }
            else
            {
                this.m_Icon = null;
            }
        }

        public bool IsSystemIcon
        {
            get => 
                this.m_IsSystemIcon;
            set
            {
                if (this.m_IsSystemIcon != value)
                {
                    this.m_IsSystemIcon = value;
                    this.NeedRecalcSize = true;
                    if (this.m_IsSystemIcon)
                    {
                        this.CreateSystemMenu();
                        this.ShowSubItems = true;
                    }
                    else
                    {
                        this.SubItems.Clear();
                        this.ShowSubItems = false;
                    }
                    this.ShowSubItems = this.m_IsSystemIcon;
                    this.Refresh();
                }
            }
        }

        public System.Drawing.Icon Icon
        {
            get => 
                this.m_Icon;
            set
            {
                this.m_Icon = (value == null) ? null : new System.Drawing.Icon(value, 0x10, 0x10);
                this.Refresh();
            }
        }

        internal SystemButton LastButtonClick =>
            this.m_LastButtonClick;

        public bool MinimizeEnabled
        {
            get => 
                this.m_MinimizeEnabled;
            set
            {
                if (value != this.m_MinimizeEnabled)
                {
                    this.m_MinimizeEnabled = value;
                    this.Refresh();
                }
            }
        }

        public bool RestoreEnabled
        {
            get => 
                this.m_RestoreEnabled;
            set
            {
                if (value != this.m_RestoreEnabled)
                {
                    this.m_RestoreEnabled = value;
                    this.Refresh();
                }
            }
        }

        public bool CloseEnabled
        {
            get => 
                this.m_CloseEnabled;
            set
            {
                if (value != this.m_CloseEnabled)
                {
                    this.m_CloseEnabled = value;
                    this.Refresh();
                }
            }
        }

        internal SystemButton MouseOverButton =>
            this.m_MouseOver;

        internal SystemButton MouseDownButton =>
            this.m_MouseDown;
    }
}

