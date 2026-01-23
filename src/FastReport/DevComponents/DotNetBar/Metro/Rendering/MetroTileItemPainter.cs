namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Metro.ColorTables;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    internal class MetroTileItemPainter : MetroRenderer
    {
        private static readonly int InflatePixels = 1;
        private static readonly int InflatePixelsMouseDown = 2;
        private static readonly int DragEffectInflatePixels = -4;
        private static readonly int DragInsertOffsetPixels = 10;
        private static readonly Size CheckMarkSize = new Size(0x1b, 0x1b);

        public override void Render(MetroRendererInfo renderingInfo)
        {
            MetroTileItem control = (MetroTileItem) renderingInfo.Control;
            if (control.Frames.Count == 0)
            {
                using (HatchBrush brush = new HatchBrush(HatchStyle.ForwardDiagonal, Color.Red))
                {
                    renderingInfo.PaintEventArgs.Graphics.FillRectangle(brush, control.Bounds);
                }
            }
            else
            {
                Matrix transform = null;
                float num = 0.95f;
                Matrix matrix2 = null;
                if (renderingInfo.ItemPaintArgs.DragInProgress)
                {
                    transform = renderingInfo.PaintEventArgs.Graphics.Transform;
                    matrix2 = new Matrix(num, 0f, 0f, num, 0f, 0f);
                    matrix2.Translate(((control.WidthInternal * (1f / num)) - control.WidthInternal) / 2f, ((control.HeightInternal * (1f / num)) - control.HeightInternal) / 2f);
                    renderingInfo.PaintEventArgs.Graphics.Transform = matrix2;
                }
                if ((control.CurrentFrameOffset == 0) || (control.LastFrame == control.CurrentFrame))
                {
                    this.RenderFrame(renderingInfo, control.CurrentFrame);
                }
                else
                {
                    Graphics graphics = renderingInfo.PaintEventArgs.Graphics;
                    transform ??= graphics.Transform;
                    graphics.TranslateTransform(0f, (float) -((control.HeightInternal - control.CurrentFrameOffset) - (InflatePixels * 2)), MatrixOrder.Append);
                    this.RenderFrame(renderingInfo, control.LastFrame);
                    graphics.Transform = (matrix2 == null) ? transform : matrix2;
                    graphics.TranslateTransform(0f, (float) control.CurrentFrameOffset, MatrixOrder.Append);
                    this.RenderFrame(renderingInfo, control.CurrentFrame);
                }
                if (transform != null)
                {
                    renderingInfo.PaintEventArgs.Graphics.Transform = transform;
                    transform.Dispose();
                }
            }
        }

        private unsafe void RenderFrame(MetroRendererInfo renderingInfo, int frameIndex)
        {
            Rectangle rectangle6;
            MetroTileItem item = (MetroTileItem) renderingInfo.Control;
            MetroTileFrame frame = item.Frames[frameIndex];
            MetroTileColorTable metroTile = renderingInfo.ColorTable.MetroTile;
            Graphics g = renderingInfo.PaintEventArgs.Graphics;
            Rectangle bounds = item.Bounds;
            Region clip = null;
            if (!item.DragStartPoint.IsEmpty)
            {
                bounds.Location = renderingInfo.ItemPaintArgs.ContainerControl.PointToClient(Control.MousePosition);
                bounds.Location.Offset(-item.DragStartPoint.X, -item.DragStartPoint.Y);
                clip = g.Clip;
                g.SetClip(bounds, CombineMode.Replace);
            }
            Control containerControl = item.ContainerControl as Control;
            bounds.Inflate(-InflatePixels, -InflatePixels);
            if (item.IsLeftMouseButtonDown)
            {
                bounds.Inflate(-InflatePixelsMouseDown, -InflatePixelsMouseDown);
            }
            else if (item.IsMouseOver)
            {
                bounds.Inflate(InflatePixels, InflatePixels);
            }
            eDesignInsertPosition designInsertMarker = item.DesignInsertMarker;
            if (designInsertMarker == eDesignInsertPosition.After)
            {
                if (item.IsDesignMarkHorizontal)
                {
                    bounds.Offset(-DragInsertOffsetPixels, 0);
                }
                else
                {
                    bounds.Offset(0, -DragInsertOffsetPixels);
                }
                g.ResetClip();
            }
            else if (designInsertMarker == eDesignInsertPosition.Before)
            {
                if (item.IsDesignMarkHorizontal)
                {
                    bounds.Offset(DragInsertOffsetPixels, 0);
                }
                else
                {
                    bounds.Offset(0, DragInsertOffsetPixels);
                }
                g.ResetClip();
            }
            bool dispose = false;
            bool enabled = item.GetEnabled(renderingInfo.ItemPaintArgs.ContainerControl);
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(frame.EffectiveStyle, out dispose);
            if (bounds.Width > 0x800)
            {
                bounds.Width = 0x800;
            }
            if (bounds.Height > 0x640)
            {
                bounds.Height = 0x640;
            }
            if (enabled)
            {
                ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(elementStyle, g, bounds));
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(item.DisabledBackColor.IsEmpty ? renderingInfo.ColorTable.MetroPartColors.CanvasColorLighterShade : item.DisabledBackColor))
                {
                    g.FillRectangle(brush, bounds);
                }
            }
            Rectangle rectangle2 = bounds;
            Rectangle* rectanglePtr1 = &rectangle2;
            rectanglePtr1.X += elementStyle.PaddingLeft;
            Rectangle* rectanglePtr2 = &rectangle2;
            rectanglePtr2.Y += elementStyle.PaddingTop;
            Rectangle* rectanglePtr3 = &rectangle2;
            rectanglePtr3.Width -= elementStyle.PaddingHorizontal;
            Rectangle* rectanglePtr4 = &rectangle2;
            rectanglePtr4.Height -= elementStyle.PaddingVertical;
            if (item.IsLeftMouseButtonDown)
            {
                Rectangle* rectanglePtr5 = &rectangle2;
                rectanglePtr5.Width += InflatePixelsMouseDown * 2;
                Rectangle* rectanglePtr6 = &rectangle2;
                rectanglePtr6.Height += InflatePixelsMouseDown * 2;
            }
            else if (item.IsMouseOver)
            {
                rectangle2.Inflate(-InflatePixels, -InflatePixels);
            }
            if ((item.SubItems.Count > 0) && (frameIndex < item.SubItems.Count))
            {
                BaseItem item2 = item.SubItems[frameIndex];
                if (item2.Displayed)
                {
                    item2.TopInternal = (bounds.Y + elementStyle.PaddingTop) + ((((bounds.Height - elementStyle.PaddingTop) - frame.TitleTextBounds.Height) - item2.HeightInternal) / 2);
                    item2.LeftInternal = bounds.X + elementStyle.PaddingLeft;
                    item2.WidthInternal = item.TileSize.Width - elementStyle.PaddingHorizontal;
                    item2.Paint(renderingInfo.ItemPaintArgs);
                }
            }
            Image image = frame.Image;
            ContentAlignment imageTextAlignment = frame.ImageTextAlignment;
            Color currentForeColor = enabled ? elementStyle.TextColor : renderingInfo.ColorTable.MetroPartColors.CanvasColorLightShade;
            Color color = currentForeColor;
            if (!frame.SymbolColor.IsEmpty)
            {
                color = frame.SymbolColor;
            }
            if ((image != null) || !string.IsNullOrEmpty(frame.Symbol))
            {
                Font fontAwesome = null;
                Rectangle empty = Rectangle.Empty;
                if (string.IsNullOrEmpty(frame.Symbol))
                {
                    empty = new Rectangle(0, 0, image.Width, image.Height);
                }
                else
                {
                    fontAwesome = Symbols.GetFontAwesome(frame.SymbolSize);
                    Size size = TextDrawing.MeasureString(g, frame.Symbol, fontAwesome);
                    int num = (int) Math.Ceiling((double) ((fontAwesome.FontFamily.GetCellDescent(fontAwesome.Style) * fontAwesome.Size) / ((float) fontAwesome.FontFamily.GetEmHeight(fontAwesome.Style))));
                    Size* sizePtr1 = &size;
                    sizePtr1.Height -= num;
                    empty = new Rectangle(0, 0, size.Width, size.Height);
                }
                empty.Offset(bounds.Location);
                if (imageTextAlignment == ContentAlignment.TopLeft)
                {
                    Rectangle* rectanglePtr7 = &rectangle2;
                    rectanglePtr7.X += empty.Width + frame.ImageIndent.X;
                    Rectangle* rectanglePtr8 = &rectangle2;
                    rectanglePtr8.Width -= empty.Width + frame.ImageIndent.X;
                    empty.Offset(frame.ImageIndent.X, frame.ImageIndent.Y);
                }
                else if (imageTextAlignment == ContentAlignment.TopCenter)
                {
                    Rectangle* rectanglePtr9 = &empty;
                    rectanglePtr9.X += (item.TileSize.Width - empty.Width) / 2;
                    empty.Offset(frame.ImageIndent.X, frame.ImageIndent.Y);
                    Rectangle* rectanglePtr10 = &rectangle2;
                    rectanglePtr10.Y += empty.Height + frame.ImageIndent.Y;
                    Rectangle* rectanglePtr11 = &rectangle2;
                    rectanglePtr11.Height -= empty.Height;
                }
                else if (imageTextAlignment == ContentAlignment.TopRight)
                {
                    Rectangle* rectanglePtr12 = &empty;
                    rectanglePtr12.X += (item.TileSize.Width - empty.Width) - frame.ImageIndent.X;
                    empty.Offset(0, frame.ImageIndent.Y);
                    Rectangle* rectanglePtr13 = &rectangle2;
                    rectanglePtr13.Width -= empty.Width + frame.ImageIndent.X;
                }
                else if (imageTextAlignment == ContentAlignment.BottomCenter)
                {
                    empty.Offset((item.TileSize.Width - empty.Width) / 2, item.TileSize.Height - empty.Height);
                    empty.Offset(frame.ImageIndent.X, frame.ImageIndent.Y);
                    Rectangle* rectanglePtr14 = &rectangle2;
                    rectanglePtr14.Height -= empty.Height;
                }
                else if (imageTextAlignment == ContentAlignment.BottomLeft)
                {
                    empty.Offset(0, item.TileSize.Height - empty.Height);
                    empty.Offset(frame.ImageIndent.X, frame.ImageIndent.Y);
                    Rectangle* rectanglePtr15 = &rectangle2;
                    rectanglePtr15.X += empty.Width + frame.ImageIndent.X;
                    Rectangle* rectanglePtr16 = &rectangle2;
                    rectanglePtr16.Width -= empty.Width + frame.ImageIndent.X;
                }
                else if (imageTextAlignment == ContentAlignment.BottomRight)
                {
                    empty.Offset((item.TileSize.Width - empty.Width) - frame.ImageIndent.X, item.TileSize.Height - empty.Height);
                    empty.Offset(0, frame.ImageIndent.Y);
                    Rectangle* rectanglePtr17 = &rectangle2;
                    rectanglePtr17.Width -= empty.Width + frame.ImageIndent.X;
                }
                else if (imageTextAlignment == ContentAlignment.MiddleCenter)
                {
                    empty.Offset((item.TileSize.Width - empty.Width) / 2, (item.TileSize.Height - empty.Height) / 2);
                    empty.Offset(frame.ImageIndent.X, frame.ImageIndent.Y);
                    rectangle2.Height = Math.Max(0, rectangle2.Bottom - empty.Bottom);
                    rectangle2.Y = empty.Bottom + 1;
                }
                else if (imageTextAlignment == ContentAlignment.MiddleLeft)
                {
                    empty.Offset(0, (item.TileSize.Height - empty.Height) / 2);
                    empty.Offset(frame.ImageIndent.X, frame.ImageIndent.Y);
                    Rectangle* rectanglePtr18 = &rectangle2;
                    rectanglePtr18.X += empty.Width + frame.ImageIndent.X;
                    Rectangle* rectanglePtr19 = &rectangle2;
                    rectanglePtr19.Width -= empty.Width + frame.ImageIndent.X;
                }
                else if (imageTextAlignment != ContentAlignment.MiddleRight)
                {
                    empty.Offset(frame.ImageIndent.X, frame.ImageIndent.Y);
                }
                else
                {
                    empty.Offset((item.TileSize.Width - empty.Width) - frame.ImageIndent.X, (item.TileSize.Height - empty.Height) / 2);
                    empty.Offset(0, frame.ImageIndent.Y);
                    Rectangle* rectanglePtr20 = &rectangle2;
                    rectanglePtr20.Width -= empty.Width + frame.ImageIndent.X;
                }
                if (string.IsNullOrEmpty(frame.Symbol))
                {
                    g.DrawImage(image, empty);
                }
                else
                {
                    TextDrawing.DrawStringLegacy(g, frame.Symbol, fontAwesome, color, new Rectangle(empty.X, empty.Y, 0, 0), eTextFormat.Default);
                }
            }
            if ((rectangle2.Width > 0) && ((rectangle2.Height > 0) && (frame.Text != null)))
            {
                Font defaultFont = renderingInfo.DefaultFont;
                if (elementStyle.Font != null)
                {
                    defaultFont = elementStyle.Font;
                }
                bool rightToLeft = renderingInfo.RightToLeft;
                if (frame.TextMarkupBody != null)
                {
                    MarkupDrawContext d = new MarkupDrawContext(g, defaultFont, currentForeColor, rightToLeft) {
                        HotKeyPrefixVisible = false,
                        ContextObject = item
                    };
                    Rectangle rectangle4 = rectangle2;
                    frame.TextMarkupBody.Bounds = rectangle4;
                    frame.TextMarkupBody.Render(d);
                }
                else
                {
                    eTextFormat format = eTextFormat.NoClipping | eTextFormat.WordBreak;
                    if (elementStyle.TextLineAlignment == eStyleTextAlignment.Center)
                    {
                        format |= eTextFormat.VerticalCenter;
                    }
                    else if (elementStyle.TextLineAlignment == eStyleTextAlignment.Far)
                    {
                        format |= eTextFormat.Bottom;
                    }
                    if (elementStyle.TextAlignment == eStyleTextAlignment.Center)
                    {
                        format |= eTextFormat.HorizontalCenter;
                    }
                    else if (elementStyle.TextAlignment == eStyleTextAlignment.Far)
                    {
                        format |= eTextFormat.Right;
                    }
                    if (frame.Text.Contains("Explorer"))
                    {
                        Console.WriteLine("{0}    {1}", rectangle2, DateTime.Now);
                    }
                    TextDrawing.DrawString(g, frame.Text, defaultFont, currentForeColor, rectangle2, format);
                }
            }
            if (frame.TitleText != null)
            {
                Color textColor;
                if ((enabled ? frame.TitleTextColor : renderingInfo.ColorTable.MetroPartColors.CanvasColorLightShade).IsEmpty)
                {
                    textColor = elementStyle.TextColor;
                }
                Font font = item.GetTitleTextFont(frame, elementStyle, containerControl);
                Rectangle titleTextBounds = frame.TitleTextBounds;
                titleTextBounds.Offset(bounds.Location);
                if (item.IsLeftMouseButtonDown)
                {
                    titleTextBounds.Offset(1, 1);
                }
                else if (item.IsMouseOver)
                {
                    titleTextBounds.Offset(InflatePixels, InflatePixels);
                }
                TextDrawing.DrawString(g, frame.TitleText, font, textColor, titleTextBounds, eTextFormat.SingleLine);
            }
            if (!item.Checked)
            {
                goto TR_0010;
            }
            else
            {
                Size checkMarkSize = CheckMarkSize;
                rectangle6 = new Rectangle(bounds.Right - CheckMarkSize.Width, bounds.Y, CheckMarkSize.Width, checkMarkSize.Height);
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddLine(rectangle6.X, rectangle6.Y, rectangle6.Right - 1, rectangle6.Y);
                    path.AddLine(rectangle6.Right - 1, rectangle6.Y, rectangle6.Right - 1, rectangle6.Bottom - 1);
                    path.CloseFigure();
                    using (SolidBrush brush2 = new SolidBrush(metroTile.CheckBackground))
                    {
                        g.FillPath(brush2, path);
                    }
                }
            }
            using (new SolidBrush(metroTile.CheckForeground))
            {
                Rectangle rect = new Rectangle {
                    Size = new Size(11, 11)
                };
                rect.X = (rectangle6.Right - rect.Size.Width) - 3;
                rect.Y = rectangle6.Y + 2;
                using (Pen pen = new Pen(metroTile.CheckForeground, 2f))
                {
                    g.DrawEllipse(pen, rect);
                    g.DrawLine(pen, (int) (rect.X + 3), (int) (rect.Y + 5), (int) (rect.X + 6), (int) (rect.Y + 8));
                    g.DrawLine(pen, (int) (rect.X + 6), (int) (rect.Y + 8), (int) (rect.X + 9), (int) (rect.Y + 3));
                }
            }
        TR_0010:
            if (dispose)
            {
                elementStyle.Dispose();
            }
            if (clip != null)
            {
                g.Clip = clip;
                clip.Dispose();
            }
        }
    }
}

