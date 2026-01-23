namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Xml;

    public class ColorScheme
    {
        private Color m_MenuBarBackground;
        private bool m_MenuBarBackgroundCustom;
        private Color m_MenuBarBackground2;
        private bool m_MenuBarBackground2Custom;
        private int m_MenuBarBackgroundGradientAngle;
        private Color m_BarBackground;
        private bool m_BarBackgroundCustom;
        private Color m_BarBackground2;
        private bool m_BarBackground2Custom;
        private int m_BarBackgroundGradientAngle;
        private Color m_BarCaptionBackground;
        private bool m_BarCaptionBackgroundCustom;
        private Color m_BarCaptionBackground2;
        private bool m_BarCaptionBackground2Custom;
        private int m_BarCaptionBackgroundGradientAngle;
        private Color m_BarCaptionText;
        private bool m_BarCaptionTextCustom;
        private Color m_BarCaptionInactiveBackground;
        private bool m_BarCaptionInactiveBackgroundCustom;
        private Color m_BarCaptionInactiveBackground2;
        private bool m_BarCaptionInactiveBackground2Custom;
        private int m_BarCaptionInactiveBackgroundGAngle;
        private Color m_BarCaptionInactiveText;
        private bool m_BarCaptionInactiveTextCustom;
        private Color m_BarPopupBackground;
        private bool m_BarPopupBackgroundCustom;
        private Color m_BarPopupBorder;
        private bool m_BarPopupBorderCustom;
        private Color m_BarDockedBorder;
        private bool m_BarDockedBorderCustom;
        private Color m_BarStripeColor;
        private bool m_BarStripeColorCustom;
        private Color m_BarFloatingBorder;
        private bool m_BarFloatingBorderCustom;
        private Color m_ItemBackground;
        private bool m_ItemBackgroundCustom;
        private Color m_ItemBackground2;
        private bool m_ItemBackground2Custom;
        private int m_ItemBackgroundGradientAngle;
        private Color m_ItemText;
        private bool m_ItemTextCustom;
        private Color m_ItemDisabledBackground;
        private bool m_ItemDisabledBackgroundCustom;
        private Color m_ItemDisabledText;
        private bool m_ItemDisabledTextCustom;
        private Color m_ItemHotBackground;
        private bool m_ItemHotBackgroundCustom;
        private Color m_ItemHotBackground2;
        private bool m_ItemHotBackground2Custom;
        private int m_ItemHotBackgroundGradientAngle;
        private Color m_ItemHotText;
        private bool m_ItemHotTextCustom;
        private Color m_ItemHotBorder;
        private bool m_ItemHotBorderCustom;
        private Color m_ItemPressedBackground;
        private bool m_ItemPressedBackgroundCustom;
        private Color m_ItemPressedBackground2;
        private bool m_ItemPressedBackground2Custom;
        private int m_ItemPressedBackgroundGradientAngle;
        private Color m_ItemPressedText;
        private bool m_ItemPressedTextCustom;
        private Color m_ItemPressedBorder;
        private bool m_ItemPressedBorderCustom;
        private Color m_ItemSeparator;
        private bool m_ItemSeparatorCustom;
        private Color m_ItemSeparatorShade;
        private bool m_ItemSeparatorShadeCustom;
        private Color m_ItemExpandedBackground;
        private bool m_ItemExpandedBackgroundCustom;
        private Color m_ItemExpandedBackground2;
        private bool m_ItemExpandedBackground2Custom;
        private int m_ItemExpandedBackgroundGradientAngle;
        private Color m_ItemExpandedText;
        private bool m_ItemExpandedTextCustom;
        private Color m_ItemExpandedShadow;
        private bool m_ItemExpandedShadowCustom;
        private Color m_ItemExpandedBorder;
        private bool m_ItemExpandedBorderCustom;
        private Color m_ItemCheckedBackground;
        private bool m_ItemCheckedBackgroundCustom;
        private int m_ItemCheckedBackgroundGradientAngle;
        private Color m_ItemCheckedBackground2;
        private bool m_ItemCheckedBackground2Custom;
        private Color m_ItemCheckedBorder;
        private bool m_ItemCheckedBorderCustom;
        private Color m_ItemCheckedText;
        private bool m_ItemCheckedTextCustom;
        private Color m_MenuBorder;
        private bool m_MenuBorderCustom;
        private Color m_MenuBackground;
        private bool m_MenuBackgroundCustom;
        private Color m_MenuBackground2;
        private bool m_MenuBackground2Custom;
        private int m_MenuBackgroundGradientAngle;
        private Color m_MenuSide;
        private bool m_MenuSideCustom;
        private Color m_MenuSide2;
        private bool m_MenuSide2Custom;
        private int m_MenuSideGradientAngle;
        private Color m_MenuUnusedBackground;
        private bool m_MenuUnusedBackgroundCustom;
        private Color m_MenuUnusedSide;
        private bool m_MenuUnusedSideCustom;
        private Color m_MenuUnusedSide2;
        private bool m_MenuUnusedSide2Custom;
        private int m_MenuUnusedSideGradientAngle;
        private Color m_ItemDesignTimeBorder;
        private bool m_ItemDesignTimeBorderCustom;
        private Color m_CustomizeBackground;
        private bool m_CustomizeBackgroundCustom;
        private Color m_CustomizeBackground2;
        private bool m_CustomizeBackground2Custom;
        private int m_CustomizeBackgroundGradientAngle;
        private Color m_CustomizeText;
        private bool m_CustomizeTextCustom;
        private Color m_PanelBackground;
        private bool m_PanelBackgroundCustom;
        private Color m_PanelBackground2;
        private bool m_PanelBackground2Custom;
        private int m_PanelBackgroundGradientAngle;
        private Color m_PanelText;
        private bool m_PanelTextCustom;
        private Color m_PanelBorder;
        private bool m_PanelBorderCustom;
        private Color m_SplitterBackground;
        private bool m_SplitterBackgroundCustom;
        private Color m_SplitterBackground2;
        private bool m_SplitterBackground2Custom;
        private int m_SplitterBackgroundGradientAngle;
        private Color m_SplitterText;
        private bool m_SplitterTextCustom;
        private Color m_SplitterBorder;
        private bool m_SplitterBorderCustom;
        private Color m_ExplorerBarBackground;
        private bool m_ExplorerBarBackgroundCustom;
        private Color m_ExplorerBarBackground2;
        private bool m_ExplorerBarBackground2Custom;
        private int m_ExplorerBarBackgroundGradientAngle;
        internal bool _DesignTimeSchemeChanged;
        private eDotNetBarStyle m_Style;
        private Color m_DockSiteBackColor;
        private bool m_DockSiteBackColorCustom;
        private Color m_DockSiteBackColor2;
        private bool m_DockSiteBackColor2Custom;
        private int m_DockSiteBackColorGradientAngle;
        private ePredefinedColorScheme m_PredefinedColorScheme;
        private Color m_MdiSystemItemForeground;
        private Image _AutoHidePanelBackgroundImage;
        private Color _AutoHidePanelBackground;
        private Color _AutoHidePanelBackground2;
        private Color _AutoHideTabBackground;
        private Color _AutoHideTabBackground2;
        private int _AutoHideTabBackgroundGradientAngle;
        private Color _AutoHideTabText;
        private Color _AutoHideTabBorder;
        private Color _AutoHideSelectedTabBackground;
        private Color _AutoHideSelectedTabBackground2;
        private Color _AutoHideSelectedTabText;
        private Color _AutoHideSelectedTabBorder;

        public ColorScheme();
        public ColorScheme(eColorSchemeStyle cs);
        public ColorScheme(eDotNetBarStyle style);
        public ColorScheme(Graphics graphics);
        public void Deserialize(XmlElement xmlElem);
        private void GenerateScheme();
        private void GenerateScheme2003();
        private void GenerateSchemeDefault();
        public static Color GetColor(int rgb);
        public static Color GetColor(string rgbHex);
        public static Color GetColor(int alpha, int rgb);
        public void Refresh();
        public void Refresh(Graphics graphics, bool bSystemColorEvent);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHidePanelBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHidePanelBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideSelectedTabBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideSelectedTabBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideSelectedTabBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideSelectedTabText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideTabBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideTabBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideTabBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAutoHideTabText();
        public void ResetChangedFlag();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMdiSystemItemForeground();
        private void SchemeOffice2007();
        private void SchemeXpBlue();
        private void SchemeXpBlue2003();
        private void SchemeXpBlueVS2005();
        private void SchemeXpOliveGreen();
        private void SchemeXpOliveGreen2003();
        private void SchemeXpOliveGreenVS2005();
        private void SchemeXpSilver();
        private void SchemeXpSilver2003();
        private void SchemeXpSilverVS2005();
        public void Serialize(XmlElement xmlElem);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHidePanelBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHidePanelBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideSelectedTabBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideSelectedTabBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideSelectedTabBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideSelectedTabText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideTabBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideTabBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideTabBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAutoHideTabText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarCaptionBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarCaptionBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarCaptionInactiveBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarCaptionInactiveBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarCaptionInactiveText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarCaptionText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarDockedBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarFloatingBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarPopupBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarPopupBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarStripeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomizeBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomizeBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCustomizeText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDockSiteBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDockSiteBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExplorerBarBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExplorerBarBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemCheckedBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemCheckedBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemCheckedBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemCheckedText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemDesignTimeBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemDisabledBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemDisabledText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemExpandedBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemExpandedBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemExpandedBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemExpandedShadow();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemExpandedText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemHotBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemHotBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemHotBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemHotText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemPressedBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemPressedBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemPressedBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemPressedText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemSeparator();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemSeparatorShade();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeItemText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMdiSystemItemForeground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuBarBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuBarBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuSide();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuSide2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuUnusedBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuUnusedSide();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMenuUnusedSide2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePanelBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePanelBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePanelBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePanelText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSplitterBackground();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSplitterBackground2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSplitterBorder();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSplitterText();
        internal void SwitchStyle(eDotNetBarStyle style);

        public eDotNetBarStyle Style { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Panel Colors"), Description("Specifies starting color of dock site.")]
        public Color DockSiteBackColor { get; set; }

        [Category("Panel Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies ending gradient color of dock site.")]
        public Color DockSiteBackColor2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Panel Colors"), Description("Specifies the gradient angle."), DefaultValue(0)]
        public int DockSiteBackColorGradientAngle { get; set; }

        [Category("Bar Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the menu bar background color.")]
        public Color MenuBarBackground { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the target menu bar gradient background color.")]
        public Color MenuBarBackground2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the gradient angle."), DefaultValue(90)]
        public int MenuBarBackgroundGradientAngle { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the background color for the bar when floating or when docked.")]
        public Color BarBackground { get; set; }

        [Description("Specifies the target gradient background color for the bar when floating or when docked."), Browsable(true), DevCoBrowsable(true), Category("Bar Colors")]
        public Color BarBackground2 { get; set; }

        [Category("Bar Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the gradient angle."), DefaultValue(90)]
        public int BarBackgroundGradientAngle { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the background color for the bar Caption.")]
        public Color BarCaptionBackground { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the target bar gradient background color for the bar Caption.")]
        public Color BarCaptionBackground2 { get; set; }

        [Category("Bar Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the gradient angle."), DefaultValue(90)]
        public int BarCaptionBackgroundGradientAngle { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the color for text of the Caption.")]
        public Color BarCaptionText { get; set; }

        [Description("Specifies the Bar Caption inactive (lost focus) background color."), DevCoBrowsable(true), Category("Bar Colors"), Browsable(true)]
        public Color BarCaptionInactiveBackground { get; set; }

        [Category("Bar Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the target background gradient Bar Caption inactive (lost focus) color.")]
        public Color BarCaptionInactiveBackground2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the gradient angle."), DefaultValue(90)]
        internal int BarCaptionInactiveBackgroundGAngle { get; set; }

        [Description("Specifies the Bar inactive (lost focus) text color."), DevCoBrowsable(true), Category("Bar Colors"), Browsable(true)]
        public Color BarCaptionInactiveText { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the background color for popup bars.")]
        public Color BarPopupBackground { get; set; }

        [Category("Bar Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the border color for popup bars.")]
        public Color BarPopupBorder { get; set; }

        [Category("Bar Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the border color for docked bars.")]
        public Color BarDockedBorder { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Bar Colors"), Description("Specifies the color of the grab handle stripes.")]
        public Color BarStripeColor { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Bar Colors"), Description("Specifies the border color for floating bars.")]
        public Color BarFloatingBorder { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the item background color.")]
        public Color ItemBackground { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Item Colors"), Description("Specifies the target item background gradient color.")]
        public Color ItemBackground2 { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the gradient angle."), DefaultValue(90)]
        public int ItemBackgroundGradientAngle { get; set; }

        [Description("Specifies the item text color."), DevCoBrowsable(true), Category("Item Colors"), Browsable(true)]
        public Color ItemText { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the background color for the item that is disabled.")]
        public Color ItemDisabledBackground { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Item Colors"), Description("Specifies the text color for the item that is disabled.")]
        public Color ItemDisabledText { get; set; }

        [Category("Item Colors"), Browsable(true), DevCoBrowsable(true), Description("Specifies the background color when mouse is over the item.")]
        public Color ItemHotBackground { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the target gradient background color when mouse is over the item.")]
        public Color ItemHotBackground2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Item Colors"), Description("Specifies the gradient angle."), DefaultValue(90)]
        public int ItemHotBackgroundGradientAngle { get; set; }

        [Description("Specifies the text color when mouse is over the item."), Browsable(true), DevCoBrowsable(true), Category("Item Colors")]
        public Color ItemHotText { get; set; }

        [Description("Specifies the border color when mouse is over the item."), Browsable(true), DevCoBrowsable(true), Category("Item Colors")]
        public Color ItemHotBorder { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the background color when item is pressed.")]
        public Color ItemPressedBackground { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the target gradient background color when item is pressed.")]
        public Color ItemPressedBackground2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Item Colors"), Description("Specifies the gradient angle."), DefaultValue(90)]
        public int ItemPressedBackgroundGradientAngle { get; set; }

        [Description("Specifies the text color when item is pressed."), Category("Item Colors"), Browsable(true), DevCoBrowsable(true)]
        public Color ItemPressedText { get; set; }

        [Description("Specifies the border color when item is pressed."), Browsable(true), DevCoBrowsable(true), Category("Item Colors")]
        public Color ItemPressedBorder { get; set; }

        [Description("Specifies the color for the item group separator."), Browsable(true), DevCoBrowsable(true), Category("Item Colors")]
        public Color ItemSeparator { get; set; }

        [Description("Specifies the color for the item group separator shade."), Browsable(true), DevCoBrowsable(true), Category("Item Colors")]
        public Color ItemSeparatorShade { get; set; }

        [DevCoBrowsable(true), Browsable(true), Description("Specifies the background color for the shadow of expanded item."), Category("Item Colors")]
        public Color ItemExpandedShadow { get; set; }

        [Browsable(true), Description("Specifies the background color for the expanded item."), DevCoBrowsable(true), Category("Item Colors")]
        public Color ItemExpandedBackground { get; set; }

        [Category("Item Colors"), Description("Specifies the target gradient background color for the expanded item."), Browsable(true), DevCoBrowsable(true)]
        public Color ItemExpandedBackground2 { get; set; }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(90), Category("Item Colors"), Description("Specifies the gradient angle.")]
        public int ItemExpandedBackgroundGradientAngle { get; set; }

        [Description("Specifies the text color for the expanded item."), Browsable(true), DevCoBrowsable(true), Category("Item Colors")]
        public Color ItemExpandedText { get; set; }

        [DevCoBrowsable(true), Description("Specifies the border color for the expanded item."), Browsable(true), Category("Item Colors")]
        public Color ItemExpandedBorder { get; set; }

        [Description("Specifies the background color for the checked item."), DevCoBrowsable(true), Category("Item Colors"), Browsable(true)]
        public Color ItemCheckedBackground { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the target gradient background color for the checked item.")]
        public Color ItemCheckedBackground2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Item Colors"), Description("Specifies the gradient angle."), DefaultValue(90)]
        public int ItemCheckedBackgroundGradientAngle { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the border color for the checked item.")]
        public Color ItemCheckedBorder { get; set; }

        [Category("Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the text color for the checked item.")]
        public Color ItemCheckedText { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Special Item Colors"), Description("Specifies the customize item background color.")]
        public Color CustomizeBackground { get; set; }

        [Category("Special Item Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the customize item target gradient background color.")]
        public Color CustomizeBackground2 { get; set; }

        [DefaultValue(90), DevCoBrowsable(true), Category("Special Item Colors"), Description("Specifies the customize item background color gradient angle."), Browsable(true)]
        public int CustomizeBackgroundGradientAngle { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Special Item Colors"), Description("Specifies the customize item text color.")]
        public Color CustomizeText { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Menu Colors"), Description("Specifies the color of the menu border.")]
        public Color MenuBorder { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Menu Colors"), Description("Specifies the background color of the menu.")]
        public Color MenuBackground { get; set; }

        [Category("Menu Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the target gradient background color of the menu.")]
        public Color MenuBackground2 { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Menu Colors"), Description("Specifies the angle of the gradient fill for the menu background."), DefaultValue(0)]
        public int MenuBackgroundGradientAngle { get; set; }

        [Category("Menu Colors"), DevCoBrowsable(true), Browsable(true), Description("Specifies the background color of the menu part (left side)  that is showing the images.")]
        public Color MenuSide { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Menu Colors"), Description("Specifies the target gradient background color of the menu part (left side)  that is showing the images.")]
        public Color MenuSide2 { get; set; }

        [DevCoBrowsable(true), Browsable(true), Description("Specifies the angle of the gradient fill for the menu part (left side) that is showing the images."), DefaultValue(0), Category("Menu Colors")]
        public int MenuSideGradientAngle { get; set; }

        [Browsable(true), Category("Menu Colors"), Description("Specifies the background color for the items that were not recently used."), DevCoBrowsable(true)]
        public Color MenuUnusedBackground { get; set; }

        [Description("Specifies the side bar color for the items that were not recently used."), Category("Menu Colors"), Browsable(true), DevCoBrowsable(true)]
        public Color MenuUnusedSide { get; set; }

        [Description("Specifies the target gradient side bar color for the items that were not recently used."), DevCoBrowsable(true), Browsable(true), Category("Menu Colors")]
        public Color MenuUnusedSide2 { get; set; }

        [DevCoBrowsable(true), Category("Menu Colors"), Description("Specifies the angle of the gradient fill for the menu part (left side) that is showing the images."), DefaultValue(0), Browsable(true)]
        public int MenuUnusedSideGradientAngle { get; set; }

        [Description("Specifies the border color for focused design-time item."), Category("Design Colors"), Browsable(true), DevCoBrowsable(true)]
        public Color ItemDesignTimeBorder { get; set; }

        [DevCoBrowsable(true), Category("Color Scheme"), Description("Indicates predefined color scheme. By default DotNetBar will automatically change and generate color scheme depending on system colors."), DefaultValue(0), Browsable(true)]
        public ePredefinedColorScheme PredefinedColorScheme { get; set; }

        [Browsable(true), DevCoBrowsable(true), Description("Specifies the background color of the panel."), Category("Panel Colors")]
        public Color PanelBackground { get; set; }

        [DevCoBrowsable(true), Category("Panel Colors"), Description("Specifies the target background gradient color of the panel."), Browsable(true)]
        public Color PanelBackground2 { get; set; }

        [DevCoBrowsable(true), Category("Panel Colors"), Description("Specifies the angle of the gradient fill for the panel background."), DefaultValue(90), Browsable(true)]
        public int PanelBackgroundGradientAngle { get; set; }

        [Category("Panel Colors"), DevCoBrowsable(true), Description("Specifies border color of the panel."), Browsable(true)]
        public Color PanelBorder { get; set; }

        [DevCoBrowsable(true), Category("Panel Colors"), Description("Specifies color of the text on the panel."), Browsable(true)]
        public Color PanelText { get; set; }

        [Description("Specifies the background color of the explorer bar."), Category("Explorer Bar Colors"), Browsable(true), DevCoBrowsable(true)]
        public Color ExplorerBarBackground { get; set; }

        [DevCoBrowsable(true), Category("Explorer Bar Colors"), Description("Specifies target gradient background color of the explorer bar."), Browsable(true)]
        public Color ExplorerBarBackground2 { get; set; }

        [DevCoBrowsable(true), Browsable(true), Description("Specifies the angle of the gradient fill for the explorer bar background."), DefaultValue(90), Category("Explorer Bar Colors")]
        public int ExplorerBarBackgroundGradientAngle { get; set; }

        [Browsable(true), Category("Item Colors"), Description("Specifies the foreground color of MDI System Item buttons."), DevCoBrowsable(true)]
        public Color MdiSystemItemForeground { get; set; }

        [DevCoBrowsable(true), Browsable(true), Description("Specifies the background color of the Splitter."), Category("Splitter Colors")]
        public Color SplitterBackground { get; set; }

        [Description("Specifies the target background gradient color of the Splitter."), DevCoBrowsable(true), Browsable(true), Category("Splitter Colors")]
        public Color SplitterBackground2 { get; set; }

        [DevCoBrowsable(true), Category("Splitter Colors"), Description("Specifies the angle of the gradient fill for the Splitter background."), DefaultValue(90), Browsable(true)]
        public int SplitterBackgroundGradientAngle { get; set; }

        [Description("Specifies border color of the Splitter."), Category("Splitter Colors"), Browsable(true), DevCoBrowsable(true)]
        public Color SplitterBorder { get; set; }

        [DevCoBrowsable(true), Category("Splitter Colors"), Description("Specifies color of the text on the Splitter."), Browsable(true)]
        public Color SplitterText { get; set; }

        [DevCoBrowsable(false), Browsable(false)]
        public bool SchemeChanged { get; }

        [Description("Indicates auto-hide panel background image if any."), Category("Auto-Hide Panel"), DefaultValue((string) null)]
        public Image AutoHidePanelBackgroundImage { get; set; }

        [Category("Auto-Hide Panel"), Description("Indicates color of auto-hide panel background.")]
        public Color AutoHidePanelBackground { get; set; }

        [Category("Auto-Hide Panel"), Description("Indicates color of auto-hide panel background.")]
        public Color AutoHidePanelBackground2 { get; set; }

        [Description("Indicates color of the auto-hide tab."), Category("Auto-Hide Panel")]
        public Color AutoHideTabBackground { get; set; }

        [Description("Indicates color of auto-hide tab."), Category("Auto-Hide Panel")]
        public Color AutoHideTabBackground2 { get; set; }

        [DefaultValue(90), Description("Gets or sets the auto-hide tab background gradient angle."), Category("Auto-Hide Panel")]
        public int AutoHideTabBackgroundGradientAngle { get; set; }

        [Description("Indicates color of auto-hide tab text."), Category("Auto-Hide Panel")]
        public Color AutoHideTabText { get; set; }

        [Description("Indicates color of auto-hide tab border."), Category("Auto-Hide Panel")]
        public Color AutoHideTabBorder { get; set; }

        [Description("Indicates color of the auto-hide tab."), Category("Auto-Hide Panel")]
        public Color AutoHideSelectedTabBackground { get; set; }

        [Category("Auto-Hide Panel"), Description("Indicates color of auto-hide tab.")]
        public Color AutoHideSelectedTabBackground2 { get; set; }

        [Description("Indicates color of auto-hide tab text."), Category("Auto-Hide Panel")]
        public Color AutoHideSelectedTabText { get; set; }

        [Category("Auto-Hide Panel"), Description("Indicates color of tab border.")]
        public Color AutoHideSelectedTabBorder { get; set; }
    }
}

