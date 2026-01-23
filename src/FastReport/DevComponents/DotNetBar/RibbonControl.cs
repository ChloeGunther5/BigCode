namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.Ribbon;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.RibbonControlDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(RibbonControl), "Ribbon.RibbonControl.ico"), ComVisible(false), ToolboxItem(true)]
    public class RibbonControl : ContainerControl
    {
        private const string SYS_CUSTOMIZE_POPUP_MENU = "syscustomizepopupmenu";
        private EventHandler QatPlacementChanged;
        private CustomizeMenuPopupEventHandler BeforeCustomizeMenuPopup;
        private CustomizeMenuPopupEventHandler BeforeAddItemToQuickAccessToolbar;
        private CustomizeMenuPopupEventHandler BeforeRemoveItemFromQuickAccessToolbar;
        private DotNetBarManager.LocalizeStringEventHandler LocalizeString;
        private EventHandler ItemClick;
        private QatCustomizeDialogEventHandler BeforeQatCustomizeDialog;
        private QatCustomizeDialogEventHandler AfterQatCustomizeDialog;
        private EventHandler AfterQatDialogChangesApplied;
        private EventHandler SelectedRibbonTabChanged;
        private CancelEventHandler BeforeRibbonPanelPopup;
        private EventHandler AfterRibbonPanelPopup;
        private RibbonPopupCloseEventHandler BeforeRibbonPanelPopupClose;
        private EventHandler AfterRibbonPanelPopupClose;
        private MarkupLinkClickEventHandler TitleTextMarkupLinkClick;
        private EventHandler ExpandedChanged;
        private FastReport.DevComponents.DotNetBar.RibbonStrip m_RibbonStrip;
        private bool m_Expanded;
        private bool m_MdiSystemItemVisible;
        private Form m_ActiveMdiChild;
        private bool m_MdiChildMaximized;
        private bool m_AutoSize;
        private ShadowPaintInfo m_ShadowPaintInfo;
        private bool m_UseCustomizeDialog;
        private bool m_EnableQatPlacement;
        private eCategorizeMode m_CategorizeMode;
        private FastReport.DevComponents.DotNetBar.Ribbon.QatToolbar m_QatToolbar;
        private bool m_QatPositionedBelow;
        private int DefaultBottomDockPadding;
        private SubItemsQatCollection m_QatSubItemsCollection;
        private bool m_QatLayoutChanged;
        private RibbonLocalization m_SystemText;
        private Form m_PreviousMergedForm;
        private bool m_AllowMerge;
        private bool m_UseExternalCustomization;
        private bool m_ExpandedQatBelowRibbon;
        private int m_ExpandedQatHeight;
        private bool m_PopupMode;
        private RibbonPanel m_PopupRibbonPanel;
        private bool m_MenuTabsEnabled;
        private ContextMenuBar m_GlobalContextMenuBar;
        private SubItemsCollection m_QatFrequentCommands;
        public static readonly string SysQatCustomizeItemName;
        public static readonly string SysQatAddToItemName;
        public static readonly string SysQatRemoveFromItemName;
        public static readonly string SysQatPlaceItemName;
        public static readonly string SysMinimizeRibbon;
        public static readonly string SysMaximizeRibbon;
        public static readonly string SysQatCustomizeLabelName;
        public static readonly string SysFrequentlyQatNamePart;
        private int m_SyncingSize;
        private bool m_RibbonControlResized;
        private bool _AutoUpdatePadding;
        private eOffice2007ColorScheme m_DelayedColorTableChange;
        private bool m_SetColorTableDelayed;
        private Timer m_ActiveWindowTimer;
        private IntPtr m_ForegroundWindow;
        private IntPtr m_ActiveWindow;
        private bool _MouseWheelTabScrollEnabled;
        private bool m_SetExpandedDelayed;
        private bool m_ExpandedDelayed;
        private int m_ExpandedHeight;
        private eBackgroundImagePosition _BackgroundImagePosition;
        private bool m_IsLayoutSuspended;
        private Form _ParentForm;

        public event QatCustomizeDialogEventHandler AfterQatCustomizeDialog;

        public event EventHandler AfterQatDialogChangesApplied;

        [Description("Occurs after selected RibbonPanel is displayed on popup while ribbon is collapsed.")]
        public event EventHandler AfterRibbonPanelPopup;

        [Description("Occurs after RibbonPanel popup is closed.")]
        public event EventHandler AfterRibbonPanelPopupClose;

        public event CustomizeMenuPopupEventHandler BeforeAddItemToQuickAccessToolbar;

        public event CustomizeMenuPopupEventHandler BeforeCustomizeMenuPopup;

        public event QatCustomizeDialogEventHandler BeforeQatCustomizeDialog;

        public event CustomizeMenuPopupEventHandler BeforeRemoveItemFromQuickAccessToolbar;

        [Description("Occurs before selected RibbonPanel is displayed on popup while ribbon is collapsed.")]
        public event CancelEventHandler BeforeRibbonPanelPopup;

        [Description("Occurs before RibbonPanel popup is closed.")]
        public event RibbonPopupCloseEventHandler BeforeRibbonPanelPopupClose;

        [Description("Occurs after Expanded property has changed.")]
        public event EventHandler ExpandedChanged;

        [Description("Occurs when Item on ribbon tab strip or quick access toolbar is clicked.")]
        public event EventHandler ItemClick;

        public event DotNetBarManager.LocalizeStringEventHandler LocalizeString;

        [Description("Occurs when Quick Access Toolbar placement is changed, i.e. below or above the Ribbon.")]
        public event EventHandler QatPlacementChanged;

        public event EventHandler SelectedRibbonTabChanged;

        [Description("Occurs when text markup link from TitleText markup is clicked.")]
        public event MarkupLinkClickEventHandler TitleTextMarkupLinkClick;

        static RibbonControl();
        public RibbonControl();
        private void ActiveWindowTimer_Tick(object sender, EventArgs e);
        public void AddItemToQuickAccessToolbar(object originalItem);
        public void ApplyQatCustomizePanelChanges(QatCustomizePanel customizePanel);
        public virtual void AutoSyncSize();
        private void AutoSyncSize(bool layoutSelectedPanel);
        private bool CanCustomizeItem(BaseItem item);
        private void ChangeControlStyle(eDotNetBarStyle newStyle);
        public void CloseRibbonMenu();
        private void CloseRibbonMenu(RibbonPanel panel);
        public void CloseRibbonMenu(object source, eEventSource eventSource);
        private QatCustomizeDialog CreateQatCustomizeDialog();
        private void CreateQatToolbar();
        public RibbonTabItem CreateRibbonTab(string text, string name);
        public RibbonTabItem CreateRibbonTab(string text, string name, int insertPosition);
        private void CustomizeAddToQuickAccessToolbar(object sender, EventArgs e);
        private void CustomizePopupItemParentVisibleChange(object sender, EventArgs e);
        private void CustomizeQuickAccessToolbarDialog(object sender, EventArgs e);
        private void CustomizeRemoveFromQuickAccessToolbar(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private static BaseItem GetAppButton(RibbonControl ribbon);
        public BaseItem GetApplicationButton();
        private int GetAutoPanelHeight(RibbonPanel panel);
        private ElementStyle GetBackgroundStyle();
        private int GetCollapsedHeight();
        protected virtual Region GetControlRegion();
        private int GetItemControlHeight(ItemControl c);
        private ArrayList GetMergeContainers(Form form);
        internal FastReport.DevComponents.DotNetBar.Rendering.Office2007ColorTable GetOffice2007ColorTable();
        private int GetPopupRibbonPanelHeight(RibbonPanel panel);
        private BaseItem GetQatItemCopy(object o);
        private ArrayList GetQatItems(bool includeCustomizeItem);
        private string GetQatLayoutDescription();
        private string GetQATRibbonBarName(RibbonBar bar);
        private SubItemsCollection GetQatSubItemsCollection();
        private RibbonBar GetRibbonBar(string name);
        private RibbonBar GetRibbonBar(Control parent, string name);
        private ShadowPaintInfo GetShadowPaintInfo();
        private bool IsMaximized(Form form);
        private bool IsSystemItem(BaseItem item);
        private void MdiChildFormResize(object sender, EventArgs e);
        private void MdiChildVisibleChanged(object sender, EventArgs e);
        private void MinMaxRibbonClick(object sender, EventArgs e);
        protected override void NotifyInvalidate(Rectangle invalidatedArea);
        private void OnActiveWindowChanged();
        protected virtual void OnAfterQatDialogChangesApplied();
        protected virtual void OnAfterRibbonPanelPopup(EventArgs e);
        protected virtual void OnAfterRibbonPanelPopupClose(EventArgs e);
        private void OnAutoSizeChanged();
        protected override void OnBackColorChanged(EventArgs e);
        protected virtual void OnBeforeAddItemToQuickAccessToolbar(RibbonCustomizeEventArgs e);
        protected virtual void OnBeforeCustomizeMenuPopup(RibbonCustomizeEventArgs e);
        protected virtual void OnBeforeRemoveItemFromQuickAccessToolbar(RibbonCustomizeEventArgs e);
        protected virtual void OnBeforeRibbonPanelPopup(CancelEventArgs ce);
        protected virtual void OnBeforeRibbonPanelPopupClose(RibbonPopupCloseEventArgs e);
        internal void OnChildItemClick(BaseItem item);
        protected override void OnControlAdded(ControlEventArgs e);
        protected override void OnControlRemoved(ControlEventArgs e);
        internal void OnEscapeKeyDown();
        private void OnExpandedChanged();
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected virtual void OnQatPlacementChanged(EventArgs e);
        protected override void OnResize(EventArgs e);
        internal void OnRibbonBarRightClick(RibbonBar ribbonBar, int x, int y);
        internal void OnRibbonStripRightClick(FastReport.DevComponents.DotNetBar.RibbonStrip ribbonStrip, int x, int y);
        protected virtual void OnSelectedRibbonTabChanged(EventArgs e);
        internal void OnSysMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        protected override void OnTabStopChanged(EventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        private void ParentFormMdiChildActivate(object sender, EventArgs e);
        public void PopupRibbon(object source, eEventSource eventSource);
        internal void QuickAccessToolbarChangePlacement();
        private void QuickAccessToolbarChangePlacement(object sender, EventArgs e);
        public void RecalcLayout();
        private void RecalculateAutoSize();
        private void RecalculateAutoSize(bool layoutSelectedPanel);
        private void ReleaseActiveWindowTimer();
        private void ReleaseParentForm();
        public void RemoveItemFromQuickAccessToolbar(BaseItem item);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDefaultGroupFont();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRibbonStripFont();
        public void ResumeLayout();
        public void ResumeLayout(bool performLayout);
        private void RibbonStripButtonCheckedChanged(object sender, EventArgs e);
        private void RibbonStripItemAdded(object sender, EventArgs e);
        private void RibbonStripItemClick(object sender, EventArgs e);
        private void RibbonStripItemRemoved(object sender, ItemRemovedEventArgs e);
        private void RibbonStripLocalizeString(object sender, LocalizeEventArgs e);
        private void RibbonStripSizeChanged(object sender, EventArgs e);
        private void RibbonStripTitleTextMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        private void RibbonTabCheckedChanged(object sender, EventArgs e);
        internal void RibbonTabItemClick(RibbonTabItem rt);
        internal void RibbonTabItemDoubleClick(RibbonTabItem ribbonTabItem);
        public bool SelectFirstVisibleRibbonTab();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode();
        private void SetQatLayoutDescription(string layoutDesc);
        public void SetRibbonPanelStyle(RibbonPanel panel);
        private void SetStyle();
        private void SetupActiveWindowTimer();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRibbonStripFont();
        internal virtual void ShowCustomizeContextMenu(object o, bool ribbonStrip);
        public virtual void ShowQatCustomizeDialog();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        public void SuspendLayout();
        private void SyncMdiChildSystemItem();
        private void UpdateMerging();
        private void UpdatePaddingOnControls();
        private void UpdateRegion();
        protected override void WndProc(ref Message m);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SubItemsCollection QatFrequentCommands { get; }

        [Browsable(true), DefaultValue(true), Category("Behavior"), Description("Indicates whether KeyTips functionality is enabled.")]
        public bool KeyTipsEnabled { get; set; }

        internal bool IsDesignMode { get; }

        [Browsable(true), DefaultValue(true), Category("Behaviour"), Description("Indicates whether merge functionality is enabled for the control.")]
        public bool AllowMerge { get; set; }

        [Category("Layout"), Browsable(false), Description("Indicates whether control height is set automatically."), DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool AutoSize { get; set; }

        [Description("Gets or sets whether anti-aliasing is used while painting."), DefaultValue(true), Browsable(true), Category("Appearance")]
        public bool AntiAlias { get; set; }

        private bool IsGlassEnabled { get; }

        [DefaultValue(""), Browsable(true), Category("Appearance"), Description("Indicates text displayed on Ribbon Title instead of the Form.Text property."), EditorBrowsable(EditorBrowsableState.Always), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string TitleText { get; set; }

        [Category("Data"), DefaultValue((string) null), Description("Indicates Context menu bar associated with the ribbon control which is used as part of Global Items feature.")]
        public ContextMenuBar GlobalContextMenuBar { get; set; }

        [DefaultValue(false), Description("Indicates whether custom caption and quick access toolbar provided by the control is visible."), Browsable(true), Category("Caption")]
        public bool CaptionVisible { get; set; }

        [Description("Indicates font for the form caption text when CaptionVisible=true."), Browsable(true), DefaultValue((string) null), Category("Caption")]
        public Font CaptionFont { get; set; }

        [Category("Caption"), Browsable(true), DefaultValue(0), Description("Indicates explicit height of the caption provided by control")]
        public int CaptionHeight { get; set; }

        [Category("Layout"), Browsable(true), DefaultValue(0x2e), Description("Indicates indent of the ribbon strip.")]
        public int RibbonStripIndent { get; set; }

        [Category("Appearance"), Description("Gets or sets the font used by the ribbon strip.")]
        public Font RibbonStripFont { get; set; }

        [Description("Indicates whether mouse over fade effect is enabled"), Browsable(true), DefaultValue(true), Category("Appearance")]
        public bool FadeEffect { get; set; }

        [Category("Appearance"), Browsable(true), DefaultValue((string) null), Description("Indicates font that is used to display Key Tips (accelerator keys) when they are displayed.")]
        public virtual Font KeyTipsFont { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.RibbonTabItemGroupCollectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Tab Groups"), Browsable(true), DevCoBrowsable(true)]
        public RibbonTabItemGroupCollection TabGroups { get; }

        [Description("Indicates height in pixels of tab group line that is displayed above the RibbonTabItem objects that have group assigned."), Browsable(true), DevCoBrowsable(true), DefaultValue(10), Category("Tab Groups")]
        public int TabGroupHeight { get; set; }

        [Category("Tab Groups"), Browsable(true), DevCoBrowsable(true), DefaultValue(false), Description("Indicates whether tab group line that is displayed above the RibbonTabItem objects that have group assigned is visible.")]
        public bool TabGroupsVisible { get; set; }

        [DevCoBrowsable(true), Browsable(true), DefaultValue((string) null), Category("Tab Groups")]
        public Font DefaultGroupFont { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Gets or sets bar background style.")]
        public ElementStyle BackgroundStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public RibbonTabItem SelectedRibbonTabItem { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.DevComponents.DotNetBar.RibbonStrip RibbonStrip { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection QuickToolbarItems { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eDotNetBarStyle EffectiveStyle { get; }

        [Description("Specifies the visual style of the control."), Category("Appearance"), Browsable(false), DefaultValue(2)]
        public eDotNetBarStyle Style { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether control automatically updates padding for the ribbon and RibbonPanel based on style")]
        public bool AutoUpdatePadding { get; set; }

        [Browsable(false), Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(0), Description("Indicates the Office 2007 Renderer global Color Table."), Obsolete("This property is obsolete and it does not do anything. It has been replaced by StyleManager")]
        public eOffice2007ColorScheme Office2007ColorTable { get; set; }

        [Browsable(false)]
        public bool IsPopupMode { get; }

        [Description("Indicates whether mouse wheel scrolls through the ribbon tabs."), DefaultValue(true), Category("Behavior")]
        public bool MouseWheelTabScrollEnabled { get; set; }

        [Category("Layout"), Browsable(true), DevCoBrowsable(true), DefaultValue(true), Description("Gets or sets whether control is expanded or not. When control is expanded both the tabs and the tab ribbons are visible.")]
        public bool Expanded { get; set; }

        [DefaultValue(true), Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Indicates whether control is collapsed when RibbonTabItem is double clicked and expanded when RibbonTabItem is clicked.")]
        public virtual bool AutoExpand { get; set; }

        [Browsable(true), DefaultValue(true), DevCoBrowsable(true), Category("Layout"), Description("Indicates whether control is collapsed/expanded when Ctrl+F1 key is clicked.")]
        public virtual bool AutoKeyboardExpand { get; set; }

        [DefaultValue((string) null), Browsable(true), Category("Data"), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars.")]
        public ImageList Images { get; set; }

        [Category("Data"), Browsable(true), Description("ImageList for medium-sized images used on Items."), DefaultValue((string) null)]
        public ImageList ImagesMedium { get; set; }

        [Browsable(true), Description("ImageList for large-sized images used on Items."), Category("Data"), DefaultValue((string) null)]
        public ImageList ImagesLarge { get; set; }

        [Browsable(true), Category("Behavior"), DefaultValue(false), Description("Indicates whether the user can give the focus to this control using the TAB key.")]
        public bool TabStop { get; set; }

        [Description("Indicates the position of the BackgroundImage"), DefaultValue(4), Category("Appearance")]
        public eBackgroundImagePosition BackgroundImagePosition { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override ImageLayout BackgroundImageLayout { get; set; }

        [Description("Specifies whether the MDI system buttons are displayed in menu bar when MDI Child window is maximized."), Browsable(true), DefaultValue(true), Category("Run-time Behavior")]
        public bool MdiSystemItemVisible { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual bool CanSupportGlass { get; set; }

        private bool DisplayCustomizeContextMenu { get; }

        internal FastReport.DevComponents.DotNetBar.Ribbon.QatToolbar QatToolbar { get; }

        [Description("Indicates whether control can be customized. Caption must be visible for customization to be fully enabled."), DefaultValue(true), Browsable(true), Category("Quick Access Toolbar")]
        public bool CanCustomize { get; set; }

        [Description("Indicates whether external implementation for ribbon bar and menu item customization will be used for customizing the ribbon control."), DefaultValue(false), Browsable(true), Category("Quick Access Toolbar")]
        public bool UseExternalCustomization { get; set; }

        [Category("Quick Access Toolbar"), DefaultValue(true), Browsable(true), Description("Indicates whether end-user customization of the placement of the Quick Access Toolbar is enabled.")]
        public bool EnableQatPlacement { get; set; }

        [DefaultValue(true), Browsable(true), Category("Quick Access Toolbar"), Description("Indicates whether customize dialog is used to customize the quick access toolbar.")]
        public bool UseCustomizeDialog { get; set; }

        [Browsable(true), DefaultValue(0), Category("Quick Access Toolbar"), Description("Indicates categorization mode for the items on Quick Access Toolbar customize dialog box.")]
        public eCategorizeMode CategorizeMode { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool QatPositionedBelowRibbon { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string QatLayout { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool QatLayoutChanged { get; set; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), NotifyParentProperty(true), Category("Localization"), Description("Gets system text used by the component..")]
        public RibbonLocalization SystemText { get; }
    }
}

