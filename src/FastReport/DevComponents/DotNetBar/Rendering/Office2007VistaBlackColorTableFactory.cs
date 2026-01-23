namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Schedule;
    using System;
    using System.Drawing;

    public class Office2007VistaBlackColorTableFactory
    {
        public static Office2007ButtonItemColorTable GetButtonItemBlackBlue(bool ribbonBar, ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0xffffff);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x80, Color.White)), Color.Empty);
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0), factory.GetColor(0x153158));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0x9398aa), factory.GetColor(0x373e4a));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable();
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x111520), factory.GetColor(0x566e91));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x3c81ce), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x80, Color.White)));
            ct.MouseOver.Text = factory.GetColor(0xffffff);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x60, Color.White)), Color.Empty);
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0), factory.GetColor(0x153158));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0x505976), factory.GetColor(0x344560));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable();
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf0f14), factory.GetColor(0x192c4c));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x3176d4), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x60, Color.White)));
            ct.Pressed.Text = factory.GetColor(0xffffff);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x40, Color.White)), Color.Empty);
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0x759be1), factory.GetColor(0x5b78bf));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable();
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x173499), factory.GetColor(0x299fd2));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x57c6ef), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0xffffff);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x60, Color.White)), Color.Empty);
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0), factory.GetColor(0x162f52));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0x505976), factory.GetColor(0x344b6e));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable();
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x10141d), factory.GetColor(0x1d355c));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x3278d7), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x60, Color.White)));
            ct.Expanded.Text = factory.GetColor(0xffffff);
            SetBlackExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlackBlueWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlackBlue = GetButtonItemBlackBlue(false, factory);
            buttonItemBlackBlue.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0x626c88), factory.GetColor(0x3f4756));
            buttonItemBlackBlue.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x151516), factory.GetColor(0x3c476f));
            buttonItemBlackBlue.Default.BottomBackgroundHighlight = new LinearGradientColorTable();
            buttonItemBlackBlue.Default.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x7a8295), factory.GetColor(0x646c89));
            buttonItemBlackBlue.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x566976), factory.GetColor(0));
            buttonItemBlackBlue.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Default.Text = Color.White;
            buttonItemBlackBlue.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlackBlue.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0x626c88), factory.GetColor(0x3f4756));
            buttonItemBlackBlue.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x3f4756));
            buttonItemBlackBlue.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc5d1de), Color.Empty);
            buttonItemBlackBlue.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlackBlue.Disabled.Text = factory.GetColor(0xc6c6c6);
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
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa5a5a5), factory.GetColor(0x959595));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9f7fe), factory.GetColor(0xddf2fd));
            ct.MouseOver.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xff, factory.GetColor(0xdef3fb)), Color.Transparent);
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x95bed5), factory.GetColor(0xb5e4ff));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xa4, factory.GetColor(0xd3ffff)), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xdbfdf9));
            ct.MouseOver.Text = factory.GetColor(0);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa5a5a5), factory.GetColor(0x959595));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9f7fe), factory.GetColor(0xc5e9fb));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x649ebf), factory.GetColor(0x87d3ff));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xd3ffff), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xdbfdf9));
            ct.Pressed.Text = factory.GetColor(0);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8f8e8e), factory.GetColor(0x636363));
            ct.Checked.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf0f0f0), factory.GetColor(0xc8cac8));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb7b5b5), factory.GetColor(0xbec1be));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xececec), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa5a5a5), factory.GetColor(0x636363));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9f7fe), factory.GetColor(0xddf2fd));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White), Color.Transparent);
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x95bed5), factory.GetColor(0xb5e4ff));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xdff2fd), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xdbfdf9));
            ct.Expanded.Text = factory.GetColor(0);
            SetBlackExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlackOrangeWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlackOrange = GetButtonItemBlackOrange(false, factory);
            buttonItemBlackOrange.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xdbdbdb));
            buttonItemBlackOrange.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0xe4, Color.White), Color.Empty);
            buttonItemBlackOrange.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xdbdbdb), factory.GetColor(0xcdcfd2));
            buttonItemBlackOrange.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.White, Color.Transparent);
            buttonItemBlackOrange.Default.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White));
            buttonItemBlackOrange.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7d7d7d), factory.GetColor(0x616161));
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

        public static Office2007ButtonItemColorTable GetMenuItemBlue(bool p, ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xe5f3fa), factory.GetColor(0xd0ecfc), 90);
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb3e4f9));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf0f7fb), factory.GetColor(0xe3f3fc));
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe));
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xdbfdf9));
            ct.MouseOver.Text = factory.GetColor(0);
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x2c628b));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x9eb0ba), Color.Transparent);
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe5f4fc), factory.GetColor(0xc4e5f6));
            ct.Pressed.TopBackgroundHighlight = new LinearGradientColorTable();
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x98d1ef), factory.GetColor(0x68b3db));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable();
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe));
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xdbfdf9));
            ct.Pressed.Text = factory.GetColor(0);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3c7fb1));
            ct.Checked.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White));
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xebf5fb), factory.GetColor(0xe5f2fa));
            ct.Checked.TopBackgroundHighlight = new LinearGradientColorTable();
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcbe6f5), factory.GetColor(0xb9dcf0));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable();
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3c7fb1));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x60, Color.White));
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xebf5fb), factory.GetColor(0xe5f2fa));
            ct.Expanded.TopBackgroundHighlight = new LinearGradientColorTable();
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcbe6f5), factory.GetColor(0xb9dcf0));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable();
            ct.Expanded.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xbebebe));
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xdbfdf9));
            ct.Expanded.Text = factory.GetColor(0);
            SetBlackExpandColors(ct, factory);
            return ct;
        }

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlack(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x5c6672), factory.GetColor(0x5c6672)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd6e5f8), factory.GetColor(0xd6e5f8)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xedf6ff), factory.GetColor(0xbdd3eb)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xa0b7d2), factory.GetColor(0xf0f0f0)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0x8290a0), factory.GetColor(0x616c76)),
                TitleText = factory.GetColor(0xffffff)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlackExpanded(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x5c6672), factory.GetColor(0x5c6672)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd6e5f8), factory.GetColor(0xd6e5f8)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xedf6ff), factory.GetColor(0xcbe3fc)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb5d1ee), factory.GetColor(0xf0f0f0)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0x9bacc0), factory.GetColor(0x616c76)),
                TitleText = Color.Empty
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarBlackMouseOver(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x5c6672), factory.GetColor(0x5c6672)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd6e5f8), factory.GetColor(0xd6e5f8)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xedf6ff), factory.GetColor(0xcbe3fc)),
                BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb5d1ee), factory.GetColor(0xf0f0f0)),
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0x9bacc0), factory.GetColor(0x616c76)),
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
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0x799ee1), factory.GetColor(0x1e449f));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x57c6ef), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x84a9eb), factory.GetColor(0x1c667c));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0), factory.GetColor(0));
            table.Selected.Text = factory.GetColor(0xffffff);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x5b93ff), factory.GetColor(0xe3dc7));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x6fd4ff), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x84a9eb), factory.GetColor(0x2992aa));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0), factory.GetColor(0));
            table.SelectedMouseOver.Text = factory.GetColor(0xffffff);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x9098aa), factory.GetColor(0x3f588d));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x3c81ce), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xbfc4ce), factory.GetColor(0x566794));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0), factory.GetColor(0));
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
            c.BarBackground = factory.GetColor(0xfefeff);
            c.BarBackground2 = factory.GetColor(0xd4dbed);
            c.BarStripeColor = factory.GetColor(0x66707c);
            c.BarCaptionBackground = factory.GetColor(0x5c5c5c);
            c.BarCaptionBackground2 = factory.GetColor(0);
            c.BarCaptionInactiveBackground = factory.GetColor(0x626c88);
            c.BarCaptionInactiveBackground2 = factory.GetColor(0x393f4d);
            c.BarCaptionInactiveText = factory.GetColor(0xffffff);
            c.BarCaptionText = factory.GetColor(0xffffff);
            c.BarFloatingBorder = factory.GetColor(0x485057);
            c.BarPopupBackground = factory.GetColor(0xf2f2f2);
            c.BarPopupBorder = factory.GetColor(0x646464);
            c.ItemBackground = Color.Empty;
            c.ItemBackground2 = Color.Empty;
            c.ItemCheckedBackground = factory.GetColor(0xebf5fb);
            c.ItemCheckedBackground2 = factory.GetColor(0xcbe6f5);
            c.ItemCheckedBorder = factory.GetColor(0x3c7fb1);
            c.ItemCheckedText = factory.GetColor(0);
            c.ItemDisabledBackground = Color.Empty;
            c.ItemDisabledText = factory.GetColor(0x8d8d8d);
            c.ItemExpandedShadow = Color.Empty;
            c.ItemExpandedBackground = factory.GetColor(0xebf5fb);
            c.ItemExpandedBackground2 = factory.GetColor(0xcbe6f5);
            c.ItemExpandedText = factory.GetColor(0);
            c.ItemHotBackground = factory.GetColor(0xe5f3fa);
            c.ItemHotBackground2 = factory.GetColor(0xd0ecfc);
            c.ItemHotBorder = factory.GetColor(0x96dbfa);
            c.ItemHotText = factory.GetColor(0);
            c.ItemPressedBackground = factory.GetColor(0xe5f4fc);
            c.ItemPressedBackground2 = factory.GetColor(0x68b3db);
            c.ItemPressedBorder = factory.GetColor(0x2c628b);
            c.ItemPressedText = factory.GetColor(0);
            c.ItemSeparator = Color.FromArgb(0xe1, factory.GetColor(0x9199a4));
            c.ItemSeparatorShade = Color.FromArgb(180, factory.GetColor(0xffffff));
            c.ItemText = factory.GetColor(0);
            c.MenuBackground = factory.GetColor(0xf0f0f0);
            c.MenuBackground2 = Color.Empty;
            c.MenuBarBackground = factory.GetColor(0xe5eaf5);
            c.MenuBorder = factory.GetColor(0x646464);
            c.ItemExpandedBorder = c.MenuBorder;
            c.MenuSide = factory.GetColor(0xf1f1f1);
            c.MenuSide2 = Color.Empty;
            c.MenuUnusedBackground = c.MenuBackground;
            c.MenuUnusedSide = factory.GetColor(0xe5e5e5);
            c.MenuUnusedSide2 = Color.Empty;
            c.ItemDesignTimeBorder = Color.Black;
            c.BarDockedBorder = factory.GetColor(0x65707b);
            c.DockSiteBackColor = factory.GetColor(0xeef3fa);
            c.DockSiteBackColor2 = Color.Empty;
            c.CustomizeBackground = factory.GetColor(0x82aabf);
            c.CustomizeBackground2 = factory.GetColor(0x1e5e81);
            c.CustomizeText = factory.GetColor(0xffffff);
            c.PanelBackground = factory.GetColor(0xfefeff);
            c.PanelBackground2 = factory.GetColor(0xe5eaf5);
            c.PanelText = Color.Black;
            c.PanelBorder = factory.GetColor(0x646e79);
            c.ExplorerBarBackground = factory.GetColor(0xd4dbed);
            c.ExplorerBarBackground2 = factory.GetColor(0xe1e6f6);
            c.MdiSystemItemForeground = Color.LightGray;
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
            ribbonTabItemBlackDefault = Office2007ColorTableFactory.GetRibbonTabItemBlackGreen(factory);
            ribbonTabItemBlackDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Green);
            table.RibbonTabItemColors.Add(ribbonTabItemBlackDefault);
            ribbonTabItemBlackDefault = Office2007ColorTableFactory.GetRibbonTabItemBlackMagenta(factory);
            ribbonTabItemBlackDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Magenta);
            table.RibbonTabItemColors.Add(ribbonTabItemBlackDefault);
            ribbonTabItemBlackDefault = Office2007ColorTableFactory.GetRibbonTabItemBlackOrange(factory);
            ribbonTabItemBlackDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Orange);
            table.RibbonTabItemColors.Add(ribbonTabItemBlackDefault);
            table.RibbonControl = new Office2007RibbonColorTable();
            table.RibbonControl.TabsBackground = new LinearGradientColorTable(factory.GetColor(0x3c4251));
            table.RibbonControl.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x7a8295), factory.GetColor(0x646c89));
            table.RibbonControl.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x111216), factory.GetColor(0));
            table.RibbonControl.TabDividerBorder = factory.GetColor(0x646c89);
            table.RibbonControl.TabDividerBorderLight = factory.GetColor(0x222222);
            table.RibbonControl.PanelTopBackground = new LinearGradientColorTable(factory.GetColor(0xedf6ff), factory.GetColor(0xbdd3eb));
            table.RibbonControl.PanelBottomBackground = new LinearGradientColorTable(factory.GetColor(0xa0b7d2), factory.GetColor(0xf0f0f0));
            table.RibbonControl.StartButtonDefault = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonNormalVistaBlack.png");
            table.RibbonControl.StartButtonMouseOver = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonHotVistaBlack.png");
            table.RibbonControl.StartButtonPressed = BarFunctions.LoadBitmap("SystemImages.BlankStartButtonPressedVistaBlack.png");
            table.ItemGroup.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfefeff), factory.GetColor(0xe5eaf5));
            table.ItemGroup.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd4dbed), factory.GetColor(0xe1e6f6));
            table.ItemGroup.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xffffff));
            table.ItemGroup.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb2bdc7));
            table.ItemGroup.ItemGroupDividerDark = Color.FromArgb(0xc4, factory.GetColor(0xcecece));
            table.ItemGroup.ItemGroupDividerLight = Color.FromArgb(0x80, factory.GetColor(0xffffff));
            table.Bar.ToolbarTopBackground = new LinearGradientColorTable(factory.GetColor(0x5a6487), factory.GetColor(0x353a45));
            table.Bar.ToolbarBottomBackground = new LinearGradientColorTable(factory.GetColor(0xf0f14), factory.GetColor(0x4c5e8b));
            table.Bar.ToolbarBottomBorder = factory.GetColor(0xaab5d0);
            table.Bar.PopupToolbarBackground = new LinearGradientColorTable(factory.GetColor(0xfafafa), Color.Empty);
            table.Bar.PopupToolbarBorder = factory.GetColor(0x2f2f2f);
            table.Bar.StatusBarTopBorder = factory.GetColor(0x333333);
            table.Bar.StatusBarTopBorderLight = Color.Empty;
            table.Bar.StatusBarAltBackground.Clear();
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xa8abab), 0f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x5c6f79), 0.4f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x304b), 0.4f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x2c466b), 1f));
            table.ButtonItemColors.Clear();
            table.RibbonButtonItemColors.Clear();
            table.MenuButtonItemColors.Clear();
            Office2007ButtonItemColorTable menuItemBlue = GetMenuItemBlue(false, factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.ButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackOrangeWithBackground(factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            table.ButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackBlue(false, factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.ButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackBlueWithBackground(factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.ButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackMagenta(false, factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.ButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackMagentaWithBackground(factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.ButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackOrange(true, factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.RibbonButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackOrangeWithBackground(factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            table.RibbonButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackBlue(true, factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.RibbonButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackBlueWithBackground(factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.RibbonButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackMagenta(true, factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.RibbonButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetButtonItemBlackMagentaWithBackground(factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.RibbonButtonItemColors.Add(menuItemBlue);
            menuItemBlue = GetMenuItemBlue(true, factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.MenuButtonItemColors.Add(menuItemBlue);
            menuItemBlue = Office2007ColorTableFactory.GetButtonItemOffice2007WithBackground(factory);
            menuItemBlue.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Office2007WithBackground);
            table.ButtonItemColors.Add(menuItemBlue);
            table.ButtonItemColors.Add(ButtonItemStaticColorTables.CreateBlueOrbColorTable(factory));
            table.RibbonTabGroupColors.Clear();
            Office2007RibbonTabGroupColorTable ribbonTabGroupBlackDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlackDefault(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Default);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            ribbonTabGroupBlackDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlackMagenta(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Magenta);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            ribbonTabGroupBlackDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlackGreen(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Green);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            ribbonTabGroupBlackDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlackOrange(factory);
            ribbonTabGroupBlackDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Orange);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlackDefault);
            table.Menu.Background = new LinearGradientColorTable(factory.GetColor(0xf0f0f0), Color.Empty);
            table.Menu.Border = new LinearGradientColorTable(factory.GetColor(0x646464), Color.Empty);
            table.Menu.Side = new LinearGradientColorTable(factory.GetColor(0xf1f1f1), Color.Empty);
            table.Menu.SideBorder = new LinearGradientColorTable(factory.GetColor(0xe2e3e3), Color.Empty);
            table.Menu.SideBorderLight = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.Menu.SideUnused = new LinearGradientColorTable(factory.GetColor(0xe5e5e5), Color.Empty);
            table.Menu.FileBackgroundBlend.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x626c88), 0f), new BackgroundColorBlend(factory.GetColor(0x393f4d), 0.01f), new BackgroundColorBlend(factory.GetColor(0x393f4d), 1f) };
            table.Menu.FileBackgroundBlend.AddRange(items);
            table.Menu.FileContainerBorder = factory.GetColor(0x222222);
            table.Menu.FileContainerBorderLight = factory.GetColor(0x7a8295);
            table.Menu.FileColumnOneBackground = factory.GetColor(0xfafafa);
            table.Menu.FileColumnOneBorder = factory.GetColor(0xc5c5c5);
            table.Menu.FileColumnTwoBackground = factory.GetColor(0xe9eaee);
            table.Menu.FileBottomContainerBackgroundBlend.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x626c88), 0f), new BackgroundColorBlend(factory.GetColor(0x3f4756), 0.5f), new BackgroundColorBlend(factory.GetColor(0x151516), 0.5f), new BackgroundColorBlend(factory.GetColor(0x3c476f), 1f) };
            table.Menu.FileBottomContainerBackgroundBlend.AddRange(blendArray2);
            table.ComboBox.Default.Background = factory.GetColor(0xf2f2f2);
            int color = 0x8d93a0;
            table.ComboBox.Default.Border = factory.GetColor(color);
            table.ComboBox.Default.ExpandBackground = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderInner = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderOuter = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandText = factory.GetColor(0x7c7c7c);
            table.ComboBox.DefaultStandalone.Background = factory.GetColor(0xffffff);
            table.ComboBox.DefaultStandalone.Border = factory.GetColor(0x707070);
            table.ComboBox.DefaultStandalone.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xf2f2f2), factory.GetColor(0xcfcfcf), 90);
            table.ComboBox.DefaultStandalone.ExpandBorderInner = new LinearGradientColorTable();
            table.ComboBox.DefaultStandalone.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0x707070), Color.Empty, 90);
            table.ComboBox.DefaultStandalone.ExpandText = factory.GetColor(0);
            table.ComboBox.MouseOver.Background = factory.GetColor(0xffffff);
            table.ComboBox.MouseOver.Border = factory.GetColor(0x3c7fb1);
            table.ComboBox.MouseOver.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xeaf6fd), factory.GetColor(0xa7d9f5), 90);
            table.ComboBox.MouseOver.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xfafdfe));
            table.ComboBox.MouseOver.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0x3c7fb1), Color.Empty, 90);
            table.ComboBox.MouseOver.ExpandText = factory.GetColor(0);
            table.ComboBox.DroppedDown.Background = factory.GetColor(0xffffff);
            table.ComboBox.DroppedDown.Border = factory.GetColor(0x2c628b);
            table.ComboBox.DroppedDown.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xe5f4fc), factory.GetColor(0x68b3db), 90);
            table.ComboBox.DroppedDown.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0x9eb0ba), Color.Transparent, 90);
            table.ComboBox.DroppedDown.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0x2c628b), Color.Empty, 90);
            table.ComboBox.DroppedDown.ExpandText = factory.GetColor(0);
            table.DialogLauncher.Default.DialogLauncher = factory.GetColor(0x3c476f);
            table.DialogLauncher.Default.DialogLauncherShade = factory.GetColor(0xebebeb);
            table.DialogLauncher.MouseOver.DialogLauncher = factory.GetColor(0x3c476f);
            table.DialogLauncher.MouseOver.DialogLauncherShade = factory.GetColor(0xebebeb);
            table.DialogLauncher.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9f7fe), factory.GetColor(0xddf2fd));
            table.DialogLauncher.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x95bed5), factory.GetColor(0xb5e4ff));
            table.DialogLauncher.MouseOver.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White));
            table.DialogLauncher.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa5a5a5), factory.GetColor(0x959595));
            table.DialogLauncher.Pressed.DialogLauncher = factory.GetColor(0x3c476f);
            table.DialogLauncher.Pressed.DialogLauncherShade = factory.GetColor(0xebebeb);
            table.DialogLauncher.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe9f7fe), factory.GetColor(0xc5e9fb));
            table.DialogLauncher.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x649ebf), factory.GetColor(0x87d3ff));
            table.DialogLauncher.Pressed.InnerBorder = new LinearGradientColorTable(Color.FromArgb(0x80, Color.White));
            table.DialogLauncher.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa5a5a5), factory.GetColor(0x959595));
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
            Color[] borderColors = new Color[] { factory.GetColor(0x101111), factory.GetColor(0x222222), factory.GetColor(0x4b4b4b), factory.GetColor(0x3c4251), factory.GetColor(0x3c4251) };
            table.Form.Active.BorderColors = borderColors;
            table.Form.Inactive.BorderColors = new Color[] { factory.GetColor(0x101111), factory.GetColor(0x222222), factory.GetColor(0x4b4b4b), factory.GetColor(0x3c4251), factory.GetColor(0x3c4251) };
            table.Form.Active.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0x626c88), factory.GetColor(0x393f4d));
            table.Form.Active.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0x151516), factory.GetColor(0x3c476f));
            table.Form.Active.CaptionBottomBorder = new Color[] { factory.GetColor(0x646c89), factory.GetColor(0x222222) };
            table.Form.Active.CaptionText = factory.GetColor(0xffffff);
            table.Form.Active.CaptionTextExtra = factory.GetColor(0x14c2dc);
            table.Form.Inactive.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0x626c88), factory.GetColor(0x393f4d));
            table.Form.Inactive.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0x393f4d), factory.GetColor(0x393f4d));
            table.Form.Inactive.CaptionText = factory.GetColor(0xe1e1e1);
            table.Form.Inactive.CaptionTextExtra = factory.GetColor(0xe1e1e1);
            table.Form.BackColor = factory.GetColor(0xeef3fa);
            table.Form.TextColor = factory.GetColor(0);
            table.QuickAccessToolbar.Active.TopBackground = new LinearGradientColorTable(factory.GetColor(0x626c88), factory.GetColor(0x5a637c));
            table.QuickAccessToolbar.Active.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x5a637c), factory.GetColor(0x393f4d));
            table.QuickAccessToolbar.Active.OutterBorderColor = factory.GetColor(Color.FromArgb(0x20, Color.White));
            table.QuickAccessToolbar.Active.MiddleBorderColor = factory.GetColor(0x222222);
            table.QuickAccessToolbar.Active.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Inactive.TopBackground = new LinearGradientColorTable(factory.GetColor(0x626c88), factory.GetColor(0x5a637c));
            table.QuickAccessToolbar.Inactive.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x5a637c), factory.GetColor(0x393f4d));
            table.QuickAccessToolbar.Inactive.OutterBorderColor = Color.Transparent;
            table.QuickAccessToolbar.Inactive.MiddleBorderColor = factory.GetColor(0x222222);
            table.QuickAccessToolbar.Inactive.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.TopBackground = new LinearGradientColorTable();
            table.QuickAccessToolbar.Standalone.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfefeff), factory.GetColor(0xe5eaf5));
            table.QuickAccessToolbar.Standalone.OutterBorderColor = factory.GetColor(0x474e56);
            table.QuickAccessToolbar.Standalone.MiddleBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.InnerBorderColor = factory.GetColor(0xcbccce);
            table.QuickAccessToolbar.QatCustomizeMenuLabelBackground = factory.GetColor(0xd4dbed);
            table.QuickAccessToolbar.QatCustomizeMenuLabelText = factory.GetColor(0);
            table.QuickAccessToolbar.Active.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            table.QuickAccessToolbar.Inactive.GlassBorder = new LinearGradientColorTable(factory.GetColor(Color.FromArgb(0x84, Color.Black)), Color.FromArgb(80, Color.Black));
            table.TabControl.Default = new Office2007TabItemStateColorTable();
            table.TabControl.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf2f5fa), factory.GetColor(0xe5eaf5));
            table.TabControl.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcfd7eb), factory.GetColor(0xeceefc));
            table.TabControl.Default.InnerBorder = factory.GetColor(0xfcfdfd);
            table.TabControl.Default.OuterBorder = factory.GetColor(0x9196a2);
            table.TabControl.Default.Text = factory.GetColor(0);
            table.TabControl.MouseOver = new Office2007TabItemStateColorTable();
            table.TabControl.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xedf3fc), factory.GetColor(0xc6dcf7));
            table.TabControl.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x99c6ee), factory.GetColor(0xd9e9f9));
            table.TabControl.MouseOver.InnerBorder = factory.GetColor(0xfefeff);
            table.TabControl.MouseOver.OuterBorder = factory.GetColor(0x9196a2);
            table.TabControl.MouseOver.Text = factory.GetColor(0);
            table.TabControl.Selected = new Office2007TabItemStateColorTable();
            table.TabControl.Selected.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfbfdfe), factory.GetColor(0xe7f5fb));
            table.TabControl.Selected.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xcfe7fa), factory.GetColor(0xb9d1fa));
            table.TabControl.Selected.InnerBorder = factory.GetColor(0xfcfeff);
            table.TabControl.Selected.OuterBorder = factory.GetColor(0x9196a2);
            table.TabControl.Selected.Text = factory.GetColor(0);
            table.TabControl.TabBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xe3e8f4));
            table.TabControl.TabPanelBackground = new LinearGradientColorTable(factory.GetColor(0xffffff));
            table.TabControl.TabPanelBorder = factory.GetColor(color);
            Office2007CheckBoxColorTable checkBoxItem = table.CheckBoxItem;
            checkBoxItem.Default.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.Default.CheckBorder = factory.GetColor(0x616161);
            checkBoxItem.Default.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xa2acb9)), Color.FromArgb(0xa4, factory.GetColor(0xf6f6f6)));
            checkBoxItem.Default.CheckInnerBorder = factory.GetColor(0xa2acb9);
            checkBoxItem.Default.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f687d), Color.Empty);
            checkBoxItem.Default.Text = factory.GetColor(0);
            checkBoxItem.MouseOver.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.MouseOver.CheckBorder = factory.GetColor(0x616161);
            checkBoxItem.MouseOver.CheckInnerBackground = new LinearGradientColorTable(factory.GetColor(0xaee4ff), factory.GetColor(0xd0ecfc), 90);
            checkBoxItem.MouseOver.CheckInnerBorder = factory.GetColor(0xb3e4f9);
            checkBoxItem.MouseOver.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4f687d), Color.Empty);
            checkBoxItem.MouseOver.Text = factory.GetColor(0);
            checkBoxItem.Pressed.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xe5ecf7), Color.Empty);
            checkBoxItem.Pressed.CheckBorder = factory.GetColor(0x616161);
            checkBoxItem.Pressed.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0x68b3db)), Color.FromArgb(0xa4, factory.GetColor(0xe5f4fc)));
            checkBoxItem.Pressed.CheckInnerBorder = factory.GetColor(0x2c628b);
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
            gallery.GroupLabelBackground = factory.GetColor(0xd4dbed);
            gallery.GroupLabelText = factory.GetColor(0);
            gallery.GroupLabelBorder = factory.GetColor(0xc5c5c5);
            table.ListViewEx.Border = factory.GetColor(color);
            table.ListViewEx.ColumnBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xf1f2f4));
            table.ListViewEx.ColumnSeparator = factory.GetColor(0xd5d5d5);
            table.ListViewEx.ColumnForeColor = factory.GetColor(0);
            table.ListViewEx.SelectionBackground = new LinearGradientColorTable(factory.GetColor(0xf1f8fd), factory.GetColor(0xd5effc));
            table.ListViewEx.SelectionBorder = factory.GetColor(0x99defd);
            table.NavigationPane.ButtonBackground = new GradientColorTable();
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf9f9f9), 0f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdadadc), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xcacacc), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf4f4f6), 1f));
            table.SuperTooltip.BackgroundColors = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xedf6ff));
            table.SuperTooltip.TextColor = factory.GetColor(0);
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
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf1f8fd), 0.1f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x99defd), 0.9f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe7f5fd), 1f));
            slider.MouseOver.PartBorderColor = factory.GetColor(0x2d2d2d);
            slider.MouseOver.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.MouseOver.PartForeColor = factory.GetColor(0x676249);
            slider.MouseOver.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xfff4d4));
            slider.MouseOver.TrackLineColor = factory.GetColor(0x252525);
            slider.MouseOver.TrackLineLightColor = factory.GetColor(0xcccccc);
            slider.Pressed.LabelColor = factory.GetColor(0xffffff);
            slider.Pressed.SliderLabelColor = factory.GetColor(0);
            slider.Pressed.PartBackground = new GradientColorTable();
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe5f4fc), 0f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc4e5f6), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x98d1ef), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x68b1d8), 1f));
            slider.Pressed.PartBorderColor = factory.GetColor(0x2d2d2d);
            slider.Pressed.PartBorderLightColor = Color.FromArgb(0x1c, factory.GetColor(0xffffff));
            slider.Pressed.PartForeColor = factory.GetColor(0x675343);
            slider.Pressed.PartForeLightColor = Color.FromArgb(0x20, factory.GetColor(0xffdcbb));
            slider.Pressed.TrackLineColor = factory.GetColor(0x252525);
            slider.Pressed.TrackLineLightColor = factory.GetColor(0xcccccc);
            ColorBlendFactory factory2 = new ColorBlendFactory(ColorScheme.GetColor(0xcfcfcf));
            slider.Disabled.LabelColor = factory.GetColor(0x8d8d8d);
            slider.Default.SliderLabelColor = factory.GetColor(0x8d8d8d);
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
            table.DataGridView.RowSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xf6fbfd), factory.GetColor(0xd5effc));
            table.DataGridView.RowSelectedBorder = factory.GetColor(0x99defd);
            table.DataGridView.RowSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xe8f6fd), factory.GetColor(0xc4e8fa));
            table.DataGridView.RowSelectedMouseOverBorder = factory.GetColor(0xb6e6fb);
            table.DataGridView.RowMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf5fafd), factory.GetColor(0xe8f5fd));
            table.DataGridView.RowMouseOverBorder = factory.GetColor(0xd8f0fa);
            table.DataGridView.RowPressedBackground = new LinearGradientColorTable(factory.GetColor(0xbce4f9), factory.GetColor(0x8ad1f5));
            table.DataGridView.RowPressedBorder = factory.GetColor(0x4e91ae);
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
            ColorTableInitializer.InitOffice2007VistaGlass(table.AdvTree, factory);
            table.CrumbBarItemView = CrumbBar.GetCrumbBarVistaColorTable(factory);
            table.StyleClasses.Clear();
            ElementStyle fileMenuContainerStyle = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonGalleryContainerKey,
                BorderColor = factory.GetColor(0x5c6672),
                Border = eStyleBorderType.Solid,
                BorderWidth = 1,
                CornerDiameter = 2,
                CornerType = eCornerType.Rounded,
                BackColor = factory.GetColor(0xeaf4fe)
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
            fileMenuContainerStyle = Office2007ColorTableFactory.GetRibbonClientPanelStyle(factory, eOffice2007ColorScheme.Black);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetListViewBorderStyle(table.ListViewEx);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = GetStatusBarAltStyle(table.Bar);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeStyle(factory.GetColor(color), Color.Empty);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnsHeaderStyle(factory.GetColor(0xf8f8f8), factory.GetColor(0xdedede), factory.GetColor(0xb6b6b6));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeNodesColumnsHeaderStyle(factory.GetColor(0xf8f8f8), factory.GetColor(0xdedede), factory.GetColor(0xb6b6b6));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnStyle(factory.GetColor(0));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetCrumbBarBackgroundStyle(factory.GetColor(Color.White), factory.GetColor("FF333333"), factory.GetColor("FF252525"));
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
            table.SideBar.Background = new LinearGradientColorTable(factory.GetColor(Color.White));
            table.SideBar.Border = factory.GetColor(color);
            table.SideBar.SideBarPanelItemText = factory.GetColor(Color.Black);
            table.SideBar.SideBarPanelItemDefault = new GradientColorTable();
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf8f8f9), 0f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdfe2e4), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc7cbd1), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdbdee2), 1f));
            table.SideBar.SideBarPanelItemExpanded = new GradientColorTable();
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe3f7ff), 0f));
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe3f7ff), 0.4f));
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xbdedff), 0.4f));
            table.SideBar.SideBarPanelItemExpanded.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xb7e7fb), 1f));
            table.SideBar.SideBarPanelItemMouseOver = new GradientColorTable();
            table.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe5f3fa), 0f));
            table.SideBar.SideBarPanelItemMouseOver.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xd0ecfc), 1f));
            table.SideBar.SideBarPanelItemPressed = new GradientColorTable();
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe5f4fc), 0f));
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc4e5f6), 0.4f));
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x98d1ef), 0.4f));
            table.SideBar.SideBarPanelItemPressed.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x68b3db), 1f));
            table.WarningBox.BackColor = factory.GetColor(Color.FromArgb(0x40, 0x40, 0x40));
            table.WarningBox.WarningBorderColor = factory.GetColor(Color.FromArgb(0x56, 0x56, 0x56));
            table.WarningBox.WarningBackColor1 = factory.GetColor(Color.FromArgb(0xff, 0xff, 0xff));
            table.WarningBox.WarningBackColor2 = factory.GetColor(Color.FromArgb(0xea, 0xea, 0xea));
            ColorDef[] defArray = new ColorDef[] { new ColorDef(factory.GetColor(0x9199a4)), new ColorDef(factory.GetColor(0)) };
            Color[] colors = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] cPositions = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray[2] = new ColorDef(colors, cPositions, 90f);
            defArray[3] = new ColorDef(factory.GetColor(0xb0b6be));
            defArray[4] = new ColorDef(factory.GetColor(0xffffff));
            defArray[5] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray[6] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray[7] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray[8] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray[9] = new ColorDef(factory.GetColor(0x4c535c));
            defArray[10] = new ColorDef(factory.GetColor(0x6197b1));
            Color[] colorArray5 = new Color[] { factory.GetColor(0xbcd2de), factory.GetColor(0x90b6c8) };
            float[] numArray = new float[2];
            numArray[1] = 1f;
            defArray[11] = new ColorDef(colorArray5, numArray, 90f);
            defArray[12] = new ColorDef(factory.GetColor(0));
            defArray[13] = new ColorDef(factory.GetColor(0x90b6c8));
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
            ColorDef[] defArray3 = new ColorDef[] { new ColorDef(factory.GetColor(0x6197b1)) };
            Color[] colorArray9 = new Color[] { factory.GetColor(0xe5eef2), factory.GetColor(0xd8e5eb), factory.GetColor(0xc3d7e1), factory.GetColor(0xd2e2e9) };
            float[] singleArray5 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[1] = new ColorDef(colorArray9, singleArray5);
            defArray3[2] = new ColorDef(factory.GetColor(0x446a96));
            defArray3[3] = new ColorDef(factory.GetColor(0x6197b1));
            Color[] colorArray10 = new Color[] { factory.GetColor(0xe5eef2), factory.GetColor(0xd8e5eb), factory.GetColor(0xc3d7e1), factory.GetColor(0xd2e2e9) };
            float[] singleArray6 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[4] = new ColorDef(colorArray10, singleArray6, 0f);
            defArray3[5] = new ColorDef(factory.GetColor(0));
            defArray3[6] = new ColorDef(factory.GetColor(0x446a7c));
            Color[] colorArray11 = new Color[] { factory.GetColor(0xe5eef2), factory.GetColor(0xd8e5eb), factory.GetColor(0xc3d7e1), factory.GetColor(0xd2e2e9) };
            float[] singleArray7 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[7] = new ColorDef(colorArray11, singleArray7);
            defArray3[8] = new ColorDef(factory.GetColor(0));
            defArray3[9] = new ColorDef(factory.GetColor(0x6197b1));
            defArray3[10] = new ColorDef(factory.GetColor(0xe7eff3));
            defArray3[11] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[12] = new ColorDef(factory.GetColor(0xa8c5d4));
            defArray3[13] = new ColorDef(factory.GetColor(0x6197b1));
            Color[] colorArray12 = new Color[] { factory.GetColor(0xbcd2de), factory.GetColor(0x90b6c8) };
            float[] numArray2 = new float[2];
            numArray2[1] = 1f;
            defArray3[14] = new ColorDef(colorArray12, numArray2, 90f);
            defArray3[15] = new ColorDef(factory.GetColor(0));
            defArray3[0x10] = new ColorDef(factory.GetColor(0x90b6c8));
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
            table.SuperTab.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xe3e8f4));
            table.SuperTab.InnerBorder = factory.GetColor(0xfcfeff);
            table.SuperTab.OuterBorder = factory.GetColor(0x9196a2);
            table.SuperTab.ControlBoxDefault.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxMouseOver.Background = factory.GetColor(0xffe7a2);
            table.SuperTab.ControlBoxMouseOver.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxPressed.Background = factory.GetColor(0xfb8c3c);
            table.SuperTab.ControlBoxPressed.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            table.SuperTab.InsertMarker = factory.GetColor(0xff, 0x80);
            Color[] colorArray21 = new Color[] { factory.GetColor(0xf2f5fa), factory.GetColor(0xe5eaf5), factory.GetColor(0xcfd7eb), factory.GetColor(0xeceefc) };
            float[] positions = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.Normal.Background = new SuperTabLinearGradientColorTable(colorArray21, positions);
            table.SuperTabItem.Default.Normal.InnerBorder = factory.GetColor(0xfcfdfd);
            table.SuperTabItem.Default.Normal.OuterBorder = factory.GetColor(0x9196a2);
            table.SuperTabItem.Default.Normal.Text = factory.GetColor(0);
            table.SuperTabItem.Default.Normal.CloseMarker = factory.GetColor(0x406f9f);
            table.SuperTabItem.Default.Disabled.Text = factory.GetColor(0x8d8d8d);
            table.SuperTabItem.Default.Disabled.Background.AdaptiveGradient = false;
            table.SuperTabItem.Default.Disabled.CloseMarker = factory.GetColor(0x8d8d8d);
            Color[] colorArray22 = new Color[] { factory.GetColor(0xfbfdfe), factory.GetColor(0xe7f5fb), factory.GetColor(0xcfe7fa), factory.GetColor(0xb9d1fa) };
            float[] singleArray10 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.Selected.Background = new SuperTabLinearGradientColorTable(colorArray22, singleArray10);
            table.SuperTabItem.Default.Selected.InnerBorder = factory.GetColor(0xfcfeff);
            table.SuperTabItem.Default.Selected.OuterBorder = factory.GetColor(0x9196a2);
            table.SuperTabItem.Default.Selected.Text = factory.GetColor(0);
            table.SuperTabItem.Default.Selected.CloseMarker = factory.GetColor(0x406f9f);
            Color[] colorArray23 = new Color[] { factory.GetColor(0xedf3fc), factory.GetColor(0xc6dcf7), factory.GetColor(0x99c6ee), factory.GetColor(0xd9e9f9) };
            float[] singleArray11 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(colorArray23, singleArray11);
            table.SuperTabItem.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xfefeff);
            table.SuperTabItem.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0x9196a2);
            table.SuperTabItem.Default.SelectedMouseOver.Text = factory.GetColor(0);
            table.SuperTabItem.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x406f9f);
            Color[] colorArray24 = new Color[] { factory.GetColor(0xedf3fc), factory.GetColor(0xc6dcf7), factory.GetColor(0x99c6ee), factory.GetColor(0xd9e9f9) };
            float[] singleArray12 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colorArray24, singleArray12);
            table.SuperTabItem.Default.MouseOver.InnerBorder = factory.GetColor(0xfefeff);
            table.SuperTabItem.Default.MouseOver.OuterBorder = factory.GetColor(0x9196a2);
            table.SuperTabItem.Default.MouseOver.Text = factory.GetColor(0);
            table.SuperTabItem.Default.MouseOver.CloseMarker = factory.GetColor(0x406f9f);
            table.SuperTabItem.Left = table.SuperTabItem.Default;
            table.SuperTabItem.Bottom = table.SuperTabItem.Default;
            table.SuperTabItem.Right = table.SuperTabItem.Default;
            table.SuperTabPanel.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff));
            table.SuperTabPanel.Default.InnerBorder = factory.GetColor(0xfcfeff);
            table.SuperTabPanel.Default.OuterBorder = factory.GetColor(color);
            table.SuperTabPanel.Left = table.SuperTabPanel.Default;
            table.SuperTabPanel.Bottom = table.SuperTabPanel.Default;
            table.SuperTabPanel.Right = table.SuperTabPanel.Default;
            SuperTabStyleColorFactory.GetOffice2007BackstageVistaGlassColorTable(table.Backstage, factory);
            SuperTabStyleColorFactory.GetOffice2007BackstageVistaGlassItemColorTable(table.BackstageItem, factory);
            SuperTabStyleColorFactory.GetOffice2007BackstageVistaGlassPanelColorTable(table.BackstagePanel, factory);
            SwitchButtonColorTable table9 = new SwitchButtonColorTable {
                BorderColor = factory.GetColor(color),
                OffBackColor = factory.GetColor(0xd5e5f5),
                OffTextColor = factory.GetColor(0),
                OnBackColor = factory.GetColor(0x92d050),
                OnTextColor = factory.GetColor(0),
                SwitchBackColor = factory.GetColor(0xa2b9d3),
                SwitchBorderColor = factory.GetColor(0x5c6672),
                TextColor = factory.GetColor(0)
            };
            table.SwitchButton = new SwitchButtonColors();
            table.SwitchButton.Default = table9;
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
            table.RadialMenu.RadialMenuBorder = factory.GetColor(0x5a6487);
            table.RadialMenu.RadialMenuButtonBackground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuButtonBorder = factory.GetColor(0x5a6487);
            table.RadialMenu.RadialMenuExpandForeground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuInactiveBorder = Color.FromArgb(0x80, table.RadialMenu.RadialMenuBorder);
            table.RadialMenu.RadialMenuItemForeground = factory.GetColor(0x5a6487);
            table.RadialMenu.RadialMenuItemMouseOverBackground = Color.FromArgb(0x48, table.RadialMenu.RadialMenuItemForeground);
            table.RadialMenu.RadialMenuItemMouseOverForeground = factory.GetColor(0x5a6487);
            table.RadialMenu.RadialMenuMouseOverBorder = Color.FromArgb(200, table.RadialMenu.RadialMenuBorder);
            Color[] backColors = new Color[] { factory.GetColor(0xffffff), factory.GetColor(0xdbdbdb), factory.GetColor(0xdbdbdb), factory.GetColor(0xcdcfd2) };
            float[] backColorsPositions = new float[] { 0f, 0.5f, 0.5f, 1f };
            Color[] colorArray26 = new Color[] { factory.GetColor(0x8d949d) };
            table.StepItem.Default = new OfficeStepItemStateColorTable(backColors, 90, backColorsPositions, factory.GetColor(0), colorArray26);
            Color[] colorArray27 = new Color[] { factory.GetColor(0xd8f577), factory.GetColor(0x75c300), factory.GetColor(0x75c300), factory.GetColor(0xa9e923) };
            float[] singleArray14 = new float[] { 0f, 0.6f, 0.6f, 1f };
            table.StepItem.Progress = new OfficeStepItemStateColorTable(colorArray27, 90, singleArray14, Color.Empty, new Color[0]);
            Color[] colorArray28 = new Color[] { factory.GetColor(0xe9f7fe), factory.GetColor(0xddf2fd), factory.GetColor(0x95bed5), factory.GetColor(0xb5e4ff) };
            float[] singleArray15 = new float[] { 0f, 0.5f, 0.5f, 1f };
            Color[] colorArray29 = new Color[] { factory.GetColor(0x959595), factory.GetColor(Color.FromArgb(0x80, Color.White)) };
            table.StepItem.MouseOver = new OfficeStepItemStateColorTable(colorArray28, 90, singleArray15, factory.GetColor(0), colorArray29);
            borderColors = new Color[] { factory.GetColor(0xe9f7fe), factory.GetColor(0xc5e9fb), factory.GetColor(0x649ebf), factory.GetColor(0x87d3ff) };
            Color[] colorArray1 = borderColors;
            float[] singleArray16 = new float[] { 0f, 0.5f, 0.5f, 1f };
            borderColors = new Color[] { factory.GetColor(0x959595), factory.GetColor(Color.FromArgb(0x80, Color.White)) };
            table.StepItem.Pressed = new OfficeStepItemStateColorTable(colorArray1, 90, singleArray16, factory.GetColor(0), borderColors);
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

