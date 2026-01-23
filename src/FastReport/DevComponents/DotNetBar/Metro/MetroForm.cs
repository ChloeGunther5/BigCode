namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class MetroForm : OfficeForm
    {
        private const string DefaultSettingsButtonText = "<font size=\"7\">SETTINGS</font>";
        private const string DefaultHelpButtonText = "<font size=\"7\">HELP</font>";
        private ButtonItem _Settings;
        private ButtonItem _Help;
        private string _HelpButtonText;
        private string _SettingsButtonText;
        private EventHandler SettingsButtonClick;
        private EventHandler HelpButtonClick;

        [Description("Occurs when HELP button, if displayed, is clicked.")]
        public event EventHandler HelpButtonClick;

        [Description("Occurs when SETTINGS button, if displayed, is clicked.")]
        public event EventHandler SettingsButtonClick;

        public MetroForm();
        protected override void CreateAdditionalCaptionItems(GenericItemContainer captionContainer);
        protected override LabelItem CreateTitleLabel();
        protected override void Dispose(bool disposing);
        protected override Color[] GetBorderColors(int borderSize);
        protected override GraphicsPath GetFormPath(Rectangle bounds);
        protected override Rectangle GetInnerFormBounds();
        private void InternalHelpButtonClick(object sender, EventArgs e);
        private void InternalSettingsButtonClick(object sender, EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected virtual void OnHelpButtonClick(EventArgs e);
        protected virtual void OnHelpButtonTextChanged(string oldValue, string newValue);
        protected virtual void OnSettingsButtonClick(EventArgs e);
        protected virtual void OnSettingsButtonTextChanged(string oldValue, string newValue);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        private void UpdateColorScheme();

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool EnableGlass { get; set; }

        [Description("Indicates whether SETTINGS button is visible."), DefaultValue(false), Category("Appearance")]
        public bool SettingsButtonVisible { get; set; }

        [DefaultValue(false), Description("Indicates whether HELP button is visible."), Category("Appearance")]
        public bool HelpButtonVisible { get; set; }

        [DefaultValue(""), Description("Indicates HELP button text"), Category("Appearance")]
        public string HelpButtonText { get; set; }

        [Description("Indicates SETTINGS button text"), DefaultValue(""), Category("Appearance")]
        public string SettingsButtonText { get; set; }
    }
}

