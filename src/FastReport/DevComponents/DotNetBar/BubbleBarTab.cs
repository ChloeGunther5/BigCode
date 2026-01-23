namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;

    [DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.BubbleBarTabDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class BubbleBarTab : Component, ISimpleTab, IBlock
    {
        private string m_Text;
        private BubbleBar m_Parent;
        private bool m_Visible;
        private Rectangle m_DisplayRectangle;
        private Color m_BackColor;
        private Color m_BackColor2;
        private int m_BackColorGradientAngle;
        private Color m_LightBorderColor;
        private Color m_DarkBorderColor;
        private Color m_BorderColor;
        private Color m_TextColor;
        private string m_Name;
        private eTabItemColor m_PredefinedColor;
        private object m_Tag;
        private BubbleButtonCollection m_Buttons;
        private bool m_Focus;
        private Padding _Margin;

        public BubbleBarTab();
        public BubbleBarTab(IContainer container);
        public Font GetTabFont();
        internal void OnButtonInserted(BubbleButton button);
        internal void OnButtonRemoved(BubbleButton button);
        internal void OnButtonsCollectionClear();
        private void Refresh();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBackColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDarkBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetLightBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetTextColor();
        internal void SetParent(BubbleBar parent);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBackColor2();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeDarkBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLightBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeTextColor();
        public override string ToString();

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Returns collection of buttons on the tab."), Editor("FastReport.DevComponents.DotNetBar.Design.BubbleButtonCollectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public BubbleButtonCollection Buttons { get; }

        [Browsable(true), Localizable(true), DevCoBrowsable(true), Category("Appearance"), Description("Indicates the text displayed on the tab.")]
        public string Text { get; set; }

        [Browsable(true), DefaultValue(true), Description("Indicates whether the tab is visible."), DevCoBrowsable(true), Category("Behavior")]
        public bool Visible { get; set; }

        [Browsable(false)]
        public Rectangle DisplayRectangle { get; }

        [Category("Data"), Description("Indicates text that contains data about the cell."), Browsable(false), DefaultValue((string) null)]
        public object Tag { get; set; }

        [DefaultValue(""), Browsable(true), Category("Data"), Description("Indicates text that contains data about the cell.")]
        public string TagString { get; set; }

        [Browsable(true), Description("Indicates the inactive tab background color."), Category("Style")]
        public Color BackColor { get; set; }

        [Category("Style"), Description("Indicates the inactive tab target gradient background color."), Browsable(true)]
        public Color BackColor2 { get; set; }

        [Browsable(true), Description("Indicates the gradient angle."), Category("Style"), DefaultValue(90)]
        public int BackColorGradientAngle { get; set; }

        [Browsable(true), Description("Indicates the inactive tab light border color."), Category("Style")]
        public Color LightBorderColor { get; set; }

        [Browsable(true), Description("Indicates the inactive tab dark border color."), Category("Style")]
        public Color DarkBorderColor { get; set; }

        [Browsable(true), Description("Indicates the inactive tab border color."), Category("Style")]
        public Color BorderColor { get; set; }

        [Browsable(true), Description("Indicates the inactive tab text color."), Category("Style")]
        public Color TextColor { get; set; }

        [Description("Indicates the name used to identify item."), DevCoBrowsable(true), Category("Design"), Browsable(true)]
        public string Name { get; set; }

        [Browsable(true), DefaultValue(0), Category("Style"), Description("Applies predefined color to tab.")]
        public eTabItemColor PredefinedColor { get; set; }

        [Browsable(false)]
        public bool IsSelected { get; }

        [Browsable(false)]
        public bool IsMouseOver { get; }

        eTabStripAlignment ISimpleTab.TabAlignment { get; }

        [Browsable(false)]
        public BubbleBar Parent { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Focus { get; set; }

        Rectangle IBlock.Bounds { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        Padding IBlock.Margin { get; set; }
    }
}

