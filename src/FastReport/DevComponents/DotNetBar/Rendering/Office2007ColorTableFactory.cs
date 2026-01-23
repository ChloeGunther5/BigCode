namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Schedule;
    using System;
    using System.Drawing;

    internal class Office2007ColorTableFactory
    {
        public static ElementStyle GetAdvTreeColumnsHeaderStyle(Color backColor1, Color backColor2, Color borderColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.TreeColumnsHeaderKey,
                BackColor = backColor1,
                BackColor2 = backColor2,
                BackColorGradientAngle = 90,
                TextColor = Color.Black,
                BorderColor = borderColor,
                BorderBottom = eStyleBorderType.Solid,
                BorderBottomWidth = 1
            };

        public static ElementStyle GetAdvTreeColumnStyle(Color textColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.TreeColumnKey,
                TextColor = textColor
            };

        public static ElementStyle GetAdvTreeNodesColumnsHeaderStyle(Color backColor1, Color backColor2, Color borderColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.TreeNodesColumnsHeaderKey,
                BackColor = backColor1,
                BackColor2 = backColor2,
                BackColorGradientAngle = 90,
                TextColor = Color.Black,
                BorderColor = borderColor,
                BorderBottom = eStyleBorderType.Solid,
                BorderBottomWidth = 1,
                BorderLeft = eStyleBorderType.Solid,
                BorderLeftWidth = 1,
                BorderTop = eStyleBorderType.Solid,
                BorderTopWidth = 1
            };

        public static ElementStyle GetAdvTreeStyle(Color borderColor, Color backColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.TreeBorderKey,
                BorderColor = borderColor,
                BorderWidth = 1,
                Border = eStyleBorderType.Solid,
                BackColor = backColor
            };

        public static SuperTabColorTable GetBackstageBlueDefault(ColorFactory factory) => 
            SuperTabStyleColorFactory.GetOffice2010BackstageBlueColorTable(null, factory);

        public static SuperTabItemColorTable GetBackstageItemBlueDefault(ColorFactory factory) => 
            SuperTabStyleColorFactory.GetOffice2010BackstageBlueItemColorTable(null, factory);

        public static SuperTabPanelColorTable GetBackstagePanelBlueDefault(ColorFactory factory) => 
            SuperTabStyleColorFactory.GetOffice2010BackstageBluePanelColorTable(null, factory);

        public static Office2007ButtonItemColorTable GetButtonItemBlackBlue(bool ribbonBar, ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3b5a82), Color.Empty);
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xe0eeff));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc0dcff), factory.GetColor(0xa9ceff));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xa6cdff), factory.GetColor(0xcae1ff));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x7c, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x7495c2), factory.GetColor(0x90afd6));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd6e3f3), factory.GetColor(0x83a5d0));
            ct.MouseOver.Text = factory.GetColor(0);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3b5a82), Color.Empty);
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xe0eeff));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc5dcf8), factory.GetColor(0xa9caf7));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x90b6ea), factory.GetColor(0x7495c2));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xb8, Color.White), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x7495c2), factory.GetColor(0x90afd6));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd6e3f3), factory.GetColor(0x83a5d0));
            ct.Pressed.Text = factory.GetColor(0);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x567db0), factory.GetColor(0x567db0));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x90b6ea), factory.GetColor(0x7495c2));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x5c, Color.White), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6187b7), factory.GetColor(0x4c83c8));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xa2b4cd), Color.Transparent);
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x537eb8), factory.GetColor(0x6985aa));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0x9ac0f5), factory.GetColor(0xb9d7ff));
            ct.Expanded.Text = factory.GetColor(0);
            SetBlackExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlackBlueWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlackBlue = GetButtonItemBlackBlue(false, factory);
            buttonItemBlackBlue.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf8f8f9), factory.GetColor(0xdfe2e4));
            buttonItemBlackBlue.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc7cbd1), factory.GetColor(0xdbdee2));
            buttonItemBlackBlue.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White), Color.Transparent);
            buttonItemBlackBlue.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x898785), Color.Empty);
            buttonItemBlackBlue.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlackBlue.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xced3da), factory.GetColor(0xc1c6cf));
            buttonItemBlackBlue.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb4bbc5), factory.GetColor(0xe5ecec));
            buttonItemBlackBlue.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc5d1de), Color.Empty);
            buttonItemBlackBlue.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.Text = factory.GetColor(0x8d8d8d);
            return buttonItemBlackBlue;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlackMagenta(bool ribbonBar, ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf2dfeb), factory.GetColor(0xe6c6db));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xeaa8d4), factory.GetColor(0xe181c1));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xa37bd1), factory.GetColor(0x8868ae));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd9c2f3), factory.GetColor(0xbba6d3));
            ct.MouseOver.Text = factory.GetColor(0);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd2b0c6), factory.GetColor(0xcbadc1));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd27ab5), factory.GetColor(0xc84c9f));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xb8, Color.White), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xa37bd1), factory.GetColor(0x8868ae));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd9c2f3), factory.GetColor(0xbba6d3));
            ct.Pressed.Text = factory.GetColor(0);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9d7e2), factory.GetColor(0xe2b0d1));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcf90ba), factory.GetColor(0xcf73b0));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x5c, Color.White), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9d7e2), factory.GetColor(0xe2b0d1));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcf90ba), factory.GetColor(0xcf73b0));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xa37bd1), factory.GetColor(0x8868ae));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd9c2f3), factory.GetColor(0xbba6d3));
            ct.Expanded.Text = factory.GetColor(0);
            SetBlackExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlackMagentaWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlackMagenta = GetButtonItemBlackMagenta(false, factory);
            buttonItemBlackMagenta.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf8f8f9), factory.GetColor(0xdfe2e4));
            buttonItemBlackMagenta.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc7cbd1), factory.GetColor(0xdbdee2));
            buttonItemBlackMagenta.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White), Color.Transparent);
            buttonItemBlackMagenta.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x898785), Color.Empty);
            buttonItemBlackMagenta.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlackMagenta.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xced3da), factory.GetColor(0xc1c6cf));
            buttonItemBlackMagenta.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb4bbc5), factory.GetColor(0xe5ecec));
            buttonItemBlackMagenta.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x4b4b4b), Color.Empty);
            buttonItemBlackMagenta.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackMagenta.Disabled.Text = factory.GetColor(0x8d8d8d);
            return buttonItemBlackMagenta;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlackOrange(bool ribbonBar, ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xddcf9b), factory.GetColor(0xc0a877));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffff7), factory.GetColor(0xfff796));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffcd9), factory.GetColor(0xffe78d));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd748), factory.GetColor(0xffe793));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xdbc374), factory.GetColor(0xc8bb8c));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfff0bf), factory.GetColor(0xfff6df));
            ct.MouseOver.Text = factory.GetColor(0);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8b7654), factory.GetColor(0xc4b9a8));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe9a861), factory.GetColor(0xfdad11));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf8b56a), factory.GetColor(0xfca060));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfb8a3c), factory.GetColor(0xfebd62));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xffe0af), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xb07d4b), factory.GetColor(0x907853));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfac094), factory.GetColor(0xffd9ac));
            ct.Pressed.Text = factory.GetColor(0);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9f7559), factory.GetColor(0xffcf2d));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xebd1b4), Color.Transparent);
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfbdbb5), factory.GetColor(0xfec778));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfeb456), factory.GetColor(0xfdeb9f));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfff59f), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8e8165), factory.GetColor(0xc6c0b2));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe5ae55), factory.GetColor(0xffd64a));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfcd3a7), factory.GetColor(0xfaa85b));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf88d29), factory.GetColor(0xfde499));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfff6c9), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xb07d4b), factory.GetColor(0x8b7654));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfac094), factory.GetColor(0xffd8ab));
            ct.Expanded.Text = factory.GetColor(0);
            SetBlackExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlackOrangeWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlackOrange = GetButtonItemBlackOrange(false, factory);
            buttonItemBlackOrange.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf8f8f9), factory.GetColor(0xdfe2e4));
            buttonItemBlackOrange.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc7cbd1), factory.GetColor(0xdbdee2));
            buttonItemBlackOrange.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White), Color.Transparent);
            buttonItemBlackOrange.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x898785), Color.Empty);
            buttonItemBlackOrange.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlackOrange.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xced3da), factory.GetColor(0xc1c6cf));
            buttonItemBlackOrange.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb4bbc5), factory.GetColor(0xe5ecec));
            buttonItemBlackOrange.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc5d1de), Color.Empty);
            buttonItemBlackOrange.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackOrange.Disabled.Text = factory.GetColor(0x8d8d8d);
            return buttonItemBlackOrange;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueBlue(ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0x15428b);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3b5a82), Color.Empty);
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xe0eeff));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc0dcff), factory.GetColor(0xa9ceff));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xa6cdff), factory.GetColor(0xcae1ff));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x7c, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x7495c2), factory.GetColor(0x90afd6));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd6e3f3), factory.GetColor(0x83a5d0));
            ct.MouseOver.Text = factory.GetColor(0x15428b);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3b5a82), Color.Empty);
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xe0eeff));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc5dcf8), factory.GetColor(0xa9caf7));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x90b6ea), factory.GetColor(0x7495c2));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xb8, Color.White), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x7495c2), factory.GetColor(0x90afd6));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd6e3f3), factory.GetColor(0x83a5d0));
            ct.Pressed.Text = factory.GetColor(0x156e);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x567db0), factory.GetColor(0x567db0));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x90b6ea), factory.GetColor(0x7495c2));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x5c, Color.White), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0x156e);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6187b7), factory.GetColor(0x4c83c8));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xa2b4cd), Color.Transparent);
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x537eb8), factory.GetColor(0x6985aa));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0x9ac0f5), factory.GetColor(0xb9d7ff));
            ct.Expanded.Text = factory.GetColor(0x156e);
            SetBlueExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueBlueWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlueBlue = GetButtonItemBlueBlue(factory);
            buttonItemBlueBlue.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe3efff), factory.GetColor(0xc4ddff));
            buttonItemBlueBlue.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xadd1ff), factory.GetColor(0xc0dbff));
            buttonItemBlueBlue.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7793b9), Color.Empty);
            buttonItemBlueBlue.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlueBlue.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe8f1fc), factory.GetColor(0xe9f1fc));
            buttonItemBlueBlue.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd2e1f4), factory.GetColor(0xebf3fd));
            buttonItemBlueBlue.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7793b9), Color.Empty);
            buttonItemBlueBlue.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueBlue.Disabled.Text = factory.GetColor(0x8d8d8d);
            return buttonItemBlueBlue;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueMagenta(ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0x15428b);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf2dfeb), factory.GetColor(0xe6c6db));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xeaa8d4), factory.GetColor(0xe181c1));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xa37bd1), factory.GetColor(0x8868ae));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd9c2f3), factory.GetColor(0xbba6d3));
            ct.MouseOver.Text = factory.GetColor(0);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd2b0c6), factory.GetColor(0xcbadc1));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd27ab5), factory.GetColor(0xc84c9f));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xb8, Color.White), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xa37bd1), factory.GetColor(0x8868ae));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd9c2f3), factory.GetColor(0xbba6d3));
            ct.Pressed.Text = factory.GetColor(0);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9d7e2), factory.GetColor(0xe2b0d1));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcf90ba), factory.GetColor(0xcf73b0));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x5c, Color.White), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0x156e);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6b0060), factory.GetColor(0x56014d));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xe8d6ff));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9d7e2), factory.GetColor(0xe2b0d1));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcf90ba), factory.GetColor(0xcf73b0));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xa37bd1), factory.GetColor(0x8868ae));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd9c2f3), factory.GetColor(0xbba6d3));
            ct.Expanded.Text = factory.GetColor(0);
            SetBlueExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueMagentaWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlueMagenta = GetButtonItemBlueMagenta(factory);
            buttonItemBlueMagenta.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe3efff), factory.GetColor(0xc4ddff));
            buttonItemBlueMagenta.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xadd1ff), factory.GetColor(0xc0dbff));
            buttonItemBlueMagenta.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7793b9), Color.Empty);
            buttonItemBlueMagenta.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlueMagenta.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe8f1fc), factory.GetColor(0xe9f1fc));
            buttonItemBlueMagenta.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd2e1f4), factory.GetColor(0xebf3fd));
            buttonItemBlueMagenta.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7793b9), Color.Empty);
            buttonItemBlueMagenta.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueMagenta.Disabled.Text = factory.GetColor(0x8d8d8d);
            return buttonItemBlueMagenta;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueOrange(ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0x15428b);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xddcf9b), factory.GetColor(0xc0a776));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffff7), factory.GetColor(0xfff2be));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffcd9), factory.GetColor(0xffe78d));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd748), factory.GetColor(0xffe793));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x84, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xdbc374), factory.GetColor(0xdbc373));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfff0bf), factory.GetColor(0xfff4d9));
            ct.MouseOver.Text = factory.GetColor(0x15428b);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x5f7fb6), factory.GetColor(0xc4b9a8));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xb1905d), factory.GetColor(0xfdad11));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf8b869), factory.GetColor(0xfda361));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfb8a3c), factory.GetColor(0xfebb60));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xffdca6), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xb07d4b), factory.GetColor(0x907853));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfac094), factory.GetColor(0xffd9ac));
            ct.Pressed.Text = factory.GetColor(0x156e);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xcbb499), factory.GetColor(0xffe47f));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xebd1b4), Color.Transparent);
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfbdbb5), factory.GetColor(0xfec778));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfeb456), factory.GetColor(0xfdeb9f));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfdeb9f), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0x156e);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8e8165), factory.GetColor(0xc6c0b2));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe5ae55), factory.GetColor(0xffcf2d));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfcd3a7), factory.GetColor(0xfaa85b));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf88e2a), factory.GetColor(0xfbe196));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfdf1b0), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xb07d4b), factory.GetColor(0x907853));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfac094), factory.GetColor(0xffd9ac));
            ct.Expanded.Text = factory.GetColor(0x156e);
            SetBlueExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueOrangeWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlueOrange = GetButtonItemBlueOrange(factory);
            buttonItemBlueOrange.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe3efff), factory.GetColor(0xc4ddff));
            buttonItemBlueOrange.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xadd1ff), factory.GetColor(0xc0dbff));
            buttonItemBlueOrange.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7793b9), Color.Empty);
            buttonItemBlueOrange.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe8f1fc), factory.GetColor(0xe9f1fc));
            buttonItemBlueOrange.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd2e1f4), factory.GetColor(0xebf3fd));
            buttonItemBlueOrange.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7793b9), Color.Empty);
            buttonItemBlueOrange.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.Text = factory.GetColor(0x8d8d8d);
            return buttonItemBlueOrange;
        }

        public static Office2007ButtonItemColorTable GetButtonItemOffice2007WithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable table = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            table.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xcbf0fb), factory.GetColor(0x6fbbe5));
            table.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x66b5df), factory.GetColor(0xa2edf6));
            table.Default.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xb1fcff), Color.Empty);
            table.Default.InnerBorder = new LinearGradientColorTable(Color.White, Color.Empty);
            table.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x799db6), Color.Empty);
            table.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Disabled = new Office2007ButtonItemStateColorTable();
            table.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(Color.WhiteSmoke), factory.GetColor(Color.LightGray));
            table.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(Color.Silver), factory.GetColor(0xebf3fd));
            table.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Disabled.InnerBorder = new LinearGradientColorTable(Color.WhiteSmoke, Color.Empty);
            table.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x799db6), Color.Empty);
            table.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Disabled.Text = factory.GetColor(0x8d8d8d);
            table.MouseOver = new Office2007ButtonItemStateColorTable();
            table.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfcf9e2), factory.GetColor(0xfbedbf));
            table.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfad84a), factory.GetColor(0xfce595));
            table.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(Color.White, Color.Empty);
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbfa779), Color.Empty);
            table.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xbfa779), Color.Empty);
            table.MouseOver.SplitBorderLight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Empty);
            table.Pressed = new Office2007ButtonItemStateColorTable();
            table.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf8ba78), factory.GetColor(0xfcb24e));
            table.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfc9c0f), factory.GetColor(0xfcba37));
            table.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf1a74a), Color.Empty);
            table.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x937d5a), Color.Empty);
            table.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x937d5a), Color.Empty);
            table.Pressed.SplitBorderLight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Empty);
            table.Checked = new Office2007ButtonItemStateColorTable();
            table.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfcf9e2), factory.GetColor(0xfbedbf));
            table.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfad84a), factory.GetColor(0xfce595));
            table.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(Color.White, Color.Empty);
            table.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf1a74a), Color.Empty);
            table.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x937d5a), Color.Empty);
            table.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Expanded = new Office2007ButtonItemStateColorTable();
            table.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfcba37), factory.GetColor(0xfc9c0f));
            table.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfcb24e), factory.GetColor(0xf8ba78));
            table.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            table.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf1a74a), Color.Empty);
            table.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x937d5a), Color.Empty);
            table.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x937d5a), Color.Empty);
            table.Expanded.SplitBorderLight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Empty);
            return table;
        }

        public static ElementStyle GetCrumbBarBackgroundStyle(Color backColor, Color borderColor1, Color borderColor2) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.CrumbBarBackgroundKey,
                BackColor = backColor,
                BorderColor = borderColor1,
                BorderColor2 = borderColor2,
                Border = eStyleBorderType.Solid,
                BorderWidth = 1
            };

        public static ElementStyle GetDataGridViewDateTimeStyle() => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.DataGridViewDateTimeBorderKey,
                BorderWidth = 0,
                Border = eStyleBorderType.None,
                PaddingBottom = 1,
                PaddingTop = 1,
                PaddingLeft = 1,
                PaddingRight = 1
            };

        public static ElementStyle GetDataGridViewIpAddressStyle() => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.DataGridViewIpAddressBorderKey,
                BorderWidth = 0,
                Border = eStyleBorderType.None,
                PaddingBottom = 2,
                PaddingTop = 2,
                PaddingLeft = 2,
                PaddingRight = 2
            };

        public static ElementStyle GetDataGridViewNumericStyle() => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.DataGridViewNumericBorderKey,
                BorderWidth = 0,
                Border = eStyleBorderType.None,
                PaddingBottom = 1,
                PaddingTop = 1,
                PaddingLeft = 2,
                PaddingRight = 2
            };

        public static ElementStyle GetDataGridViewStyle() => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.DataGridViewBorderKey,
                BorderWidth = 0,
                Border = eStyleBorderType.None,
                PaddingBottom = 3,
                PaddingTop = 3,
                PaddingLeft = 3,
                PaddingRight = 3
            };

        public static ElementStyle GetDateTimeInputBackgroundStyle(Color borderColor, Color backColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.DateTimeInputBackgroundKey,
                BorderColor = borderColor,
                BorderWidth = 1,
                Border = eStyleBorderType.Solid,
                BackColor = backColor,
                PaddingLeft = 1,
                PaddingRight = 1,
                PaddingTop = 1,
                PaddingBottom = 1
            };

        public static ElementStyle GetFileMenuContainerStyle(Office2007ColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonFileMenuContainerKey
            };
            Office2007MenuColorTable menu = table.Menu;
            style.PaddingBottom = 3;
            style.PaddingLeft = 3;
            style.PaddingRight = 3;
            style.PaddingTop = 12;
            BackgroundColorBlend[] array = new BackgroundColorBlend[menu.FileBackgroundBlend.Count];
            menu.FileBackgroundBlend.CopyTo(array);
            style.BackColorBlend.Clear();
            style.BackColorBlend.AddRange(array);
            style.BackColorGradientAngle = 90;
            return style;
        }

        public static ElementStyle GetItemPanelStyle(Color borderColor) => 
            GetItemPanelStyle(borderColor, Color.White);

        public static ElementStyle GetItemPanelStyle(Color borderColor, Color backColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.ItemPanelKey,
                BorderColor = borderColor,
                BorderWidth = 1,
                Border = eStyleBorderType.Solid,
                PaddingLeft = 1,
                PaddingRight = 1,
                PaddingTop = 1,
                PaddingBottom = 1,
                BackColor = backColor
            };

        public static ElementStyle GetListBoxAdvStyle(Color borderColor) => 
            GetListBoxAdvStyle(borderColor, Color.White);

        public static ElementStyle GetListBoxAdvStyle(Color borderColor, Color backColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.ListBoxAdvKey,
                BorderColor = borderColor,
                BorderWidth = 1,
                Border = eStyleBorderType.Solid,
                PaddingLeft = 1,
                PaddingRight = 1,
                PaddingTop = 1,
                PaddingBottom = 1,
                BackColor = backColor
            };

        public static ElementStyle GetListViewBorderStyle(Office2007ListViewColorTable lvct) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.ListViewBorderKey,
                Border = eStyleBorderType.Solid,
                BorderWidth = 1,
                CornerType = eCornerType.Square,
                BorderColor = lvct.Border
            };

        public static ElementStyle GetMenuBottomContainer(Office2007ColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonFileMenuBottomContainerKey
            };
            Office2007MenuColorTable menu = table.Menu;
            BackgroundColorBlend[] array = new BackgroundColorBlend[menu.FileBottomContainerBackgroundBlend.Count];
            menu.FileBottomContainerBackgroundBlend.CopyTo(array);
            style.BackColorBlend.Clear();
            style.BackColorBlend.AddRange(array);
            style.BackColorGradientAngle = 90;
            return style;
        }

        public static ElementStyle GetMenuColumnOneContainerStyle(Office2007ColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonFileMenuColumnOneContainerKey
            };
            Office2007MenuColorTable menu = table.Menu;
            style.BackColor = menu.FileColumnOneBackground;
            style.BorderRight = eStyleBorderType.Solid;
            style.BorderRightColor = menu.FileColumnOneBorder;
            style.BorderRightWidth = 1;
            style.PaddingRight = 1;
            return style;
        }

        public static ElementStyle GetMenuColumnTwoContainerStyle(Office2007ColorTable table) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.RibbonFileMenuColumnTwoContainerKey,
                BackColor = table.Menu.FileColumnTwoBackground
            };

        public static ElementStyle GetMetroTileGroupStyle(Color textColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.MetroTileGroupTitleKey,
                TextColor = textColor,
                Font = new Font("Segoe UI Semibold", 27.75f, FontStyle.Bold, GraphicsUnit.Point, 0)
            };

        public static ElementStyle GetMetroTilePanelStyle(Color backColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.MetroTilePanelKey,
                PaddingLeft = 0x10,
                PaddingRight = 0x10,
                PaddingTop = 0x10,
                PaddingBottom = 0x10,
                BackColor = backColor
            };

        public static ElementStyle GetMonthCalendarStyle(Color backColor) => 
            new ElementStyle(ElementStyleClassKeys.MonthCalendarAdvKey) { 
                BackColor = backColor,
                Border = eStyleBorderType.Solid,
                BorderColorSchemePart = eColorSchemePart.PanelBorder,
                BorderWidth = 1
            };

        public static ElementStyle GetProgressStepsStyle(Office2007ColorTable table) => 
            new ElementStyle(ElementStyleClassKeys.ProgressStepsKey) { BackColor = table.Form.BackColor };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlack(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xaeb0b4), factory.GetColor(0x818181)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe9ebee), factory.GetColor(0xebebeb)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xced3da), factory.GetColor(0xc1c6cf)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb4bbc5), factory.GetColor(0xe5ecec)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xb6b8b8), factory.GetColor(0x9c9e9e)),
                TitleText = factory.GetColor(0xffffff)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlackExpanded(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7c7c7c), factory.GetColor(0xbababa)),
                InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xc0c0c0), factory.GetColor(0xadb1b8)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0x9ea3ac), factory.GetColor(0xd5d7d8)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xc2c2c2), Color.Empty),
                TitleText = Color.Empty
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlackMouseOver(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xaeb0b4), factory.GetColor(0x818181)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf5f6f7), factory.GetColor(0xf1f5f6)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xeceef0), factory.GetColor(0xe7e9ec)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xe3e5e9), factory.GetColor(0xf4f6f6)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xaaabab), factory.GetColor(0x6d6e6e)),
                TitleText = factory.GetColor(0xffffff)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlue(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc5d2df), factory.GetColor(0x9ebfdb)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe7eef7), factory.GetColor(0xf1f7fd)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xdee8f5), factory.GetColor(0xd1dff0)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc7d8ed), factory.GetColor(0xd8e8f5)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xc2d8f1), factory.GetColor(0xc0d8ef)),
                TitleText = factory.GetColor(0x3e6aaa)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlueExpanded(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x869bae), factory.GetColor(0xb1c7d9)),
                InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xadc1dc), factory.GetColor(0x88a7d0)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0x7699c8), factory.GetColor(0xb4d5fd)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xc3d9f2), Color.Empty),
                TitleText = Color.Empty
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlueMouseOver(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadc7de), factory.GetColor(0x7eadd3)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xffffff)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xe4effd), factory.GetColor(0xe8f0fc)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xdceafb), factory.GetColor(0xdce8f8)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xc8e0ff), factory.GetColor(0xd6edff)),
                TitleText = factory.GetColor(0x3e6ab9)
            };

        public static ElementStyle GetRibbonClientPanelStyle(ColorFactory f, eOffice2007ColorScheme cs)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonClientPanelKey,
                BackColorGradientAngle = 90
            };
            if (cs == eOffice2007ColorScheme.Blue)
            {
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0xbed4f0), 0f));
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0x567db1), 0.8f));
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0x6591cd), 1f));
            }
            else if (cs == eOffice2007ColorScheme.Silver)
            {
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0xcccfd8), 0f));
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0xabaeb6), 0.8f));
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0x9b9fa6), 1f));
            }
            else if (cs == eOffice2007ColorScheme.Black)
            {
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0x7e7e7e), 0f));
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0x363636), 0.8f));
                style.BackColorBlend.Add(new BackgroundColorBlend(f.GetColor(0xa0a0a), 1f));
            }
            return style;
        }

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlackDefault(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xa0a0a0)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0xcdcdcd)), Color.Transparent),
                Text = factory.GetColor(0xffffff),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray))
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlackGreen(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0x6e9f5d)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0x6bb954)), Color.Transparent),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray)),
                Text = factory.GetColor(0xffffff)
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlackMagenta(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0x90708f)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0xaf7da2)), Color.Transparent),
                Text = factory.GetColor(0xffffff),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray))
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlackOrange(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xa69b41)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xff, factory.GetColor(0xffe300)), Color.Transparent),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray)),
                Text = factory.GetColor(0xffffff)
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlueDefault(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xcdbfd7)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0xd068c9)), Color.Transparent),
                Text = factory.GetColor(0x15428b),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray))
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlueGreen(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xa6e28e)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0x6bb954)), Color.Transparent),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray)),
                Text = factory.GetColor(0x15428b)
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlueMagenta(ColorFactory factory) => 
            GetRibbonTabGroupBlueDefault(factory);

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupBlueOrange(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xecefa9)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0xffe619)), Color.Transparent),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray)),
                Text = factory.GetColor(0x15428b)
            };

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlackDefault(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0xffffff) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xeeeeef), factory.GetColor(0xced2d9));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf3f5f5), factory.GetColor(0xb8f6fc));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe), factory.GetColor(0xbebebe));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xedeeef), factory.GetColor(0xcacfd6));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x5c, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfaebc2), factory.GetColor(0xffffbd));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xe8bb72), factory.GetColor(0xfed15e));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x949392), factory.GetColor(0x8e824f));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xedc227), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x979695), factory.GetColor(0x93854d));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x969695), factory.GetColor(0xb0a986));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlackGreen(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0xffffff) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xc1e2b8), factory.GetColor(0xe3f1dd));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe4f3e0), factory.GetColor(0xb8deb1));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb0c0ac), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xc1e2b8), factory.GetColor(0xe3f1dd));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xa4d496), factory.GetColor(0xb8deb1));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb0c0ac), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x899087), factory.GetColor(0x659258));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x6c9d5c), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x878c86), factory.GetColor(0x659257));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x979997), factory.GetColor(0x9da39b));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlackMagenta(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0xffffff) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xd4c8e2), factory.GetColor(0xebe5f2));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe1d9eb), factory.GetColor(0xcdc2df));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbcb9c1), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xd4c8e2), factory.GetColor(0xebe5f2));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc6b6d9), factory.GetColor(0xcdc2df));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbcb9c1), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x8b8d91), factory.GetColor(0x7f7495));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x89769d), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x8a8b8f), factory.GetColor(0x7f7495));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x99989a), factory.GetColor(0xa09ea2));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlackOrange(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0xffffff) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xfff59f), factory.GetColor(0xfffad5));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffbd6), factory.GetColor(0xfcf395));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xcac7ab), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfff59f), factory.GetColor(0xfffad5));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfff071), factory.GetColor(0xfcf395));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xcac7ab), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x929083), factory.GetColor(0xb6a933));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xc2b531), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x8f8d83), factory.GetColor(0xb1a433));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9c9b96), factory.GetColor(0xbebebe));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueDefault(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x15428b) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xf0f6fe), factory.GetColor(0xdbe6f5));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf8fbff), factory.GetColor(0xbffaff));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x97b9e6), factory.GetColor(0x8db2e3));
            table.Selected.Text = factory.GetColor(0x15428b);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xebf3fe), factory.GetColor(0xe1eaf6));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfaedc6), factory.GetColor(0xffffbd));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xd7bc8a), factory.GetColor(0xfed15e));
            table.SelectedMouseOver.Text = factory.GetColor(0x15428b);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xcddae0), factory.GetColor(0xe4d097));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xc4deff), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xdfedff), factory.GetColor(0xc7dfff));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x98bbe9), factory.GetColor(0x98bbe9));
            table.MouseOver.Text = factory.GetColor(0x15428b);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueGreen(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x15428b) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xe4f3e0), factory.GetColor(0xe4f2df));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd5ead3), factory.GetColor(0xb8deb1));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb9c1b7), factory.GetColor(0xbfc1be));
            table.Selected.Text = factory.GetColor(0x15428b);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xe4f3e0), factory.GetColor(0xe4f2df));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd5ead3), factory.GetColor(0xb8deb1));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb9c1b7), factory.GetColor(0xbfc1be));
            table.SelectedMouseOver.Text = factory.GetColor(0x15428b);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xb3dee3), factory.GetColor(0x8ade9f));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xdeecff), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe2efff), factory.GetColor(0xc7dfff));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1c8d1), factory.GetColor(0xc0c7d0));
            table.MouseOver.Text = factory.GetColor(0x15428b);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueMagenta(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x15428b) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xd4c8e2), factory.GetColor(0xece7f2));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xcdc2df));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbebac1), factory.GetColor(0xc0bfc1));
            table.Selected.Text = factory.GetColor(0x15428b);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xd4c8e2), factory.GetColor(0xece7f2));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xcdc2df));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbebac1), factory.GetColor(0xc0bfc1));
            table.SelectedMouseOver.Text = factory.GetColor(0x15428b);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xc4d5f8), factory.GetColor(0xc2bce8));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xdeecff), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe0eeff), factory.GetColor(0xc7dfff));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1c8d1), factory.GetColor(0xc0c7d0));
            table.MouseOver.Text = factory.GetColor(0x15428b);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueOrange(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x15428b) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xfff59f), factory.GetColor(0xfffad5));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffbd6), factory.GetColor(0xfdf28c));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xcac7ac), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0x15428b);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfff59f), factory.GetColor(0xfffad5));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffbd6), factory.GetColor(0xfdf28c));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xcac7ac), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0x15428b);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xcfe0e1), factory.GetColor(0xe9e799));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xcbe2ff), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe2efff), factory.GetColor(0xc7dfff));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1c8d1), factory.GetColor(0xc0c7d0));
            table.MouseOver.Text = factory.GetColor(0x15428b);
            return table;
        }

        public static ElementStyle GetRichTextBoxStyle(Color borderColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.RichTextBoxBorderKey,
                BorderColor = borderColor,
                BorderWidth = 1,
                Border = eStyleBorderType.Solid
            };

        public static ElementStyle GetSlideOutButtonStyle(Color backColor) => 
            new ElementStyle(ElementStyleClassKeys.SlideOutButtonKey) { BackColor = backColor };

        public static ElementStyle GetStatusBarAltStyle(Office2007BarColorTable t)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.Office2007StatusBarBackground2Key,
                PaddingLeft = 4,
                BorderLeft = eStyleBorderType.Etched,
                BorderLeftWidth = 1,
                BorderLeftColor = Color.FromArgb(0xc4, t.StatusBarTopBorder),
                BorderColorLight = Color.FromArgb(0x80, Color.White)
            };
            if (t.StatusBarAltBackground.Count > 0)
            {
                style.BackColorBlend.CopyFrom(t.StatusBarAltBackground);
                style.BackColorGradientAngle = 90;
            }
            return style;
        }

        public static SuperTabColorTable GetSuperTabBlueDefault(ColorFactory factory) => 
            new SuperTabColorTable { 
                Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xbfdbff)),
                InnerBorder = factory.GetColor(0xbffaff),
                OuterBorder = factory.GetColor(0x8db2e3),
                ControlBoxDefault = { Image = factory.GetColor(0xff, 0) },
                ControlBoxMouseOver = { 
                    Background = factory.GetColor(0xffe7a2),
                    Border = factory.GetColor(0xffbd69),
                    Image = factory.GetColor(0xff, 0)
                },
                ControlBoxPressed = { 
                    Background = factory.GetColor(0xfb8c3c),
                    Border = factory.GetColor(0xffbd69),
                    Image = factory.GetColor(0xff, 0)
                },
                InsertMarker = factory.GetColor(0xff, 0x80)
            };

        public static SuperTabItemColorTable GetSuperTabItemBlueDefault(ColorFactory factory)
        {
            SuperTabItemColorTable table = new SuperTabItemColorTable {
                Default = { Normal = { 
                    Background = new SuperTabLinearGradientColorTable(),
                    Text = factory.GetColor(0x15428b),
                    CloseMarker = factory.GetColor(0x406f9f)
                } }
            };
            Color[] colors = new Color[] { factory.GetColor(0xf0f6fe), factory.GetColor(0xdbe6f5) };
            float[] positions = new float[] { 0f, 0.15f, 0.15f, 1f };
            table.Default.Selected.Background = new SuperTabLinearGradientColorTable(colors, positions);
            table.Default.Selected.InnerBorder = factory.GetColor(0xbffaff);
            table.Default.Selected.OuterBorder = factory.GetColor(0x8db2e3);
            table.Default.Selected.Text = factory.GetColor(0x15428b);
            table.Default.Selected.CloseMarker = factory.GetColor(0x406f9f);
            Color[] colorArray2 = new Color[] { factory.GetColor(0xebf3fe), factory.GetColor(0xe1eaf6) };
            float[] singleArray2 = new float[] { 0f, 0.07f, 0.07f, 1f };
            table.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(colorArray2, singleArray2);
            table.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xffffbd);
            table.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0xd7b77f);
            table.Default.SelectedMouseOver.Text = factory.GetColor(0x15428b);
            table.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x406f9f);
            table.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xbfdbff), factory.GetColor(0xe3d198));
            table.Default.MouseOver.InnerBorder = factory.GetColor(0xeff6ff);
            table.Default.MouseOver.OuterBorder = factory.GetColor(0x99bbe8);
            table.Default.MouseOver.Text = factory.GetColor(0x15428b);
            table.Default.MouseOver.CloseMarker = factory.GetColor(0x406f9f);
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Default;
            return table;
        }

        public static SuperTabPanelColorTable GetSuperTabPanelBlueDefault(ColorFactory factory)
        {
            SuperTabPanelColorTable table = new SuperTabPanelColorTable {
                Default = { 
                    Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xf0f6fe), factory.GetColor(0xdbe6f5)),
                    InnerBorder = factory.GetColor(0xbffaff),
                    OuterBorder = factory.GetColor(0x8db2e3)
                }
            };
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Default;
            return table;
        }

        public static ElementStyle GetTextBoxStyle(Color borderColor) => 
            new ElementStyle { 
                Class = ElementStyleClassKeys.TextBoxBorderKey,
                BorderColor = borderColor,
                BorderWidth = 1,
                Border = eStyleBorderType.Solid,
                PaddingBottom = 2,
                PaddingTop = 2,
                PaddingLeft = 2,
                PaddingRight = 2
            };

        public static ElementStyle GetTwoColumnMenuContainerStyle(Office2007ColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonFileMenuTwoColumnContainerKey
            };
            Office2007MenuColorTable menu = table.Menu;
            style.BorderBottom = eStyleBorderType.Double;
            style.BorderBottomWidth = 1;
            style.BorderColor = menu.FileContainerBorder;
            style.BorderColorLight = menu.FileContainerBorderLight;
            style.BorderLeft = eStyleBorderType.Double;
            style.BorderLeftWidth = 1;
            style.BorderRight = eStyleBorderType.Double;
            style.BorderRightWidth = 1;
            style.BorderTop = eStyleBorderType.Double;
            style.BorderTopWidth = 1;
            style.PaddingBottom = 1;
            style.PaddingLeft = 1;
            style.PaddingRight = 1;
            style.PaddingTop = 1;
            return style;
        }

        public static void InitializeAppBlackScrollBarColorTable(Office2007ColorTable t, ColorFactory factory)
        {
            Office2007ScrollBarStateColorTable mouseOver = t.AppScrollBar.Default;
            mouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x404040));
            mouseOver.Border = new LinearGradientColorTable(factory.GetColor(0x626262));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0xcacaca), factory.GetColor(0x797979), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xf9f9f9), 0f), new BackgroundColorBlend(factory.GetColor(0xeaeaec), 0.4f), new BackgroundColorBlend(factory.GetColor(0xdadbdd), 0.4f), new BackgroundColorBlend(factory.GetColor(0xc1c1c5), 1f) };
            mouseOver.TrackBackground.AddRange(items);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xf9f9f9), factory.GetColor(0xcfcfd2));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x2f2f2f), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x6f6f6f)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.MouseOver;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xdcf0fb), 0f), new BackgroundColorBlend(factory.GetColor(0xc9e9fa), 0.4f), new BackgroundColorBlend(factory.GetColor(0xa9dbf6), 0.4f), new BackgroundColorBlend(factory.GetColor(0xa9dbf6), 0.7f), new BackgroundColorBlend(factory.GetColor(0x94c0d8), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray2);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xfdfeff), factory.GetColor(0xdbdddf));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x3c7fb1), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x838383), factory.GetColor(0x4e4e4e), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = mouseOver.ThumbInnerBorder;
            mouseOver.TrackOuterBorder = mouseOver.ThumbOuterBorder;
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x6f6f6f)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.MouseOverControl;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.ThumbInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.ThumbOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x838383), factory.GetColor(0x4e4e4e), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.TrackInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.TrackOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.TrackSignBackground = t.AppScrollBar.Default.TrackSignBackground;
            mouseOver = t.AppScrollBar.Pressed;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xc4e9f9), 0f), new BackgroundColorBlend(factory.GetColor(0xa5def6), 0.4f), new BackgroundColorBlend(factory.GetColor(0x6fcaf0), 0.4f), new BackgroundColorBlend(factory.GetColor(0x6fcaf0), 0.7f), new BackgroundColorBlend(factory.GetColor(0x62b1d3), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray3);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe3f5fc), factory.GetColor(0x9ec7d9));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x18598a), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x7d848e), factory.GetColor(0x4b4f55), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe3f5fc), factory.GetColor(0x9ec7d9));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x18598a), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x818181)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.Disabled;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable();
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable();
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0xbfcff7), factory.GetColor(0x727c94));
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackInnerBorder = new LinearGradientColorTable();
            mouseOver.TrackOuterBorder = new LinearGradientColorTable();
            mouseOver.TrackSignBackground = new LinearGradientColorTable();
        }

        public static void InitializeAppBlueScrollBarColorTable(Office2007ColorTable t, ColorFactory factory)
        {
            Office2007ScrollBarStateColorTable mouseOver = t.AppScrollBar.Default;
            mouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x95b0d2), factory.GetColor(0x7c9bc1), 0);
            mouseOver.Border = new LinearGradientColorTable(factory.GetColor(0xb2d0f6));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xe3e5e7), 0f), new BackgroundColorBlend(factory.GetColor(0xe3e9f0), 0.4f), new BackgroundColorBlend(factory.GetColor(0xc8d4e1), 0.4f), new BackgroundColorBlend(factory.GetColor(0xb6c4d8), 0.8f), new BackgroundColorBlend(factory.GetColor(0xb6c4d8), 0.8f), new BackgroundColorBlend(factory.GetColor(0xe1e7ef), 1f) };
            mouseOver.TrackBackground.AddRange(items);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe3e5e7), factory.GetColor(0xe1e7ef));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x596991), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x8b8e90)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.MouseOver;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xbfd1ea), 0f), new BackgroundColorBlend(factory.GetColor(0xcadffa), 0.4f), new BackgroundColorBlend(factory.GetColor(0xaacbf6), 0.4f), new BackgroundColorBlend(factory.GetColor(0xaacbf6), 0.7f), new BackgroundColorBlend(factory.GetColor(0xd3e4fa), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray2);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe9e9eb), factory.GetColor(0xfcfdff));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x3c6eb0), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = mouseOver.ThumbInnerBorder;
            mouseOver.TrackOuterBorder = mouseOver.ThumbOuterBorder;
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x7d8692)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.MouseOverControl;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.ThumbInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.ThumbOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x55658d), factory.GetColor(0x333c54));
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.TrackInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.TrackOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.TrackSignBackground = t.AppScrollBar.Default.TrackSignBackground;
            mouseOver = t.AppScrollBar.Pressed;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x9dbde7), 0f), new BackgroundColorBlend(factory.GetColor(0xabccf6), 0.4f), new BackgroundColorBlend(factory.GetColor(0x6ea6f0), 0.4f), new BackgroundColorBlend(factory.GetColor(0x6ea6f0), 0.7f), new BackgroundColorBlend(factory.GetColor(0xb5d1f7), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray3);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xc2d3e7), factory.GetColor(0xddebfb));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x17498a), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xc2d3e7), factory.GetColor(0xddebfb));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x17498a), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x818181)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.Disabled;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable();
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable();
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0xbfcff7), factory.GetColor(0x727c94));
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackInnerBorder = new LinearGradientColorTable();
            mouseOver.TrackOuterBorder = new LinearGradientColorTable();
            mouseOver.TrackSignBackground = new LinearGradientColorTable();
        }

        public static void InitializeAppSilverScrollBarColorTable(Office2007ColorTable t, ColorFactory factory)
        {
            Office2007ScrollBarStateColorTable mouseOver = t.AppScrollBar.Default;
            mouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xb4b7bf));
            mouseOver.Border = new LinearGradientColorTable(factory.GetColor(0x9d9fa6));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x7d848e), factory.GetColor(0x4b4f55), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xf5f5f6), 0f), new BackgroundColorBlend(factory.GetColor(0xeaeaec), 0.4f), new BackgroundColorBlend(factory.GetColor(0xdadbdd), 0.4f), new BackgroundColorBlend(factory.GetColor(0xc1c1c5), 1f) };
            mouseOver.TrackBackground.AddRange(items);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xf9f9f9), factory.GetColor(0xcfcfd2));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x6e6f73), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x6f6f6f)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.MouseOver;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xdcf0fb), 0f), new BackgroundColorBlend(factory.GetColor(0xc9e9fa), 0.4f), new BackgroundColorBlend(factory.GetColor(0xa9dbf6), 0.4f), new BackgroundColorBlend(factory.GetColor(0xa9dbf6), 0.7f), new BackgroundColorBlend(factory.GetColor(0x94c0d8), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray2);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xfdfeff), factory.GetColor(0xdbdddf));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x3c7fb1), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x7d848e), factory.GetColor(0x4b4f55), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = mouseOver.ThumbInnerBorder;
            mouseOver.TrackOuterBorder = mouseOver.ThumbOuterBorder;
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x6f6f6f)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.MouseOverControl;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.ThumbInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.ThumbOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x7d848e), factory.GetColor(0x4b4f55), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.TrackInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.TrackOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.TrackSignBackground = t.AppScrollBar.Default.TrackSignBackground;
            mouseOver = t.AppScrollBar.Pressed;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xc4e9f9), 0f), new BackgroundColorBlend(factory.GetColor(0xa5def6), 0.4f), new BackgroundColorBlend(factory.GetColor(0x6fcaf0), 0.4f), new BackgroundColorBlend(factory.GetColor(0x6fcaf0), 0.7f), new BackgroundColorBlend(factory.GetColor(0x62b1d3), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray3);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe3f5fc), factory.GetColor(0x9ec7d9));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x18598a), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x7d848e), factory.GetColor(0x4b4f55), 90);
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe3f5fc), factory.GetColor(0x9ec7d9));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x18598a), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x818181)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.AppScrollBar.Disabled;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable();
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable();
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0xbfcff7), factory.GetColor(0x727c94));
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackInnerBorder = new LinearGradientColorTable();
            mouseOver.TrackOuterBorder = new LinearGradientColorTable();
            mouseOver.TrackSignBackground = new LinearGradientColorTable();
        }

        public static void InitializeBlackLegacyColors(ColorScheme c, ColorFactory factory)
        {
            c.BarBackground = factory.GetColor(0xcdd0d5);
            c.BarBackground2 = factory.GetColor(0x8b929b);
            c.BarStripeColor = factory.GetColor(0x373c43);
            c.BarCaptionBackground = factory.GetColor(0x76808e);
            c.BarCaptionBackground2 = factory.GetColor(0x4c535c);
            c.BarCaptionInactiveBackground = factory.GetColor(0xf0f1f2);
            c.BarCaptionInactiveBackground2 = factory.GetColor(0xbdc2c9);
            c.BarCaptionInactiveText = factory.GetColor(0x373c43);
            c.BarCaptionText = factory.GetColor(0xffffff);
            c.BarFloatingBorder = factory.GetColor(0x373c43);
            c.BarPopupBackground = factory.GetColor(0xf6f6f6);
            c.BarPopupBorder = factory.GetColor(0x9199a4);
            c.ItemBackground = Color.Empty;
            c.ItemBackground2 = Color.Empty;
            c.ItemCheckedBackground = factory.GetColor(0xffd36a);
            c.ItemCheckedBackground2 = factory.GetColor(0xfbc84f);
            c.ItemCheckedBorder = factory.GetColor(0xbb5503);
            c.ItemCheckedText = factory.GetColor(0);
            c.ItemDisabledBackground = Color.Empty;
            c.ItemDisabledText = factory.GetColor(0x8d8d8d);
            c.ItemExpandedShadow = Color.Empty;
            c.ItemExpandedBackground = factory.GetColor(0x9199a4);
            c.ItemExpandedBackground2 = factory.GetColor(0x656e7a);
            c.ItemExpandedText = factory.GetColor(0);
            c.ItemHotBackground = factory.GetColor(0xfff5cc);
            c.ItemHotBackground2 = factory.GetColor(0xffdb75);
            c.ItemHotBorder = factory.GetColor(0xffbd69);
            c.ItemHotText = factory.GetColor(0);
            c.ItemPressedBackground = factory.GetColor(0xfc973d);
            c.ItemPressedBackground2 = factory.GetColor(0xffb85e);
            c.ItemPressedBorder = factory.GetColor(0xfb8c3c);
            c.ItemPressedText = factory.GetColor(0);
            c.ItemSeparator = Color.FromArgb(0xe1, factory.GetColor(0x9199a4));
            c.ItemSeparatorShade = Color.FromArgb(180, factory.GetColor(0xffffff));
            c.ItemText = factory.GetColor(0);
            c.MenuBackground = factory.GetColor(0xf6f6f6);
            c.MenuBackground2 = Color.Empty;
            c.MenuBarBackground = factory.GetColor(0x535353);
            c.MenuBorder = factory.GetColor(0x9199a4);
            c.ItemExpandedBorder = c.MenuBorder;
            c.MenuSide = factory.GetColor(0xefefef);
            c.MenuSide2 = Color.Empty;
            c.MenuUnusedBackground = c.MenuBackground;
            c.MenuUnusedSide = factory.GetColor(0xe9e9e9);
            c.MenuUnusedSide2 = Color.Empty;
            c.ItemDesignTimeBorder = Color.Black;
            c.BarDockedBorder = factory.GetColor(0x4c535c);
            c.DockSiteBackColor = factory.GetColor(0x535353);
            c.DockSiteBackColor2 = Color.Empty;
            c.CustomizeBackground = factory.GetColor(0xb2b7bf);
            c.CustomizeBackground2 = factory.GetColor(0x515862);
            c.CustomizeText = factory.GetColor(0);
            c.PanelBackground = factory.GetColor(0xf0f1f2);
            c.PanelBackground2 = factory.GetColor(0xbdc2c9);
            c.PanelText = Color.Black;
            c.PanelBorder = factory.GetColor(0xa7adb6);
            c.ExplorerBarBackground = factory.GetColor(0xf0f1f2);
            c.ExplorerBarBackground2 = factory.GetColor(0xbdc2c9);
            c.MdiSystemItemForeground = Color.LightGray;
            c.SplitterBackground = c.PanelBackground;
            c.SplitterBackground2 = c.PanelBackground2;
            c.SplitterText = c.PanelText;
            c.SplitterBorder = c.PanelBorder;
        }

        public static void InitializeScrollBarColorTable(Office2007ColorTable t, ColorFactory factory)
        {
            Office2007ScrollBarStateColorTable mouseOver = t.ScrollBar.Default;
            mouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfcfcfc), factory.GetColor(0xf0f0f0), 0);
            mouseOver.Border = new LinearGradientColorTable(factory.GetColor(0xebedef), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xebeef0), 0f), new BackgroundColorBlend(factory.GetColor(0xe6e9f0), 0.5f), new BackgroundColorBlend(factory.GetColor(0xd1dae4), 0.5f), new BackgroundColorBlend(factory.GetColor(0xbecadb), 1f) };
            mouseOver.TrackBackground.AddRange(items);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe8e9e9), factory.GetColor(0xe9ecf2));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x5f6e93), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x606060)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.ScrollBar.MouseOver;
            mouseOver.Background = t.ScrollBar.Default.Background;
            mouseOver.Border = t.ScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xbfd1ea), 0f), new BackgroundColorBlend(factory.GetColor(0xcadffa), 0.4f), new BackgroundColorBlend(factory.GetColor(0xaacbf6), 0.4f), new BackgroundColorBlend(factory.GetColor(0xaacbf6), 0.7f), new BackgroundColorBlend(factory.GetColor(0xd3e4fa), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray2);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xfafcff), factory.GetColor(0xeef4fc));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x8c97a5), factory.GetColor(0x66717f));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x333c54), factory.GetColor(0x55658d));
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xbfd1ea), 0f), new BackgroundColorBlend(factory.GetColor(0xcadffa), 0.5f), new BackgroundColorBlend(factory.GetColor(0xaacbf6), 0.5f), new BackgroundColorBlend(factory.GetColor(0xd3e4fa), 1f) };
            mouseOver.TrackBackground.AddRange(blendArray3);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe9e9eb), factory.GetColor(0xfcfdff));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x3c6eb0), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x606060)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.ScrollBar.MouseOverControl;
            mouseOver.Background = t.ScrollBar.Default.Background;
            mouseOver.Border = t.ScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray4 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xf4f9ff), 0f), new BackgroundColorBlend(factory.GetColor(0xf4f9ff), 0.5f), new BackgroundColorBlend(factory.GetColor(0xcfe1f8), 0.5f), new BackgroundColorBlend(factory.GetColor(0xdfecfc), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray4);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xfbfdff), Color.Empty);
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x8c97a5), factory.GetColor(0x66717f));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63));
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] blendArray5 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xebeef0), 0f), new BackgroundColorBlend(factory.GetColor(0xe6e9f0), 0.5f), new BackgroundColorBlend(factory.GetColor(0xd1dae4), 0.5f), new BackgroundColorBlend(factory.GetColor(0xbecadb), 1f) };
            mouseOver.TrackBackground.AddRange(blendArray5);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xe8e9e9), factory.GetColor(0xe9edf2));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x5f6e93), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x606060)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.ScrollBar.Pressed;
            mouseOver.Background = t.ScrollBar.Default.Background;
            mouseOver.Border = t.ScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray6 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xe6e9ec), 0f), new BackgroundColorBlend(factory.GetColor(0xe2e4e6), 0.6f), new BackgroundColorBlend(factory.GetColor(0xc3cad2), 0.6f), new BackgroundColorBlend(factory.GetColor(0xd7dce1), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray6);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0xf5f7f8), Color.Empty);
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x8c97a5), factory.GetColor(0x65707f));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63));
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] blendArray7 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x9ebee9), 0f), new BackgroundColorBlend(factory.GetColor(0xabccf6), 0.5f), new BackgroundColorBlend(factory.GetColor(0x6ea6f0), 0.5f), new BackgroundColorBlend(factory.GetColor(0xb5d1f7), 1f) };
            mouseOver.TrackBackground.AddRange(blendArray7);
            mouseOver.TrackInnerBorder = new LinearGradientColorTable(factory.GetColor(0xc2d3e7), factory.GetColor(0xddebfb));
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x17498a), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x606060)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.ScrollBar.Disabled;
            mouseOver.Background = t.ScrollBar.Default.Background;
            mouseOver.Border = t.ScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable();
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable();
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0xbfcff7), factory.GetColor(0x727c94));
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackInnerBorder = new LinearGradientColorTable();
            mouseOver.TrackOuterBorder = new LinearGradientColorTable();
            mouseOver.TrackSignBackground = new LinearGradientColorTable();
        }

        public static void InitializeVistaBlackColorTable(Office2007ColorTable table, ColorFactory factory)
        {
            table.RibbonBar.Default = GetRibbonBarBlack(factory);
            table.RibbonBar.MouseOver = GetRibbonBarBlackMouseOver(factory);
            table.RibbonBar.Expanded = GetRibbonBarBlackExpanded(factory);
            table.RibbonTabItemColors.Clear();
            Office2007RibbonTabItemColorTable ribbonTabItemBlackDefault = GetRibbonTabItemBlackDefault(factory);
            ribbonTabItemBlackDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Default);
            table.RibbonTabItemColors.Add(ribbonTabItemBlackDefault);
            ribbonTabItemBlackDefault = GetRibbonTabItemBlackGreen(factory);
            ribbonTabItemBlackDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Green);
            table.RibbonTabItemColors.Add(ribbonTabItemBlackDefault);
            ribbonTabItemBlackDefault = GetRibbonTabItemBlackMagenta(factory);
            ribbonTabItemBlackDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Magenta);
            table.RibbonTabItemColors.Add(ribbonTabItemBlackDefault);
            ribbonTabItemBlackDefault = GetRibbonTabItemBlackOrange(factory);
            ribbonTabItemBlackDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Orange);
            table.RibbonTabItemColors.Add(ribbonTabItemBlackDefault);
            table.RibbonControl = new Office2007RibbonColorTable();
            table.RibbonControl.TabsBackground = new LinearGradientColorTable(factory.GetColor(0x535353), factory.GetColor(0x535353));
            table.RibbonControl.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xced2d9), factory.GetColor(0xbebebe));
            table.RibbonControl.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x535353), factory.GetColor(0x4f4f4f));
            table.RibbonControl.TabDividerBorder = factory.GetColor(0x414141);
            table.RibbonControl.TabDividerBorderLight = factory.GetColor(0x666666);
            table.RibbonControl.PanelTopBackground = new LinearGradientColorTable(factory.GetColor(0xd7dbe0), factory.GetColor(0xc1c6cf));
            table.RibbonControl.PanelBottomBackground = new LinearGradientColorTable(factory.GetColor(0xb4bbc5), factory.GetColor(0xebebeb));
            table.RibbonControl.StartButtonDefault = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonNormalBlack.png");
            table.RibbonControl.StartButtonMouseOver = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonHotBlack.png");
            table.RibbonControl.StartButtonPressed = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonPressedBlack.png");
            table.ItemGroup.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd6dedf), factory.GetColor(0xdbe2e4));
            table.ItemGroup.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd3d8da), factory.GetColor(0xe0e5e7));
            table.ItemGroup.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xdfe6e6), factory.GetColor(0xedf0f1));
            table.ItemGroup.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadb7bb), factory.GetColor(0x8c959a));
            table.ItemGroup.ItemGroupDividerDark = Color.FromArgb(0xc4, factory.GetColor(0xcecece));
            table.ItemGroup.ItemGroupDividerLight = Color.FromArgb(0x80, factory.GetColor(0xffffff));
            table.Bar.ToolbarTopBackground = new LinearGradientColorTable(factory.GetColor(0x333333), factory.GetColor(0x3b3e46));
            table.Bar.ToolbarBottomBackground = new LinearGradientColorTable(factory.GetColor(0x2f3030), factory.GetColor(0x454545));
            table.Bar.ToolbarBottomBorder = factory.GetColor(0x4c4c4c);
            table.Bar.PopupToolbarBackground = new LinearGradientColorTable(factory.GetColor(0xfafafa), Color.Empty);
            table.Bar.PopupToolbarBorder = factory.GetColor(0x2f2f2f);
            table.Bar.StatusBarTopBorder = factory.GetColor(0x333333);
            table.Bar.StatusBarTopBorderLight = Color.Empty;
            table.Bar.StatusBarAltBackground.Clear();
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xc6c5c6), 0f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xb4b4b4), 0.4f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x979898), 0.4f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x484c52), 1f));
            table.ButtonItemColors.Clear();
            table.RibbonButtonItemColors.Clear();
            table.MenuButtonItemColors.Clear();
            Office2007ButtonItemColorTable buttonItemBlackOrange = GetButtonItemBlackOrange(false, factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.ButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackOrangeWithBackground(factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            table.ButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackBlue(false, factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.ButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackBlueWithBackground(factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.ButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackMagenta(false, factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.ButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackMagentaWithBackground(factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.ButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackOrange(true, factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.RibbonButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackOrangeWithBackground(factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            table.RibbonButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackBlue(true, factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.RibbonButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackBlueWithBackground(factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.RibbonButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackMagenta(true, factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.RibbonButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackMagentaWithBackground(factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.RibbonButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemBlackOrange(true, factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            buttonItemBlackOrange.Default.Text = factory.GetColor(0xffffff);
            buttonItemBlackOrange.MouseOver.Text = factory.GetColor(0);
            buttonItemBlackOrange.Checked.Text = factory.GetColor(0);
            buttonItemBlackOrange.Expanded.Text = factory.GetColor(0);
            buttonItemBlackOrange.Pressed.Text = factory.GetColor(0);
            table.MenuButtonItemColors.Add(buttonItemBlackOrange);
            buttonItemBlackOrange = GetButtonItemOffice2007WithBackground(factory);
            buttonItemBlackOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Office2007WithBackground);
            table.ButtonItemColors.Add(buttonItemBlackOrange);
            table.ButtonItemColors.Add(ButtonItemStaticColorTables.CreateBlueOrbColorTable(factory));
            table.RibbonTabGroupColors.Clear();
            Office2007RibbonTabGroupColorTable ribbonTabGroupBlackDefault = GetRibbonTabGroupBlackDefault(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Default);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            ribbonTabGroupBlackDefault = GetRibbonTabGroupBlackMagenta(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Magenta);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            ribbonTabGroupBlackDefault = GetRibbonTabGroupBlackGreen(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Green);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            ribbonTabGroupBlackDefault = GetRibbonTabGroupBlackOrange(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Orange);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            table.Menu.Background = new LinearGradientColorTable(factory.GetColor(0xfafafa), Color.Empty);
            table.Menu.Border = new LinearGradientColorTable(factory.GetColor(0x868686), Color.Empty);
            table.Menu.Side = new LinearGradientColorTable(factory.GetColor(0xe9eeee), Color.Empty);
            table.Menu.SideBorder = new LinearGradientColorTable(factory.GetColor(0xc5c5c5), Color.Empty);
            table.Menu.SideBorderLight = new LinearGradientColorTable(factory.GetColor(0xf5f5f5), Color.Empty);
            table.Menu.SideUnused = new LinearGradientColorTable(factory.GetColor(0xe5e5e5), Color.Empty);
            table.Menu.FileBackgroundBlend.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x515050), 0f), new BackgroundColorBlend(factory.GetColor(0x4e4e4f), 1f) };
            table.Menu.FileBackgroundBlend.AddRange(items);
            table.Menu.FileContainerBorder = factory.GetColor(0x6b6c71);
            table.Menu.FileContainerBorderLight = factory.GetColor(0x6b6c71);
            table.Menu.FileColumnOneBackground = factory.GetColor(0xfafafa);
            table.Menu.FileColumnOneBorder = factory.GetColor(0xc5c5c5);
            table.Menu.FileColumnTwoBackground = factory.GetColor(0xe9eaee);
            table.Menu.FileBottomContainerBackgroundBlend.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x434652), 0f), new BackgroundColorBlend(factory.GetColor(0x3c404a), 0.4f), new BackgroundColorBlend(factory.GetColor(0x2f2f2f), 0.4f), new BackgroundColorBlend(factory.GetColor(0x404040), 1f) };
            table.Menu.FileBottomContainerBackgroundBlend.AddRange(blendArray2);
            table.ComboBox.Default.Background = factory.GetColor(0xe8e8e8);
            int color = 0x898989;
            table.ComboBox.Default.Border = factory.GetColor(color);
            table.ComboBox.Default.ExpandBackground = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderInner = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderOuter = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandText = factory.GetColor(0x7c7c7c);
            table.ComboBox.DefaultStandalone.Background = factory.GetColor(0xffffff);
            table.ComboBox.DefaultStandalone.Border = factory.GetColor(color);
            table.ComboBox.DefaultStandalone.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xecf0f5), factory.GetColor(0xdfe4eb), 90);
            table.ComboBox.DefaultStandalone.ExpandBorderInner = new LinearGradientColorTable();
            table.ComboBox.DefaultStandalone.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xb7b7b7), Color.Empty, 90);
            table.ComboBox.DefaultStandalone.ExpandText = factory.GetColor(0);
            table.ComboBox.MouseOver.Background = factory.GetColor(0xffffff);
            table.ComboBox.MouseOver.Border = factory.GetColor(color);
            table.ComboBox.MouseOver.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xfffce2), factory.GetColor(0xffe7a5), 90);
            table.ComboBox.MouseOver.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xfffcf3), 90);
            table.ComboBox.MouseOver.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xdbce99), Color.Empty, 90);
            table.ComboBox.MouseOver.ExpandText = factory.GetColor(0);
            table.ComboBox.DroppedDown.Background = factory.GetColor(0xffffff);
            table.ComboBox.DroppedDown.Border = factory.GetColor(color);
            table.ComboBox.DroppedDown.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xeae0bf), factory.GetColor(0xffd456), 90);
            table.ComboBox.DroppedDown.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xf1ebd5), factory.GetColor(0xffe694), 90);
            table.ComboBox.DroppedDown.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0x9a8f63), Color.Empty, 90);
            table.ComboBox.DroppedDown.ExpandText = factory.GetColor(0);
            table.DialogLauncher.Default.DialogLauncher = factory.GetColor(0x656870);
            table.DialogLauncher.Default.DialogLauncherShade = factory.GetColor(0xebebeb);
            table.DialogLauncher.MouseOver.DialogLauncher = factory.GetColor(0x656870);
            table.DialogLauncher.MouseOver.DialogLauncherShade = factory.GetColor(0xebebeb);
            table.DialogLauncher.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffcdf), factory.GetColor(0xffefa7));
            table.DialogLauncher.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd975), factory.GetColor(0xffe398));
            table.DialogLauncher.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xfffbf2));
            table.DialogLauncher.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xdbce99), Color.Empty);
            table.DialogLauncher.Pressed.DialogLauncher = factory.GetColor(0x656870);
            table.DialogLauncher.Pressed.DialogLauncherShade = factory.GetColor(0xebebeb);
            table.DialogLauncher.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe8debd), factory.GetColor(0xeac68d));
            table.DialogLauncher.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffa738), factory.GetColor(0xffcc4e));
            table.DialogLauncher.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf0ead4), factory.GetColor(0xffe391));
            table.DialogLauncher.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9a8f63), factory.GetColor(0xb0a472));
            InitializeBlackLegacyColors(table.LegacyColors, factory);
            table.SystemButton.Default = new Office2007SystemButtonStateColorTable();
            table.SystemButton.Default.Foreground = new LinearGradientColorTable(factory.GetColor(0x848c95), factory.GetColor(0x9fa9b7));
            table.SystemButton.Default.LightShade = factory.GetColor(0x9fa9b7);
            table.SystemButton.Default.DarkShade = factory.GetColor(0x818080);
            table.SystemButton.MouseOver = new Office2007SystemButtonStateColorTable();
            table.SystemButton.MouseOver.Foreground = new LinearGradientColorTable(factory.GetColor(0x363535), factory.GetColor(0x4f5763));
            table.SystemButton.MouseOver.LightShade = factory.GetColor(0x9ba1a8);
            table.SystemButton.MouseOver.DarkShade = factory.GetColor(0x454c56);
            table.SystemButton.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xb1b8c1), factory.GetColor(0x8894a1));
            table.SystemButton.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x687585), factory.GetColor(0x9db1c1));
            table.SystemButton.MouseOver.TopHighlight = new LinearGradientColorTable(factory.GetColor(0xcdd3da), Color.Transparent);
            table.SystemButton.MouseOver.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0xb5ddf4), Color.Transparent);
            table.SystemButton.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x57606d), factory.GetColor(0x5c6269));
            table.SystemButton.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xcdd3da), factory.GetColor(0xdadfe3));
            table.SystemButton.Pressed = new Office2007SystemButtonStateColorTable();
            table.SystemButton.Pressed.Foreground = new LinearGradientColorTable(factory.GetColor(0x6d6c6c), factory.GetColor(0x8b96a4));
            table.SystemButton.Pressed.LightShade = factory.GetColor(0x7f8894);
            table.SystemButton.Pressed.DarkShade = factory.GetColor(0x6d6c6c);
            table.SystemButton.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0x373737), factory.GetColor(0x2b2b2b));
            table.SystemButton.Pressed.TopHighlight = new LinearGradientColorTable(factory.GetColor(0x686868), Color.Transparent);
            table.SystemButton.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0), factory.GetColor(0x7090b));
            table.SystemButton.Pressed.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0x516982), Color.Transparent);
            table.SystemButton.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x222429), factory.GetColor(0x191919));
            table.SystemButton.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x464646), factory.GetColor(0x333333));
            Color[] borderColors = new Color[] { factory.GetColor(0x2f2f2f), factory.GetColor(0x4d4d4d), factory.GetColor(0x535353), factory.GetColor(0x535353), factory.GetColor(0x535353) };
            table.Form.Active.BorderColors = borderColors;
            table.Form.Inactive.BorderColors = new Color[] { factory.GetColor(0x929292), factory.GetColor(0x9f9f9f), factory.GetColor(0xababab), factory.GetColor(0x535353), factory.GetColor(0x535353) };
            table.Form.Active.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0x434752), factory.GetColor(0x3a3d45));
            table.Form.Active.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0x2f3030), factory.GetColor(0x3e3e3e));
            table.Form.Active.CaptionBottomBorder = new Color[] { factory.GetColor(0x484848), factory.GetColor(0x4a4a4a) };
            table.Form.Active.CaptionText = factory.GetColor(0xaed1ff);
            table.Form.Active.CaptionTextExtra = factory.GetColor(0xffffff);
            table.Form.Inactive.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0x9a9ca1), factory.GetColor(0x97989c));
            table.Form.Inactive.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0x929292), factory.GetColor(0x9a9a9a));
            table.Form.Inactive.CaptionText = factory.GetColor(0xe1e1e1);
            table.Form.Inactive.CaptionTextExtra = factory.GetColor(0xe1e1e1);
            table.Form.BackColor = factory.GetColor(0x7d7d7d);
            table.Form.TextColor = factory.GetColor(0xffffff);
            table.QuickAccessToolbar.Active.TopBackground = new LinearGradientColorTable(factory.GetColor(0x7b7e84), factory.GetColor(0x797b80));
            table.QuickAccessToolbar.Active.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x6d6e6e), factory.GetColor(0x444444));
            table.QuickAccessToolbar.Active.OutterBorderColor = factory.GetColor(0x474747);
            table.QuickAccessToolbar.Active.MiddleBorderColor = factory.GetColor(0x353535);
            table.QuickAccessToolbar.Active.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Inactive.TopBackground = new LinearGradientColorTable(factory.GetColor(0xa7a7aa), factory.GetColor(0xb3b3b6));
            table.QuickAccessToolbar.Inactive.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xadadad), factory.GetColor(0x959595));
            table.QuickAccessToolbar.Inactive.OutterBorderColor = factory.GetColor(0xa9a9a9);
            table.QuickAccessToolbar.Inactive.MiddleBorderColor = factory.GetColor(0x5d5d5d);
            table.QuickAccessToolbar.Inactive.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.TopBackground = new LinearGradientColorTable();
            table.QuickAccessToolbar.Standalone.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x8d9093), factory.GetColor(0x858789));
            table.QuickAccessToolbar.Standalone.OutterBorderColor = factory.GetColor(0x5d6064);
            table.QuickAccessToolbar.Standalone.MiddleBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.InnerBorderColor = factory.GetColor(0xcbccce);
            table.QuickAccessToolbar.QatCustomizeMenuLabelBackground = factory.GetColor(0xebebeb);
            table.QuickAccessToolbar.QatCustomizeMenuLabelText = factory.GetColor(0x464646);
            table.QuickAccessToolbar.Active.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            table.QuickAccessToolbar.Inactive.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            table.TabControl.Default = new Office2007TabItemStateColorTable();
            table.TabControl.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd8dce2), factory.GetColor(0xb4bdc7));
            table.TabControl.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd4d9df), factory.GetColor(0xebebeb));
            table.TabControl.Default.InnerBorder = factory.GetColor(0xebebeb);
            table.TabControl.Default.OuterBorder = factory.GetColor(0x464646);
            table.TabControl.Default.Text = factory.GetColor(0x303030);
            table.TabControl.MouseOver = new Office2007TabItemStateColorTable();
            table.TabControl.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffdeb), factory.GetColor(0xffeca8));
            table.TabControl.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffda59), factory.GetColor(0xffe68d));
            table.TabControl.MouseOver.InnerBorder = factory.GetColor(0xfffffb);
            table.TabControl.MouseOver.OuterBorder = factory.GetColor(0xb69d73);
            table.TabControl.MouseOver.Text = factory.GetColor(0x363636);
            table.TabControl.Selected = new Office2007TabItemStateColorTable();
            table.TabControl.Selected.TopBackground = new LinearGradientColorTable(factory.GetColor(Color.White), factory.GetColor(0xf7f7f7));
            table.TabControl.Selected.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf7f7f7), factory.GetColor(0xf7f7f7));
            table.TabControl.Selected.InnerBorder = factory.GetColor(Color.White);
            table.TabControl.Selected.OuterBorder = factory.GetColor(0x464646);
            table.TabControl.Selected.Text = factory.GetColor(0x272727);
            table.TabControl.TabBackground = new LinearGradientColorTable(factory.GetColor(0x535353), factory.GetColor(0x535353));
            table.TabControl.TabPanelBackground = new LinearGradientColorTable(factory.GetColor(0xf7f7f7), factory.GetColor(0xc3c3c3));
            table.TabControl.TabPanelBorder = factory.GetColor(0x464646);
            Office2007CheckBoxColorTable checkBoxItem = table.CheckBoxItem;
            checkBoxItem.Default.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.Default.CheckBorder = factory.GetColor(0x848484);
            checkBoxItem.Default.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xa2acb9)), Color.FromArgb(0xa4, factory.GetColor(0xf6f6f6)));
            checkBoxItem.Default.CheckInnerBorder = factory.GetColor(0xa2acb9);
            checkBoxItem.Default.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f687d), Color.Empty);
            checkBoxItem.Default.Text = factory.GetColor(0);
            checkBoxItem.MouseOver.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.MouseOver.CheckBorder = factory.GetColor(0x848484);
            checkBoxItem.MouseOver.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xfad57a)), Color.FromArgb(0x80, factory.GetColor(0xfef8e7)));
            checkBoxItem.MouseOver.CheckInnerBorder = factory.GetColor(0xfad57a);
            checkBoxItem.MouseOver.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f687d), Color.Empty);
            checkBoxItem.MouseOver.Text = factory.GetColor(0);
            checkBoxItem.Pressed.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xe5ecf7), Color.Empty);
            checkBoxItem.Pressed.CheckBorder = factory.GetColor(0x848484);
            checkBoxItem.Pressed.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xf28926)), Color.FromArgb(0xa4, factory.GetColor(0xfff4d5)));
            checkBoxItem.Pressed.CheckInnerBorder = factory.GetColor(0xf28926);
            checkBoxItem.Pressed.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f687d), Color.Empty);
            checkBoxItem.Pressed.Text = factory.GetColor(0);
            checkBoxItem.Disabled.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            checkBoxItem.Disabled.CheckBorder = factory.GetColor(0xaeb1b5);
            checkBoxItem.Disabled.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xe0e2e5)), Color.FromArgb(0xa4, factory.GetColor(0xfbfbfb)));
            checkBoxItem.Disabled.CheckInnerBorder = factory.GetColor(0xe0e2e5);
            checkBoxItem.Disabled.CheckSign = new LinearGradientColorTable(factory.GetColor(0x8d8d8d), Color.Empty);
            checkBoxItem.Disabled.Text = factory.GetColor(0x8d8d8d);
            InitializeScrollBarColorTable(table, factory);
            InitializeAppBlackScrollBarColorTable(table, factory);
            Office2007ProgressBarColorTable progressBarItem = table.ProgressBarItem;
            progressBarItem.BackgroundColors = new GradientColorTable(0x87898b, 0x979897);
            progressBarItem.OuterBorder = factory.GetColor(0xcccccc);
            progressBarItem.InnerBorder = factory.GetColor(0x252525);
            progressBarItem.Chunk = new GradientColorTable(0x679720, 0xc2ff56, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xa4, factory.GetColor(0xeeffd7)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0x8db254)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0x69922b)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray3);
            progressBarItem.ChunkShadow = new GradientColorTable(0x858585, 0x909190, 0);
            progressBarItem = table.ProgressBarItemPaused;
            progressBarItem.BackgroundColors = new GradientColorTable(0x87898b, 0x979897);
            progressBarItem.OuterBorder = factory.GetColor(0xcccccc);
            progressBarItem.InnerBorder = factory.GetColor(0x252525);
            progressBarItem.Chunk = new GradientColorTable(0xaea700, 0xfffdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray4 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xfffba3)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd2ca00)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfef400)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray4);
            progressBarItem.ChunkShadow = new GradientColorTable(0x858585, 0x909190, 0);
            progressBarItem = table.ProgressBarItemError;
            progressBarItem.BackgroundColors = new GradientColorTable(0x87898b, 0x979897);
            progressBarItem.OuterBorder = factory.GetColor(0xcccccc);
            progressBarItem.InnerBorder = factory.GetColor(0x252525);
            progressBarItem.Chunk = new GradientColorTable(0xd20000, 0xffcdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray5 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xff8f8f)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd20000)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfe0000)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray5);
            progressBarItem.ChunkShadow = new GradientColorTable(0x858585, 0x909190, 0);
            Office2007GalleryColorTable gallery = table.Gallery;
            gallery.GroupLabelBackground = factory.GetColor(0xebebeb);
            gallery.GroupLabelText = factory.GetColor(0);
            gallery.GroupLabelBorder = factory.GetColor(0xc5c5c5);
            table.ListViewEx.Border = factory.GetColor(color);
            table.ListViewEx.ColumnBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xd4d7db));
            table.ListViewEx.ColumnSeparator = factory.GetColor(0x9199a4);
            table.ListViewEx.ColumnForeColor = factory.GetColor(0);
            table.ListViewEx.SelectionBackground = new LinearGradientColorTable(factory.GetColor(0xa7cdf0), Color.Empty);
            table.ListViewEx.SelectionBorder = factory.GetColor(0xe3efff);
            table.NavigationPane.ButtonBackground = new GradientColorTable();
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf8f8f9), 0f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdfe2e4), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc7cbd1), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdbdee2), 1f));
            table.SuperTooltip.BackgroundColors = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xe4e4f0));
            table.SuperTooltip.TextColor = factory.GetColor(0x4c4c4c);
            Office2007SliderColorTable slider = table.Slider;
            slider.Default.LabelColor = factory.GetColor(0xffffff);
            slider.Default.SliderLabelColor = factory.GetColor(0);
            slider.Default.PartBackground = new GradientColorTable();
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xefefef), 0.15f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xbec2c3), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x6c7178), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdcdcde), 0.85f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 1f));
            slider.Default.PartBorderColor = factory.GetColor(0x393f46);
            slider.Default.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.Default.PartForeColor = factory.GetColor(0x5b636c);
            slider.Default.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xeaeaea));
            slider.Default.TrackLineColor = factory.GetColor(0x252525);
            slider.Default.TrackLineLightColor = factory.GetColor(0xcccccc);
            slider.MouseOver.LabelColor = factory.GetColor(0xffffff);
            slider.MouseOver.SliderLabelColor = factory.GetColor(0);
            slider.MouseOver.PartBackground = new GradientColorTable();
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfffffe), 0.2f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf4db93), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xeeba27), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfceebf), 0.85f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfaf0d2), 1f));
            slider.MouseOver.PartBorderColor = factory.GetColor(0x2d2d2d);
            slider.MouseOver.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.MouseOver.PartForeColor = factory.GetColor(0x676249);
            slider.MouseOver.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xfff4d4));
            slider.MouseOver.TrackLineColor = factory.GetColor(0x252525);
            slider.MouseOver.TrackLineLightColor = factory.GetColor(0xcccccc);
            slider.Pressed.LabelColor = factory.GetColor(0xffffff);
            slider.Pressed.SliderLabelColor = factory.GetColor(0);
            slider.Pressed.PartBackground = new GradientColorTable();
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe68c3a), 0f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf2a253), 0.2f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf9c18b), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf38317), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf8bd86), 0.85f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf3d2b4), 1f));
            slider.Pressed.PartBorderColor = factory.GetColor(0x2d2d2d);
            slider.Pressed.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.Pressed.PartForeColor = factory.GetColor(0x675343);
            slider.Pressed.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xffdcbb));
            slider.Pressed.TrackLineColor = factory.GetColor(0x252525);
            slider.Pressed.TrackLineLightColor = factory.GetColor(0xcccccc);
            ColorBlendFactory factory2 = new ColorBlendFactory(ColorScheme.GetColor(0xcfcfcf));
            slider.Disabled.LabelColor = factory.GetColor(0x8d8d8d);
            slider.Disabled.SliderLabelColor = factory.GetColor(0x8d8d8d);
            slider.Disabled.PartBackground = new GradientColorTable();
            foreach (BackgroundColorBlend blend in slider.Default.PartBackground.Colors)
            {
                slider.Disabled.PartBackground.Colors.Add(new BackgroundColorBlend(factory2.GetColor(blend.Color), blend.Position));
            }
            slider.Disabled.PartBorderColor = factory2.GetColor(slider.Default.PartBorderColor);
            slider.Disabled.PartBorderLightColor = factory2.GetColor(slider.Default.PartBorderLightColor);
            slider.Disabled.PartForeColor = factory2.GetColor(slider.Default.PartForeColor);
            slider.Disabled.PartForeLightColor = factory2.GetColor(slider.Default.PartForeLightColor);
            slider.Disabled.TrackLineColor = factory2.GetColor(slider.Default.TrackLineColor);
            slider.Disabled.TrackLineLightColor = factory2.GetColor(slider.Default.TrackLineLightColor);
            Office2007ColorTable.InitRangeSlider(table, factory);
            table.DataGridView.ColumnHeaderNormalBorder = factory.GetColor(0xb6b6b6);
            table.DataGridView.ColumnHeaderNormalBackground = new LinearGradientColorTable(factory.GetColor(0xf8f8f8), factory.GetColor(0xdedede), 90);
            table.DataGridView.ColumnHeaderSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xf9d99f), factory.GetColor(0xf1c15f), 90);
            table.DataGridView.ColumnHeaderSelectedBorder = factory.GetColor(0xf29536);
            table.DataGridView.ColumnHeaderSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d), factory.GetColor(0xf2923a), 90);
            table.DataGridView.ColumnHeaderSelectedMouseOverBorder = factory.GetColor(0xf29536);
            table.DataGridView.ColumnHeaderMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xe0e0e0), factory.GetColor(0xc3c3c3), 90);
            table.DataGridView.ColumnHeaderMouseOverBorder = factory.GetColor(0xb6b6b6);
            table.DataGridView.ColumnHeaderPressedBackground = new LinearGradientColorTable(factory.GetColor(0xe0e0e0), factory.GetColor(0xc3c3c3), 90);
            table.DataGridView.ColumnHeaderPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.RowNormalBackground = new LinearGradientColorTable(factory.GetColor(0xededed));
            table.DataGridView.RowNormalBorder = factory.GetColor(0xb6b6b6);
            table.DataGridView.RowSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d));
            table.DataGridView.RowSelectedBorder = factory.GetColor(0xf29536);
            table.DataGridView.RowSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            table.DataGridView.RowSelectedMouseOverBorder = factory.GetColor(0xf29536);
            table.DataGridView.RowMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            table.DataGridView.RowMouseOverBorder = factory.GetColor(0xb6b6b6);
            table.DataGridView.RowPressedBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            table.DataGridView.RowPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.GridColor = factory.GetColor(0xd0d7e5);
            table.DataGridView.SelectorBackground = new LinearGradientColorTable(factory.GetColor(0xc9c9c9));
            table.DataGridView.SelectorBorder = factory.GetColor(0xb6b6b6);
            table.DataGridView.SelectorBorderDark = factory.GetColor(0xcccccc);
            table.DataGridView.SelectorBorderLight = factory.GetColor(0xebebeb);
            table.DataGridView.SelectorSign = new LinearGradientColorTable(factory.GetColor(0x7d7d7d), factory.GetColor(0x676767));
            table.DataGridView.SelectorMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xadadad), factory.GetColor(0x9f9f9f));
            table.DataGridView.SelectorMouseOverBorder = factory.GetColor(0xb6b6b6);
            table.DataGridView.SelectorMouseOverBorderDark = factory.GetColor(0xcccccc);
            table.DataGridView.SelectorMouseOverBorderLight = factory.GetColor(0xebebeb);
            table.DataGridView.SelectorMouseOverSign = new LinearGradientColorTable(factory.GetColor(0x7d7d7d), factory.GetColor(0x676767));
            table.AdvTree = new TreeColorTable();
            ColorTableInitializer.InitOffice2007Black(table.AdvTree, factory);
            table.CrumbBarItemView = new CrumbBarItemViewColorTable();
            CrumbBarItemViewStateColorTable table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Default = table9;
            table9.Foreground = factory.GetColor(0);
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOver = table9;
            table9.Foreground = factory.GetColor(0);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray6 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFFFCD9"), 0f), new BackgroundColorBlend(factory.GetColor("FFFFE78F"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFD74A"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFE794"), 1f) };
            table9.Background.AddRange(blendArray6);
            table9.Border = factory.GetColor("FFDDCF9B");
            table9.BorderLight = factory.GetColor("80FFFFFF");
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOverInactive = table9;
            table9.Foreground = factory.GetColor(0);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray7 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFFFDEC"), 0f), new BackgroundColorBlend(factory.GetColor("FFFFF4CA"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFEBA6"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFF2C5"), 1f) };
            table9.Background.AddRange(blendArray7);
            table9.Border = factory.GetColor("FF8E8F8F");
            table9.BorderLight = factory.GetColor("90FFFFFF");
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Pressed = table9;
            table9.Foreground = factory.GetColor(0);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray8 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFC89861"), 0f), new BackgroundColorBlend(factory.GetColor("FFEDAE68"), 0.1f), new BackgroundColorBlend(factory.GetColor("FFFCA160"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFC8F3D"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFEBD61"), 1f) };
            table9.Background.AddRange(blendArray8);
            table9.Border = factory.GetColor("FF8B7654");
            table9.BorderLight = factory.GetColor("408B7654");
            table.StyleClasses.Clear();
            ElementStyle fileMenuContainerStyle = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonGalleryContainerKey,
                BorderColor = factory.GetColor(0xacacac),
                Border = eStyleBorderType.Solid,
                BorderWidth = 1,
                CornerDiameter = 2,
                CornerType = eCornerType.Rounded,
                BackColor = factory.GetColor(0xdae2e2)
            };
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetFileMenuContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetTwoColumnMenuContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetMenuColumnOneContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetMenuColumnTwoContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetMenuBottomContainer(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetTextBoxStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetRichTextBoxStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetItemPanelStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetListBoxAdvStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetDateTimeInputBackgroundStyle(factory.GetColor(color), SystemColors.Window);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetRibbonClientPanelStyle(factory, eOffice2007ColorScheme.Black);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetListViewBorderStyle(table.ListViewEx);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetStatusBarAltStyle(table.Bar);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetAdvTreeStyle(factory.GetColor(color), Color.Empty);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetAdvTreeColumnsHeaderStyle(factory.GetColor(0xf8f8f8), factory.GetColor(0xdedede), factory.GetColor(0xb6b6b6));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetAdvTreeNodesColumnsHeaderStyle(factory.GetColor(0xf8f8f8), factory.GetColor(0xdedede), factory.GetColor(0xb6b6b6));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetAdvTreeColumnStyle(factory.GetColor(0));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetCrumbBarBackgroundStyle(factory.GetColor(Color.White), factory.GetColor("FF333333"), factory.GetColor("FF252525"));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetDataGridViewStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetDataGridViewDateTimeStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetDataGridViewNumericStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetDataGridViewIpAddressStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetSlideOutButtonStyle(table.CheckBoxItem.Default.CheckBorder);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetMetroTilePanelStyle(factory.GetColor(Color.White));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetMetroTileGroupStyle(factory.GetColor(Color.DarkGray));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetMonthCalendarStyle(SystemColors.Window);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetProgressStepsStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            table.SideBar.Background = new LinearGradientColorTable(factory.GetColor(Color.White));
            table.SideBar.Border = factory.GetColor(0xa7adb6);
            table.SideBar.SideBarPanelItemText = factory.GetColor(Color.Black);
            table.SideBar.SideBarPanelItemDefault = new GradientColorTable();
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf8f8f9), 0f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdfe2e4), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc7cbd1), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdbdee2), 1f));
            table.SideBar.SideBarPanelItemExpanded = new GradientColorTable();
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfbdbb5), 0f));
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfec778), 0.4f));
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfeb456), 0.4f));
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfdeb9f), 1f));
            table.SideBar.SideBarPanelItemMouseOver = new GradientColorTable();
            table.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfffcd9), 0f));
            table.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffe78d), 0.4f));
            table.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffd748), 0.4f));
            table.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffe793), 1f));
            table.SideBar.SideBarPanelItemPressed = new GradientColorTable();
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf8b869), 0f));
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfda361), 0.4f));
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfb8a3c), 0.4f));
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfebb60), 1f));
            table.WarningBox.BackColor = factory.GetColor(Color.FromArgb(0x40, 0x40, 0x40));
            table.WarningBox.WarningBorderColor = factory.GetColor(Color.FromArgb(0x56, 0x56, 0x56));
            table.WarningBox.WarningBackColor1 = factory.GetColor(Color.FromArgb(0xff, 0xff, 0xff));
            table.WarningBox.WarningBackColor2 = factory.GetColor(Color.FromArgb(0xea, 0xea, 0xea));
            ColorDef[] defArray = new ColorDef[] { new ColorDef(factory.GetColor(0x9199a4)), new ColorDef(factory.GetColor(0)) };
            Color[] colors = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] cPositions = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray[2] = new ColorDef(colors, cPositions, 90f);
            defArray[3] = new ColorDef(factory.GetColor(0x9199a4));
            defArray[4] = new ColorDef(factory.GetColor(0xffffff));
            defArray[5] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray[6] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray[7] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray[8] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray[9] = new ColorDef(factory.GetColor(0x4c535c));
            defArray[10] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray5 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xb4bac1) };
            float[] numArray = new float[2];
            numArray[1] = 1f;
            defArray[11] = new ColorDef(colorArray5, numArray, 90f);
            defArray[12] = new ColorDef(factory.GetColor(0));
            defArray[13] = new ColorDef(factory.GetColor(0xb4bac1));
            defArray[14] = new ColorDef(factory.GetColor(0));
            defArray[15] = new ColorDef(factory.GetColor(0xffffff));
            defArray[0x10] = new ColorDef(factory.GetColor(0xf5f5f5));
            defArray[0x11] = new ColorDef(factory.GetColor(0xeb8900));
            defArray[0x12] = new ColorDef(factory.GetColor(0));
            Color[] colorArray6 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray2 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray[0x13] = new ColorDef(colorArray6, singleArray2, 90f);
            Color[] colorArray7 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray3 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray[20] = new ColorDef(colorArray7, singleArray3, 90f);
            defArray[0x15] = new ColorDef(factory.GetColor(0xeb8900));
            table.CalendarView.WeekDayViewColors = defArray;
            ColorDef[] defArray2 = new ColorDef[] { new ColorDef(factory.GetColor(0xf0f1f2)), new ColorDef(factory.GetColor(0x333333)), new ColorDef(factory.GetColor(0x333333)), new ColorDef(factory.GetColor(0x333333)) };
            Color[] colorArray8 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray4 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray2[4] = new ColorDef(colorArray8, singleArray4, 90f);
            defArray2[5] = new ColorDef(factory.GetColor(0xeb8900));
            table.CalendarView.TimeRulerColors = defArray2;
            ColorDef[] defArray3 = new ColorDef[] { new ColorDef(factory.GetColor(0x9199a4)) };
            Color[] colorArray9 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] singleArray5 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[1] = new ColorDef(colorArray9, singleArray5, 90f);
            defArray3[2] = new ColorDef(factory.GetColor(0));
            defArray3[3] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray10 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] singleArray6 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[4] = new ColorDef(colorArray10, singleArray6, 0f);
            defArray3[5] = new ColorDef(factory.GetColor(0));
            defArray3[6] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray11 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] singleArray7 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[7] = new ColorDef(colorArray11, singleArray7);
            defArray3[8] = new ColorDef(factory.GetColor(0));
            defArray3[9] = new ColorDef(factory.GetColor(0xb0b6be));
            defArray3[10] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray3[11] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[12] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray3[13] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray12 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xb4bac1) };
            float[] numArray2 = new float[2];
            numArray2[1] = 1f;
            defArray3[14] = new ColorDef(colorArray12, numArray2, 90f);
            defArray3[15] = new ColorDef(factory.GetColor(0));
            defArray3[0x10] = new ColorDef(factory.GetColor(0xb4bac1));
            defArray3[0x11] = new ColorDef(factory.GetColor(0));
            defArray3[0x12] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[0x13] = new ColorDef(factory.GetColor(0xeb8900));
            defArray3[20] = new ColorDef(factory.GetColor(0));
            Color[] colorArray13 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray8 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray3[0x15] = new ColorDef(colorArray13, singleArray8, 90f);
            defArray3[0x16] = new ColorDef(factory.GetColor(0));
            defArray3[0x17] = new ColorDef(factory.GetColor(0xffffff));
            table.CalendarView.MonthViewColors = defArray3;
            ColorDef[] defArray4 = new ColorDef[] { new ColorDef(factory.GetColor(0x4b71a2)) };
            Color[] colorArray14 = new Color[] { factory.GetColor(0xfdfeff), factory.GetColor(0xc1d3ea) };
            float[] numArray3 = new float[2];
            numArray3[1] = 1f;
            defArray4[1] = new ColorDef(colorArray14, numArray3, 90f);
            defArray4[2] = new ColorDef(factory.GetColor(0x28518e));
            Color[] colorArray15 = new Color[] { factory.GetColor(0xb1c5ec), factory.GetColor(0x759dda) };
            float[] numArray4 = new float[2];
            numArray4[1] = 1f;
            defArray4[3] = new ColorDef(colorArray15, numArray4, 90f);
            defArray4[4] = new ColorDef(factory.GetColor(0x2c6524));
            Color[] colorArray16 = new Color[] { factory.GetColor(0xc2e8bc), factory.GetColor(0x84d17b) };
            float[] numArray5 = new float[2];
            numArray5[1] = 1f;
            defArray4[5] = new ColorDef(colorArray16, numArray5, 90f);
            defArray4[6] = new ColorDef(factory.GetColor(0x8b3e0a));
            Color[] colorArray17 = new Color[] { factory.GetColor(0xf9c7a0), factory.GetColor(0xf49758) };
            float[] numArray6 = new float[2];
            numArray6[1] = 1f;
            defArray4[7] = new ColorDef(colorArray17, numArray6, 90f);
            defArray4[8] = new ColorDef(factory.GetColor(0x3e2771));
            Color[] colorArray18 = new Color[] { factory.GetColor(0xc5b5e6), factory.GetColor(0x957bd2) };
            float[] numArray7 = new float[2];
            numArray7[1] = 1f;
            defArray4[9] = new ColorDef(colorArray18, numArray7, 90f);
            defArray4[10] = new ColorDef(factory.GetColor(0x86171c));
            Color[] colorArray19 = new Color[] { factory.GetColor(0xf1aaac), factory.GetColor(0xe5676e) };
            float[] numArray8 = new float[2];
            numArray8[1] = 1f;
            defArray4[11] = new ColorDef(colorArray19, numArray8, 90f);
            defArray4[12] = new ColorDef(factory.GetColor(0x7c7814));
            Color[] colorArray20 = new Color[] { factory.GetColor(0xfffcaa), factory.GetColor(0xfff958) };
            float[] numArray9 = new float[2];
            numArray9[1] = 1f;
            defArray4[13] = new ColorDef(colorArray20, numArray9, 90f);
            defArray4[14] = new ColorDef(factory.GetColor(-1));
            defArray4[15] = new ColorDef(factory.GetColor(0xffffff));
            defArray4[0x10] = new ColorDef(factory.GetColor(0x800080));
            table.CalendarView.AppointmentColors = defArray4;
            table.SuperTab.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xced2d9));
            table.SuperTab.InnerBorder = factory.GetColor(0xf3f5f5);
            table.SuperTab.OuterBorder = factory.GetColor(0xbebebe);
            table.SuperTab.ControlBoxDefault.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxMouseOver.Background = factory.GetColor(0xffe7a2);
            table.SuperTab.ControlBoxMouseOver.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxPressed.Background = factory.GetColor(0xfb8c3c);
            table.SuperTab.ControlBoxPressed.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            table.SuperTab.InsertMarker = factory.GetColor(0xff, 0x80);
            table.SuperTabItem.Default.Normal.Background = new SuperTabLinearGradientColorTable();
            table.SuperTabItem.Default.Normal.Text = factory.GetColor(0);
            table.SuperTabItem.Default.Normal.CloseMarker = factory.GetColor(0);
            table.SuperTabItem.Default.Disabled.Text = factory.GetColor(0x8d8d8d);
            table.SuperTabItem.Default.Disabled.Background.AdaptiveGradient = false;
            table.SuperTabItem.Default.Disabled.CloseMarker = factory.GetColor(0x8d8d8d);
            Color[] colorArray21 = new Color[] { factory.GetColor(0xeeeeef), factory.GetColor(0xced2d9) };
            float[] positions = new float[2];
            positions[1] = 1f;
            table.SuperTabItem.Default.Selected.Background = new SuperTabLinearGradientColorTable(colorArray21, positions);
            table.SuperTabItem.Default.Selected.InnerBorder = factory.GetColor(0xf3f5f5);
            table.SuperTabItem.Default.Selected.OuterBorder = factory.GetColor(0xbebebe);
            table.SuperTabItem.Default.Selected.Text = factory.GetColor(0);
            table.SuperTabItem.Default.Selected.CloseMarker = factory.GetColor(0);
            Color[] colorArray22 = new Color[] { factory.GetColor(0xedeeef), factory.GetColor(0xcacfd6) };
            float[] numArray11 = new float[2];
            numArray11[1] = 1f;
            table.SuperTabItem.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(colorArray22, numArray11);
            table.SuperTabItem.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xfaebc2);
            table.SuperTabItem.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0xe8bb72);
            table.SuperTabItem.Default.SelectedMouseOver.Text = factory.GetColor(0);
            table.SuperTabItem.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0);
            Color[] colorArray23 = new Color[] { factory.GetColor(0xdbd4c3), factory.GetColor(0xe9ce8d) };
            numArray = new float[2];
            numArray[1] = 1f;
            table.SuperTabItem.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colorArray23, numArray);
            table.SuperTabItem.Default.MouseOver.InnerBorder = factory.GetColor(0xe8eaee);
            table.SuperTabItem.Default.MouseOver.OuterBorder = factory.GetColor(0xbdbec1);
            table.SuperTabItem.Default.MouseOver.Text = factory.GetColor(0);
            table.SuperTabItem.Default.MouseOver.CloseMarker = factory.GetColor(0);
            table.SuperTabItem.Left = table.SuperTabItem.Default;
            table.SuperTabItem.Bottom = table.SuperTabItem.Default;
            table.SuperTabItem.Right = table.SuperTabItem.Default;
            table.SuperTabPanel.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xced2d9));
            table.SuperTabPanel.Default.InnerBorder = factory.GetColor(0xf3f5f5);
            table.SuperTabPanel.Default.OuterBorder = factory.GetColor(0xbebebe);
            table.SuperTabPanel.Left = table.SuperTabPanel.Default;
            table.SuperTabPanel.Bottom = table.SuperTabPanel.Default;
            table.SuperTabPanel.Right = table.SuperTabPanel.Default;
            SuperTabStyleColorFactory.GetOffice2010BackstageBlackColorTable(table.Backstage, factory);
            SuperTabStyleColorFactory.GetOffice2010BackstageBlackItemColorTable(table.BackstageItem, factory);
            SuperTabStyleColorFactory.GetOffice2010BackstageBlackPanelColorTable(table.BackstagePanel, factory);
            SwitchButtonColorTable table10 = new SwitchButtonColorTable {
                BorderColor = factory.GetColor(color),
                OffBackColor = factory.GetColor(0xc9ced6),
                OffTextColor = factory.GetColor(0),
                OnBackColor = factory.GetColor(0x92d050),
                OnTextColor = factory.GetColor(0),
                SwitchBackColor = factory.GetColor(0xb4b6b6),
                SwitchBorderColor = factory.GetColor(0x898a8b),
                TextColor = factory.GetColor(0)
            };
            table.SwitchButton = new SwitchButtonColors();
            table.SwitchButton.Default = table10;
            table.SwitchButton.Disabled.BorderColor = table.CheckBoxItem.Disabled.CheckBorder;
            table.SwitchButton.Disabled.SwitchBorderColor = table.SwitchButton.Disabled.BorderColor;
            table.SwitchButton.Disabled.OffTextColor = table.CheckBoxItem.Disabled.Text;
            table.SwitchButton.Disabled.OnTextColor = table.SwitchButton.Disabled.OffTextColor;
            table.SwitchButton.Disabled.TextColor = table.SwitchButton.Disabled.OffTextColor;
            table.SwitchButton.Disabled.SwitchBackColor = table.CheckBoxItem.Disabled.CheckInnerBackground.Start;
            table.SwitchButton.Disabled.OffBackColor = table.CheckBoxItem.Disabled.CheckInnerBackground.Start;
            table.SwitchButton.Disabled.OnBackColor = table.SwitchButton.Disabled.OffBackColor;
            table.StepIndicator.BackgroundColor = factory.GetColor(ColorFunctions.GetShade(table.Form.BackColor, 10));
            table.StepIndicator.IndicatorColor = factory.GetColor(0xa4cc28);
            table.RadialMenu = new RadialMenuColorTable();
            table.RadialMenu.CircularBackColor = factory.GetColor(0xd44f2e);
            table.RadialMenu.CircularBorderColor = factory.GetColor(0xffffff);
            table.RadialMenu.CircularForeColor = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuBackground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuBorder = factory.GetColor(0x3b3e46);
            table.RadialMenu.RadialMenuButtonBackground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuButtonBorder = factory.GetColor(0x3b3e46);
            table.RadialMenu.RadialMenuExpandForeground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuInactiveBorder = Color.FromArgb(0x80, table.RadialMenu.RadialMenuBorder);
            table.RadialMenu.RadialMenuItemForeground = factory.GetColor(0x3b3e46);
            table.RadialMenu.RadialMenuItemMouseOverBackground = Color.FromArgb(0x48, table.RadialMenu.RadialMenuItemForeground);
            table.RadialMenu.RadialMenuItemMouseOverForeground = factory.GetColor(0x3b3e46);
            table.RadialMenu.RadialMenuMouseOverBorder = Color.FromArgb(200, table.RadialMenu.RadialMenuBorder);
            borderColors = new Color[] { factory.GetColor(0xf8f8f9), factory.GetColor(0xdfe2e4), factory.GetColor(0xc7cbd1), factory.GetColor(0xdbdee2) };
            Color[] backColors = borderColors;
            float[] backColorsPositions = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0x898785) };
            table.StepItem.Default = new OfficeStepItemStateColorTable(backColors, 90, backColorsPositions, factory.GetColor(0), borderColors);
            borderColors = new Color[] { factory.GetColor(0xd8f577), factory.GetColor(0x75c300), factory.GetColor(0x75c300), factory.GetColor(0xa9e923) };
            float[] singleArray10 = new float[] { 0f, 0.6f, 0.6f, 1f };
            table.StepItem.Progress = new OfficeStepItemStateColorTable(borderColors, 90, singleArray10, Color.Empty, new Color[0]);
            borderColors = new Color[] { factory.GetColor(0xfffcd9), factory.GetColor(0xffe78d), factory.GetColor(0xffd748), factory.GetColor(0xffe793) };
            Color[] colorArray24 = borderColors;
            float[] singleArray11 = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0xddcf9b) };
            table.StepItem.MouseOver = new OfficeStepItemStateColorTable(colorArray24, 90, singleArray11, factory.GetColor(0), borderColors);
            borderColors = new Color[] { factory.GetColor(0xf8b56a), factory.GetColor(0xfca060), factory.GetColor(0xfb8a3c), factory.GetColor(0xfebd62) };
            Color[] colorArray25 = borderColors;
            float[] singleArray12 = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0x8b7654) };
            table.StepItem.Pressed = new OfficeStepItemStateColorTable(colorArray25, 90, singleArray12, factory.GetColor(0), borderColors);
        }

        public static void SetBlackExpandColors(Office2007ButtonItemColorTable ct, ColorFactory factory)
        {
            Color color = factory.GetColor(0x464646);
            Color color2 = factory.GetColor(0xdbdbdc);
            ct.Default.ExpandBackground = color;
            ct.Default.ExpandLight = color2;
            ct.Checked.ExpandBackground = color;
            ct.Checked.ExpandLight = color2;
            ct.Expanded.ExpandBackground = color;
            ct.Expanded.ExpandLight = color2;
            ct.MouseOver.ExpandBackground = color;
            ct.MouseOver.ExpandLight = color2;
            ct.Pressed.ExpandBackground = color;
            ct.Pressed.ExpandLight = color2;
        }

        public static void SetBlueExpandColors(Office2007ButtonItemColorTable ct, ColorFactory factory)
        {
            Color color = factory.GetColor(0x567db1);
            Color color2 = factory.GetColor(0xeaf2f9);
            ct.Default.ExpandBackground = color;
            ct.Default.ExpandLight = color2;
            ct.Checked.ExpandBackground = color;
            ct.Checked.ExpandLight = color2;
            ct.Expanded.ExpandBackground = color;
            ct.Expanded.ExpandLight = color2;
            ct.MouseOver.ExpandBackground = color;
            ct.MouseOver.ExpandLight = color2;
            ct.Pressed.ExpandBackground = color;
            ct.Pressed.ExpandLight = color2;
        }
    }
}

