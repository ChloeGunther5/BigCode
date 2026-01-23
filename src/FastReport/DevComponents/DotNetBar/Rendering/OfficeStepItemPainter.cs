namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class OfficeStepItemPainter : StepItemPainter
    {
        private GraphicsPath GetFirstItemPath(Rectangle r, int arrowSize)
        {
            GraphicsPath path = new GraphicsPath();
            ArcData data = ElementStyleDisplay.GetCornerArc(r, 2, eCornerArc.BottomLeft);
            path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            data = ElementStyleDisplay.GetCornerArc(r, 2, eCornerArc.TopLeft);
            path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            path.AddLine(r.Right - arrowSize, r.Y, r.Right, r.Y + (r.Height / 2));
            path.AddLine(r.Right, r.Y + (r.Height / 2), r.Right - arrowSize, r.Bottom);
            path.CloseAllFigures();
            return path;
        }

        private GraphicsPath GetItemPath(Rectangle r, int arrowSize)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddLine(r.X, r.Y, r.X + arrowSize, r.Y + (r.Height / 2));
            path.AddLine(r.X + arrowSize, r.Y + (r.Height / 2), r.X, r.Bottom);
            path.AddLine(r.X, r.Bottom, r.Right - arrowSize, r.Bottom);
            path.AddLine(r.Right - arrowSize, r.Bottom, r.Right, r.Y + (r.Height / 2));
            path.AddLine(r.Right, r.Y + (r.Height / 2), r.Right - arrowSize, r.Y);
            path.CloseAllFigures();
            return path;
        }

        private GraphicsPath GetLastItemPath(Rectangle r, int arrowSize)
        {
            GraphicsPath path = new GraphicsPath();
            ArcData data = ElementStyleDisplay.GetCornerArc(r, 2, eCornerArc.TopRight);
            path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            data = ElementStyleDisplay.GetCornerArc(r, 2, eCornerArc.BottomRight);
            path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            path.AddLine(r.X, r.Bottom, r.X + arrowSize, r.Y + (r.Height / 2));
            path.AddLine(r.X + arrowSize, r.Y + (r.Height / 2), r.X, r.Y);
            path.CloseAllFigures();
            return path;
        }

        private GraphicsPath GetPath(StepItem item, int arrowSize)
        {
            Rectangle bounds = item.Bounds;
            return this.GetPath(item, arrowSize, bounds);
        }

        private unsafe GraphicsPath GetPath(StepItem item, int arrowSize, Rectangle r)
        {
            Rectangle* rectanglePtr1 = &r;
            rectanglePtr1.Width--;
            Rectangle* rectanglePtr2 = &r;
            rectanglePtr2.Height--;
            return (!item.IsFirst ? (!item.IsLast ? this.GetItemPath(r, arrowSize) : this.GetLastItemPath(r, arrowSize)) : this.GetFirstItemPath(r, arrowSize));
        }

        public override unsafe void Paint(StepItemRendererEventArgs e)
        {
            int num3;
            StepItem item = e.Item;
            OfficeStepItemColorTable stepItem = base.ColorTable.StepItem;
            OfficeStepItemStateColorTable pressed = stepItem.Default;
            if (item.HotTracking && item.IsMouseDown)
            {
                pressed = stepItem.Pressed;
            }
            else if (item.HotTracking && item.IsMouseOver)
            {
                pressed = stepItem.MouseOver;
            }
            OfficeStepItemStateColorTable progress = stepItem.Progress;
            Rectangle empty = Rectangle.Empty;
            Rectangle bounds = item.Bounds;
            int pointerSize = item.GetPointerSize();
            Graphics g = e.ItemPaintArgs.Graphics;
            GraphicsPath path = this.GetPath(item, pointerSize);
            item.ItemPath = path;
            using (Brush brush = DisplayHelp.CreateBrush(path.GetBounds(), ((item.BackColors == null) || (item.BackColors.Length <= 0)) ? pressed.BackColors : item.BackColors, pressed.BackColorsGradientAngle, pressed.BackColorsPositions))
            {
                g.FillPath(brush, path);
            }
            if (item.Value > item.Minimum)
            {
                float num2 = Math.Min((float) 1f, (float) (((float) item.Value) / ((float) (item.Maximum - item.Minimum))));
                if (num2 > 0f)
                {
                    empty = item.Bounds;
                    empty.Width = (int) (empty.Width * num2);
                }
                if (!empty.IsEmpty)
                {
                    Region clip = g.Clip;
                    g.SetClip(empty, CombineMode.Intersect);
                    using (Brush brush2 = DisplayHelp.CreateBrush(path.GetBounds(), ((item.ProgressColors == null) || (item.ProgressColors.Length <= 0)) ? progress.BackColors : item.ProgressColors, progress.BackColorsGradientAngle, progress.BackColorsPositions))
                    {
                        g.FillPath(brush2, path);
                    }
                    g.Clip = clip;
                    clip.Dispose();
                }
            }
            if (pressed.BorderColors.Length <= 0)
            {
                goto TR_0023;
            }
            else
            {
                num3 = pressed.BorderColors.Length - 1;
            }
            goto TR_0035;
        TR_0023:
            Rectangle* rectanglePtr1 = &bounds;
            rectanglePtr1.X += item.Padding.Left;
            Rectangle* rectanglePtr2 = &bounds;
            rectanglePtr2.Y += item.Padding.Top;
            Rectangle* rectanglePtr3 = &bounds;
            rectanglePtr3.Width -= item.Padding.Horizontal;
            Rectangle* rectanglePtr4 = &bounds;
            rectanglePtr4.Height -= item.Padding.Vertical;
            if (!item.IsFirst)
            {
                Rectangle* rectanglePtr5 = &bounds;
                rectanglePtr5.X += pointerSize;
                Rectangle* rectanglePtr6 = &bounds;
                rectanglePtr6.Width -= pointerSize;
            }
            Color textColor = pressed.TextColor;
            if (string.IsNullOrEmpty(item.Symbol))
            {
                if (item.Image != null)
                {
                    g.DrawImage(item.Image, new Rectangle(bounds.X, bounds.Y + ((bounds.Height - item.Image.Height) / 2), item.Image.Width, item.Image.Height));
                    int num5 = item.Image.Width + item.ImageTextSpacing;
                    Rectangle* rectanglePtr9 = &bounds;
                    rectanglePtr9.Width -= num5;
                    Rectangle* rectanglePtr10 = &bounds;
                    rectanglePtr10.X += num5;
                }
            }
            else
            {
                Color symbolColor = item.SymbolColor;
                if (symbolColor.IsEmpty)
                {
                    symbolColor = textColor;
                }
                TextDrawing.DrawStringLegacy(g, item.Symbol, Symbols.GetFontAwesome(item.SymbolSize), symbolColor, new Rectangle(bounds.X, bounds.Y + (bounds.Height / 2), 0, 0), eTextFormat.VerticalCenter);
                int num4 = item.ActualSymbolSize.Width + item.ImageTextSpacing;
                Rectangle* rectanglePtr7 = &bounds;
                rectanglePtr7.Width -= num4;
                Rectangle* rectanglePtr8 = &bounds;
                rectanglePtr8.X += num4;
            }
            if (!string.IsNullOrEmpty(item.Text))
            {
                if (!item.TextColor.IsEmpty)
                {
                    textColor = item.TextColor;
                }
                Font font = e.ItemPaintArgs.Font;
                if (item.TextMarkupBody == null)
                {
                    eTextFormat verticalCenter = eTextFormat.VerticalCenter;
                    if (item.TextAlignment == eButtonTextAlignment.Center)
                    {
                        verticalCenter |= eTextFormat.HorizontalCenter;
                        if (!item.IsLast)
                        {
                            Rectangle* rectanglePtr11 = &bounds;
                            rectanglePtr11.Width -= pointerSize;
                        }
                    }
                    else if (item.TextAlignment == eButtonTextAlignment.Right)
                    {
                        verticalCenter |= eTextFormat.Right;
                        if (!item.IsLast)
                        {
                            Rectangle* rectanglePtr12 = &bounds;
                            rectanglePtr12.Width -= pointerSize;
                        }
                    }
                    TextDrawing.DrawString(g, item.Text, font, textColor, bounds, verticalCenter);
                    return;
                }
                MarkupDrawContext d = new MarkupDrawContext(g, font, textColor, e.ItemPaintArgs.RightToLeft) {
                    HotKeyPrefixVisible = false,
                    ContextObject = item
                };
                Rectangle rectangle4 = new Rectangle(bounds.X, bounds.Y + ((bounds.Height - item.TextMarkupBody.Bounds.Height) / 2), item.TextMarkupBody.Bounds.Width, item.TextMarkupBody.Bounds.Height);
                item.TextMarkupBody.Bounds = rectangle4;
                item.TextMarkupBody.Render(d);
            }
            return;
        TR_0035:
            while (true)
            {
                if (num3 > 0)
                {
                    Rectangle r = item.Bounds;
                    r.Inflate(-num3, -num3);
                    using (GraphicsPath path2 = this.GetPath(item, pointerSize, r))
                    {
                        using (Pen pen = new Pen(pressed.BorderColors[num3]))
                        {
                            g.DrawPath(pen, path2);
                        }
                    }
                }
                else
                {
                    using (Pen pen2 = new Pen(pressed.BorderColors[0]))
                    {
                        g.DrawPath(pen2, path);
                    }
                    goto TR_0023;
                }
                break;
            }
            num3--;
            goto TR_0035;
        }
    }
}

