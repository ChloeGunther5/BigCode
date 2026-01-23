namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.WizardPageDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class WizardPage : PanelControl
    {
        private eWizardButtonState m_BackButtonEnabled;
        private eWizardButtonState m_BackButtonVisible;
        private eWizardButtonState m_NextButtonEnabled;
        private eWizardButtonState m_NextButtonVisible;
        private eWizardButtonState m_FinishButtonEnabled;
        private eWizardButtonState m_CancelButtonEnabled;
        private eWizardButtonState m_CancelButtonVisible;
        private eWizardButtonState m_HelpButtonEnabled;
        private eWizardButtonState m_HelpButtonVisible;
        private string m_PageTitle;
        private string m_PageDescription;
        private Image m_PageHeaderImage;
        private string m_FormCaption;
        private bool m_InteriorPage;
        private WizardCancelPageChangeEventHandler BeforePageDisplayed;
        private WizardPageChangeEventHandler AfterPageDisplayed;
        private WizardPageChangeEventHandler AfterPageHidden;
        private CancelEventHandler BackButtonClick;
        private CancelEventHandler NextButtonClick;
        private CancelEventHandler FinishButtonClick;
        private CancelEventHandler CancelButtonClick;
        private CancelEventHandler HelpButtonClick;

        [Description("Occurs before page is displayed")]
        public event WizardPageChangeEventHandler AfterPageDisplayed;

        public event WizardPageChangeEventHandler AfterPageHidden;

        [Description("Occurs when Back button is clicked.")]
        public event CancelEventHandler BackButtonClick;

        [Description("Occurs before page is displayed")]
        public event WizardCancelPageChangeEventHandler BeforePageDisplayed;

        [Description("Occurs when Cancel button is clicked.")]
        public event CancelEventHandler CancelButtonClick;

        [Description("Occurs when Finish button is clicked.")]
        public event CancelEventHandler FinishButtonClick;

        [Description("Occurs when Help button is clicked.")]
        public event CancelEventHandler HelpButtonClick;

        [Description("Occurs when Next button is clicked.")]
        public event CancelEventHandler NextButtonClick;

        public WizardPage();
        protected override void Dispose(bool disposing);
        internal void InvokeAfterPageDisplayed(WizardPageChangeEventArgs e);
        internal void InvokeAfterPageHidden(WizardPageChangeEventArgs e);
        internal void InvokeBackButtonClick(CancelEventArgs e);
        internal void InvokeBeforePageDisplayed(WizardCancelPageChangeEventArgs e);
        internal void InvokeCancelButtonClick(CancelEventArgs e);
        internal void InvokeFinishButtonClick(CancelEventArgs e);
        internal void InvokeHelpButtonClick(CancelEventArgs e);
        internal void InvokeNextButtonClick(CancelEventArgs e);
        protected virtual void OnAfterPageDisplayed(WizardPageChangeEventArgs e);
        protected virtual void OnAfterPageHidden(WizardPageChangeEventArgs e);
        protected virtual void OnBackButtonClick(CancelEventArgs e);
        protected virtual void OnBeforePageDisplayed(WizardCancelPageChangeEventArgs e);
        protected virtual void OnCancelButtonClick(CancelEventArgs e);
        protected virtual void OnFinishButtonClick(CancelEventArgs e);
        protected virtual void OnHelpButtonClick(CancelEventArgs e);
        private void OnInnerPageChanged();
        protected virtual void OnNextButtonClick(CancelEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        public bool ShouldSerializeBackColor();
        private void UpdatePageState();

        [Browsable(false)]
        public bool IsSelected { get; }

        [Browsable(true), Category("Page Options"), Description("Indicates whether back button is enabled when page is active."), DefaultValue(2)]
        public eWizardButtonState BackButtonEnabled { get; set; }

        [Description("Indicates whether back button is visible when page is active."), DefaultValue(2), Browsable(true), Category("Page Options")]
        public eWizardButtonState BackButtonVisible { get; set; }

        [DefaultValue(2), Category("Page Options"), Description("Indicates whether next button is enabled when page is active."), Browsable(true)]
        public eWizardButtonState NextButtonEnabled { get; set; }

        [Description("Indicates whether next button is visible when page is active."), Category("Page Options"), Browsable(true), DefaultValue(2)]
        public eWizardButtonState NextButtonVisible { get; set; }

        [DefaultValue(2), Category("Page Options"), Description("Indicates whether finish button is enabled when page is active."), Browsable(true)]
        public eWizardButtonState FinishButtonEnabled { get; set; }

        [DefaultValue(2), Browsable(true), Description("Indicates whether cancel button is enabled when page is active."), Category("Page Options")]
        public eWizardButtonState CancelButtonEnabled { get; set; }

        [DefaultValue(2), Category("Page Options"), Description("Indicates whether cancel button is visible when page is active."), Browsable(true)]
        public eWizardButtonState CancelButtonVisible { get; set; }

        [Category("Page Options"), DefaultValue(2), Description("Indicates whether help button is enabled when page is active."), Browsable(true)]
        public eWizardButtonState HelpButtonEnabled { get; set; }

        [DefaultValue(2), Category("Page Options"), Description("Indicates whether help button is visible when page is active."), Browsable(true)]
        public eWizardButtonState HelpButtonVisible { get; set; }

        [DefaultValue((string) null), Browsable(true), Description("Indicates the page header image when page is an interior page."), Category("Page Options")]
        public Image PageHeaderImage { get; set; }

        [Localizable(true), DefaultValue(""), Category("Page Options"), Description("Indicates text that is displayed as title in wizard header."), Browsable(true)]
        public string PageTitle { get; set; }

        [Browsable(true), Localizable(true), Category("Page Options"), Description("Indicates text that is displayed as description in wizard header when page is active."), DefaultValue("")]
        public string PageDescription { get; set; }

        [Category("Page Options"), Localizable(true), Browsable(true), Description("Indicates text that is displayed on form caption when page is active."), DefaultValue("")]
        public string FormCaption { get; set; }

        [DefaultValue(true), Category("Page Options"), Browsable(true), Description("Indicates whether page is inner page.")]
        public bool InteriorPage { get; set; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), EditorBrowsable(EditorBrowsableState.Always)]
        public override Color BackColor { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool Visible { get; set; }
    }
}

