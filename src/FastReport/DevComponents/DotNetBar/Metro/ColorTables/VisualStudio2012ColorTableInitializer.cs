namespace FastReport.DevComponents.DotNetBar.Metro.ColorTables
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Metro.Helpers;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal class VisualStudio2012ColorTableInitializer
    {
        private const double DEGREE = 0.0027777777777777779;

        public static void CreateColors(MetroColorTable metroTable, Office2007ColorTable officeMetroColorTable, Color canvasColor, Color baseColor)
        {
            MetroPartColors metroColors = CreateMetroPartColors(canvasColor, baseColor);
            metroTable.CanvasColor = metroColors.CanvasColor;
            metroTable.CanvasColorShadeLight = metroColors.CanvasColorLightShade;
            metroTable.CanvasColorShadeLighter = metroColors.CanvasColorLighterShade;
            metroTable.ForeColor = metroColors.TextColor;
            metroTable.BaseColor = baseColor;
            metroTable.EditControlBackColor = metroColors.EditControlBackColor;
            metroTable.MetroPartColors = metroColors;
            metroTable.MetroAppForm.BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0);
            metroTable.MetroAppForm.BorderColors = new BorderColors(metroColors.BaseColor);
            metroTable.MetroAppForm.BorderColorsInactive = new BorderColors(metroColors.BaseColorLight);
            metroTable.MetroForm.BorderThickness = new Thickness(1.0, 1.0, 1.0, 1.0);
            metroTable.MetroForm.BorderColors = new BorderColors[] { new BorderColors(metroColors.BaseColor) };
            metroTable.MetroForm.BorderColorsInactive = new BorderColors[] { new BorderColors(metroColors.BaseColorLight), new BorderColors(metroColors.BaseColorLight), new BorderColors(metroColors.BaseColorLight), new BorderColors(metroColors.BaseColorLight) };
            metroTable.MetroTab.ActiveCaptionText = metroColors.TextInactiveColor;
            metroTable.MetroTab.InactiveCaptionText = metroColors.TextDisabledColor;
            metroTable.MetroTab.MetroTabItem.Default = GetMetroTabItemStateTable(metroColors.TextInactiveColor);
            metroTable.MetroTab.MetroTabItem.Selected = GetMetroTabItemStateTable(metroColors.BaseColor);
            metroTable.MetroTab.MetroTabItem.Disabled = GetMetroTabItemStateTable(metroColors.TextDisabledColor);
            metroTable.MetroTab.MetroTabItem.MouseOver = GetMetroTabItemStateTable(metroColors.TextInactiveColor, metroColors.BaseColor);
            metroTable.MetroTab.MetroTabItem.Pressed = null;
            metroTable.MetroTab.TabPanelBackgroundStyle = new ElementStyle(metroColors.TextColor, metroColors.CanvasColor);
            metroTable.MetroToolbar.BackgroundStyle = new ElementStyle(metroColors.TextColor, metroColors.CanvasColor);
            metroTable.MetroStatusBar.BackgroundStyle = new ElementStyle(metroColors.TextColor, metroColors.BaseColor);
            metroTable.MetroStatusBar.TopBorders = new Color[0];
            metroTable.MetroStatusBar.BottomBorders = new Color[0];
            metroTable.MetroStatusBar.ResizeMarkerLightColor = Color.FromArgb(0x5c, Color.White);
            metroTable.MetroStatusBar.ResizeMarkerColor = metroColors.BaseColorDark;
            VisualStudio2012OfficeColorTableInitializer.InitializeColorTable(officeMetroColorTable, ColorFactory.Empty, metroColors);
        }

        public static MetroColorTable CreateColorTable(MetroColorGeneratorParameters colorParams) => 
            CreateColorTable(colorParams.CanvasColor, colorParams.BaseColor);

        public static MetroColorTable CreateColorTable(Color canvasColor, Color baseColor)
        {
            MetroColorTable metroTable = new MetroColorTable();
            Office2007ColorTable officeMetroColorTable = new Office2007ColorTable();
            CreateColors(metroTable, officeMetroColorTable, canvasColor, baseColor);
            if (StyleManager.IsMetro(StyleManager.Style))
            {
                ((Office2007Renderer) GlobalManager.Renderer).ColorTable = officeMetroColorTable;
            }
            return metroTable;
        }

        public static MetroPartColors CreateMetroPartColors(Color canvasColor, Color baseColor)
        {
            ColorFunctions.HLSColor color = ColorFunctions.RGBToHSL(canvasColor);
            ColorFunctions.HLSColor color2 = ColorFunctions.RGBToHSL(baseColor);
            HSVColor color3 = ColorHelpers.ColorToHSV(baseColor);
            HSVColor color4 = ColorHelpers.ColorToHSV(canvasColor);
            MetroPartColors colors = new MetroPartColors {
                CanvasColor = canvasColor,
                BaseColor = baseColor,
                TextColor = (color.Lightness < 0.4) ? Color.White : Color.Black
            };
            colors.TextInactiveColor = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (colors.TextColor == Color.White) ? (color4.Value + 0.53) : (color4.Value - 0.47));
            colors.TextDisabledColor = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (colors.TextColor == Color.Black) ? (color4.Value - 0.33) : (color4.Value + 0.67));
            colors.TextLightColor = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (colors.TextColor == Color.Black) ? (color4.Value - 0.6) : (color4.Value + 0.4));
            colors.CanvasColorDarkShade = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (colors.TextColor == Color.Black) ? (color4.Value - 0.33) : (color4.Value + 0.33));
            colors.CanvasColorLightShade = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (colors.TextColor == Color.White) ? (color4.Value + 0.17) : (color4.Value - 0.17));
            colors.CanvasColorLighterShade = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (colors.TextColor == Color.White) ? (color4.Value + 0.05) : (color4.Value - 0.05));
            colors.CanvasColorLight = (colors.TextColor == Color.Black) ? ColorHelpers.HSVToColor(0.0, 0.0, 0.999) : ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, color4.Value + 0.06);
            colors.BaseTextColor = GetTextColor(baseColor);
            colors.BaseColorLight = ColorHelpers.HSVToColor(color3.Hue, GetColorMin(0.08, color3.Saturation - 0.41), color3.Value + 0.3);
            colors.BaseColorLight1 = ColorHelpers.HSVToColor(color3.Hue, GetColorMin(0.05, color3.Saturation - 0.12), color3.Value + 0.12);
            colors.BaseColorLightText = GetTextColor(colors.BaseColorLight);
            colors.BaseColorLightest = ColorHelpers.HSVToColor(color3.Hue, GetColorMin(0.05, color3.Saturation - 0.6), color3.Value + 0.5);
            colors.BaseColorLighter = ColorHelpers.HSVToColor(color3.Hue, GetColorMin(0.08, color3.Saturation - 0.46), color3.Value + 0.39);
            colors.BaseColorDark = ColorHelpers.HSVToColor(color3.Hue, color3.Saturation + 0.1, color3.Value - 0.06);
            colors.BaseColorDarker = ColorFunctions.HLSToRGB(color2.Hue, color2.Lightness - 0.2, color2.Saturation);
            colors.ComplementColor = ColorHelpers.HSVToColor(GetComplementHue(color3.Hue), color3.Saturation, color3.Value + ((color3.Value > 0.5) ? -0.35 : 0.0));
            ColorFunctions.HLSColor color5 = ColorFunctions.RGBToHSL(colors.ComplementColor);
            HSVColor color6 = ColorHelpers.ColorToHSV(colors.ComplementColor);
            colors.ComplementColorLight = ColorHelpers.HSVToColor(color6.Hue, color6.Saturation, color6.Value + 0.2);
            colors.ComplementColorDark = ColorFunctions.HLSToRGB(color5.Hue, color5.Lightness - 0.1, color5.Saturation);
            colors.ComplementColorDarker = ColorFunctions.HLSToRGB(color5.Hue, color5.Lightness - 0.2, color5.Saturation);
            colors.ComplementColorText = GetTextColor(colors.ComplementColor);
            colors.ComplementColorLightText = GetTextColor(colors.ComplementColorLight);
            colors.BaseButtonGradientStart = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (color4.Value > 0.0) ? (color4.Value - 0.01) : (color4.Value + 0.08));
            colors.BaseButtonGradientEnd = ColorHelpers.HSVToColor(color4.Hue, color4.Saturation, (color4.Value > 0.0) ? (color4.Value - 0.08) : (color4.Value + 0.2));
            colors.EditControlBackColor = !(colors.TextColor == Color.Black) ? Color.Black : Color.White;
            return colors;
        }

        private static double GetColorMin(double minValue, double value) => 
            (value >= 0.0) ? value : minValue;

        private static double GetComplementHue(double hue) => 
            (hue > 0.37777) ? Math.Max((double) 0.0, (double) (hue - (0.38055555555555559 + (0.2388888888888889 * (hue / 0.6222222))))) : Math.Min((double) 1.0, (double) (hue + (0.38055555555555559 + (0.2388888888888889 * (hue / 0.37777)))));

        private static MetroTabItemStateColorTable GetMetroTabItemStateTable(Color textColor) => 
            GetMetroTabItemStateTable(textColor, Color.Empty);

        private static MetroTabItemStateColorTable GetMetroTabItemStateTable(Color textColor, Color bottomBorderColor)
        {
            ElementStyle background = new ElementStyle(textColor) {
                TextAlignment = eStyleTextAlignment.Center,
                TextLineAlignment = eStyleTextAlignment.Center,
                HideMnemonic = true
            };
            if (!bottomBorderColor.IsEmpty)
            {
                background.BorderBottom = eStyleBorderType.Solid;
                background.BorderBottomWidth = 2;
                background.BorderBottomColor = bottomBorderColor;
            }
            return new MetroTabItemStateColorTable(background);
        }

        private static Color GetTextColor(Color color) => 
            (ColorFunctions.RGBToHSL(color).Lightness < 0.65) ? Color.White : Color.Black;
    }
}

