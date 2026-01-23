namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.WizardDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true), ToolboxBitmap(typeof(Wizard), "Wizard.Wizard.ico")]
    public class Wizard : UserControl
    {
        private PanelControl panelHeader;
        private int m_ButtonSpacingMajor;
        private int m_ButtonSpacingMinor;
        private int m_ButtonHeight;
        private FlatStyle m_ButtonFlatStyle;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public PanelControl panelFooter;
        private ButtonX buttonHelp;
        private ButtonX buttonCancel;
        private ButtonX buttonFinish;
        private ButtonX buttonNext;
        private ButtonX buttonBack;
        private bool m_FinishButtonAlwaysVisible;
        private Label labelDescription;
        private Label labelCaption;
        private WizardPageCollection m_WizardPages;
        private Stack m_PagesHistory;
        private int m_SelectedPageIndex;
        private bool m_PageChangeDisableButtons;
        private bool m_PageChangeWaitCursor;
        private eWizardFormAcceptButton m_FormAcceptButton;
        private eWizardFormCancelButton m_FormCancelButton;
        private PictureBox pictureHeader;
        private Image m_HeaderImage;
        private bool m_HeaderImageChanged;
        private bool m_HeaderImageVisible;
        private bool m_HelpButtonVisible;
        private Container components;
        private CancelEventHandler BackButtonClick;
        private CancelEventHandler NextButtonClick;
        private CancelEventHandler FinishButtonClick;
        private CancelEventHandler CancelButtonClick;
        private CancelEventHandler HelpButtonClick;
        private WizardCancelPageChangeEventHandler WizardPageChanging;
        private WizardPageChangeEventHandler WizardPageChanged;
        private WizardButtonsLayoutEventHandler LayoutWizardButtons;
        private eWizardTitleImageAlignment _HeaderImageAlignment;
        private bool _HeaderDescriptionVisible;
        private bool _ButtonFocusCuesEnabled;
        private eWizardStyle m_WizardStyle;
        private string m_LicenseKey;

        [Description("Occurs when Back button is clicked.")]
        public event CancelEventHandler BackButtonClick;

        [Description("Occurs when Cancel button is clicked.")]
        public event CancelEventHandler CancelButtonClick;

        [Description("Occurs when Finish button is clicked.")]
        public event CancelEventHandler FinishButtonClick;

        [Description("Occurs when Help button is clicked.")]
        public event CancelEventHandler HelpButtonClick;

        [Description("Occurs when wizard buttons (Back, Next, Finish etc) are positioned and resized.")]
        public event WizardButtonsLayoutEventHandler LayoutWizardButtons;

        [Description("Occurs when Next button is clicked.")]
        public event CancelEventHandler NextButtonClick;

        [Description("Occurs after wizard page has changed.")]
        public event WizardPageChangeEventHandler WizardPageChanged;

        [Description("Occurs before wizard page has changed and gives you opportunity to cancel the change.")]
        public event WizardCancelPageChangeEventHandler WizardPageChanging;

        public Wizard();
        private void buttonBack_Click(object sender, EventArgs e);
        private void buttonCancel_Click(object sender, EventArgs e);
        private void buttonFinish_Click(object sender, EventArgs e);
        private void buttonHelp_Click(object sender, EventArgs e);
        private void buttonNext_Click(object sender, EventArgs e);
        private void CommandButtonVisibleChanged(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private void FooterStyleStyleChanged(object sender, EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public WizardPage GetBackPage();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public WizardPage GetNextPage();
        private void InitializeComponent();
        private void LayoutHeader();
        public void NavigateBack();
        public void NavigateCancel();
        public void NavigateFinish();
        public void NavigateNext();
        protected virtual void OnBackButtonClick(CancelEventArgs e);
        protected virtual void OnCancelButtonClick(CancelEventArgs e);
        private void OnFinishButtonAlwaysVisibleChanged();
        protected virtual void OnFinishButtonClick(CancelEventArgs e);
        protected virtual void OnHelpButtonClick(CancelEventArgs e);
        protected virtual void OnLayoutWizardButtons(WizardButtonsLayoutEventArgs e);
        protected virtual void OnNextButtonClick(CancelEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnRightToLeftChanged(EventArgs e);
        internal void OnWizardPageAdded(WizardPage page);
        protected virtual void OnWizardPageChanged(WizardCancelPageChangeEventArgs e);
        protected virtual void OnWizardPageChanging(WizardCancelPageChangeEventArgs e);
        internal void OnWizardPageRemoved(WizardPage page);
        private void OnWizardStyleChanged();
        private void panelFooter_Resize(object sender, EventArgs e);
        private void RepositionButtons();
        private void ResetFooterStyle();
        private void ResetHeaderImageSize();
        private void ResetHeaderStyle();
        private void SetFormAcceptButton();
        private void SetFormCancelButton();
        internal void SetupButtons(bool canSetFocus);
        internal void SetupPage(WizardPage page);
        private bool ShouldSerializeHeaderImageSize();
        private bool ShowPage(WizardPage page, eWizardPageChangeSource changeSource);
        internal void UpdatePageDisplay();

        [Category("Header and Footer"), Browsable(true), DefaultValue((string) null), Description("Indicates the header image.")]
        public Image HeaderImage { get; set; }

        [Description("Indicates whether header image is visible."), Browsable(true), Category("Header and Footer"), DefaultValue(true)]
        public bool HeaderImageVisible { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Control.ControlCollection Controls { get; }

        [Browsable(true), Description("Indicates wizard button that is clicked when ENTER key is pressed."), DefaultValue(0), Category("Wizard Behavior")]
        public eWizardFormAcceptButton FormAcceptButton { get; set; }

        [Description("Indicates wizard button that is clicked when ESCAPE key is pressed."), Browsable(true), DefaultValue(0), Category("Wizard Behavior")]
        public eWizardFormCancelButton FormCancelButton { get; set; }

        [Browsable(true), Description("Indicates whether all buttons are disabled while wizard page is changed."), DefaultValue(true), Category("Wizard Behavior")]
        public bool PageChangeDisableButtons { get; set; }

        [Description("Indicates whether wait cursor is displayed while page is changed."), Browsable(true), DefaultValue(true), Category("Wizard Behavior")]
        public bool PageChangeWaitCursor { get; set; }

        [Category("Wizard Pages"), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Description("Indicates selected page index.")]
        public int SelectedPageIndex { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public WizardPage SelectedPage { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Wizard Pages")]
        public WizardPageCollection WizardPages { get; }

        [Category("Wizard Pages"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Stack PagesHistory { get; }

        [Obsolete("Property is obsolete and no longer applies"), DefaultValue(3), Browsable(false), Category("Wizard Buttons"), Description("Indicates flat style for buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FlatStyle ButtonFlatStyle { get; set; }

        [Browsable(true), Description("Indicates the height of the wizard command buttons"), DefaultValue(0x16), Category("Wizard Buttons")]
        public int ButtonHeight { get; set; }

        [DefaultValue(false), Description("Indicates whether back button causes validation to be performed on any controls that require validation when it receives focus."), Category("Wizard Buttons"), Browsable(true)]
        public bool BackButtonCausesValidation { get; set; }

        [Browsable(true), Description("Indicates tab index of back button."), DefaultValue(1), Category("Wizard Buttons")]
        public int BackButtonTabIndex { get; set; }

        [DefaultValue(true), Description("Indicates whether the user can give the focus to this back button using the TAB key."), Category("Wizard Buttons"), Browsable(true)]
        public bool BackButtonTabStop { get; set; }

        [Description("Indicates caption of the button"), Localizable(true), DefaultValue("< Back"), Category("Wizard Buttons"), Browsable(true)]
        public string BackButtonText { get; set; }

        [DefaultValue(0x4a), Browsable(true), Category("Wizard Buttons"), Description("Indicates width of button")]
        public int BackButtonWidth { get; set; }

        [Description("Indicates whether button is auto sized"), DefaultValue(false), Browsable(true), Category("Wizard Buttons")]
        public bool BackButtonAutoSize { get; set; }

        [Description("Indicates button auto-size mode"), DefaultValue(1), Browsable(true), Category("Wizard Buttons")]
        public AutoSizeMode BackButtonAutoSizeMode { get; set; }

        [DefaultValue(true), Category("Wizard Buttons"), Description("Indicates whether button causes validation to be performed on any controls that require validation when it receives focus."), Browsable(true)]
        public bool NextButtonCausesValidation { get; set; }

        [Browsable(true), Description("Indicates tab index of next button."), DefaultValue(2), Category("Wizard Buttons")]
        public int NextButtonTabIndex { get; set; }

        [Browsable(true), Category("Wizard Buttons"), Description("Indicates whether the user can give the focus to button using the TAB key."), DefaultValue(true)]
        public bool NextButtonTabStop { get; set; }

        [Description("Indicates caption of the button"), Browsable(true), Localizable(true), DefaultValue("Next >"), Category("Wizard Buttons")]
        public string NextButtonText { get; set; }

        [Browsable(true), Category("Wizard Buttons"), Description("Indicates width of button"), DefaultValue(0x4a)]
        public int NextButtonWidth { get; set; }

        [Description("Indicates whether button is auto sized"), Browsable(true), DefaultValue(false), Category("Wizard Buttons")]
        public bool NextButtonAutoSize { get; set; }

        [Description("Indicates button auto-size mode"), Category("Wizard Buttons"), DefaultValue(1), Browsable(true)]
        public AutoSizeMode NextButtonAutoSizeMode { get; set; }

        [DefaultValue(false), Browsable(true), Category("Wizard Buttons"), Description("Indicates whether button causes validation to be performed on any controls that require validation when it receives focus.")]
        public bool CancelButtonCausesValidation { get; set; }

        [DefaultValue(4), Description("Indicates tab index of the button."), Browsable(true), Category("Wizard Buttons")]
        public int CancelButtonTabIndex { get; set; }

        [Browsable(true), DefaultValue(true), Category("Wizard Buttons"), Description("Indicates whether the user can give the focus to button using the TAB key.")]
        public bool CancelButtonTabStop { get; set; }

        [Description("Indicates caption of the button"), Localizable(true), Category("Wizard Buttons"), Browsable(true)]
        public string CancelButtonText { get; set; }

        [Description("Indicates width of button"), Category("Wizard Buttons"), Browsable(true), DefaultValue(0x4a)]
        public int CancelButtonWidth { get; set; }

        [DefaultValue(false), Browsable(true), Category("Wizard Buttons"), Description("Indicates whether button is auto sized")]
        public bool CancelButtonAutoSize { get; set; }

        [DefaultValue(1), Description("Indicates button auto-size mode"), Browsable(true), Category("Wizard Buttons")]
        public AutoSizeMode CancelButtonAutoSizeMode { get; set; }

        [Browsable(true), DefaultValue(true), Category("Wizard Buttons"), Description("Indicates whether button causes validation to be performed on any controls that require validation when it receives focus.")]
        public bool FinishButtonCausesValidation { get; set; }

        [Description("Indicates tab index of the button."), Browsable(true), DefaultValue(4), Category("Wizard Buttons")]
        public int FinishButtonTabIndex { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether the user can give the focus to button using the TAB key."), Category("Wizard Buttons")]
        public bool FinishButtonTabStop { get; set; }

        [Description("Indicates caption of the button"), Browsable(true), Localizable(true), DefaultValue("Finish"), Category("Wizard Buttons")]
        public string FinishButtonText { get; set; }

        [Category("Wizard Buttons"), Browsable(true), DefaultValue(0x4a), Description("Indicates width of button")]
        public int FinishButtonWidth { get; set; }

        [Browsable(true), DefaultValue(false), Category("Wizard Buttons"), Description("Indicates whether Finish button is always visible or only when needed.")]
        public bool FinishButtonAlwaysVisible { get; set; }

        [DefaultValue(false), Browsable(true), Category("Wizard Buttons"), Description("Indicates whether button is auto sized")]
        public bool FinishButtonAutoSize { get; set; }

        [DefaultValue(1), Browsable(true), Description("Indicates button auto-size mode"), Category("Wizard Buttons")]
        public AutoSizeMode FinishButtonAutoSizeMode { get; set; }

        [Browsable(true), Description("Indicates whether button causes validation to be performed on any controls that require validation when it receives focus."), DefaultValue(false), Category("Wizard Buttons")]
        public bool HelpButtonCausesValidation { get; set; }

        [Category("Wizard Buttons"), DefaultValue(true), Description("Indicates whether button is visible"), Browsable(true)]
        public bool HelpButtonVisible { get; set; }

        [DefaultValue(5), Category("Wizard Buttons"), Description("Indicates tab index of the button."), Browsable(true)]
        public int HelpButtonTabIndex { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether the user can give the focus to button using the TAB key."), Category("Wizard Buttons")]
        public bool HelpButtonTabStop { get; set; }

        [Localizable(true), DefaultValue("Help"), Category("Wizard Buttons"), Description("Indicates caption of the button"), Browsable(true)]
        public string HelpButtonText { get; set; }

        [DefaultValue(0x4a), Description("Indicates width of button"), Browsable(true), Category("Wizard Buttons")]
        public int HelpButtonWidth { get; set; }

        [Description("Indicates whether button is auto sized"), Browsable(true), DefaultValue(false), Category("Wizard Buttons")]
        public bool HelpButtonAutoSize { get; set; }

        [Category("Wizard Buttons"), Description("Indicates button auto-size mode"), Browsable(true), DefaultValue(1)]
        public AutoSizeMode HelpButtonAutoSizeMode { get; set; }

        [Category("Header and Footer"), Description("Indicates height of the wizard footer."), Browsable(true), DefaultValue(0x2e)]
        public int FooterHeight { get; set; }

        [Browsable(true), Category("Header and Footer"), Description("Indicates height of the wizard header."), DefaultValue(60)]
        public int HeaderHeight { get; set; }

        [DefaultValue(1), Description("Indicates header image alignment."), Category("Header and Footer")]
        public eWizardTitleImageAlignment HeaderImageAlignment { get; set; }

        [Category("Header and Footer"), Description("Indicates header image size for interior wizard pages."), Browsable(true)]
        public Size HeaderImageSize { get; set; }

        [Browsable(true), Category("Header and Footer"), Description("Indicates indentation of header title label."), DefaultValue(0x10)]
        public int HeaderTitleIndent { get; set; }

        [Browsable(true), Category("Header and Footer"), Description("Indicates indentation of header description label."), DefaultValue(0x2c)]
        public int HeaderDescriptionIndent { get; set; }

        [Description(" Indicates the font used to render header description text."), Category("Header and Footer")]
        public Font HeaderDescriptionFont { get; set; }

        [Description("Indicates the font used to render caption header text."), Category("Header and Footer")]
        public Font HeaderCaptionFont { get; set; }

        [Description("Indicates whether description text displayed in wizard header is visible."), DefaultValue(true), Category("Header and Footer")]
        public bool HeaderDescriptionVisible { get; set; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), Description("Gets or sets header background style.")]
        public ElementStyle HeaderStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), Description("Gets or sets footer background style.")]
        public ElementStyle FooterStyle { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ButtonX NextButtonControl { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ButtonX BackButtonControl { get; }

        private bool IsRightToLeft { get; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether Focus cues on wizard navigation buttons are enabled.")]
        public bool ButtonFocusCuesEnabled { get; set; }

        [Browsable(false), DefaultValue(0)]
        public eWizardStyle ButtonStyle { get; set; }

        [Browsable(false), DefaultValue("")]
        public string LicenseKey { get; set; }
    }
}

