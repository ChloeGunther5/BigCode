namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.RibbonBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(RibbonBar), "Ribbon.RibbonBar.ico"), ToolboxItem(true)]
    public class RibbonBar : ItemControl
    {
        private EventHandler LaunchDialog;
        private OverflowButtonEventHandler OverflowButtonSetup;
        private OverflowButtonEventHandler OverflowButtonSetupComplete;
        private OverflowButtonEventHandler OverflowButtonDestroy;
        private EventHandler DialogLauncherMouseEnter;
        private EventHandler DialogLauncherMouseLeave;
        private EventHandler DialogLauncherMouseHover;
        private MouseEventHandler DialogLauncherMouseDown;
        private ItemContainer m_ItemContainer;
        private Rectangle m_TitleRectangle;
        private ElementStyle m_TitleStyle;
        private ElementStyle m_TitleStyleMouseOver;
        private SimpleElement m_TitleElement;
        private bool m_DialogLauncherVisible;
        private Rectangle m_DialogLauncherRect;
        private Image m_DialogLauncherButton;
        private Image m_DialogLauncherMouseOverButton;
        private bool m_MouseOverDialogLauncher;
        private bool m_AutoOverflow;
        private RibbonOverflowButtonItem m_OverflowButton;
        private RibbonBar m_OverflowRibbonBar;
        private string m_OverflowButtonText;
        private Image m_OverflowButtonImage;
        private int m_ResizeOrderIndex;
        private bool m_SuspendRecalcSize;
        private int m_MaximumOverflowTextLength;
        private Size m_BeforeOverflowSize;
        private bool m_MouseOver;
        private ElementStyle m_BackgroundMouseOverStyle;
        private eRibbonTitlePosition m_TitlePosition;
        private bool m_TitleVisible;
        private bool m_EnableDragDrop;
        private ElementStyle m_DefaultBackgroundStyle;
        private ElementStyle m_DefaultBackgroundMouseOverStyle;
        private ElementStyle m_DefaultTitleStyle;
        private ElementStyle m_DefaultTitleStyleMouseOver;
        private bool m_CanCustomize;
        private ArrayList m_AutoSizeBagList;
        private bool m_AutoSizeItems;
        private Size m_FullItemsSize;
        private Size m_LastReducedSize;
        private string m_DialogLauncherAccessibleName;
        private bool m_IsOverflowRibbon;
        private GalleryContainer m_GalleryStretch;
        private Timer m_MouseOverTimer;
        private bool m_BackgroundHoverEnabled;
        private bool m_UseSpecKeyTipsPositioning;
        private ButtonItem _QatButtonParent;
        private bool _IsOnQat;
        private eVerticalItemsAlignment m_OriginalVerticalItemAlign;
        private eOrientation m_OriginalLayoutOrientation;
        private eHorizontalItemsAlignment m_OriginalHorizontalItemAlign;
        private RibbonBar _OverflowParent;
        private string _DialogLauncherKeyTip;
        private Bitmap m_FadeImageState;
        private int m_FadeDirection;
        private int m_FadeAlpha;
        private bool m_FadeAnimation;
        private ReaderWriterLock m_FadeImageLock;
        private string m_LicenseKey;

        [Description("Occurs when mouse is pressed over the dialog launcher button.")]
        public event MouseEventHandler DialogLauncherMouseDown;

        [Description("")]
        public event EventHandler DialogLauncherMouseEnter;

        [Description("Occurs when mouse hovers over the dialog launcher button.")]
        public event EventHandler DialogLauncherMouseHover;

        [Description("Occurs when mouse leaves dialog launcher button.")]
        public event EventHandler DialogLauncherMouseLeave;

        [Description("Occurs when dialog launcher button in title bar is clicked. Use DialogLauncherVisible property to show the button in title bar.")]
        public event EventHandler LaunchDialog;

        [Description("Occurs before overflow button is destroyed.")]
        public event OverflowButtonEventHandler OverflowButtonDestroy;

        [Description("Occurs when overflow button for control is created because control size is below the minimum size required to display complete content of the control.")]
        public event OverflowButtonEventHandler OverflowButtonSetup;

        [Description("Occurs after overflow button setup is complete and all items contained by this control are moved to it.")]
        public event OverflowButtonEventHandler OverflowButtonSetupComplete;

        public RibbonBar();
        private void AutoReduceItemContainerSize(ItemContainer cont);
        private void AutoReduceItemSize(int contentBasedWidth);
        public override void AutoSyncSize();
        public void CloseOverflowPopup();
        protected override AccessibleObject CreateAccessibilityInstance();
        private void CreateMouseOverTimer();
        private RibbonBar CreateOverflowRibbon();
        internal RibbonBar CreateOverflowRibbon(bool createHandle);
        private void DestroyMouseOverTimer();
        protected override void Dispose(bool disposing);
        private void DisposeFadeImage();
        private void DisposeOverflowButton();
        public void DoLaunchDialog();
        private void ElementStyleChanged(object sender, EventArgs e);
        public override int GetAutoSizeHeight();
        public int GetAutoSizeWidth();
        protected virtual ElementStyle GetBackgroundMouseOverStyle();
        private Rectangle GetBackgroundRectangle();
        protected override ElementStyle GetBackgroundStyle();
        internal Size GetContentBasedSize();
        private Size GetControlSize(Size innerContentSize);
        private Bitmap GetCurrentStateImage();
        internal Size GetFullContentBasedSize();
        public override BaseItem GetItem(string ItemName);
        private Rectangle GetItemClientRectangle(BaseItem item);
        private Size GetItemContainerMinimumSize();
        protected override Rectangle GetItemContainerRectangle();
        protected override BaseItem GetItemForMnemonic(BaseItem container, char charCode, bool deepScan, bool stackKeys);
        public override ArrayList GetItems(string ItemName);
        public override ArrayList GetItems(string ItemName, Type itemType);
        public override ArrayList GetItems(string ItemName, Type itemType, bool useGlobalName);
        protected override Rectangle GetKeyTipCanvasBounds();
        protected override Font GetKeyTipFont();
        protected override Rectangle GetKeyTipRectangle(Graphics g, BaseItem item, Font font, string keyTip);
        internal Image GetOverflowButtonImage();
        private string GetOverflowButtonText();
        private ElementStyle GetTitleMouseOverStyle();
        public Rectangle GetTitleRectangle();
        private ElementStyle GetTitleStyle();
        private void InitDefaultStyles();
        protected override void InternalMouseMove(MouseEventArgs e);
        protected virtual void InvokeLaunchDialog(EventArgs e);
        private void MouseOverTimer_Tick(object sender, EventArgs e);
        private void OffsetItems(BaseItem parent, int startOffsetIndex, int offset);
        private void OnAutoOverflowChanged();
        protected override void OnClick(EventArgs e);
        protected virtual void OnDialogLauncherMouseDown(MouseEventArgs e);
        protected virtual void OnDialogLauncherMouseEnter(EventArgs e);
        protected virtual void OnDialogLauncherMouseHover(EventArgs e);
        protected virtual void OnDialogLauncherMouseLeave(EventArgs e);
        private void OnDialogLuncherButtonChanged();
        private void OnFadeChanged(object sender, EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnItemClick(BaseItem item);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        private void OnOverflowButtonChanged();
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnPopupItemRightClick(BaseItem item);
        protected override void OnResize(EventArgs e);
        protected override void OnShowKeyTipsChanged();
        protected override void OnTextChanged(EventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        private void OverflowButton_PopupOpen(object sender, PopupOpenEventArgs e);
        internal override void PaintContainerKeyTips(BaseItem container, BaseRenderer renderer, KeyTipsRendererEventArgs e);
        protected override void PaintControlBackground(ItemPaintArgs pa);
        private void PaintDialogLauncher(ItemPaintArgs pa);
        protected override bool ProcessMnemonic(BaseItem container, char charCode);
        protected override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundMouseOverStyle();
        public void ResetCachedContentSize();
        public void ResetTitleStyle();
        public void ResetTitleStyleMouseOver();
        private bool ResizeGallery(int contentBasedWidth);
        internal void RestoreAutoSizedItems();
        private void RibbonBar_ItemAdded(object sender, EventArgs e);
        private void RibbonBar_ItemRemoved(object sender, ItemRemovedEventArgs e);
        private void SetMouseOver(bool value);
        private void SetMouseOverDialogLauncher(bool value);
        private void SetupOverflowButton();
        private void StopFade();
        private void VisualPropertyChanged(object sender, EventArgs e);

        [Browsable(false)]
        internal ButtonItem QatButtonParent { get; set; }

        [Browsable(false)]
        internal bool IsOnQat { get; set; }

        [DefaultValue(false), Category("KeyTips"), Description("Indicates whether Office 2007 Design Guidelines specification for positioning KeyTips is used.")]
        public bool UseSpecKeyTipsPositioning { get; set; }

        [Description("Indicates Accessible name for the Dialog Launcher button."), Category("Accessibility"), Browsable(true), DefaultValue("")]
        public string DialogLauncherAccessibleName { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), Description("Indicates mouse over background style."), Category("Style")]
        public ElementStyle BackgroundMouseOverStyle { get; }

        [Description("Indicates image that is used as dialog luncher button in ribbon title bar."), DefaultValue((string) null), Browsable(true), Category("Appearance")]
        public Image DialogLauncherButton { get; set; }

        [Category("Appearance"), Description("Indicates image that is used as dialog launcher button when mouse is over the button."), DefaultValue((string) null), Browsable(true)]
        public Image DialogLauncherMouseOverButton { get; set; }

        [Category("Overflow"), Description("Indicates maximum text length for automatic overflow button text."), DefaultValue(0x19), Browsable(true)]
        public int MaximumOverflowTextLength { get; set; }

        [Browsable(true), DefaultValue(0), Description("Indicates resize order index of the control."), Category("Overflow")]
        public int ResizeOrderIndex { get; set; }

        public bool AutoOverflowEnabled { get; set; }

        [Description("Indicates text for overflow button that is created when ribbon bar size is reduced so it cannot display all its content"), Browsable(true), Category("Overflow"), DefaultValue("")]
        public string OverflowButtonText { get; set; }

        [DefaultValue((string) null), Browsable(true), Description("Indicates image for overflow button that is created when ribbon bar size is reduced so it cannot display all its content"), Category("Overflow")]
        public Image OverflowButtonImage { get; set; }

        [Description("Indicates whether dialog launcher button is visible in title of the ribbon."), Category("Behavior"), Browsable(true), DevCoBrowsable(true), DefaultValue(false)]
        public bool DialogLauncherVisible { get; set; }

        [Category("Layout"), DevCoBrowsable(true), Browsable(true), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public virtual eOrientation LayoutOrientation { get; set; }

        [Description("Indicates spacing in pixels between items."), Browsable(true), DefaultValue(1), Category("Layout")]
        public int ItemSpacing { get; set; }

        [Browsable(true), DefaultValue(true), Category("Layout"), DevCoBrowsable(true)]
        public bool ResizeItemsToFit { get; set; }

        [Category("Layout"), DefaultValue(0), Browsable(true), Description("Indicates item alignment when container is in horizontal layout."), DevCoBrowsable(true)]
        public eHorizontalItemsAlignment HorizontalItemAlignment { get; set; }

        [DevCoBrowsable(true), Category("Layout"), Browsable(true), DefaultValue(0), Description("Indicates item item vertical alignment.")]
        public eVerticalItemsAlignment VerticalItemAlignment { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }

        internal Rectangle DialogLauncherRect { get; }

        [Description("Indicates whether ribbon bar can be customized by end user i.e. added to Quick Access Toolbar."), DefaultValue(true), Category("Behavior"), Browsable(true)]
        public virtual bool CanCustomize { get; set; }

        internal GalleryContainer GalleryStretch { get; set; }

        internal Size BeforeOverflowSize { get; }

        internal Size LastReducedSize { get; }

        internal bool IsItemsAutoSizeActive { get; }

        internal bool IsOverflowRibbon { get; set; }

        internal RibbonBar OverflowParent { get; set; }

        internal RibbonBar OverflowRibbonBar { get; }

        [Browsable(false)]
        public bool OverflowState { get; }

        [Browsable(true), Category("Behavior"), Description("Indicates whether ButtonItem objects hosted on control are resized to reduce the space consumed by ribbon bar when required."), DefaultValue(true)]
        public bool AutoSizeItems { get; set; }

        public override Rectangle DisplayRectangle { get; }

        [DevCoBrowsable(true), Description("Specifies the visual style of the control."), Browsable(true), Category("Appearance")]
        public eDotNetBarStyle Style { get; set; }

        internal eDotNetBarStyle EffectiveStyle { get; }

        protected override bool NeedsTopLevelKeyTipCanvasParent { get; }

        [DefaultValue(""), Category("Behavior"), Description("Indicates KeyTip for the dialog launcher button.")]
        public string DialogLauncherKeyTip { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates whether ribbon bar title is visible"), DefaultValue(true)]
        public bool TitleVisible { get; set; }

        [DevCoBrowsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Style"), Description("Specifies the style of the title of the control")]
        public ElementStyle TitleStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Specifies the style of the title of the control when mouse is over the control.")]
        public ElementStyle TitleStyleMouseOver { get; }

        internal Rectangle TitleRectangle { get; }

        [DefaultValue(""), Browsable(false)]
        public string LicenseKey { get; set; }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates whether control changes its background when mouse is over the control.")]
        public bool BackgroundHoverEnabled { get; set; }

        [Browsable(true), Description("Gets or sets whether external ButtonItem object is accepted in drag and drop operation."), DefaultValue(false), Category("Behavior")]
        public override bool AllowExternalDrop { get; set; }

        [Description("Specifies whether native .NET Drag and Drop is used by control to perform drag and drop operations."), Browsable(true), DefaultValue(false), Category("Behavior")]
        public override bool UseNativeDragDrop { get; set; }

        [Browsable(true), Description("Specifies whether automatic drag & drop support is enabled."), DefaultValue(false), Category("Behavior")]
        public virtual bool EnableDragDrop { get; set; }
    }
}

