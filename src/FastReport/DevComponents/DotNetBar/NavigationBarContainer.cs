namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class NavigationBarContainer : ImageItem, IDesignTimeProvider
    {
        private const int DEFAULT_HEIGHT = 0x20;
        private ButtonItem m_ConfigureItem;
        private int m_ItemPaddingTop;
        private int m_ItemPaddingBottom;
        private int m_BottomLineItemStartIndex;
        private bool m_ConfigureItemVisible;
        private bool m_ConfigureShowHideVisible;
        private bool m_ConfigureNavOptionsVisible;
        private bool m_ConfigureAddRemoveVisible;
        private bool m_AutoSizeButtonImage;
        private Size m_ImageSizeSummaryLine;
        private bool m_SummaryLineVisible;

        public NavigationBarContainer() : this("", "")
        {
        }

        public NavigationBarContainer(string sItemName) : this(sItemName, "")
        {
        }

        public NavigationBarContainer(string sItemName, string ItemText) : base(sItemName, ItemText)
        {
            this.m_ItemPaddingTop = 2;
            this.m_ItemPaddingBottom = 2;
            this.m_BottomLineItemStartIndex = -1;
            this.m_ConfigureItemVisible = true;
            this.m_ConfigureShowHideVisible = true;
            this.m_ConfigureNavOptionsVisible = true;
            this.m_ConfigureAddRemoveVisible = true;
            this.m_AutoSizeButtonImage = true;
            this.m_ImageSizeSummaryLine = new Size(0x10, 0x10);
            this.m_SummaryLineVisible = true;
            base.m_IsContainer = true;
            this.SubItemsImageSize = Size.Empty;
        }

        private void ButtonCopyClick(object sender, EventArgs e)
        {
            ButtonItem item = sender as ButtonItem;
            if (item != null)
            {
                ButtonItem tag = item.Tag as ButtonItem;
                if (tag != null)
                {
                    tag.Checked = true;
                    item.Checked = true;
                }
            }
        }

        private void ConfigureExpandedChanged(object sender, EventArgs e)
        {
            if (!this.m_ConfigureItem.Expanded)
            {
                int heightInternal = this.m_ConfigureItem.HeightInternal;
                ArrayList list = new ArrayList();
                foreach (BaseItem item3 in this.m_ConfigureItem.SubItems)
                {
                    if (!item3.SystemItem)
                    {
                        list.Add(item3);
                    }
                }
                this.m_ConfigureItem.SuspendLayout = true;
                foreach (BaseItem item4 in list)
                {
                    this.m_ConfigureItem.SubItems.Remove(item4);
                }
                this.m_ConfigureItem.SuspendLayout = false;
                this.m_ConfigureItem.RecalcSize();
                this.m_ConfigureItem.HeightInternal = heightInternal;
            }
            else
            {
                if (this.m_ConfigureShowHideVisible)
                {
                    this.m_ConfigureItem.SubItems["sysShowMoreButtons"].Enabled = this.m_BottomLineItemStartIndex >= 0;
                    this.m_ConfigureItem.SubItems["sysShowFewerButtons"].Enabled = this.m_BottomLineItemStartIndex != 0;
                }
                bool flag = true;
                foreach (BaseItem item in this.SubItems)
                {
                    if (item.Visible && !item.Displayed)
                    {
                        BaseItem item2 = item.Clone() as BaseItem;
                        if (!flag)
                        {
                            item2.GlobalItem = false;
                            item2.BeginGroup = false;
                            item2.Click += new EventHandler(this.ButtonCopyClick);
                        }
                        else
                        {
                            item2.GlobalItem = false;
                            item2.BeginGroup = true;
                            item2.Click += new EventHandler(this.ButtonCopyClick);
                            flag = false;
                        }
                        item2.Tag = item;
                        if (item2 is ButtonItem)
                        {
                            ((ButtonItem) item2).ImageFixedSize = new Size(0x10, 0x10);
                        }
                        this.m_ConfigureItem.SubItems.Insert(this.m_ConfigureItem.SubItems.Count - 1, item2);
                    }
                }
                Size popupSize = this.m_ConfigureItem.PopupSize;
                Point p = new Point(this.m_ConfigureItem.DisplayRectangle.Right, (this.m_ConfigureItem.DisplayRectangle.Top + (this.m_ConfigureItem.DisplayRectangle.Height / 2)) - popupSize.Height);
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    Point point2 = containerControl.PointToScreen(p);
                    ScreenInformation information = BarFunctions.ScreenFromControl(containerControl);
                    if (point2.Y < information.WorkingArea.Top)
                    {
                        p.Y = containerControl.PointToClient(information.WorkingArea.Location).Y;
                    }
                }
                this.m_ConfigureItem.PopupLocation = p;
            }
        }

        private void ConfigureItemClick(object sender, EventArgs e)
        {
            this.m_ConfigureItem.Expanded = !this.m_ConfigureItem.Expanded;
        }

        private void ConfigurePopupShowing(object sender, EventArgs e)
        {
            if ((this.ContainerControl is NavigationBar) && BarFunctions.IsOffice2007Style(this.EffectiveStyle))
            {
                ((MenuPanel) this.m_ConfigureItem.PopupControl).ColorScheme = ((NavigationBar) this.ContainerControl).GetColorScheme();
            }
            else
            {
                ((MenuPanel) this.m_ConfigureItem.PopupControl).ColorScheme = new ColorScheme(this.EffectiveStyle);
            }
        }

        public override BaseItem Copy()
        {
            NavigationBarContainer objCopy = new NavigationBarContainer();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        private void CreateConfigureButton(int y, int height)
        {
            if (this.m_ConfigureItemVisible)
            {
                if (this.m_ConfigureItem == null)
                {
                    ButtonItem item;
                    LocalizationManager manager = new LocalizationManager(base.GetOwner() as IOwnerLocalize);
                    this.m_ConfigureItem = new ButtonItem();
                    this.m_ConfigureItem.Image = new Bitmap(typeof(DotNetBarManager), "SystemImages.NavBarConfigure.png");
                    this.m_ConfigureItem.ImageFixedSize = this.m_ConfigureItem.Image.Size;
                    this.m_ConfigureItem.Style = base.m_Style;
                    this.m_ConfigureItem.ShowSubItems = false;
                    this.m_ConfigureItem.SetSystemItem(true);
                    this.m_ConfigureItem.ContainerState = eContainerState.NavigationPane;
                    if (this.m_ConfigureShowHideVisible)
                    {
                        item = new ButtonItem("sysShowMoreButtons") {
                            Image = new Bitmap(typeof(DotNetBarManager), "SystemImages.NavBarShowMore.png"),
                            Text = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarShowMoreButtons)
                        };
                        item.SetSystemItem(true);
                        item.Click += new EventHandler(this.OnShowMoreButtonsClick);
                        this.m_ConfigureItem.SubItems.Add(item);
                        item = new ButtonItem("sysShowFewerButtons") {
                            Image = new Bitmap(typeof(DotNetBarManager), "SystemImages.NavBarShowLess.png"),
                            Text = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarShowFewerButtons)
                        };
                        item.SetSystemItem(true);
                        item.Click += new EventHandler(this.OnShowFewerButtonsClick);
                        this.m_ConfigureItem.SubItems.Add(item);
                    }
                    if (this.m_ConfigureNavOptionsVisible)
                    {
                        item = new ButtonItem("sysNavPaneOptions") {
                            Text = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarOptions)
                        };
                        item.Click += new EventHandler(this.OnNavPaneOptionsClick);
                        item.SetSystemItem(true);
                        this.m_ConfigureItem.SubItems.Add(item);
                    }
                    if (this.m_ConfigureAddRemoveVisible)
                    {
                        CustomizeItem item2 = new CustomizeItem {
                            Name = "sysNavPaneAddRemove",
                            CustomizeItemVisible = false
                        };
                        this.m_ConfigureItem.SubItems.Add(item2);
                    }
                    this.m_ConfigureItem.SetParent(this);
                    this.m_ConfigureItem.Click += new EventHandler(this.ConfigureItemClick);
                    this.m_ConfigureItem.ExpandChange += new EventHandler(this.ConfigureExpandedChanged);
                    this.m_ConfigureItem.PopupShowing += new EventHandler(this.ConfigurePopupShowing);
                    this.m_ConfigureItem.PopupSide = ePopupSide.Right;
                    manager.Dispose();
                    BarBaseControl containerControl = this.ContainerControl as BarBaseControl;
                    this.m_ConfigureItem.PopupFont = ((containerControl == null) || (containerControl.Font == null)) ? SystemFonts.MenuFont : new Font(containerControl.Font, FontStyle.Regular);
                }
                this.m_ConfigureItem.PopupType = ePopupType.Menu;
                this.m_ConfigureItem.Displayed = true;
                this.m_ConfigureItem.HeightInternal = height;
                this.m_ConfigureItem.RecalcSize();
                this.m_ConfigureItem.LeftInternal = base.m_Rect.Right - this.m_ConfigureItem.WidthInternal;
                this.m_ConfigureItem.TopInternal = y;
                this.m_ConfigureItem.HeightInternal = height;
            }
        }

        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool Before)
        {
            DesignTimeProviderContainer.DrawReversibleMarker(this, iPos, Before);
        }

        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem dragItem) => 
            this.GetContainerInsertPosition(pScreen, dragItem);

        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
            DesignTimeProviderContainer.InsertItemAt(this, objItem, iPos, Before);
        }

        internal int GetChangeSizeHeight(bool reduceSize)
        {
            int heightInternal = 0;
            BaseItem resizeReferenceItem = this.GetResizeReferenceItem(reduceSize);
            if (resizeReferenceItem != null)
            {
                heightInternal = resizeReferenceItem.HeightInternal;
                if (((resizeReferenceItem is ButtonItem) && this.AutoSizeButtonImage) && (!this.ImageSizeSummaryLine.IsEmpty && !((ButtonItem) resizeReferenceItem).ImageFixedSize.IsEmpty))
                {
                    ButtonItem item2 = (ButtonItem) resizeReferenceItem;
                    item2.ImageFixedSize = Size.Empty;
                    item2.ButtonStyle = eButtonStyle.ImageAndText;
                    resizeReferenceItem.RecalcSize();
                    heightInternal = Math.Max(heightInternal, (resizeReferenceItem.HeightInternal + this.ItemPaddingBottom) + this.ItemPaddingTop);
                    item2.ImageFixedSize = item2.ImageFixedSize;
                    item2.ButtonStyle = item2.ButtonStyle;
                    item2.RecalcSize();
                }
            }
            return heightInternal;
        }

        private int GetConfigureItemWidth() => 
            ((this.m_ConfigureItem == null) || !this.m_ConfigureItemVisible) ? 0 : this.m_ConfigureItem.WidthInternal;

        protected virtual InsertPosition GetContainerInsertPosition(Point pScreen, BaseItem dragItem) => 
            DesignTimeProviderContainer.GetInsertPosition(this, pScreen, dragItem);

        internal BaseItem GetFirstVisibleItem()
        {
            BaseItem item2;
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || !current.Displayed)
                        {
                            continue;
                        }
                        item2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return item2;
        }

        internal BaseItem GetResizeReferenceItem(bool reduceSize)
        {
            BaseItem item2;
            if (reduceSize && (this.SummaryLineStartItemIndex > 1))
            {
                return this.SubItems[this.SummaryLineStartItemIndex - 1];
            }
            if (this.SummaryLineStartItemIndex >= 0)
            {
                return this.SubItems[this.SummaryLineStartItemIndex];
            }
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || !current.Displayed)
                        {
                            continue;
                        }
                        item2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return item2;
        }

        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            base.InternalKeyDown(objArg);
            ContainerKeyboardNavigation.ProcessKeyDown(this, objArg);
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if ((this.m_ConfigureItem != null) && (this.m_ConfigureItem.Expanded && (!ReferenceEquals(base.m_HotSubItem, this.m_ConfigureItem) && !this.DesignMode)))
            {
                this.m_ConfigureItem.Expanded = false;
            }
            base.InternalMouseDown(objArg);
        }

        public override void InternalMouseHover()
        {
            if ((this.m_ConfigureItem != null) && (this.m_ConfigureItem.Expanded && (!ReferenceEquals(base.m_HotSubItem, this.m_ConfigureItem) && this.DesignMode)))
            {
                this.m_ConfigureItem.Expanded = false;
            }
            base.InternalMouseHover();
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            if ((this.m_ConfigureItem == null) || (!this.m_ConfigureItem.DisplayRectangle.Contains(objArg.X, objArg.Y) || this.DesignMode))
            {
                base.InternalMouseMove(objArg);
            }
            else
            {
                BaseItem configureItem = this.m_ConfigureItem;
                if (ReferenceEquals(configureItem, base.m_HotSubItem))
                {
                    if (base.m_HotSubItem != null)
                    {
                        base.m_HotSubItem.InternalMouseMove(objArg);
                    }
                }
                else
                {
                    if (base.m_HotSubItem != null)
                    {
                        base.m_HotSubItem.InternalMouseLeave();
                        if ((configureItem != null) && base.m_HotSubItem.Expanded)
                        {
                            base.m_HotSubItem.Expanded = false;
                        }
                    }
                    if (configureItem == null)
                    {
                        base.m_HotSubItem = null;
                    }
                    else
                    {
                        if (base.m_AutoExpand)
                        {
                            BaseItem objA = this.ExpandedItem();
                            if ((objA != null) && !ReferenceEquals(objA, configureItem))
                            {
                                objA.Expanded = false;
                            }
                        }
                        configureItem.InternalMouseEnter();
                        configureItem.InternalMouseMove(objArg);
                        if (base.m_AutoExpand && (configureItem.Enabled && configureItem.ShowSubItems))
                        {
                            if (!(configureItem is PopupItem))
                            {
                                configureItem.Expanded = true;
                            }
                            else
                            {
                                PopupItem item3 = configureItem as PopupItem;
                                item3.PopupAnimation = ePopupAnimation.None;
                                configureItem.Expanded = true;
                                item3.PopupAnimation = item3.PopupAnimation;
                            }
                        }
                        base.m_HotSubItem = configureItem;
                    }
                }
            }
        }

        protected internal override void OnAfterItemRemoved(BaseItem item)
        {
            base.OnAfterItemRemoved(item);
            item.ContainerState = eContainerState.NotSet;
            item.DesignMarkerOrientation = eDesignMarkerOrientation.NotSet;
        }

        protected internal override void OnItemAdded(BaseItem item)
        {
            IOwnerItemEvents iOwnerItemEvents = base.GetIOwnerItemEvents();
            if (iOwnerItemEvents != null)
            {
                iOwnerItemEvents.InvokeItemAdded(item, new EventArgs());
            }
            item.ContainerState = eContainerState.NavigationPane;
            item.DesignMarkerOrientation = eDesignMarkerOrientation.Horizontal;
        }

        private void OnNavPaneOptionsClick(object sender, EventArgs e)
        {
            CollapseAll(sender as BaseItem);
            NavPaneOptions options = new NavPaneOptions();
            LocalizationManager manager = new LocalizationManager(base.GetOwner() as IOwnerLocalize);
            if (manager != null)
            {
                string defaultLocalizedString = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarDialogCancel);
                if (defaultLocalizedString != "")
                {
                    options.cmdCancel.Text = defaultLocalizedString;
                }
                defaultLocalizedString = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarDialogMoveDown);
                if (defaultLocalizedString != "")
                {
                    options.cmdMoveDown.Text = defaultLocalizedString;
                }
                defaultLocalizedString = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarDialogMoveUp);
                if (defaultLocalizedString != "")
                {
                    options.cmdMoveUp.Text = defaultLocalizedString;
                }
                defaultLocalizedString = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarDialogOK);
                if (defaultLocalizedString != "")
                {
                    options.cmdOK.Text = defaultLocalizedString;
                }
                defaultLocalizedString = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarDialogReset);
                if (defaultLocalizedString != "")
                {
                    options.cmdReset.Text = defaultLocalizedString;
                }
                defaultLocalizedString = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarDialogTitle);
                if (defaultLocalizedString != "")
                {
                    options.Text = defaultLocalizedString;
                }
                defaultLocalizedString = manager.GetDefaultLocalizedString(LocalizationKeys.NavBarDialogListLabel);
                if (defaultLocalizedString != "")
                {
                    options.labelListCaption.Text = defaultLocalizedString;
                }
            }
            options.StartPosition = FormStartPosition.CenterScreen;
            options.NavBarContainer = this;
            DialogResult result = options.ShowDialog();
            options.Dispose();
            if ((result == DialogResult.OK) && (this.ContainerControl is BarBaseControl))
            {
                ((BarBaseControl) this.ContainerControl).RecalcLayout();
            }
        }

        private void OnShowFewerButtonsClick(object sender, EventArgs e)
        {
            this.ShowFewerButtons();
            CollapseAll(sender as BaseItem);
        }

        private void OnShowMoreButtonsClick(object sender, EventArgs e)
        {
            this.ShowMoreButtons();
            CollapseAll(sender as BaseItem);
        }

        protected internal override void OnSubItemExpandChange(BaseItem objItem)
        {
            base.OnSubItemExpandChange(objItem);
            if (objItem.Expanded)
            {
                foreach (BaseItem item in this.SubItems)
                {
                    if (!ReferenceEquals(item, objItem) && ((item is PopupItem) && item.Expanded))
                    {
                        item.Expanded = false;
                    }
                }
            }
        }

        public override void OnSubItemImageSizeChanged(BaseItem objItem)
        {
        }

        internal void OptionsDialogClosed()
        {
            NavigationBar containerControl = this.ContainerControl as NavigationBar;
            if (containerControl != null)
            {
                containerControl.InvokeOptionsDialogClosed();
            }
        }

        public override void Paint(ItemPaintArgs pa)
        {
            if ((base.m_Rect.Width != 0) && (base.m_Rect.Height != 0))
            {
                eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
                if (((effectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(effectiveStyle)) && (pa.Renderer != null))
                {
                    Region clip = pa.Graphics.Clip;
                    pa.Graphics.ResetClip();
                    pa.Renderer.DrawNavPaneButtonBackground(new NavPaneRenderEventArgs(pa.Graphics, pa.ContainerControl.ClientRectangle));
                    pa.Graphics.Clip = clip;
                    if (clip != null)
                    {
                        clip.Dispose();
                    }
                }
                if ((this.m_ConfigureItem != null) && this.m_SummaryLineVisible)
                {
                    Rectangle r = new Rectangle(base.m_Rect.X, this.m_ConfigureItem.TopInternal, base.m_Rect.Width, this.m_ConfigureItem.HeightInternal);
                    this.PaintLineBackground(pa, r, effectiveStyle);
                }
                else if (this.m_BottomLineItemStartIndex >= 0)
                {
                    Rectangle r = new Rectangle(base.m_Rect.X, this.SubItems[this.m_BottomLineItemStartIndex].TopInternal, base.m_Rect.Width, this.SubItems[this.m_BottomLineItemStartIndex].HeightInternal);
                    this.PaintLineBackground(pa, r, effectiveStyle);
                }
                else if (this.m_SummaryLineVisible)
                {
                    int y = -1;
                    int num2 = this.SubItems.Count - 1;
                    while (true)
                    {
                        if (num2 >= 0)
                        {
                            BaseItem item = this.SubItems[num2];
                            if (!item.Visible || !item.Displayed)
                            {
                                num2--;
                                continue;
                            }
                            y = item.DisplayRectangle.Bottom;
                        }
                        if (y >= 0)
                        {
                            Rectangle r = new Rectangle(base.m_Rect.X, y, base.m_Rect.Width, base.m_Rect.Bottom - y);
                            this.PaintLineBackground(pa, r, effectiveStyle);
                            DisplayHelp.DrawLine(pa.Graphics, base.m_Rect.X, y, base.m_Rect.Right, y, pa.Colors.PanelBorder, 1);
                        }
                        break;
                    }
                }
                bool flag = (pa.Colors.ItemBackground.IsEmpty && pa.Colors.ItemBackground2.IsEmpty) && (effectiveStyle != eDotNetBarStyle.Office2010);
                for (int i = 0; i < this.SubItems.Count; i++)
                {
                    BaseItem item2 = this.SubItems[i];
                    if (item2.Visible && item2.Displayed)
                    {
                        if (flag)
                        {
                            if (BarFunctions.IsOffice2007Style(effectiveStyle) && (pa.Renderer != null))
                            {
                                pa.Renderer.DrawNavPaneButtonBackground(new NavPaneRenderEventArgs(pa.Graphics, item2.DisplayRectangle));
                            }
                            else
                            {
                                DisplayHelp.FillRectangle(pa.Graphics, item2.DisplayRectangle, pa.Colors.BarBackground, pa.Colors.BarBackground2, pa.Colors.BarBackgroundGradientAngle);
                            }
                        }
                        item2.Paint(pa);
                        if ((i > 0) && ((effectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(effectiveStyle)))
                        {
                            using (Pen pen = new Pen(pa.Colors.PanelBorder, 1f))
                            {
                                pa.Graphics.DrawLine(pen, base.m_Rect.Left, item2.TopInternal - 1, base.m_Rect.Right, item2.TopInternal - 1);
                            }
                        }
                    }
                }
                if (this.m_ConfigureItem != null)
                {
                    this.m_ConfigureItem.Paint(pa);
                }
            }
        }

        private void PaintLineBackground(ItemPaintArgs pa, Rectangle r, eDotNetBarStyle style)
        {
            if (BarFunctions.IsOffice2007Style(style) && (pa.Renderer != null))
            {
                pa.Renderer.DrawNavPaneButtonBackground(new NavPaneRenderEventArgs(pa.Graphics, r));
            }
            else if (!pa.Colors.ItemBackground.IsEmpty || !pa.Colors.ItemBackground2.IsEmpty)
            {
                DisplayHelp.FillRectangle(pa.Graphics, r, pa.Colors.ItemBackground, pa.Colors.ItemBackground2, pa.Colors.ItemBackgroundGradientAngle);
            }
            else if (!pa.Colors.BarBackground.IsEmpty || !pa.Colors.BarBackground2.IsEmpty)
            {
                DisplayHelp.FillRectangle(pa.Graphics, r, pa.Colors.BarBackground, pa.Colors.BarBackground2, pa.Colors.BarBackgroundGradientAngle);
            }
            if ((style != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(style))
            {
                using (Pen pen = new Pen(pa.Colors.PanelBorder, 1f))
                {
                    pa.Graphics.DrawLine(pen, r.Left, r.Top - 1, r.Right, r.Top - 1);
                }
            }
        }

        public override void RecalcSize()
        {
            base.m_RecalculatingSize = true;
            int height = 0;
            eDotNetBarStyle effectiveStyle = this.EffectiveStyle;
            int num2 = 1;
            int num3 = 0;
            BaseItem objA = null;
            this.CreateConfigureButton(base.m_Rect.Bottom, 0x20);
            foreach (BaseItem item2 in this.SubItems)
            {
                if (item2 is ButtonItem)
                {
                    ((ButtonItem) item2).ButtonStyle = eButtonStyle.ImageAndText;
                    ((ButtonItem) item2).ImageFixedSize = Size.Empty;
                }
                if (this.m_AutoSizeButtonImage && !this.m_ImageSizeSummaryLine.IsEmpty)
                {
                    ((ButtonItem) item2).ImageFixedSize = this.m_ImageSizeSummaryLine;
                }
                item2.RecalcSize();
                item2.HeightInternal += this.m_ItemPaddingTop + this.m_ItemPaddingBottom;
                if (item2.Visible)
                {
                    objA = item2;
                    if (item2.HeightInternal > height)
                    {
                        height = item2.HeightInternal;
                    }
                }
                if (this.m_AutoSizeButtonImage && !this.m_ImageSizeSummaryLine.IsEmpty)
                {
                    ((ButtonItem) item2).ImageFixedSize = Size.Empty;
                    item2.RecalcSize();
                    item2.HeightInternal += this.m_ItemPaddingTop + this.m_ItemPaddingBottom;
                }
            }
            int top = base.m_Rect.Top;
            int num5 = base.m_Rect.Left + num3;
            int num6 = 0;
            int num7 = this.WidthInternal - (num3 * 2);
            bool flag = false;
            bool flag2 = false;
            int index = -1;
            foreach (BaseItem item3 in this.SubItems)
            {
                if (!item3.Visible)
                {
                    item3.Displayed = false;
                    continue;
                }
                if (((top + item3.HeightInternal) + (ReferenceEquals(objA, item3) ? 0 : num2)) <= (base.m_Rect.Bottom - (this.m_SummaryLineVisible ? height : 0)))
                {
                    item3.TopInternal = top;
                    item3.LeftInternal = num5;
                    item3.WidthInternal = num7;
                    item3.Displayed = true;
                    top += item3.HeightInternal + num2;
                    num6 += item3.HeightInternal + num2;
                    if (ReferenceEquals(objA, item3))
                    {
                        num6 -= num2;
                    }
                    item3.DesignMarkerOrientation = eDesignMarkerOrientation.Vertical;
                    continue;
                }
                if (!this.m_SummaryLineVisible)
                {
                    item3.Displayed = false;
                    continue;
                }
                item3.DesignMarkerOrientation = eDesignMarkerOrientation.Horizontal;
                if (!flag)
                {
                    num6 += height;
                    flag = true;
                    index = this.SubItems.IndexOf(item3);
                }
                if (item3 is ButtonItem)
                {
                    ((ButtonItem) item3).ButtonStyle = eButtonStyle.Default;
                    if (this.m_AutoSizeButtonImage && !this.m_ImageSizeSummaryLine.IsEmpty)
                    {
                        ((ButtonItem) item3).ImageFixedSize = this.m_ImageSizeSummaryLine;
                    }
                    item3.RecalcSize();
                    item3.HeightInternal += this.m_ItemPaddingTop + this.m_ItemPaddingBottom;
                    if (effectiveStyle == eDotNetBarStyle.Office2010)
                    {
                        item3.WidthInternal += 4;
                    }
                    if (flag2 || ((num5 + item3.WidthInternal) > (base.m_Rect.Right - this.GetConfigureItemWidth())))
                    {
                        flag2 = true;
                        item3.Displayed = false;
                    }
                    else
                    {
                        item3.TopInternal = top;
                        item3.LeftInternal = num5;
                        item3.HeightInternal = height;
                        num5 += item3.WidthInternal;
                        item3.Displayed = true;
                    }
                }
            }
            height ??= 0x20;
            this.CreateConfigureButton(top, height);
            if (!flag && this.m_SummaryLineVisible)
            {
                num6 += height;
            }
            if (index >= 0)
            {
                num5 = base.m_Rect.Right - num3;
                if (this.m_ConfigureItem != null)
                {
                    num5 -= this.m_ConfigureItem.WidthInternal;
                }
                for (int i = this.SubItems.Count - 1; i >= index; i--)
                {
                    if (this.SubItems[i].Displayed)
                    {
                        num5 -= this.SubItems[i].WidthInternal;
                        this.SubItems[i].LeftInternal = num5;
                    }
                }
            }
            this.m_BottomLineItemStartIndex = index;
            num6 ??= 0x20;
            base.m_Rect.Height = num6;
            base.m_RecalculatingSize = false;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void RefreshImageSize()
        {
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageSizeSummaryLine() => 
            (this.m_ImageSizeSummaryLine.Width != 0x10) || (this.m_ImageSizeSummaryLine.Height != 0x10);

        public void ShowFewerButtons()
        {
            Control containerControl = this.ContainerControl as Control;
            if (containerControl != null)
            {
                int changeSizeHeight = this.GetChangeSizeHeight(true);
                if ((containerControl.Height - changeSizeHeight) > 0)
                {
                    containerControl.Height -= changeSizeHeight;
                }
            }
        }

        public void ShowMoreButtons()
        {
            Control containerControl = this.ContainerControl as Control;
            if (containerControl != null)
            {
                containerControl.Height += this.GetChangeSizeHeight(false) + 1;
            }
        }

        [Browsable(false)]
        public int SummaryLineStartItemIndex =>
            this.m_BottomLineItemStartIndex;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded
        {
            get => 
                base.Expanded;
            set
            {
                if (!value)
                {
                    foreach (BaseItem item in this.SubItems)
                    {
                        if (item.Expanded)
                        {
                            item.Expanded = false;
                        }
                    }
                    if ((this.m_ConfigureItem != null) && this.m_ConfigureItem.Expanded)
                    {
                        this.m_ConfigureItem.Expanded = false;
                    }
                }
            }
        }

        [Browsable(true), Category("Behavior"), Description("Indicates Configure Buttons button is visible."), DefaultValue(true), DevCoBrowsable(true)]
        public bool ConfigureItemVisible
        {
            get => 
                this.m_ConfigureItemVisible;
            set
            {
                if (this.m_ConfigureItemVisible != value)
                {
                    this.m_ConfigureItemVisible = value;
                    this.NeedRecalcSize = true;
                    if (!this.m_ConfigureItemVisible && (this.m_ConfigureItem != null))
                    {
                        this.m_ConfigureItem = null;
                    }
                }
            }
        }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether Show More Buttons and Show Fewer Buttons menu items are visible on Configure buttons menu."), DevCoBrowsable(true), Browsable(true)]
        public bool ConfigureShowHideVisible
        {
            get => 
                this.m_ConfigureShowHideVisible;
            set
            {
                if (this.m_ConfigureShowHideVisible != value)
                {
                    this.m_ConfigureShowHideVisible = value;
                    if (this.m_ConfigureItem != null)
                    {
                        if (this.m_ConfigureItem.Expanded)
                        {
                            this.m_ConfigureItem.Expanded = false;
                        }
                        this.m_ConfigureItem = null;
                        this.NeedRecalcSize = true;
                    }
                }
            }
        }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether Show More Buttons and Show Fewer Buttons menu items are visible on Configure buttons menu."), DevCoBrowsable(true), Browsable(true)]
        public bool ConfigureNavOptionsVisible
        {
            get => 
                this.m_ConfigureNavOptionsVisible;
            set
            {
                if (this.m_ConfigureNavOptionsVisible != value)
                {
                    this.m_ConfigureNavOptionsVisible = value;
                    if (this.m_ConfigureItem != null)
                    {
                        if (this.m_ConfigureItem.Expanded)
                        {
                            this.m_ConfigureItem.Expanded = false;
                        }
                        this.m_ConfigureItem = null;
                    }
                    this.NeedRecalcSize = true;
                }
            }
        }

        [DefaultValue(true), Browsable(true), Category("Behavior"), DevCoBrowsable(true), Description("Indicates whether Navigation Pane Add/Remove Buttons menu item is visible on Configure buttons menu.")]
        public bool ConfigureAddRemoveVisible
        {
            get => 
                this.m_ConfigureAddRemoveVisible;
            set
            {
                if (this.m_ConfigureAddRemoveVisible != value)
                {
                    this.m_ConfigureAddRemoveVisible = value;
                    if (this.m_ConfigureItem != null)
                    {
                        if (this.m_ConfigureItem.Expanded)
                        {
                            this.m_ConfigureItem.Expanded = false;
                        }
                        this.m_ConfigureItem = null;
                        this.NeedRecalcSize = true;
                    }
                }
            }
        }

        [Browsable(true), DefaultValue(2), DevCoBrowsable(true), Category("Layout"), Description("Indicates the padding in pixels at the top portion of the item.")]
        public int ItemPaddingTop
        {
            get => 
                this.m_ItemPaddingTop;
            set
            {
                this.m_ItemPaddingTop = value;
                this.NeedRecalcSize = true;
                if (this.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [Category("Layout"), DefaultValue(2), Description("Indicates the padding in pixels at the bottom of the item."), Browsable(true), DevCoBrowsable(true)]
        public int ItemPaddingBottom
        {
            get => 
                this.m_ItemPaddingBottom;
            set
            {
                this.m_ItemPaddingBottom = value;
                this.NeedRecalcSize = true;
                if (this.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [DevCoBrowsable(true), Description("Indicates whether images are automatically resized to size specified in ImageSizeSummaryLine when button is on the bottom summary line of navigation bar."), Browsable(true), Category("Appearance"), DefaultValue(true)]
        public bool AutoSizeButtonImage
        {
            get => 
                this.m_AutoSizeButtonImage;
            set
            {
                if (this.m_AutoSizeButtonImage != value)
                {
                    this.m_AutoSizeButtonImage = value;
                    this.NeedRecalcSize = true;
                    if (this.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Description("Indicates size of the image that will be use to resize images to when button button is on the bottom summary line of navigation bar and AutoSizeButtonImage=true."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public Size ImageSizeSummaryLine
        {
            get => 
                this.m_ImageSizeSummaryLine;
            set
            {
                this.m_ImageSizeSummaryLine = value;
                if (this.m_AutoSizeButtonImage)
                {
                    this.NeedRecalcSize = true;
                    if (this.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [DevCoBrowsable(true), Browsable(true), Category("Appearance"), Description("Indicates whether summary line is visible."), DefaultValue(true)]
        public bool SummaryLineVisible
        {
            get => 
                this.m_SummaryLineVisible;
            set
            {
                if (this.m_SummaryLineVisible != value)
                {
                    this.m_SummaryLineVisible = value;
                    this.NeedRecalcSize = true;
                    if (this.DesignMode)
                    {
                        this.Refresh();
                    }
                }
            }
        }
    }
}

