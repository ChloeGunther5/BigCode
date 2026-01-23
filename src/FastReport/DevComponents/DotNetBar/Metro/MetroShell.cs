namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.Ribbon;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.MetroShellDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true), ToolboxBitmap(typeof(MetroShell), "MetroShell.ico"), ComVisible(false)]
    public class MetroShell : ContainerControl
    {
        private const string SYS_CUSTOMIZE_POPUP_MENU = "syscustomizepopupmenu";
        private CustomizeMenuPopupEventHandler BeforeCustomizeMenuPopup;
        private CustomizeMenuPopupEventHandler BeforeAddItemToQuickAccessToolbar;
        private CustomizeMenuPopupEventHandler BeforeRemoveItemFromQuickAccessToolbar;
        private DotNetBarManager.LocalizeStringEventHandler LocalizeString;
        private EventHandler ItemClick;
        private QatCustomizeDialogEventHandler BeforeQatCustomizeDialog;
        private QatCustomizeDialogEventHandler AfterQatCustomizeDialog;
        private EventHandler AfterQatDialogChangesApplied;
        private EventHandler SelectedTabChanged;
        private MarkupLinkClickEventHandler TitleTextMarkupLinkClick;
        private EventHandler SettingsButtonClick;
        private EventHandler HelpButtonClick;
        private FastReport.DevComponents.DotNetBar.Metro.MetroTabStrip _TabStrip;
        private bool m_AutoSize;
        private ShadowPaintInfo m_ShadowPaintInfo;
        private bool _UseCustomizeDialog;
        private eMetroCategorizeMode m_CategorizeMode;
        private FastReport.DevComponents.DotNetBar.Ribbon.QatToolbar m_QatToolbar;
        private int DefaultBottomDockPadding;
        private SubItemsQatCollection m_QatSubItemsCollection;
        private bool m_QatLayoutChanged;
        private RibbonLocalization m_SystemText;
        private bool _UseExternalCustomization;
        private bool m_MenuTabsEnabled;
        private ContextMenuBar m_GlobalContextMenuBar;
        private SubItemsCollection _QatFrequentCommands;
        public static readonly string SysQatCustomizeItemName;
        public static readonly string SysQatAddToItemName;
        public static readonly string SysQatRemoveFromItemName;
        public static readonly string SysQatPlaceItemName;
        public static readonly string SysQatCustomizeLabelName;
        public static readonly string SysFrequentlyQatNamePart;
        private bool _MouseWheelTabScrollEnabled;
        private List<WeakReference> _Toolbars;
        private eMetroTabStripDock _TabStripDock;

        public event QatCustomizeDialogEventHandler AfterQatCustomizeDialog;

        public event EventHandler AfterQatDialogChangesApplied;

        public event CustomizeMenuPopupEventHandler BeforeAddItemToQuickAccessToolbar;

        public event CustomizeMenuPopupEventHandler BeforeCustomizeMenuPopup;

        public event QatCustomizeDialogEventHandler BeforeQatCustomizeDialog;

        public event CustomizeMenuPopupEventHandler BeforeRemoveItemFromQuickAccessToolbar;

        [Description("Occurs when HELP button, if displayed, is clicked.")]
        public event EventHandler HelpButtonClick;

        [Description("Occurs when Item on metro tab strip or quick access toolbar is clicked.")]
        public event EventHandler ItemClick;

        public event DotNetBarManager.LocalizeStringEventHandler LocalizeString;

        public event EventHandler SelectedTabChanged;

        [Description("Occurs when SETTINGS button, if displayed, is clicked.")]
        public event EventHandler SettingsButtonClick;

        [Description("Occurs when text markup link from TitleText markup is clicked.")]
        public event MarkupLinkClickEventHandler TitleTextMarkupLinkClick;

        static MetroShell();
        public MetroShell();
        public void AddItemToQuickAccessToolbar(object originalItem);
        public void ApplyQatCustomizePanelChanges(QatCustomizePanel customizePanel);
        private bool CanCustomizeItem(BaseItem item);
        private MetroQatCustomizeDialog CreateQatCustomizeDialog();
        public MetroTabItem CreateTab(string text, string name);
        public MetroTabItem CreateTab(string text, string name, int insertPosition);
        private void CustomizeAddToQuickAccessToolbar(object sender, EventArgs e);
        private void CustomizePopupItemParentVisibleChange(object sender, EventArgs e);
        private void CustomizeQuickAccessToolbarDialog(object sender, EventArgs e);
        private void CustomizeRemoveFromQuickAccessToolbar(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private BaseItem FindItem(string name);
        private static BaseItem GetAppButton(MetroShell tab);
        public BaseItem GetApplicationButton();
        private ElementStyle GetBackgroundStyle();
        internal Office2007ColorTable GetOffice2007ColorTable();
        private BaseItem GetQatItemCopy(object o);
        private ArrayList GetQatItems(bool includeCustomizeItem);
        private string GetQatLayoutDescription();
        private string GetQATRibbonBarName(RibbonBar bar);
        private SubItemsCollection GetQatSubItemsCollection();
        internal void InvokeHelpButtonClick(EventArgs e);
        internal void InvokeSettingsButtonClick(EventArgs e);
        private bool IsSystemItem(BaseItem item);
        private bool IsToolbarRegistered(IOwner toolbar);
        protected virtual void OnAfterQatDialogChangesApplied();
        protected override void OnBackColorChanged(EventArgs e);
        protected virtual void OnBeforeAddItemToQuickAccessToolbar(RibbonCustomizeEventArgs e);
        protected virtual void OnBeforeCustomizeMenuPopup(RibbonCustomizeEventArgs e);
        protected virtual void OnBeforeRemoveItemFromQuickAccessToolbar(RibbonCustomizeEventArgs e);
        internal void OnChildItemClick(BaseItem item);
        protected override void OnControlAdded(ControlEventArgs e);
        protected override void OnControlRemoved(ControlEventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected virtual void OnHelpButtonClick(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnSelectedTabChanged(EventArgs e);
        protected virtual void OnSettingsButtonClick(EventArgs e);
        protected override void OnTabStopChanged(EventArgs e);
        internal void OnTabStripRightClick(FastReport.DevComponents.DotNetBar.Metro.MetroTabStrip metroStrip, int x, int y);
        protected override void OnVisibleChanged(EventArgs e);
        public void RecalcLayout();
        public void RegisterToolbar(IOwner toolbar);
        public void RemoveItemFromQuickAccessToolbar(BaseItem item);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode();
        private void SetQatLayoutDescription(string layoutDesc);
        public void SetTabPanelStyle(MetroTabPanel panel);
        internal virtual void ShowCustomizeContextMenu(object o, bool isTabStrip);
        public virtual void ShowQatCustomizeDialog();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        private void TabStripButtonCheckedChanged(object sender, EventArgs e);
        private void TabStripItemAdded(object sender, EventArgs e);
        private void TabStripItemClick(object sender, EventArgs e);
        private void TabStripLocalizeString(object sender, LocalizeEventArgs e);
        private void TabStripTitleTextMarkupLinkClick(object sender, MarkupLinkClickEventArgs e);
        public void UnregisterToolbar(IOwner toolbar);
        protected override void WndProc(ref Message m);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SubItemsCollection QatFrequentCommands { get; }

        [Browsable(true), DefaultValue(true), Description("Indicates whether KeyTips functionality is enabled."), Category("Behavior")]
        public bool KeyTipsEnabled { get; set; }

        internal bool IsDesignMode { get; }

        [DefaultValue(true), Description("Gets or sets whether anti-aliasing is used while painting."), Browsable(true), Category("Appearance")]
        public bool AntiAlias { get; set; }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether Form.Icon is shown in top-left corner.")]
        public bool ShowIcon { get; set; }

        [Category("Appearance"), Browsable(true), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), EditorBrowsable(EditorBrowsableState.Always), Description("Indicates text displayed on Title bar instead of the Form.Text property.")]
        public string TitleText { get; set; }

        [DefaultValue((string) null), Category("Data"), Description("Indicates Context menu bar associated with the MetroShell control which is used as part of Global Items feature.")]
        public ContextMenuBar GlobalContextMenuBar { get; set; }

        [Browsable(true), Description("Indicates whether custom caption and quick access toolbar provided by the control is visible."), DefaultValue(false), Category("Caption")]
        public bool CaptionVisible { get; set; }

        [Browsable(true), Description("Indicates font for the form caption text when CaptionVisible=true."), DefaultValue((string) null), Category("Caption")]
        public Font CaptionFont { get; set; }

        [DefaultValue(0), Browsable(true), Description("Indicates explicit height of the caption provided by control"), Category("Caption")]
        public int CaptionHeight { get; set; }

        [Browsable(true), Description("Indicates font that is used to display Key Tips (accelerator keys) when they are displayed."), DefaultValue((string) null), Category("Appearance")]
        public virtual Font KeyTipsFont { get; set; }

        [Category("Style"), Browsable(true), DevCoBrowsable(true), Description("Gets or sets bar background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public MetroTabItem SelectedTab { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.Metro.MetroTabStrip MetroTabStrip { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public SubItemsCollection Items { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public SubItemsCollection QuickToolbarItems { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eDotNetBarStyle EffectiveStyle { get; }

        [Description("Indicates whether mouse wheel scrolls through the Metro tabs."), DefaultValue(true), Category("Behavior")]
        public bool MouseWheelTabScrollEnabled { get; set; }

        [Category("Data"), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars."), Browsable(true), DefaultValue((string) null)]
        public ImageList Images { get; set; }

        [Description("ImageList for medium-sized images used on Items."), Browsable(true), Category("Data"), DefaultValue((string) null)]
        public ImageList ImagesMedium { get; set; }

        [Description("ImageList for large-sized images used on Items."), Browsable(true), Category("Data"), DefaultValue((string) null)]
        public ImageList ImagesLarge { get; set; }

        [Description("Indicates whether the user can give the focus to this control using the TAB key."), Browsable(true), DefaultValue(false), Category("Behavior")]
        public bool TabStop { get; set; }

        private bool DisplayCustomizeContextMenu { get; }

        internal FastReport.DevComponents.DotNetBar.Ribbon.QatToolbar QatToolbar { get; }

        [Browsable(true), DefaultValue(true), Description("Indicates whether control can be customized. Caption must be visible for customization to be fully enabled."), Category("Quick Access Toolbar")]
        public bool CanCustomize { get; set; }

        [DefaultValue(false), Description("Indicates whether external implementation for MetroToolbar and menu item customization will be used for customizing the MetroShell control."), Browsable(true), Category("Quick Access Toolbar")]
        public bool UseExternalCustomization { get; set; }

        [Category("Quick Access Toolbar"), DefaultValue(true), Browsable(true), Description("Indicates whether customize dialog is used to customize the quick access toolbar.")]
        public bool UseCustomizeDialog { get; set; }

        [Category("Quick Access Toolbar"), Browsable(true), DefaultValue(0), Description("Indicates categorization mode for the items on Quick Access Toolbar customize dialog box.")]
        public eMetroCategorizeMode CategorizeMode { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string QatLayout { get; set; }

        internal List<IOwner> RegisteredToolbars { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool QatLayoutChanged { get; set; }

        [NotifyParentProperty(true), Browsable(true), DevCoBrowsable(true), Category("Localization"), Description("Gets system text used by the component.."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public RibbonLocalization SystemText { get; }

        protected override Size DefaultSize { get; }

        [Description("Indicates side tab-strip is docked to."), DefaultValue(0), Category("Appearance")]
        public eMetroTabStripDock TabStripDock { get; set; }

        [Description("Indicates whether SETTINGS button is visible."), DefaultValue(true), Category("Appearance")]
        public bool SettingsButtonVisible { get; set; }

        [DefaultValue(true), Description("Indicates whether HELP button is visible."), Category("Appearance")]
        public bool HelpButtonVisible { get; set; }

        [Description("Indicates SETTINGS button text"), DefaultValue(""), Category("Appearance")]
        public string SettingsButtonText { get; set; }

        [Category("Appearance"), DefaultValue(""), Description("Indicates HELP button text")]
        public string HelpButtonText { get; set; }

        [Description("Indicates the font tab items are displayed with."), Localizable(true), Category("Appearance"), AmbientValue((string) null)]
        public Font TabStripFont { get; set; }
    }
}

