namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.Threading;
    using System.Windows.Forms;

    [ProvideProperty("GalleryGroup", typeof(BaseItem)), DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.GalleryContainerDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class GalleryContainer : ItemContainer, IExtenderProvider
    {
        private bool m_EnableGalleryPopup = true;
        private ButtonItem m_ScrollUp;
        private ButtonItem m_ScrollDown;
        private ButtonItem m_PopupGallery;
        private Size m_ScrollButtonSize = new Size(15, 20);
        private int m_ScrollButtonContentSpacing = 1;
        private Size m_DefaultSize = Size.Empty;
        private Point m_ScrollPosition = Point.Empty;
        private Size m_PopupGallerySize = Size.Empty;
        private ScrollBarCore m_ScrollBar;
        private bool m_PopupGalleryStyle;
        private Rectangle m_ViewRectangle = Rectangle.Empty;
        private Size m_RecommendedSize = Size.Empty;
        private bool m_StretchGallery;
        internal bool SystemGallery;
        private bool m_IncrementalSizing = true;
        private GalleryGroupCollection m_Groups;
        private bool m_ScrollAnimation = true;
        private ThreadUIOperation m_ThreadUI;
        private bool m_PopupUsesStandardScrollbars = true;
        private DotNetBarManager.PopupOpenEventHandler GalleryPopupOpen;
        private EventHandler GalleryPopupShowing;
        private EventHandler GalleryPopupClose;
        private EventHandler GalleryPopupFinalized;
        private bool m_MouseDownOnScrollBar;
        private bool _SettingScrollPosition;
        private Bitmap m_StateBitmap;
        private int m_AnimationEndPos;
        private int m_AnimationCurrentPos;
        private int m_AnimationStep;

        [Description("Occurs before the Gallery popup item is closed")]
        public event EventHandler GalleryPopupClose
        {
            add
            {
                EventHandler galleryPopupClose = this.GalleryPopupClose;
                while (true)
                {
                    EventHandler comparand = galleryPopupClose;
                    EventHandler handler3 = comparand + value;
                    galleryPopupClose = Interlocked.CompareExchange<EventHandler>(ref this.GalleryPopupClose, handler3, comparand);
                    if (ReferenceEquals(galleryPopupClose, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler galleryPopupClose = this.GalleryPopupClose;
                while (true)
                {
                    EventHandler comparand = galleryPopupClose;
                    EventHandler handler3 = comparand - value;
                    galleryPopupClose = Interlocked.CompareExchange<EventHandler>(ref this.GalleryPopupClose, handler3, comparand);
                    if (ReferenceEquals(galleryPopupClose, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after popup item has been closed.")]
        public event EventHandler GalleryPopupFinalized
        {
            add
            {
                EventHandler galleryPopupFinalized = this.GalleryPopupFinalized;
                while (true)
                {
                    EventHandler comparand = galleryPopupFinalized;
                    EventHandler handler3 = comparand + value;
                    galleryPopupFinalized = Interlocked.CompareExchange<EventHandler>(ref this.GalleryPopupFinalized, handler3, comparand);
                    if (ReferenceEquals(galleryPopupFinalized, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler galleryPopupFinalized = this.GalleryPopupFinalized;
                while (true)
                {
                    EventHandler comparand = galleryPopupFinalized;
                    EventHandler handler3 = comparand - value;
                    galleryPopupFinalized = Interlocked.CompareExchange<EventHandler>(ref this.GalleryPopupFinalized, handler3, comparand);
                    if (ReferenceEquals(galleryPopupFinalized, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Gallery popup item is about to open.")]
        public event DotNetBarManager.PopupOpenEventHandler GalleryPopupOpen
        {
            add
            {
                DotNetBarManager.PopupOpenEventHandler galleryPopupOpen = this.GalleryPopupOpen;
                while (true)
                {
                    DotNetBarManager.PopupOpenEventHandler comparand = galleryPopupOpen;
                    DotNetBarManager.PopupOpenEventHandler handler3 = comparand + value;
                    galleryPopupOpen = Interlocked.CompareExchange<DotNetBarManager.PopupOpenEventHandler>(ref this.GalleryPopupOpen, handler3, comparand);
                    if (ReferenceEquals(galleryPopupOpen, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                DotNetBarManager.PopupOpenEventHandler galleryPopupOpen = this.GalleryPopupOpen;
                while (true)
                {
                    DotNetBarManager.PopupOpenEventHandler comparand = galleryPopupOpen;
                    DotNetBarManager.PopupOpenEventHandler handler3 = comparand - value;
                    galleryPopupOpen = Interlocked.CompareExchange<DotNetBarManager.PopupOpenEventHandler>(ref this.GalleryPopupOpen, handler3, comparand);
                    if (ReferenceEquals(galleryPopupOpen, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs just before Gallery popup window is shown.")]
        public event EventHandler GalleryPopupShowing
        {
            add
            {
                EventHandler galleryPopupShowing = this.GalleryPopupShowing;
                while (true)
                {
                    EventHandler comparand = galleryPopupShowing;
                    EventHandler handler3 = comparand + value;
                    galleryPopupShowing = Interlocked.CompareExchange<EventHandler>(ref this.GalleryPopupShowing, handler3, comparand);
                    if (ReferenceEquals(galleryPopupShowing, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler galleryPopupShowing = this.GalleryPopupShowing;
                while (true)
                {
                    EventHandler comparand = galleryPopupShowing;
                    EventHandler handler3 = comparand - value;
                    galleryPopupShowing = Interlocked.CompareExchange<EventHandler>(ref this.GalleryPopupShowing, handler3, comparand);
                    if (ReferenceEquals(galleryPopupShowing, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public GalleryContainer()
        {
            this.m_DefaultSize = this.GetDefaultSize();
            this.m_PopupGallerySize = this.GetDefaultPopupSize();
            this.m_Groups = new GalleryGroupCollection();
            this.m_Groups.Owner = this;
            this.MultiLine = true;
            this.CreateButtons();
            base.MinimumSize = new Size((0x2a + this.m_ScrollButtonSize.Width) + this.m_ScrollButtonContentSpacing, this.m_DefaultSize.Height);
            this.m_ThreadUI = new ThreadUIOperation(new EventHandler(this.RecordStartState), new EventHandler(this.UpdateThreadedUI), new EventHandler(this.CleanupState));
        }

        private void ArrangePopupGroups(GalleryContainer gc)
        {
            foreach (GalleryGroup group in this.GetSortedGroupList())
            {
                if (group.Items.Count != 0)
                {
                    LabelItem item = this.CreateLabelForGroup(group);
                    gc.SubItems.Add(item);
                    ItemContainer container = this.CreateContainerFormGroup(group);
                    gc.SubItems.Add(container);
                }
            }
        }

        public bool CanExtend(object extendee)
        {
            BaseItem item = extendee as BaseItem;
            return ((item != null) ? this.SubItems.Contains(item) : false);
        }

        private void CleanupState(object sender, EventArgs e)
        {
            if (this.m_StateBitmap != null)
            {
                this.m_StateBitmap.Dispose();
                this.m_StateBitmap = null;
            }
        }

        private void ClearPopupGalleryItems()
        {
            if (!this.DesignMode)
            {
                foreach (BaseItem item in this.m_PopupGallery.SubItems)
                {
                    GalleryContainer container = item as GalleryContainer;
                    if ((container != null) && container.SystemGallery)
                    {
                        this.m_PopupGallery.SubItems.Remove(container);
                        container.Dispose();
                        break;
                    }
                }
            }
        }

        public override BaseItem Copy()
        {
            GalleryContainer objCopy = new GalleryContainer();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem c)
        {
            GalleryContainer container = c as GalleryContainer;
            container.DefaultSize = this.DefaultSize;
            container.PopupGallerySize = this.PopupGallerySize;
            container.StretchGallery = this.StretchGallery;
            container.PopupUsesStandardScrollbars = this.PopupUsesStandardScrollbars;
            foreach (BaseItem item in this.PopupGalleryItems)
            {
                container.PopupGalleryItems.Add(item.Copy());
            }
            base.CopyToItem(container);
            foreach (BaseItem item2 in container.SubItems)
            {
                item2.CollapseAllBeforeRaisingClick = false;
            }
            foreach (GalleryGroup group in this.GalleryGroups)
            {
                GalleryGroup tab = new GalleryGroup {
                    Name = group.Name,
                    Text = group.Text,
                    DisplayOrder = group.DisplayOrder
                };
                container.GalleryGroups.Add(tab);
                foreach (BaseItem item3 in group.Items)
                {
                    container.SetGalleryGroup(container.SubItems[item3.Name], tab);
                }
            }
        }

        private void CreateButtons()
        {
            this.m_ScrollUp = new ButtonItem("sysgalleryscrollup");
            this.m_ScrollUp.Text = "<expand direction=\"top\"/>";
            this.m_ScrollUp.Style = this.Style;
            this.m_ScrollUp.ColorTable = eButtonColor.OrangeWithBackground;
            this.m_ScrollUp.SetParent(this);
            this.m_ScrollUp.Click += new EventHandler(this.ScrollUp_Click);
            this.m_ScrollUp.ClickAutoRepeat = true;
            this.m_ScrollUp.ClickRepeatInterval = 200;
            this.m_ScrollUp.CanCustomize = false;
            this.m_ScrollUp.AutoCollapseOnClick = false;
            this.m_ScrollDown = new ButtonItem("sysgalleryscrolldown");
            this.m_ScrollDown.Text = "<expand direction=\"bottom\"/>";
            this.m_ScrollDown.Style = this.Style;
            this.m_ScrollDown.ColorTable = eButtonColor.OrangeWithBackground;
            this.m_ScrollDown.SetParent(this);
            this.m_ScrollDown.Click += new EventHandler(this.ScrollDown_Click);
            this.m_ScrollDown.ClickAutoRepeat = true;
            this.m_ScrollDown.ClickRepeatInterval = 200;
            this.m_ScrollDown.CanCustomize = false;
            this.m_ScrollDown.AutoCollapseOnClick = false;
            this.m_PopupGallery = new ButtonItem("sysgallerypopup");
            this.m_PopupGallery.Text = "<expand direction=\"popup\"/>";
            this.m_PopupGallery.ButtonStyle = eButtonStyle.TextOnlyAlways;
            this.m_PopupGallery.Style = this.Style;
            this.m_PopupGallery.ColorTable = eButtonColor.OrangeWithBackground;
            this.m_PopupGallery.SetParent(this);
            this.m_PopupGallery.Click += new EventHandler(this.PopupGallery_Click);
            this.m_PopupGallery.CanCustomize = false;
            this.m_PopupGallery.PopupOpen += new DotNetBarManager.PopupOpenEventHandler(this.PopupGallery_PopupOpen);
            this.m_PopupGallery.PopupShowing += new EventHandler(this.PopupGallery_PopupShowing);
            this.m_PopupGallery.PopupClose += new EventHandler(this.PopupGallery_PopupClose);
            this.m_PopupGallery.PopupFinalized += new EventHandler(this.PopupGallery_PopupFinalized);
        }

        private ItemContainer CreateContainerFormGroup(GalleryGroup g)
        {
            ItemContainer container = new ItemContainer {
                LayoutOrientation = eOrientation.Horizontal,
                MultiLine = true,
                Name = "container_" + g.Name
            };
            foreach (BaseItem item in g.Items)
            {
                container.SubItems.Add(item.Copy());
            }
            return container;
        }

        private LabelItem CreateLabelForGroup(GalleryGroup g)
        {
            LabelItem item = new LabelItem("label_" + g.Name, g.Text);
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                Office2007ColorTable colorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable;
                item.BackColor = colorTable.Gallery.GroupLabelBackground;
                item.ForeColor = colorTable.Gallery.GroupLabelText;
                item.SingleLineColor = colorTable.Gallery.GroupLabelBorder;
                item.BorderType = eBorderType.SingleLine;
                item.BorderSide = FastReport.DevComponents.DotNetBar.eBorderSide.Bottom;
                item.PaddingTop = 1;
                item.PaddingLeft = 10;
                item.PaddingBottom = 1;
            }
            return item;
        }

        protected override void Dispose(bool disposing)
        {
            this.m_ScrollUp.Click -= new EventHandler(this.ScrollUp_Click);
            this.m_ScrollDown.Click -= new EventHandler(this.ScrollDown_Click);
            this.m_PopupGallery.Click -= new EventHandler(this.PopupGallery_Click);
            this.m_PopupGallery.PopupOpen -= new DotNetBarManager.PopupOpenEventHandler(this.PopupGallery_PopupOpen);
            this.m_PopupGallery.PopupShowing -= new EventHandler(this.PopupGallery_PopupShowing);
            this.m_PopupGallery.PopupClose -= new EventHandler(this.PopupGallery_PopupClose);
            this.m_PopupGallery.PopupFinalized -= new EventHandler(this.PopupGallery_PopupFinalized);
            if (this.m_ScrollBar != null)
            {
                this.m_ScrollBar.Dispose();
                this.m_ScrollBar = null;
            }
            this.m_ThreadUI.Stop();
            base.Dispose(disposing);
        }

        private void EnableScrollButtons(Rectangle displayRect)
        {
            this.m_ScrollUp.Enabled = this.GetScrollPosition().Y != 0;
            if (this.m_PopupGalleryStyle && !this.m_PopupUsesStandardScrollbars)
            {
                this.m_ScrollUp.Visible = this.m_ScrollUp.Enabled;
                this.m_ScrollUp.Displayed = this.m_ScrollUp.Enabled;
            }
            this.m_ScrollDown.Enabled = (this.m_ViewRectangle.Bottom + this.GetScrollPosition().Y) > displayRect.Bottom;
            if (this.m_PopupGalleryStyle && !this.m_PopupUsesStandardScrollbars)
            {
                this.m_ScrollDown.Visible = this.m_ScrollDown.Enabled;
                this.m_ScrollDown.Displayed = this.m_ScrollDown.Enabled;
            }
        }

        public void EnsureVisible(BaseItem item)
        {
            if (item == null)
            {
                throw new NullReferenceException("Item must be non null value.");
            }
            int y = this.GetScrollPosition().Y;
            Rectangle clientRectangle = this.GetClientRectangle();
            if (!clientRectangle.IsEmpty && (((item.TopInternal + y) < clientRectangle.Y) || (item.Bounds.Bottom > clientRectangle.Bottom)))
            {
                int num2 = (clientRectangle.Top - item.TopInternal) + y;
                if (item.Bounds.Bottom > clientRectangle.Bottom)
                {
                    num2 = -((item.Bounds.Bottom - clientRectangle.Y) - clientRectangle.Height) + y;
                }
                if (Math.Abs(num2) <= 4)
                {
                    num2 = 0;
                }
                this.SetScrollPosition(num2);
            }
        }

        private unsafe Rectangle GetClientRectangle()
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            if (this.m_ScrollBar != null)
            {
                Rectangle* rectanglePtr1 = &displayRectangle;
                rectanglePtr1.Width -= this.m_ScrollBar.DisplayRectangle.Width;
            }
            if (!this.m_PopupGalleryStyle || this.m_PopupUsesStandardScrollbars)
            {
                if (this.m_ScrollUp != null)
                {
                    Rectangle* rectanglePtr5 = &displayRectangle;
                    rectanglePtr5.Width -= this.m_ScrollUp.WidthInternal;
                }
            }
            else
            {
                if (this.m_ScrollUp != null)
                {
                    Rectangle* rectanglePtr2 = &displayRectangle;
                    rectanglePtr2.Y += this.m_ScrollUp.HeightInternal;
                    Rectangle* rectanglePtr3 = &displayRectangle;
                    rectanglePtr3.Height -= this.m_ScrollUp.HeightInternal;
                }
                if (this.m_ScrollDown != null)
                {
                    Rectangle* rectanglePtr4 = &displayRectangle;
                    rectanglePtr4.Height -= this.m_ScrollDown.HeightInternal;
                }
            }
            return displayRectangle;
        }

        protected override InsertPosition GetContainerInsertPosition(Point pScreen, BaseItem dragItem)
        {
            InsertPosition insertPosition = DesignTimeProviderContainer.GetInsertPosition(this, pScreen, dragItem);
            if ((insertPosition == null) && this.m_PopupGallery.Expanded)
            {
                insertPosition = this.m_PopupGallery.GetInsertPosition(pScreen, dragItem);
            }
            return insertPosition;
        }

        protected override IContentLayout GetContentLayout()
        {
            SerialContentLayoutManager contentLayout = base.GetContentLayout() as SerialContentLayoutManager;
            if (contentLayout != null)
            {
                contentLayout.HorizontalFitContainerHeight = false;
            }
            return contentLayout;
        }

        private Size GetDefaultPopupSize() => 
            Size.Empty;

        private Size GetDefaultSize() => 
            new Size((140 + this.m_ScrollButtonSize.Width) + this.m_ScrollButtonContentSpacing, (this.m_ScrollButtonSize.Height * 3) - 2);

        protected override Size GetEmptyDesignTimeSize()
        {
            if (this.m_PopupGalleryStyle && !this.SystemGallery)
            {
                Size minimumSize = base.MinimumSize;
                if (!minimumSize.IsEmpty)
                {
                    return minimumSize;
                }
            }
            return base.GetEmptyDesignTimeSize();
        }

        [DefaultValue((string) null), Editor("FastReport.DevComponents.DotNetBar.Design.GalleryGroupTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public GalleryGroup GetGalleryGroup(BaseItem item) => 
            (item != null) ? this.GetItemGalleryGroup(item) : null;

        private GalleryGroup GetItemGalleryGroup(BaseItem item)
        {
            GalleryGroup group2;
            using (IEnumerator enumerator = this.m_Groups.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        GalleryGroup current = (GalleryGroup) enumerator.Current;
                        if (!current.Items.Contains(item))
                        {
                            continue;
                        }
                        group2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return group2;
        }

        protected override unsafe Rectangle GetLayoutRectangle(Rectangle bounds)
        {
            Rectangle rectangle = new Rectangle(bounds.Location, this.GetLayoutSize());
            if (this.m_PopupUsesStandardScrollbars || !this.m_PopupGalleryStyle)
            {
                Rectangle* rectanglePtr1 = &rectangle;
                rectanglePtr1.Width -= this.m_ScrollButtonSize.Width + this.m_ScrollButtonContentSpacing;
                if (this.IsRightToLeft)
                {
                    Rectangle* rectanglePtr2 = &rectangle;
                    rectanglePtr2.X += this.m_ScrollButtonSize.Width + this.m_ScrollButtonContentSpacing;
                }
            }
            bool dispose = false;
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(base.BackgroundStyle, out dispose);
            Rectangle* rectanglePtr3 = &rectangle;
            rectanglePtr3.X += ElementStyleLayout.LeftWhiteSpace(elementStyle);
            Rectangle* rectanglePtr4 = &rectangle;
            rectanglePtr4.Y += ElementStyleLayout.TopWhiteSpace(elementStyle);
            Rectangle* rectanglePtr5 = &rectangle;
            rectanglePtr5.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(elementStyle);
            Rectangle* rectanglePtr6 = &rectangle;
            rectanglePtr6.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(elementStyle);
            rectangle.Offset(this.GetScrollPosition());
            if (dispose)
            {
                elementStyle.Dispose();
            }
            return rectangle;
        }

        private Size GetLayoutSize()
        {
            if (!this.m_RecommendedSize.IsEmpty && ((this.m_RecommendedSize.Width >= base.MinimumSize.Width) && (this.m_RecommendedSize.Height >= base.MinimumSize.Height)))
            {
                return this.m_RecommendedSize;
            }
            Size defaultSize = this.m_DefaultSize;
            if (this.PopupGalleryStyle && !this.SystemGallery)
            {
                if (base.MinimumSize.Width > defaultSize.Width)
                {
                    defaultSize.Width = base.MinimumSize.Width;
                }
                if (base.MinimumSize.Height > defaultSize.Height)
                {
                    defaultSize.Height = base.MinimumSize.Height;
                }
            }
            return defaultSize;
        }

        private int GetNextScrollLine()
        {
            int scrollForItem;
            bool flag = false;
            int topInternal = 0;
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible)
                        {
                            continue;
                        }
                        if (!flag || (current.TopInternal <= topInternal))
                        {
                            if (flag || (current.TopInternal < this.TopInternal))
                            {
                                continue;
                            }
                            flag = true;
                            topInternal = current.TopInternal;
                            continue;
                        }
                        scrollForItem = this.GetScrollForItem(current);
                    }
                    else
                    {
                        return this.GetScrollPosition().Y;
                    }
                    break;
                }
            }
            return scrollForItem;
        }

        private unsafe Size GetPopupGallerySize(Point screenPos)
        {
            Size empty = Size.Empty;
            if ((this.DisplayRectangle.Width >= this.DefaultSize.Width) && !this.m_ViewRectangle.Size.IsEmpty)
            {
                empty = new Size(this.DisplayRectangle.Width, this.m_ViewRectangle.Height);
            }
            else
            {
                int width = this.DefaultSize.Width;
                int num2 = 0;
                foreach (BaseItem item in this.SubItems)
                {
                    if (item.Visible)
                    {
                        num2 += item.WidthInternal + base.ItemSpacing;
                        if (num2 > width)
                        {
                            break;
                        }
                    }
                }
                if (num2 > 0)
                {
                    width = num2;
                    if (this.m_PopupUsesStandardScrollbars)
                    {
                        width += this.m_ScrollButtonContentSpacing + this.m_ScrollButtonSize.Width;
                    }
                }
                empty = new Size(width, Math.Max(this.DefaultSize.Height, this.m_ViewRectangle.Height));
            }
            ScreenInformation information = null;
            information = BarFunctions.ScreenFromPoint(screenPos);
            if ((this.m_Groups.Count > 0) && ((information != null) && ((information.WorkingArea.Bottom - screenPos.Y) > empty.Height)))
            {
                empty.Height = information.WorkingArea.Bottom - screenPos.Y;
            }
            if (information != null)
            {
                int num3 = 0x10 + (this.PopupGalleryItems.Count * 0x1a);
                int num4 = 0;
                int num5 = 0;
                if ((screenPos.Y + empty.Height) > (information.WorkingArea.Bottom - num3))
                {
                    num4 = (screenPos.Y + empty.Height) - (information.WorkingArea.Bottom - num3);
                }
                if ((screenPos.X + empty.Width) > (information.WorkingArea.Right - num3))
                {
                    num5 = (screenPos.X + empty.Width) - (information.WorkingArea.Right - num3);
                }
                if ((empty.Width - num5) <= base.MinimumSize.Width)
                {
                    empty.Width = (base.MinimumSize.Width + this.m_ScrollButtonContentSpacing) + this.m_ScrollButtonSize.Width;
                }
                else
                {
                    Size* sizePtr1 = &empty;
                    sizePtr1.Width -= num5;
                }
                if ((empty.Height - num4) <= base.MinimumSize.Height)
                {
                    empty.Height = base.MinimumSize.Height;
                }
                else
                {
                    Size* sizePtr2 = &empty;
                    sizePtr2.Height -= num4;
                }
            }
            return empty;
        }

        private int GetPreviousScrollLine()
        {
            if (this.GetScrollPosition().Y != 0)
            {
                for (int i = this.SubItems.Count - 1; i >= 0; i--)
                {
                    BaseItem item = this.SubItems[i];
                    if (item.Visible && (item.TopInternal < this.TopInternal))
                    {
                        return this.GetScrollForItem(item);
                    }
                }
            }
            return 0;
        }

        private int GetScrollForItem(BaseItem item)
        {
            int num = (this.DisplayRectangle.Top - item.TopInternal) + this.GetScrollPosition().Y;
            if (Math.Abs(num) <= 4)
            {
                num = 0;
            }
            return num;
        }

        private int GetScrollLineHeight()
        {
            int heightInternal;
            int num = this.DisplayRectangle.Bottom + this.GetScrollPosition().Y;
            using (IEnumerator enumerator = this.SubItems.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || (current.TopInternal <= num))
                        {
                            continue;
                        }
                        heightInternal = current.HeightInternal;
                    }
                    else
                    {
                        return 0x18;
                    }
                    break;
                }
            }
            return heightInternal;
        }

        private Point GetScrollPosition() => 
            this.m_ScrollPosition;

        private ArrayList GetSortedGroupList()
        {
            ArrayList list = new ArrayList(this.m_Groups.Count);
            foreach (GalleryGroup group in this.m_Groups)
            {
                list.Add(group);
            }
            list.Sort(new GroupDisplayOrderComparer());
            return list;
        }

        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            if (this.IsGalleryPopupOpen)
            {
                this.m_PopupGallery.InternalKeyDown(objArg);
            }
            else
            {
                base.InternalKeyDown(objArg);
            }
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if (!base.IsDisposed)
            {
                this.m_MouseDownOnScrollBar = false;
                if (this.m_PopupGalleryStyle && this.m_PopupUsesStandardScrollbars)
                {
                    this.m_ScrollBar.MouseDown(objArg);
                    if (this.m_ScrollBar.DisplayRectangle.Contains(objArg.X, objArg.Y))
                    {
                        this.m_MouseDownOnScrollBar = true;
                    }
                }
                base.InternalMouseDown(objArg);
                if (this.DesignMode)
                {
                    if (this.m_ScrollUp.Enabled && this.m_ScrollUp.DisplayRectangle.Contains(objArg.X, objArg.Y))
                    {
                        this.ScrollUp();
                    }
                    else if (this.m_ScrollDown.Enabled && this.m_ScrollDown.DisplayRectangle.Contains(objArg.X, objArg.Y))
                    {
                        this.ScrollDown();
                    }
                    else if (this.m_PopupGallery.Enabled && this.m_PopupGallery.DisplayRectangle.Contains(objArg.X, objArg.Y))
                    {
                        this.PopupGallery();
                    }
                    else if ((this.m_ScrollBar != null) && this.m_ScrollBar.Visible)
                    {
                        if (this.m_ScrollBar.ThumbIncreaseRectangle.Contains(objArg.X, objArg.Y))
                        {
                            this.ScrollDown();
                        }
                        else if (this.m_ScrollBar.ThumbDecreaseRectangle.Contains(objArg.X, objArg.Y))
                        {
                            this.ScrollUp();
                        }
                    }
                }
            }
        }

        public override void InternalMouseLeave()
        {
            if (this.m_PopupGalleryStyle && (!base.IsDisposed && this.m_PopupUsesStandardScrollbars))
            {
                this.m_ScrollBar.MouseLeave();
            }
            base.InternalMouseLeave();
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            if (this.m_PopupGalleryStyle && (!base.IsDisposed && this.m_PopupUsesStandardScrollbars))
            {
                this.m_ScrollBar.MouseMove(objArg);
            }
            base.InternalMouseMove(objArg);
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            if (this.m_PopupGalleryStyle && (this.m_PopupUsesStandardScrollbars && !base.IsDisposed))
            {
                this.m_ScrollBar.MouseUp(objArg);
                if (this.m_ScrollBar.DisplayRectangle.Contains(objArg.X, objArg.Y) || this.m_MouseDownOnScrollBar)
                {
                    this.m_MouseDownOnScrollBar = false;
                    return;
                }
            }
            base.InternalMouseUp(objArg);
        }

        public override BaseItem ItemAtLocation(int x, int y)
        {
            if (this.DesignMode || (this.m_PopupGalleryStyle && this.m_PopupUsesStandardScrollbars))
            {
                if ((!this.DesignMode && (this.m_PopupGalleryStyle && (this.m_PopupUsesStandardScrollbars && (!this.SystemGallery && (IsOnPopup(this) && (this.m_ScrollBar != null)))))) && (this.m_ScrollBar.DisplayRectangle.Contains(x, y) || this.m_ScrollBar.IsMouseDown))
                {
                    return this;
                }
            }
            else
            {
                if (this.m_ScrollUp.DisplayRectangle.Contains(x, y) && this.m_ScrollUp.Visible)
                {
                    return this.m_ScrollUp;
                }
                if (this.m_ScrollDown.DisplayRectangle.Contains(x, y) && this.m_ScrollDown.Visible)
                {
                    return this.m_ScrollDown;
                }
                if (this.m_EnableGalleryPopup && this.m_PopupGallery.DisplayRectangle.Contains(x, y))
                {
                    return this.m_PopupGallery;
                }
            }
            return (!this.m_MouseDownOnScrollBar ? base.ItemAtLocation(x, y) : this);
        }

        protected override Rectangle LayoutItems(Rectangle bounds)
        {
            this.m_ViewRectangle = base.LayoutItems(bounds);
            if (this.m_ViewRectangle.Height < Math.Abs(this.m_ScrollPosition.Y))
            {
                this.SetScrollPosition(0);
            }
            Size layoutSize = this.GetLayoutSize();
            if (((this.SystemGallery && !this.EnableGalleryPopup) || base.IsOnMenu) && (layoutSize.Height > this.m_ViewRectangle.Height))
            {
                layoutSize.Height = this.m_ViewRectangle.Height;
            }
            if (this.m_IncrementalSizing && !this.PopupGalleryStyle)
            {
                layoutSize.Width = this.m_ViewRectangle.Width + (this.m_ScrollButtonSize.Width + this.m_ScrollButtonContentSpacing);
            }
            Rectangle r = new Rectangle(bounds.Location, layoutSize);
            int num = (this.m_ScrollButtonSize.Height * 2) - 1;
            if (this.m_EnableGalleryPopup)
            {
                num += this.m_ScrollButtonSize.Height - 1;
            }
            r.Height = Math.Max(num, r.Height);
            this.RepositionButtons(r);
            if (!this.m_PopupGalleryStyle || !this.m_PopupUsesStandardScrollbars)
            {
                this.EnableScrollButtons(r);
            }
            else if ((this.m_ViewRectangle.Bottom - r.Bottom) <= 0)
            {
                this.m_ScrollBar.Enabled = false;
            }
            else
            {
                this.m_ScrollBar.Enabled = true;
                this.m_ScrollBar.Maximum = this.m_ViewRectangle.Bottom - r.Bottom;
                this.m_ScrollBar.Minimum = 0;
                this.m_ScrollBar.SmallChange = this.GetScrollLineHeight();
                this.m_ScrollBar.LargeChange = (int) (this.m_ScrollBar.Maximum * (((float) r.Height) / ((float) this.m_ViewRectangle.Height)));
            }
            return r;
        }

        protected internal override void OnContainerChanged(object objOldContainer)
        {
            if (!this.SystemGallery && IsOnPopup(this))
            {
                this.SetScrollPosition(0);
                this.PopupGalleryStyle = true;
            }
            base.OnContainerChanged(objOldContainer);
        }

        protected override void OnDisplayedChanged()
        {
            if (!this.Displayed && (!this.SystemGallery && this.PopupGalleryStyle))
            {
                this.SetScrollPosition(0);
            }
            base.OnDisplayedChanged();
        }

        protected override void OnExternalSizeChange()
        {
            if (this.PopupGalleryStyle)
            {
                this.RepositionButtons(this.DisplayRectangle);
            }
            base.OnExternalSizeChange();
        }

        protected virtual void OnGalleryPopupClose(object sender, EventArgs e)
        {
            if (this.GalleryPopupClose != null)
            {
                this.GalleryPopupClose(sender, e);
            }
        }

        protected virtual void OnGalleryPopupFinalized(object sender, EventArgs e)
        {
            if (this.GalleryPopupFinalized != null)
            {
                this.GalleryPopupFinalized(sender, e);
            }
        }

        protected virtual void OnGalleryPopupOpen(object sender, PopupOpenEventArgs e)
        {
            if (this.GalleryPopupOpen != null)
            {
                this.GalleryPopupOpen(sender, e);
            }
        }

        protected virtual void OnGalleryPopupShowing(object sender, EventArgs e)
        {
            if (this.GalleryPopupShowing != null)
            {
                this.GalleryPopupShowing(sender, e);
            }
        }

        protected override void OnHotSubItemChanged(BaseItem newValue, BaseItem oldValue)
        {
            base.OnHotSubItemChanged(newValue, oldValue);
            if (((newValue != null) && !ReferenceEquals(newValue, oldValue)) && !this.GetClientRectangle().Contains(newValue.Bounds))
            {
                this.EnsureVisible(newValue);
            }
        }

        protected override void OnLeftLocationChanged(int oldValue)
        {
            base.OnLeftLocationChanged(oldValue);
            this.RepositionButtons(this.DisplayRectangle);
        }

        protected override void OnStyleChanged()
        {
            this.m_ScrollUp.Style = this.Style;
            this.m_ScrollDown.Style = this.Style;
            this.m_PopupGallery.Style = this.Style;
            if (BarFunctions.IsOffice2010Style(this.Style))
            {
                this.m_ScrollUp.Shape = new RoundRectangleShapeDescriptor();
                this.m_ScrollDown.Shape = new RoundRectangleShapeDescriptor();
                this.m_PopupGallery.Shape = new RoundRectangleShapeDescriptor();
            }
            else
            {
                this.m_ScrollUp.Shape = null;
                this.m_ScrollDown.Shape = null;
                this.m_PopupGallery.Shape = null;
            }
            base.OnStyleChanged();
        }

        protected override void OnTopLocationChanged(int oldValue)
        {
            base.OnTopLocationChanged(oldValue);
            this.RepositionButtons(this.DisplayRectangle);
        }

        protected internal override void OnVisibleChanged(bool newValue)
        {
            base.OnVisibleChanged(newValue);
            if (!newValue)
            {
                this.m_ThreadUI.Stop();
            }
        }

        public override void Paint(ItemPaintArgs p)
        {
            this.m_ThreadUI.StartReadOperation();
            try
            {
                if (this.m_StateBitmap == null)
                {
                    base.Paint(p);
                }
                else
                {
                    base.PaintBackground(p);
                    Graphics graphics = p.Graphics;
                    Rectangle clipRectangle = this.GetClipRectangle();
                    Region clip = graphics.Clip;
                    graphics.SetClip(clipRectangle, CombineMode.Intersect);
                    p.Graphics.DrawImage(this.m_StateBitmap, clipRectangle.X, clipRectangle.Y + this.m_AnimationCurrentPos);
                    if (clip != null)
                    {
                        graphics.Clip = clip;
                    }
                    else
                    {
                        graphics.ResetClip();
                    }
                }
            }
            finally
            {
                this.m_ThreadUI.EndReadOperation();
            }
            if (this.m_PopupGalleryStyle && this.m_PopupUsesStandardScrollbars)
            {
                this.m_ScrollBar.ParentControl ??= p.ContainerControl;
                this.m_ScrollBar.Paint(p);
            }
            else
            {
                if (this.m_ScrollUp.Visible)
                {
                    this.m_ScrollUp.Paint(p);
                }
                if (this.m_ScrollDown.Visible)
                {
                    this.m_ScrollDown.Paint(p);
                }
                if (this.m_EnableGalleryPopup)
                {
                    this.m_PopupGallery.Paint(p);
                }
            }
        }

        public void PopupGallery()
        {
            if (this.m_PopupGallery.Expanded)
            {
                this.m_PopupGallery.Expanded = false;
            }
            else if (this.DesignMode)
            {
                this.m_PopupGallery.Expanded = true;
            }
            else
            {
                Point screenPos = (this.ContainerControl as Control).PointToScreen(this.DisplayRectangle.Location);
                GalleryContainer gc = null;
                if (this.m_Groups.Count <= 0)
                {
                    gc = this.Copy() as GalleryContainer;
                }
                else
                {
                    gc = new GalleryContainer {
                        DefaultSize = this.DefaultSize,
                        StretchGallery = this.StretchGallery,
                        MultiLine = false,
                        LayoutOrientation = eOrientation.Vertical
                    };
                    foreach (BaseItem item in this.PopupGalleryItems)
                    {
                        gc.PopupGalleryItems.Add(item.Copy());
                    }
                    this.ArrangePopupGroups(gc);
                }
                gc.EnableGalleryPopup = false;
                gc.SystemGallery = true;
                gc.IncrementalSizing = false;
                gc.PopupUsesStandardScrollbars = this.m_PopupUsesStandardScrollbars;
                gc.DefaultSize = !this.PopupGallerySize.IsEmpty ? this.PopupGallerySize : this.GetPopupGallerySize(screenPos);
                gc.BackgroundStyle.Reset();
                gc.PopupGalleryStyle = true;
                this.m_PopupGallery.SubItems.Insert(0, gc);
                this.m_PopupGallery.PopupMenu(screenPos);
            }
        }

        private void PopupGallery_Click(object sender, EventArgs e)
        {
            this.PopupGallery();
        }

        private void PopupGallery_PopupClose(object sender, EventArgs e)
        {
            this.OnGalleryPopupClose(sender, e);
            this.RestoreGalleryItems();
        }

        private void PopupGallery_PopupFinalized(object sender, EventArgs e)
        {
            this.OnGalleryPopupFinalized(sender, e);
            this.ClearPopupGalleryItems();
        }

        private void PopupGallery_PopupOpen(object sender, PopupOpenEventArgs e)
        {
            this.OnGalleryPopupOpen(sender, e);
        }

        private void PopupGallery_PopupShowing(object sender, EventArgs e)
        {
            this.OnGalleryPopupShowing(sender, e);
        }

        private void PopupScrollBar_ValueChanged(object sender, EventArgs e)
        {
            if (!this._SettingScrollPosition)
            {
                this.SetScrollPosition(-this.m_ScrollBar.Value);
            }
        }

        private void RecordStartState(object sender, EventArgs e)
        {
            this.m_StateBitmap = new Bitmap(this.m_ViewRectangle.Width, this.m_ViewRectangle.Height, PixelFormat.Format32bppPArgb);
            Graphics source = Graphics.FromImage(this.m_StateBitmap);
            BufferedBitmap bitmap = new BufferedBitmap(source, new Rectangle(0, 0, this.m_ViewRectangle.Width, this.m_ViewRectangle.Height));
            Graphics graphics = bitmap.Graphics;
            Color empty = Color.Empty;
            try
            {
                bool dispose = false;
                ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(base.BackgroundStyle, out dispose);
                empty = elementStyle.BackColor.IsEmpty ? (((elementStyle.BackColorBlend.Count <= 0) || elementStyle.BackColorBlend[0].Color.IsEmpty) ? Color.WhiteSmoke : elementStyle.BackColorBlend[0].Color) : elementStyle.BackColor;
                if (!empty.IsEmpty)
                {
                    using (SolidBrush brush = new SolidBrush(empty))
                    {
                        graphics.FillRectangle(brush, 0, 0, this.m_StateBitmap.Width, this.m_StateBitmap.Height);
                    }
                }
                Control containerControl = this.ContainerControl as Control;
                bool antiAlias = false;
                ItemPaintArgs p = null;
                switch (containerControl)
                {
                    case (ItemControl _):
                        antiAlias = ((ItemControl) containerControl).AntiAlias;
                        p = ((ItemControl) containerControl).GetItemPaintArgs(graphics);
                        break;

                    case (Bar _):
                        antiAlias = ((Bar) containerControl).AntiAlias;
                        p = ((Bar) containerControl).GetItemPaintArgs(graphics);
                        break;

                    case (ButtonX _):
                        antiAlias = ((ButtonX) containerControl).AntiAlias;
                        p = ((ButtonX) containerControl).GetItemPaintArgs(graphics);
                        break;

                    case (MenuPanel _):
                        antiAlias = ((MenuPanel) containerControl).AntiAlias;
                        p = ((MenuPanel) containerControl).GetItemPaintArgs(graphics);
                        break;
                }
                Rectangle clipRectangle = this.GetClipRectangle();
                Matrix matrix = new Matrix();
                matrix.Translate((float) -(clipRectangle.X + this.m_ScrollPosition.X), (float) -(clipRectangle.Y + this.m_ScrollPosition.Y), MatrixOrder.Append);
                graphics.Transform = matrix;
                if (antiAlias)
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
                if (p == null)
                {
                    this.m_StateBitmap.Dispose();
                    this.m_StateBitmap = null;
                }
                base.GetItemDisplay().Paint((ItemContainer) this, p);
                bitmap.Render(source);
                if (dispose)
                {
                    elementStyle.Dispose();
                }
            }
            finally
            {
                graphics = null;
                bitmap.Dispose();
                source.Dispose();
            }
            if (!empty.IsEmpty)
            {
                this.m_StateBitmap.MakeTransparent(empty);
            }
        }

        private unsafe void RepositionButtons(Rectangle r)
        {
            int x = r.Right - this.m_ScrollButtonSize.Width;
            int y = r.Y;
            if (this.IsRightToLeft)
            {
                x = r.X + this.m_ScrollButtonSize.Width;
            }
            if (!this.m_ViewRectangle.IsEmpty)
            {
                if (this.m_ViewRectangle.Y != r.Y)
                {
                    this.m_ViewRectangle.Y = r.Y;
                }
                if (this.m_ViewRectangle.X != r.X)
                {
                    this.m_ViewRectangle.X = r.X;
                }
            }
            if (this.m_PopupGalleryStyle && (this.m_ScrollBar != null))
            {
                bool dispose = false;
                ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(base.BackgroundStyle, out dispose);
                x -= ElementStyleLayout.RightWhiteSpace(elementStyle);
                Rectangle* rectanglePtr1 = &r;
                rectanglePtr1.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(elementStyle);
                this.m_ScrollBar.DisplayRectangle = new Rectangle(x, y + ElementStyleLayout.TopWhiteSpace(elementStyle), this.m_ScrollButtonSize.Width, r.Height);
                if (dispose)
                {
                    elementStyle.Dispose();
                }
            }
            else if (this.m_PopupGalleryStyle && !this.m_PopupUsesStandardScrollbars)
            {
                Size size = new Size(r.Width, 12);
                this.m_ScrollUp.RecalcSize();
                this.m_ScrollUp.Size = size;
                this.m_ScrollUp.SetDisplayRectangle(new Rectangle(r.X, r.Y, size.Width, size.Height));
                this.m_ScrollDown.RecalcSize();
                this.m_ScrollDown.Size = size;
                this.m_ScrollDown.SetDisplayRectangle(new Rectangle(r.X, r.Bottom - size.Height, size.Width, size.Height));
            }
            else
            {
                Rectangle rectangle = new Rectangle(x, y, this.m_ScrollButtonSize.Width, this.m_ScrollButtonSize.Height);
                this.m_ScrollUp.Displayed = true;
                this.m_ScrollUp.RecalcSize();
                this.m_ScrollUp.Size = rectangle.Size;
                this.m_ScrollUp.SetDisplayRectangle(rectangle);
                if (!this.m_EnableGalleryPopup)
                {
                    this.m_PopupGallery.Displayed = false;
                    rectangle = new Rectangle(x, r.Bottom - this.m_ScrollButtonSize.Height, this.m_ScrollButtonSize.Width, this.m_ScrollButtonSize.Height);
                }
                else
                {
                    rectangle = new Rectangle(x, r.Bottom - this.m_ScrollButtonSize.Height, this.m_ScrollButtonSize.Width, this.m_ScrollButtonSize.Height);
                    this.m_PopupGallery.Displayed = true;
                    this.m_PopupGallery.RecalcSize();
                    this.m_PopupGallery.Size = rectangle.Size;
                    this.m_PopupGallery.SetDisplayRectangle(rectangle);
                    rectangle.Offset(0, -(this.m_ScrollButtonSize.Height - 1));
                }
                this.m_ScrollDown.Displayed = true;
                this.m_ScrollDown.RecalcSize();
                this.m_ScrollDown.Size = rectangle.Size;
                this.m_ScrollDown.SetDisplayRectangle(rectangle);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDefaultSize()
        {
            TypeDescriptor.GetProperties(this)["DefaultSize"].SetValue(this, this.GetDefaultSize());
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPopupGallerySize()
        {
            TypeDescriptor.GetProperties(this)["PopupGallerySize"].SetValue(this, this.GetDefaultPopupSize());
        }

        private void RestoreGalleryItems()
        {
        }

        public void ScrollDown()
        {
            this.SetScrollPosition(this.GetNextScrollLine());
        }

        private void ScrollDown_Click(object sender, EventArgs e)
        {
            this.ScrollDown();
        }

        internal bool ScrollHitTest(int x, int y) => 
            (!this.m_ScrollUp.Enabled || !this.m_ScrollUp.DisplayRectangle.Contains(x, y)) ? ((!this.m_ScrollDown.Enabled || !this.m_ScrollDown.DisplayRectangle.Contains(x, y)) ? (((this.m_ScrollBar != null) && this.m_ScrollBar.Visible) && (!this.m_ScrollBar.ThumbIncreaseRectangle.Contains(x, y) ? this.m_ScrollBar.ThumbDecreaseRectangle.Contains(x, y) : true)) : true) : true;

        public void ScrollUp()
        {
            this.SetScrollPosition(this.GetPreviousScrollLine());
        }

        private void ScrollUp_Click(object sender, EventArgs e)
        {
            this.ScrollUp();
        }

        public void SetGalleryGroup(BaseItem item, GalleryGroup group)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item argument cannot be null.");
            }
            if (group == null)
            {
                GalleryGroup itemGalleryGroup = this.GetItemGalleryGroup(item);
                if (itemGalleryGroup != null)
                {
                    itemGalleryGroup.Items.Remove(item);
                }
            }
            else
            {
                GalleryGroup itemGalleryGroup = this.GetItemGalleryGroup(item);
                if (itemGalleryGroup != null)
                {
                    itemGalleryGroup.Items.Remove(item);
                }
                group.Items.Add(item);
            }
        }

        private void SetScrollPosition(int y)
        {
            if (this.m_ScrollPosition.Y != y)
            {
                this._SettingScrollPosition = true;
                int num = y - this.m_ScrollPosition.Y;
                int start = this.m_ScrollPosition.Y;
                this.m_ScrollPosition.Y = y;
                base.OffsetSubItems(new Point(0, num));
                if (!this.m_PopupGalleryStyle || !this.m_PopupUsesStandardScrollbars)
                {
                    this.EnableScrollButtons(this.DisplayRectangle);
                }
                if (this.IsAnimationEnabled)
                {
                    this.StartAnimation(start, y);
                }
                else
                {
                    this.Refresh();
                }
                if ((this.m_ScrollBar != null) && (this.m_ScrollBar.Value != -y))
                {
                    this.m_ScrollBar.Value = -y;
                }
                this._SettingScrollPosition = false;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDefaultSize() => 
            this.m_DefaultSize != this.GetDefaultSize();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePopupGallerySize() => 
            this.m_PopupGallerySize != this.GetDefaultPopupSize();

        private void StartAnimation(int start, int end)
        {
            this.m_AnimationEndPos = end;
            this.m_AnimationCurrentPos = start;
            this.m_AnimationStep = Math.Max(8, Math.Abs((int) (end - start)) / 3);
            if (end < start)
            {
                this.m_AnimationStep *= -1;
            }
            this.m_ThreadUI.Start();
        }

        private void UpdateThreadedUI(object sender, EventArgs e)
        {
            this.m_AnimationCurrentPos += this.m_AnimationStep;
            if ((((this.m_AnimationCurrentPos <= this.m_AnimationEndPos) && ((this.m_AnimationEndPos < 0) && (this.m_AnimationStep < 0))) || (((this.m_AnimationCurrentPos >= this.m_AnimationEndPos) && ((this.m_AnimationEndPos >= 0) && (this.m_AnimationStep > 0))) || ((this.m_AnimationCurrentPos >= this.m_AnimationEndPos) && ((this.m_AnimationEndPos < 0) && (this.m_AnimationStep > 0))))) || ((this.m_AnimationCurrentPos <= this.m_AnimationEndPos) && ((this.m_AnimationEndPos >= 0) && (this.m_AnimationStep < 0))))
            {
                this.m_ThreadUI.Stop();
            }
            Control containerControl = this.ContainerControl as Control;
            if (containerControl != null)
            {
                containerControl.Invalidate(this.DisplayRectangle);
            }
        }

        internal bool PopupGalleryStyle
        {
            get => 
                this.m_PopupGalleryStyle;
            set
            {
                this.m_PopupGalleryStyle = value;
                if (this.m_ScrollBar != null)
                {
                    this.m_ScrollBar.Dispose();
                    this.m_ScrollBar = null;
                }
                if (this.m_PopupGalleryStyle && this.m_PopupUsesStandardScrollbars)
                {
                    this.m_ScrollBar = new ScrollBarCore();
                    this.m_ScrollBar.ValueChanged += new EventHandler(this.PopupScrollBar_ValueChanged);
                }
            }
        }

        internal Size RecommendedSize
        {
            get => 
                this.m_RecommendedSize;
            set => 
                this.m_RecommendedSize = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public Rectangle PopupGalleryButtonBounds =>
            this.m_PopupGallery.DisplayRectangle;

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ButtonItem PopupGalleryItem =>
            this.m_PopupGallery;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Category("Layout"), Browsable(false), DefaultValue(0)]
        public override eOrientation LayoutOrientation
        {
            get => 
                base.LayoutOrientation;
            set => 
                base.LayoutOrientation = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override eHorizontalItemsAlignment HorizontalItemAlignment
        {
            get => 
                base.HorizontalItemAlignment;
            set => 
                base.HorizontalItemAlignment = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override eVerticalItemsAlignment VerticalItemAlignment
        {
            get => 
                base.VerticalItemAlignment;
            set => 
                base.VerticalItemAlignment = value;
        }

        [Description("Indicates whether items in horizontal layout are wrapped into the new line when they cannot fit allotted container size."), Browsable(true), DefaultValue(true), Category("Layout")]
        public override bool MultiLine
        {
            get => 
                base.MultiLine;
            set => 
                base.MultiLine = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool ResizeItemsToFit
        {
            get => 
                base.ResizeItemsToFit;
            set => 
                base.ResizeItemsToFit = value;
        }

        [Browsable(true), Description("Indicates whether Gallery when on popup is using standard scrollbars to scroll the content."), Category("Appearance"), DefaultValue(true)]
        public bool PopupUsesStandardScrollbars
        {
            get => 
                this.m_PopupUsesStandardScrollbars;
            set => 
                this.m_PopupUsesStandardScrollbars = value;
        }

        [DefaultValue(true), Description("Indicates whether gallery is using incremental sizing when stretched."), Browsable(true), Category("Layout")]
        public bool IncrementalSizing
        {
            get => 
                this.m_IncrementalSizing;
            set
            {
                this.m_IncrementalSizing = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [Browsable(true), Category("Layout"), Description("Indicates whether Gallery width is determined based on the Ribbon container size."), DefaultValue(false)]
        public bool StretchGallery
        {
            get => 
                this.m_StretchGallery;
            set
            {
                if (this.m_StretchGallery != value)
                {
                    this.m_StretchGallery = value;
                    RibbonBar containerControl = this.ContainerControl as RibbonBar;
                    if (containerControl != null)
                    {
                        if (this.m_StretchGallery)
                        {
                            containerControl.GalleryStretch ??= this;
                        }
                        else if (ReferenceEquals(containerControl.GalleryStretch, this))
                        {
                            containerControl.GalleryStretch = null;
                        }
                    }
                    this.NeedRecalcSize = true;
                    base.OnAppearanceChanged();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public SubItemsCollection PopupGalleryItems =>
            this.m_PopupGallery.SubItems;

        [Browsable(true), Description("Indicates the default size of the gallery."), Category("Layout")]
        public Size DefaultSize
        {
            get => 
                this.m_DefaultSize;
            set
            {
                this.m_DefaultSize = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        [Description("Indicates the default size of the gallery when gallery is displayed on the popup menu."), Browsable(true), Category("Layout")]
        public Size PopupGallerySize
        {
            get => 
                this.m_PopupGallerySize;
            set => 
                this.m_PopupGallerySize = value;
        }

        [DefaultValue(true), Description("Indicates whether gallery can be displayed on the popup."), Browsable(true), Category("Gallery")]
        public bool EnableGalleryPopup
        {
            get => 
                this.m_EnableGalleryPopup;
            set
            {
                this.m_EnableGalleryPopup = value;
                this.NeedRecalcSize = true;
                base.OnAppearanceChanged();
            }
        }

        internal ScrollBarCore ScrollBarControl =>
            this.m_ScrollBar;

        internal bool IsAtMinimumSize =>
            (!this.m_IncrementalSizing || (this.SubItems.Count <= 0)) ? (this.WidthInternal <= base.MinimumSize.Width) : ((this.WidthInternal - this.SubItems[0].WidthInternal) <= base.MinimumSize.Width);

        public override Rectangle Bounds
        {
            get => 
                base.Bounds;
            set
            {
                base.Bounds = value;
                this.RepositionButtons(this.DisplayRectangle);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded
        {
            get => 
                base.m_Expanded;
            set
            {
                base.Expanded = value;
                if (!value && this.m_PopupGallery.Expanded)
                {
                    this.m_PopupGallery.Expanded = false;
                }
            }
        }

        [Browsable(false)]
        public bool IsGalleryPopupOpen =>
            this.m_PopupGallery.Expanded;

        [Browsable(true), DefaultValue(""), Description("Indicates the Key Tips access key or keys for the item when on Ribbon Control or Ribbon Bar."), Category("Appearance")]
        public override string KeyTips
        {
            get => 
                base.KeyTips;
            set => 
                base.KeyTips = value;
        }

        private bool IsAnimationEnabled =>
            !this.DesignMode && (this.m_ScrollAnimation && (this.Displayed && (!TextDrawing.UseTextRenderer && (!NativeFunctions.IsTerminalSession() && this.m_ScrollAnimation))));

        [DefaultValue(true), Browsable(true), Category("Animation"), Description("Indicates whether scroll animation is enabled.")]
        public bool ScrollAnimation
        {
            get => 
                this.m_ScrollAnimation;
            set => 
                this.m_ScrollAnimation = value;
        }

        [Description("Gets the collection of GalleryGroup objects associated with this gallery."), Browsable(false), Editor("FastReport.DevComponents.DotNetBar.Design.GalleryGroupCollectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Groups")]
        public GalleryGroupCollection GalleryGroups =>
            this.m_Groups;

        private class GroupDisplayOrderComparer : IComparer
        {
            int IComparer.Compare(object x, object y) => 
                (!(x is GalleryGroup) || !(y is GalleryGroup)) ? new CaseInsensitiveComparer().Compare(x, y) : (((GalleryGroup) x).DisplayOrder - ((GalleryGroup) y).DisplayOrder);
        }
    }
}

