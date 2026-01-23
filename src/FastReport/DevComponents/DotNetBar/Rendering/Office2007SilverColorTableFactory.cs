namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Schedule;
    using System;
    using System.Drawing;

    internal class Office2007SilverColorTableFactory
    {
        public static Office2007ButtonItemColorTable GetButtonItemBlue(bool ribbonBar, ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0x333333);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3b5a82), Color.Empty);
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xe0eeff));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc0dcff), factory.GetColor(0xa9ceff));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xa6cdff), factory.GetColor(0xcae1ff));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x7c, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x7495c2), factory.GetColor(0x90afd6));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd6e3f3), factory.GetColor(0x83a5d0));
            ct.MouseOver.Text = factory.GetColor(0x333333);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3b5a82), Color.Empty);
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xe0eeff));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc5dcf8), factory.GetColor(0xa9caf7));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x90b6ea), factory.GetColor(0x7495c2));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xb8, Color.White), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x7495c2), factory.GetColor(0x90afd6));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd6e3f3), factory.GetColor(0x83a5d0));
            ct.Pressed.Text = factory.GetColor(0x333333);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x567db0), factory.GetColor(0x567db0));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x90b6ea), factory.GetColor(0x7495c2));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x5c, Color.White), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0x333333);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x6187b7), factory.GetColor(0x4c83c8));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xa2b4cd), Color.Transparent);
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0x537eb8), factory.GetColor(0x6985aa));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0x9ac0f5), factory.GetColor(0xb9d7ff));
            ct.Expanded.Text = factory.GetColor(0x333333);
            SetExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlue = GetButtonItemBlue(false, factory);
            buttonItemBlue.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xebeefa), factory.GetColor(0xd6dae4));
            buttonItemBlue.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc5c7d1), factory.GetColor(0xd4d8e2));
            buttonItemBlue.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            buttonItemBlue.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8d949d), Color.Empty);
            buttonItemBlue.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlue.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe3e8ee), factory.GetColor(0xcbd2db));
            buttonItemBlue.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcbd2db), factory.GetColor(0xcbd2db));
            buttonItemBlue.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb3b3b3), Color.Empty);
            buttonItemBlue.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlue.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            return buttonItemBlue;
        }

        public static Office2007ButtonItemColorTable GetButtonItemMagenta(bool ribbonBar, ColorFactory factory)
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
            Office2007ColorTableFactory.SetBlackExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemMagentaWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemMagenta = GetButtonItemMagenta(false, factory);
            buttonItemMagenta.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xebeefa), factory.GetColor(0xd6dae4));
            buttonItemMagenta.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc5c7d1), factory.GetColor(0xd4d8e2));
            buttonItemMagenta.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            buttonItemMagenta.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8d949d), Color.Empty);
            buttonItemMagenta.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemMagenta.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe3e8ee), factory.GetColor(0xcbd2db));
            buttonItemMagenta.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcbd2db), factory.GetColor(0xcbd2db));
            buttonItemMagenta.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb3b3b3), Color.Empty);
            buttonItemMagenta.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemMagenta.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            return buttonItemMagenta;
        }

        public static Office2007ButtonItemColorTable GetButtonItemOrange(bool ribbonBar, ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0x333333);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xddcf9b), factory.GetColor(0xc0a776));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffff7), factory.GetColor(0xfff796));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffbd7), factory.GetColor(0xffe78d));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xc0, Color.White), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd748), factory.GetColor(0xffe793));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, Color.White), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xdbc374), factory.GetColor(0xc8bb8c));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfff0bf), factory.GetColor(0xfff6df));
            ct.MouseOver.Text = factory.GetColor(0x333333);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8b7654), factory.GetColor(0xc4b9a8));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe9a861), factory.GetColor(0xfdad11));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf8b56a), factory.GetColor(0xfca060));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfb8a3c), factory.GetColor(0xfebd62));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xffe0af), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xb07d4b), factory.GetColor(0x907853));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfac094), factory.GetColor(0xffd9ac));
            ct.Pressed.Text = factory.GetColor(0x333333);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9f7559), factory.GetColor(0xffcf2d));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xebd1b4), Color.Transparent);
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfbdbb5), factory.GetColor(0xfec778));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfeb456), factory.GetColor(0xfdeb9f));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfff59f), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0x333333);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8e8165), factory.GetColor(0xc6c0b2));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe5ae55), factory.GetColor(0xffd64a));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfcd3a7), factory.GetColor(0xfaa85b));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf88d29), factory.GetColor(0xfde499));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfff6c9), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xb07d4b), factory.GetColor(0x8b7654));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfac094), factory.GetColor(0xffd8ab));
            ct.Expanded.Text = factory.GetColor(0x333333);
            SetExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemOrangeWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemOrange = GetButtonItemOrange(false, factory);
            buttonItemOrange.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xebeefa), factory.GetColor(0xd6dae4));
            buttonItemOrange.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc5c7d1), factory.GetColor(0xd4d8e2));
            buttonItemOrange.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            buttonItemOrange.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8d949d), Color.Empty);
            buttonItemOrange.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemOrange.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe3e8ee), factory.GetColor(0xcbd2db));
            buttonItemOrange.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcbd2db), factory.GetColor(0xcbd2db));
            buttonItemOrange.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb3b3b3), Color.Empty);
            buttonItemOrange.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemOrange.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            return buttonItemOrange;
        }

        public static Office2007RibbonBarStateColorTable GetRibbonBar(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbdbfc1), factory.GetColor(0x858585)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf6f7f9), factory.GetColor(0xfafafa)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xeef1f6), factory.GetColor(0xe1e6ee)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd5dbe7), factory.GetColor(0xeef4f4)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xdfe3ef), factory.GetColor(0xc3c7d1)),
                TitleText = factory.GetColor(0x333333)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarExpanded(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7d7d7d), factory.GetColor(0x949494)),
                InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x80, factory.GetColor(0x989899)), Color.Transparent),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xe5e5e6), factory.GetColor(0xbfc3cc)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3b9c3), factory.GetColor(0xdee4e4)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xdee4e4), Color.Empty),
                TitleText = Color.Empty
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarMouseOver(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbdbfc1), factory.GetColor(0x858585)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfafbfc), factory.GetColor(0xfafafa)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xf7f8fa), factory.GetColor(0xf3f4f7)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xeef0f5), factory.GetColor(0xf7f9f9)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xdee2ee), factory.GetColor(0xb3b9c7)),
                TitleText = factory.GetColor(0x333333)
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupDefault(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xf3eb96)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0xfee51d)), Color.Transparent),
                Text = factory.GetColor(0x333333),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray))
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupGreen(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xb5dab0)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0x6cb954)), Color.Transparent),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray)),
                Text = factory.GetColor(0x333333)
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupMagenta(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xdfadb1)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0xf26259)), Color.Transparent),
                Text = factory.GetColor(0x333333),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray))
            };

        public static Office2007RibbonTabGroupColorTable GetRibbonTabGroupOrange(ColorFactory factory) => 
            new Office2007RibbonTabGroupColorTable { 
                Background = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0xefdda0)),
                BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, factory.GetColor(0xf3b51b)), Color.Transparent),
                Border = new LinearGradientColorTable(Color.FromArgb(0x10, Color.DarkGray), Color.FromArgb(0xc0, Color.DarkGray)),
                Text = factory.GetColor(0x333333)
            };

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemDefault(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x333333) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xf2f2f4), factory.GetColor(0xe3e7ef));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xeff9f9), factory.GetColor(0xb5f9ff));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe), factory.GetColor(0xbebebe));
            table.Selected.Text = factory.GetColor(0x333333);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xf2f7fa), factory.GetColor(0xe1e6ef));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x5c, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfaecc2), factory.GetColor(0xffffbd));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xe8bb72), factory.GetColor(0xfed15e));
            table.SelectedMouseOver.Text = factory.GetColor(0x333333);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xdbd4c3), factory.GetColor(0xe9ce8d));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xd3d7df), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe8eaee), factory.GetColor(0xdadde4));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbdbec1), factory.GetColor(0xbdbec1));
            table.MouseOver.Text = factory.GetColor(0x333333);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemGreen(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x333333) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xc1e2b8), factory.GetColor(0xe1f1db));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe4f3e0), factory.GetColor(0xb8deb1));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbec2bd), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0x333333);
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfbdf9e), factory.GetColor(0xfdf1d4));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfdf2d5), factory.GetColor(0xf8d88a));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc7c1b2), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0x333333);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xd8dfe1), factory.GetColor(0x9ac892));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xd9dedf), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd8dfe1), factory.GetColor(0x9ac892));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbdbec1), factory.GetColor(0xbebebe));
            table.MouseOver.Text = factory.GetColor(0x333333);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemMagenta(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x333333) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xebc7c7), factory.GetColor(0xf6dfdd));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf6e6e6), factory.GetColor(0xe6bbbb));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc3bcbc), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0x333333);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfbde9a), factory.GetColor(0xfdf1d4));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfad57e), factory.GetColor(0xf8dc94));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xd7bc7d), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0x333333);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xe1d5d9), factory.GetColor(0xe68985));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xe0d8dd), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe1d3d7), factory.GetColor(0xe78885));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbdbec1), factory.GetColor(0xbebebe));
            table.MouseOver.Text = factory.GetColor(0x333333);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemOrange(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x333333) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xfff59f), factory.GetColor(0xfffad5));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffbd6), factory.GetColor(0xfdf28c));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc7c5b4), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0x333333);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfbde9a), factory.GetColor(0xfdf1d4));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf9d276), factory.GetColor(0xf8d88a));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xd7bc7d), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0x333333);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xe0e1dc), factory.GetColor(0xb6a933));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xe0e1dc), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe0e1dc), factory.GetColor(0xeadf6d));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbdbec1), factory.GetColor(0xbdbec1));
            table.MouseOver.Text = factory.GetColor(0x333333);
            return table;
        }

        public static void InitializeBlackLegacyColors(ColorScheme c, ColorFactory factory)
        {
            c.BarBackground = factory.GetColor(0xeff1f1);
            c.BarBackground2 = factory.GetColor(0xc8c9ca);
            c.BarStripeColor = factory.GetColor(0x6e6d8f);
            c.BarCaptionBackground = factory.GetColor(0x7a7999);
            c.BarCaptionBackground2 = factory.GetColor(0x626179);
            c.BarCaptionInactiveBackground = factory.GetColor(0xf6f7f8);
            c.BarCaptionInactiveBackground2 = factory.GetColor(0xdadfe6);
            c.BarCaptionInactiveText = factory.GetColor(0x333333);
            c.BarCaptionText = factory.GetColor(0xffffff);
            c.BarFloatingBorder = factory.GetColor(0x7a7999);
            c.BarPopupBackground = factory.GetColor(0xfdfaff);
            c.BarPopupBorder = factory.GetColor(0x7a7999);
            c.ItemBackground = Color.Empty;
            c.ItemBackground2 = Color.Empty;
            c.ItemCheckedBackground = factory.GetColor(0xffcf92);
            c.ItemCheckedBackground2 = factory.GetColor(0xffaf49);
            c.ItemCheckedBorder = factory.GetColor(0xffab3f);
            c.ItemCheckedText = factory.GetColor(0);
            c.ItemDisabledBackground = Color.Empty;
            c.ItemDisabledText = factory.GetColor(0x8d8d8d);
            c.ItemExpandedShadow = Color.Empty;
            c.ItemExpandedBackground = factory.GetColor(0xe8e9f1);
            c.ItemExpandedBackground2 = factory.GetColor(0xbab9cd);
            c.ItemExpandedText = factory.GetColor(0);
            c.ItemHotBackground = factory.GetColor(0xfff5cc);
            c.ItemHotBackground2 = factory.GetColor(0xffdf84);
            c.ItemHotBorder = factory.GetColor(0xffbd69);
            c.ItemHotText = factory.GetColor(0);
            c.ItemPressedBackground = factory.GetColor(0xfc973d);
            c.ItemPressedBackground2 = factory.GetColor(0xffb85e);
            c.ItemPressedBorder = factory.GetColor(0xfb8c3c);
            c.ItemPressedText = factory.GetColor(0);
            c.ItemSeparator = Color.FromArgb(0xe1, factory.GetColor(0x6e6d8f));
            c.ItemSeparatorShade = Color.FromArgb(180, factory.GetColor(0xffffff));
            c.ItemText = factory.GetColor(0);
            c.MenuBackground = factory.GetColor(0xfdfaff);
            c.MenuBackground2 = Color.Empty;
            c.MenuBarBackground = factory.GetColor(0xe5e5ee);
            c.MenuBorder = factory.GetColor(0x7c7c94);
            c.ItemExpandedBorder = c.MenuBorder;
            c.MenuSide = factory.GetColor(0xefefef);
            c.MenuSide2 = Color.Empty;
            c.MenuUnusedBackground = c.MenuBackground;
            c.MenuUnusedSide = factory.GetColor(0xe9e9e9);
            c.MenuUnusedSide2 = Color.Empty;
            c.ItemDesignTimeBorder = Color.Black;
            c.BarDockedBorder = factory.GetColor(0x6f7074);
            c.DockSiteBackColor = factory.GetColor(0xd7d7e5);
            c.DockSiteBackColor2 = factory.GetColor(0xf3f3f7);
            c.CustomizeBackground = factory.GetColor(0xb3b2c8);
            c.CustomizeBackground2 = factory.GetColor(0x767492);
            c.CustomizeText = factory.GetColor(0);
            c.PanelBackground = factory.GetColor(0xf0f1f2);
            c.PanelBackground2 = factory.GetColor(0xbdc2c9);
            c.PanelText = Color.Black;
            c.PanelBorder = factory.GetColor(0x6f7074);
            c.ExplorerBarBackground = factory.GetColor(0xf3f3f7);
            c.ExplorerBarBackground2 = factory.GetColor(0xd7d7e5);
            c.SplitterBackground = c.PanelBackground;
            c.SplitterBackground2 = c.PanelBackground2;
            c.SplitterText = c.PanelText;
            c.SplitterBorder = c.PanelBorder;
        }

        public static void InitializeColorTable(Office2007ColorTable table, ColorFactory factory)
        {
            table.RibbonBar.Default = GetRibbonBar(factory);
            table.RibbonBar.MouseOver = GetRibbonBarMouseOver(factory);
            table.RibbonBar.Expanded = GetRibbonBarExpanded(factory);
            table.RibbonTabItemColors.Clear();
            Office2007RibbonTabItemColorTable ribbonTabItemDefault = GetRibbonTabItemDefault(factory);
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Default);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            ribbonTabItemDefault = GetRibbonTabItemGreen(factory);
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Green);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            ribbonTabItemDefault = GetRibbonTabItemMagenta(factory);
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Magenta);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            ribbonTabItemDefault = GetRibbonTabItemOrange(factory);
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Orange);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            table.RibbonControl = new Office2007RibbonColorTable();
            table.RibbonControl.TabsBackground = new LinearGradientColorTable(factory.GetColor(0xd0d4dd), factory.GetColor(0xd0d4dd));
            table.RibbonControl.InnerBorder = new LinearGradientColorTable();
            table.RibbonControl.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe), factory.GetColor(0xbebebe));
            table.RibbonControl.TabDividerBorder = factory.GetColor(0xacafb7);
            table.RibbonControl.TabDividerBorderLight = Color.Empty;
            table.RibbonControl.PanelTopBackground = new LinearGradientColorTable(factory.GetColor(0xeef0f4), factory.GetColor(0xe1e6ee));
            table.RibbonControl.PanelBottomBackground = new LinearGradientColorTable(factory.GetColor(0xd5dbe7), factory.GetColor(0xf0fafb));
            table.RibbonControl.StartButtonDefault = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonNormalSilver.png");
            table.RibbonControl.StartButtonMouseOver = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonHotSilver.png");
            table.RibbonControl.StartButtonPressed = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonPressedSilver.png");
            table.ItemGroup.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf1f3f3), factory.GetColor(0xf0f2f2));
            table.ItemGroup.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xe7eaee), factory.GetColor(0xf6f7f8));
            table.ItemGroup.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf9f9f9), factory.GetColor(0xffffff));
            table.ItemGroup.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc5c6c7), factory.GetColor(0xc4c6c6));
            table.ItemGroup.ItemGroupDividerDark = Color.FromArgb(0xc4, factory.GetColor(0xcecece));
            table.ItemGroup.ItemGroupDividerLight = Color.FromArgb(0x80, factory.GetColor(0xffffff));
            table.Bar.ToolbarTopBackground = new LinearGradientColorTable(factory.GetColor(0xe7e8eb), factory.GetColor(0xb5bbc7));
            table.Bar.ToolbarBottomBackground = new LinearGradientColorTable(factory.GetColor(0xa9afb6), factory.GetColor(0xc7c9ce));
            table.Bar.ToolbarBottomBorder = factory.GetColor(0x727880);
            table.Bar.PopupToolbarBackground = new LinearGradientColorTable(factory.GetColor(0xfafafa), Color.Empty);
            table.Bar.PopupToolbarBorder = factory.GetColor(0x2f2f2f);
            table.Bar.StatusBarTopBorder = factory.GetColor(0xacafb7);
            table.Bar.StatusBarTopBorderLight = factory.GetColor(Color.FromArgb(0x94, Color.White));
            table.Bar.StatusBarAltBackground.Clear();
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xe7e8eb), 0f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xb6bbc7), 0.4f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xa5abaf), 0.4f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xaeb4ba), 1f));
            table.ButtonItemColors.Clear();
            table.RibbonButtonItemColors.Clear();
            table.MenuButtonItemColors.Clear();
            Office2007ButtonItemColorTable buttonItemOrange = GetButtonItemOrange(false, factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.ButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemOrangeWithBackground(factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            table.ButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemBlue(false, factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.ButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemBlueWithBackground(factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.ButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemMagenta(false, factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.ButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemMagentaWithBackground(factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.ButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemOrange(true, factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.RibbonButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemOrangeWithBackground(factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            table.RibbonButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemBlue(true, factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.RibbonButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemBlueWithBackground(factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.RibbonButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemMagenta(true, factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.RibbonButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = GetButtonItemMagentaWithBackground(factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.RibbonButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = Office2007ColorTableFactory.GetButtonItemBlackOrange(true, factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            buttonItemOrange.Default.Text = factory.GetColor(0x333333);
            buttonItemOrange.MouseOver.Text = factory.GetColor(0x333333);
            buttonItemOrange.Checked.Text = factory.GetColor(0x333333);
            buttonItemOrange.Expanded.Text = factory.GetColor(0x333333);
            buttonItemOrange.Pressed.Text = factory.GetColor(0x333333);
            table.MenuButtonItemColors.Add(buttonItemOrange);
            buttonItemOrange = Office2007ColorTableFactory.GetButtonItemOffice2007WithBackground(factory);
            buttonItemOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Office2007WithBackground);
            table.ButtonItemColors.Add(buttonItemOrange);
            table.ButtonItemColors.Add(ButtonItemStaticColorTables.CreateBlueOrbColorTable(factory));
            table.RibbonTabGroupColors.Clear();
            Office2007RibbonTabGroupColorTable ribbonTabGroupDefault = GetRibbonTabGroupDefault(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Default);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            ribbonTabGroupDefault = GetRibbonTabGroupMagenta(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Magenta);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            ribbonTabGroupDefault = GetRibbonTabGroupGreen(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Green);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            ribbonTabGroupDefault = GetRibbonTabGroupOrange(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Orange);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            table.Menu.Background = new LinearGradientColorTable(factory.GetColor(0xfafafa), Color.Empty);
            table.Menu.Border = new LinearGradientColorTable(factory.GetColor(0x868686), Color.Empty);
            table.Menu.Side = new LinearGradientColorTable(factory.GetColor(0xefefef), Color.Empty);
            table.Menu.SideBorder = new LinearGradientColorTable(factory.GetColor(0xc5c5c5), Color.Empty);
            table.Menu.SideBorderLight = new LinearGradientColorTable(factory.GetColor(0xf5f5f5), Color.Empty);
            table.Menu.SideUnused = new LinearGradientColorTable(factory.GetColor(0xe5e5e5), Color.Empty);
            table.Menu.FileBackgroundBlend.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xdee2e5), 0f), new BackgroundColorBlend(factory.GetColor(0xd2d7dc), 1f) };
            table.Menu.FileBackgroundBlend.AddRange(items);
            table.Menu.FileContainerBorder = factory.GetColor(0xa9aeb4);
            table.Menu.FileContainerBorderLight = factory.GetColor(0xf3f4f4);
            table.Menu.FileColumnOneBackground = factory.GetColor(0xfafafa);
            table.Menu.FileColumnOneBorder = factory.GetColor(0xa9aeb4);
            table.Menu.FileColumnTwoBackground = factory.GetColor(0xfafafa);
            table.Menu.FileBottomContainerBackgroundBlend.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xcad0d7), 0f), new BackgroundColorBlend(factory.GetColor(0xccd1d8), 0.4f), new BackgroundColorBlend(factory.GetColor(0xc2c8d0), 0.4f), new BackgroundColorBlend(factory.GetColor(0xd9e2e6), 1f) };
            table.Menu.FileBottomContainerBackgroundBlend.AddRange(blendArray2);
            table.ComboBox.Default.Background = factory.GetColor(0xe8eaec);
            table.ComboBox.Default.Border = factory.GetColor(0xa9b1b8);
            table.ComboBox.Default.ExpandBackground = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderInner = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderOuter = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandText = factory.GetColor(0x7c7c7c);
            table.ComboBox.DefaultStandalone.Background = factory.GetColor(0xffffff);
            int color = 0xa4a4a4;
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
            table.ComboBox.DroppedDown.Border = factory.GetColor(0x898989);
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
            table.SystemButton.Default.Foreground = new LinearGradientColorTable(factory.GetColor(0x6d7989), factory.GetColor(0x8899b1));
            table.SystemButton.Default.LightShade = factory.GetColor(0xfdfdff);
            table.SystemButton.Default.DarkShade = factory.GetColor(0x454545);
            table.SystemButton.MouseOver = new Office2007SystemButtonStateColorTable();
            table.SystemButton.MouseOver.Foreground = new LinearGradientColorTable(factory.GetColor(0x6d7989), factory.GetColor(0x8899b1));
            table.SystemButton.MouseOver.LightShade = factory.GetColor(0xfdfdff);
            table.SystemButton.MouseOver.DarkShade = factory.GetColor(0x454545);
            table.SystemButton.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf7f9fb), factory.GetColor(0xf1f5fa));
            table.SystemButton.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xe3eaf4), factory.GetColor(0xe2e8f2));
            table.SystemButton.MouseOver.TopHighlight = new LinearGradientColorTable(factory.GetColor(0xfbfbfd), Color.Transparent);
            table.SystemButton.MouseOver.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0xf9fafc), Color.Transparent);
            table.SystemButton.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc8cdd4), factory.GetColor(0xb9c2d0));
            table.SystemButton.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfefeff), factory.GetColor(0xfcfdfe));
            table.SystemButton.Pressed = new Office2007SystemButtonStateColorTable();
            table.SystemButton.Pressed.Foreground = new LinearGradientColorTable(factory.GetColor(0x6d7989), factory.GetColor(0x8899b1));
            table.SystemButton.Pressed.LightShade = factory.GetColor(0xfdfdff);
            table.SystemButton.Pressed.DarkShade = factory.GetColor(0x454545);
            table.SystemButton.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xcaced3), factory.GetColor(0xaaafb6));
            table.SystemButton.Pressed.TopHighlight = new LinearGradientColorTable(factory.GetColor(0xe4e7ea), Color.Transparent);
            table.SystemButton.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x899097), factory.GetColor(0xc3cdd4));
            table.SystemButton.Pressed.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0xd5e2e9), Color.Transparent);
            table.SystemButton.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x979ca0), factory.GetColor(0xadb2b8));
            table.SystemButton.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xeef1f5), factory.GetColor(0xfbfdff));
            Color[] borderColors = new Color[] { factory.GetColor(0x727880), factory.GetColor(0xbbbaba), factory.GetColor(0xd0d4dd), factory.GetColor(0xd0d4dd), factory.GetColor(0xd0d4dd) };
            table.Form.Active.BorderColors = borderColors;
            table.Form.Inactive.BorderColors = new Color[] { factory.GetColor(0xb4b9c1), factory.GetColor(0xf0f0f0), factory.GetColor(0xe0e0e0), factory.GetColor(0xd0d4dd), factory.GetColor(0xd0d4dd) };
            table.Form.Active.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0xe7e8eb), factory.GetColor(0xcacdd1));
            table.Form.Active.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0xbac1ca), factory.GetColor(0xe9eef7));
            table.Form.Active.CaptionBottomBorder = new Color[] { factory.GetColor(0xe9eef7), factory.GetColor(0xacafb7) };
            table.Form.Active.CaptionText = factory.GetColor(0x4d5259);
            table.Form.Active.CaptionTextExtra = factory.GetColor(0x356eb1);
            table.Form.Inactive.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0xeeeff0), factory.GetColor(0xe5e6e8));
            table.Form.Inactive.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0xdde0e5), factory.GetColor(0xf4f7fb));
            table.Form.Inactive.CaptionText = factory.GetColor(0x444444);
            table.Form.Inactive.CaptionTextExtra = factory.GetColor(0x444444);
            table.Form.BackColor = factory.GetColor(0xcacdd6);
            table.Form.TextColor = factory.GetColor(0);
            table.QuickAccessToolbar.Active.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7d9db), factory.GetColor(0xdedfe2));
            table.QuickAccessToolbar.Active.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd2d7dd), factory.GetColor(0xdadce0));
            table.QuickAccessToolbar.Active.OutterBorderColor = Color.Empty;
            table.QuickAccessToolbar.Active.MiddleBorderColor = factory.GetColor(0xaeaeb0);
            table.QuickAccessToolbar.Active.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Inactive.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe7e7e8), factory.GetColor(0xeeeff0));
            table.QuickAccessToolbar.Inactive.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xe8eaed), factory.GetColor(0xd9dadc));
            table.QuickAccessToolbar.Inactive.OutterBorderColor = Color.Empty;
            table.QuickAccessToolbar.Inactive.MiddleBorderColor = factory.GetColor(0xb1b1b2);
            table.QuickAccessToolbar.Inactive.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.TopBackground = new LinearGradientColorTable();
            table.QuickAccessToolbar.Standalone.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd9dee6), factory.GetColor(0xd6dbe3));
            table.QuickAccessToolbar.Standalone.OutterBorderColor = factory.GetColor(0xc2c9d4);
            table.QuickAccessToolbar.Standalone.MiddleBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.InnerBorderColor = factory.GetColor(0xedeff3);
            table.QuickAccessToolbar.QatCustomizeMenuLabelBackground = factory.GetColor(0xebebeb);
            table.QuickAccessToolbar.QatCustomizeMenuLabelText = factory.GetColor(0x4c535c);
            table.QuickAccessToolbar.Active.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            table.QuickAccessToolbar.Inactive.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            table.TabControl.Default = new Office2007TabItemStateColorTable();
            table.TabControl.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xdce0e5), factory.GetColor(0xd8dde2));
            table.TabControl.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xc3c3c3), factory.GetColor(0xdfdfdf));
            table.TabControl.Default.InnerBorder = factory.GetColor(0xedf3f4);
            table.TabControl.Default.OuterBorder = factory.GetColor(0x6f7074);
            table.TabControl.Default.Text = factory.GetColor(0);
            table.TabControl.MouseOver = new Office2007TabItemStateColorTable();
            table.TabControl.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffdeb), factory.GetColor(0xffeca8));
            table.TabControl.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffda59), factory.GetColor(0xffe68d));
            table.TabControl.MouseOver.InnerBorder = factory.GetColor(0xfffffb);
            table.TabControl.MouseOver.OuterBorder = factory.GetColor(0xb69d73);
            table.TabControl.MouseOver.Text = factory.GetColor(0);
            table.TabControl.Selected = new Office2007TabItemStateColorTable();
            table.TabControl.Selected.TopBackground = new LinearGradientColorTable(factory.GetColor(Color.White), factory.GetColor(0xe8eaee));
            table.TabControl.Selected.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xe8eaee), factory.GetColor(0xe8eaee));
            table.TabControl.Selected.InnerBorder = factory.GetColor(Color.White);
            table.TabControl.Selected.OuterBorder = factory.GetColor(0x6f7074);
            table.TabControl.Selected.Text = factory.GetColor(0);
            table.TabControl.TabBackground = new LinearGradientColorTable(factory.GetColor(0xc7cad3), factory.GetColor(0xc7cad3));
            table.TabControl.TabPanelBackground = new LinearGradientColorTable(factory.GetColor(0xe8eaee), factory.GetColor(0xd4d7e0));
            table.TabControl.TabPanelBorder = factory.GetColor(0x6f7074);
            Office2007CheckBoxColorTable checkBoxItem = table.CheckBoxItem;
            checkBoxItem.Default.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.Default.CheckBorder = factory.GetColor(0x9b9da0);
            checkBoxItem.Default.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xcacfd5)), Color.FromArgb(0xa4, factory.GetColor(0xf6f6f6)));
            checkBoxItem.Default.CheckInnerBorder = factory.GetColor(0xa2acb9);
            checkBoxItem.Default.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f6b88), Color.Empty);
            checkBoxItem.Default.Text = factory.GetColor(0x333333);
            checkBoxItem.MouseOver.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.MouseOver.CheckBorder = factory.GetColor(0x9b9da0);
            checkBoxItem.MouseOver.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xfce7af)), Color.FromArgb(0x80, factory.GetColor(0xfef8e7)));
            checkBoxItem.MouseOver.CheckInnerBorder = factory.GetColor(0xfad57a);
            checkBoxItem.MouseOver.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f6b88), Color.Empty);
            checkBoxItem.MouseOver.Text = factory.GetColor(0x333333);
            checkBoxItem.Pressed.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xe5ecf7), Color.Empty);
            checkBoxItem.Pressed.CheckBorder = factory.GetColor(0x9b9da0);
            checkBoxItem.Pressed.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xffd067)), Color.FromArgb(0xa4, factory.GetColor(0xfff4d5)));
            checkBoxItem.Pressed.CheckInnerBorder = factory.GetColor(0xf28926);
            checkBoxItem.Pressed.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f6b88), Color.Empty);
            checkBoxItem.Pressed.Text = factory.GetColor(0x333333);
            checkBoxItem.Disabled.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            checkBoxItem.Disabled.CheckBorder = factory.GetColor(0xd5d8db);
            checkBoxItem.Disabled.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xeef0f2)), Color.FromArgb(0xa4, factory.GetColor(0xfbfbfb)));
            checkBoxItem.Disabled.CheckInnerBorder = factory.GetColor(0xe0e2e5);
            checkBoxItem.Disabled.CheckSign = new LinearGradientColorTable(factory.GetColor(0x8d8d8d), Color.Empty);
            checkBoxItem.Disabled.Text = factory.GetColor(0x8d8d8d);
            InitializeScrollBarColorTable(table, factory);
            Office2007ColorTableFactory.InitializeAppSilverScrollBarColorTable(table, factory);
            Office2007ProgressBarColorTable progressBarItem = table.ProgressBarItem;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xf8fbff);
            progressBarItem.InnerBorder = factory.GetColor(0xc0c0c0);
            progressBarItem.Chunk = new GradientColorTable(0x649021, 0xe5fcbc, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xa4, factory.GetColor(0xd8e6c3)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0x88b048)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0x6a9d1f)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray3);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            progressBarItem = table.ProgressBarItemPaused;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xf8fbff);
            progressBarItem.InnerBorder = factory.GetColor(0xc0c0c0);
            progressBarItem.Chunk = new GradientColorTable(0xaea700, 0xfffdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray4 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xfffba3)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd2ca00)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfef400)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray4);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            progressBarItem = table.ProgressBarItemError;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xf8fbff);
            progressBarItem.InnerBorder = factory.GetColor(0xc0c0c0);
            progressBarItem.Chunk = new GradientColorTable(0xd20000, 0xffcdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray5 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xff8f8f)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd20000)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfe0000)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray5);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            Office2007GalleryColorTable gallery = table.Gallery;
            gallery.GroupLabelBackground = factory.GetColor(0xebebeb);
            gallery.GroupLabelText = factory.GetColor(0x4c535c);
            gallery.GroupLabelBorder = factory.GetColor(0xc5c5c5);
            table.ListViewEx.Border = factory.GetColor(color);
            table.ListViewEx.ColumnBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xd4d7db));
            table.ListViewEx.ColumnSeparator = factory.GetColor(0x6e6d8f);
            table.ListViewEx.ColumnForeColor = factory.GetColor(0x333333);
            table.ListViewEx.SelectionBackground = new LinearGradientColorTable(factory.GetColor(0xa7cdf0), Color.Empty);
            table.ListViewEx.SelectionBorder = factory.GetColor(0xe3efff);
            table.NavigationPane.ButtonBackground = new GradientColorTable();
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xebeefa), 0f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xd6dae4), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc5c7d1), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xd4d8e2), 1f));
            table.SuperTooltip.BackgroundColors = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xe4e4f0));
            table.SuperTooltip.TextColor = factory.GetColor(0x4c4c4c);
            Office2007SliderColorTable slider = table.Slider;
            slider.Default.LabelColor = factory.GetColor(0x23262a);
            slider.Default.SliderLabelColor = factory.GetColor(0x333333);
            slider.Default.PartBackground = new GradientColorTable();
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf1f1f2), 0.15f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xbdc0c3), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x787d85), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf8f8f9), 0.85f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 1f));
            slider.Default.PartBorderColor = factory.GetColor(0x3d434b);
            slider.Default.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.Default.PartForeColor = factory.GetColor(0x5f6771);
            slider.Default.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xebebec));
            slider.Default.TrackLineColor = factory.GetColor(0x252525);
            slider.Default.TrackLineLightColor = factory.GetColor(0xcccccc);
            slider.MouseOver.LabelColor = factory.GetColor(0x23262a);
            slider.MouseOver.SliderLabelColor = factory.GetColor(0x333333);
            slider.MouseOver.PartBackground = new GradientColorTable();
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfffdf5), 0.2f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffdf83), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdda70d), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 0.85f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 1f));
            slider.MouseOver.PartBorderColor = factory.GetColor(0x2f2f2f);
            slider.MouseOver.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.MouseOver.PartForeColor = factory.GetColor(0x676249);
            slider.MouseOver.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xfffefb));
            slider.MouseOver.TrackLineColor = factory.GetColor(0x252525);
            slider.MouseOver.TrackLineLightColor = factory.GetColor(0xcccccc);
            slider.Pressed.LabelColor = factory.GetColor(0x23262a);
            slider.Pressed.SliderLabelColor = factory.GetColor(0x333333);
            slider.Pressed.PartBackground = new GradientColorTable();
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf38622), 0f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf2a253), 0.2f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf9c18b), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf07e10), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf3c69c), 0.85f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfce0c7), 1f));
            slider.Pressed.PartBorderColor = factory.GetColor(0x2f2f2f);
            slider.Pressed.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.Pressed.PartForeColor = factory.GetColor(0x675241);
            slider.Pressed.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xffe6ce));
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
            table.DataGridView.ColumnHeaderNormalBorder = factory.GetColor(0x909192);
            table.DataGridView.ColumnHeaderNormalBackground = new LinearGradientColorTable(factory.GetColor(0xf1f3f3), factory.GetColor(0xc8c9ca), 90);
            table.DataGridView.ColumnHeaderSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xffcc99), factory.GetColor(0xff9b68), 90);
            table.DataGridView.ColumnHeaderSelectedBorder = factory.GetColor(0xd4763d);
            table.DataGridView.ColumnHeaderSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xd7d7d7), factory.GetColor(color), 90);
            table.DataGridView.ColumnHeaderSelectedMouseOverBorder = factory.GetColor(0xd4763d);
            table.DataGridView.ColumnHeaderMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xd0d0d0), factory.GetColor(0xa6a6a6), 90);
            table.DataGridView.ColumnHeaderMouseOverBorder = factory.GetColor(0x9da3a9);
            table.DataGridView.ColumnHeaderPressedBackground = new LinearGradientColorTable(factory.GetColor(0xd0d0d0), factory.GetColor(0xa6a6a6), 90);
            table.DataGridView.ColumnHeaderPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.RowNormalBackground = new LinearGradientColorTable(factory.GetColor(0xe7e7e7));
            table.DataGridView.RowNormalBorder = factory.GetColor(0x909192);
            table.DataGridView.RowSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xf5c795));
            table.DataGridView.RowSelectedBorder = factory.GetColor(0xd4763d);
            table.DataGridView.RowSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xed8b4e));
            table.DataGridView.RowSelectedMouseOverBorder = factory.GetColor(0xd4763d);
            table.DataGridView.RowMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xb8bfc4));
            table.DataGridView.RowMouseOverBorder = factory.GetColor(0x9da3a9);
            table.DataGridView.RowPressedBackground = new LinearGradientColorTable(factory.GetColor(0xb8bfc4));
            table.DataGridView.RowPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.GridColor = factory.GetColor(0xd0d7e5);
            table.DataGridView.SelectorBackground = new LinearGradientColorTable(factory.GetColor(0xc6c6c6));
            table.DataGridView.SelectorBorder = factory.GetColor(0x909192);
            table.DataGridView.SelectorBorderDark = factory.GetColor(0xc3c3c3);
            table.DataGridView.SelectorBorderLight = factory.GetColor(0xf9f9f9);
            table.DataGridView.SelectorSign = new LinearGradientColorTable(factory.GetColor(0xfdfdfd), factory.GetColor(0xefefef));
            table.DataGridView.SelectorMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xa1a1a1));
            table.DataGridView.SelectorMouseOverBorder = factory.GetColor(0x909192);
            table.DataGridView.SelectorMouseOverBorderDark = factory.GetColor(0xc3c3c3);
            table.DataGridView.SelectorMouseOverBorderLight = factory.GetColor(0xf9f9f9);
            table.DataGridView.SelectorMouseOverSign = new LinearGradientColorTable(factory.GetColor(0xfdfdfd), factory.GetColor(0xefefef));
            table.SideBar.Background = new LinearGradientColorTable(factory.GetColor(Color.White));
            table.SideBar.Border = factory.GetColor(0x6f7074);
            table.SideBar.SideBarPanelItemText = factory.GetColor(0x333333);
            table.SideBar.SideBarPanelItemDefault = new GradientColorTable();
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xebeefa), 0f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xd6dae4), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc5c7d1), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xd4d8e2), 1f));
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
            table.AdvTree = new TreeColorTable();
            ColorTableInitializer.InitOffice2007Silver(table.AdvTree, factory);
            table.CrumbBarItemView = new CrumbBarItemViewColorTable();
            CrumbBarItemViewStateColorTable table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Default = table9;
            table9.Foreground = factory.GetColor(0x333333);
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOver = table9;
            table9.Foreground = factory.GetColor(0x333333);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray6 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFFFCE4"), 0f), new BackgroundColorBlend(factory.GetColor("FFFFECA1"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFD842"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFE47B"), 1f) };
            table9.Background.AddRange(blendArray6);
            table9.Border = factory.GetColor("FFDBCE99");
            table9.BorderLight = factory.GetColor("90FFFFFF");
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOverInactive = table9;
            table9.Foreground = factory.GetColor(0x333333);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray7 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFFFDEC"), 0f), new BackgroundColorBlend(factory.GetColor("FFFFF4CA"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFEBA6"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFF2C5"), 1f) };
            table9.Background.AddRange(blendArray7);
            table9.Border = factory.GetColor("FF8E8F8F");
            table9.BorderLight = factory.GetColor("90FFFFFF");
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Pressed = table9;
            table9.Foreground = factory.GetColor(0x333333);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray8 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFDCA36F"), 0f), new BackgroundColorBlend(factory.GetColor("FFF2B077"), 0.1f), new BackgroundColorBlend(factory.GetColor("FFE57840"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFDE550A"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFEF7D31"), 1f) };
            table9.Background.AddRange(blendArray8);
            table9.Border = factory.GetColor("FF8B7654");
            table9.BorderLight = factory.GetColor("408B7654");
            table.WarningBox.BackColor = factory.GetColor(Color.FromArgb(0xff, 0xd4, 0xd8, 0xdb));
            table.WarningBox.WarningBorderColor = factory.GetColor(Color.FromArgb(180, 180, 180));
            table.WarningBox.WarningBackColor1 = factory.GetColor(Color.FromArgb(0xff, 0xff, 0xff, 0xff));
            table.WarningBox.WarningBackColor2 = factory.GetColor(Color.FromArgb(0xff, 0xea, 0xea, 0xea));
            ColorDef[] defArray = new ColorDef[] { new ColorDef(factory.GetColor(0x616a76)), new ColorDef(factory.GetColor(0x616a76)) };
            Color[] colors = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] cPositions = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray[2] = new ColorDef(colors, cPositions, 90f);
            defArray[3] = new ColorDef(factory.GetColor(0x9199a4));
            defArray[4] = new ColorDef(factory.GetColor(0xffffff));
            defArray[5] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray[6] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray[7] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray[8] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray[9] = new ColorDef(factory.GetColor(0x365362));
            defArray[10] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray5 = new Color[] { factory.GetColor(0xcfd2d8), factory.GetColor(0xb0b6be) };
            float[] numArray = new float[2];
            numArray[1] = 1f;
            defArray[11] = new ColorDef(colorArray5, numArray, 90f);
            defArray[12] = new ColorDef(factory.GetColor(0));
            defArray[13] = new ColorDef(factory.GetColor(0xb0b6be));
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
            ColorDef[] defArray2 = new ColorDef[] { new ColorDef(factory.GetColor(0xf0f1f2)), new ColorDef(factory.GetColor(0x6f7074)), new ColorDef(factory.GetColor(0x6f7074)), new ColorDef(factory.GetColor(0x6f7074)) };
            Color[] colorArray8 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray4 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray2[4] = new ColorDef(colorArray8, singleArray4, 90f);
            defArray2[5] = new ColorDef(factory.GetColor(0xeb8900));
            table.CalendarView.TimeRulerColors = defArray2;
            ColorDef[] defArray3 = new ColorDef[] { new ColorDef(factory.GetColor(0x9199a4)) };
            Color[] colorArray9 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] singleArray5 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[1] = new ColorDef(colorArray9, singleArray5);
            defArray3[2] = new ColorDef(factory.GetColor(0x616a76));
            defArray3[3] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray10 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd2d5da), factory.GetColor(0xb7bcc3), factory.GetColor(0xcaced4) };
            float[] singleArray6 = new float[] { 0f, 0.6f, 0.6f, 1f };
            defArray3[4] = new ColorDef(colorArray10, singleArray6, 0f);
            defArray3[5] = new ColorDef(factory.GetColor(0));
            defArray3[6] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray11 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] singleArray7 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[7] = new ColorDef(colorArray11, singleArray7);
            defArray3[8] = new ColorDef(factory.GetColor(0));
            defArray3[9] = new ColorDef(factory.GetColor(0x9199a4));
            defArray3[10] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray3[11] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[12] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray3[13] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray12 = new Color[] { factory.GetColor(0xcfd2d8), factory.GetColor(0xb0b6be) };
            float[] numArray2 = new float[2];
            numArray2[1] = 1f;
            defArray3[14] = new ColorDef(colorArray12, numArray2, 90f);
            defArray3[15] = new ColorDef(factory.GetColor(0));
            defArray3[0x10] = new ColorDef(factory.GetColor(0xb0b6be));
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
            table.SuperTab.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xd0d4dd));
            table.SuperTab.InnerBorder = factory.GetColor(0xeff9f9);
            table.SuperTab.OuterBorder = factory.GetColor(0xbebebe);
            table.SuperTab.ControlBoxDefault.Image = factory.GetColor(0x333333);
            table.SuperTab.ControlBoxMouseOver.Background = factory.GetColor(0xffe7a2);
            table.SuperTab.ControlBoxMouseOver.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxPressed.Background = factory.GetColor(0xfb8c3c);
            table.SuperTab.ControlBoxPressed.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            table.SuperTab.InsertMarker = factory.GetColor(0xff, 0x80);
            table.SuperTabItem.Default.Normal.Background = new SuperTabLinearGradientColorTable();
            table.SuperTabItem.Default.Normal.Text = factory.GetColor(0x333333);
            table.SuperTabItem.Default.Normal.CloseMarker = factory.GetColor(0x333333);
            table.SuperTabItem.Default.Disabled.Text = factory.GetColor(0x8d8d8d);
            table.SuperTabItem.Default.Disabled.Background.AdaptiveGradient = false;
            table.SuperTabItem.Default.Disabled.CloseMarker = factory.GetColor(0x8d8d8d);
            Color[] colorArray21 = new Color[] { factory.GetColor(0xf2f2f4), factory.GetColor(0xe3e7ef) };
            float[] positions = new float[2];
            positions[1] = 1f;
            table.SuperTabItem.Default.Selected.Background = new SuperTabLinearGradientColorTable(colorArray21, positions);
            table.SuperTabItem.Default.Selected.InnerBorder = factory.GetColor(0xeff9f9);
            table.SuperTabItem.Default.Selected.OuterBorder = factory.GetColor(0xbebebe);
            table.SuperTabItem.Default.Selected.Text = factory.GetColor(0x333333);
            table.SuperTabItem.Default.Selected.CloseMarker = factory.GetColor(0x333333);
            Color[] colorArray22 = new Color[] { factory.GetColor(0xf2f7fa), factory.GetColor(0xe1e6ef) };
            float[] numArray11 = new float[2];
            numArray11[1] = 1f;
            table.SuperTabItem.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(colorArray22, numArray11);
            table.SuperTabItem.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xfaecc2);
            table.SuperTabItem.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0xe8bb72);
            table.SuperTabItem.Default.SelectedMouseOver.Text = factory.GetColor(0x333333);
            table.SuperTabItem.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x333333);
            Color[] colorArray23 = new Color[] { factory.GetColor(0xdbd4c3), factory.GetColor(0xe9ce8d) };
            numArray = new float[2];
            numArray[1] = 1f;
            table.SuperTabItem.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colorArray23, numArray);
            table.SuperTabItem.Default.MouseOver.InnerBorder = factory.GetColor(0xe8eaee);
            table.SuperTabItem.Default.MouseOver.OuterBorder = factory.GetColor(0xbdbec1);
            table.SuperTabItem.Default.MouseOver.Text = factory.GetColor(0x333333);
            table.SuperTabItem.Default.MouseOver.CloseMarker = factory.GetColor(0x333333);
            table.SuperTabItem.Left = table.SuperTabItem.Default;
            table.SuperTabItem.Bottom = table.SuperTabItem.Default;
            table.SuperTabItem.Right = table.SuperTabItem.Default;
            table.SuperTabPanel.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xe8eaee));
            table.SuperTabPanel.Default.InnerBorder = factory.GetColor(0xeff9f9);
            table.SuperTabPanel.Default.OuterBorder = factory.GetColor(0xbebebe);
            table.SuperTabPanel.Left = table.SuperTabPanel.Default;
            table.SuperTabPanel.Bottom = table.SuperTabPanel.Default;
            table.SuperTabPanel.Right = table.SuperTabPanel.Default;
            SuperTabStyleColorFactory.GetOffice2010BackstageSilverColorTable(table.Backstage, factory);
            SuperTabStyleColorFactory.GetOffice2010BackstageSilverItemColorTable(table.BackstageItem, factory);
            SuperTabStyleColorFactory.GetOffice2010BackstageSilverPanelColorTable(table.BackstagePanel, factory);
            SwitchButtonColorTable table10 = new SwitchButtonColorTable {
                BorderColor = factory.GetColor(0xa9b1b8),
                OffBackColor = factory.GetColor(0xe9edf3),
                OffTextColor = factory.GetColor(0x333333),
                OnBackColor = factory.GetColor(0x92d050),
                OnTextColor = factory.GetColor(0x333333),
                SwitchBackColor = factory.GetColor(0xd3d7e2),
                SwitchBorderColor = factory.GetColor(0x8c8c8d),
                TextColor = factory.GetColor(0x333333)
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
            table.StyleClasses.Clear();
            ElementStyle fileMenuContainerStyle = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonGalleryContainerKey,
                BorderColor = factory.GetColor(0xa9b1b8),
                Border = eStyleBorderType.Solid,
                BorderWidth = 1,
                CornerDiameter = 2,
                CornerType = eCornerType.Rounded,
                BackColor = factory.GetColor(0xe8eaec)
            };
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetFileMenuContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetTwoColumnMenuContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMenuColumnOneContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMenuColumnTwoContainerStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMenuBottomContainer(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetTextBoxStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetRichTextBoxStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetItemPanelStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetListBoxAdvStyle(factory.GetColor(color));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDateTimeInputBackgroundStyle(factory.GetColor(color), SystemColors.Window);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetRibbonClientPanelStyle(factory, eOffice2007ColorScheme.Silver);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetListViewBorderStyle(table.ListViewEx);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetStatusBarAltStyle(table.Bar);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeStyle(factory.GetColor(color), Color.Empty);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnsHeaderStyle(factory.GetColor(0xf1f3f3), factory.GetColor(0xc8c9ca), factory.GetColor(0x909192));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeNodesColumnsHeaderStyle(factory.GetColor(0xf1f3f3), factory.GetColor(0xc8c9ca), factory.GetColor(0x909192));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnStyle(factory.GetColor(0));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetCrumbBarBackgroundStyle(factory.GetColor(Color.White), factory.GetColor("FFACAFB7"), factory.GetColor("FF5A5B5C"));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewDateTimeStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewNumericStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetDataGridViewIpAddressStyle();
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetSlideOutButtonStyle(table.CheckBoxItem.Default.CheckBorder);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMetroTilePanelStyle(factory.GetColor(Color.White));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMetroTileGroupStyle(factory.GetColor(Color.DarkGray));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetMonthCalendarStyle(SystemColors.Window);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetProgressStepsStyle(table);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            table.StepIndicator.BackgroundColor = factory.GetColor(ColorFunctions.GetShade(table.Form.BackColor, 10));
            table.StepIndicator.IndicatorColor = factory.GetColor(0xa4cc28);
            table.RadialMenu = new RadialMenuColorTable();
            table.RadialMenu.CircularBackColor = factory.GetColor(0xd44f2e);
            table.RadialMenu.CircularBorderColor = factory.GetColor(0xffffff);
            table.RadialMenu.CircularForeColor = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuBackground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuBorder = factory.GetColor(0x6d7989);
            table.RadialMenu.RadialMenuButtonBackground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuButtonBorder = factory.GetColor(0x6d7989);
            table.RadialMenu.RadialMenuExpandForeground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuInactiveBorder = Color.FromArgb(0x80, table.RadialMenu.RadialMenuBorder);
            table.RadialMenu.RadialMenuItemForeground = factory.GetColor(0x6d7989);
            table.RadialMenu.RadialMenuItemMouseOverBackground = Color.FromArgb(0x48, table.RadialMenu.RadialMenuItemForeground);
            table.RadialMenu.RadialMenuItemMouseOverForeground = factory.GetColor(0x6d7989);
            table.RadialMenu.RadialMenuMouseOverBorder = Color.FromArgb(200, table.RadialMenu.RadialMenuBorder);
            borderColors = new Color[] { factory.GetColor(0xebeefa), factory.GetColor(0xd6dae4), factory.GetColor(0xc5c7d1), factory.GetColor(0xd4d8e2) };
            Color[] backColors = borderColors;
            float[] backColorsPositions = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0x8d949d) };
            table.StepItem.Default = new OfficeStepItemStateColorTable(backColors, 90, backColorsPositions, factory.GetColor(0x333333), borderColors);
            borderColors = new Color[] { factory.GetColor(0xd8f577), factory.GetColor(0x75c300), factory.GetColor(0x75c300), factory.GetColor(0xa9e923) };
            float[] singleArray10 = new float[] { 0f, 0.6f, 0.6f, 1f };
            table.StepItem.Progress = new OfficeStepItemStateColorTable(borderColors, 90, singleArray10, Color.Empty, new Color[0]);
            borderColors = new Color[] { factory.GetColor(0xfffbd7), factory.GetColor(0xffe78d), factory.GetColor(0xffd748), factory.GetColor(0xffe793) };
            Color[] colorArray24 = borderColors;
            float[] singleArray11 = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0xddcf9b), factory.GetColor(0xfff796) };
            table.StepItem.MouseOver = new OfficeStepItemStateColorTable(colorArray24, 90, singleArray11, factory.GetColor(0x333333), borderColors);
            borderColors = new Color[] { factory.GetColor(0xf8b56a), factory.GetColor(0xfca060), factory.GetColor(0xfb8a3c), factory.GetColor(0xfebd62) };
            Color[] colorArray25 = borderColors;
            float[] singleArray12 = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0x8b7654), factory.GetColor(0xfdad11) };
            table.StepItem.Pressed = new OfficeStepItemStateColorTable(colorArray25, 90, singleArray12, factory.GetColor(0x333333), borderColors);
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
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xf1f6fe), 0f), new BackgroundColorBlend(factory.GetColor(0xdfeaf7), 0.5f), new BackgroundColorBlend(factory.GetColor(0xbad0eb), 0.5f), new BackgroundColorBlend(factory.GetColor(0xcddef3), 1f) };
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

        public static void SetExpandColors(Office2007ButtonItemColorTable ct, ColorFactory factory)
        {
            Color color = factory.GetColor(0x7f7f7f);
            Color color2 = factory.GetColor(0xe4e6e8);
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

