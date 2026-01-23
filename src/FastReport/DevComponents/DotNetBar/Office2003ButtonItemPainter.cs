namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Ribbon;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.Windows.Forms;

    public class Office2003ButtonItemPainter : ButtonItemPainter
    {
        public override Rectangle GetCheckRectangle(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            Rectangle empty = Rectangle.Empty;
            Rectangle displayRectangle = this.GetDisplayRectangle(button);
            if (!this.IsOnMenu(button, pa))
            {
                if ((button.HotTrackingStyle != eHotTrackingStyle.Image) || (image == null))
                {
                    empty = displayRectangle;
                }
                else
                {
                    empty = this.GetImageRectangle(button, pa, image);
                    empty.Inflate(2, 2);
                }
            }
            else if (pa.RightToLeft)
            {
                empty = new Rectangle((displayRectangle.Right - button.ImageDrawRect.Width) + 1, displayRectangle.Y, button.ImageDrawRect.Width - 2, displayRectangle.Height);
                empty.Inflate(-1, -1);
            }
            else
            {
                empty = new Rectangle(displayRectangle.X, displayRectangle.Y, button.ImageDrawRect.Width - 2, displayRectangle.Height);
                empty.Inflate(-1, -1);
            }
            return empty;
        }

        public override Rectangle GetCustomizeMenuCheckRectangle(ButtonItem button, ItemPaintArgs pa)
        {
            Rectangle empty = Rectangle.Empty;
            if (this.IsOnMenu(button, pa) && (button.IsOnCustomizeMenu && (button.Visible && !button.SystemItem)))
            {
                Rectangle displayRectangle = this.GetDisplayRectangle(button);
                empty = new Rectangle(displayRectangle.Left, displayRectangle.Top, displayRectangle.Height, displayRectangle.Height);
                empty.Inflate(-1, -1);
            }
            return empty;
        }

        protected virtual Rectangle GetDisplayRectangle(ButtonItem button) => 
            button.DisplayRectangle;

        public override Rectangle GetImageRectangle(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            Rectangle empty = Rectangle.Empty;
            bool flag = this.IsOnMenu(button, pa);
            if ((image != null) || !string.IsNullOrEmpty(button.Symbol))
            {
                Size imageSize = button.ImageSize;
                Rectangle displayRectangle = this.GetDisplayRectangle(button);
                if (pa.RightToLeft && flag)
                {
                    empty = new Rectangle(displayRectangle.Right - ((button.ImageDrawRect.X + imageSize.Width) + 2), button.ImageDrawRect.Y + displayRectangle.Y, imageSize.Width, imageSize.Height);
                }
                else
                {
                    if (!flag && ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom)))
                    {
                        empty = new Rectangle(button.ImageDrawRect.X, button.ImageDrawRect.Y, displayRectangle.Width, button.ImageDrawRect.Height);
                    }
                    else
                    {
                        empty = new Rectangle(button.ImageDrawRect.X, button.ImageDrawRect.Y, button.ImageDrawRect.Width, button.ImageDrawRect.Height);
                    }
                    empty.Offset(displayRectangle.Left, displayRectangle.Top);
                    if (((button.EffectiveStyle == eDotNetBarStyle.Windows7) || ((button.EffectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(button.EffectiveStyle))) && ((button is ApplicationButton) || (button is MetroAppButton)))
                    {
                        empty.Offset(14, (empty.Height - imageSize.Height) / 2);
                    }
                    else
                    {
                        empty.Offset((empty.Width - imageSize.Width) / 2, (empty.Height - imageSize.Height) / 2);
                    }
                    empty.Width = imageSize.Width;
                    empty.Height = imageSize.Height;
                }
            }
            return empty;
        }

        public override unsafe Rectangle GetMouseOverRectangle(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            Rectangle displayRectangle = this.GetDisplayRectangle(button);
            if ((button.HotTrackingStyle == eHotTrackingStyle.None) || (button.HotTrackingStyle == eHotTrackingStyle.Color))
            {
                return Rectangle.Empty;
            }
            if ((button.HotTrackingStyle == eHotTrackingStyle.Image) && (image != null))
            {
                displayRectangle = this.GetImageRectangle(button, pa, image);
                displayRectangle.Inflate(2, 2);
                return displayRectangle;
            }
            if (this.IsOnMenu(button, pa))
            {
                Rectangle* rectanglePtr1 = &displayRectangle;
                rectanglePtr1.X++;
                Rectangle* rectanglePtr2 = &displayRectangle;
                rectanglePtr2.Width -= 2;
            }
            return displayRectangle;
        }

        public override eTextFormat GetStringFormat(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            eTextFormat buttonStringFormat = pa.ButtonStringFormat;
            if (!this.IsOnMenu(button, pa))
            {
                if (((pa.ContainerControl is RibbonStrip) && (((image == null) && string.IsNullOrEmpty(button.Symbol)) || ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom)))) || button._FixedSizeCenterText)
                {
                    buttonStringFormat |= eTextFormat.HorizontalCenter;
                }
                else if (!(pa.ContainerControl is ButtonX))
                {
                    if ((pa.IsOnMenuBar || (((((pa.ContainerControl is Bar) || ((pa.ContainerControl is ButtonX) || (button.Orientation == eOrientation.Vertical))) && (image == null)) && string.IsNullOrEmpty(button.Symbol)) || (button.ImagePosition == eImagePosition.Top))) || (button.ImagePosition == eImagePosition.Bottom))
                    {
                        buttonStringFormat |= eTextFormat.HorizontalCenter;
                    }
                }
                else
                {
                    ButtonX containerControl = pa.ContainerControl as ButtonX;
                    if (containerControl.TextAlignment == eButtonTextAlignment.Center)
                    {
                        buttonStringFormat |= eTextFormat.HorizontalCenter;
                    }
                    else if (containerControl.TextAlignment == eButtonTextAlignment.Left)
                    {
                        buttonStringFormat = buttonStringFormat;
                    }
                    else if ((containerControl.TextAlignment == eButtonTextAlignment.Right) && (((image == null) && string.IsNullOrEmpty(button.Symbol)) || ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom))))
                    {
                        buttonStringFormat |= eTextFormat.Right;
                    }
                    if (!containerControl.UseMnemonic)
                    {
                        buttonStringFormat |= eTextFormat.NoPrefix;
                    }
                }
                if ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom))
                {
                    if ((image != null) || !string.IsNullOrEmpty(button.Symbol))
                    {
                        buttonStringFormat |= eTextFormat.WordBreak;
                    }
                    buttonStringFormat &= ~(buttonStringFormat & eTextFormat.VerticalCenter);
                }
            }
            if (pa.RightToLeft)
            {
                buttonStringFormat |= eTextFormat.RightToLeft;
            }
            return buttonStringFormat;
        }

        protected virtual Color GetTextColor(ButtonItem button, ItemPaintArgs pa) => 
            ButtonItemPainterHelper.GetTextColor(button, pa);

        protected virtual unsafe Rectangle GetTextRectangle(ButtonItem button, ItemPaintArgs pa, eTextFormat stringFormat, CompositeImage image)
        {
            Graphics graphics = pa.Graphics;
            bool flag = this.IsOnMenu(button, pa);
            bool isOnMenuBar = pa.IsOnMenuBar;
            Rectangle displayRectangle = this.GetDisplayRectangle(button);
            Rectangle textDrawRect = button.TextDrawRect;
            Rectangle imageDrawRect = button.ImageDrawRect;
            bool rightToLeft = pa.RightToLeft;
            if ((flag || ((button.ButtonStyle != eButtonStyle.Default) || ((image == null) && string.IsNullOrEmpty(button.Symbol)))) || (!flag && ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom))))
            {
                if (!flag)
                {
                    if (((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom)) && (button.Orientation != eOrientation.Vertical))
                    {
                        textDrawRect = new Rectangle(1, textDrawRect.Y + 2, displayRectangle.Width - 2, textDrawRect.Height);
                        if (button.SplitButton || (pa.ContainerControl is RibbonBar))
                        {
                            Rectangle* rectanglePtr1 = &textDrawRect;
                            rectanglePtr1.Y += 2;
                        }
                    }
                }
                else if (!rightToLeft)
                {
                    textDrawRect = new Rectangle(textDrawRect.X, textDrawRect.Y, (displayRectangle.Width - imageDrawRect.Right) - 0x1a, textDrawRect.Height);
                }
                else if (button.IsOnCustomizeMenu)
                {
                    textDrawRect = new Rectangle(displayRectangle.Height, textDrawRect.Y, ((displayRectangle.Width - imageDrawRect.Width) - 11) - displayRectangle.Height, textDrawRect.Height);
                }
                else
                {
                    textDrawRect = new Rectangle(0x11, textDrawRect.Y, (displayRectangle.Width - imageDrawRect.Width) - 0x1c, textDrawRect.Height);
                }
                if ((image == null) && (string.IsNullOrEmpty(button.Symbol) && (((stringFormat & eTextFormat.HorizontalCenter) != eTextFormat.HorizontalCenter) && (!flag && (!isOnMenuBar && ((textDrawRect.X == 0) && !pa.RightToLeft))))))
                {
                    textDrawRect.X = 3;
                }
                textDrawRect.Offset(displayRectangle.Left, displayRectangle.Top);
                if ((button.Orientation == eOrientation.Vertical) && !flag)
                {
                    if (textDrawRect.Bottom > displayRectangle.Bottom)
                    {
                        textDrawRect.Height = displayRectangle.Bottom - textDrawRect.Y;
                    }
                }
                else if (textDrawRect.Right > displayRectangle.Right)
                {
                    textDrawRect.Width = displayRectangle.Right - textDrawRect.Left;
                }
            }
            return textDrawRect;
        }

        protected virtual Rectangle GetTotalSubItemsRect(ButtonItem button) => 
            button.GetTotalSubItemsRect();

        protected virtual bool IsOnMenu(ButtonItem button, ItemPaintArgs pa)
        {
            bool isOnMenu = pa.IsOnMenu;
            if (isOnMenu && (button.Parent is ItemContainer))
            {
                isOnMenu = false;
            }
            return isOnMenu;
        }

        protected virtual bool IsTextCentered(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            if (this.IsOnMenu(button, pa))
            {
                return false;
            }
            Control containerControl = pa.ContainerControl;
            return ((!(containerControl is RibbonStrip) || (((image != null) || !string.IsNullOrEmpty(button.Symbol)) && ((button.ImagePosition != eImagePosition.Top) && (button.ImagePosition != eImagePosition.Bottom)))) ? ((button.Name.StartsWith("sysgallery") || button._FixedSizeCenterText) || (!(containerControl is ButtonX) ? (pa.IsOnMenuBar || (((containerControl is Bar) && ((image == null) && string.IsNullOrEmpty(button.Symbol))) || ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom)))) : ((containerControl as ButtonX).TextAlignment == eButtonTextAlignment.Center))) : true);
        }

        public override void PaintButton(ButtonItem button, ItemPaintArgs pa)
        {
            bool flag;
            if (this.IsOnMenu(button, pa) && (button.Parent is ItemContainer))
            {
                flag = false;
            }
            bool isOnMenuBar = pa.IsOnMenuBar;
            bool isThemed = button.IsThemed;
            Graphics g = pa.Graphics;
            Region clip = g.Clip;
            Rectangle displayRectangle = this.GetDisplayRectangle(button);
            try
            {
                g.SetClip(displayRectangle, CombineMode.Intersect);
                if (!pa.IsOnMenu && (!isOnMenuBar && isThemed))
                {
                    if (pa.ContainerControl is ButtonX)
                    {
                        ThemedButtonXPainter.PaintButton(button, pa);
                    }
                    else
                    {
                        ThemedButtonItemPainter.PaintButton(button, pa);
                    }
                }
                else
                {
                    Color textColor = this.GetTextColor(button, pa);
                    CompositeImage image = button.GetImage(textColor);
                    Rectangle imagebounds = this.GetImageRectangle(button, pa, image);
                    this.PaintButtonBackground(button, pa, image);
                    Rectangle customizeMenuCheckRectangle = this.GetCustomizeMenuCheckRectangle(button, pa);
                    Rectangle r = this.GetCheckRectangle(button, pa, image);
                    Rectangle rectangle5 = this.GetMouseOverRectangle(button, pa, image);
                    bool isMouseOver = button.IsMouseOver;
                    if (button.Expanded && !flag)
                    {
                        isMouseOver = false;
                    }
                    if ((flag && (button.Expanded && ((pa.ContainerControl != null) && (pa.ContainerControl.Parent != null)))) && !pa.ContainerControl.Parent.Bounds.Contains(Control.MousePosition))
                    {
                        isMouseOver = true;
                    }
                    if ((button.HotTrackingStyle != eHotTrackingStyle.None) && (isMouseOver || (button.IsMouseDown && !button.DesignMode)))
                    {
                        this.PaintButtonMouseOver(button, pa, image, rectangle5);
                    }
                    if (flag && (button.IsOnCustomizeMenu && (button.Visible && !button.SystemItem)))
                    {
                        this.PaintCustomizeCheck(button, pa, customizeMenuCheckRectangle);
                    }
                    if (button.Checked && (!button.IsOnCustomizeMenu && (button.GetEnabled(pa.ContainerControl) || flag)))
                    {
                        this.PaintButtonCheck(button, pa, image, r);
                    }
                    if (((image != null) || !string.IsNullOrEmpty(button.Symbol)) && (button.ButtonStyle != eButtonStyle.TextOnlyAlways))
                    {
                        this.PaintButtonImage(button, pa, image, imagebounds);
                    }
                    if (!(button is ApplicationButton) || ((button.EffectiveStyle == eDotNetBarStyle.Office2010) || StyleManager.IsMetro(button.EffectiveStyle)))
                    {
                        this.PaintButtonText(button, pa, textColor, image);
                    }
                    this.PaintExpandButton(button, pa);
                    if (button.Focused && button.DesignMode)
                    {
                        Rectangle rectangle6 = displayRectangle;
                        rectangle6.Inflate(-1, -1);
                        DesignTime.DrawDesignTimeSelection(g, rectangle6, pa.Colors.ItemDesignTimeBorder);
                    }
                    if (image != null)
                    {
                        image.Dispose();
                    }
                }
            }
            finally
            {
                if (clip == null)
                {
                    g.ResetClip();
                }
                else
                {
                    g.Clip = clip;
                    clip.Dispose();
                }
            }
        }

        public override unsafe void PaintButtonBackground(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            Graphics graphics = pa.Graphics;
            bool flag = this.IsOnMenu(button, pa);
            Rectangle displayRectangle = this.GetDisplayRectangle(button);
            if (flag)
            {
                Rectangle sideRect = new Rectangle(displayRectangle.Left, displayRectangle.Top, button.ImageDrawRect.Right, displayRectangle.Height);
                if (pa.RightToLeft)
                {
                    sideRect = new Rectangle(displayRectangle.Right - button.ImageDrawRect.Right, displayRectangle.Top, button.ImageDrawRect.Right, displayRectangle.Height);
                }
                this.PaintMenuItemSide(button, pa, sideRect);
            }
            else if (pa.Colors.ItemBackground.IsEmpty)
            {
                if (!IsItemEnabled(button, pa) && !pa.Colors.ItemDisabledBackground.IsEmpty)
                {
                    using (SolidBrush brush3 = new SolidBrush(pa.Colors.ItemDisabledBackground))
                    {
                        graphics.FillRectangle(brush3, displayRectangle);
                    }
                }
            }
            else if (pa.Colors.ItemBackground2.IsEmpty)
            {
                using (SolidBrush brush = new SolidBrush(pa.Colors.ItemBackground))
                {
                    graphics.FillRectangle(brush, displayRectangle);
                }
            }
            else
            {
                using (LinearGradientBrush brush2 = BarFunctions.CreateLinearGradientBrush(displayRectangle, pa.Colors.ItemBackground, pa.Colors.ItemBackground2, (float) pa.Colors.ItemBackgroundGradientAngle))
                {
                    graphics.FillRectangle(brush2, displayRectangle);
                }
            }
            Rectangle rectangle3 = displayRectangle;
            if ((IsItemEnabled(button, pa) || button.DesignMode) && (button.Expanded && !flag))
            {
                if (!pa.Colors.ItemExpandedBackground2.IsEmpty)
                {
                    LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(new Rectangle(rectangle3.Left, rectangle3.Top, rectangle3.Width - 2, rectangle3.Height), pa.Colors.ItemExpandedBackground, pa.Colors.ItemExpandedBackground2, (float) pa.Colors.ItemExpandedBackgroundGradientAngle);
                    Rectangle rect = new Rectangle(rectangle3.Left, rectangle3.Top, rectangle3.Width, rectangle3.Height);
                    if (!pa.Colors.ItemExpandedShadow.IsEmpty)
                    {
                        Rectangle* rectanglePtr2 = &rect;
                        rectanglePtr2.Width -= 2;
                    }
                    graphics.FillRectangle(brush, rect);
                    brush.Dispose();
                }
                else
                {
                    Rectangle rect = displayRectangle;
                    if (!pa.Colors.ItemExpandedShadow.IsEmpty)
                    {
                        Rectangle* rectanglePtr1 = &rect;
                        rectanglePtr1.Width -= 2;
                    }
                    using (SolidBrush brush4 = new SolidBrush(pa.Colors.ItemExpandedBackground))
                    {
                        graphics.FillRectangle(brush4, rect);
                    }
                }
                Point[] points = ((button.Orientation != eOrientation.Horizontal) || (button.PopupSide != ePopupSide.Default)) ? new Point[5] : new Point[4];
                points[0].X = rectangle3.Left;
                points[0].Y = (rectangle3.Top + rectangle3.Height) - 1;
                points[1].X = rectangle3.Left;
                points[1].Y = rectangle3.Top;
                points[2].X = (button.Orientation != eOrientation.Horizontal) ? ((rectangle3.Left + rectangle3.Width) - 1) : (pa.Colors.ItemExpandedShadow.IsEmpty ? (rectangle3.Right - 1) : ((rectangle3.Left + rectangle3.Width) - 3));
                points[2].Y = rectangle3.Top;
                points[3].X = (button.Orientation != eOrientation.Horizontal) ? ((rectangle3.Left + rectangle3.Width) - 1) : (pa.Colors.ItemExpandedShadow.IsEmpty ? (rectangle3.Right - 1) : ((rectangle3.Left + rectangle3.Width) - 3));
                points[3].Y = (rectangle3.Top + rectangle3.Height) - 1;
                if ((button.Orientation == eOrientation.Vertical) || (button.PopupSide != ePopupSide.Default))
                {
                    points[4].X = rectangle3.Left;
                    points[4].Y = (rectangle3.Top + rectangle3.Height) - 1;
                }
                if (!pa.Colors.ItemExpandedBorder.IsEmpty)
                {
                    using (Pen pen = new Pen(pa.Colors.ItemExpandedBorder, 1f))
                    {
                        graphics.DrawLines(pen, points);
                    }
                }
                if (!pa.Colors.ItemExpandedShadow.IsEmpty && (button.Orientation == eOrientation.Horizontal))
                {
                    using (SolidBrush brush6 = new SolidBrush(pa.Colors.ItemExpandedShadow))
                    {
                        graphics.FillRectangle(brush6, (rectangle3.Left + rectangle3.Width) - 2, rectangle3.Top + 2, 2, rectangle3.Height - 2);
                    }
                }
            }
        }

        public override unsafe void PaintButtonCheck(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r)
        {
            if (!r.IsEmpty)
            {
                bool flag = this.IsOnMenu(button, pa);
                Graphics graphics = pa.Graphics;
                this.PaintButtonCheckBackground(button, pa, r);
                if ((((image == null) && string.IsNullOrEmpty(button.Symbol)) || (button.ButtonStyle == eButtonStyle.TextOnlyAlways)) && flag)
                {
                    using (Pen pen = new Pen(IsItemEnabled(button, pa) ? pa.Colors.ItemCheckedText : pa.Colors.ItemDisabledText))
                    {
                        Point[] points = new Point[3];
                        points[0].X = (r.Left + ((r.Width - 5) / 2)) - 1;
                        points[0].Y = (r.Top + ((r.Height - 6) / 2)) + 3;
                        points[1].X = points[0].X + 2;
                        points[1].Y = points[0].Y + 2;
                        points[2].X = points[1].X + 4;
                        points[2].Y = points[1].Y - 4;
                        graphics.DrawLines(pen, points);
                        Point* pointPtr1 = points;
                        pointPtr1.X++;
                        Point* pointPtr2 = &(points[1]);
                        pointPtr2.X++;
                        Point* pointPtr3 = &(points[2]);
                        pointPtr3.X++;
                        graphics.DrawLines(pen, points);
                    }
                }
            }
        }

        protected virtual void PaintButtonCheckBackground(ButtonItem button, ItemPaintArgs pa, Rectangle r)
        {
            Graphics g = pa.Graphics;
            bool flag = this.IsOnMenu(button, pa);
            if (!button.IsMouseOver || flag)
            {
                DisplayHelp.FillRectangle(g, r, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, pa.Colors.ItemCheckedBackgroundGradientAngle);
                DisplayHelp.DrawRectangle(g, pa.Colors.ItemCheckedBorder, r);
            }
        }

        public override void PaintButtonImage(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle imagebounds)
        {
            bool flag = this.IsOnMenu(button, pa);
            if ((imagebounds.Width > 0) && (imagebounds.Height > 0))
            {
                if (!string.IsNullOrEmpty(button.Symbol))
                {
                    Font font = (button.SymbolSize > 0f) ? Symbols.GetFontAwesome(button.SymbolSize) : Symbols.FontAwesome;
                    if (flag)
                    {
                        TextDrawing.DrawStringLegacy(pa.Graphics, button.Symbol, font, button.SymbolColor.IsEmpty ? this.GetTextColor(button, pa) : button.SymbolColor, new Rectangle(imagebounds.X + (imagebounds.Width / 2), imagebounds.Y, 0, 0), eTextFormat.HorizontalCenter);
                    }
                    else
                    {
                        TextDrawing.DrawStringLegacy(pa.Graphics, button.Symbol, font, button.SymbolColor.IsEmpty ? this.GetTextColor(button, pa) : button.SymbolColor, new Rectangle(imagebounds.X - 1, imagebounds.Y - ((button.ImagePosition == eImagePosition.Bottom) ? 0 : 2), 0, 0), eTextFormat.Default);
                    }
                }
                else
                {
                    if (button.EnableImageAnimation && button.CanAnimateImage)
                    {
                        if (!button.CurrentlyAnimatingImage)
                        {
                            button.StartImageAnimation(image.Image);
                        }
                        ImageAnimator.UpdateFrames();
                    }
                    if (flag)
                    {
                        image.DrawImage(pa.Graphics, imagebounds);
                    }
                    else if (button.IsMouseOver || (button.HotTrackingStyle != eHotTrackingStyle.Color))
                    {
                        image.DrawImage(pa.Graphics, imagebounds);
                    }
                    else
                    {
                        float[] singleArray1;
                        float[] singleArray2;
                        float[] singleArray3;
                        float[][] newColorMatrix = new float[][] { singleArray1, singleArray2, singleArray3 };
                        singleArray1 = new float[] { 0.2125f, 0.2125f, 0.2125f, 0f, 0f };
                        singleArray2 = new float[] { 0.5f, 0.5f, 0.5f, 0f, 0f };
                        singleArray3 = new float[] { 0.0361f, 0.0361f, 0.0361f, 0f, 0f };
                        float[] numArray2 = new float[5];
                        numArray2[3] = 1f;
                        newColorMatrix[3] = numArray2;
                        newColorMatrix[4] = new float[] { 0.2f, 0.2f, 0.2f, 0f, 1f };
                        ImageAttributes imageAttrs = new ImageAttributes();
                        imageAttrs.SetColorMatrix(new ColorMatrix(newColorMatrix));
                        image.DrawImage(pa.Graphics, imagebounds, 0, 0, image.RealWidth, image.RealHeight, GraphicsUnit.Pixel, imageAttrs);
                    }
                }
            }
        }

        public override void PaintButtonMouseOver(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r)
        {
            bool flag2 = this.IsOnMenu(button, pa);
            Graphics g = pa.Graphics;
            Brush brush = null;
            Pen pen = null;
            if (button.IsMouseDown && !flag2)
            {
                brush = !pa.Colors.ItemPressedBackground2.IsEmpty ? ((Brush) BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemPressedBackground, pa.Colors.ItemPressedBackground2, (float) pa.Colors.ItemPressedBackgroundGradientAngle)) : ((Brush) new SolidBrush(pa.Colors.ItemPressedBackground));
                pen = new Pen(pa.Colors.ItemPressedBorder, 1f);
            }
            else if (IsItemEnabled(button, pa))
            {
                brush = pa.Colors.ItemHotBackground2.IsEmpty ? ((Brush) new SolidBrush(pa.Colors.ItemHotBackground)) : ((Brush) BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle));
                pen = new Pen(pa.Colors.ItemHotBorder, 1f);
            }
            else if (flag2)
            {
                pen = new Pen(pa.Colors.ItemHotBorder, 1f);
            }
            if (brush != null)
            {
                g.FillRectangle(brush, r);
            }
            if (pen != null)
            {
                DisplayHelp.DrawRectangle(g, pen, r);
            }
            if (brush != null)
            {
                brush.Dispose();
            }
            if (pen != null)
            {
                pen.Dispose();
            }
        }

        public override unsafe void PaintButtonText(ButtonItem button, ItemPaintArgs pa, Color textColor, CompositeImage image)
        {
            if (button.RenderText)
            {
                Graphics g = pa.Graphics;
                eTextFormat stringFormat = this.GetStringFormat(button, pa, image);
                bool flag = this.IsOnMenu(button, pa);
                bool isOnMenuBar = pa.IsOnMenuBar;
                Rectangle displayRectangle = this.GetDisplayRectangle(button);
                Rectangle bounds = this.GetTextRectangle(button, pa, stringFormat, image);
                Font font = button.GetFont(pa, false);
                bool rightToLeft = pa.RightToLeft;
                if ((flag || ((button.ButtonStyle != eButtonStyle.Default) || ((image == null) && string.IsNullOrEmpty(button.Symbol)))) || (!flag && ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom))))
                {
                    if ((button.Orientation == eOrientation.Vertical) && !flag)
                    {
                        g.RotateTransform(90f);
                        if (button.TextMarkupBody == null)
                        {
                            TextDrawing.DrawStringLegacy(g, GetDrawText(button.Text), font, textColor, new Rectangle(bounds.Top, -bounds.Right, bounds.Height, bounds.Width), stringFormat);
                        }
                        else
                        {
                            MarkupDrawContext d = new MarkupDrawContext(g, font, textColor, rightToLeft) {
                                HotKeyPrefixVisible = (stringFormat & eTextFormat.HidePrefix) != eTextFormat.HidePrefix
                            };
                            button.TextMarkupBody.Bounds = new Rectangle(bounds.Top, -bounds.Right, button.TextMarkupBody.Bounds.Width, button.TextMarkupBody.Bounds.Height);
                            button.TextMarkupBody.Render(d);
                        }
                        g.ResetTransform();
                    }
                    else
                    {
                        if (button.TextMarkupBody == null)
                        {
                            if ((!pa.GlassEnabled || (!(button.Parent is CaptionItemContainer) && (!(button.Parent is RibbonTabItemContainer) || ((button.EffectiveStyle != eDotNetBarStyle.Office2010) && !StyleManager.IsMetro(button.EffectiveStyle))))) || (pa.ContainerControl is QatToolbar))
                            {
                                TextDrawing.DrawString(g, GetDrawText(button.Text), font, textColor, bounds, stringFormat);
                            }
                            else if (!pa.CachedPaint)
                            {
                                Office2007RibbonControlPainter.PaintTextOnGlass(g, button.Text, font, bounds, TextDrawing.GetTextFormat(stringFormat), textColor, true, !button.IsMouseOver && !ColorFunctions.IsEqual(textColor, Color.White), 7);
                            }
                        }
                        else
                        {
                            MarkupDrawContext d = new MarkupDrawContext(g, font, textColor, rightToLeft) {
                                HotKeyPrefixVisible = (stringFormat & eTextFormat.HidePrefix) != eTextFormat.HidePrefix,
                                ContextObject = button
                            };
                            Rectangle rectangle3 = new Rectangle((!rightToLeft || !flag) ? bounds.X : ((bounds.X + bounds.Width) - button.TextMarkupBody.Bounds.Width), (bounds.Y + ((bounds.Height - button.TextMarkupBody.Bounds.Height) / 2)) + 1, button.TextMarkupBody.Bounds.Width, button.TextMarkupBody.Bounds.Height);
                            if ((pa.ContainerControl is RibbonBar) && ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom)))
                            {
                                rectangle3 = new Rectangle(bounds.X + ((bounds.Width - button.TextMarkupBody.Bounds.Width) / 2), bounds.Y, button.TextMarkupBody.Bounds.Width, button.TextMarkupBody.Bounds.Height);
                            }
                            else if (this.IsTextCentered(button, pa, image))
                            {
                                rectangle3.Offset((bounds.Width - rectangle3.Width) / 2, 0);
                            }
                            if (button._FixedSizeCenterText)
                            {
                                Rectangle* rectanglePtr1 = &rectangle3;
                                rectanglePtr1.Y--;
                            }
                            button.TextMarkupBody.Bounds = rectangle3;
                            button.TextMarkupBody.Render(d);
                        }
                        if (!button.DesignMode && (button.Focused && (!flag && (!isOnMenuBar && (!(pa.ContainerControl is ButtonX) || ((ButtonX) pa.ContainerControl).FocusCuesEnabled)))))
                        {
                            Rectangle rectangle = displayRectangle;
                            rectangle.Inflate(-2, -2);
                            ControlPaint.DrawFocusRectangle(g, rectangle);
                        }
                    }
                }
                if ((button.DrawShortcutText != "") && (flag && !button.IsOnCustomizeDialog))
                {
                    TextDrawing.DrawString(g, button.DrawShortcutText, font, textColor, bounds, (stringFormat | eTextFormat.HidePrefix) | eTextFormat.Right);
                }
            }
        }

        public override unsafe void PaintCustomizeCheck(ButtonItem button, ItemPaintArgs pa, Rectangle r)
        {
            Color itemCheckedBackground = pa.Colors.ItemCheckedBackground;
            Graphics g = pa.Graphics;
            if (button.IsMouseOver && !pa.Colors.ItemHotBackground2.IsEmpty)
            {
                using (LinearGradientBrush brush = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemHotBackground, pa.Colors.ItemHotBackground2, (float) pa.Colors.ItemHotBackgroundGradientAngle))
                {
                    g.FillRectangle(brush, r);
                }
            }
            else
            {
                if (button.IsMouseOver)
                {
                    itemCheckedBackground = pa.Colors.ItemHotBackground;
                }
                if (!pa.Colors.ItemCheckedBackground2.IsEmpty && !button.IsMouseOver)
                {
                    using (LinearGradientBrush brush2 = BarFunctions.CreateLinearGradientBrush(r, pa.Colors.ItemCheckedBackground, pa.Colors.ItemCheckedBackground2, (float) pa.Colors.ItemCheckedBackgroundGradientAngle))
                    {
                        g.FillRectangle(brush2, r);
                    }
                }
                else
                {
                    using (SolidBrush brush3 = new SolidBrush(itemCheckedBackground))
                    {
                        g.FillRectangle(brush3, r);
                    }
                }
            }
            Pen pen = new Pen(pa.Colors.ItemCheckedBorder, 1f);
            DisplayHelp.DrawRectangle(g, pen, r);
            pen.Dispose();
            pen = new Pen(pa.Colors.ItemCheckedText);
            Point[] points = new Point[3];
            points[0].X = (r.Left + ((r.Width - 5) / 2)) - 1;
            points[0].Y = (r.Top + ((r.Height - 6) / 2)) + 3;
            points[1].X = points[0].X + 2;
            points[1].Y = points[0].Y + 2;
            points[2].X = points[1].X + 4;
            points[2].Y = points[1].Y - 4;
            g.DrawLines(pen, points);
            Point* pointPtr1 = points;
            pointPtr1.X++;
            Point* pointPtr2 = &(points[1]);
            pointPtr2.X++;
            Point* pointPtr3 = &(points[2]);
            pointPtr3.X++;
            g.DrawLines(pen, points);
            pen.Dispose();
        }

        public override void PaintExpandButton(ButtonItem button, ItemPaintArgs pa)
        {
            Graphics g = pa.Graphics;
            bool flag = this.IsOnMenu(button, pa);
            Rectangle displayRectangle = this.GetDisplayRectangle(button);
            bool isMouseOver = button.IsMouseOver;
            using (SolidBrush brush = new SolidBrush(this.GetTextColor(button, pa)))
            {
                if (((button.SubItems.Count > 0) || (button.PopupType == ePopupType.Container)) && button.ShowSubItems)
                {
                    if (flag)
                    {
                        Point[] points = new Point[3];
                        if (pa.RightToLeft)
                        {
                            points[0].X = displayRectangle.Left + 8;
                            points[0].Y = displayRectangle.Top + ((displayRectangle.Height - 8) / 2);
                            points[1].X = points[0].X;
                            points[1].Y = points[0].Y + 8;
                            points[2].X = points[0].X - 4;
                            points[2].Y = points[0].Y + 4;
                        }
                        else
                        {
                            points[0].X = (displayRectangle.Left + displayRectangle.Width) - 12;
                            points[0].Y = displayRectangle.Top + ((displayRectangle.Height - 8) / 2);
                            points[1].X = points[0].X;
                            points[1].Y = points[0].Y + 8;
                            points[2].X = points[0].X + 4;
                            points[2].Y = points[0].Y + 4;
                        }
                        g.FillPolygon(brush, points);
                    }
                    else if (!button.SubItemsRect.IsEmpty)
                    {
                        if ((IsItemEnabled(button, pa) && (isMouseOver || button.Checked)) && (!button.Expanded && ((button.HotTrackingStyle != eHotTrackingStyle.None) && ((button.HotTrackingStyle != eHotTrackingStyle.Image) && !button.AutoExpandOnClick))))
                        {
                            Rectangle totalSubItemsRect = this.GetTotalSubItemsRect(button);
                            totalSubItemsRect.Offset(displayRectangle.Location);
                            using (Pen pen = new Pen(isMouseOver ? pa.Colors.ItemHotBorder : pa.Colors.ItemCheckedBorder))
                            {
                                DisplayHelp.DrawRectangle(g, pen, totalSubItemsRect);
                            }
                        }
                        PaintButtonExpandIndicator(button, pa);
                    }
                }
            }
        }

        protected virtual void PaintMenuItemSide(ButtonItem button, ItemPaintArgs pa, Rectangle sideRect)
        {
            Graphics g = pa.Graphics;
            Region region = g.Clip.Clone();
            g.SetClip(sideRect);
            sideRect.Inflate(0, 1);
            if ((button.MenuVisibility == eMenuVisibility.VisibleIfRecentlyUsed) && !button.RecentlyUsed)
            {
                DisplayHelp.FillRectangle(g, sideRect, pa.Colors.MenuUnusedSide, pa.Colors.MenuUnusedSide2, pa.Colors.MenuUnusedSideGradientAngle);
            }
            else
            {
                DisplayHelp.FillRectangle(g, sideRect, pa.Colors.MenuSide, pa.Colors.MenuSide2, pa.Colors.MenuSideGradientAngle);
            }
            if (region != null)
            {
                g.Clip = region;
            }
            else
            {
                g.ResetClip();
            }
        }
    }
}

