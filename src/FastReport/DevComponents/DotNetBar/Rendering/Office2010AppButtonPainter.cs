namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2010AppButtonPainter : Office2007ButtonItemPainter
    {
        public override Office2007ButtonItemColorTable GetColorTable(ButtonItem button, eButtonContainer buttonCont)
        {
            Office2007ColorTable colorTable = base.ColorTable;
            Office2007ButtonItemColorTable table2 = null;
            if (button.CustomColorName != "")
            {
                table2 = colorTable.ApplicationButtonColors[button.CustomColorName];
            }
            table2 ??= colorTable.ApplicationButtonColors[button.GetColorTableName()];
            if ((table2 == null) && (colorTable.ApplicationButtonColors.Count > 0))
            {
                table2 = colorTable.ApplicationButtonColors[0];
            }
            return Office2010ColorTable.GetFallBackAppButtonColorTable();
        }

        protected override Color GetTextColor(ButtonItem button, ItemPaintArgs pa) => 
            base.GetTextColor(button, pa, this.GetColorTable(button, eButtonContainer.RibbonStrip));

        public override unsafe void PaintButtonBackground(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            Office2007ButtonItemColorTable colorTable = this.GetColorTable(button, eButtonContainer.RibbonStrip);
            Office2007ButtonItemStateColorTable pressed = colorTable.Default;
            if (button.IsMouseDown)
            {
                pressed = colorTable.Pressed;
            }
            else if (button.IsMouseOver)
            {
                pressed = colorTable.MouseOver;
            }
            Rectangle displayRectangle = button.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Width--;
            Graphics g = pa.Graphics;
            using (GraphicsPath path = DisplayHelp.GetRoundedRectanglePath(displayRectangle, 2, 2, 0, 0))
            {
                DisplayHelp.FillPath(g, path, pressed.Background);
                if ((pressed.BottomBackgroundHighlight != null) && !pressed.BottomBackgroundHighlight.IsEmpty)
                {
                    Rectangle rect = new Rectangle(displayRectangle.X - 12, (displayRectangle.Y + (displayRectangle.Height / 2)) - 4, displayRectangle.Width + 0x18, displayRectangle.Height + 4);
                    using (GraphicsPath path2 = new GraphicsPath())
                    {
                        path2.AddEllipse(rect);
                        using (PathGradientBrush brush = new PathGradientBrush(path2))
                        {
                            brush.CenterColor = pressed.BottomBackgroundHighlight.Start;
                            brush.SurroundColors = new Color[] { pressed.BottomBackgroundHighlight.End };
                            brush.CenterPoint = new PointF((float) (rect.X + (rect.Width / 2)), (float) (displayRectangle.Bottom - 1));
                            g.FillRectangle(brush, displayRectangle);
                        }
                    }
                }
                if ((pressed.InnerBorder != null) && !pressed.InnerBorder.IsEmpty)
                {
                    Rectangle bounds = displayRectangle;
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.Y++;
                    Rectangle* rectanglePtr3 = &bounds;
                    rectanglePtr3.Width--;
                    Rectangle* rectanglePtr4 = &bounds;
                    rectanglePtr4.X++;
                    DisplayHelp.DrawGradientRectangle(g, bounds, pressed.InnerBorder, 1);
                    using (Pen pen = new Pen(ColorScheme.GetColor(10, 0xffffff)))
                    {
                        g.DrawLine(pen, (int) (bounds.X + 1), (int) (bounds.Y + 1), (int) (bounds.X + 1), (int) (bounds.Bottom - 1));
                        g.DrawLine(pen, (int) (bounds.Right - 2), (int) (bounds.Y + 1), (int) (bounds.Right - 2), (int) (bounds.Bottom - 1));
                    }
                }
                DisplayHelp.DrawGradientPathBorder(g, path, pressed.OuterBorder, 1);
            }
        }

        public override void PaintButtonImage(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle imagebounds)
        {
            if (string.IsNullOrEmpty(button.Text))
            {
                Rectangle displayRectangle = button.DisplayRectangle;
                displayRectangle.X += (displayRectangle.Width - imagebounds.Width) / 2;
                displayRectangle.Y += (displayRectangle.Height - imagebounds.Height) / 2;
                displayRectangle.Width = imagebounds.Width;
                displayRectangle.Height = imagebounds.Height;
                base.PaintButtonImage(button, pa, image, displayRectangle);
            }
        }

        public override unsafe void PaintButtonText(ButtonItem button, ItemPaintArgs pa, Color textColor, CompositeImage image)
        {
            Rectangle displayRectangle = button.DisplayRectangle;
            displayRectangle.Inflate(-1, -1);
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Width--;
            Office2007ButtonItemColorTable colorTable = this.GetColorTable(button, eButtonContainer.RibbonStrip);
            Color shadowColor = Color.FromArgb(0x20, Color.Black);
            if ((colorTable.Default != null) && ((colorTable.Default.OuterBorder != null) && !colorTable.Default.OuterBorder.IsEmpty))
            {
                shadowColor = colorTable.Default.OuterBorder.Start;
            }
            if (pa.GlassEnabled)
            {
                Office2007RibbonControlPainter.PaintShadowTextOnGlass(pa.Graphics, button.Text, pa.Font, displayRectangle, ThemeTextFormat.HidePrefix | ThemeTextFormat.SingleLine | ThemeTextFormat.VCenter | ThemeTextFormat.Center, textColor, shadowColor, true);
            }
            else
            {
                eTextFormat format = eTextFormat.HidePrefix | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter;
                displayRectangle.Offset(1, 1);
                TextDrawing.DrawString(pa.Graphics, button.Text, pa.Font, shadowColor, displayRectangle, format);
                displayRectangle.Offset(-1, -1);
                TextDrawing.DrawString(pa.Graphics, button.Text, pa.Font, textColor, displayRectangle, format);
            }
        }
    }
}

