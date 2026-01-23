namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false)]
    public class RibbonLocalization
    {
        private string m_QatRemoveItemText;
        private string m_QatAddItemText;
        private string m_QatCustomizeText;
        private string m_QatPlaceBelowRibbonText;
        private string m_QatPlaceAboveRibbonText;
        private string m_QatDialogOkButton;
        private string m_QatDialogCancelButton;
        private string m_QatDialogAddButton;
        private string m_QatDialogRemoveButton;
        private string m_QatDialogCategoriesLabel;
        private string m_QatDialogPlacementCheckbox;
        private string m_QatDialogCaption;
        private string m_MinimizeRibbonText;
        private string m_MaximizeRibbonText;
        private string m_QatCustomizeMenuLabel;

        public RibbonLocalization();

        [Category("QAT Customize Dialog"), Localizable(true), Description("Indicates the the title text of the Quick Access Toolbar Customize dialog form.")]
        public string QatDialogCaption { get; set; }

        [Localizable(true), Description("Indicates the text of the 'Place Quick Access Toolbar below the Ribbon' check-box on the Quick Access Toolbar Customize dialog form."), Category("QAT Customize Dialog")]
        public string QatDialogPlacementCheckbox { get; set; }

        [Category("QAT Customize Dialog"), Localizable(true), Description("Indicates the text of the Choose commands from label on the Quick Access Toolbar Customize dialog form.")]
        public string QatDialogCategoriesLabel { get; set; }

        [Category("QAT Customize Dialog"), Localizable(true), Description("Indicates the text of the Remove button on the Quick Access Toolbar Customize dialog form.")]
        public string QatDialogRemoveButton { get; set; }

        [Localizable(true), Category("QAT Customize Dialog"), Description("Indicates the text of the Add button on the Quick Access Toolbar Customize dialog form.")]
        public string QatDialogAddButton { get; set; }

        [Category("QAT Customize Dialog"), Localizable(true), Description("Indicates the text of the OK button on the Quick Access Toolbar Customize dialog form.")]
        public string QatDialogOkButton { get; set; }

        [Category("QAT Customize Dialog"), Localizable(true), Description("Indicates the text of the OK button on the Quick Access Toolbar Customize dialog form.")]
        public string QatDialogCancelButton { get; set; }

        [Localizable(true), Description("Indicates the text that is used on context menu used to customize Quick Access Toolbar."), Category("Quick Access Toolbar")]
        public string QatRemoveItemText { get; set; }

        [Localizable(true), Description("Indicates the text that is used on context menu used to customize Quick Access Toolbar."), Category("Quick Access Toolbar")]
        public string QatAddItemText { get; set; }

        [Localizable(true), Description("Indicates the text that is used on context menu used to customize Quick Access Toolbar."), Category("Quick Access Toolbar")]
        public string QatCustomizeText { get; set; }

        [Localizable(true), Description("Indicates text that is used on Quick Access Toolbar customize menu label."), Category("Quick Access Toolbar")]
        public string QatCustomizeMenuLabel { get; set; }

        [Localizable(true), Description("Indicates the text that is used on context menu used to change placement of the Quick Access Toolbar."), Category("Quick Access Toolbar")]
        public string QatPlaceBelowRibbonText { get; set; }

        [Localizable(true), Description("Indicates the text that is used on context menu used to change placement of the Quick Access Toolbar."), Category("Quick Access Toolbar")]
        public string QatPlaceAboveRibbonText { get; set; }

        [Localizable(true), Description("Indicates text that is used on context menu item used to minimize the Ribbon."), Category("Quick Access Toolbar")]
        public string MinimizeRibbonText { get; set; }

        [Category("Quick Access Toolbar"), Localizable(true), Description("Indicates text that is used on context menu item used to maximize the Ribbon.")]
        public string MaximizeRibbonText { get; set; }
    }
}

