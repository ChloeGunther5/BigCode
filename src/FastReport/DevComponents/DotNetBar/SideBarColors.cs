namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class SideBarColors
    {
        public Color Border;
        public Color Background;
        public Color Background2;
        public Color BackgroundText;
        public Color HeaderBackground;
        public Color HeaderBackground2;
        public Color HeaderSideBackground;
        public Color HeaderSideBackground2;
        public Color HeaderHotBackground;
        public Color HeaderHotBackground2;
        public Color HeaderHotText;
        public Color HeaderSideHotBackground;
        public Color HeaderSideHotBackground2;
        public Color HeaderText;
        public Color ItemHotBackground;
        public Color ItemHotBackground2;
        public int ItemHotBackgroundGradientAngle;
        public Color ItemHotBorder;
        public Color ItemHotText;
        public Color ItemBackground;
        public Color ItemText;
        public Color ItemPressedBackground;
        public Color ItemPressedBackground2;
        public int ItemPressedBackgroundGradientAngle;
        public Color ItemPressedBorder;
        public Color ItemPressedText;
        public Color MenuBackground;
        public Color MenuBackground2;
        public int MenuBackgroundGradientAngle;
        public Color MenuBorder;
        public Color MenuSide;
        public Color MenuSide2;
        public int MenuSideGradientAngle;
        public Color ItemCheckedBackground;
        public Color ItemCheckedBackground2;
        public int ItemCheckedBackgroundGradientAngle;
        public Color ItemCheckedBorder;
        public Color ItemCheckedText;

        public SideBarColors();
        public void Apply(ColorScheme scheme);
        public void Apply(SideBarPanelItem item);
    }
}

