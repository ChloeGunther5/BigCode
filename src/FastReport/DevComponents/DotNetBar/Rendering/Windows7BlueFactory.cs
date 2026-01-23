namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class Windows7BlueFactory
    {
        public static Office2007ButtonItemColorTable GetButtonItemBlueOrange(ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0x254264);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xffb700), factory.GetColor(0xffb700));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfef9f4), factory.GetColor(0xfffee8));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfdecdb), factory.GetColor(0xfddeb8));
            ct.MouseOver.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffce68), factory.GetColor(0xffde8d));
            ct.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfffd9c), Color.Transparent);
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xffb700), Color.Empty);
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfee9ba), Color.Empty);
            ct.MouseOver.Text = factory.GetColor(0x254264);
            ct.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            ct.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadbdd2));
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc2923b), factory.GetColor(0xc2b359));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd4c0ac), Color.Transparent);
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe4caae), factory.GetColor(0xedc78d));
            ct.Pressed.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xefbc61), factory.GetColor(0xeed084));
            ct.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xeff1bd), Color.Transparent);
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xc2a14d), Color.Empty);
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xd6b36f), Color.Empty);
            ct.Pressed.Text = factory.GetColor(0x254264);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc2923b), factory.GetColor(0xc2b14f));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe2c9ae), Color.Transparent);
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf4d4b1), factory.GetColor(0xfdd08d));
            ct.Checked.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffc45e), factory.GetColor(0xfde894));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xffffc5), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0x254264);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc2923b), factory.GetColor(0xc2b14f));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe2c9ae), Color.Transparent);
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf4d4b1), factory.GetColor(0xfdd08d));
            ct.Expanded.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffc45e), factory.GetColor(0xfde894));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xffffc5), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Expanded.Text = factory.GetColor(0x254264);
            SetBlueExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueOrangeWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlueOrange = GetButtonItemBlueOrange(factory);
            buttonItemBlueOrange.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf9fcfd), factory.GetColor(0xe1edf9));
            buttonItemBlueOrange.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd5e1f2), factory.GetColor(0xd6e5f6));
            buttonItemBlueOrange.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x8d9fb7), Color.Empty);
            buttonItemBlueOrange.Default.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.MouseOverSplitInactive = buttonItemBlueOrange.Default;
            buttonItemBlueOrange.Disabled = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.Disabled.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf5f5f5), factory.GetColor(0xececec));
            buttonItemBlueOrange.Disabled.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xe5e5e5), factory.GetColor(0xe7e7e7));
            buttonItemBlueOrange.Disabled.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbcbcbc), Color.Empty);
            buttonItemBlueOrange.Disabled.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Disabled.Text = factory.GetColor(0x8d8d8d);
            return buttonItemBlueOrange;
        }

        public static ElementStyle GetFileMenuContainerStyle(Office2007ColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonFileMenuContainerKey
            };
            Office2007MenuColorTable menu = table.Menu;
            style.PaddingBottom = 0;
            style.PaddingLeft = 0;
            style.PaddingRight = 0;
            style.PaddingTop = 0x16;
            style.Border = eStyleBorderType.Solid;
            style.CornerType = eCornerType.Rounded;
            style.BorderWidth = 1;
            style.BorderColor = Color.Transparent;
            style.CornerDiameter = 3;
            BackgroundColorBlend[] array = new BackgroundColorBlend[menu.FileBackgroundBlend.Count];
            menu.FileBackgroundBlend.CopyTo(array);
            style.BackColorBlend.Clear();
            style.BackColorBlend.AddRange(array);
            style.BackColorGradientAngle = 90;
            return style;
        }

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
            style.MarginTop = 0;
            style.MarginRight = 2;
            style.PaddingTop = 1;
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

        public static Office2007RibbonBarStateColorTable GetRibbonBar(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9db2c9), factory.GetColor(0xa5b8d0)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(160, 0xffffff)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xf7fbff), factory.GetColor(0xdce7f5)),
                BottomBackground = null,
                TitleBackground = null,
                TitleText = factory.GetColor(0x738399)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarMouseOver(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 15f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9cb1c7), factory.GetColor(0xa4b7cf)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf6f9fe), factory.GetColor(0xebf0f9)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xf5f6fb), factory.GetColor(0xdce7f5)),
                BottomBackground = null,
                TitleBackground = new LinearGradientColorTable(factory.GetColor(0xe7f9fc), Color.Transparent),
                TitleText = factory.GetColor(0x738399)
            };

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueDefault(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x254264) },
                CornerSize = 2,
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xfdfeff), factory.GetColor(0xf7fbff));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfdfeff), factory.GetColor(0xfcfeff));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbac9db), factory.GetColor(0xbac9db));
            table.Selected.Text = factory.GetColor(0x254264);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfffefe), factory.GetColor(0xfffafc));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffefe), factory.GetColor(0xfffdfd));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xffb700), factory.GetColor(0xffa84e));
            table.SelectedMouseOver.Text = factory.GetColor(0x254264);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xe9f0f7), factory.GetColor(0xe9eff8));
            table.MouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffefc), factory.GetColor(0xf2f5f9));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xffb700), factory.GetColor(0xdec067));
            table.MouseOver.Text = factory.GetColor(0x254264);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueGreen(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x254264) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xe4f3e0), factory.GetColor(0xe4f2df));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd5ead3), factory.GetColor(0xb8deb1));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb9c1b7), factory.GetColor(0xbfc1be));
            table.Selected.Text = factory.GetColor(0x254264);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xe4f3e0), factory.GetColor(0xe4f2df));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd5ead3), factory.GetColor(0xb8deb1));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb9c1b7), factory.GetColor(0xbfc1be));
            table.SelectedMouseOver.Text = factory.GetColor(0x254264);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xb3dee3), factory.GetColor(0x8ade9f));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xdeecff), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe2efff), factory.GetColor(0xc7dfff));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1c8d1), factory.GetColor(0xc0c7d0));
            table.MouseOver.Text = factory.GetColor(0x254264);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueMagenta(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x254264) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xd4c8e2), factory.GetColor(0xece7f2));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xcdc2df));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbebac1), factory.GetColor(0xc0bfc1));
            table.Selected.Text = factory.GetColor(0x254264);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xd4c8e2), factory.GetColor(0xece7f2));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xece7f3), factory.GetColor(0xcdc2df));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbebac1), factory.GetColor(0xc0bfc1));
            table.SelectedMouseOver.Text = factory.GetColor(0x254264);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xc4d5f8), factory.GetColor(0xc2bce8));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xdeecff), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe0eeff), factory.GetColor(0xc7dfff));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1c8d1), factory.GetColor(0xc0c7d0));
            table.MouseOver.Text = factory.GetColor(0x254264);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueOrange(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { Text = factory.GetColor(0x254264) },
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xfff59f), factory.GetColor(0xfffad5));
            table.Selected.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x40, Color.White), Color.Transparent);
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffbd6), factory.GetColor(0xfdf28c));
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xcac7ac), factory.GetColor(0xc2c2c2));
            table.Selected.Text = factory.GetColor(0x254264);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xfff59f), factory.GetColor(0xfffad5));
            table.SelectedMouseOver.BackgroundHighlight = new LinearGradientColorTable(Color.FromArgb(0x20, Color.White), Color.Transparent);
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffbd6), factory.GetColor(0xfdf28c));
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xcac7ac), factory.GetColor(0xc2c2c2));
            table.SelectedMouseOver.Text = factory.GetColor(0x254264);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xcfe0e1), factory.GetColor(0xe9e799));
            table.MouseOver.BackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xcbe2ff), Color.Transparent);
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xe2efff), factory.GetColor(0xc7dfff));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1c8d1), factory.GetColor(0xc0c7d0));
            table.MouseOver.Text = factory.GetColor(0x254264);
            return table;
        }

        public static ElementStyle GetTwoColumnMenuContainerStyle(Office2007ColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonFileMenuTwoColumnContainerKey,
                BorderBottom = eStyleBorderType.Double,
                BorderBottomWidth = 0,
                BorderColor = table.Menu.FileContainerBorder,
                BorderLeft = eStyleBorderType.None,
                BorderLeftWidth = 0,
                BorderRight = eStyleBorderType.None,
                BorderRightWidth = 0,
                BorderTop = eStyleBorderType.Solid,
                BorderTopWidth = 1
            };
            style.BorderBottom = eStyleBorderType.Solid;
            style.BorderBottomWidth = 1;
            style.PaddingBottom = 0;
            style.PaddingLeft = 0;
            style.PaddingRight = 0;
            style.PaddingTop = 0;
            return style;
        }

        public static void InitializeBlueColorTable(Office2007ColorTable table, ColorFactory factory)
        {
            table.RibbonControl.StartButtonDefault = BarFunctions.LoadBitmap("SystemImages.BlankWin7NormalBlue.png");
            table.RibbonControl.StartButtonMouseOver = BarFunctions.LoadBitmap("SystemImages.BlankWin7HotBlue.png");
            table.RibbonControl.StartButtonPressed = BarFunctions.LoadBitmap("SystemImages.BlankWin7PressedBlue.png");
            table.RibbonControl.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xbac9db), factory.GetColor(0x9faec2));
            table.RibbonControl.InnerBorder = null;
            table.RibbonControl.TabsBackground = new LinearGradientColorTable(factory.GetColor(0xdfe9f5), Color.Empty);
            table.RibbonControl.TabDividerBorder = factory.GetColor(0xa7bad1);
            table.RibbonControl.TabDividerBorderLight = factory.GetColor(0xf4f8fd);
            table.RibbonControl.CornerSize = 1;
            table.RibbonControl.PanelTopBackgroundHeight = 0f;
            table.RibbonControl.PanelTopBackground = new LinearGradientColorTable(factory.GetColor(0xf7fbff), factory.GetColor(0xdce7f5));
            table.RibbonControl.PanelBottomBackground = null;
            table.ItemGroup.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xaebdd0), factory.GetColor(0xb0c0d5));
            table.ItemGroup.InnerBorder = LinearGradientColorTable.Empty;
            table.ItemGroup.TopBackground = LinearGradientColorTable.Empty;
            table.ItemGroup.BottomBackground = LinearGradientColorTable.Empty;
            table.ItemGroup.ItemGroupDividerDark = Color.Empty;
            table.ItemGroup.ItemGroupDividerLight = Color.Empty;
            table.RibbonBar.Default = GetRibbonBar(factory);
            table.RibbonBar.MouseOver = GetRibbonBar(factory);
            table.RibbonBar.Expanded = Office2007ColorTableFactory.GetRibbonBarBlueExpanded(factory);
            table.RibbonButtonItemColors.Clear();
            table.ButtonItemColors.Clear();
            table.MenuButtonItemColors.Clear();
            Office2007ButtonItemColorTable buttonItemBlueOrange = GetButtonItemBlueOrange(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = GetButtonItemBlueOrangeWithBackground(factory);
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueBlue(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadbdd2));
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueBlueWithBackground(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadbdd2));
            buttonItemBlueOrange.MouseOverSplitInactive = buttonItemBlueOrange.Default;
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueMagenta(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadbdd2));
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueMagentaWithBackground(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadbdd2));
            buttonItemBlueOrange.MouseOverSplitInactive = buttonItemBlueOrange.Default;
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemOffice2007WithBackground(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xadbdd2));
            buttonItemBlueOrange.MouseOverSplitInactive = buttonItemBlueOrange.Default;
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Office2007WithBackground);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            table.ButtonItemColors.Add(ButtonItemStaticColorTables.CreateBlueOrbColorTable(factory));
            table.RibbonTabItemColors.Clear();
            Office2007RibbonTabItemColorTable ribbonTabItemBlueDefault = GetRibbonTabItemBlueDefault(factory);
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Default);
            table.RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            ribbonTabItemBlueDefault = GetRibbonTabItemBlueMagenta(factory);
            ribbonTabItemBlueDefault.CornerSize = 2;
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Magenta);
            table.RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            ribbonTabItemBlueDefault = GetRibbonTabItemBlueGreen(factory);
            ribbonTabItemBlueDefault.CornerSize = 2;
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Green);
            table.RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            ribbonTabItemBlueDefault = GetRibbonTabItemBlueOrange(factory);
            ribbonTabItemBlueDefault.CornerSize = 2;
            ribbonTabItemBlueDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Orange);
            table.RibbonTabItemColors.Add(ribbonTabItemBlueDefault);
            table.RibbonTabGroupColors.Clear();
            Office2007RibbonTabGroupColorTable ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueDefault(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Default);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueMagenta(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Magenta);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueGreen(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Green);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            ribbonTabGroupBlueDefault = Office2007ColorTableFactory.GetRibbonTabGroupBlueOrange(factory);
            ribbonTabGroupBlueDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Orange);
            table.RibbonTabGroupColors.Add(ribbonTabGroupBlueDefault);
            table.Bar.ToolbarTopBackground = new LinearGradientColorTable(factory.GetColor(0xfcfeff), factory.GetColor(0xe8f1fb));
            table.Bar.ToolbarBottomBackground = new LinearGradientColorTable(factory.GetColor(0xdce6f4), factory.GetColor(0xdde9f7));
            table.Bar.ToolbarBottomBorder = factory.GetColor(0xa0afc3);
            table.Bar.PopupToolbarBackground = new LinearGradientColorTable(factory.GetColor(0xfcfcfc), Color.Empty);
            int color = 0x8492a6;
            table.Bar.PopupToolbarBorder = factory.GetColor(color);
            table.Bar.StatusBarTopBorder = factory.GetColor(0xa0afc3);
            table.Bar.StatusBarTopBorderLight = factory.GetColor(Color.FromArgb(0x94, Color.White));
            table.Bar.StatusBarAltBackground.Clear();
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xf7fbff), 0f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0xdce7f5), 1f));
            table.Menu.Background = new LinearGradientColorTable(factory.GetColor(0xfcfcfc), Color.Empty);
            table.Menu.Border = new LinearGradientColorTable(factory.GetColor(color), Color.Empty);
            table.Menu.Side = new LinearGradientColorTable(factory.GetColor(0xf3f7fb), Color.Empty);
            table.Menu.SideBorder = new LinearGradientColorTable(factory.GetColor(0xcfdbeb), Color.Empty);
            table.Menu.SideBorderLight = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.Menu.SideUnused = new LinearGradientColorTable(factory.GetColor(0xe5e5e5), Color.Empty);
            table.Menu.FileBackgroundBlend.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xfcfeff), 0f), new BackgroundColorBlend(factory.GetColor(0xe8f1fb), 10f), new BackgroundColorBlend(factory.GetColor(0xdce6f4), 10f), new BackgroundColorBlend(factory.GetColor(0xdde9f7), 1f) };
            table.Menu.FileBackgroundBlend.AddRange(items);
            table.Menu.FileContainerBorder = factory.GetColor(0xabb8c9);
            table.Menu.FileContainerBorderLight = Color.Transparent;
            table.Menu.FileColumnOneBackground = factory.GetColor(0xfcfcfc);
            table.Menu.FileColumnOneBorder = factory.GetColor(0xcfdbeb);
            table.Menu.FileColumnTwoBackground = factory.GetColor(0xeff5fa);
            table.Menu.FileBottomContainerBackgroundBlend.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xfafdff), 0f), new BackgroundColorBlend(factory.GetColor(0xe2eaf9), 1f) };
            table.Menu.FileBottomContainerBackgroundBlend.AddRange(blendArray2);
            table.ComboBox.Default.Background = factory.GetColor(0xf3f7fc);
            table.ComboBox.Default.Border = factory.GetColor(0xaabbd2);
            table.ComboBox.Default.ExpandBackground = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderInner = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderOuter = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandText = factory.GetColor(0x4c607a);
            table.ComboBox.DefaultStandalone.Background = factory.GetColor(0xffffff);
            table.ComboBox.DefaultStandalone.Border = factory.GetColor(0x9faec2);
            table.ComboBox.DefaultStandalone.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xe9f0f7), factory.GetColor(0xd7e1ef), 90);
            table.ComboBox.DefaultStandalone.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xf4f6fa));
            table.ComboBox.DefaultStandalone.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xb6c4d7), Color.Empty, 90);
            table.ComboBox.DefaultStandalone.ExpandText = factory.GetColor(0x4c607a);
            table.ComboBox.MouseOver.Background = factory.GetColor(0xffffff);
            table.ComboBox.MouseOver.Border = factory.GetColor(0x9faec2);
            table.ComboBox.MouseOver.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xfde8d1), factory.GetColor(0xffd168), 90);
            table.ComboBox.MouseOver.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xfffffb), factory.GetColor(0xfffcf3), 90);
            table.ComboBox.MouseOver.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xffbf13), Color.Empty, 90);
            table.ComboBox.MouseOver.ExpandText = factory.GetColor(0x4c607a);
            table.ComboBox.DroppedDown.Background = factory.GetColor(0xffffff);
            table.ComboBox.DroppedDown.Border = factory.GetColor(0x9faec2);
            table.ComboBox.DroppedDown.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xe4c9a7), factory.GetColor(0xefbc61), 90);
            table.ComboBox.DroppedDown.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xd4c0a9), factory.GetColor(0xeff1b9), 90);
            table.ComboBox.DroppedDown.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xc2923b), Color.Empty, 90);
            table.ComboBox.DroppedDown.ExpandText = factory.GetColor(0x4c607a);
            table.DialogLauncher.Default.DialogLauncher = factory.GetColor(0x6b737d);
            table.DialogLauncher.Default.DialogLauncherShade = factory.GetColor(0xac, 0xffffff);
            table.DialogLauncher.MouseOver.DialogLauncher = factory.GetColor(0x6b737d);
            table.DialogLauncher.MouseOver.DialogLauncherShade = Color.FromArgb(0xc0, factory.GetColor(0xffffff));
            table.DialogLauncher.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfdeede), factory.GetColor(0xfde0bd));
            table.DialogLauncher.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd26f), factory.GetColor(0xfff599));
            table.DialogLauncher.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfef9f3), factory.GetColor(0xfffff3));
            table.DialogLauncher.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xffb700), Color.Empty);
            table.DialogLauncher.Pressed.DialogLauncher = factory.GetColor(0x6b737d);
            table.DialogLauncher.Pressed.DialogLauncherShade = Color.FromArgb(0x80, factory.GetColor(0xffffff));
            table.DialogLauncher.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe4c8a5), factory.GetColor(0xedc891));
            table.DialogLauncher.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xeebc62), factory.GetColor(0xeee48b));
            table.DialogLauncher.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd4bfa8), factory.GetColor(0xeff1c2));
            table.DialogLauncher.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc2923b), factory.GetColor(0xc2b462));
            table.SystemButton.Default = new Office2007SystemButtonStateColorTable();
            table.SystemButton.Default.Foreground = new LinearGradientColorTable(factory.GetColor(0x798da7), factory.GetColor(0x8ba7cc));
            table.SystemButton.Default.LightShade = factory.GetColor(0xf8f9fa);
            table.SystemButton.Default.DarkShade = factory.GetColor(0x656565);
            table.SystemButton.MouseOver = new Office2007SystemButtonStateColorTable();
            table.SystemButton.MouseOver.Foreground = new LinearGradientColorTable(factory.GetColor(0x798da7), factory.GetColor(0x8ba7cc));
            table.SystemButton.MouseOver.LightShade = factory.GetColor(0xf8f9fa);
            table.SystemButton.MouseOver.DarkShade = factory.GetColor(0x656565);
            table.SystemButton.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf5f8fe), factory.GetColor(0xeaf2ff));
            table.SystemButton.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd2e4fe), factory.GetColor(0xd1e2fb));
            table.SystemButton.MouseOver.TopHighlight = new LinearGradientColorTable(factory.GetColor(0xfbfcff), Color.Transparent);
            table.SystemButton.MouseOver.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0xfbfcff), Color.Transparent);
            table.SystemButton.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc1d4ee), factory.GetColor(0xaac4e9));
            table.SystemButton.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfefeff), factory.GetColor(0xe6f4fe));
            table.SystemButton.Pressed = new Office2007SystemButtonStateColorTable();
            table.SystemButton.Pressed.Foreground = new LinearGradientColorTable(factory.GetColor(0x798da7), factory.GetColor(0x8ba7cc));
            table.SystemButton.Pressed.LightShade = factory.GetColor(0xf8f9fa);
            table.SystemButton.Pressed.DarkShade = factory.GetColor(0x656565);
            table.SystemButton.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xbad5f8), factory.GetColor(0x9ec2ed));
            table.SystemButton.Pressed.TopHighlight = new LinearGradientColorTable(factory.GetColor(0xb8cee9), Color.Transparent);
            table.SystemButton.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x84b2e9), factory.GetColor(0xafd6f7));
            table.SystemButton.Pressed.BottomHighlight = new LinearGradientColorTable(factory.GetColor(0xc6eafd), Color.Transparent);
            table.SystemButton.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa1bfe5), factory.GetColor(0xb2cae7));
            table.SystemButton.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd3e6ff), factory.GetColor(0xdce9fb));
            table.Form.Active.BorderColors = new Color[] { factory.GetColor(0x5a5859), factory.GetColor(0xd4e6f5), factory.GetColor(0xdfe9f5), factory.GetColor(0xdfe9f5), factory.GetColor(0xdfe9f5) };
            table.Form.Inactive.BorderColors = new Color[] { factory.GetColor(0xc0c6ce), factory.GetColor(0xccd6e2), factory.GetColor(0xdfe9f5), factory.GetColor(0xdfe9f5), factory.GetColor(0xdfe9f5) };
            table.Form.Active.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0xf7fbff), factory.GetColor(0xdfe9f5));
            table.Form.Active.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0xdfe9f5), factory.GetColor(0xdfe9f5));
            table.Form.Active.CaptionBottomBorder = new Color[] { factory.GetColor(0x9faec2), factory.GetColor(0xcedbeb) };
            table.Form.Active.CaptionText = factory.GetColor(0x1d221e);
            table.Form.Active.CaptionTextExtra = factory.GetColor(0x254264);
            table.Form.Inactive.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0xe3e7ec), factory.GetColor(0xdee5ed));
            table.Form.Inactive.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0xd8e1ec), factory.GetColor(0xe3e8ef));
            table.Form.Inactive.CaptionText = factory.GetColor(0xa0a0a0);
            table.Form.Inactive.CaptionTextExtra = factory.GetColor(0xa0a0a0);
            table.Form.BackColor = factory.GetColor(0xfcfcfc);
            table.Form.TextColor = factory.GetColor(0);
            table.QuickAccessToolbar.Active.TopBackground = LinearGradientColorTable.Empty;
            table.QuickAccessToolbar.Active.BottomBackground = LinearGradientColorTable.Empty;
            table.QuickAccessToolbar.Active.OutterBorderColor = Color.Empty;
            table.QuickAccessToolbar.Active.MiddleBorderColor = Color.Empty;
            table.QuickAccessToolbar.Active.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Inactive.TopBackground = LinearGradientColorTable.Empty;
            table.QuickAccessToolbar.Inactive.BottomBackground = LinearGradientColorTable.Empty;
            table.QuickAccessToolbar.Inactive.OutterBorderColor = Color.Empty;
            table.QuickAccessToolbar.Inactive.MiddleBorderColor = Color.Empty;
            table.QuickAccessToolbar.Inactive.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.TopBackground = new LinearGradientColorTable();
            table.QuickAccessToolbar.Standalone.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xdfe9f5));
            table.QuickAccessToolbar.Standalone.OutterBorderColor = factory.GetColor(0xb2bfd2);
            table.QuickAccessToolbar.Standalone.MiddleBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.QatCustomizeMenuLabelBackground = factory.GetColor(0xebf2f7);
            table.QuickAccessToolbar.QatCustomizeMenuLabelText = factory.GetColor(0x4c607a);
            table.QuickAccessToolbar.Active.GlassBorder = LinearGradientColorTable.Empty;
            table.QuickAccessToolbar.Inactive.GlassBorder = LinearGradientColorTable.Empty;
            table.TabControl.Default = new Office2007TabItemStateColorTable();
            table.TabControl.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xd7e6f9), factory.GetColor(0xc7dcf8));
            table.TabControl.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xb3d0f5), factory.GetColor(0xd7e5f7));
            table.TabControl.Default.InnerBorder = factory.GetColor(0xf3f7fd);
            table.TabControl.Default.OuterBorder = factory.GetColor(0x92a5c7);
            table.TabControl.Default.Text = factory.GetColor(0x4c607a);
            table.TabControl.MouseOver = new Office2007TabItemStateColorTable();
            table.TabControl.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfffdeb), factory.GetColor(0xffeca8));
            table.TabControl.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffda59), factory.GetColor(0xffe68d));
            table.TabControl.MouseOver.InnerBorder = factory.GetColor(0xfffffb);
            table.TabControl.MouseOver.OuterBorder = factory.GetColor(0xb69d73);
            table.TabControl.MouseOver.Text = factory.GetColor(0x4c607a);
            table.TabControl.Selected = new Office2007TabItemStateColorTable();
            table.TabControl.Selected.TopBackground = new LinearGradientColorTable(factory.GetColor(Color.White), factory.GetColor(0xfdfdfe));
            table.TabControl.Selected.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xfdfdfe), factory.GetColor(0xfdfdfe));
            table.TabControl.Selected.InnerBorder = factory.GetColor(Color.White);
            table.TabControl.Selected.OuterBorder = factory.GetColor(0x92a5c7);
            table.TabControl.Selected.Text = factory.GetColor(0x4c607a);
            table.TabControl.TabBackground = new LinearGradientColorTable(factory.GetColor(0xdfe9f5), Color.Empty);
            table.TabControl.TabPanelBackground = new LinearGradientColorTable(factory.GetColor(0xf7fbff), Color.Empty);
            table.TabControl.TabPanelBorder = factory.GetColor(0x92a5c7);
            Office2007CheckBoxColorTable checkBoxItem = table.CheckBoxItem;
            checkBoxItem.Default.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf4f4f4), Color.Empty);
            checkBoxItem.Default.CheckBorder = factory.GetColor(0xabc1de);
            checkBoxItem.Default.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xa2acb9)), Color.FromArgb(0xa4, factory.GetColor(0xf6f6f6)));
            checkBoxItem.Default.CheckInnerBorder = factory.GetColor(0xa2acb9);
            checkBoxItem.Default.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4a6b96), Color.Empty);
            checkBoxItem.Default.Text = factory.GetColor(0x254264);
            checkBoxItem.MouseOver.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xdeeafa), Color.Empty);
            checkBoxItem.MouseOver.CheckBorder = factory.GetColor(0x5577a3);
            checkBoxItem.MouseOver.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xfad57a)), Color.FromArgb(0x80, factory.GetColor(0xfef8e7)));
            checkBoxItem.MouseOver.CheckInnerBorder = factory.GetColor(0xfad57a);
            checkBoxItem.MouseOver.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4a6b96), Color.Empty);
            checkBoxItem.MouseOver.Text = factory.GetColor(0x254264);
            checkBoxItem.Pressed.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xc1d8f5), Color.Empty);
            checkBoxItem.Pressed.CheckBorder = factory.GetColor(0x5577a3);
            checkBoxItem.Pressed.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xf28926)), Color.FromArgb(0xa4, factory.GetColor(0xfff4d5)));
            checkBoxItem.Pressed.CheckInnerBorder = factory.GetColor(0xf28926);
            checkBoxItem.Pressed.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4a6b96), Color.Empty);
            checkBoxItem.Pressed.Text = factory.GetColor(0x254264);
            checkBoxItem.Disabled.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            checkBoxItem.Disabled.CheckBorder = factory.GetColor(0xaeb1b5);
            checkBoxItem.Disabled.CheckInnerBackground = new LinearGradientColorTable(Color.FromArgb(0xc0, factory.GetColor(0xe0e2e5)), Color.FromArgb(0xa4, factory.GetColor(0xfbfbfb)));
            checkBoxItem.Disabled.CheckInnerBorder = factory.GetColor(0xe0e2e5);
            checkBoxItem.Disabled.CheckSign = new LinearGradientColorTable(factory.GetColor(0x8d8d8d), Color.Empty);
            checkBoxItem.Disabled.Text = factory.GetColor(0x8d8d8d);
            Office2007ColorTableFactory.InitializeScrollBarColorTable(table, factory);
            Office2007ColorTableFactory.InitializeAppBlueScrollBarColorTable(table, factory);
            Office2007ProgressBarColorTable progressBarItem = table.ProgressBarItem;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xdee2ec);
            progressBarItem.InnerBorder = factory.GetColor(0x7496c2);
            progressBarItem.Chunk = new GradientColorTable(0x69922a, 0xe7f2d4, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xeeffd7)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0x8db254)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0x69922b)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray3);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            progressBarItem = table.ProgressBarItemPaused;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xdee2ec);
            progressBarItem.InnerBorder = factory.GetColor(0x7496c2);
            progressBarItem.Chunk = new GradientColorTable(0xaea700, 0xfffdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray4 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xfffba3)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd2ca00)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfef400)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray4);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            progressBarItem = table.ProgressBarItemError;
            progressBarItem.BackgroundColors = new GradientColorTable(0xc6cbd5, 0xe0e4ed);
            progressBarItem.OuterBorder = factory.GetColor(0xdee2ec);
            progressBarItem.InnerBorder = factory.GetColor(0x7496c2);
            progressBarItem.Chunk = new GradientColorTable(0xd20000, 0xffcdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray5 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xff8f8f)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd20000)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfe0000)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray5);
            progressBarItem.ChunkShadow = new GradientColorTable(0xb2b9c8, 0xd5dae5, 0);
            Office2007GalleryColorTable gallery = table.Gallery;
            gallery.GroupLabelBackground = factory.GetColor(0xdde7ee);
            gallery.GroupLabelText = factory.GetColor(0x156e);
            gallery.GroupLabelBorder = factory.GetColor(0xc5c5c5);
            table.LegacyColors.BarBackground = factory.GetColor(0xf6fbff);
            table.LegacyColors.BarBackground2 = factory.GetColor(0xdce6f4);
            table.LegacyColors.BarStripeColor = factory.GetColor(0x9faec2);
            table.LegacyColors.BarCaptionBackground = factory.GetColor(0x8c97a7);
            table.LegacyColors.BarCaptionBackground2 = Color.Empty;
            table.LegacyColors.BarCaptionInactiveBackground = factory.GetColor(0xeff6fd);
            table.LegacyColors.BarCaptionInactiveBackground2 = Color.Empty;
            table.LegacyColors.BarCaptionInactiveText = factory.GetColor(0x83772);
            table.LegacyColors.BarCaptionText = factory.GetColor(0xffffff);
            table.LegacyColors.BarFloatingBorder = factory.GetColor(0x3764a0);
            table.LegacyColors.BarPopupBackground = factory.GetColor(0xf6f6f6);
            table.LegacyColors.BarPopupBorder = factory.GetColor(color);
            table.LegacyColors.ItemBackground = Color.Empty;
            table.LegacyColors.ItemBackground2 = Color.Empty;
            table.LegacyColors.ItemCheckedBackground = factory.GetColor(0xfcd578);
            table.LegacyColors.ItemCheckedBackground2 = factory.GetColor(0xfbc84f);
            table.LegacyColors.ItemCheckedBorder = factory.GetColor(0xbb5503);
            table.LegacyColors.ItemCheckedText = factory.GetColor(0x254264);
            table.LegacyColors.ItemDisabledBackground = Color.Empty;
            table.LegacyColors.ItemDisabledText = factory.GetColor(0x8d8d8d);
            table.LegacyColors.ItemExpandedShadow = Color.Empty;
            table.LegacyColors.ItemExpandedBackground = factory.GetColor(0xe3effe);
            table.LegacyColors.ItemExpandedBackground2 = factory.GetColor(0x99bff0);
            table.LegacyColors.ItemExpandedText = factory.GetColor(0x254264);
            table.LegacyColors.ItemHotBackground = factory.GetColor(0xfff5cc);
            table.LegacyColors.ItemHotBackground2 = factory.GetColor(0xffdb75);
            table.LegacyColors.ItemHotBorder = factory.GetColor(0xffbd69);
            table.LegacyColors.ItemHotText = factory.GetColor(0x254264);
            table.LegacyColors.ItemPressedBackground = factory.GetColor(0xfc973d);
            table.LegacyColors.ItemPressedBackground2 = factory.GetColor(0xffb85e);
            table.LegacyColors.ItemPressedBorder = factory.GetColor(0xfb8c3c);
            table.LegacyColors.ItemPressedText = factory.GetColor(0x254264);
            table.LegacyColors.ItemSeparator = factory.GetColor(160, 0x505050);
            table.LegacyColors.ItemSeparatorShade = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            table.LegacyColors.ItemText = factory.GetColor(0x254264);
            table.LegacyColors.MenuBackground = factory.GetColor(0xf6f6f6);
            table.LegacyColors.MenuBackground2 = Color.Empty;
            table.LegacyColors.MenuBarBackground = factory.GetColor(0xbfdbff);
            table.LegacyColors.MenuBorder = factory.GetColor(color);
            table.LegacyColors.ItemExpandedBorder = table.LegacyColors.MenuBorder;
            table.LegacyColors.MenuSide = factory.GetColor(0xe9eeee);
            table.LegacyColors.MenuSide2 = Color.Empty;
            table.LegacyColors.MenuUnusedBackground = table.LegacyColors.MenuBackground;
            table.LegacyColors.MenuUnusedSide = factory.GetColor(0xdadada);
            table.LegacyColors.MenuUnusedSide2 = Color.Empty;
            table.LegacyColors.ItemDesignTimeBorder = Color.Black;
            table.LegacyColors.BarDockedBorder = factory.GetColor(0x4c607a);
            table.LegacyColors.DockSiteBackColor = factory.GetColor(0xc7d1e0);
            table.LegacyColors.DockSiteBackColor2 = Color.Empty;
            table.LegacyColors.CustomizeBackground = factory.GetColor(0xcad4e3);
            table.LegacyColors.CustomizeBackground2 = factory.GetColor(0x919fb4);
            table.LegacyColors.CustomizeText = factory.GetColor(0x4c607a);
            table.LegacyColors.PanelBackground = factory.GetColor(0xf7fbff);
            table.LegacyColors.PanelBackground2 = factory.GetColor(0xdce7f5);
            table.LegacyColors.PanelText = factory.GetColor(0x254264);
            table.LegacyColors.PanelBorder = factory.GetColor(color);
            table.LegacyColors.ExplorerBarBackground = factory.GetColor(0xc4c8d4);
            table.LegacyColors.ExplorerBarBackground2 = factory.GetColor(0xb1b3c8);
            table.LegacyColors.SplitterBackground = table.LegacyColors.PanelBackground;
            table.LegacyColors.SplitterBackground2 = table.LegacyColors.PanelBackground2;
            table.LegacyColors.SplitterText = table.LegacyColors.PanelText;
            table.LegacyColors.SplitterBorder = table.LegacyColors.PanelBorder;
            table.NavigationPane.ButtonBackground = new GradientColorTable();
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xeff6fd), 0f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe8f1fb), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdce6f4), 0.4f));
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdde9f7), 1f));
            table.SuperTooltip.BackgroundColors = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xc9d9ef));
            table.SuperTooltip.TextColor = factory.GetColor(0x4c4c4c);
            Office2007SliderColorTable slider = table.Slider;
            slider.Default.LabelColor = factory.GetColor(0xa207d);
            slider.Default.SliderLabelColor = factory.GetColor(0x254264);
            slider.Default.PartBackground = new GradientColorTable();
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf1f6fc), 0.15f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xaec9ee), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x6a98d0), 0.5f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0.85f));
            slider.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 1f));
            slider.Default.PartBorderColor = factory.GetColor(0x2f578d);
            slider.Default.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            slider.Default.PartForeColor = factory.GetColor(0x566375);
            slider.Default.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xe7f0f9));
            slider.Default.TrackLineColor = factory.GetColor(0x7496c2);
            slider.Default.TrackLineLightColor = factory.GetColor(0xdee2ec);
            slider.MouseOver.LabelColor = factory.GetColor(0x92061);
            slider.MouseOver.SliderLabelColor = factory.GetColor(0x254264);
            slider.MouseOver.PartBackground = new GradientColorTable();
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfffdf5), 0.2f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffdf83), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdda70d), 0.5f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 0.85f));
            slider.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 1f));
            slider.MouseOver.PartBorderColor = factory.GetColor(0x2f578d);
            slider.MouseOver.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            slider.MouseOver.PartForeColor = factory.GetColor(0x67624a);
            slider.MouseOver.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xe7f0f9));
            slider.MouseOver.TrackLineColor = factory.GetColor(0x7496c2);
            slider.MouseOver.TrackLineLightColor = factory.GetColor(0xdee2ec);
            slider.Pressed.LabelColor = factory.GetColor(0x92061);
            slider.Pressed.SliderLabelColor = factory.GetColor(0x254264);
            slider.Pressed.PartBackground = new GradientColorTable();
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdb7518), 0f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf7902f), 0.2f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf9c18b), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xed7400), 0.5f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffc188), 0.85f));
            slider.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf2d2b5), 1f));
            slider.Pressed.PartBorderColor = factory.GetColor(0x2f578d);
            slider.Pressed.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            slider.Pressed.PartForeColor = factory.GetColor(0x67513e);
            slider.Pressed.PartForeLightColor = Color.FromArgb(0xa8, factory.GetColor(0xe7f0f9));
            slider.Pressed.TrackLineColor = factory.GetColor(0x7496c2);
            slider.Pressed.TrackLineLightColor = factory.GetColor(0xdee2ec);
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
            table.ListViewEx.Border = factory.GetColor(color);
            table.ListViewEx.ColumnBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xc4ddff));
            table.ListViewEx.ColumnSeparator = factory.GetColor(0x9ac6ff);
            table.ListViewEx.ColumnForeColor = factory.GetColor(0x254264);
            table.ListViewEx.SelectionBackground = new LinearGradientColorTable(factory.GetColor(0xa7cdf0), Color.Empty);
            table.ListViewEx.SelectionBorder = factory.GetColor(0xe3efff);
            table.DataGridView.ColumnHeaderNormalBorder = factory.GetColor(0x9eb6ce);
            table.DataGridView.ColumnHeaderNormalBackground = new LinearGradientColorTable(factory.GetColor(0xf9fcfd), factory.GetColor(0xd3dbe9), 90);
            table.DataGridView.ColumnHeaderSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xf9d99f), factory.GetColor(0xf1c15f), 90);
            table.DataGridView.ColumnHeaderSelectedBorder = factory.GetColor(0xf29536);
            table.DataGridView.ColumnHeaderSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d), factory.GetColor(0xf2923a), 90);
            table.DataGridView.ColumnHeaderSelectedMouseOverBorder = factory.GetColor(0xf29536);
            table.DataGridView.ColumnHeaderMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xdfe2e4), factory.GetColor(0xbcc5d2), 90);
            table.DataGridView.ColumnHeaderMouseOverBorder = factory.GetColor(0x879fb7);
            table.DataGridView.ColumnHeaderPressedBackground = new LinearGradientColorTable(factory.GetColor(0xbcc5d2), factory.GetColor(0xdfe2e4), 90);
            table.DataGridView.ColumnHeaderPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.RowNormalBackground = new LinearGradientColorTable(factory.GetColor(0xe4ecf7));
            table.DataGridView.RowNormalBorder = factory.GetColor(0x9eb6ce);
            table.DataGridView.RowSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d));
            table.DataGridView.RowSelectedBorder = factory.GetColor(0xf29536);
            table.DataGridView.RowSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            table.DataGridView.RowSelectedMouseOverBorder = factory.GetColor(0xf29536);
            table.DataGridView.RowMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            table.DataGridView.RowMouseOverBorder = factory.GetColor(0xf29536);
            table.DataGridView.RowPressedBackground = new LinearGradientColorTable(factory.GetColor(0xbbc4d1));
            table.DataGridView.RowPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.GridColor = factory.GetColor(0xd0d7e5);
            table.DataGridView.SelectorBackground = new LinearGradientColorTable(factory.GetColor(0xa9c4e9));
            table.DataGridView.SelectorBorder = factory.GetColor(0x9eb6ce);
            table.DataGridView.SelectorBorderDark = factory.GetColor(0xb0cff7);
            table.DataGridView.SelectorBorderLight = factory.GetColor(0xd5e4f2);
            table.DataGridView.SelectorSign = new LinearGradientColorTable(factory.GetColor(0xf9fafb), factory.GetColor(0xd7dae2));
            table.DataGridView.SelectorMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0x8ba0b5));
            table.DataGridView.SelectorMouseOverBorder = factory.GetColor(0x9eb6ce);
            table.DataGridView.SelectorMouseOverBorderDark = factory.GetColor(0xb0cff7);
            table.DataGridView.SelectorMouseOverBorderLight = factory.GetColor(0xd5e4f2);
            table.DataGridView.SelectorMouseOverSign = new LinearGradientColorTable(factory.GetColor(0xf9fafb), factory.GetColor(0xd7dae2));
            table.SideBar.Background = new LinearGradientColorTable(factory.GetColor(Color.White));
            table.SideBar.Border = factory.GetColor(color);
            table.SideBar.SideBarPanelItemText = factory.GetColor(0x254264);
            table.SideBar.SideBarPanelItemDefault = new GradientColorTable();
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf9fcfd), 0f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xe1edf9), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xd5e1f2), 0.4f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xd6e5f6), 1f));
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
            ColorTableInitializer.InitOffice2007Blue(table.AdvTree, factory);
            table.CrumbBarItemView = new CrumbBarItemViewColorTable();
            CrumbBarItemViewStateColorTable table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Default = table9;
            table9.Foreground = factory.GetColor(0x254264);
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOver = table9;
            table9.Foreground = factory.GetColor(0x254264);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray6 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFCD9"), 0f), new BackgroundColorBlend(factory.GetColor("FFE78D"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFD748"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFE793"), 1f) };
            table9.Background.AddRange(blendArray6);
            table9.Border = factory.GetColor("FFB8A98E");
            table9.BorderLight = factory.GetColor("90FFFFFF");
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOverInactive = table9;
            table9.Foreground = factory.GetColor(0x254264);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray7 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFFFDEC"), 0f), new BackgroundColorBlend(factory.GetColor("FFFFF4CA"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFEBA6"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFF2C5"), 1f) };
            table9.Background.AddRange(blendArray7);
            table9.Border = factory.GetColor("FF8E8F8F");
            table9.BorderLight = factory.GetColor("90FFFFFF");
            table9 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Pressed = table9;
            table9.Foreground = factory.GetColor(0x254264);
            table9.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray8 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFC59B61"), 0f), new BackgroundColorBlend(factory.GetColor("FFEEB469"), 0.1f), new BackgroundColorBlend(factory.GetColor("FFFCA060"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFB8E3D"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFEBB60"), 1f) };
            table9.Background.AddRange(blendArray8);
            table9.Border = factory.GetColor("FF8B7654");
            table9.BorderLight = factory.GetColor("408B7654");
            table.WarningBox.BackColor = factory.GetColor(0xfcfcfc);
            table.WarningBox.WarningBorderColor = factory.GetColor(color);
            table.WarningBox.WarningBackColor1 = factory.GetColor(0xf6fbff);
            table.WarningBox.WarningBackColor2 = factory.GetColor(0xdce7f5);
            table.SuperTab.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xdfe9f5));
            table.SuperTab.InnerBorder = factory.GetColor(0xfdfeff);
            table.SuperTab.OuterBorder = factory.GetColor(0xbac9db);
            table.SuperTab.ControlBoxDefault.Image = factory.GetColor(0x254264);
            table.SuperTab.ControlBoxMouseOver.Background = factory.GetColor(0xceedfa);
            table.SuperTab.ControlBoxMouseOver.Border = factory.GetColor(0x3399ff);
            table.SuperTab.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxPressed.Background = factory.GetColor(0xb7cae0);
            table.SuperTab.ControlBoxPressed.Border = factory.GetColor(0x3399ff);
            table.SuperTab.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            table.SuperTab.InsertMarker = factory.GetColor(0xff, 0);
            table.SuperTabItem.Default.Normal.Background = new SuperTabLinearGradientColorTable();
            table.SuperTabItem.Default.Normal.Text = factory.GetColor(0x254264);
            table.SuperTabItem.Default.Normal.CloseMarker = factory.GetColor(0x254264);
            table.SuperTabItem.Default.Disabled.Text = factory.GetColor(0x8d8d8d);
            table.SuperTabItem.Default.Disabled.Background.AdaptiveGradient = false;
            table.SuperTabItem.Default.Disabled.CloseMarker = factory.GetColor(0x8d8d8d);
            Color[] colors = new Color[] { factory.GetColor(0xfdfeff), factory.GetColor(0xf7fbff) };
            float[] positions = new float[2];
            positions[1] = 1f;
            table.SuperTabItem.Default.Selected.Background = new SuperTabLinearGradientColorTable(colors, positions);
            table.SuperTabItem.Default.Selected.InnerBorder = factory.GetColor(0xfdfeff);
            table.SuperTabItem.Default.Selected.OuterBorder = factory.GetColor(0x92a5c7);
            table.SuperTabItem.Default.Selected.Text = factory.GetColor(0x254264);
            table.SuperTabItem.Default.Selected.CloseMarker = factory.GetColor(0x254264);
            Color[] colorArray5 = new Color[] { factory.GetColor(0xfffefe), factory.GetColor(0xfffafc) };
            float[] numArray2 = new float[2];
            numArray2[1] = 1f;
            table.SuperTabItem.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(colorArray5, numArray2);
            table.SuperTabItem.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xfffefe);
            table.SuperTabItem.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0xffb700);
            table.SuperTabItem.Default.SelectedMouseOver.Text = factory.GetColor(0x254264);
            table.SuperTabItem.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x254264);
            Color[] colorArray6 = new Color[] { factory.GetColor(0xe9f0f7), factory.GetColor(0xe9eff8) };
            float[] numArray3 = new float[2];
            numArray3[1] = 1f;
            table.SuperTabItem.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colorArray6, numArray3);
            table.SuperTabItem.Default.MouseOver.InnerBorder = factory.GetColor(0xfffefc);
            table.SuperTabItem.Default.MouseOver.OuterBorder = factory.GetColor(0xdec067);
            table.SuperTabItem.Default.MouseOver.Text = factory.GetColor(0x254264);
            table.SuperTabItem.Default.MouseOver.CloseMarker = factory.GetColor(0x254264);
            table.SuperTabItem.Left = table.SuperTabItem.Default;
            table.SuperTabItem.Bottom = table.SuperTabItem.Default;
            table.SuperTabItem.Right = table.SuperTabItem.Right;
            table.SuperTabPanel.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xf7fbff), Color.Empty);
            table.SuperTabPanel.Default.InnerBorder = factory.GetColor(Color.Empty);
            table.SuperTabPanel.Default.OuterBorder = factory.GetColor(0x92a5c7);
            table.SuperTabPanel.Left = table.SuperTabPanel.Default;
            table.SuperTabPanel.Bottom = table.SuperTabPanel.Default;
            table.SuperTabPanel.Right = table.SuperTabPanel.Default;
            table.Backstage.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xdfe9f5));
            table.Backstage.InnerBorder = factory.GetColor(0xfdfeff);
            table.Backstage.OuterBorder = factory.GetColor(0xbac9db);
            table.Backstage.ControlBoxDefault.Image = factory.GetColor(0x254264);
            table.Backstage.ControlBoxMouseOver.Background = factory.GetColor(0xceedfa);
            table.Backstage.ControlBoxMouseOver.Border = factory.GetColor(0x3399ff);
            table.Backstage.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            table.Backstage.ControlBoxPressed.Background = factory.GetColor(0xb7cae0);
            table.Backstage.ControlBoxPressed.Border = factory.GetColor(0x3399ff);
            table.Backstage.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            table.Backstage.InsertMarker = factory.GetColor(0xff, 0);
            table.BackstageItem.Default.Normal.Background = new SuperTabLinearGradientColorTable();
            table.BackstageItem.Default.Normal.Text = factory.GetColor(0x254264);
            table.BackstageItem.Default.Normal.CloseMarker = factory.GetColor(0x254264);
            Color[] colorArray7 = new Color[] { factory.GetColor(0xfdfeff), factory.GetColor(0xf7fbff) };
            float[] numArray4 = new float[2];
            numArray4[1] = 1f;
            table.BackstageItem.Default.Selected.Background = new SuperTabLinearGradientColorTable(colorArray7, numArray4);
            table.BackstageItem.Default.Selected.InnerBorder = factory.GetColor(0xfdfeff);
            table.BackstageItem.Default.Selected.OuterBorder = factory.GetColor(0x92a5c7);
            table.BackstageItem.Default.Selected.Text = factory.GetColor(0x254264);
            table.BackstageItem.Default.Selected.CloseMarker = factory.GetColor(0x254264);
            Color[] colorArray8 = new Color[] { factory.GetColor(0xfffefe), factory.GetColor(0xfffafc) };
            float[] numArray5 = new float[2];
            numArray5[1] = 1f;
            table.BackstageItem.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(colorArray8, numArray5);
            table.BackstageItem.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xfffefe);
            table.BackstageItem.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0xffb700);
            table.BackstageItem.Default.SelectedMouseOver.Text = factory.GetColor(0x254264);
            table.BackstageItem.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x254264);
            Color[] colorArray9 = new Color[] { factory.GetColor(0xe9f0f7), factory.GetColor(0xe9eff8) };
            float[] numArray6 = new float[2];
            numArray6[1] = 1f;
            table.BackstageItem.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colorArray9, numArray6);
            table.BackstageItem.Default.MouseOver.InnerBorder = factory.GetColor(0xfffefc);
            table.BackstageItem.Default.MouseOver.OuterBorder = factory.GetColor(0xdec067);
            table.BackstageItem.Default.MouseOver.Text = factory.GetColor(0x254264);
            table.BackstageItem.Default.MouseOver.CloseMarker = factory.GetColor(0x254264);
            table.BackstageItem.Left = table.BackstageItem.Default;
            table.BackstageItem.Bottom = table.BackstageItem.Default;
            table.BackstageItem.Right = table.BackstageItem.Right;
            table.BackstagePanel.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xf7fbff), Color.Empty);
            table.BackstagePanel.Default.InnerBorder = factory.GetColor(Color.Empty);
            table.BackstagePanel.Default.OuterBorder = factory.GetColor(0x92a5c7);
            table.BackstagePanel.Left = table.BackstagePanel.Default;
            table.BackstagePanel.Bottom = table.BackstagePanel.Default;
            table.BackstagePanel.Right = table.BackstagePanel.Default;
            SwitchButtonColorTable table10 = new SwitchButtonColorTable {
                BorderColor = factory.GetColor(0xaabbd2),
                OffBackColor = factory.GetColor(0xf6fbff),
                OffTextColor = factory.GetColor(0x254264),
                OnBackColor = factory.GetColor(0x92d050),
                OnTextColor = factory.GetColor(0x254264),
                SwitchBackColor = factory.GetColor(0xdce7f5),
                SwitchBorderColor = factory.GetColor(0x9eb2c9),
                TextColor = factory.GetColor(0x254264)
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
                BorderColor = factory.GetColor(0xaabbd2),
                Border = eStyleBorderType.Solid,
                BorderWidth = 1,
                CornerDiameter = 2,
                CornerType = eCornerType.Rounded,
                BackColor = factory.GetColor(0xf3f7fc)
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
            fileMenuContainerStyle = Office2007ColorTableFactory.GetRibbonClientPanelStyle(factory, eOffice2007ColorScheme.Blue);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetListViewBorderStyle(table.ListViewEx);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetStatusBarAltStyle(table.Bar);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeStyle(factory.GetColor(color), Color.Empty);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnsHeaderStyle(factory.GetColor(0xf9fcfd), factory.GetColor(0xd3dbe9), factory.GetColor(0x9eb6ce));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeNodesColumnsHeaderStyle(factory.GetColor(0xf9fcfd), factory.GetColor(0xd3dbe9), factory.GetColor(0x9eb6ce));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnStyle(factory.GetColor(0));
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetCrumbBarBackgroundStyle(factory.GetColor(Color.White), factory.GetColor("FF567DB0"), factory.GetColor("FF2F578D"));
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
        }

        public static void SetBlueExpandColors(Office2007ButtonItemColorTable ct, ColorFactory factory)
        {
            Color color = factory.GetColor(0x4c607a);
            Color color2 = Color.FromArgb(0xc0, Color.White);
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

