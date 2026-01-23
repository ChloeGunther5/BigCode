namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Windows.Forms.VisualStyles;

    internal class Office2007RibbonTabGroupPainter : RibbonTabGroupPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        private Office2007RibbonTabGroupColorTable GetColors(RibbonTabItemGroup group)
        {
            Office2007RibbonTabGroupColorTable table = null;
            if (group.CustomColorName != "")
            {
                table = this.m_ColorTable.RibbonTabGroupColors[group.CustomColorName];
            }
            table ??= this.m_ColorTable.RibbonTabGroupColors[Enum.GetName(typeof(eRibbonTabGroupColor), group.Color)];
            if ((table == null) && (this.m_ColorTable.RibbonTabGroupColors.Count > 0))
            {
                table = this.m_ColorTable.RibbonTabGroupColors[0];
            }
            return table;
        }

        protected virtual Rectangle GetTextBounds(RibbonTabGroupRendererEventArgs e) => 
            e.Bounds;

        protected virtual eTextFormat GetTextFormat() => 
            eTextFormat.VerticalCenter;

        protected virtual ThemeTextFormat GetThemeFormat() => 
            ThemeTextFormat.EndEllipsis | ThemeTextFormat.SingleLine | ThemeTextFormat.VCenter | ThemeTextFormat.Center;

        protected virtual Themes.RECT GetThemeTextBounds(Rectangle rect) => 
            new Themes.RECT(new Rectangle(0, 0, rect.Width, rect.Height));

        public override unsafe void PaintTabGroup(RibbonTabGroupRendererEventArgs e)
        {
            Graphics g = e.Graphics;
            Office2007RibbonTabGroupColorTable colors = this.GetColors(e.RibbonTabItemGroup);
            if (colors != null)
            {
                if (!e.ItemPaintArgs.GlassEnabled)
                {
                    this.PaintTabGroupBackground(g, colors, e.Bounds, e.GroupBounds, false);
                    ElementStyle style = e.RibbonTabItemGroup.Style;
                    style.FreezeEvents = true;
                    style.TextColor = colors.Text;
                    style.TextShadowColor = Color.Empty;
                    style.TextShadowOffset = Point.Empty;
                    ElementStyleDisplay.PaintText(new ElementStyleDisplayInfo(style, e.Graphics, this.GetTextBounds(e)), e.RibbonTabItemGroup.GroupTitle, e.GroupFont, false, e.RibbonTabItemGroup.Style.TextFormat | this.GetTextFormat());
                    style.TextColor = style.TextColor;
                    style.TextShadowColor = style.TextShadowColor;
                    style.TextShadowOffset = style.TextShadowOffset;
                    style.FreezeEvents = false;
                }
                else if (!e.ItemPaintArgs.CachedPaint)
                {
                    this.PaintTabGroupBackground(g, colors, e.Bounds, e.GroupBounds, true);
                    Rectangle bounds = e.Bounds;
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Height -= 2;
                    IntPtr hdc = g.GetHdc();
                    Font groupFont = e.GroupFont;
                    string groupTitle = e.RibbonTabItemGroup.GroupTitle;
                    ThemeTextFormat themeFormat = this.GetThemeFormat();
                    try
                    {
                        IntPtr hDC = WinApi.CreateCompatibleDC(hdc);
                        try
                        {
                            WinApi.BITMAPINFO structure = new WinApi.BITMAPINFO {
                                biWidth = bounds.Width,
                                biHeight = -bounds.Height,
                                biPlanes = 1,
                                biBitCount = 0x20
                            };
                            structure.biSize = Marshal.SizeOf(structure);
                            IntPtr hObject = WinApi.CreateDIBSection(hdc, structure, 0, 0, IntPtr.Zero, 0);
                            WinApi.SelectObject(hDC, hObject);
                            IntPtr ptr4 = groupFont.ToHfont();
                            WinApi.SelectObject(hDC, ptr4);
                            Themes.RECT themeTextBounds = this.GetThemeTextBounds(bounds);
                            VisualStyleRenderer renderer = new VisualStyleRenderer(VisualStyleElement.Window.Caption.Active);
                            Themes.DTTOPTS dttopts = new Themes.DTTOPTS {
                                iGlowSize = 10,
                                crText = new Themes.COLORREF(colors.Text),
                                dwFlags = 0x2001
                            };
                            if (((colors.Background == null) || colors.Background.IsEmpty) || (colors.Background.Start.A < 0xff))
                            {
                                Themes.DTTOPTS* dttoptsPtr1 = &dttopts;
                                dttoptsPtr1->dwFlags |= 0x800;
                            }
                            dttopts.dwSize = Marshal.SizeOf(dttopts);
                            using (Graphics graphics2 = Graphics.FromHdc(hDC))
                            {
                                this.PaintTabGroupBackground(graphics2, colors, new Rectangle(0, 0, bounds.Width, bounds.Height + 2), new Rectangle(0, 0, bounds.Width, bounds.Height + 2), true);
                            }
                            Themes.DrawThemeTextEx(renderer.Handle, hDC, 0, 0, groupTitle, -1, (int) themeFormat, ref themeTextBounds, ref dttopts);
                            WinApi.BitBlt(hdc, bounds.Left, bounds.Top, bounds.Width, bounds.Height, hDC, 0, 0, 0xcc0020);
                            WinApi.DeleteObject(ptr4);
                            WinApi.DeleteObject(hObject);
                        }
                        finally
                        {
                            WinApi.DeleteDC(hDC);
                        }
                    }
                    finally
                    {
                        g.ReleaseHdc(hdc);
                    }
                }
            }
        }

        protected virtual unsafe void PaintTabGroupBackground(Graphics g, Office2007RibbonTabGroupColorTable colorTable, Rectangle bounds, Rectangle groupBounds, bool glassEnabled)
        {
            if (colorTable != null)
            {
                Rectangle rectangle = bounds;
                Rectangle* rectanglePtr1 = &rectangle;
                rectanglePtr1.Height -= 2;
                Rectangle r = rectangle;
                Rectangle* rectanglePtr2 = &r;
                rectanglePtr2.Width--;
                float[] factors = new float[3];
                factors[1] = 0.1f;
                factors[2] = 0.9f;
                float[] positions = new float[3];
                positions[1] = glassEnabled ? 0.4f : 0.7f;
                positions[2] = 1f;
                DisplayHelp.FillRectangle(g, r, colorTable.Background.Start, colorTable.Background.End, 90, factors, positions);
                if (!colorTable.BackgroundHighlight.IsEmpty && ((rectangle.Width > 0) && (rectangle.Height > 0)))
                {
                    Rectangle rect = new Rectangle(rectangle.X - (rectangle.Width * 3), rectangle.Y, rectangle.Width * 7, (int) (rectangle.Height * 4.5f));
                    GraphicsPath path = new GraphicsPath();
                    path.AddEllipse(rect);
                    PathGradientBrush brush = new PathGradientBrush(path) {
                        CenterColor = colorTable.BackgroundHighlight.Start
                    };
                    brush.SurroundColors = new Color[] { colorTable.BackgroundHighlight.End };
                    brush.CenterPoint = new PointF((float) (rect.X + (rect.Width / 2)), (float) rectangle.Bottom);
                    Blend blend = new Blend();
                    float[] numArray3 = new float[3];
                    numArray3[1] = 0.05f;
                    numArray3[2] = 1f;
                    blend.Factors = numArray3;
                    float[] numArray4 = new float[3];
                    numArray4[1] = 0.8f;
                    numArray4[2] = 1f;
                    blend.Positions = numArray4;
                    brush.Blend = blend;
                    path.Dispose();
                    g.FillRectangle(brush, r);
                    brush.Dispose();
                    path.Dispose();
                }
                using (Pen pen = new Pen(Color.FromArgb(0x40, ControlPaint.Dark(colorTable.BackgroundHighlight.Start))))
                {
                    g.DrawLine(pen, rectangle.X, rectangle.Bottom, rectangle.Right - 1, rectangle.Bottom);
                }
                rectangle = bounds;
                SmoothingMode smoothingMode = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.Default;
                Rectangle rectangle4 = groupBounds;
                if (!colorTable.Border.IsEmpty)
                {
                    DisplayHelp.FillRectangle(g, new Rectangle(rectangle4.X, rectangle.Y, 1, rectangle.Height), colorTable.Border);
                    DisplayHelp.FillRectangle(g, new Rectangle(rectangle4.Right - 1, rectangle.Y, 1, rectangle.Height), colorTable.Border);
                    DisplayHelp.FillRectangle(g, new Rectangle(rectangle4.X, rectangle.Bottom - 1, 1, rectangle4.Height - rectangle.Height), colorTable.Border.End, Color.Transparent, 90);
                    DisplayHelp.FillRectangle(g, new Rectangle(rectangle4.Right - 1, rectangle.Bottom - 1, 1, rectangle4.Height - rectangle.Height), colorTable.Border.End, Color.Transparent, 90);
                }
                g.SmoothingMode = smoothingMode;
            }
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this.m_ColorTable;
            set => 
                this.m_ColorTable = value;
        }
    }
}

