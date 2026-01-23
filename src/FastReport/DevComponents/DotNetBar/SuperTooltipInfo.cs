namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false), Localizable(true), TypeConverter("FastReport.DevComponents.DotNetBar.Design.SuperTooltipInfoConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignTimeVisible(false)]
    public class SuperTooltipInfo
    {
        private bool m_HeaderVisible;
        private bool m_FooterVisible;
        private string m_HeaderText;
        private string m_FooterText;
        private Image m_FooterImage;
        private string m_BodyText;
        private Image m_BodyImage;
        private Size m_CustomSize;
        private eTooltipColor m_Color;

        public SuperTooltipInfo()
        {
            this.m_HeaderVisible = true;
            this.m_FooterVisible = true;
            this.m_HeaderText = "";
            this.m_FooterText = "";
            this.m_BodyText = "";
            this.m_CustomSize = Size.Empty;
            this.m_Color = eTooltipColor.Gray;
        }

        public SuperTooltipInfo(string headerText, string footerText, string bodyText, Image bodyImage, Image footerImage, eTooltipColor color)
        {
            this.m_HeaderVisible = true;
            this.m_FooterVisible = true;
            this.m_HeaderText = "";
            this.m_FooterText = "";
            this.m_BodyText = "";
            this.m_CustomSize = Size.Empty;
            this.m_Color = eTooltipColor.Gray;
            this.m_HeaderText = headerText;
            this.m_FooterText = footerText;
            this.m_BodyText = bodyText;
            this.m_BodyImage = bodyImage;
            this.m_FooterImage = footerImage;
            this.m_Color = color;
        }

        public SuperTooltipInfo(string headerText, string footerText, string bodyText, Image bodyImage, Image footerImage, eTooltipColor color, bool headerVisible, bool footerVisible, Size customSize)
        {
            this.m_HeaderVisible = true;
            this.m_FooterVisible = true;
            this.m_HeaderText = "";
            this.m_FooterText = "";
            this.m_BodyText = "";
            this.m_CustomSize = Size.Empty;
            this.m_Color = eTooltipColor.Gray;
            this.m_HeaderText = headerText;
            this.m_FooterText = footerText;
            this.m_BodyText = bodyText;
            this.m_BodyImage = bodyImage;
            this.m_FooterImage = footerImage;
            this.m_HeaderVisible = headerVisible;
            this.m_FooterVisible = footerVisible;
            this.m_CustomSize = customSize;
            this.m_Color = color;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomSize() => 
            !this.m_CustomSize.IsEmpty;

        [Browsable(true), Localizable(true), Description("Indicates whether header text is visible."), DefaultValue(true)]
        public bool HeaderVisible
        {
            get => 
                this.m_HeaderVisible;
            set => 
                this.m_HeaderVisible = value;
        }

        [Browsable(true), Description("Indicates whether footer text is visible."), Localizable(true), DefaultValue(true)]
        public bool FooterVisible
        {
            get => 
                this.m_FooterVisible;
            set => 
                this.m_FooterVisible = value;
        }

        [Browsable(true), Description("Indicates header text."), DefaultValue(""), Localizable(true)]
        public string HeaderText
        {
            get => 
                this.m_HeaderText;
            set => 
                this.m_HeaderText = value;
        }

        [Browsable(true), Description("Indicates footer text."), Localizable(true), DefaultValue("")]
        public string FooterText
        {
            get => 
                this.m_FooterText;
            set => 
                this.m_FooterText = value;
        }

        [Localizable(true), Browsable(true), Description("Indicates body text."), DefaultValue("")]
        public string BodyText
        {
            get => 
                this.m_BodyText;
            set => 
                this.m_BodyText = value;
        }

        [Localizable(true), Description("Indicates body image displayed to the left of body text."), Browsable(true), DefaultValue((string) null)]
        public Image BodyImage
        {
            get => 
                this.m_BodyImage;
            set => 
                this.m_BodyImage = value;
        }

        [Description("Indicates footer image displayed to the left of footer text."), Browsable(true), DefaultValue((string) null), Localizable(true)]
        public Image FooterImage
        {
            get => 
                this.m_FooterImage;
            set => 
                this.m_FooterImage = value;
        }

        [Browsable(true), Localizable(true), Description("Indicates custom size for tooltip.")]
        public Size CustomSize
        {
            get => 
                this.m_CustomSize;
            set => 
                this.m_CustomSize = value;
        }

        [DefaultValue(0x11), Description("Indicates predefined tooltip color."), Localizable(true), Browsable(true)]
        public eTooltipColor Color
        {
            get => 
                this.m_Color;
            set => 
                this.m_Color = value;
        }
    }
}

