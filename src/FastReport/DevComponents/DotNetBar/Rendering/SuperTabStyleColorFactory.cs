namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro.ColorTables;
    using System;
    using System.Drawing;

    internal static class SuperTabStyleColorFactory
    {
        public static SuperTabColorTable GetColorTable(eSuperTabStyle style, ColorFactory factory)
        {
            switch (style)
            {
                case eSuperTabStyle.Office2007:
                    return GetOffice2007ColorTable();

                case eSuperTabStyle.Office2010BackstageBlue:
                    return GetOffice2010BackstageColorTable();

                case eSuperTabStyle.OfficeMobile2014:
                    return GetOfficeMobile2014ColorTable(factory);

                case eSuperTabStyle.OneNote2007:
                    return GetOneNote2007ColorTable(factory);

                case eSuperTabStyle.VisualStudio2008Dock:
                    return GetVisualStudio2008DockColorTable(factory);

                case eSuperTabStyle.VisualStudio2008Document:
                    return GetVisualStudio2008DocumentColorTable(factory);

                case eSuperTabStyle.WinMediaPlayer12:
                    return GetWinMediaPlayer12ColorTable(factory);
            }
            return GetOffice2007ColorTable();
        }

        public static SuperTabItemColorTable GetItemColorTable(eSuperTabStyle style, ColorFactory factory)
        {
            switch (style)
            {
                case eSuperTabStyle.Office2007:
                    return GetOffice2007ItemColorTable();

                case eSuperTabStyle.Office2010BackstageBlue:
                    return GetOffice2010BackstageItemColorTable();

                case eSuperTabStyle.OfficeMobile2014:
                    return GetOfficeMobile2014ItemColorTable(factory);

                case eSuperTabStyle.OneNote2007:
                    return GetOneNote2007ItemColorTable(factory);

                case eSuperTabStyle.VisualStudio2008Dock:
                    return GetVisualStudio2008DockItemColorTable(factory);

                case eSuperTabStyle.VisualStudio2008Document:
                    return GetVisualStudio2008DocumentItemColorTable(factory);

                case eSuperTabStyle.WinMediaPlayer12:
                    return GetWinMediaPlayer12ItemColorTable(factory);
            }
            return GetOffice2007ItemColorTable();
        }

        internal static SuperTabColorTable GetMetroBackstageColorTable(SuperTabColorTable ct, ColorFactory factory, MetroPartColors metroColors)
        {
            ct ??= new SuperTabColorTable();
            ct.Background = new SuperTabLinearGradientColorTable(factory.GetColor(metroColors.BaseColor));
            ct.InnerBorder = Color.Empty;
            ct.OuterBorder = Color.Empty;
            ct.ControlBoxDefault.Image = factory.GetColor(metroColors.BaseTextColor);
            ct.ControlBoxMouseOver.Background = factory.GetColor(metroColors.BaseColorDark);
            ct.ControlBoxMouseOver.Border = factory.GetColor(metroColors.BaseColorDark);
            ct.ControlBoxMouseOver.Image = factory.GetColor(metroColors.BaseTextColor);
            ct.ControlBoxPressed.Background = factory.GetColor(metroColors.BaseColorDark);
            ct.ControlBoxPressed.Border = factory.GetColor(metroColors.BaseColorDark);
            ct.ControlBoxPressed.Image = factory.GetColor(metroColors.BaseTextColor);
            ct.InsertMarker = factory.GetColor(metroColors.BaseTextColor);
            ct.SelectionMarker = Color.Empty;
            return ct;
        }

        internal static SuperTabItemColorTable GetMetroBackstageItemColorTable(SuperTabItemColorTable ct, ColorFactory factory, MetroPartColors metroColors)
        {
            ct ??= new SuperTabItemColorTable();
            ct.Default.Normal.Text = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.Normal.Background.AdaptiveGradient = false;
            ct.Default.Normal.CloseMarker = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(metroColors.BaseColorLight1));
            ct.Default.Selected.Background.AdaptiveGradient = false;
            ct.Default.Selected.InnerBorder = Color.Empty;
            ct.Default.Selected.OuterBorder = Color.Empty;
            ct.Default.Selected.Text = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.Selected.CloseMarker = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.Selected.SelectionMarker = Color.Empty;
            ct.Default.SelectedMouseOver = new SuperTabItemStateColorTable();
            ct.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(metroColors.BaseColorDark));
            ct.Default.SelectedMouseOver.Background.AdaptiveGradient = false;
            ct.Default.SelectedMouseOver.InnerBorder = Color.Empty;
            ct.Default.SelectedMouseOver.OuterBorder = Color.Empty;
            ct.Default.SelectedMouseOver.Text = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.SelectedMouseOver.CloseMarker = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.SelectedMouseOver.SelectionMarker = Color.Empty;
            ct.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(metroColors.BaseColorDark));
            ct.Default.MouseOver.Background.AdaptiveGradient = false;
            ct.Default.MouseOver.InnerBorder = Color.Empty;
            ct.Default.MouseOver.OuterBorder = Color.Empty;
            ct.Default.MouseOver.Text = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.MouseOver.CloseMarker = factory.GetColor(metroColors.BaseTextColor);
            ct.Default.Disabled.Text = factory.GetColor(metroColors.TextDisabledColor);
            ct.Default.Disabled.Background.AdaptiveGradient = false;
            ct.Default.Disabled.CloseMarker = factory.GetColor(metroColors.TextDisabledColor);
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Right;
            return ct;
        }

        internal static SuperTabPanelColorTable GetMetroBackstagePanelColorTable(SuperTabPanelColorTable ct, ColorFactory factory, MetroPartColors metroColors)
        {
            ct ??= new SuperTabPanelColorTable();
            ct.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(metroColors.CanvasColor), factory.GetColor(metroColors.CanvasColor));
            ct.Default.InnerBorder = Color.Empty;
            ct.Default.OuterBorder = factory.GetColor(metroColors.CanvasColor);
            ct.Default.Background.AdaptiveGradient = false;
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Default;
            return ct;
        }

        internal static SuperTabColorTable GetOffice2007BackstageVistaGlassColorTable(SuperTabColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabColorTable();
            ct.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x2f3a4f), factory.GetColor(0x3f4f6e));
            ct.InnerBorder = Color.Empty;
            ct.OuterBorder = factory.GetColor(0x3b4a67);
            ct.ControlBoxDefault.Image = factory.GetColor(0xffffff);
            ct.ControlBoxMouseOver.Background = factory.GetColor(0xceedfa);
            ct.ControlBoxMouseOver.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            ct.ControlBoxPressed.Background = factory.GetColor(0xb7cae0);
            ct.ControlBoxPressed.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            ct.InsertMarker = factory.GetColor(0xff, 0xffffff);
            ct.SelectionMarker = factory.GetColor(0xff, 0xffffff);
            return ct;
        }

        internal static SuperTabItemColorTable GetOffice2007BackstageVistaGlassItemColorTable(SuperTabItemColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabItemColorTable();
            ct.Default.Normal.Text = factory.GetColor(0xffffff);
            ct.Default.Normal.Background.AdaptiveGradient = false;
            ct.Default.Normal.CloseMarker = factory.GetColor(0xffffff);
            ct.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x597fdf), factory.GetColor(0x2e57af));
            ct.Default.Selected.Background.AdaptiveGradient = false;
            ct.Default.Selected.InnerBorder = factory.GetColor(0x6889ec);
            ct.Default.Selected.OuterBorder = factory.GetColor(0x242d3d);
            ct.Default.Selected.Text = factory.GetColor(0xffffff);
            ct.Default.Selected.CloseMarker = factory.GetColor(0xffffff);
            ct.Default.Selected.SelectionMarker = factory.GetColor(0xffffff);
            ct.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x597fdf), factory.GetColor(0x2e57af));
            ct.Default.SelectedMouseOver.Background.AdaptiveGradient = false;
            ct.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0x6889ec);
            ct.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0x242d3d);
            ct.Default.SelectedMouseOver.Text = factory.GetColor(0xffffff);
            ct.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0xffffff);
            ct.Default.SelectedMouseOver.SelectionMarker = factory.GetColor(0xffffff);
            Color[] colors = new Color[] { factory.GetColor(0x3b4f7c), factory.GetColor(0x364872), factory.GetColor(0x364872), factory.GetColor(0x293857) };
            float[] positions = new float[] { 0f, 95f, 0.95f, 1f };
            ct.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colors, positions);
            ct.Default.MouseOver.Background.AdaptiveGradient = false;
            ct.Default.MouseOver.InnerBorder = factory.GetColor(0x739aff);
            ct.Default.MouseOver.OuterBorder = factory.GetColor(0xb1e54);
            ct.Default.MouseOver.Text = factory.GetColor(0xffffff);
            ct.Default.MouseOver.CloseMarker = factory.GetColor(0xffffff);
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Right;
            return ct;
        }

        internal static SuperTabPanelColorTable GetOffice2007BackstageVistaGlassPanelColorTable(SuperTabPanelColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabPanelColorTable();
            ct.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xffffff));
            ct.Default.OuterBorder = factory.GetColor(0x3f4f6e);
            ct.Default.InnerBorder = factory.GetColor(0x3f4f6e);
            ct.Default.Background.AdaptiveGradient = false;
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Default;
            return ct;
        }

        private static SuperTabColorTable GetOffice2007ColorTable()
        {
            Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
            return ((renderer != null) ? renderer.ColorTable.SuperTab : new SuperTabColorTable());
        }

        private static SuperTabItemColorTable GetOffice2007ItemColorTable()
        {
            Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
            return ((renderer != null) ? renderer.ColorTable.SuperTabItem : new SuperTabItemColorTable());
        }

        private static SuperTabPanelColorTable GetOffice2007PanelColorTable()
        {
            Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
            return ((renderer != null) ? renderer.ColorTable.SuperTabPanel : new SuperTabPanelColorTable());
        }

        internal static SuperTabColorTable GetOffice2010BackstageBlackColorTable(SuperTabColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabColorTable();
            ct.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x717171), factory.GetColor(0x3a3a3a));
            ct.InnerBorder = factory.GetColor(0x2c2c2c);
            ct.OuterBorder = factory.GetColor(0x444444);
            ct.ControlBoxDefault.Image = factory.GetColor(0xffffff);
            ct.ControlBoxMouseOver.Background = factory.GetColor(0xceedfa);
            ct.ControlBoxMouseOver.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxMouseOver.Image = factory.GetColor(0);
            ct.ControlBoxPressed.Background = factory.GetColor(0xb7cae0);
            ct.ControlBoxPressed.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxPressed.Image = factory.GetColor(0);
            ct.InsertMarker = factory.GetColor(0xffffff);
            ct.SelectionMarker = factory.GetColor(0xffffff);
            return ct;
        }

        internal static SuperTabItemColorTable GetOffice2010BackstageBlackItemColorTable(SuperTabItemColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabItemColorTable();
            ct.Default.Normal.Text = factory.GetColor(0xffffff);
            ct.Default.Normal.Background.AdaptiveGradient = false;
            ct.Default.Normal.CloseMarker = factory.GetColor(0xffffff);
            ct.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x94dad));
            ct.Default.Selected.Background.AdaptiveGradient = false;
            ct.Default.Selected.InnerBorder = Color.Empty;
            ct.Default.Selected.OuterBorder = factory.GetColor(0x73f97);
            ct.Default.Selected.Text = factory.GetColor(0xffffff);
            ct.Default.Selected.CloseMarker = factory.GetColor(0xffffff);
            ct.Default.Selected.SelectionMarker = factory.GetColor(0xffffff);
            ct.Default.SelectedMouseOver = ct.Default.Selected;
            ct.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x54657d));
            ct.Default.MouseOver.Background.AdaptiveGradient = false;
            ct.Default.MouseOver.InnerBorder = factory.GetColor(0x55667e);
            ct.Default.MouseOver.OuterBorder = factory.GetColor(0x4991f5);
            ct.Default.MouseOver.Text = factory.GetColor(0xffffff);
            ct.Default.MouseOver.CloseMarker = factory.GetColor(0xffffff);
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Right;
            return ct;
        }

        internal static SuperTabPanelColorTable GetOffice2010BackstageBlackPanelColorTable(SuperTabPanelColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabPanelColorTable();
            ct.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xffffff));
            ct.Default.InnerBorder = Color.Empty;
            ct.Default.OuterBorder = factory.GetColor(0x2c2c2c);
            ct.Default.Background.AdaptiveGradient = false;
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Default;
            return ct;
        }

        internal static SuperTabColorTable GetOffice2010BackstageBlueColorTable(SuperTabColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabColorTable();
            ct.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xe4eef8), factory.GetColor(0xbbd0ea));
            ct.InnerBorder = factory.GetColor(0xabbccd);
            ct.OuterBorder = factory.GetColor(0xcad5e4);
            ct.ControlBoxDefault.Image = factory.GetColor(0);
            ct.ControlBoxMouseOver.Background = factory.GetColor(0xceedfa);
            ct.ControlBoxMouseOver.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            ct.ControlBoxPressed.Background = factory.GetColor(0xb7cae0);
            ct.ControlBoxPressed.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            ct.InsertMarker = factory.GetColor(0xff, 0);
            ct.SelectionMarker = factory.GetColor(0xff, 0);
            return ct;
        }

        internal static SuperTabItemColorTable GetOffice2010BackstageBlueItemColorTable(SuperTabItemColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabItemColorTable();
            ct.Default.Normal.Text = factory.GetColor(0);
            ct.Default.Normal.Background.AdaptiveGradient = false;
            ct.Default.Normal.CloseMarker = factory.GetColor(0);
            ct.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x94dad));
            ct.Default.Selected.Background.AdaptiveGradient = false;
            ct.Default.Selected.InnerBorder = Color.Empty;
            ct.Default.Selected.OuterBorder = factory.GetColor(0x73f97);
            ct.Default.Selected.Text = factory.GetColor(0xffffff);
            ct.Default.Selected.CloseMarker = factory.GetColor(0xffffff);
            ct.Default.Selected.SelectionMarker = factory.GetColor(0xffffff);
            ct.Default.SelectedMouseOver = ct.Default.Selected;
            ct.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xddebfa));
            ct.Default.MouseOver.Background.AdaptiveGradient = false;
            ct.Default.MouseOver.InnerBorder = factory.GetColor(0xf0f5fc);
            ct.Default.MouseOver.OuterBorder = factory.GetColor(0x527de0);
            ct.Default.MouseOver.Text = factory.GetColor(0);
            ct.Default.MouseOver.CloseMarker = factory.GetColor(0);
            ct.Default.Disabled.Text = factory.GetColor(0xe0e0e0);
            ct.Default.Disabled.Background.AdaptiveGradient = false;
            ct.Default.Disabled.CloseMarker = factory.GetColor(0xe0e0e0);
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Right;
            return ct;
        }

        internal static SuperTabPanelColorTable GetOffice2010BackstageBluePanelColorTable(SuperTabPanelColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabPanelColorTable();
            ct.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xffffff));
            ct.Default.InnerBorder = Color.Empty;
            ct.Default.OuterBorder = factory.GetColor(0xabbccd);
            ct.Default.Background.AdaptiveGradient = false;
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Default;
            return ct;
        }

        private static SuperTabColorTable GetOffice2010BackstageColorTable()
        {
            Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
            return ((renderer != null) ? renderer.ColorTable.Backstage : new SuperTabColorTable());
        }

        private static SuperTabItemColorTable GetOffice2010BackstageItemColorTable()
        {
            Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
            return ((renderer != null) ? renderer.ColorTable.BackstageItem : new SuperTabItemColorTable());
        }

        private static SuperTabPanelColorTable GetOffice2010BackstagePanelColorTable()
        {
            Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
            return ((renderer != null) ? renderer.ColorTable.BackstagePanel : new SuperTabPanelColorTable());
        }

        internal static SuperTabColorTable GetOffice2010BackstageSilverColorTable(SuperTabColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabColorTable();
            ct.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xfbfcfd), factory.GetColor(0xe0e3e7));
            ct.InnerBorder = factory.GetColor(0xcccdce);
            ct.OuterBorder = factory.GetColor(0xe4e6e8);
            ct.ControlBoxDefault.Image = factory.GetColor(0);
            ct.ControlBoxMouseOver.Background = factory.GetColor(0xceedfa);
            ct.ControlBoxMouseOver.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxMouseOver.Image = factory.GetColor(0);
            ct.ControlBoxPressed.Background = factory.GetColor(0xb7cae0);
            ct.ControlBoxPressed.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxPressed.Image = factory.GetColor(0);
            ct.InsertMarker = factory.GetColor(0);
            ct.SelectionMarker = factory.GetColor(0);
            return ct;
        }

        internal static SuperTabItemColorTable GetOffice2010BackstageSilverItemColorTable(SuperTabItemColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabItemColorTable();
            ct.Default.Normal.Text = factory.GetColor(0);
            ct.Default.Normal.Background.AdaptiveGradient = false;
            ct.Default.Normal.CloseMarker = factory.GetColor(0);
            ct.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0x94dad));
            ct.Default.Selected.Background.AdaptiveGradient = false;
            ct.Default.Selected.InnerBorder = Color.Empty;
            ct.Default.Selected.OuterBorder = factory.GetColor(0x73f97);
            ct.Default.Selected.Text = factory.GetColor(0xffffff);
            ct.Default.Selected.CloseMarker = factory.GetColor(0xffffff);
            ct.Default.Selected.SelectionMarker = factory.GetColor(0xffffff);
            ct.Default.SelectedMouseOver = ct.Default.Selected;
            ct.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xddebfa));
            ct.Default.MouseOver.Background.AdaptiveGradient = false;
            ct.Default.MouseOver.InnerBorder = factory.GetColor(0xf0f5fc);
            ct.Default.MouseOver.OuterBorder = factory.GetColor(0x527de0);
            ct.Default.MouseOver.Text = factory.GetColor(0);
            ct.Default.MouseOver.CloseMarker = factory.GetColor(0);
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Right;
            return ct;
        }

        internal static SuperTabPanelColorTable GetOffice2010BackstageSilverPanelColorTable(SuperTabPanelColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabPanelColorTable();
            ct.Default.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xffffff));
            ct.Default.InnerBorder = Color.Empty;
            ct.Default.OuterBorder = factory.GetColor(0xcccdce);
            ct.Default.Background.AdaptiveGradient = false;
            ct.Left = ct.Default;
            ct.Bottom = ct.Default;
            ct.Right = ct.Default;
            return ct;
        }

        private static SuperTabColorTable GetOfficeMobile2014ColorTable(ColorFactory factory) => 
            new SuperTabColorTable { 
                InnerBorder = Color.Empty,
                OuterBorder = Color.Empty,
                Background = new SuperTabLinearGradientColorTable(Color.White),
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

        private static SuperTabItemColorTable GetOfficeMobile2014ItemColorTable(ColorFactory factory) => 
            GetPredefinedTabColors(eTabItemColor.OfficeMobile2014Teal, factory);

        private static SuperTabPanelColorTable GetOfficeMobile2014PanelColorTable(ColorFactory factory)
        {
            SuperTabPanelColorTable table = new SuperTabPanelColorTable();
            SuperTabLinearGradientColorTable predefinedSelectedBackground = GetPredefinedSelectedBackground(eTabItemColor.OfficeMobile2014Teal, factory);
            Color color = ((predefinedSelectedBackground.Colors == null) || (predefinedSelectedBackground.Colors.Length <= 0)) ? Color.DimGray : predefinedSelectedBackground.Colors[predefinedSelectedBackground.Colors.Length - 1];
            table.Default.InnerBorder = color;
            table.Default.OuterBorder = color;
            table.Default.Background = new SuperTabLinearGradientColorTable(Color.White);
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Left;
            return table;
        }

        private static SuperTabColorTable GetOneNote2007ColorTable(ColorFactory factory) => 
            new SuperTabColorTable { 
                Background = new SuperTabLinearGradientColorTable(Color.White),
                InnerBorder = factory.GetColor(0xffffff),
                OuterBorder = factory.GetColor(0x7c7c94),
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

        private static SuperTabItemColorTable GetOneNote2007ItemColorTable(ColorFactory factory)
        {
            SuperTabItemColorTable table = new SuperTabItemColorTable {
                Default = { Normal = new SuperTabItemStateColorTable() }
            };
            Color[] colors = new Color[] { factory.GetColor(0xe1e9f9), factory.GetColor(0xc8d6f3), factory.GetColor(0x96b1e7), factory.GetColor(0x96b1e7) };
            float[] positions = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.Default.Normal.Background = new SuperTabLinearGradientColorTable(colors, positions);
            table.Default.Normal.InnerBorder = factory.GetColor(0xffffff);
            table.Default.Normal.OuterBorder = factory.GetColor(0x767492);
            table.Default.Normal.Text = factory.GetColor(0xff, 0);
            table.Default.Normal.CloseMarker = factory.GetColor(0x406f9f);
            table.Default.Selected = new SuperTabItemStateColorTable();
            Color[] colorArray2 = new Color[] { factory.GetColor(0xf0f4fb), factory.GetColor(0xdbe4f7), factory.GetColor(0xc5d4f2), factory.GetColor(0xc5d4f2) };
            float[] singleArray2 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.Default.Selected.Background = new SuperTabLinearGradientColorTable(colorArray2, singleArray2);
            table.Default.Selected.InnerBorder = factory.GetColor(0xffffff);
            table.Default.Selected.OuterBorder = factory.GetColor(0x7c7c94);
            table.Default.Selected.Text = factory.GetColor(0xff, 0);
            table.Default.Selected.CloseMarker = factory.GetColor(0x406f9f);
            table.Default.SelectedMouseOver = new SuperTabItemStateColorTable();
            table.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xfffbf0), factory.GetColor(0xfff0c8));
            table.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xffffff);
            table.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0x4b4b6f);
            table.Default.SelectedMouseOver.Text = factory.GetColor(0xff, 0);
            table.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x406f9f);
            table.Default.MouseOver = new SuperTabItemStateColorTable();
            table.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xfffbf0), factory.GetColor(0xfff0c8));
            table.Default.MouseOver.InnerBorder = factory.GetColor(0xffffff);
            table.Default.MouseOver.OuterBorder = factory.GetColor(0x4b4b6f);
            table.Default.MouseOver.Text = factory.GetColor(0xff, 0);
            table.Default.MouseOver.CloseMarker = factory.GetColor(0x406f9f);
            table.Left.Normal = new SuperTabItemStateColorTable();
            table.Left.Normal.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xe1e9f9), factory.GetColor(0x96b1e7));
            table.Left.Normal.InnerBorder = factory.GetColor(0xffffff);
            table.Left.Normal.OuterBorder = factory.GetColor(0x767492);
            table.Left.Normal.Text = factory.GetColor(0xff, 0);
            table.Left.Normal.CloseMarker = factory.GetColor(0x406f9f);
            table.Left.Selected = new SuperTabItemStateColorTable();
            table.Left.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xf0f4fb), factory.GetColor(0xc5d4f2));
            table.Left.Selected.InnerBorder = factory.GetColor(0xffffff);
            table.Left.Selected.OuterBorder = factory.GetColor(0x7c7c94);
            table.Left.Selected.Text = factory.GetColor(0xff, 0);
            table.Left.Selected.CloseMarker = factory.GetColor(0x406f9f);
            table.Left.SelectedMouseOver = table.Default.SelectedMouseOver;
            table.Left.MouseOver = table.Default.MouseOver;
            table.Bottom = table.Default;
            table.Right = table.Left;
            return table;
        }

        private static SuperTabPanelColorTable GetOneNote2007PanelColorTable(ColorFactory factory)
        {
            SuperTabPanelColorTable table = new SuperTabPanelColorTable();
            Color[] colors = new Color[] { factory.GetColor(0xc4d3f1), factory.GetColor(0x8aa8e4), factory.GetColor(0x8aa8e4), factory.GetColor(0xc4d3f1) };
            float[] positions = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.Default.Background = new SuperTabLinearGradientColorTable(colors, positions);
            table.Default.InnerBorder = factory.GetColor(0xffffff);
            table.Default.OuterBorder = factory.GetColor(0x7c7c94);
            table.Left.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xc4d3f1), factory.GetColor(0xc4d3f1));
            table.Left.InnerBorder = factory.GetColor(0xffffff);
            table.Left.OuterBorder = factory.GetColor(0x7c7c94);
            table.Bottom = table.Default;
            table.Right = table.Left;
            return table;
        }

        public static SuperTabPanelColorTable GetPanelColorTable(eSuperTabStyle style, ColorFactory factory)
        {
            switch (style)
            {
                case eSuperTabStyle.Office2007:
                    return GetOffice2007PanelColorTable();

                case eSuperTabStyle.Office2010BackstageBlue:
                    return GetOffice2010BackstagePanelColorTable();

                case eSuperTabStyle.OfficeMobile2014:
                    return GetOfficeMobile2014PanelColorTable(factory);

                case eSuperTabStyle.OneNote2007:
                    return GetOneNote2007PanelColorTable(factory);

                case eSuperTabStyle.VisualStudio2008Dock:
                    return GetVisualStudio2008DockPanelColorTable(factory);

                case eSuperTabStyle.VisualStudio2008Document:
                    return GetVisualStudio2008DocumentPanelColorTable(factory);

                case eSuperTabStyle.WinMediaPlayer12:
                    return GetWinMediaPlayer12PanelColorTable(factory);
            }
            return GetOffice2007PanelColorTable();
        }

        internal static SuperTabLinearGradientColorTable GetPredefinedDefaultBackground(eTabItemColor c, ColorFactory factory)
        {
            switch (c)
            {
                case eTabItemColor.Blue:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xdde6f7), factory.GetColor(0x8aa8e4));

                case eTabItemColor.Green:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xdee6cf), factory.GetColor(0xbbcc9d));

                case eTabItemColor.Red:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xf7cfcf), factory.GetColor(0xef9b9d));

                case eTabItemColor.Purple:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xddd3f1), factory.GetColor(0xb8a3e0));

                case eTabItemColor.Cyan:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xcddfdb), factory.GetColor(0x97beb2));

                case eTabItemColor.Orange:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xfbdbc2), factory.GetColor(0xf6b47f));

                case eTabItemColor.Magenta:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xecd6e0), factory.GetColor(0xd7a9bf));

                case eTabItemColor.BlueMist:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xd2e0eb), factory.GetColor(0xa1bfd4));

                case eTabItemColor.PurpleMist:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xd9d2de), factory.GetColor(0xafa1bb));

                case eTabItemColor.Tan:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xf5ebd0), factory.GetColor(0xe9d49f));

                case eTabItemColor.Lemon:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xfbfdbd), factory.GetColor(0xf5f977));

                case eTabItemColor.Apple:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xdaf4cd), factory.GetColor(0xb1e898));

                case eTabItemColor.Teal:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xcdecf0), factory.GetColor(0x4ebcca));

                case eTabItemColor.Silver:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xcfcfd9), factory.GetColor(0x9b9bae));

                case eTabItemColor.OfficeMobile2014Teal:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0x9ccdda));

                case eTabItemColor.OfficeMobile2014Blue:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xa9c7e3));

                case eTabItemColor.OfficeMobile2014Gold:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xf0d08a));

                case eTabItemColor.OfficeMobile2014Green:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xa6d0ad));

                case eTabItemColor.OfficeMobile2014Coral:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xf0aea8));

                case eTabItemColor.OfficeMobile2014Lilac:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xd9b9d8));

                case eTabItemColor.OfficeMobile2014Orange:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xf1c196));

                case eTabItemColor.OfficeMobile2014Pink:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xe8b5d1));
            }
            return new SuperTabLinearGradientColorTable(factory.GetColor(0xfff5d9), factory.GetColor(0xffdc78));
        }

        internal static SuperTabItemStateColorTable GetPredefinedDefaultColors(eTabItemColor c, ColorFactory factory)
        {
            SuperTabItemStateColorTable table = new SuperTabItemStateColorTable {
                InnerBorder = Color.Empty,
                OuterBorder = Color.Empty,
                CloseMarker = factory.GetColor(0x406f9f),
                Background = GetPredefinedDefaultBackground(c, factory)
            };
            switch (c)
            {
                case eTabItemColor.OfficeMobile2014Teal:
                    table.Text = factory.GetColor(0x516d);
                    break;

                case eTabItemColor.OfficeMobile2014Blue:
                    table.Text = factory.GetColor(0x74680);
                    break;

                case eTabItemColor.OfficeMobile2014Gold:
                    table.Text = factory.GetColor(0x9d5a03);
                    break;

                case eTabItemColor.OfficeMobile2014Green:
                    table.Text = factory.GetColor(0x44894f);
                    break;

                case eTabItemColor.OfficeMobile2014Coral:
                    table.Text = factory.GetColor(0xbb4e43);
                    break;

                case eTabItemColor.OfficeMobile2014Lilac:
                    table.Text = factory.GetColor(0x884d85);
                    break;

                case eTabItemColor.OfficeMobile2014Orange:
                    table.Text = factory.GetColor(0x9d3900);
                    break;

                case eTabItemColor.OfficeMobile2014Pink:
                    table.Text = factory.GetColor(0x89205a);
                    break;

                default:
                    table.Text = Color.Black;
                    table.InnerBorder = Color.White;
                    table.OuterBorder = Color.DimGray;
                    break;
            }
            return table;
        }

        internal static SuperTabItemStateColorTable GetPredefinedMouseOverColors(eTabItemColor c, ColorFactory factory)
        {
            switch (c)
            {
                case eTabItemColor.OfficeMobile2014Teal:
                case eTabItemColor.OfficeMobile2014Blue:
                case eTabItemColor.OfficeMobile2014Gold:
                case eTabItemColor.OfficeMobile2014Green:
                case eTabItemColor.OfficeMobile2014Coral:
                case eTabItemColor.OfficeMobile2014Lilac:
                case eTabItemColor.OfficeMobile2014Orange:
                case eTabItemColor.OfficeMobile2014Pink:
                    return GetPredefinedDefaultColors(c, factory);
            }
            return new SuperTabItemStateColorTable { 
                Text = Color.Black,
                InnerBorder = Color.White,
                OuterBorder = Color.DimGray,
                CloseMarker = factory.GetColor(0x406f9f),
                SelectionMarker = factory.GetColor(0xff, 0xffffff),
                Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xfffbf0), factory.GetColor(0xfff0c8))
            };
        }

        public static SuperTabPanelItemColorTable GetPredefinedPanelColors(eTabItemColor c, ColorFactory factory)
        {
            SuperTabPanelItemColorTable table = new SuperTabPanelItemColorTable();
            SuperTabItemColorTable predefinedTabColors = GetPredefinedTabColors(c, factory);
            SuperTabLinearGradientColorTable background = predefinedTabColors.Default.Selected.Background;
            Color color = ((background.Colors == null) || (background.Colors.Length <= 0)) ? Color.DimGray : background.Colors[background.Colors.Length - 1];
            switch (c)
            {
                case eTabItemColor.OfficeMobile2014Teal:
                case eTabItemColor.OfficeMobile2014Blue:
                case eTabItemColor.OfficeMobile2014Gold:
                case eTabItemColor.OfficeMobile2014Green:
                case eTabItemColor.OfficeMobile2014Coral:
                case eTabItemColor.OfficeMobile2014Lilac:
                case eTabItemColor.OfficeMobile2014Orange:
                case eTabItemColor.OfficeMobile2014Pink:
                    table.InnerBorder = color;
                    table.OuterBorder = color;
                    table.Background = new SuperTabLinearGradientColorTable(Color.White);
                    break;

                default:
                    table.InnerBorder = predefinedTabColors.Default.Selected.InnerBorder;
                    table.OuterBorder = predefinedTabColors.Default.Selected.OuterBorder;
                    table.Background = new SuperTabLinearGradientColorTable(color);
                    break;
            }
            return table;
        }

        internal static SuperTabLinearGradientColorTable GetPredefinedSelectedBackground(eTabItemColor c, ColorFactory factory)
        {
            switch (c)
            {
                case eTabItemColor.Blue:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xdde6f7), factory.GetColor(0x8aa8e4));

                case eTabItemColor.Green:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xf0f3e8), factory.GetColor(0xdbe4cb));

                case eTabItemColor.Red:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xfce8e8), factory.GetColor(0xf6cacb));

                case eTabItemColor.Purple:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xefeaf7), factory.GetColor(0xd9ceee));

                case eTabItemColor.Cyan:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xe7f0ee), factory.GetColor(0xc8dcd6));

                case eTabItemColor.Orange:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xfdeee1), factory.GetColor(0xfad7bb));

                case eTabItemColor.Magenta:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xf6ebf0), factory.GetColor(0xead1dd));

                case eTabItemColor.BlueMist:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xe9f0f5), factory.GetColor(0xcddde8));

                case eTabItemColor.PurpleMist:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xece9f0), factory.GetColor(0xd5cddb));

                case eTabItemColor.Tan:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xfaf5e9), factory.GetColor(0xf3e8cc));

                case eTabItemColor.Lemon:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xfdfedf), factory.GetColor(0xfafcb7));

                case eTabItemColor.Apple:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xedfae7), factory.GetColor(0xd6f3c8));

                case eTabItemColor.Teal:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xcdecf0), factory.GetColor(0x4ebcca));

                case eTabItemColor.Silver:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xe8e8ec), factory.GetColor(0xcacad4));

                case eTabItemColor.OfficeMobile2014Teal:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0x3196b2));

                case eTabItemColor.OfficeMobile2014Blue:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0x4c8bc5));

                case eTabItemColor.OfficeMobile2014Gold:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xe09d0c));

                case eTabItemColor.OfficeMobile2014Green:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0x469c54));

                case eTabItemColor.OfficeMobile2014Coral:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xdf5749));

                case eTabItemColor.OfficeMobile2014Lilac:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xb16dad));

                case eTabItemColor.OfficeMobile2014Orange:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xe27e24));

                case eTabItemColor.OfficeMobile2014Pink:
                    return new SuperTabLinearGradientColorTable(factory.GetColor(0xce659f));
            }
            return new SuperTabLinearGradientColorTable(factory.GetColor(0xfffaec), factory.GetColor(0xffeab3));
        }

        internal static SuperTabItemStateColorTable GetPredefinedSelectedColors(eTabItemColor c, ColorFactory factory)
        {
            SuperTabItemStateColorTable table = new SuperTabItemStateColorTable {
                CloseMarker = factory.GetColor(0x406f9f),
                SelectionMarker = factory.GetColor(0xff, 0xffffff),
                Background = GetPredefinedSelectedBackground(c, factory)
            };
            switch (c)
            {
                case eTabItemColor.OfficeMobile2014Teal:
                case eTabItemColor.OfficeMobile2014Blue:
                case eTabItemColor.OfficeMobile2014Gold:
                case eTabItemColor.OfficeMobile2014Green:
                case eTabItemColor.OfficeMobile2014Coral:
                case eTabItemColor.OfficeMobile2014Lilac:
                case eTabItemColor.OfficeMobile2014Orange:
                case eTabItemColor.OfficeMobile2014Pink:
                    table.Text = factory.GetColor(Color.White);
                    table.InnerBorder = Color.Empty;
                    table.OuterBorder = Color.Empty;
                    break;

                default:
                    table.Text = Color.Black;
                    table.InnerBorder = Color.White;
                    table.OuterBorder = Color.DimGray;
                    break;
            }
            return table;
        }

        internal static SuperTabItemStateColorTable GetPredefinedSelectedMouseOverColors(eTabItemColor c, ColorFactory factory)
        {
            switch (c)
            {
                case eTabItemColor.OfficeMobile2014Teal:
                case eTabItemColor.OfficeMobile2014Blue:
                case eTabItemColor.OfficeMobile2014Gold:
                case eTabItemColor.OfficeMobile2014Green:
                case eTabItemColor.OfficeMobile2014Coral:
                case eTabItemColor.OfficeMobile2014Lilac:
                case eTabItemColor.OfficeMobile2014Orange:
                case eTabItemColor.OfficeMobile2014Pink:
                    return GetPredefinedSelectedColors(c, factory);
            }
            return new SuperTabItemStateColorTable { 
                Text = Color.Black,
                InnerBorder = Color.White,
                OuterBorder = Color.DimGray,
                CloseMarker = factory.GetColor(0x406f9f),
                SelectionMarker = factory.GetColor(0xff, 0xffffff),
                Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xfffbf0), factory.GetColor(0xfff0c8))
            };
        }

        public static SuperTabItemColorTable GetPredefinedTabColors(eTabItemColor c, ColorFactory factory)
        {
            SuperTabItemColorTable table = new SuperTabItemColorTable {
                Default = new SuperTabColorStates()
            };
            table.Default.Normal = GetPredefinedDefaultColors(c, factory);
            table.Default.Selected = GetPredefinedSelectedColors(c, factory);
            table.Default.MouseOver = GetPredefinedMouseOverColors(c, factory);
            table.Default.SelectedMouseOver = GetPredefinedSelectedMouseOverColors(c, factory);
            table.Left = table.Default;
            table.Right = table.Default;
            table.Bottom = table.Default;
            return table;
        }

        private static SuperTabColorTable GetVisualStudio2008DockColorTable(ColorFactory factory) => 
            new SuperTabColorTable { 
                Background = new SuperTabLinearGradientColorTable(Color.White),
                InnerBorder = factory.GetColor(0xffffff),
                OuterBorder = factory.GetColor(0x7c7c94),
                ControlBoxDefault = { Image = factory.GetColor(0xff, 0) },
                ControlBoxMouseOver = { 
                    Background = factory.GetColor(0xceedfa),
                    Border = factory.GetColor(0x3399ff),
                    Image = factory.GetColor(0xff, 0)
                },
                ControlBoxPressed = { 
                    Background = factory.GetColor(0xb7cae0),
                    Border = factory.GetColor(0x3399ff),
                    Image = factory.GetColor(0xff, 0)
                },
                InsertMarker = factory.GetColor(0xff, 0x80)
            };

        private static SuperTabItemColorTable GetVisualStudio2008DockItemColorTable(ColorFactory factory)
        {
            SuperTabItemColorTable table = new SuperTabItemColorTable {
                Default = { Normal = new SuperTabItemStateColorTable() }
            };
            Color[] colors = new Color[] { factory.GetColor(0xf2f2f2), factory.GetColor(0xebebeb), factory.GetColor(0xdddddd), factory.GetColor(0xcfcfcf) };
            float[] positions = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.Default.Normal.Background = new SuperTabLinearGradientColorTable(colors, positions);
            table.Default.Normal.InnerBorder = factory.GetColor(0xfcfcfc);
            table.Default.Normal.OuterBorder = factory.GetColor(0x898c95);
            table.Default.Normal.Text = factory.GetColor(0x555564);
            table.Default.Normal.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.Selected = new SuperTabItemStateColorTable();
            table.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff));
            table.Default.Selected.InnerBorder = Color.Empty;
            table.Default.Selected.OuterBorder = factory.GetColor(0x898c95);
            table.Default.Selected.Text = factory.GetColor(0xff, 0);
            table.Default.Selected.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.SelectedMouseOver = new SuperTabItemStateColorTable();
            table.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff));
            table.Default.SelectedMouseOver.InnerBorder = Color.Empty;
            table.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0x898c95);
            table.Default.SelectedMouseOver.Text = factory.GetColor(0xff, 0);
            table.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.MouseOver = new SuperTabItemStateColorTable();
            Color[] colorArray2 = new Color[] { factory.GetColor(0xeaf6fd), factory.GetColor(0xd9f0fc), factory.GetColor(0xbee6fd), factory.GetColor(0xa7d9f5) };
            float[] singleArray2 = new float[] { 0f, 0.5f, 0.5f, 1f };
            table.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(colorArray2, singleArray2);
            table.Default.MouseOver.InnerBorder = factory.GetColor(0xfafdfe);
            table.Default.MouseOver.OuterBorder = factory.GetColor(0x3c7fb1);
            table.Default.MouseOver.Text = factory.GetColor(0x555564);
            table.Default.MouseOver.CloseMarker = factory.GetColor(0x1a4875);
            table.Bottom = table.Default;
            table.Left = (SuperTabColorStates) table.Default.Clone();
            table.Left.Normal.Background.AdaptiveGradient = false;
            table.Left.MouseOver.Background.AdaptiveGradient = false;
            table.Left.Selected.Background.AdaptiveGradient = false;
            table.Left.SelectedMouseOver.Background.AdaptiveGradient = false;
            table.Right = table.Left;
            return table;
        }

        private static SuperTabPanelColorTable GetVisualStudio2008DockPanelColorTable(ColorFactory factory)
        {
            SuperTabPanelColorTable table = new SuperTabPanelColorTable {
                Default = { 
                    Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff)),
                    InnerBorder = factory.GetColor(0xffffff),
                    OuterBorder = factory.GetColor(0x898c95)
                }
            };
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Default;
            return table;
        }

        private static SuperTabColorTable GetVisualStudio2008DocumentColorTable(ColorFactory factory) => 
            new SuperTabColorTable { 
                Background = new SuperTabLinearGradientColorTable(Color.White),
                InnerBorder = factory.GetColor(0xffffff),
                OuterBorder = factory.GetColor(0x69a1bf),
                ControlBoxDefault = { Image = factory.GetColor(0xff, 0) },
                ControlBoxMouseOver = { 
                    Background = factory.GetColor(0xceedfa),
                    Border = factory.GetColor(0x3399ff),
                    Image = factory.GetColor(0xff, 0)
                },
                ControlBoxPressed = { 
                    Background = factory.GetColor(0xb7cae0),
                    Border = factory.GetColor(0x3399ff),
                    Image = factory.GetColor(0xff, 0)
                },
                InsertMarker = factory.GetColor(0xff, 0x80)
            };

        private static SuperTabItemColorTable GetVisualStudio2008DocumentItemColorTable(ColorFactory factory)
        {
            SuperTabItemColorTable table = new SuperTabItemColorTable {
                Default = { Normal = new SuperTabItemStateColorTable() }
            };
            table.Default.Normal.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xe6f1f9), factory.GetColor(0x98b4d2));
            table.Default.Normal.InnerBorder = factory.GetColor(0xf2faff);
            table.Default.Normal.OuterBorder = factory.GetColor(0x9196a2);
            table.Default.Normal.Text = factory.GetColor(0xff, 0);
            table.Default.Normal.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.Selected = new SuperTabItemStateColorTable();
            table.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xfcfdfe), factory.GetColor(0xd2e6fa));
            table.Default.Selected.InnerBorder = factory.GetColor(0xffffff);
            table.Default.Selected.OuterBorder = factory.GetColor(0x69a1bf);
            table.Default.Selected.Text = factory.GetColor(0xff, 0);
            table.Default.Selected.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.SelectedMouseOver = new SuperTabItemStateColorTable();
            table.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xfcfdfe), factory.GetColor(0xd2e6fa));
            table.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xffffff);
            table.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0x69a1bf);
            table.Default.SelectedMouseOver.Text = factory.GetColor(0xff, 0);
            table.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.MouseOver = new SuperTabItemStateColorTable();
            table.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xf7fcfe), factory.GetColor(0x81d0f1));
            table.Default.MouseOver.InnerBorder = factory.GetColor(0xffffff);
            table.Default.MouseOver.OuterBorder = factory.GetColor(0x69a1bf);
            table.Default.MouseOver.Text = factory.GetColor(0xff, 0);
            table.Default.MouseOver.CloseMarker = factory.GetColor(0x1a4875);
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Default;
            return table;
        }

        private static SuperTabPanelColorTable GetVisualStudio2008DocumentPanelColorTable(ColorFactory factory)
        {
            SuperTabPanelColorTable table = new SuperTabPanelColorTable {
                Default = { 
                    Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xd2e6fa)),
                    InnerBorder = factory.GetColor(0xffffff),
                    OuterBorder = factory.GetColor(0x69a1bf)
                }
            };
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Default;
            return table;
        }

        internal static SuperTabColorTable GetVS2010BackstageBlueColorTable(SuperTabColorTable ct, ColorFactory factory)
        {
            ct ??= new SuperTabColorTable();
            ct.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xcad3e2), factory.GetColor(0xaeb9cd));
            ct.InnerBorder = factory.GetColor(0xabbccd);
            ct.OuterBorder = factory.GetColor(0xcad5e4);
            ct.ControlBoxDefault.Image = factory.GetColor(0);
            ct.ControlBoxMouseOver.Background = factory.GetColor(0xceedfa);
            ct.ControlBoxMouseOver.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxMouseOver.Image = factory.GetColor(0xff, 0);
            ct.ControlBoxPressed.Background = factory.GetColor(0xb7cae0);
            ct.ControlBoxPressed.Border = factory.GetColor(0x3399ff);
            ct.ControlBoxPressed.Image = factory.GetColor(0xff, 0);
            ct.InsertMarker = factory.GetColor(0xff, 0);
            ct.SelectionMarker = factory.GetColor(0xff, 0);
            return ct;
        }

        private static SuperTabColorTable GetWinMediaPlayer12ColorTable(ColorFactory factory) => 
            new SuperTabColorTable { 
                Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xe1ebf7)),
                InnerBorder = factory.GetColor(0xffffff),
                OuterBorder = factory.GetColor(0xbccbdd),
                ControlBoxDefault = { Image = factory.GetColor(0xff, 0) },
                ControlBoxMouseOver = { 
                    Background = factory.GetColor(0xceedfa),
                    Border = factory.GetColor(0x3399ff),
                    Image = factory.GetColor(0xff, 0)
                },
                ControlBoxPressed = { 
                    Background = factory.GetColor(0xb7cae0),
                    Border = factory.GetColor(0x3399ff),
                    Image = factory.GetColor(0xff, 0)
                },
                InsertMarker = factory.GetColor(0xff, 0x80)
            };

        private static SuperTabItemColorTable GetWinMediaPlayer12ItemColorTable(ColorFactory factory)
        {
            SuperTabItemColorTable table = new SuperTabItemColorTable {
                Default = { Normal = new SuperTabItemStateColorTable() }
            };
            table.Default.Normal.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xd9e0e8), factory.GetColor(0xeaf2fa));
            table.Default.Normal.Background.AdaptiveGradient = false;
            table.Default.Normal.InnerBorder = factory.GetColor(0xeeeeef);
            table.Default.Normal.OuterBorder = factory.GetColor(0xa6bad0);
            table.Default.Normal.Text = factory.GetColor(0xff, 0);
            table.Default.Normal.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.Selected = new SuperTabItemStateColorTable();
            table.Default.Selected.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xf4f9ff), factory.GetColor(0xeff6fd));
            table.Default.Selected.Background.AdaptiveGradient = false;
            table.Default.Selected.InnerBorder = factory.GetColor(0xffffff);
            table.Default.Selected.OuterBorder = factory.GetColor(0xbccbdd);
            table.Default.Selected.Text = factory.GetColor(0x2963);
            table.Default.Selected.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.SelectedMouseOver = new SuperTabItemStateColorTable();
            table.Default.SelectedMouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xf2f8fd));
            table.Default.SelectedMouseOver.Background.AdaptiveGradient = false;
            table.Default.SelectedMouseOver.InnerBorder = factory.GetColor(0xffffff);
            table.Default.SelectedMouseOver.OuterBorder = factory.GetColor(0xbccbdd);
            table.Default.SelectedMouseOver.Text = factory.GetColor(0x2963);
            table.Default.SelectedMouseOver.CloseMarker = factory.GetColor(0x1a4875);
            table.Default.MouseOver = new SuperTabItemStateColorTable();
            table.Default.MouseOver.Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xffffff), factory.GetColor(0xf2f8fd));
            table.Default.MouseOver.Background.AdaptiveGradient = false;
            table.Default.MouseOver.InnerBorder = factory.GetColor(0xffffff);
            table.Default.MouseOver.OuterBorder = factory.GetColor(0xbccbdd);
            table.Default.MouseOver.Text = factory.GetColor(0x2963);
            table.Default.MouseOver.CloseMarker = factory.GetColor(0x1a4875);
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Default;
            return table;
        }

        private static SuperTabPanelColorTable GetWinMediaPlayer12PanelColorTable(ColorFactory factory)
        {
            SuperTabPanelColorTable table = new SuperTabPanelColorTable {
                Default = { Background = new SuperTabLinearGradientColorTable(factory.GetColor(0xeff6fd)) }
            };
            table.Default.Background.AdaptiveGradient = false;
            table.Default.InnerBorder = factory.GetColor(0xffffff);
            table.Default.OuterBorder = factory.GetColor(0xbccbdd);
            table.Left = table.Default;
            table.Bottom = table.Default;
            table.Right = table.Default;
            return table;
        }

        public static bool IsOfficeMobile2014Color(eTabItemColor ec)
        {
            switch (ec)
            {
                case eTabItemColor.OfficeMobile2014Teal:
                case eTabItemColor.OfficeMobile2014Blue:
                case eTabItemColor.OfficeMobile2014Gold:
                case eTabItemColor.OfficeMobile2014Green:
                case eTabItemColor.OfficeMobile2014Coral:
                case eTabItemColor.OfficeMobile2014Lilac:
                case eTabItemColor.OfficeMobile2014Orange:
                case eTabItemColor.OfficeMobile2014Pink:
                    return true;
            }
            return false;
        }
    }
}

