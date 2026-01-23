namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.NavigationPaneDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class NavigationPane : UserControl
    {
        private PanelExTitle panelTitle;
        private FastReport.DevComponents.DotNetBar.NavigationBar navBar;
        private Container components;
        private int m_NavigationBarHeight;
        private bool m_CanCollapse;
        private bool m_Expanded;
        private bool m_ExpandedDelayed;
        private Image m_DefaultCollapseImage;
        private Image m_DefaultExpandImage;
        private Image m_DefaultCollapseImageMouseOver;
        private Image m_DefaultExpandImageMouseOver;
        private Image m_TitleImageCollapse;
        private Image m_TitleImageExpand;
        private Image m_TitleImageCollapseMouseOver;
        private Image m_TitleImageExpandMouseOver;
        private int m_ExpandedSize;
        private int m_CollapsedSize;
        private PanelEx m_PanePopupPanel;
        private int m_AnimationTime;
        private bool m_PopupPaneVisible;
        private PanelEx m_PopupPanelContainer;
        private bool m_LayoutSuspended;
        private EventHandler ItemClick;
        private PanelChangingEventHandler PanelChanging;
        private DotNetBarManager.LocalizeStringEventHandler LocalizeString;
        private PanelPopupEventHandler BeforePanelPopup;
        private EventHandler AfterPanelPopup;
        private EventHandler PanelPopupClosed;
        private ExpandChangeEventHandler ExpandedChanging;
        private ExpandChangeEventHandler ExpandedChanged;
        private EventHandler OptionsDialogClosed;
        private bool m_Hiding;

        public event EventHandler AfterPanelPopup;

        public event PanelPopupEventHandler BeforePanelPopup;

        public event ExpandChangeEventHandler ExpandedChanged;

        public event ExpandChangeEventHandler ExpandedChanging;

        [Description("Occurs when Item is clicked."), Category("Navigation Pane Events")]
        public event EventHandler ItemClick;

        public event DotNetBarManager.LocalizeStringEventHandler LocalizeString;

        public event EventHandler OptionsDialogClosed;

        [Category("Navigation Pane Events"), Description("Occurs when Item is clicked.")]
        public event PanelChangingEventHandler PanelChanging;

        public event EventHandler PanelPopupClosed;

        public NavigationPane();
        private void ApplicationMouseDown(object sender, HandlerMessageEventArgs e);
        public void ColorSchemeStyleChanged();
        private void DestroyPanePopup();
        protected override void Dispose(bool disposing);
        private int GetCollapsedSize();
        private Image GetCollapseImage(bool mouseOverImage);
        private Image GetExpandImage(bool mouseOverImage);
        public NavigationPanePanel GetPanel(ButtonItem item);
        private void HideSelectedPopupPane();
        private void InitializeComponent();
        protected virtual void InvokePanelChanging(PanelChangingEventArgs e);
        private void ItemCheckedChanged(object sender, EventArgs e);
        private void ItemTextChanged(object sender, EventArgs e);
        private void ItemVisibleChanged(object sender, EventArgs e);
        public void LoadLayout(string fileName);
        public void LoadLayout(XmlElement xmlParent);
        private void m_PopupPanelContainer_Leave(object sender, EventArgs e);
        private void navBar_LocalizeString(object sender, LocalizeEventArgs e);
        private void NavBarItemAdded(object sender, EventArgs e);
        private void NavBarItemRemoved(object sender, ItemRemovedEventArgs e);
        private void NavBarOptionsDialogClosed(object sender, EventArgs e);
        internal void Office2007ColorTableChanged();
        private void OnCanCollapseChanged();
        protected override void OnControlAdded(ControlEventArgs e);
        private void OnExpandedChanged();
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnLayout(LayoutEventArgs e);
        private void OnNavBarItemClick(object sender, EventArgs e);
        private void OnNavBarOptionGroupChanging(object sender, OptionGroupChangingEventArgs e);
        private void OnNavBarResize(object sender, EventArgs e);
        protected virtual void OnOptionsDialogClosed(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected virtual void OnPanelPopupClosed(EventArgs e);
        protected override void OnSystemColorsChanged(EventArgs e);
        private void panelEx1_ExpandedClick(object sender, EventArgs e);
        private void PanePopupPanelClick(object sender, EventArgs e);
        private void PopupSelectedPane();
        public virtual void RecalcLayout();
        public void ResumeLayout(bool performLayout);
        public void SaveLayout(string fileName);
        public void SaveLayout(XmlElement xmlParent);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode();
        private void SetExpanded(bool expanded, eEventSource source);
        private void SetupPanePopup();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageSizeSummaryLine();
        public void ShowFewerButtons();
        public void ShowMoreButtons();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        public void SuspendLayout();
        private void UpdateExpandButton();
        private void UpdateExpandCollapseImages();
        private void UpdatePanePopupPanelSize();

        [Browsable(false)]
        public int ExpandedSize { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }

        [DevCoBrowsable(true), Category("Layout"), DefaultValue(0x20), Browsable(true)]
        public int NavigationBarHeight { get; set; }

        [DevCoBrowsable(false), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.NavigationBar NavigationBar { get; }

        [Description("Indicates size of the image that will be use to resize images to when button button is on the bottom summary line of navigation bar and AutoSizeButtonImage=true."), Category("Appearance"), Browsable(true), DevCoBrowsable(true)]
        public Size ImageSizeSummaryLine { get; set; }

        [Category("Behavior"), DefaultValue(true), Browsable(true), DevCoBrowsable(true), Description("Indicates Configure Buttons button is visible.")]
        public bool ConfigureItemVisible { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Behavior"), Description("Indicates whether Show More Buttons and Show Fewer Buttons menu items are visible on Configure buttons menu."), DefaultValue(true)]
        public bool ConfigureShowHideVisible { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Behavior"), Description("Gets or sets whether Navigation Pane Options menu item is visible on Configure buttons menu."), DefaultValue(true)]
        public bool ConfigureNavOptionsVisible { get; set; }

        [DefaultValue(true), DevCoBrowsable(true), Category("Behavior"), Description("Indicates whether Navigation Pane Add/Remove Buttons menu item is visible on Configure buttons menu."), Browsable(true)]
        public bool ConfigureAddRemoveVisible { get; set; }

        public ButtonItem CheckedButton { get; }

        public NavigationPanePanel SelectedPanel { get; }

        [DefaultValue((string) null), Category("Data"), Browsable(true), Description("ImageList for images used on Items.")]
        public ImageList Images { get; set; }

        [Browsable(true), DevCoBrowsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance"), Description("PanelEx control that is used to display title.")]
        public PanelEx TitlePanel { get; }

        [Browsable(true), DefaultValue(4), DevCoBrowsable(true), Category("Layout"), Description("Indicates the padding in pixels at the top portion of the item.")]
        public int ItemPaddingTop { get; set; }

        [DefaultValue(4), Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Indicates the padding in pixels at the bottom of the item.")]
        public int ItemPaddingBottom { get; set; }

        [Browsable(true), DefaultValue(true), DevCoBrowsable(true), Category("Appearance"), Description("Indicates whether images are automatically resized to size specified in ImageSizeSummaryLine when button is on the bottom summary line of navigation bar.")]
        public bool AutoSizeButtonImage { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LayoutDefinition { get; set; }

        [DefaultValue(false), Browsable(true), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting.")]
        public bool AntiAlias { get; set; }

        [Browsable(true), Description("Indicates animation time in milliseconds when control is expanded or collapsed."), DefaultValue(100), Category("Expand")]
        public int AnimationTime { get; set; }

        [Browsable(true), Category("Title"), DefaultValue(false), Description("Indicates whether navigation pane can be collapsed.")]
        public bool CanCollapse { get; set; }

        [DefaultValue(1), Browsable(true), Category("Title"), Description("Indicates the alignment of expand button inside title bar.")]
        public eTitleButtonAlignment TitleButtonAlignment { get; set; }

        [Category("Title"), Browsable(true), DefaultValue(true), Description("Indicates whether navigation pane can be collapsed.")]
        public bool Expanded { get; set; }

        [Browsable(false)]
        public PanelEx CollapsedInnerPanel { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool PopupSelectedPaneVisible { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies the visual style of the control."), DefaultValue(2)]
        public eDotNetBarStyle Style { get; set; }
    }
}

