namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.Ribbon;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class RibbonPredefinedColorSchemes
    {
        public static void ApplyGrayColorScheme(RibbonBar b)
        {
            b.BackgroundStyle.Reset();
            b.BackgroundMouseOverStyle.Reset();
            b.TitleStyle.Reset();
            b.TitleStyleMouseOver.Reset();
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColor"].SetValue(b.BackgroundStyle, ColorScheme.GetColor("CFD5E2"));
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColor2"].SetValue(b.BackgroundStyle, ColorScheme.GetColor("C2C9D9"));
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColorGradientAngle"].SetValue(b.BackgroundStyle, (int) 90);
            TypeDescriptor.GetProperties(b.BackgroundMouseOverStyle)["BackColor"].SetValue(b.BackgroundMouseOverStyle, ColorScheme.GetColor("EFEFEF"));
            TypeDescriptor.GetProperties(b.BackgroundMouseOverStyle)["BackColor2"].SetValue(b.BackgroundMouseOverStyle, ColorScheme.GetColor("D2DAED"));
            TypeDescriptor.GetProperties(b.BackgroundMouseOverStyle)["BackColorGradientAngle"].SetValue(b.BackgroundMouseOverStyle, (int) 90);
            TypeDescriptor.GetProperties(b.TitleStyle)["BackColor"].SetValue(b.TitleStyle, ColorScheme.GetColor("6A7080"));
            TypeDescriptor.GetProperties(b.TitleStyle)["BackColor2"].SetValue(b.TitleStyle, ColorScheme.GetColor("A8B2CC"));
            TypeDescriptor.GetProperties(b.TitleStyle)["BackColorGradientAngle"].SetValue(b.TitleStyle, (int) 90);
            TypeDescriptor.GetProperties(b.TitleStyle)["TextColor"].SetValue(b.TitleStyle, Color.White);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingTop"].SetValue(b.TitleStyle, 3);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingBottom"].SetValue(b.TitleStyle, 2);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingLeft"].SetValue(b.TitleStyle, 2);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingRight"].SetValue(b.TitleStyle, 2);
            TypeDescriptor.GetProperties(b.TitleStyle)["TextShadowColor"].SetValue(b.TitleStyle, Color.Black);
            TypeDescriptor.GetProperties(b.TitleStyle)["TextShadowOffset"].SetValue(b.TitleStyle, new Point(1, 1));
            TypeDescriptor.GetProperties(b.TitleStyle)["Border"].SetValue(b.TitleStyle, eStyleBorderType.None);
            TypeDescriptor.GetProperties(b.TitleStyleMouseOver)["BackColor"].SetValue(b.TitleStyleMouseOver, ColorScheme.GetColor("53607D"));
            TypeDescriptor.GetProperties(b.TitleStyleMouseOver)["BackColor2"].SetValue(b.TitleStyleMouseOver, ColorScheme.GetColor("8BA1CA"));
            b.Invalidate();
        }

        public static void ApplyGrayColorScheme(RibbonControl b)
        {
            b.BackgroundStyle.Reset();
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColor"].SetValue(b.BackgroundStyle, ColorScheme.GetColor("F4F4F4"));
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColor2"].SetValue(b.BackgroundStyle, ColorScheme.GetColor("CFCFCF"));
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColorGradientAngle"].SetValue(b.BackgroundStyle, 0);
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColorGradientType"].SetValue(b.BackgroundStyle, eGradientType.Radial);
            b.Invalidate(true);
        }

        public static void ApplyOffice2003ColorScheme(RibbonBar b)
        {
            b.Invalidate();
        }

        public static void ApplyOffice2003ColorScheme(RibbonControl b)
        {
            ApplyRibbonOffice2003ElementStyle(b.BackgroundStyle);
            b.Invalidate(true);
        }

        public static void ApplyOffice2007ColorScheme(RibbonBar b)
        {
            b.Invalidate();
        }

        public static void ApplyOffice2007ColorScheme(RibbonControl b)
        {
            b.Invalidate(true);
        }

        public static void ApplyOffice2007ColorTable()
        {
            foreach (Form form in Application.OpenForms)
            {
                ApplyOffice2007ColorTable(form);
            }
        }

        public static void ApplyOffice2007ColorTable(Control form)
        {
            if (form != null)
            {
                if (!(GlobalManager.Renderer is Office2007Renderer))
                {
                    throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
                }
                ColorScheme legacyColors = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors;
                foreach (Control control in form.Controls)
                {
                    ChangeOffice2007ColorTable(control, legacyColors);
                }
                if (form is RibbonForm)
                {
                    form.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.BackColor;
                }
                if (form is OfficeForm)
                {
                    ((OfficeForm) form).InvalidateNonClient(true);
                }
                form.Invalidate(true);
            }
        }

        public static void ApplyOrangeColorScheme(RibbonBar b)
        {
            b.BackgroundStyle.Reset();
            b.BackgroundMouseOverStyle.Reset();
            b.TitleStyle.Reset();
            b.TitleStyleMouseOver.Reset();
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColor"].SetValue(b.BackgroundStyle, ColorScheme.GetColor("CFD5E2"));
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColor2"].SetValue(b.BackgroundStyle, ColorScheme.GetColor("C2C9D9"));
            TypeDescriptor.GetProperties(b.BackgroundStyle)["BackColorGradientAngle"].SetValue(b.BackgroundStyle, (int) 90);
            TypeDescriptor.GetProperties(b.TitleStyle)["BackColor"].SetValue(b.TitleStyle, ColorScheme.GetColor("CBA950"));
            TypeDescriptor.GetProperties(b.TitleStyle)["BackColor2"].SetValue(b.TitleStyle, ColorScheme.GetColor("FED665"));
            TypeDescriptor.GetProperties(b.TitleStyle)["BackColorGradientAngle"].SetValue(b.TitleStyle, (int) 90);
            TypeDescriptor.GetProperties(b.TitleStyle)["TextColor"].SetValue(b.TitleStyle, Color.White);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingTop"].SetValue(b.TitleStyle, 3);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingBottom"].SetValue(b.TitleStyle, 2);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingLeft"].SetValue(b.TitleStyle, 2);
            TypeDescriptor.GetProperties(b.TitleStyle)["PaddingRight"].SetValue(b.TitleStyle, 2);
            TypeDescriptor.GetProperties(b.TitleStyle)["TextShadowColor"].SetValue(b.TitleStyle, Color.Black);
            TypeDescriptor.GetProperties(b.TitleStyle)["TextShadowOffset"].SetValue(b.TitleStyle, new Point(1, 1));
            TypeDescriptor.GetProperties(b.TitleStyle)["Border"].SetValue(b.TitleStyle, eStyleBorderType.None);
            b.Invalidate();
        }

        internal static void ApplyQatElementStyle(ElementStyle style, QatToolbar qat)
        {
            if (qat.Parent is RibbonControl)
            {
                style.Reset();
                eDotNetBarStyle effectiveStyle = qat.EffectiveStyle;
                if ((effectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(effectiveStyle))
                {
                    Office2007QuickAccessToolbarStateColorTable standalone = GetOffice2007ColorTable(qat.Parent as RibbonControl).QuickAccessToolbar.Standalone;
                    style.BackColor = standalone.BottomBackground.Start;
                    style.BackColor2 = standalone.BottomBackground.End;
                    style.BackColorGradientAngle = standalone.BottomBackground.GradientAngle;
                    style.Border = eStyleBorderType.Solid;
                    style.BorderWidth = 1;
                    style.CornerType = eCornerType.Square;
                    style.BorderColor = standalone.OutterBorderColor;
                    style.BorderColorLight = standalone.InnerBorderColor;
                }
                else if (effectiveStyle == eDotNetBarStyle.Windows7)
                {
                    Office2007QuickAccessToolbarStateColorTable standalone = GetOffice2007ColorTable(qat.Parent as RibbonControl).QuickAccessToolbar.Standalone;
                    style.BackColor = standalone.BottomBackground.Start;
                    style.BackColor2 = standalone.BottomBackground.End;
                    style.BackColorGradientAngle = standalone.BottomBackground.GradientAngle;
                    style.Border = eStyleBorderType.Solid;
                    style.BorderWidth = 1;
                    style.CornerType = eCornerType.Square;
                    style.BorderColor = standalone.OutterBorderColor;
                    style.BorderColorLight = standalone.InnerBorderColor;
                }
                else if (effectiveStyle != eDotNetBarStyle.Office2007)
                {
                    style.BackColorSchemePart = eColorSchemePart.BarBackground;
                    style.BackColor2SchemePart = eColorSchemePart.BarBackground2;
                    style.BackColorGradientAngle = 90;
                }
                else
                {
                    Office2007QuickAccessToolbarStateColorTable standalone = GetOffice2007ColorTable(qat.Parent as RibbonControl).QuickAccessToolbar.Standalone;
                    style.BackColor = standalone.BottomBackground.Start;
                    style.BackColor2 = standalone.BottomBackground.End;
                    style.BackColorGradientAngle = standalone.BottomBackground.GradientAngle;
                    style.Border = eStyleBorderType.Etched;
                    style.BorderWidth = 1;
                    style.CornerType = eCornerType.Rounded;
                    style.CornerDiameter = 2;
                    style.BorderColor = standalone.OutterBorderColor;
                    style.BorderColorLight = standalone.InnerBorderColor;
                }
            }
        }

        internal static void ApplyRibbonBarElementStyle(ElementStyle backStyle, ElementStyle backMouseOverStyle, ElementStyle titleStyle, ElementStyle titleMouseOverStyle, RibbonBar b)
        {
            if (b.EffectiveStyle == eDotNetBarStyle.Office2007)
            {
                Office2007ColorTable c = GetOffice2007ColorTable(b);
                ApplyRibbonBarOffice2007ElementStyle(backStyle, backMouseOverStyle, titleStyle, titleMouseOverStyle, c);
            }
            else if (b.EffectiveStyle == eDotNetBarStyle.Office2010)
            {
                Office2007ColorTable c = GetOffice2007ColorTable(b);
                ApplyRibbonBarOffice2010ElementStyle(backStyle, backMouseOverStyle, titleStyle, titleMouseOverStyle, c);
            }
            else if (StyleManager.IsMetro(b.EffectiveStyle))
            {
                Office2007ColorTable c = GetOffice2007ColorTable(b);
                ApplyRibbonBarMetroElementStyle(backStyle, backMouseOverStyle, titleStyle, titleMouseOverStyle, c);
            }
            else if (b.EffectiveStyle != eDotNetBarStyle.Windows7)
            {
                ApplyRibbonBarOffice2003ElementStyle(backStyle, backMouseOverStyle, titleStyle, titleMouseOverStyle);
            }
            else
            {
                Office2007ColorTable c = GetOffice2007ColorTable(b);
                ApplyRibbonBarWindows7ElementStyle(backStyle, backMouseOverStyle, titleStyle, titleMouseOverStyle, c);
            }
        }

        internal static void ApplyRibbonBarMetroElementStyle(ElementStyle backStyle, ElementStyle backMouseOverStyle, ElementStyle titleStyle, ElementStyle titleMouseOverStyle, Office2007ColorTable c)
        {
            backStyle.Reset();
            backMouseOverStyle.Reset();
            titleStyle.Reset();
            titleMouseOverStyle.Reset();
            backStyle.BorderRight = eStyleBorderType.Solid;
            backStyle.BorderRightWidth = 1;
            backStyle.CornerType = eCornerType.Square;
            backStyle.BorderColor = c.RibbonBar.Default.OuterBorder.Start;
            backStyle.BorderColor2 = c.RibbonBar.Default.OuterBorder.End;
            backStyle.BackColorGradientAngle = 90;
            if (c.RibbonBar.Default.BottomBackground == null)
            {
                backStyle.BackColor = c.RibbonBar.Default.TopBackground.Start;
                backStyle.BackColor2 = c.RibbonBar.Default.TopBackground.End;
            }
            else
            {
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.Start, 0f));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.End, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.Start, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.End, 1f));
            }
            backStyle.PaddingTop = 2;
            backStyle.PaddingLeft = 2;
            backStyle.PaddingRight = 2;
            backMouseOverStyle.BorderColor = c.RibbonBar.MouseOver.OuterBorder.Start;
            backMouseOverStyle.BorderColor2 = c.RibbonBar.MouseOver.OuterBorder.End;
            backMouseOverStyle.BackColorGradientAngle = 90;
            if (c.RibbonBar.MouseOver.BottomBackground == null)
            {
                backStyle.BackColor = c.RibbonBar.MouseOver.TopBackground.Start;
                backStyle.BackColor2 = c.RibbonBar.MouseOver.TopBackground.End;
            }
            else
            {
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.Start, 0f));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.End, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.Start, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.End, 1f));
            }
            if (c.RibbonBar.Default.TitleBackground != null)
            {
                titleStyle.BackColor = c.RibbonBar.Default.TitleBackground.Start;
                titleStyle.BackColor2 = c.RibbonBar.Default.TitleBackground.End;
                titleStyle.BackColorGradientAngle = 90;
            }
            titleStyle.TextAlignment = eStyleTextAlignment.Center;
            titleStyle.TextColor = c.RibbonBar.Default.TitleText;
            titleStyle.TextShadowOffset = Point.Empty;
            titleStyle.PaddingTop = 1;
            titleStyle.PaddingBottom = 1;
            if (c.RibbonBar.MouseOver.TitleBackground != null)
            {
                titleMouseOverStyle.BackColor = c.RibbonBar.MouseOver.TitleBackground.Start;
                titleMouseOverStyle.BackColor2 = c.RibbonBar.MouseOver.TitleBackground.End;
                titleMouseOverStyle.BackColorGradientAngle = 90;
                titleMouseOverStyle.BackColorGradientType = eGradientType.Radial;
            }
            titleMouseOverStyle.TextAlignment = eStyleTextAlignment.Center;
            titleMouseOverStyle.TextColor = c.RibbonBar.MouseOver.TitleText;
            titleStyle.HideMnemonic = true;
            titleMouseOverStyle.HideMnemonic = true;
        }

        internal static void ApplyRibbonBarOffice2003ElementStyle(ElementStyle backStyle, ElementStyle backMouseOverStyle, ElementStyle titleStyle, ElementStyle titleMouseOverStyle)
        {
            backStyle.Reset();
            backMouseOverStyle.Reset();
            titleStyle.Reset();
            titleMouseOverStyle.Reset();
            backStyle.BackColorSchemePart = eColorSchemePart.BarBackground2;
            backStyle.BackColor2SchemePart = eColorSchemePart.BarBackground;
            backStyle.BackColorGradientAngle = 90;
            titleStyle.BackColorSchemePart = eColorSchemePart.PanelBackground;
            titleStyle.BackColor2SchemePart = eColorSchemePart.PanelBackground2;
            titleStyle.BackColorGradientAngle = 90;
            titleStyle.TextColorSchemePart = eColorSchemePart.PanelText;
            titleStyle.PaddingTop = 1;
            titleStyle.PaddingBottom = 1;
            titleStyle.PaddingLeft = 2;
            titleStyle.PaddingRight = 2;
            titleStyle.TextShadowColor = Color.Black;
            titleStyle.TextShadowOffset = new Point(1, 1);
            titleStyle.BorderColorSchemePart = eColorSchemePart.PanelBorder;
            titleStyle.Border = eStyleBorderType.Solid;
            titleStyle.BorderWidth = 1;
        }

        internal static void ApplyRibbonBarOffice2007ElementStyle(ElementStyle backStyle, ElementStyle backMouseOverStyle, ElementStyle titleStyle, ElementStyle titleMouseOverStyle, Office2007ColorTable c)
        {
            backStyle.Reset();
            backMouseOverStyle.Reset();
            titleStyle.Reset();
            titleMouseOverStyle.Reset();
            backStyle.Border = eStyleBorderType.Etched;
            backStyle.BorderWidth = 1;
            backStyle.CornerType = eCornerType.Rounded;
            backStyle.CornerDiameter = 2;
            backStyle.BorderColor = c.RibbonBar.Default.OuterBorder.Start;
            backStyle.BorderColor2 = c.RibbonBar.Default.OuterBorder.End;
            backStyle.BorderColorLight = c.RibbonBar.Default.InnerBorder.Start;
            backStyle.BorderColorLight2 = c.RibbonBar.Default.InnerBorder.End;
            backStyle.BackColorGradientAngle = 90;
            if ((c.RibbonBar.Default.TopBackground != null) && (c.RibbonBar.Default.BottomBackground != null))
            {
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.Start, 0f));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.End, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.Start, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.End, 1f));
            }
            backStyle.PaddingLeft = 2;
            backStyle.PaddingRight = 2;
            backMouseOverStyle.BorderColor = c.RibbonBar.MouseOver.OuterBorder.Start;
            backMouseOverStyle.BorderColor2 = c.RibbonBar.MouseOver.OuterBorder.End;
            backMouseOverStyle.BorderColorLight = c.RibbonBar.MouseOver.InnerBorder.Start;
            backMouseOverStyle.BorderColorLight2 = c.RibbonBar.MouseOver.InnerBorder.End;
            backMouseOverStyle.BackColorGradientAngle = 90;
            if ((c.RibbonBar.MouseOver.TopBackground != null) && (c.RibbonBar.MouseOver.BottomBackground != null))
            {
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.Start, 0f));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.End, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.Start, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.End, 1f));
            }
            if (c.RibbonBar.Default.TitleBackground != null)
            {
                titleStyle.BackColor = c.RibbonBar.Default.TitleBackground.Start;
                titleStyle.BackColor2 = c.RibbonBar.Default.TitleBackground.End;
            }
            titleStyle.BackColorGradientAngle = 90;
            titleStyle.TextAlignment = eStyleTextAlignment.Center;
            titleStyle.TextColor = c.RibbonBar.Default.TitleText;
            titleStyle.TextShadowOffset = Point.Empty;
            titleStyle.PaddingTop = 1;
            titleStyle.PaddingBottom = 1;
            if (c.RibbonBar.MouseOver != null)
            {
                if (c.RibbonBar.MouseOver.TitleBackground != null)
                {
                    titleMouseOverStyle.BackColor = c.RibbonBar.MouseOver.TitleBackground.Start;
                    titleMouseOverStyle.BackColor2 = c.RibbonBar.MouseOver.TitleBackground.End;
                }
                titleMouseOverStyle.BackColorGradientAngle = 90;
                titleMouseOverStyle.TextAlignment = eStyleTextAlignment.Center;
                titleMouseOverStyle.TextColor = c.RibbonBar.MouseOver.TitleText;
            }
            titleStyle.HideMnemonic = true;
            titleMouseOverStyle.HideMnemonic = true;
        }

        internal static void ApplyRibbonBarOffice2010ElementStyle(ElementStyle backStyle, ElementStyle backMouseOverStyle, ElementStyle titleStyle, ElementStyle titleMouseOverStyle, Office2007ColorTable c)
        {
            backStyle.Reset();
            backMouseOverStyle.Reset();
            titleStyle.Reset();
            titleMouseOverStyle.Reset();
            backStyle.BorderRight = eStyleBorderType.Etched;
            backStyle.BorderRightWidth = 1;
            backStyle.CornerType = eCornerType.Square;
            backStyle.BorderColor = c.RibbonBar.Default.OuterBorder.Start;
            backStyle.BorderColor2 = c.RibbonBar.Default.OuterBorder.End;
            backStyle.BorderColorLight = c.RibbonBar.Default.InnerBorder.Start;
            backStyle.BorderColorLight2 = c.RibbonBar.Default.InnerBorder.End;
            backStyle.BackColorGradientAngle = 90;
            if (c.RibbonBar.Default.BottomBackground == null)
            {
                backStyle.BackColor = c.RibbonBar.Default.TopBackground.Start;
                backStyle.BackColor2 = c.RibbonBar.Default.TopBackground.End;
            }
            else
            {
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.Start, 0f));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.End, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.Start, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.End, 1f));
            }
            backStyle.PaddingTop = 2;
            backStyle.PaddingLeft = 2;
            backStyle.PaddingRight = 2;
            backMouseOverStyle.BorderColor = c.RibbonBar.MouseOver.OuterBorder.Start;
            backMouseOverStyle.BorderColor2 = c.RibbonBar.MouseOver.OuterBorder.End;
            backMouseOverStyle.BorderColorLight = c.RibbonBar.MouseOver.InnerBorder.Start;
            backMouseOverStyle.BorderColorLight2 = c.RibbonBar.MouseOver.InnerBorder.End;
            backMouseOverStyle.BackColorGradientAngle = 90;
            if (c.RibbonBar.MouseOver.BottomBackground == null)
            {
                backStyle.BackColor = c.RibbonBar.MouseOver.TopBackground.Start;
                backStyle.BackColor2 = c.RibbonBar.MouseOver.TopBackground.End;
            }
            else
            {
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.Start, 0f));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.End, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.Start, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.End, 1f));
            }
            if (c.RibbonBar.Default.TitleBackground != null)
            {
                titleStyle.BackColor = c.RibbonBar.Default.TitleBackground.Start;
                titleStyle.BackColor2 = c.RibbonBar.Default.TitleBackground.End;
                titleStyle.BackColorGradientAngle = 90;
            }
            titleStyle.TextAlignment = eStyleTextAlignment.Center;
            titleStyle.TextColor = c.RibbonBar.Default.TitleText;
            titleStyle.TextShadowOffset = Point.Empty;
            titleStyle.PaddingTop = 1;
            titleStyle.PaddingBottom = 1;
            if (c.RibbonBar.MouseOver.TitleBackground != null)
            {
                titleMouseOverStyle.BackColor = c.RibbonBar.MouseOver.TitleBackground.Start;
                titleMouseOverStyle.BackColor2 = c.RibbonBar.MouseOver.TitleBackground.End;
                titleMouseOverStyle.BackColorGradientAngle = 90;
                titleMouseOverStyle.BackColorGradientType = eGradientType.Radial;
            }
            titleMouseOverStyle.TextAlignment = eStyleTextAlignment.Center;
            titleMouseOverStyle.TextColor = c.RibbonBar.MouseOver.TitleText;
            titleStyle.HideMnemonic = true;
            titleMouseOverStyle.HideMnemonic = true;
        }

        internal static void ApplyRibbonBarWindows7ElementStyle(ElementStyle backStyle, ElementStyle backMouseOverStyle, ElementStyle titleStyle, ElementStyle titleMouseOverStyle, Office2007ColorTable c)
        {
            backStyle.Reset();
            backMouseOverStyle.Reset();
            titleStyle.Reset();
            titleMouseOverStyle.Reset();
            backStyle.BorderRight = eStyleBorderType.Etched;
            backStyle.BorderRightWidth = 1;
            backStyle.CornerType = eCornerType.Square;
            backStyle.BorderColor = c.RibbonBar.Default.OuterBorder.Start;
            backStyle.BorderColor2 = c.RibbonBar.Default.OuterBorder.End;
            backStyle.BorderColorLight = c.RibbonBar.Default.InnerBorder.Start;
            backStyle.BorderColorLight2 = c.RibbonBar.Default.InnerBorder.End;
            backStyle.BackColorGradientAngle = 90;
            if (c.RibbonBar.Default.BottomBackground == null)
            {
                backStyle.BackColor = c.RibbonBar.Default.TopBackground.Start;
                backStyle.BackColor2 = c.RibbonBar.Default.TopBackground.End;
            }
            else
            {
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.Start, 0f));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.TopBackground.End, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.Start, c.RibbonBar.Default.TopBackgroundHeight));
                backStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.Default.BottomBackground.End, 1f));
            }
            backStyle.PaddingTop = 2;
            backStyle.PaddingLeft = 2;
            backStyle.PaddingRight = 2;
            backMouseOverStyle.BorderColor = c.RibbonBar.MouseOver.OuterBorder.Start;
            backMouseOverStyle.BorderColor2 = c.RibbonBar.MouseOver.OuterBorder.End;
            backMouseOverStyle.BorderColorLight = c.RibbonBar.MouseOver.InnerBorder.Start;
            backMouseOverStyle.BorderColorLight2 = c.RibbonBar.MouseOver.InnerBorder.End;
            backMouseOverStyle.BackColorGradientAngle = 90;
            if (c.RibbonBar.MouseOver.BottomBackground == null)
            {
                backStyle.BackColor = c.RibbonBar.MouseOver.TopBackground.Start;
                backStyle.BackColor2 = c.RibbonBar.MouseOver.TopBackground.End;
            }
            else
            {
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.Start, 0f));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.TopBackground.End, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.Start, c.RibbonBar.MouseOver.TopBackgroundHeight));
                backMouseOverStyle.BackColorBlend.Add(new BackgroundColorBlend(c.RibbonBar.MouseOver.BottomBackground.End, 1f));
            }
            if (c.RibbonBar.Default.TitleBackground != null)
            {
                titleStyle.BackColor = c.RibbonBar.Default.TitleBackground.Start;
                titleStyle.BackColor2 = c.RibbonBar.Default.TitleBackground.End;
                titleStyle.BackColorGradientAngle = 90;
            }
            titleStyle.TextAlignment = eStyleTextAlignment.Center;
            titleStyle.TextColor = c.RibbonBar.Default.TitleText;
            titleStyle.TextShadowOffset = Point.Empty;
            titleStyle.PaddingTop = 1;
            titleStyle.PaddingBottom = 1;
            if (c.RibbonBar.MouseOver.TitleBackground != null)
            {
                titleMouseOverStyle.BackColor = c.RibbonBar.MouseOver.TitleBackground.Start;
                titleMouseOverStyle.BackColor2 = c.RibbonBar.MouseOver.TitleBackground.End;
                titleMouseOverStyle.BackColorGradientAngle = 90;
                titleMouseOverStyle.BackColorGradientType = eGradientType.Radial;
            }
            titleMouseOverStyle.TextAlignment = eStyleTextAlignment.Center;
            titleMouseOverStyle.TextColor = c.RibbonBar.MouseOver.TitleText;
            titleStyle.HideMnemonic = true;
            titleMouseOverStyle.HideMnemonic = true;
        }

        internal static void ApplyRibbonElementStyle(ElementStyle style, RibbonControl rc)
        {
            eDotNetBarStyle effectiveStyle = rc.Style;
            if (effectiveStyle == eDotNetBarStyle.StyleManagerControlled)
            {
                effectiveStyle = StyleManager.GetEffectiveStyle();
            }
            if ((rc != null) && (effectiveStyle == eDotNetBarStyle.Office2007))
            {
                ApplyRibbonOffice2007ElementStyle(style, GetOffice2007ColorTable(rc));
            }
            else if ((rc != null) && ((effectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(effectiveStyle)))
            {
                ApplyRibbonOffice2010ElementStyle(style, GetOffice2007ColorTable(rc), rc.RibbonStrip.IsGlassEnabled);
            }
            else if ((rc != null) && (effectiveStyle == eDotNetBarStyle.Windows7))
            {
                ApplyRibbonWindows7ElementStyle(style, GetOffice2007ColorTable(rc));
            }
            else
            {
                ApplyRibbonOffice2003ElementStyle(style);
            }
        }

        internal static void ApplyRibbonOffice2003ElementStyle(ElementStyle backStyle)
        {
            backStyle.Reset();
            backStyle.BackColorSchemePart = eColorSchemePart.BarBackground2;
            backStyle.BackColor2SchemePart = eColorSchemePart.BarBackground;
            backStyle.BackColorGradientAngle = 90;
        }

        internal static void ApplyRibbonOffice2007ElementStyle(ElementStyle backStyle, Office2007ColorTable ct)
        {
            backStyle.Reset();
            backStyle.BackColor = ct.RibbonControl.TabsBackground.Start;
            backStyle.BackColor2 = ct.RibbonControl.TabsBackground.End;
            backStyle.BackColorGradientAngle = ct.RibbonControl.TabsBackground.GradientAngle;
            backStyle.BackColorGradientType = eGradientType.Linear;
        }

        internal static void ApplyRibbonOffice2010ElementStyle(ElementStyle backStyle, Office2007ColorTable ct, bool isGlassEnabled)
        {
            backStyle.Reset();
            backStyle.BackColor = ct.RibbonControl.TabsBackground.Start;
            backStyle.BackColor2 = ct.RibbonControl.TabsBackground.End;
            backStyle.BackColorGradientAngle = ct.RibbonControl.TabsBackground.GradientAngle;
            backStyle.BackColorGradientType = eGradientType.Linear;
            if (isGlassEnabled)
            {
                backStyle.BackColor = ct.RibbonControl.TabsGlassBackground.End;
                backStyle.BackColor2 = ct.RibbonControl.TabsGlassBackground.Start;
                backStyle.BackColorGradientAngle = ct.RibbonControl.TabsGlassBackground.GradientAngle;
                backStyle.BackColorGradientType = eGradientType.Radial;
            }
        }

        internal static void ApplyRibbonWindows7ElementStyle(ElementStyle backStyle, Office2007ColorTable ct)
        {
            backStyle.Reset();
            backStyle.BackColor = ct.RibbonControl.TabsBackground.Start;
            backStyle.BackColor2 = ct.RibbonControl.TabsBackground.End;
            backStyle.BackColorGradientAngle = ct.RibbonControl.TabsBackground.GradientAngle;
            backStyle.BackColorGradientType = eGradientType.Linear;
        }

        public static void ChangeOffice2007ColorTable(eOffice2007ColorScheme colorTable)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Office2007ColorTable(colorTable);
            ApplyOffice2007ColorTable();
        }

        public static void ChangeOffice2007ColorTable(eOffice2007ColorScheme colorTable, Color baseSchemeColor)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Office2007ColorTable(colorTable, baseSchemeColor);
            ApplyOffice2007ColorTable();
        }

        private static void ChangeOffice2007ColorTable(Control cont, ColorScheme cs)
        {
            bool flag = true;
            switch (cont)
            {
                case ((PanelEx _) && (((PanelEx) cont).ColorSchemeStyle == eDotNetBarStyle.Office2007)):
                    (cont as PanelEx).ColorSchemeStyle = eDotNetBarStyle.Office2007;
                    cont.Invalidate();
                    break;
            }
            if ((cont is PanelControl) && (((PanelControl) cont).EffectiveColorSchemeStyle == eDotNetBarStyle.Office2007))
            {
                PanelControl control = cont as PanelControl;
                control.RefreshStyleSystemColors();
                control.Invalidate();
            }
            else if ((cont is ExpandablePanel) && (((ExpandablePanel) cont).ColorSchemeStyle == eDotNetBarStyle.Office2007))
            {
                cont.Invalidate();
            }
            else if (cont is RibbonControl)
            {
                ((RibbonControl) cont).RibbonStrip.InitDefaultStyles();
                cont.Invalidate(true);
            }
            else if (cont is RibbonBar)
            {
                cont.Invalidate();
            }
            else if (cont is FastReport.DevComponents.DotNetBar.TabControl)
            {
                FastReport.DevComponents.DotNetBar.TabControl control2 = cont as FastReport.DevComponents.DotNetBar.TabControl;
                if ((control2.Style == eTabStripStyle.Office2007Dock) || (control2.Style == eTabStripStyle.Office2007Document))
                {
                    control2.Style = control2.Style;
                }
            }
            else if (cont is TabStrip)
            {
                TabStrip strip = cont as TabStrip;
                if ((strip.Style == eTabStripStyle.Office2007Dock) || (strip.Style == eTabStripStyle.Office2007Document))
                {
                    strip.Style = strip.Style;
                }
            }
            else if (cont is SideBar)
            {
                SideBar bar = cont as SideBar;
                if (bar.Style == eDotNetBarStyle.Office2007)
                {
                    bar.Invalidate();
                }
            }
            else if (cont is RibbonForm)
            {
                cont.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.BackColor;
                if (cont is OfficeForm)
                {
                    ((OfficeForm) cont).InvalidateNonClient(true);
                }
            }
            else if ((cont is DockSite) && (cont.Dock == DockStyle.Top))
            {
                DockSite site = cont as DockSite;
                if (site.Owner != null)
                {
                    foreach (Bar bar2 in site.Owner.Bars)
                    {
                        if (bar2.DockSide == eDockSide.None)
                        {
                            bar2.Invalidate(true);
                            ChangeOffice2007ColorTable(bar2, cs);
                        }
                    }
                }
            }
            else if (cont is ComboBoxEx)
            {
                ((ComboBoxEx) cont).Style = ((ComboBoxEx) cont).Style;
            }
            else if (cont is NavigationPane)
            {
                ((NavigationPane) cont).Office2007ColorTableChanged();
            }
            else if ((cont is BaseItemControl) && (((BaseItemControl) cont).Style == eDotNetBarStyle.Office2007))
            {
                cont.Invalidate();
            }
            else if (cont is ListViewEx)
            {
                ListViewEx ex2 = cont as ListViewEx;
                ex2.Invalidate(true);
                ex2.ResetCachedColorTableReference();
            }
            else if (cont is DataGridViewX)
            {
                cont.Invalidate(true);
            }
            else if ((cont is DGHScrollBar) || (cont is DGVScrollBar))
            {
                cont.Invalidate();
            }
            else if (cont is WarningBox)
            {
                ((WarningBox) cont).UpdateColorScheme();
            }
            else if (cont is FastReport.DevComponents.AdvTree.AdvTree)
            {
                cont.Invalidate();
            }
            if (flag)
            {
                foreach (Control control3 in cont.Controls)
                {
                    ChangeOffice2007ColorTable(control3, cs);
                }
            }
        }

        public static void ChangeOffice2007ColorTable(Control form, eOffice2007ColorScheme colorTable)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Office2007ColorTable(colorTable);
            ApplyOffice2007ColorTable(form);
        }

        public static void ChangeOffice2007ColorTable(Control form, eOffice2007ColorScheme colorTable, Color baseSchemeColor)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Office2007ColorTable(colorTable, baseSchemeColor);
            ApplyOffice2007ColorTable(form);
        }

        public static void ChangeOffice2010ColorTable(eOffice2010ColorScheme colorTable, Color baseSchemeColor)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Office2010ColorTable(colorTable, baseSchemeColor);
            ApplyOffice2007ColorTable();
        }

        public static void ChangeOffice2010ColorTable(Control form, eOffice2010ColorScheme colorTable)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Office2010ColorTable(colorTable);
            ApplyOffice2007ColorTable(form);
        }

        public static void ChangeOffice2010ColorTable(Control form, eOffice2010ColorScheme colorTable, Color baseSchemeColor)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Office2010ColorTable(colorTable, baseSchemeColor);
            ApplyOffice2007ColorTable(form);
        }

        public static void ChangeStyle(eDotNetBarStyle newStyle)
        {
            foreach (Form form in Application.OpenForms)
            {
                ChangeStyle(newStyle, form);
            }
        }

        public static void ChangeStyle(eDotNetBarStyle newStyle, Color blendColor)
        {
            foreach (Form form in Application.OpenForms)
            {
                ChangeStyle(newStyle, form, false, blendColor);
            }
        }

        public static void ChangeStyle(eDotNetBarStyle newStyle, Control parentForm)
        {
            ChangeStyle(newStyle, parentForm, false, Color.Empty);
        }

        public static void ChangeStyle(eDotNetBarStyle newStyle, Control parentForm, Color blendColor)
        {
            ChangeStyle(newStyle, parentForm, false, blendColor);
        }

        private static void ChangeStyle(eDotNetBarStyle newStyle, Control parentForm, bool designMode, Color blendColor)
        {
            if ((newStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(newStyle))
            {
                ((Office2007Renderer) GlobalManager.Renderer).ColorTable = !blendColor.IsEmpty ? new Office2010ColorTable(eOffice2010ColorScheme.Silver, blendColor) : new Office2010ColorTable();
            }
            else if (newStyle == eDotNetBarStyle.Windows7)
            {
                ((Office2007Renderer) GlobalManager.Renderer).ColorTable = !blendColor.IsEmpty ? new Windows7ColorTable(eWindows7ColorScheme.Blue, blendColor) : new Windows7ColorTable();
            }
            else if (newStyle == eDotNetBarStyle.Office2007)
            {
                ((Office2007Renderer) GlobalManager.Renderer).ColorTable = !blendColor.IsEmpty ? new Office2007ColorTable(eOffice2007ColorScheme.Blue, blendColor) : new Office2007ColorTable();
            }
            ColorScheme legacyColors = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors;
            foreach (Control control in parentForm.Controls)
            {
                ChangeStyle(control, newStyle, designMode, legacyColors);
            }
        }

        private static void ChangeStyle(Control cont, eDotNetBarStyle style, bool designMode, ColorScheme cs)
        {
            eDotNetBarStyle effectiveStyle = style;
            if (style == eDotNetBarStyle.StyleManagerControlled)
            {
                effectiveStyle = StyleManager.GetEffectiveStyle();
            }
            bool flag = true;
            switch (cont)
            {
                case ((PanelEx _) && (((PanelEx) cont).ColorSchemeStyle == eDotNetBarStyle.Office2007)):
                    (cont as PanelEx).ColorSchemeStyle = style;
                    cont.Invalidate();
                    break;
            }
            if ((cont is PanelControl) && (((PanelControl) cont).ColorSchemeStyle == eDotNetBarStyle.Office2007))
            {
                PanelControl control = cont as PanelControl;
                control.ColorSchemeStyle = style;
                control.RefreshStyleSystemColors();
                control.Invalidate();
            }
            else if ((cont is ExpandablePanel) && (((ExpandablePanel) cont).ColorSchemeStyle == eDotNetBarStyle.Office2007))
            {
                (cont as ExpandablePanel).ColorSchemeStyle = style;
                cont.Invalidate();
            }
            else if (cont is RibbonControl)
            {
                RibbonControl ribbon = (RibbonControl) cont;
                if ((effectiveStyle != eDotNetBarStyle.Office2010) && ((effectiveStyle != eDotNetBarStyle.Windows7) && !StyleManager.IsMetro(effectiveStyle)))
                {
                    if ((effectiveStyle == eDotNetBarStyle.Office2007) && ((ribbon.Items.Count > 0) && (ribbon.Items[0] is ApplicationButton)))
                    {
                        ApplicationButton item = (ApplicationButton) ribbon.Items[0];
                        if (!item.ImageFixedSize.IsEmpty)
                        {
                            item.ImageFixedSize = Size.Empty;
                        }
                        ribbon.Items.Remove(item);
                        ribbon.QuickToolbarItems.Insert(0, item);
                    }
                }
                else
                {
                    BaseItem appButton = GetAppButton(ribbon);
                    switch (appButton)
                    {
                        case (null):
                            break;

                        case ((ButtonItem _) && ((ButtonItem) appButton).ImageFixedSize.IsEmpty):
                            ((ButtonItem) appButton).ImageFixedSize = new Size(0x10, 0x10);
                            break;
                    }
                }
                if (((style == eDotNetBarStyle.StyleManagerControlled) && (ribbon.Style == style)) || (style != eDotNetBarStyle.StyleManagerControlled))
                {
                    ribbon.Style = style;
                }
                ribbon.RibbonStrip.InitDefaultStyles();
                ribbon.Invalidate(true);
                if (ribbon.IsHandleCreated && ((ribbon.SelectedRibbonTabItem != null) && (ribbon.SelectedRibbonTabItem.Panel != null)))
                {
                    ribbon.SelectedRibbonTabItem.Panel.PerformLayout();
                }
                flag = false;
            }
            else if (cont is RibbonBar)
            {
                (cont as RibbonBar).Style = style;
                cont.Invalidate();
            }
            else if (cont is FastReport.DevComponents.DotNetBar.TabControl)
            {
                FastReport.DevComponents.DotNetBar.TabControl control3 = cont as FastReport.DevComponents.DotNetBar.TabControl;
                control3.Style = GetTabControlStyle(control3.TabStrip, style);
            }
            else if (cont is TabStrip)
            {
                TabStrip tab = cont as TabStrip;
                tab.Style = GetTabControlStyle(tab, style);
            }
            else if (cont is SideBar)
            {
                SideBar bar2 = cont as SideBar;
                bar2.Style = style;
                bar2.Invalidate();
            }
            else if (cont is RibbonForm)
            {
                cont.BackColor = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Form.BackColor;
                if (cont is OfficeForm)
                {
                    ((OfficeForm) cont).InvalidateNonClient(true);
                }
            }
            else if ((cont is DockSite) && (cont.Dock == DockStyle.Top))
            {
                DockSite site = cont as DockSite;
                if (site.Owner != null)
                {
                    foreach (Bar bar3 in site.Owner.Bars)
                    {
                        if (bar3.DockSide == eDockSide.None)
                        {
                            bar3.Invalidate(true);
                            ChangeOffice2007ColorTable(bar3, cs);
                        }
                    }
                }
            }
            else if (cont is ComboBoxEx)
            {
                ((ComboBoxEx) cont).Style = style;
            }
            else if (cont is NavigationPane)
            {
                ((NavigationPane) cont).Style = style;
                if (BarFunctions.IsOffice2007Style(style))
                {
                    ((NavigationPane) cont).Office2007ColorTableChanged();
                }
            }
            else
            {
                switch (cont)
                {
                    case (BaseItemControl _):
                        ((BaseItemControl) cont).Style = style;
                        cont.Invalidate();
                        break;

                    case (ListViewEx _):
                    {
                        ListViewEx ex2 = cont as ListViewEx;
                        ex2.Invalidate(true);
                        ex2.ResetCachedColorTableReference();
                        break;
                    }
                    case (DataGridViewX _):
                        cont.Invalidate(true);
                        break;

                    case ((DGHScrollBar _) || (DGVScrollBar _)):
                        cont.Invalidate();
                        break;

                    case (WarningBox _):
                        ((WarningBox) cont).UpdateColorScheme();
                        break;

                    case (FastReport.DevComponents.AdvTree.AdvTree _):
                        cont.Invalidate();
                        break;
                }
            }
            if (flag)
            {
                foreach (Control control4 in cont.Controls)
                {
                    ChangeOffice2007ColorTable(control4, cs);
                }
            }
        }

        public static void ChangeWindows7ColorTable(eWindows7ColorScheme colorTable, Color baseSchemeColor)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Windows7ColorTable(colorTable, baseSchemeColor);
            ApplyOffice2007ColorTable();
        }

        public static void ChangeWindows7ColorTable(Control form, eWindows7ColorScheme colorTable)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Windows7ColorTable(colorTable);
            ApplyOffice2007ColorTable(form);
        }

        public static void ChangeWindows7ColorTable(Control form, eWindows7ColorScheme colorTable, Color baseSchemeColor)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                throw new InvalidOperationException("GlobalManager.Renderer is not Office2007Renderer. Cannot change the color table. Make sure that renderer is set to Office2007Renderer");
            }
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Dispose();
            ((Office2007Renderer) GlobalManager.Renderer).ColorTable = new Windows7ColorTable(colorTable, baseSchemeColor);
            ApplyOffice2007ColorTable(form);
        }

        private static BaseItem GetAppButton(RibbonControl ribbon)
        {
            BaseItem item = null;
            int num = 0;
            while (true)
            {
                if (num < ribbon.QuickToolbarItems.Count)
                {
                    if (!(ribbon.QuickToolbarItems[num] is ApplicationButton))
                    {
                        num++;
                        continue;
                    }
                    item = ribbon.QuickToolbarItems[num];
                }
                return item;
            }
        }

        private static ColorScheme GetColorScheme() => 
            !(GlobalManager.Renderer is Office2007Renderer) ? new ColorScheme() : ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors;

        internal static Office2007ColorTable GetOffice2007ColorTable(RibbonBar b)
        {
            Office2007ColorTable colorTable = null;
            if (((b.RenderMode != eRenderMode.Custom) && (b.RenderMode != eRenderMode.Instance)) || (b.Renderer == null))
            {
                Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
                if (renderer != null)
                {
                    colorTable = renderer.ColorTable;
                }
            }
            else
            {
                Office2007Renderer renderer = b.Renderer as Office2007Renderer;
                if (renderer != null)
                {
                    colorTable = renderer.ColorTable;
                }
            }
            return new Office2007ColorTable();
        }

        internal static Office2007ColorTable GetOffice2007ColorTable(RibbonControl b)
        {
            Office2007ColorTable colorTable = null;
            if (((b.RibbonStrip.RenderMode != eRenderMode.Custom) && (b.RibbonStrip.RenderMode != eRenderMode.Instance)) || (b.RibbonStrip.Renderer == null))
            {
                Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
                if (renderer != null)
                {
                    colorTable = renderer.ColorTable;
                }
            }
            else
            {
                Office2007Renderer renderer = b.RibbonStrip.Renderer as Office2007Renderer;
                if (renderer != null)
                {
                    colorTable = renderer.ColorTable;
                }
            }
            return new Office2007ColorTable();
        }

        private static Office2007MenuColorTable GetOffice2007MenuColorTable()
        {
            Office2007MenuColorTable menu = null;
            if (GlobalManager.Renderer is Office2007Renderer)
            {
                menu = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.Menu;
            }
            return menu;
        }

        private static eTabStripStyle GetTabControlStyle(TabStrip tab, eDotNetBarStyle style)
        {
            if ((style != eDotNetBarStyle.Office2007) && ((style != eDotNetBarStyle.Office2010) && ((style != eDotNetBarStyle.Windows7) && !StyleManager.IsMetro(style))))
            {
                if (style == eDotNetBarStyle.VS2005)
                {
                    return eTabStripStyle.VS2005;
                }
            }
            else if ((tab.Style != eTabStripStyle.Office2007Dock) || (tab.Style != eTabStripStyle.Office2007Document))
            {
                return eTabStripStyle.Office2007Document;
            }
            return tab.Style;
        }

        public static void SetRibbonBarStyle(RibbonBar bar, eDotNetBarStyle style)
        {
            bar.BackgroundStyle.Reset();
            bar.BackgroundMouseOverStyle.Reset();
            bar.TitleStyle.Reset();
            bar.TitleStyleMouseOver.Reset();
            bar.Style = style;
            bar.Invalidate();
        }

        public static void SetRibbonControlStyle(RibbonControl r, eDotNetBarStyle style)
        {
            r.BackgroundStyle.Reset();
            if ((style == eDotNetBarStyle.Office2010) || ((style == eDotNetBarStyle.Windows7) || (StyleManager.IsMetro(style) || (style != r.Style))))
            {
                ChangeStyle(r, style, r.IsDesignMode, GetColorScheme());
            }
            else
            {
                r.Style = style;
                foreach (Control control in r.Controls)
                {
                    if (control is RibbonPanel)
                    {
                        RibbonPanel panel = control as RibbonPanel;
                        panel.Style.Reset();
                        panel.StyleMouseDown.Reset();
                        panel.StyleMouseOver.Reset();
                        panel.ColorSchemeStyle = style;
                    }
                    else if (control is RibbonBar)
                    {
                        SetRibbonBarStyle(control as RibbonBar, style);
                    }
                    foreach (Control control2 in control.Controls)
                    {
                        if (control2 is RibbonBar)
                        {
                            SetRibbonBarStyle(control2 as RibbonBar, style);
                        }
                    }
                }
            }
            r.Invalidate(true);
        }

        public static void SetupFileMenuContainer(ItemContainer topContainer)
        {
            Office2007MenuColorTable table = GetOffice2007MenuColorTable();
            if (table != null)
            {
                topContainer.LayoutOrientation = eOrientation.Vertical;
                topContainer.BackgroundStyle.PaddingBottom = 3;
                topContainer.BackgroundStyle.PaddingLeft = 3;
                topContainer.BackgroundStyle.PaddingRight = 3;
                topContainer.BackgroundStyle.PaddingTop = 8;
                BackgroundColorBlend[] array = new BackgroundColorBlend[table.FileBackgroundBlend.Count];
                table.FileBackgroundBlend.CopyTo(array);
                topContainer.BackgroundStyle.BackColorBlend.Clear();
                topContainer.BackgroundStyle.BackColorBlend.AddRange(array);
            }
        }

        public static void SetupMenuBottomContainer(ItemContainer bottomContainer)
        {
            Office2007MenuColorTable table = GetOffice2007MenuColorTable();
            if (table != null)
            {
                BackgroundColorBlend[] array = new BackgroundColorBlend[table.FileBottomContainerBackgroundBlend.Count];
                table.FileBottomContainerBackgroundBlend.CopyTo(array);
                bottomContainer.BackgroundStyle.BackColorBlend.Clear();
                bottomContainer.BackgroundStyle.BackColorBlend.AddRange(array);
                bottomContainer.BackgroundStyle.BackColorGradientAngle = 90;
                bottomContainer.HorizontalItemAlignment = eHorizontalItemsAlignment.Right;
            }
        }

        public static void SetupMenuColumnOneContainer(ItemContainer menuColumn)
        {
            Office2007MenuColorTable table = GetOffice2007MenuColorTable();
            if (table != null)
            {
                menuColumn.BackgroundStyle.BackColor = table.FileColumnOneBackground;
                menuColumn.BackgroundStyle.BorderRight = eStyleBorderType.Solid;
                menuColumn.BackgroundStyle.BorderRightColor = table.FileColumnOneBorder;
                menuColumn.BackgroundStyle.BorderRightWidth = 1;
                menuColumn.BackgroundStyle.PaddingRight = 1;
                menuColumn.LayoutOrientation = eOrientation.Vertical;
                menuColumn.MinimumSize = new Size(120, 0);
            }
        }

        public static void SetupMenuColumnTwoContainer(ItemContainer columnTwo)
        {
            Office2007MenuColorTable table = GetOffice2007MenuColorTable();
            if (table != null)
            {
                columnTwo.BackgroundStyle.BackColor = table.FileColumnTwoBackground;
                columnTwo.LayoutOrientation = eOrientation.Vertical;
                columnTwo.MinimumSize = new Size(180, 0);
            }
        }

        public static void SetupTwoColumnMenuContainer(ItemContainer twoColumnMenu)
        {
            Office2007MenuColorTable table = GetOffice2007MenuColorTable();
            if (table != null)
            {
                twoColumnMenu.BackgroundStyle.BorderBottom = eStyleBorderType.Double;
                twoColumnMenu.BackgroundStyle.BorderBottomWidth = 1;
                twoColumnMenu.BackgroundStyle.BorderColor = table.FileContainerBorder;
                twoColumnMenu.BackgroundStyle.BorderColorLight = table.FileContainerBorderLight;
                twoColumnMenu.BackgroundStyle.BorderLeft = eStyleBorderType.Double;
                twoColumnMenu.BackgroundStyle.BorderLeftWidth = 1;
                twoColumnMenu.BackgroundStyle.BorderRight = eStyleBorderType.Double;
                twoColumnMenu.BackgroundStyle.BorderRightWidth = 1;
                twoColumnMenu.BackgroundStyle.BorderTop = eStyleBorderType.Double;
                twoColumnMenu.BackgroundStyle.BorderTopWidth = 1;
                twoColumnMenu.BackgroundStyle.PaddingBottom = 2;
                twoColumnMenu.BackgroundStyle.PaddingLeft = 2;
                twoColumnMenu.BackgroundStyle.PaddingRight = 2;
                twoColumnMenu.BackgroundStyle.PaddingTop = 2;
                twoColumnMenu.ItemSpacing = 0;
            }
        }

        internal static ElementStyle StyleFromRibbonBarStateColorTable(Office2007RibbonBarStateColorTable table)
        {
            ElementStyle style = new ElementStyle {
                Border = eStyleBorderType.Etched,
                BorderWidth = 1,
                CornerType = eCornerType.Rounded,
                CornerDiameter = 3,
                BorderColor = table.OuterBorder.Start,
                BorderColor2 = table.OuterBorder.End,
                BorderColorLight = table.InnerBorder.Start,
                BorderColorLight2 = table.InnerBorder.End,
                BackColorGradientAngle = 90
            };
            if ((table.BottomBackground != null) && !table.BottomBackground.IsEmpty)
            {
                style.BackColorBlend.Add(new BackgroundColorBlend(table.TopBackground.Start, 0f));
                style.BackColorBlend.Add(new BackgroundColorBlend(table.TopBackground.End, table.TopBackgroundHeight));
                style.BackColorBlend.Add(new BackgroundColorBlend(table.BottomBackground.Start, table.TopBackgroundHeight));
                style.BackColorBlend.Add(new BackgroundColorBlend(table.BottomBackground.End, 1f));
            }
            else if ((table.TopBackground != null) && !table.TopBackground.IsEmpty)
            {
                style.BackColor = table.TopBackground.Start;
                style.BackColor2 = table.TopBackground.End;
            }
            return style;
        }
    }
}

