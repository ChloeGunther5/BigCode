namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Schedule;
    using System;
    using System.Drawing;

    internal static class Office2010BlackFactory
    {
        private static Office2007ButtonItemColorTable GetButtonItemBackstageDefault(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBackstageDefault = Office2010BlueFactory.GetButtonItemBackstageDefault(factory);
            buttonItemBackstageDefault.Default.Text = factory.GetColor(0xffffff);
            buttonItemBackstageDefault.Checked.Text = factory.GetColor(0xffffff);
            buttonItemBackstageDefault.Expanded.Text = factory.GetColor(0xffffff);
            buttonItemBackstageDefault.MouseOver.Text = factory.GetColor(0xffffff);
            buttonItemBackstageDefault.Pressed.Text = factory.GetColor(0xffffff);
            return buttonItemBackstageDefault;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueOrange(ColorFactory factory)
        {
            Office2007ButtonItemColorTable ct = new Office2007ButtonItemColorTable {
                Default = new Office2007ButtonItemStateColorTable()
            };
            ct.Default.Text = factory.GetColor(0);
            ct.MouseOver = new Office2007ButtonItemStateColorTable();
            ct.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xf7c840), factory.GetColor(0xf8d427));
            ct.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfffae6), factory.GetColor(0xfffff0));
            ct.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xffeea8), factory.GetColor(0xffe37c));
            ct.MouseOver.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffe37c), factory.GetColor(0xfffce0));
            ct.MouseOver.BottomBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.MouseOver.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xe8c04e), Color.Empty);
            ct.MouseOver.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfffae8), Color.Empty);
            ct.MouseOver.Text = factory.GetColor(0x464646);
            ct.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            ct.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xf7c740));
            ct.Pressed = new Office2007ButtonItemStateColorTable();
            ct.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc2762b), factory.GetColor(0xc29e47));
            ct.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xf6c867));
            ct.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xfbd678), factory.GetColor(0xffe48a));
            ct.Pressed.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffe48a), factory.GetColor(0xfee287));
            ct.Pressed.BottomBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.Pressed.SplitBorder = new LinearGradientColorTable(factory.GetColor(0xe8c04e), Color.Empty);
            ct.Pressed.SplitBorderLight = new LinearGradientColorTable(factory.GetColor(0xfffae8), Color.Empty);
            ct.Pressed.Text = factory.GetColor(0x464646);
            ct.Checked = new Office2007ButtonItemStateColorTable();
            ct.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc28a30), factory.GetColor(0xc2a44d));
            ct.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xffe575), Color.Transparent);
            ct.Checked.TopBackground = new LinearGradientColorTable(factory.GetColor(0xffe575), factory.GetColor(0xffd86b));
            ct.Checked.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.Checked.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd86b), factory.GetColor(0xffec79));
            ct.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfff480), Color.Transparent);
            ct.Checked.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Checked.Text = factory.GetColor(0x464646);
            ct.Expanded = new Office2007ButtonItemStateColorTable();
            ct.Expanded.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc28a30), factory.GetColor(0xc2a44d));
            ct.Expanded.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xffe575), Color.Transparent);
            ct.Expanded.TopBackground = new LinearGradientColorTable(factory.GetColor(0xffe575), factory.GetColor(0xffd86b));
            ct.Expanded.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            ct.Expanded.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffd86b), factory.GetColor(0xffed7a));
            ct.Expanded.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0xfff480), Color.Transparent);
            ct.Expanded.SplitBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Expanded.SplitBorderLight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            ct.Expanded.Text = factory.GetColor(0x464646);
            SetBlueExpandColors(ct, factory);
            return ct;
        }

        public static Office2007ButtonItemColorTable GetButtonItemBlueOrangeWithBackground(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlueOrange = GetButtonItemBlueOrange(factory);
            buttonItemBlueOrange.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe2e2e2), factory.GetColor(0xd9d9d9));
            buttonItemBlueOrange.Default.TopBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xd9d9d9), factory.GetColor(0xc4c4c4));
            buttonItemBlueOrange.Default.BottomBackgroundHighlight = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.InnerBorder = new LinearGradientColorTable(Color.Empty, Color.Empty);
            buttonItemBlueOrange.Default.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x919191));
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

        public static Office2007ButtonItemColorTable GetButtonItemStatusBar(ColorFactory factory)
        {
            Office2007ButtonItemColorTable buttonItemBlueOrange = GetButtonItemBlueOrange(factory);
            buttonItemBlueOrange.Default.Text = factory.GetColor(0xffffff);
            return buttonItemBlueOrange;
        }

        public static ElementStyle GetFileMenuContainerStyle(Office2007ColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonFileMenuContainerKey
            };
            Office2007MenuColorTable menu = table.Menu;
            style.PaddingBottom = 3;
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
            style.MarginTop = 2;
            style.MarginRight = 2;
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

        public static Office2007ButtonItemColorTable GetNavigationPaneButtonItemTable(ColorFactory factory)
        {
            Office2007ButtonItemColorTable table = new Office2007ButtonItemColorTable {
                Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Orange),
                Default = new Office2007ButtonItemStateColorTable()
            };
            table.Default.Text = factory.GetColor(0xffffff);
            table.MouseOver = new Office2007ButtonItemStateColorTable();
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x262626));
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xa7a7a7));
            table.MouseOver.TopBackground = LinearGradientColorTable.Empty;
            table.MouseOver.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            table.MouseOver.BottomBackground = LinearGradientColorTable.Empty;
            table.MouseOver.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x898989), Color.Transparent);
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x7e7e7e), factory.GetColor(0x515151));
            table.MouseOver.SplitBorder = LinearGradientColorTable.Empty;
            table.MouseOver.SplitBorderLight = LinearGradientColorTable.Empty;
            table.MouseOver.Text = factory.GetColor(0xffffff);
            table.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            table.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x262626));
            table.Pressed = new Office2007ButtonItemStateColorTable();
            table.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x282828));
            table.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x3e3e3e));
            table.Pressed.TopBackground = LinearGradientColorTable.Empty;
            table.Pressed.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            table.Pressed.BottomBackground = LinearGradientColorTable.Empty;
            table.Pressed.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x484848), Color.Transparent);
            table.Pressed.Background = new LinearGradientColorTable(factory.GetColor(0x484848));
            table.Pressed.SplitBorder = LinearGradientColorTable.Empty;
            table.Pressed.SplitBorderLight = LinearGradientColorTable.Empty;
            table.Pressed.Text = factory.GetColor(0xffffff);
            table.Checked = new Office2007ButtonItemStateColorTable();
            table.Checked.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x2e2e2e));
            table.Checked.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x6c6c6a));
            table.Checked.TopBackground = LinearGradientColorTable.Empty;
            table.Checked.TopBackgroundHighlight = LinearGradientColorTable.Empty;
            table.Checked.BottomBackground = LinearGradientColorTable.Empty;
            table.Checked.BottomBackgroundHighlight = new LinearGradientColorTable(factory.GetColor(0x7e7e7e), Color.Transparent);
            table.Checked.Background = new LinearGradientColorTable(factory.GetColor(0x5b5b5b), factory.GetColor(0x555555));
            table.Checked.SplitBorder = LinearGradientColorTable.Empty;
            table.Checked.SplitBorderLight = LinearGradientColorTable.Empty;
            table.Checked.Text = factory.GetColor(0xffffff);
            table.Expanded = table.Checked;
            return table;
        }

        public static Office2007RibbonBarStateColorTable GetRibbonBar(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 0.8f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb8b8b8), factory.GetColor(0x525252)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xcbcbcb), factory.GetColor(0xafafaf)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xc9c9c9), factory.GetColor(0xa3a3a3)),
                BottomBackground = null,
                TitleBackground = null,
                TitleText = factory.GetColor(0x242424)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarExpanded(ColorFactory factory) => 
            new Office2007RibbonBarStateColorTable { 
                TopBackgroundHeight = 0.8f,
                OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb8b8b8), factory.GetColor(0x525252)),
                InnerBorder = new LinearGradientColorTable(factory.GetColor(0xcbcbcb), factory.GetColor(0xafafaf)),
                TopBackground = new LinearGradientColorTable(factory.GetColor(0xc9c9c9), factory.GetColor(0xa3a3a3)),
                BottomBackground = null,
                TitleBackground = null,
                TitleText = factory.GetColor(0x242424)
            };

        public static Office2007RibbonBarStateColorTable GetRibbonBarMouseOver(ColorFactory factory) => 
            GetRibbonBar(factory);

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueGreen(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { 
                    Text = factory.GetColor(0xffffff),
                    GlassText = factory.GetColor(0)
                },
                CornerSize = 2,
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xb0c0ac), factory.GetColor(0xc9c9c9));
            table.Selected.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc8c7c8), Color.Transparent);
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x589d53), factory.GetColor(0x117311));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xb0c0ac), factory.GetColor(0xc9c9c9));
            table.SelectedMouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc8c7c8), Color.Transparent);
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x589d53), factory.GetColor(0x117311));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x84a47c), factory.GetColor(0x545a53));
            table.MouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x8db482), factory.GetColor(0x7e9475));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x7e00), factory.GetColor(0x7e00));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            table.MouseOver.GlassText = factory.GetColor(0);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemBlueOrange(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { 
                    Text = factory.GetColor(0xffffff),
                    GlassText = factory.GetColor(0)
                },
                CornerSize = 2,
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xbaaba4), factory.GetColor(0xc9c9c9));
            table.Selected.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc8c7c8), Color.Transparent);
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa0662b), factory.GetColor(0xa85600));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xbaaba4), factory.GetColor(0xc9c9c9));
            table.SelectedMouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc8c7c8), Color.Transparent);
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa0662b), factory.GetColor(0xa85600));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xae976b), factory.GetColor(0x5d594e));
            table.MouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc1ab62), factory.GetColor(0x9e955a));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xa85600));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            table.MouseOver.GlassText = factory.GetColor(0);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemDefault(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { 
                    GlassText = factory.GetColor(0),
                    Text = factory.GetColor(0xffffff)
                },
                CornerSize = 2,
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xcfcfcf), factory.GetColor(0xc9c9c9));
            table.Selected.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.Selected.InnerBorder = LinearGradientColorTable.Empty;
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x5e5e5e));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xcfcfcf), factory.GetColor(0xc9c9c9));
            table.SelectedMouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.SelectedMouseOver.InnerBorder = LinearGradientColorTable.Empty;
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x5e5e5e));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x8b8c8e), factory.GetColor(0x575757));
            table.MouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xb2b2b2), factory.GetColor(0xa4a4a4));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x5e5e5e));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            table.MouseOver.GlassText = factory.GetColor(0);
            return table;
        }

        public static Office2007RibbonTabItemColorTable GetRibbonTabItemMagenta(ColorFactory factory)
        {
            Office2007RibbonTabItemColorTable table = new Office2007RibbonTabItemColorTable {
                Default = { 
                    Text = factory.GetColor(0xffffff),
                    GlassText = factory.GetColor(0)
                },
                CornerSize = 2,
                Selected = new Office2007RibbonTabItemStateColorTable()
            };
            table.Selected.Background = new LinearGradientColorTable(factory.GetColor(0xb9a2b1), factory.GetColor(0xc9c9c9));
            table.Selected.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.Selected.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc8c7c8), Color.Transparent);
            table.Selected.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb06195), factory.GetColor(0x9c2f77));
            table.Selected.Text = factory.GetColor(0);
            table.SelectedMouseOver = new Office2007RibbonTabItemStateColorTable();
            table.SelectedMouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xb9a2b1), factory.GetColor(0xc9c9c9));
            table.SelectedMouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.SelectedMouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xc8c7c8), Color.Transparent);
            table.SelectedMouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb06195), factory.GetColor(0x9c2f77));
            table.SelectedMouseOver.Text = factory.GetColor(0);
            table.MouseOver = new Office2007RibbonTabItemStateColorTable();
            table.MouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xa68098), factory.GetColor(0x595457));
            table.MouseOver.BackgroundHighlight = LinearGradientColorTable.Empty;
            table.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xb58ca5), factory.GetColor(0x8c8088));
            table.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9c2f77));
            table.MouseOver.Text = factory.GetColor(0xffffff);
            table.MouseOver.GlassText = factory.GetColor(0);
            return table;
        }

        private static Office2007SliderColorTable GetSliderTable(ColorFactory factory)
        {
            Office2007SliderColorTable table = new Office2007SliderColorTable {
                Default = { 
                    LabelColor = factory.GetColor(0),
                    SliderLabelColor = factory.GetColor(0),
                    PartBackground = new GradientColorTable()
                }
            };
            table.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xc0c0c0), 0f));
            table.Default.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x7c7c7c), 1f));
            table.Default.PartBorderColor = factory.GetColor(0x262626);
            table.Default.PartBorderLightColor = Color.Transparent;
            table.Default.PartForeColor = factory.GetColor(0x333333);
            table.Default.PartForeLightColor = Color.Empty;
            table.Default.TrackLineColor = factory.GetColor(0x262626);
            table.Default.TrackLineLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            table.MouseOver.LabelColor = factory.GetColor(0);
            table.MouseOver.SliderLabelColor = factory.GetColor(0);
            table.MouseOver.PartBackground = new GradientColorTable();
            table.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffffff), 0f));
            table.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfffdf5), 0.2f));
            table.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffdf83), 0.5f));
            table.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdda70d), 0.5f));
            table.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 0.85f));
            table.MouseOver.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xfff4ce), 1f));
            table.MouseOver.PartBorderColor = factory.GetColor(0x7f8994);
            table.MouseOver.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            table.MouseOver.PartForeColor = factory.GetColor(0x4e5052);
            table.MouseOver.PartForeLightColor = Color.Empty;
            table.MouseOver.TrackLineColor = factory.GetColor(0x262626);
            table.MouseOver.TrackLineLightColor = factory.GetColor(0xcccccc);
            table.Pressed.LabelColor = factory.GetColor(0);
            table.Pressed.SliderLabelColor = factory.GetColor(0);
            table.Pressed.PartBackground = new GradientColorTable();
            table.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdb7518), 0f));
            table.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf7902f), 0.2f));
            table.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf9c18b), 0.5f));
            table.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xed7400), 0.5f));
            table.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xffc188), 0.85f));
            table.Pressed.PartBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xf2d2b5), 1f));
            table.Pressed.PartBorderColor = factory.GetColor(0x7f8994);
            table.Pressed.PartBorderLightColor = Color.FromArgb(0x60, factory.GetColor(0xffffff));
            table.Pressed.PartForeColor = factory.GetColor(0x4e5052);
            table.Pressed.PartForeLightColor = Color.Empty;
            table.Pressed.TrackLineColor = factory.GetColor(0x262626);
            table.Pressed.TrackLineLightColor = factory.GetColor(0xcccccc);
            ColorBlendFactory factory2 = new ColorBlendFactory(ColorScheme.GetColor(0xcfcfcf));
            table.Disabled.LabelColor = factory.GetColor(0x8d8d8d);
            table.Disabled.SliderLabelColor = factory.GetColor(0x8d8d8d);
            table.Disabled.PartBackground = new GradientColorTable();
            foreach (BackgroundColorBlend blend in table.Default.PartBackground.Colors)
            {
                table.Disabled.PartBackground.Colors.Add(new BackgroundColorBlend(factory2.GetColor(blend.Color), blend.Position));
            }
            table.Disabled.PartBorderColor = factory2.GetColor(table.Default.PartBorderColor);
            table.Disabled.PartBorderLightColor = factory2.GetColor(table.Default.PartBorderLightColor);
            table.Disabled.PartForeColor = factory2.GetColor(table.Default.PartForeColor);
            table.Disabled.PartForeLightColor = factory2.GetColor(table.Default.PartForeLightColor);
            table.Disabled.TrackLineColor = factory2.GetColor(table.Default.TrackLineColor);
            table.Disabled.TrackLineLightColor = factory2.GetColor(table.Default.TrackLineLightColor);
            return table;
        }

        private static Office2007SliderColorTable GetSliderTableStatusBar(ColorFactory factory)
        {
            Office2007SliderColorTable sliderTable = GetSliderTable(factory);
            sliderTable.Default.LabelColor = factory.GetColor(0xffffff);
            sliderTable.MouseOver.LabelColor = factory.GetColor(0xffffff);
            sliderTable.Pressed.LabelColor = factory.GetColor(0xffffff);
            return sliderTable;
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

        public static void InitializeAppScrollBarColorTable(Office2007ColorTable t, ColorFactory factory)
        {
            Office2007ScrollBarStateColorTable mouseOver = t.AppScrollBar.Default;
            mouseOver.Background = new LinearGradientColorTable(factory.GetColor(0x636363), factory.GetColor(0x686868), 0);
            mouseOver.Border = new LinearGradientColorTable(factory.GetColor(0x4e4e4e));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x343434), factory.GetColor(0x1f1f1f), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x747474), 0f), new BackgroundColorBlend(factory.GetColor(0x606060), 0.8f), new BackgroundColorBlend(factory.GetColor(0x595959), 1f) };
            mouseOver.TrackBackground.AddRange(items);
            mouseOver.TrackInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x242424), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(factory.GetColor(0x989898));
            mouseOver = t.AppScrollBar.MouseOver;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x7f7f7f), 0f), new BackgroundColorBlend(factory.GetColor(0x626262), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray2);
            mouseOver.ThumbInnerBorder = new LinearGradientColorTable(factory.GetColor(0x7f7f7f), factory.GetColor(0x6e6e6e));
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x242424), Color.Empty);
            mouseOver.ThumbSignBackground = t.AppScrollBar.Default.ThumbSignBackground;
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = mouseOver.ThumbInnerBorder;
            mouseOver.TrackOuterBorder = mouseOver.ThumbOuterBorder;
            mouseOver.TrackSignBackground = new LinearGradientColorTable(factory.GetColor(0x989898));
            mouseOver = t.AppScrollBar.MouseOverControl;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            mouseOver.ThumbBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.ThumbInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.ThumbOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.ThumbSignBackground = t.AppScrollBar.Default.ThumbSignBackground;
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(t.AppScrollBar.Default.TrackBackground);
            mouseOver.TrackInnerBorder = t.AppScrollBar.Default.TrackInnerBorder;
            mouseOver.TrackOuterBorder = t.AppScrollBar.Default.TrackOuterBorder;
            mouseOver.TrackSignBackground = t.AppScrollBar.Default.TrackSignBackground;
            mouseOver = t.AppScrollBar.Pressed;
            mouseOver.Background = t.AppScrollBar.Default.Background;
            mouseOver.Border = t.AppScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0x6b6b6b), 0f), new BackgroundColorBlend(factory.GetColor(0x4e4e4e), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray3);
            mouseOver.ThumbInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0x242424), Color.Empty);
            mouseOver.ThumbSignBackground = t.AppScrollBar.Default.ThumbSignBackground;
            mouseOver.TrackBackground.Clear();
            mouseOver.TrackBackground.CopyFrom(mouseOver.ThumbBackground);
            mouseOver.TrackInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0x242424), Color.Empty);
            mouseOver.TrackSignBackground = t.AppScrollBar.Default.TrackSignBackground;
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

        public static void InitializeColorTable(Office2007ColorTable table, ColorFactory factory)
        {
            table.RibbonControl.StartButtonDefault = BarFunctions.LoadBitmap("SystemImages.BlankOffice2010NormalSilver.png");
            table.RibbonControl.StartButtonMouseOver = BarFunctions.LoadBitmap("SystemImages.BlankOffice2010HotSilver.png");
            table.RibbonControl.StartButtonPressed = BarFunctions.LoadBitmap("SystemImages.BlankOffice2010PressedSilver.png");
            table.RibbonControl.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x3e3f3f), factory.GetColor(0x4e4e4e));
            table.RibbonControl.InnerBorder = LinearGradientColorTable.Empty;
            table.RibbonControl.TabsBackground = new LinearGradientColorTable(factory.GetColor(0x717171));
            table.RibbonControl.TabsGlassBackground = new LinearGradientColorTable(Color.Transparent, factory.GetColor(0x494949));
            table.RibbonControl.TabDividerBorder = Color.Empty;
            table.RibbonControl.TabDividerBorderLight = Color.Empty;
            table.RibbonControl.CornerSize = 1;
            table.RibbonControl.PanelTopBackgroundHeight = 0f;
            table.RibbonControl.PanelTopBackground = new LinearGradientColorTable(factory.GetColor(0xc9c9c9), factory.GetColor(0xa3a3a3));
            table.RibbonControl.PanelBottomBackground = null;
            table.ItemGroup.OuterBorder = LinearGradientColorTable.Empty;
            table.ItemGroup.InnerBorder = LinearGradientColorTable.Empty;
            table.ItemGroup.TopBackground = LinearGradientColorTable.Empty;
            table.ItemGroup.BottomBackground = LinearGradientColorTable.Empty;
            table.ItemGroup.ItemGroupDividerDark = Color.Empty;
            table.ItemGroup.ItemGroupDividerLight = Color.Empty;
            table.RibbonBar.Default = GetRibbonBar(factory);
            table.RibbonBar.MouseOver = GetRibbonBarMouseOver(factory);
            table.RibbonBar.Expanded = GetRibbonBarExpanded(factory);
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
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb1bac4));
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Blue);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueBlueWithBackground(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb1bac4));
            buttonItemBlueOrange.MouseOverSplitInactive = buttonItemBlueOrange.Default;
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.BlueWithBackground);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueMagenta(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb1bac4));
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Magenta);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2007ColorTableFactory.GetButtonItemBlueMagentaWithBackground(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb1bac4));
            buttonItemBlueOrange.MouseOverSplitInactive = buttonItemBlueOrange.Default;
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.MagentaWithBackground);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            buttonItemBlueOrange = Office2010BlueFactory.GetButtonItemOffice2007WithBackground(factory);
            buttonItemBlueOrange.MouseOverSplitInactive = new Office2007ButtonItemStateColorTable();
            buttonItemBlueOrange.MouseOverSplitInactive.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xb1bac4));
            buttonItemBlueOrange.Name = Enum.GetName(typeof(eButtonColor), eButtonColor.Office2007WithBackground);
            table.ButtonItemColors.Add(buttonItemBlueOrange);
            table.ButtonItemColors.Add(ButtonItemStaticColorTables.CreateBlueOrbColorTable(factory));
            table.BackstageButtonItemColors.Clear();
            table.BackstageButtonItemColors.Add(GetButtonItemBackstageDefault(factory));
            table.ContextualTables.Add(Office2007ColorTable.GetContextualKey(typeof(Office2007ButtonItemColorTable), "StatusBar"), GetButtonItemStatusBar(factory));
            table.NavigationPaneButtonItemColors.Clear();
            table.NavigationPaneButtonItemColors.Add(GetNavigationPaneButtonItemTable(factory));
            table.RibbonTabItemColors.Clear();
            Office2007RibbonTabItemColorTable ribbonTabItemDefault = GetRibbonTabItemDefault(factory);
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Default);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            ribbonTabItemDefault = GetRibbonTabItemMagenta(factory);
            ribbonTabItemDefault.CornerSize = 2;
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Magenta);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            ribbonTabItemDefault = GetRibbonTabItemBlueGreen(factory);
            ribbonTabItemDefault.CornerSize = 2;
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Green);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            ribbonTabItemDefault = GetRibbonTabItemBlueOrange(factory);
            ribbonTabItemDefault.CornerSize = 2;
            ribbonTabItemDefault.Name = Enum.GetName(typeof(eRibbonTabColor), eRibbonTabColor.Orange);
            table.RibbonTabItemColors.Add(ribbonTabItemDefault);
            table.RibbonTabGroupColors.Clear();
            Office2007RibbonTabGroupColorTable ribbonTabGroupDefault = Office2010BlueFactory.GetRibbonTabGroupDefault(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Default);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            ribbonTabGroupDefault = Office2010BlueFactory.GetRibbonTabGroupMagenta(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Magenta);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            ribbonTabGroupDefault = Office2010BlueFactory.GetRibbonTabGroupGreen(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Green);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            ribbonTabGroupDefault = Office2010BlueFactory.GetRibbonTabGroupOrange(factory);
            ribbonTabGroupDefault.Name = Enum.GetName(typeof(eRibbonTabGroupColor), eRibbonTabGroupColor.Orange);
            table.RibbonTabGroupColors.Add(ribbonTabGroupDefault);
            table.Bar.ToolbarTopBackground = new LinearGradientColorTable(factory.GetColor(0x4b4b4b), factory.GetColor(0x3f3f3f));
            table.Bar.ToolbarBottomBackground = new LinearGradientColorTable(factory.GetColor(0x3f3f3f), factory.GetColor(0x333333));
            table.Bar.ToolbarBottomBorder = factory.GetColor(0x525252);
            table.Bar.PopupToolbarBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.Bar.PopupToolbarBorder = factory.GetColor(0xa7abb0);
            table.Bar.StatusBarTopBorder = factory.GetColor(0x2c2c2c);
            table.Bar.StatusBarTopBorderLight = factory.GetColor(Color.FromArgb(0x20, Color.White));
            table.Bar.StatusBarAltBackground.Clear();
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x4b4b4b), 0f));
            table.Bar.StatusBarAltBackground.Add(new BackgroundColorBlend(factory.GetColor(0x333333), 1f));
            table.Menu.Background = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.Menu.Border = new LinearGradientColorTable(factory.GetColor(0xa7abb0), Color.Empty);
            table.Menu.Side = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.Menu.SideBorder = new LinearGradientColorTable(factory.GetColor(0xe2e4e7), Color.Empty);
            table.Menu.SideBorderLight = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.Menu.SideUnused = new LinearGradientColorTable(factory.GetColor(0xe5e5e5), Color.Empty);
            table.Menu.FileBackgroundBlend.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xffffff), 0f), new BackgroundColorBlend(factory.GetColor(0xffffff), 1f) };
            table.Menu.FileBackgroundBlend.AddRange(items);
            table.Menu.FileContainerBorder = factory.GetColor(0xa7abb0);
            table.Menu.FileContainerBorderLight = Color.Transparent;
            table.Menu.FileColumnOneBackground = factory.GetColor(0xffffff);
            table.Menu.FileColumnOneBorder = factory.GetColor(0xa7abb0);
            table.Menu.FileColumnTwoBackground = factory.GetColor(0xffffff);
            table.Menu.FileBottomContainerBackgroundBlend.Clear();
            table.ComboBox.Default.Background = factory.GetColor(0xc6c6c6);
            table.ComboBox.Default.Border = factory.GetColor(0x919191);
            table.ComboBox.Default.ExpandBackground = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderInner = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandBorderOuter = new LinearGradientColorTable();
            table.ComboBox.Default.ExpandText = factory.GetColor(0x505153);
            table.ComboBox.DefaultStandalone.Background = factory.GetColor(0xffffff);
            int color = 0x313131;
            table.ComboBox.DefaultStandalone.Border = factory.GetColor(color);
            table.ComboBox.DefaultStandalone.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xe2e2e2), factory.GetColor(0xc4c4c4), 90);
            table.ComboBox.DefaultStandalone.ExpandBorderInner = LinearGradientColorTable.Empty;
            table.ComboBox.DefaultStandalone.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0x919191), Color.Empty, 90);
            table.ComboBox.DefaultStandalone.ExpandText = factory.GetColor(0x555658);
            table.ComboBox.MouseOver.Background = factory.GetColor(0xffffff);
            table.ComboBox.MouseOver.Border = factory.GetColor(0x919191);
            table.ComboBox.MouseOver.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xf5e4a1), factory.GetColor(0xf6eec9), 90);
            table.ComboBox.MouseOver.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xfbf6e3));
            table.ComboBox.MouseOver.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xe8c14f), Color.Empty, 90);
            table.ComboBox.MouseOver.ExpandText = factory.GetColor(0x5c5641);
            table.ComboBox.DroppedDown.Background = factory.GetColor(0xffffff);
            table.ComboBox.DroppedDown.Border = factory.GetColor(0x919191);
            table.ComboBox.DroppedDown.ExpandBackground = new LinearGradientColorTable(factory.GetColor(0xe4c9a7), factory.GetColor(0xefbc61), 90);
            table.ComboBox.DroppedDown.ExpandBorderInner = new LinearGradientColorTable(factory.GetColor(0xd4c0a9), factory.GetColor(0xeff1b9), 90);
            table.ComboBox.DroppedDown.ExpandBorderOuter = new LinearGradientColorTable(factory.GetColor(0xc2923b), Color.Empty, 90);
            table.ComboBox.DroppedDown.ExpandText = factory.GetColor(0x454f5a);
            table.DialogLauncher.Default.DialogLauncher = factory.GetColor(0x6b6b6b);
            table.DialogLauncher.Default.DialogLauncherShade = Color.Transparent;
            table.DialogLauncher.MouseOver.DialogLauncher = factory.GetColor(0x968c64);
            table.DialogLauncher.MouseOver.DialogLauncherShade = Color.Transparent;
            table.DialogLauncher.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf1df99), factory.GetColor(0xf1d77b));
            table.DialogLauncher.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf1d77b), factory.GetColor(0xf1e3af));
            table.DialogLauncher.MouseOver.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xfaf5e2), factory.GetColor(0xfaf7ee));
            table.DialogLauncher.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xe5bf4b), Color.Empty);
            table.DialogLauncher.Pressed.DialogLauncher = factory.GetColor(0x6b737d);
            table.DialogLauncher.Pressed.DialogLauncherShade = Color.FromArgb(0x80, factory.GetColor(0xffffff));
            table.DialogLauncher.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xe4c8a5), factory.GetColor(0xedc891));
            table.DialogLauncher.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xeebc62), factory.GetColor(0xeee48b));
            table.DialogLauncher.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xd4bfa8), factory.GetColor(0xeff1c2));
            table.DialogLauncher.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0xc2923b), factory.GetColor(0xc2b462));
            table.SystemButton.Default = new Office2007SystemButtonStateColorTable();
            table.SystemButton.Default.Foreground = new LinearGradientColorTable(factory.GetColor(0xdcdcdc));
            table.SystemButton.Default.LightShade = Color.Empty;
            table.SystemButton.Default.DarkShade = factory.GetColor(0x525565);
            table.SystemButton.MouseOver = new Office2007SystemButtonStateColorTable();
            table.SystemButton.MouseOver.Foreground = new LinearGradientColorTable(factory.GetColor(0xdcdcdc));
            table.SystemButton.MouseOver.LightShade = Color.Empty;
            table.SystemButton.MouseOver.DarkShade = factory.GetColor(0x525565);
            table.SystemButton.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0x949494), factory.GetColor(0x8b8b8b));
            table.SystemButton.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x8b8b8b), factory.GetColor(0x777777));
            table.SystemButton.MouseOver.TopHighlight = null;
            table.SystemButton.MouseOver.BottomHighlight = null;
            table.SystemButton.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x515151));
            table.SystemButton.MouseOver.InnerBorder = LinearGradientColorTable.Empty;
            table.SystemButton.Pressed = new Office2007SystemButtonStateColorTable();
            table.SystemButton.Pressed.Foreground = new LinearGradientColorTable(factory.GetColor(0xdcdcdc));
            table.SystemButton.Pressed.LightShade = Color.Empty;
            table.SystemButton.Pressed.DarkShade = factory.GetColor(0x525565);
            table.SystemButton.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0x686868));
            table.SystemButton.Pressed.TopHighlight = null;
            table.SystemButton.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x717171));
            table.SystemButton.Pressed.BottomHighlight = null;
            table.SystemButton.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x515151));
            table.SystemButton.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0x636363));
            table.SystemButtonClose = new Office2007SystemButtonColorTable();
            table.SystemButtonClose.Default = new Office2007SystemButtonStateColorTable();
            table.SystemButtonClose.Default.Foreground = new LinearGradientColorTable(factory.GetColor(0xdcdcdc));
            table.SystemButtonClose.Default.LightShade = Color.Empty;
            table.SystemButtonClose.Default.DarkShade = factory.GetColor(0x525565);
            table.SystemButtonClose.MouseOver = new Office2007SystemButtonStateColorTable();
            table.SystemButtonClose.MouseOver.Foreground = new LinearGradientColorTable(factory.GetColor(0xdcdcdc));
            table.SystemButtonClose.MouseOver.LightShade = Color.Empty;
            table.SystemButtonClose.MouseOver.DarkShade = factory.GetColor(0x9b3d3d);
            table.SystemButtonClose.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xff8482), factory.GetColor(0xfb7f7e));
            table.SystemButtonClose.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf67979), factory.GetColor(0xe36162));
            table.SystemButtonClose.MouseOver.TopHighlight = null;
            table.SystemButtonClose.MouseOver.BottomHighlight = null;
            table.SystemButtonClose.MouseOver.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9b3d3d));
            table.SystemButtonClose.MouseOver.InnerBorder = LinearGradientColorTable.Empty;
            table.SystemButtonClose.Pressed = new Office2007SystemButtonStateColorTable();
            table.SystemButtonClose.Pressed.Foreground = new LinearGradientColorTable(factory.GetColor(0xdcdcdc));
            table.SystemButtonClose.Pressed.LightShade = Color.Empty;
            table.SystemButtonClose.Pressed.DarkShade = factory.GetColor(0x9b3d3d);
            table.SystemButtonClose.Pressed.TopBackground = new LinearGradientColorTable(factory.GetColor(0xf27776));
            table.SystemButtonClose.Pressed.TopHighlight = null;
            table.SystemButtonClose.Pressed.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xf27776));
            table.SystemButtonClose.Pressed.BottomHighlight = null;
            table.SystemButtonClose.Pressed.OuterBorder = new LinearGradientColorTable(factory.GetColor(0x9b3d3d));
            table.SystemButtonClose.Pressed.InnerBorder = new LinearGradientColorTable(factory.GetColor(0xda6163));
            table.Form.Active.BorderColors = new Color[] { factory.GetColor(0x636363), factory.GetColor(0x838383), factory.GetColor(0x777777), factory.GetColor(0x777777), factory.GetColor(0x777777) };
            table.Form.Inactive.BorderColors = new Color[] { factory.GetColor(0x777777), factory.GetColor(0x9e9e9e), factory.GetColor(0x9e9e9e), factory.GetColor(0x9e9e9e), factory.GetColor(0x9e9e9e) };
            table.Form.Active.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0x797979), factory.GetColor(0x797979));
            table.Form.Active.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0x787878), factory.GetColor(0x717171));
            table.Form.Active.CaptionBottomBorder = new Color[] { factory.GetColor(0x5e5e5e), factory.GetColor(0x838383) };
            table.Form.Active.CaptionText = factory.GetColor(0xffffff);
            table.Form.Active.CaptionTextExtra = factory.GetColor(0xe2e2e2);
            table.Form.Inactive.CaptionTopBackground = new LinearGradientColorTable(factory.GetColor(0x9e9e9e));
            table.Form.Inactive.CaptionBottomBackground = new LinearGradientColorTable(factory.GetColor(0x9e9e9e));
            table.Form.Inactive.CaptionText = factory.GetColor(0xd4d4d4);
            table.Form.Inactive.CaptionTextExtra = factory.GetColor(0xd4d4d4);
            table.Form.BackColor = factory.GetColor(0xd3d3d3);
            table.Form.TextColor = factory.GetColor(0);
            table.Form.MdiClientBackgroundImage = BarFunctions.LoadBitmap("SystemImages.Office2010BlackClientBackground.png");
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
            table.QuickAccessToolbar.Standalone.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x797979));
            table.QuickAccessToolbar.Standalone.OutterBorderColor = factory.GetColor(0x848484);
            table.QuickAccessToolbar.Standalone.MiddleBorderColor = Color.Empty;
            table.QuickAccessToolbar.Standalone.InnerBorderColor = Color.Empty;
            table.QuickAccessToolbar.QatCustomizeMenuLabelBackground = factory.GetColor(0xf0f2f5);
            table.QuickAccessToolbar.QatCustomizeMenuLabelText = factory.GetColor(0x3b3b3b);
            table.QuickAccessToolbar.Active.GlassBorder = LinearGradientColorTable.Empty;
            table.QuickAccessToolbar.Inactive.GlassBorder = LinearGradientColorTable.Empty;
            table.TabControl.Default = new Office2007TabItemStateColorTable();
            table.TabControl.Default.TopBackground = new LinearGradientColorTable(factory.GetColor(0x919191), factory.GetColor(0x7e7e7e));
            table.TabControl.Default.BottomBackground = new LinearGradientColorTable(factory.GetColor(0x7e7e7e), factory.GetColor(0x6c6c6c));
            table.TabControl.Default.InnerBorder = factory.GetColor(0x919191);
            table.TabControl.Default.OuterBorder = factory.GetColor(color);
            table.TabControl.Default.Text = factory.GetColor(0xffffff);
            table.TabControl.MouseOver = new Office2007TabItemStateColorTable();
            table.TabControl.MouseOver.TopBackground = new LinearGradientColorTable(factory.GetColor(0xc1c1c1), factory.GetColor(0xaeaeae));
            table.TabControl.MouseOver.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xaeaeae), factory.GetColor(0x919191));
            table.TabControl.MouseOver.InnerBorder = factory.GetColor(0x919191);
            table.TabControl.MouseOver.OuterBorder = factory.GetColor(0x343434);
            table.TabControl.MouseOver.Text = factory.GetColor(0);
            table.TabControl.Selected = new Office2007TabItemStateColorTable();
            table.TabControl.Selected.TopBackground = new LinearGradientColorTable(factory.GetColor(0x919191), factory.GetColor(0xffffff));
            table.TabControl.Selected.BottomBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xffffff));
            table.TabControl.Selected.InnerBorder = factory.GetColor(0x919191);
            table.TabControl.Selected.OuterBorder = factory.GetColor(0x343434);
            table.TabControl.Selected.Text = factory.GetColor(0);
            table.TabControl.TabBackground = new LinearGradientColorTable(factory.GetColor(0x6a6a6a), Color.Empty);
            table.TabControl.TabPanelBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.TabControl.TabPanelBorder = factory.GetColor(color);
            Office2007CheckBoxColorTable checkBoxItem = table.CheckBoxItem;
            checkBoxItem.Default.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xf2f3f5), Color.Empty);
            checkBoxItem.Default.CheckBorder = factory.GetColor(0x898b8c);
            checkBoxItem.Default.CheckInnerBackground = new LinearGradientColorTable(factory.GetColor(0xe8e9eb), factory.GetColor(0xf3f3f4));
            checkBoxItem.Default.CheckInnerBorder = factory.GetColor(0xb6b8ba);
            checkBoxItem.Default.CheckSign = new LinearGradientColorTable(factory.GetColor(0x717374), Color.Empty);
            checkBoxItem.Default.Text = factory.GetColor(0);
            checkBoxItem.MouseOver.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xfcf1c2), Color.Empty);
            checkBoxItem.MouseOver.CheckBorder = factory.GetColor(0xcf9037);
            checkBoxItem.MouseOver.CheckInnerBackground = new LinearGradientColorTable(factory.GetColor(0xfaecc8), factory.GetColor(0xfcf3dd));
            checkBoxItem.MouseOver.CheckInnerBorder = factory.GetColor(0xfcad5d);
            checkBoxItem.MouseOver.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4b4944), Color.Empty);
            checkBoxItem.MouseOver.Text = factory.GetColor(0);
            checkBoxItem.Pressed.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xfce7bd));
            checkBoxItem.Pressed.CheckBorder = factory.GetColor(0xc26d1d);
            checkBoxItem.Pressed.CheckInnerBackground = new LinearGradientColorTable(factory.GetColor(0xfae0a2), factory.GetColor(0xfdf2d7));
            checkBoxItem.Pressed.CheckInnerBorder = factory.GetColor(0xfca558);
            checkBoxItem.Pressed.CheckSign = new LinearGradientColorTable(factory.GetColor(0x4b4944), Color.Empty);
            checkBoxItem.Pressed.Text = factory.GetColor(0x3b3b3b);
            checkBoxItem.Disabled.CheckBackground = new LinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            checkBoxItem.Disabled.CheckBorder = factory.GetColor(0xb6b8ba);
            checkBoxItem.Disabled.CheckInnerBackground = new LinearGradientColorTable(factory.GetColor(0xf8f8f9));
            checkBoxItem.Disabled.CheckInnerBorder = factory.GetColor(0xdfe0e0);
            checkBoxItem.Disabled.CheckSign = new LinearGradientColorTable(factory.GetColor(0xb1b3b4), Color.Empty);
            checkBoxItem.Disabled.Text = factory.GetColor(0x8d8d8d);
            InitializeScrollBarColorTable(table, factory);
            InitializeAppScrollBarColorTable(table, factory);
            Office2007ProgressBarColorTable progressBarItem = table.ProgressBarItem;
            progressBarItem.BackgroundColors = new GradientColorTable(0x87898b, 0x979897);
            progressBarItem.OuterBorder = factory.GetColor(0x373739);
            progressBarItem.InnerBorder = factory.GetColor(0xa6a6a6);
            progressBarItem.Chunk = new GradientColorTable(0x69922a, 0xe7f2d4, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xeeffd7)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0x8db254)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0x69922b)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray2);
            progressBarItem.ChunkShadow = new GradientColorTable(0x7d7e7f, 0x909190, 0);
            progressBarItem = table.ProgressBarItemPaused;
            progressBarItem.BackgroundColors = new GradientColorTable(0x87898b, 0x979897);
            progressBarItem.OuterBorder = factory.GetColor(0x373739);
            progressBarItem.InnerBorder = factory.GetColor(0xa6a6a6);
            progressBarItem.Chunk = new GradientColorTable(0xaea700, 0xfffdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xfffba3)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd2ca00)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfef400)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray3);
            progressBarItem.ChunkShadow = new GradientColorTable(0x7d7e7f, 0x909190, 0);
            progressBarItem = table.ProgressBarItemError;
            progressBarItem.BackgroundColors = new GradientColorTable(0x87898b, 0x979897);
            progressBarItem.OuterBorder = factory.GetColor(0x373739);
            progressBarItem.InnerBorder = factory.GetColor(0xa6a6a6);
            progressBarItem.Chunk = new GradientColorTable(0xd20000, 0xffcdcd, 0);
            progressBarItem.ChunkOverlay = new GradientColorTable();
            progressBarItem.ChunkOverlay.LinearGradientAngle = 90;
            BackgroundColorBlend[] blendArray4 = new BackgroundColorBlend[] { new BackgroundColorBlend(Color.FromArgb(0xc0, factory.GetColor(0xff8f8f)), 0f), new BackgroundColorBlend(Color.FromArgb(0x80, factory.GetColor(0xd20000)), 0.5f), new BackgroundColorBlend(Color.FromArgb(0x40, factory.GetColor(0xfe0000)), 0.5f), new BackgroundColorBlend(Color.Transparent, 1f) };
            progressBarItem.ChunkOverlay.Colors.AddRange(blendArray4);
            progressBarItem.ChunkShadow = new GradientColorTable(0x7d7e7f, 0x909190, 0);
            Office2007GalleryColorTable gallery = table.Gallery;
            gallery.GroupLabelBackground = factory.GetColor(0xf0f2f5);
            gallery.GroupLabelText = factory.GetColor(0x3b3b3b);
            gallery.GroupLabelBorder = factory.GetColor(0xf0f2f5);
            table.LegacyColors.BarBackground = factory.GetColor(0xc9c9c9);
            table.LegacyColors.BarBackground2 = factory.GetColor(0xa3a3a3);
            table.LegacyColors.BarStripeColor = factory.GetColor(0x525252);
            table.LegacyColors.BarCaptionBackground = factory.GetColor(0x686868);
            table.LegacyColors.BarCaptionBackground2 = Color.Empty;
            table.LegacyColors.BarCaptionInactiveBackground = factory.GetColor(0x7c7c7c);
            table.LegacyColors.BarCaptionInactiveBackground2 = Color.Empty;
            table.LegacyColors.BarCaptionInactiveText = factory.GetColor(0xffffff);
            table.LegacyColors.BarCaptionText = factory.GetColor(0xffffff);
            table.LegacyColors.BarFloatingBorder = factory.GetColor(0x444444);
            table.LegacyColors.BarPopupBackground = factory.GetColor(0xffffff);
            table.LegacyColors.BarPopupBorder = factory.GetColor(0xa7abb0);
            table.LegacyColors.ItemBackground = Color.Empty;
            table.LegacyColors.ItemBackground2 = Color.Empty;
            table.LegacyColors.ItemCheckedBackground = factory.GetColor(0xfcd578);
            table.LegacyColors.ItemCheckedBackground2 = factory.GetColor(0xfbc84f);
            table.LegacyColors.ItemCheckedBorder = factory.GetColor(0xbb5503);
            table.LegacyColors.ItemCheckedText = factory.GetColor(0);
            table.LegacyColors.ItemDisabledBackground = Color.Empty;
            table.LegacyColors.ItemDisabledText = factory.GetColor(0x8d8d8d);
            table.LegacyColors.ItemExpandedShadow = Color.Empty;
            table.LegacyColors.ItemExpandedBackground = factory.GetColor(0xe3effe);
            table.LegacyColors.ItemExpandedBackground2 = factory.GetColor(0x99bff0);
            table.LegacyColors.ItemExpandedText = factory.GetColor(0);
            table.LegacyColors.ItemHotBackground = factory.GetColor(0xfff5cc);
            table.LegacyColors.ItemHotBackground2 = factory.GetColor(0xffdb75);
            table.LegacyColors.ItemHotBorder = factory.GetColor(0xffbd69);
            table.LegacyColors.ItemHotText = factory.GetColor(0x3b3b3b);
            table.LegacyColors.ItemPressedBackground = factory.GetColor(0xfc973d);
            table.LegacyColors.ItemPressedBackground2 = factory.GetColor(0xffb85e);
            table.LegacyColors.ItemPressedBorder = factory.GetColor(0xfb8c3c);
            table.LegacyColors.ItemPressedText = factory.GetColor(0x3b3b3b);
            table.LegacyColors.ItemSeparator = factory.GetColor(0x868b91);
            table.LegacyColors.ItemSeparatorShade = Color.FromArgb(0xc0, factory.GetColor(0xfdfdfe));
            table.LegacyColors.ItemText = factory.GetColor(0);
            table.LegacyColors.MenuBackground = factory.GetColor(0xffffff);
            table.LegacyColors.MenuBackground2 = Color.Empty;
            table.LegacyColors.MenuBarBackground = factory.GetColor(0xc9c9c9);
            table.LegacyColors.MenuBorder = factory.GetColor(0xa7abb0);
            table.LegacyColors.ItemExpandedBorder = table.LegacyColors.MenuBorder;
            table.LegacyColors.MenuSide = factory.GetColor(0xffffff);
            table.LegacyColors.MenuSide2 = Color.Empty;
            table.LegacyColors.MenuUnusedBackground = table.LegacyColors.MenuBackground;
            table.LegacyColors.MenuUnusedSide = factory.GetColor(0xdadada);
            table.LegacyColors.MenuUnusedSide2 = Color.Empty;
            table.LegacyColors.ItemDesignTimeBorder = Color.Black;
            table.LegacyColors.BarDockedBorder = factory.GetColor(0x5e5e5e);
            table.LegacyColors.DockSiteBackColor = factory.GetColor(0xc9c9c9);
            table.LegacyColors.DockSiteBackColor2 = Color.Empty;
            table.LegacyColors.CustomizeBackground = factory.GetColor(0x848484);
            table.LegacyColors.CustomizeBackground2 = factory.GetColor(0x797979);
            table.LegacyColors.CustomizeText = factory.GetColor(0);
            table.LegacyColors.PanelBackground = factory.GetColor(0xc9c9c9);
            table.LegacyColors.PanelBackground2 = factory.GetColor(0xa3a3a3);
            table.LegacyColors.PanelText = factory.GetColor(0);
            table.LegacyColors.PanelBorder = factory.GetColor(0x303030);
            table.LegacyColors.ExplorerBarBackground = factory.GetColor(0xcfcfcf);
            table.LegacyColors.ExplorerBarBackground2 = factory.GetColor(0xc9c9c9);
            table.LegacyColors.SplitterBackground = factory.GetColor(0x666666);
            table.LegacyColors.SplitterBackground2 = factory.GetColor(0x515151);
            table.LegacyColors.SplitterBorder = factory.GetColor(0x303030);
            table.LegacyColors.SplitterText = table.LegacyColors.SplitterBorder;
            table.NavigationPane.ButtonBackground = new GradientColorTable();
            table.NavigationPane.ButtonBackground.Colors.Add(new BackgroundColorBlend(factory.GetColor(0x5b5b5b), 0f));
            table.SuperTooltip.BackgroundColors = new LinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xe4e4f0));
            table.SuperTooltip.TextColor = factory.GetColor(0x4c4c4c);
            table.Slider = GetSliderTable(factory);
            table.ContextualTables.Add(Office2007ColorTable.GetContextualKey(typeof(Office2007SliderColorTable), typeof(Bar)) + "+StatusBar", GetSliderTableStatusBar(factory));
            Office2007ColorTable.InitRangeSlider(table, factory);
            table.ListViewEx.Border = factory.GetColor(color);
            table.ListViewEx.ColumnBackground = new LinearGradientColorTable(factory.GetColor(0xeaeaea), factory.GetColor(0xdfdfdf));
            table.ListViewEx.ColumnSeparator = factory.GetColor(0x3b3b3b);
            table.ListViewEx.ColumnForeColor = factory.GetColor(0);
            table.ListViewEx.SelectionBackground = new LinearGradientColorTable(factory.GetColor(0xa7cdf0), Color.Empty);
            table.ListViewEx.SelectionBorder = factory.GetColor(0x58320f);
            table.DataGridView.ColumnHeaderNormalBorder = factory.GetColor(0x868b91);
            table.DataGridView.ColumnHeaderNormalBackground = new LinearGradientColorTable(factory.GetColor(0xebedf0), factory.GetColor(0xd5d8dc), 90);
            table.DataGridView.ColumnHeaderSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xf9d99f), factory.GetColor(0xf1c15f), 90);
            table.DataGridView.ColumnHeaderSelectedBorder = factory.GetColor(0xf29536);
            table.DataGridView.ColumnHeaderSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d), factory.GetColor(0xf2923a), 90);
            table.DataGridView.ColumnHeaderSelectedMouseOverBorder = factory.GetColor(0xf29536);
            table.DataGridView.ColumnHeaderMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xdfe2e4), factory.GetColor(0xbcc5d2), 90);
            table.DataGridView.ColumnHeaderMouseOverBorder = factory.GetColor(0x879fb7);
            table.DataGridView.ColumnHeaderPressedBackground = new LinearGradientColorTable(factory.GetColor(0xbcc5d2), factory.GetColor(0xdfe2e4), 90);
            table.DataGridView.ColumnHeaderPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.RowNormalBackground = new LinearGradientColorTable(factory.GetColor(0xebedf0));
            table.DataGridView.RowNormalBorder = factory.GetColor(0x868b91);
            table.DataGridView.RowSelectedBackground = new LinearGradientColorTable(factory.GetColor(0xffd58d));
            table.DataGridView.RowSelectedBorder = factory.GetColor(0xf29536);
            table.DataGridView.RowSelectedMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xf1c05c));
            table.DataGridView.RowSelectedMouseOverBorder = factory.GetColor(0xf29536);
            table.DataGridView.RowMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0xdfe2e4));
            table.DataGridView.RowMouseOverBorder = factory.GetColor(0x879fb7);
            table.DataGridView.RowPressedBackground = new LinearGradientColorTable(factory.GetColor(0xbbc4d1));
            table.DataGridView.RowPressedBorder = factory.GetColor(0xffffff);
            table.DataGridView.GridColor = factory.GetColor(0xaaaaaa);
            table.DataGridView.SelectorBackground = new LinearGradientColorTable(factory.GetColor(0xc6c6c6));
            table.DataGridView.SelectorBorder = factory.GetColor(0x909192);
            table.DataGridView.SelectorBorderDark = factory.GetColor(0xc3c3c3);
            table.DataGridView.SelectorBorderLight = factory.GetColor(0xf9f9f9);
            table.DataGridView.SelectorSign = new LinearGradientColorTable(factory.GetColor(0xf2f2f2));
            table.DataGridView.SelectorMouseOverBackground = new LinearGradientColorTable(factory.GetColor(0x8ba0b5));
            table.DataGridView.SelectorMouseOverBorder = factory.GetColor(0x9eb6ce);
            table.DataGridView.SelectorMouseOverBorderDark = factory.GetColor(0xb0cff7);
            table.DataGridView.SelectorMouseOverBorderLight = factory.GetColor(0xd5e4f2);
            table.DataGridView.SelectorMouseOverSign = new LinearGradientColorTable(factory.GetColor(0xf9fafb), factory.GetColor(0xd7dae2));
            table.SideBar.Background = new LinearGradientColorTable(factory.GetColor(Color.White));
            table.SideBar.Border = factory.GetColor(color);
            table.SideBar.SideBarPanelItemText = factory.GetColor(0x3b3b3b);
            table.SideBar.SideBarPanelItemDefault = new GradientColorTable();
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xdbe1e7), 0f));
            table.SideBar.SideBarPanelItemDefault.Colors.Add(new BackgroundColorBlend(factory.GetColor(0xbbc3cd), 1f));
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
            CrumbBarItemViewStateColorTable table8 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Default = table8;
            table8.Foreground = factory.GetColor(0x3b3b3b);
            table8 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOver = table8;
            table8.Foreground = factory.GetColor(0x3b3b3b);
            table8.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray5 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFCD9"), 0f), new BackgroundColorBlend(factory.GetColor("FFE78D"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFD748"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFE793"), 1f) };
            table8.Background.AddRange(blendArray5);
            table8.Border = factory.GetColor("FFB8A98E");
            table8.BorderLight = factory.GetColor("90FFFFFF");
            table8 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.MouseOverInactive = table8;
            table8.Foreground = factory.GetColor(0x3b3b3b);
            table8.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray6 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFFFFDEC"), 0f), new BackgroundColorBlend(factory.GetColor("FFFFF4CA"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFEBA6"), 0.4f), new BackgroundColorBlend(factory.GetColor("FFFFF2C5"), 1f) };
            table8.Background.AddRange(blendArray6);
            table8.Border = factory.GetColor("FF8E8F8F");
            table8.BorderLight = factory.GetColor("90FFFFFF");
            table8 = new CrumbBarItemViewStateColorTable();
            table.CrumbBarItemView.Pressed = table8;
            table8.Foreground = factory.GetColor(0x3b3b3b);
            table8.Background = new BackgroundColorBlendCollection();
            BackgroundColorBlend[] blendArray7 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor("FFC59B61"), 0f), new BackgroundColorBlend(factory.GetColor("FFEEB469"), 0.1f), new BackgroundColorBlend(factory.GetColor("FFFCA060"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFB8E3D"), 0.6f), new BackgroundColorBlend(factory.GetColor("FFFEBB60"), 1f) };
            table8.Background.AddRange(blendArray7);
            table8.Border = factory.GetColor("FF8B7654");
            table8.BorderLight = factory.GetColor("408B7654");
            table.WarningBox.BackColor = factory.GetColor(factory.GetColor(0xd3d3d3));
            table.WarningBox.WarningBorderColor = factory.GetColor(color);
            table.WarningBox.WarningBackColor1 = factory.GetColor(0xfefefe);
            table.WarningBox.WarningBackColor2 = factory.GetColor(0xe5e9ee);
            ColorDef[] defArray = new ColorDef[] { new ColorDef(factory.GetColor(0xb0b6be)), new ColorDef(factory.GetColor(0x363636)), new ColorDef(factory.GetColor(0xc7cbd1)), new ColorDef(factory.GetColor(0xb0b6be)), new ColorDef(factory.GetColor(0xffffff)), new ColorDef(factory.GetColor(0xc7cbd1)), new ColorDef(factory.GetColor(0xe8eaec)), new ColorDef(factory.GetColor(0xc7cbd1)), new ColorDef(factory.GetColor(0xe8eaec)) };
            defArray[9] = new ColorDef(factory.GetColor(0x4c535c));
            defArray[10] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colors = new Color[] { factory.GetColor(0xcfd2d8), factory.GetColor(0xb0b6be) };
            float[] cPositions = new float[2];
            cPositions[1] = 1f;
            defArray[11] = new ColorDef(colors, cPositions, 90f);
            defArray[12] = new ColorDef(factory.GetColor(0));
            defArray[13] = new ColorDef(factory.GetColor(0xb0b6be));
            defArray[14] = new ColorDef(factory.GetColor(0));
            defArray[15] = new ColorDef(factory.GetColor(0xffffff));
            defArray[0x10] = new ColorDef(factory.GetColor(0xf5f5f5));
            defArray[0x11] = new ColorDef(factory.GetColor(0xeb8900));
            defArray[0x12] = new ColorDef(factory.GetColor(0));
            Color[] colorArray5 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray1 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray[0x13] = new ColorDef(colorArray5, singleArray1, 90f);
            Color[] colorArray6 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray2 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray[20] = new ColorDef(colorArray6, singleArray2, 90f);
            defArray[0x15] = new ColorDef(factory.GetColor(0xeb8900));
            table.CalendarView.WeekDayViewColors = defArray;
            ColorDef[] defArray2 = new ColorDef[] { new ColorDef(factory.GetColor(0xffffff)), new ColorDef(factory.GetColor(0x363636)), new ColorDef(factory.GetColor(0xb8b8b8)), new ColorDef(factory.GetColor(0xb8b8b8)) };
            Color[] colorArray7 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray3 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray2[4] = new ColorDef(colorArray7, singleArray3, 90f);
            defArray2[5] = new ColorDef(factory.GetColor(0xeb8900));
            table.CalendarView.TimeRulerColors = defArray2;
            ColorDef[] defArray3 = new ColorDef[] { new ColorDef(factory.GetColor(0x9199a4)) };
            Color[] colorArray8 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd3d6da), factory.GetColor(0xb4bac1), factory.GetColor(0xcbced4) };
            float[] singleArray4 = new float[] { 0f, 0.55f, 0.58f, 1f };
            defArray3[1] = new ColorDef(colorArray8, singleArray4);
            defArray3[2] = new ColorDef(factory.GetColor(0x616a76));
            defArray3[3] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray9 = new Color[] { factory.GetColor(0xdcdfe2), factory.GetColor(0xd2d5da), factory.GetColor(0xb7bcc3), factory.GetColor(0xcaced4) };
            float[] singleArray5 = new float[] { 0f, 0.6f, 0.6f, 1f };
            defArray3[4] = new ColorDef(colorArray9, singleArray5, 0f);
            defArray3[5] = new ColorDef(factory.GetColor(0));
            defArray3[6] = new ColorDef(factory.GetColor(0x9199a4));
            defArray3[7] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray3[8] = new ColorDef(factory.GetColor(0));
            defArray3[9] = new ColorDef(factory.GetColor(0x9199a4));
            defArray3[10] = new ColorDef(factory.GetColor(0xe8eaec));
            defArray3[11] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[12] = new ColorDef(factory.GetColor(0xc7cbd1));
            defArray3[13] = new ColorDef(factory.GetColor(0x9199a4));
            Color[] colorArray10 = new Color[] { factory.GetColor(0xcfd2d8), factory.GetColor(0xb0b6be) };
            float[] numArray2 = new float[2];
            numArray2[1] = 1f;
            defArray3[14] = new ColorDef(colorArray10, numArray2, 90f);
            defArray3[15] = new ColorDef(factory.GetColor(0));
            defArray3[0x10] = new ColorDef(factory.GetColor(0xb0b6be));
            defArray3[0x11] = new ColorDef(factory.GetColor(0));
            defArray3[0x12] = new ColorDef(factory.GetColor(0xffffff));
            defArray3[0x13] = new ColorDef(factory.GetColor(0xeb8900));
            defArray3[20] = new ColorDef(factory.GetColor(0));
            Color[] colorArray11 = new Color[] { factory.GetColor(0xffed79), factory.GetColor(0xffd86b), factory.GetColor(0xffbb00), factory.GetColor(0xffea77) };
            float[] singleArray6 = new float[] { 0f, 0.55f, 58f, 1f };
            defArray3[0x15] = new ColorDef(colorArray11, singleArray6, 90f);
            defArray3[0x16] = new ColorDef(factory.GetColor(0));
            defArray3[0x17] = new ColorDef(factory.GetColor(0xffffff));
            table.CalendarView.MonthViewColors = defArray3;
            ColorDef[] defArray4 = new ColorDef[] { new ColorDef(factory.GetColor(0x4b71a2)) };
            Color[] colorArray12 = new Color[] { factory.GetColor(0xfdfeff), factory.GetColor(0xc1d3ea) };
            float[] numArray3 = new float[2];
            numArray3[1] = 1f;
            defArray4[1] = new ColorDef(colorArray12, numArray3, 90f);
            defArray4[2] = new ColorDef(factory.GetColor(0x28518e));
            Color[] colorArray13 = new Color[] { factory.GetColor(0xb1c5ec), factory.GetColor(0x759dda) };
            float[] numArray4 = new float[2];
            numArray4[1] = 1f;
            defArray4[3] = new ColorDef(colorArray13, numArray4, 90f);
            defArray4[4] = new ColorDef(factory.GetColor(0x2c6524));
            Color[] colorArray14 = new Color[] { factory.GetColor(0xc2e8bc), factory.GetColor(0x84d17b) };
            float[] numArray5 = new float[2];
            numArray5[1] = 1f;
            defArray4[5] = new ColorDef(colorArray14, numArray5, 90f);
            defArray4[6] = new ColorDef(factory.GetColor(0x8b3e0a));
            Color[] colorArray15 = new Color[] { factory.GetColor(0xf9c7a0), factory.GetColor(0xf49758) };
            float[] numArray6 = new float[2];
            numArray6[1] = 1f;
            defArray4[7] = new ColorDef(colorArray15, numArray6, 90f);
            defArray4[8] = new ColorDef(factory.GetColor(0x3e2771));
            Color[] colorArray16 = new Color[] { factory.GetColor(0xc5b5e6), factory.GetColor(0x957bd2) };
            float[] numArray7 = new float[2];
            numArray7[1] = 1f;
            defArray4[9] = new ColorDef(colorArray16, numArray7, 90f);
            defArray4[10] = new ColorDef(factory.GetColor(0x86171c));
            Color[] colorArray17 = new Color[] { factory.GetColor(0xf1aaac), factory.GetColor(0xe5676e) };
            float[] numArray8 = new float[2];
            numArray8[1] = 1f;
            defArray4[11] = new ColorDef(colorArray17, numArray8, 90f);
            defArray4[12] = new ColorDef(factory.GetColor(0x7c7814));
            Color[] colorArray18 = new Color[] { factory.GetColor(0xfffcaa), factory.GetColor(0xfff958) };
            float[] numArray9 = new float[2];
            numArray9[1] = 1f;
            defArray4[13] = new ColorDef(colorArray18, numArray9, 90f);
            defArray4[14] = new ColorDef(factory.GetColor(-1));
            defArray4[15] = new ColorDef(factory.GetColor(0xffffff));
            defArray4[0x10] = new ColorDef(factory.GetColor(0x800080));
            table.CalendarView.AppointmentColors = defArray4;
            table.SuperTab.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xe5e9ed), Color.Empty);
            table.SuperTab.InnerBorder = factory.GetColor(0xdfe3e8);
            table.SuperTab.OuterBorder = factory.GetColor(0x7f8388);
            table.SuperTab.ControlBoxDefault.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxMouseOver.Background = factory.GetColor(0xffe7a2);
            table.SuperTab.ControlBoxMouseOver.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            table.SuperTab.ControlBoxPressed.Background = factory.GetColor(0xfb8c3c);
            table.SuperTab.ControlBoxPressed.Border = factory.GetColor(0xffbd69);
            table.SuperTab.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            table.SuperTab.InsertMarker = factory.GetColor(0xff, 0x80);
            Color[] colorArray19 = new Color[] { factory.GetColor(0xeff1f3), factory.GetColor(0xe1e4e9), factory.GetColor(0xedeff2), factory.GetColor(0xeff1f3) };
            float[] positions = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.Normal.Background = new SuperTabLinearGradientColorTable(colorArray19, positions);
            table.SuperTabItem.Default.Normal.InnerBorder = factory.GetColor(0xdfe3e8);
            table.SuperTabItem.Default.Normal.OuterBorder = factory.GetColor(0x7f8388);
            table.SuperTabItem.Default.Normal.Text = factory.GetColor(0x4d5359);
            table.SuperTabItem.Default.Normal.CloseMarker = factory.GetColor(0x406f9f);
            table.SuperTabItem.Default.Disabled.Text = factory.GetColor(0x8d8d8d);
            table.SuperTabItem.Default.Disabled.Background.AdaptiveGradient = false;
            table.SuperTabItem.Default.Disabled.CloseMarker = factory.GetColor(0x8d8d8d);
            Color[] colorArray20 = new Color[] { factory.GetColor(0xe2e6eb), factory.GetColor(0xf9fafb), factory.GetColor(0xf9fafb), factory.GetColor(0xffffff) };
            float[] singleArray8 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.Selected.Background = new SuperTabLinearGradientColorTable(colorArray20, singleArray8);
            table.SuperTabItem.Default.Selected.InnerBorder = factory.GetColor(0xdfe3e8);
            table.SuperTabItem.Default.Selected.OuterBorder = factory.GetColor(0x7f8388);
            table.SuperTabItem.Default.Selected.Text = factory.GetColor(0x4d5359);
            table.SuperTabItem.Default.Selected.CloseMarker = factory.GetColor(0x406f9f);
            Color[] colorArray21 = new Color[] { factory.GetColor(0xdfe3e8), factory.GetColor(0xf7f8f9), factory.GetColor(0xf7f8f9), factory.GetColor(0xfefeff) };
            float[] singleArray9 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(colorArray21, singleArray9);
            table.SuperTabItem.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xf3f4f6);
            table.SuperTabItem.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0x868b91);
            table.SuperTabItem.Default.SelectedMouseOver.Text = factory.GetColor(0x4d5359);
            table.SuperTabItem.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x406f9f);
            Color[] colorArray22 = new Color[] { factory.GetColor(0xdfe3e8), factory.GetColor(0xf7f8f9), factory.GetColor(0xf7f8f9), factory.GetColor(0xfefeff) };
            float[] singleArray10 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.SuperTabItem.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colorArray22, singleArray10);
            table.SuperTabItem.Default.MouseOver.InnerBorder = factory.GetColor(0xf3f4f6);
            table.SuperTabItem.Default.MouseOver.OuterBorder = factory.GetColor(0x868b91);
            table.SuperTabItem.Default.MouseOver.Text = factory.GetColor(0x4d5359);
            table.SuperTabItem.Default.MouseOver.CloseMarker = factory.GetColor(0x406f9f);
            table.SuperTabItem.Left = table.SuperTabItem.Default;
            table.SuperTabItem.Bottom = table.SuperTabItem.Default;
            table.SuperTabItem.Right = table.SuperTabItem.Default;
            table.SuperTabPanel.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), Color.Empty);
            table.SuperTabPanel.Default.InnerBorder = factory.GetColor(0xdfe3e8);
            table.SuperTabPanel.Default.OuterBorder = factory.GetColor(0x4d5359);
            table.SuperTabPanel.Left = table.SuperTabPanel.Default;
            table.SuperTabPanel.Bottom = table.SuperTabPanel.Default;
            table.SuperTabPanel.Right = table.SuperTabPanel.Default;
            SuperTabStyleColorFactory.GetOffice2010BackstageBlackColorTable(table.Backstage, factory);
            SuperTabStyleColorFactory.GetOffice2010BackstageBlackItemColorTable(table.BackstageItem, factory);
            SuperTabStyleColorFactory.GetOffice2010BackstageBlackPanelColorTable(table.BackstagePanel, factory);
            SwitchButtonColorTable table9 = new SwitchButtonColorTable {
                BorderColor = factory.GetColor(0x919191),
                OffBackColor = factory.GetColor(0xc9c9c9),
                OffTextColor = factory.GetColor(0),
                OnBackColor = factory.GetColor(0x92d050),
                OnTextColor = factory.GetColor(0),
                SwitchBackColor = factory.GetColor(0xa4a4a4),
                SwitchBorderColor = factory.GetColor(0x555555),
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
            table.StyleClasses.Clear();
            ElementStyle fileMenuContainerStyle = new ElementStyle {
                Class = ElementStyleClassKeys.RibbonGalleryContainerKey,
                BorderColor = factory.GetColor(0x848484),
                Border = eStyleBorderType.Solid,
                BorderWidth = 1,
                CornerDiameter = 2,
                CornerType = eCornerType.Rounded,
                BackColor = factory.GetColor(0xbbbbbb)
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
            fileMenuContainerStyle = Office2010BlueFactory.GetRibbonClientPanelStyle(factory, eOffice2010ColorScheme.Black);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetListViewBorderStyle(table.ListViewEx);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetStatusBarAltStyle(table.Bar);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeStyle(factory.GetColor(color), Color.Empty);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnsHeaderStyle(table.DataGridView.ColumnHeaderNormalBackground.Start, table.DataGridView.ColumnHeaderNormalBackground.End, table.DataGridView.ColumnHeaderNormalBorder);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeNodesColumnsHeaderStyle(table.DataGridView.ColumnHeaderNormalBackground.Start, table.DataGridView.ColumnHeaderNormalBackground.End, table.DataGridView.ColumnHeaderNormalBorder);
            table.StyleClasses.Add(fileMenuContainerStyle.Class, fileMenuContainerStyle);
            fileMenuContainerStyle = Office2007ColorTableFactory.GetAdvTreeColumnStyle(factory.GetColor(color));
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
            table.RadialMenu = new RadialMenuColorTable();
            table.RadialMenu.CircularBackColor = factory.GetColor(0xd44f2e);
            table.RadialMenu.CircularBorderColor = factory.GetColor(0xffffff);
            table.RadialMenu.CircularForeColor = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuBackground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuBorder = factory.GetColor(0x656769);
            table.RadialMenu.RadialMenuButtonBackground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuButtonBorder = factory.GetColor(0x656769);
            table.RadialMenu.RadialMenuExpandForeground = factory.GetColor(0xffffff);
            table.RadialMenu.RadialMenuInactiveBorder = Color.FromArgb(0x80, table.RadialMenu.RadialMenuBorder);
            table.RadialMenu.RadialMenuItemForeground = factory.GetColor(0x656769);
            table.RadialMenu.RadialMenuItemMouseOverBackground = Color.FromArgb(0x48, table.RadialMenu.RadialMenuItemForeground);
            table.RadialMenu.RadialMenuItemMouseOverForeground = factory.GetColor(0x656769);
            table.RadialMenu.RadialMenuMouseOverBorder = Color.FromArgb(200, table.RadialMenu.RadialMenuBorder);
            table.LabelItemColors.Clear();
            table.LabelItemColors.Add(string.Empty, new LabelColors(factory.GetColor(0), factory.GetColor(0x8d8d8d)));
            table.LabelItemColors.Add(Office2007ColorTable.GetContextualKey(typeof(Bar), "StatusBar"), new LabelColors(factory.GetColor(0xffffff), factory.GetColor(0x8d8d8d)));
            Color[] backColors = new Color[] { factory.GetColor(0xe2e2e2), factory.GetColor(0xd9d9d9), factory.GetColor(0xd9d9d9), factory.GetColor(0xc4c4c4) };
            float[] backColorsPositions = new float[] { 0f, 0.5f, 0.5f, 1f };
            Color[] borderColors = new Color[] { factory.GetColor(0x919191) };
            table.StepItem.Default = new OfficeStepItemStateColorTable(backColors, 90, backColorsPositions, factory.GetColor(0), borderColors);
            Color[] colorArray25 = new Color[] { factory.GetColor(0xd8f577), factory.GetColor(0x75c300), factory.GetColor(0x75c300), factory.GetColor(0xa9e923) };
            float[] singleArray12 = new float[] { 0f, 0.6f, 0.6f, 1f };
            table.StepItem.Progress = new OfficeStepItemStateColorTable(colorArray25, 90, singleArray12, Color.Empty, new Color[0]);
            Color[] colorArray26 = new Color[] { factory.GetColor(0xffeea8), factory.GetColor(0xffe37c), factory.GetColor(0xffe37c), factory.GetColor(0xfffce0) };
            float[] singleArray13 = new float[] { 0f, 0.5f, 0.5f, 1f };
            Color[] colorArray27 = new Color[] { factory.GetColor(0xf7c840) };
            table.StepItem.MouseOver = new OfficeStepItemStateColorTable(colorArray26, 90, singleArray13, factory.GetColor(0x464646), colorArray27);
            Color[] colorArray28 = new Color[] { factory.GetColor(0xfbd678), factory.GetColor(0xffe48a), factory.GetColor(0xffe48a), factory.GetColor(0xfee287) };
            float[] singleArray14 = new float[] { 0f, 0.5f, 0.5f, 1f };
            Color[] colorArray29 = new Color[] { factory.GetColor(0xc2762b) };
            table.StepItem.Pressed = new OfficeStepItemStateColorTable(colorArray28, 90, singleArray14, factory.GetColor(0x464646), colorArray29);
        }

        public static void InitializeScrollBarColorTable(Office2007ColorTable t, ColorFactory factory)
        {
            Office2007ScrollBarStateColorTable mouseOver = t.ScrollBar.Default;
            mouseOver.Background = new LinearGradientColorTable(factory.GetColor(0xefefef), factory.GetColor(0xfcfcfc), 0);
            mouseOver.Border = new LinearGradientColorTable(factory.GetColor(0xebedef), Color.Empty);
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] items = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xf2f3f3), 0f), new BackgroundColorBlend(factory.GetColor(0xf0f0f0), 0.5f), new BackgroundColorBlend(factory.GetColor(0xebebec), 0.5f), new BackgroundColorBlend(factory.GetColor(0xe6e7e8), 1f) };
            mouseOver.TrackBackground.AddRange(items);
            mouseOver.TrackInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0xb6babf), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(Color.FromArgb(180, factory.GetColor(0x8f8f8f)), Color.FromArgb(0x40, Color.White));
            mouseOver = t.ScrollBar.MouseOver;
            mouseOver.Background = t.ScrollBar.Default.Background;
            mouseOver.Border = t.ScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray2 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xffffff), 0f), new BackgroundColorBlend(factory.GetColor(0xfcfdfd), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray2);
            mouseOver.ThumbInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0xb6babf));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] blendArray3 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xffffff), 0f), new BackgroundColorBlend(factory.GetColor(0xfcfdfd), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 1f) };
            mouseOver.TrackBackground.AddRange(blendArray3);
            mouseOver.TrackInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0xaeb3b8), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(factory.GetColor(0x8f8f8f));
            mouseOver = t.ScrollBar.MouseOverControl;
            mouseOver.Background = t.ScrollBar.Default.Background;
            mouseOver.Border = t.ScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray4 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xffffff), 0f), new BackgroundColorBlend(factory.GetColor(0xfcfdfd), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray4);
            mouseOver.ThumbInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0xb6babf));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x6e7ea6), factory.GetColor(0x424b63), 90);
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] blendArray5 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xffffff), 0f), new BackgroundColorBlend(factory.GetColor(0xfcfdfd), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 0.8f), new BackgroundColorBlend(factory.GetColor(0xf2f3f4), 1f) };
            mouseOver.TrackBackground.AddRange(blendArray5);
            mouseOver.TrackInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0xaeb3b8), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(factory.GetColor(0x8f8f8f));
            mouseOver = t.ScrollBar.Pressed;
            mouseOver.Background = t.ScrollBar.Default.Background;
            mouseOver.Border = t.ScrollBar.Default.Border;
            mouseOver.ThumbBackground.Clear();
            BackgroundColorBlend[] blendArray6 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xe1e2e3), 0f), new BackgroundColorBlend(factory.GetColor(0xe1e2e3), 1f) };
            mouseOver.ThumbBackground.AddRange(blendArray6);
            mouseOver.ThumbInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.ThumbOuterBorder = new LinearGradientColorTable(factory.GetColor(0xaeb3b8));
            mouseOver.ThumbSignBackground = new LinearGradientColorTable(factory.GetColor(0x888889));
            mouseOver.TrackBackground.Clear();
            BackgroundColorBlend[] blendArray7 = new BackgroundColorBlend[] { new BackgroundColorBlend(factory.GetColor(0xe1e2e3), 0f), new BackgroundColorBlend(factory.GetColor(0xe1e2e3), 1f) };
            mouseOver.TrackBackground.AddRange(blendArray7);
            mouseOver.TrackInnerBorder = LinearGradientColorTable.Empty;
            mouseOver.TrackOuterBorder = new LinearGradientColorTable(factory.GetColor(0xaeb3b8), Color.Empty);
            mouseOver.TrackSignBackground = new LinearGradientColorTable(factory.GetColor(0x8f8f8f));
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

        public static void SetBlueExpandColors(Office2007ButtonItemColorTable ct, ColorFactory factory)
        {
            Color color = factory.GetColor(0x5e563d);
            Color empty = Color.Empty;
            ct.Default.ExpandBackground = color;
            ct.Default.ExpandLight = empty;
            ct.Checked.ExpandBackground = color;
            ct.Checked.ExpandLight = empty;
            ct.Expanded.ExpandBackground = color;
            ct.Expanded.ExpandLight = empty;
            ct.MouseOver.ExpandBackground = color;
            ct.MouseOver.ExpandLight = empty;
            ct.Pressed.ExpandBackground = color;
            ct.Pressed.ExpandLight = empty;
        }
    }
}

