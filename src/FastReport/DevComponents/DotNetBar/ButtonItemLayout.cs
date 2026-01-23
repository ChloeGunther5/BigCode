namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class ButtonItemLayout
    {
        public static unsafe void Arrange(ButtonItem button)
        {
            bool flag;
            int num = 8;
            if (button.IsOnMenu && (button.Parent is ItemContainer))
            {
                flag = false;
            }
            bool hasImage = false;
            Size empty = Size.Empty;
            if (!string.IsNullOrEmpty(button.Symbol))
            {
                hasImage = true;
                empty = button.ImageSize;
            }
            else
            {
                using (CompositeImage image = button.GetImage())
                {
                    if (image != null)
                    {
                        hasImage = true;
                    }
                }
                empty = GetLayoutImageSize(button, hasImage, flag, false);
            }
            bool isRightToLeft = button.IsRightToLeft;
            Rectangle displayRectangle = button.DisplayRectangle;
            if (flag)
            {
                Size* sizePtr1 = &empty;
                sizePtr1.Height += 2;
                Size* sizePtr2 = &empty;
                sizePtr2.Width += 7;
                button.ImageDrawRect = (!button.IsOnCustomizeMenu || isRightToLeft) ? new Rectangle(0, Math.Max(0, (displayRectangle.Height - empty.Height) / 2), empty.Width, empty.Height) : new Rectangle(displayRectangle.Height + 2, Math.Max(0, (displayRectangle.Height - empty.Height) / 2), empty.Width, empty.Height);
                button.TextDrawRect = new Rectangle(button.ImageDrawRect.Right + 8, Math.Max(0, (displayRectangle.Height - button.TextDrawRect.Height) / 2), button.TextDrawRect.Width, button.TextDrawRect.Height);
            }
            else
            {
                int width = 0;
                if (!button.SubItemsRect.IsEmpty)
                {
                    Rectangle subItemsRect = button.SubItemsRect;
                    if ((button.ContainerControl is RibbonBar) && ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom)))
                    {
                        subItemsRect = new Rectangle(0, displayRectangle.Height - subItemsRect.Height, displayRectangle.Width, subItemsRect.Height);
                        Rectangle* rectanglePtr1 = &displayRectangle;
                        rectanglePtr1.Height -= subItemsRect.Height;
                    }
                    else if (button.Orientation != eOrientation.Horizontal)
                    {
                        subItemsRect = new Rectangle(0, 0, displayRectangle.Width, subItemsRect.Height);
                        Rectangle* rectanglePtr3 = &displayRectangle;
                        rectanglePtr3.Height -= subItemsRect.Height;
                    }
                    else if (isRightToLeft)
                    {
                        subItemsRect = new Rectangle(0, 0, subItemsRect.Width, displayRectangle.Height);
                        width = subItemsRect.Width;
                    }
                    else
                    {
                        subItemsRect = new Rectangle(displayRectangle.Width - subItemsRect.Width, 0, subItemsRect.Width, displayRectangle.Height);
                        Rectangle* rectanglePtr2 = &displayRectangle;
                        rectanglePtr2.Width -= subItemsRect.Width;
                    }
                    button.SubItemsRect = subItemsRect;
                }
                if (!hasImage || (button.ButtonStyle == eButtonStyle.TextOnlyAlways))
                {
                    int height = displayRectangle.Height - 2;
                    button.TextDrawRect = new Rectangle(2, Math.Max(0, (displayRectangle.Height - height) / 2), displayRectangle.Width - 4, height);
                }
                else if (((button.ButtonStyle == eButtonStyle.Default) && ((button.ImagePosition != eImagePosition.Top) && (button.ImagePosition != eImagePosition.Bottom))) || (displayRectangle.Width < (empty.Width + num)))
                {
                    button.ImageDrawRect = new Rectangle(Math.Max(0, (displayRectangle.Width - button.ImageDrawRect.Width) / 2), Math.Max(0, (displayRectangle.Height - button.ImageDrawRect.Height) / 2), button.ImageDrawRect.Width, button.ImageDrawRect.Height);
                    if (displayRectangle.Width < (empty.Width + num))
                    {
                        button.TextDrawRect = Rectangle.Empty;
                    }
                }
                else if (((button.ImagePosition == eImagePosition.Left) && !isRightToLeft) || ((button.ImagePosition == eImagePosition.Right) && isRightToLeft))
                {
                    button.ImageDrawRect = new Rectangle(0, Math.Max(0, (displayRectangle.Height - button.ImageDrawRect.Height) / 2), button.ImageDrawRect.Width, button.ImageDrawRect.Height);
                    button.TextDrawRect = new Rectangle(button.ImageDrawRect.Right - 2, Math.Max(0, (displayRectangle.Height - button.TextDrawRect.Height) / 2), Math.Min(button.TextDrawRect.Width, displayRectangle.Width - (button.ImageDrawRect.Right - 2)), button.TextDrawRect.Height);
                }
                else if (((button.ImagePosition == eImagePosition.Right) && !isRightToLeft) || ((button.ImagePosition == eImagePosition.Left) && isRightToLeft))
                {
                    button.ImageDrawRect = new Rectangle(displayRectangle.Width - button.ImageDrawRect.Width, Math.Max(0, (displayRectangle.Height - button.TextDrawRect.Height) / 2), button.ImageDrawRect.Width, button.ImageDrawRect.Height);
                    button.TextDrawRect = new Rectangle(Math.Max(width, (button.ImageDrawRect.X - button.TextDrawRect.Width) + 2), Math.Max(0, (displayRectangle.Height - button.TextDrawRect.Height) / 2), Math.Min(button.TextDrawRect.Width, button.ImageDrawRect.X), button.TextDrawRect.Height);
                }
                else if (button.ImagePosition != eImagePosition.Top)
                {
                    if (button.ImagePosition == eImagePosition.Bottom)
                    {
                        int num5 = Math.Max(0, (displayRectangle.Height - ((button.TextDrawRect.Height + button.ImageDrawRect.Height) - 2)) / 2);
                        button.ImageDrawRect = new Rectangle(0, (displayRectangle.Height - num5) - button.ImageDrawRect.Height, displayRectangle.Width, button.ImageDrawRect.Height);
                        button.TextDrawRect = new Rectangle(Math.Max(0, (displayRectangle.Width - button.ImageDrawRect.Width) / 2), Math.Max(0, (button.ImageDrawRect.Y + 2) - button.TextDrawRect.Height), button.TextDrawRect.Width, Math.Min(button.TextDrawRect.Height, button.ImageDrawRect.Y));
                    }
                }
                else
                {
                    int y = Math.Max(2, (displayRectangle.Height - ((button.TextDrawRect.Height + button.ImageDrawRect.Height) - 2)) / 2);
                    if ((button.Name != "sysOverflowButton") && ((button.Parent is ItemContainer) && ((((ItemContainer) button.Parent).LayoutOrientation == eOrientation.Horizontal) && (((ItemContainer) button.Parent).VerticalItemAlignment == eVerticalItemsAlignment.Top))))
                    {
                        y = 2;
                    }
                    button.ImageDrawRect = new Rectangle(0, y, displayRectangle.Width, button.ImageDrawRect.Height);
                    button.TextDrawRect = new Rectangle(Math.Max(0, (displayRectangle.Width - button.TextDrawRect.Width) / 2), button.ImageDrawRect.Bottom, button.TextDrawRect.Width, button.TextDrawRect.Height);
                }
            }
        }

        private static Size GetLayoutImageSize(ButtonItem button, bool hasImage, bool isOnMenu, bool startButtonType)
        {
            Size empty = Size.Empty;
            if ((button.Parent == null) || (!button.ImageFixedSize.IsEmpty || !button.UseParentSubItemsImageSize))
            {
                empty = button.ImageFixedSize.IsEmpty ? button.ImageSize : button.ImageFixedSize;
            }
            else
            {
                ImageItem parent = button.Parent as ImageItem;
                if ((parent == null) || parent.SubItemsImageSize.IsEmpty)
                {
                    empty = button.ImageSize;
                }
                else if (!hasImage || isOnMenu)
                {
                    empty = new Size(parent.SubItemsImageSize.Width, parent.SubItemsImageSize.Height);
                }
                else if (button.Orientation == eOrientation.Horizontal)
                {
                    empty = new Size(button.ImageSize.Width, Math.Max(parent.SubItemsImageSize.Height, button.ImageSize.Height));
                }
                else
                {
                    empty = new Size(Math.Max(parent.SubItemsImageSize.Width, button.ImageSize.Width), button.ImageSize.Height);
                }
            }
            if (startButtonType)
            {
                Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
                if ((renderer != null) && (renderer.ColorTable != null))
                {
                    Office2007ColorTable colorTable = renderer.ColorTable;
                    if (colorTable.RibbonControl.StartButtonDefault != null)
                    {
                        if (empty.Width < colorTable.RibbonControl.StartButtonDefault.Width)
                        {
                            empty.Width = colorTable.RibbonControl.StartButtonDefault.Width;
                        }
                        if (empty.Height < colorTable.RibbonControl.StartButtonDefault.Height)
                        {
                            empty.Height = colorTable.RibbonControl.StartButtonDefault.Height;
                        }
                    }
                }
            }
            return empty;
        }

        public static Rectangle GetSubItemsButtonBounds(ButtonItem button, Rectangle buttonBounds, bool rightToLeft)
        {
            Rectangle empty = Rectangle.Empty;
            if ((button.ContainerControl is RibbonBar) && ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom)))
            {
                empty = new Rectangle(0, buttonBounds.Height, buttonBounds.Width, button.SubItemsExpandWidth);
            }
            else if (button.Orientation != eOrientation.Horizontal)
            {
                empty = new Rectangle(0, buttonBounds.Height - 2, buttonBounds.Width, button.SubItemsExpandWidth);
            }
            else if (button.IsThemed)
            {
                if (rightToLeft)
                {
                    empty = new Rectangle(0, 0, button.SubItemsExpandWidth, buttonBounds.Height);
                }
                else
                {
                    empty = new Rectangle(buttonBounds.Width, 0, button.SubItemsExpandWidth, buttonBounds.Height);
                }
            }
            else if (rightToLeft)
            {
                empty = new Rectangle(0, 0, button.SubItemsExpandWidth, buttonBounds.Height);
            }
            else
            {
                empty = new Rectangle(buttonBounds.Width + 1, 0, button.SubItemsExpandWidth, buttonBounds.Height);
            }
            return empty;
        }

        public static eTextFormat GetTextFormat(ButtonItem button)
        {
            eTextFormat format = eTextFormat.Default;
            format = button._FitContainer ? (format | eTextFormat.WordBreak) : (format | eTextFormat.SingleLine);
            return (format | eTextFormat.VerticalCenter);
        }

        private static bool HasExpandPart(ButtonItem button) => 
            ((button.SubItems.Count > 0) || (button.PopupType == ePopupType.Container)) ? (button.ShowSubItems && (!button.IsOnMenuBar && ((button.TextMarkupBody == null) || (!button.TextMarkupBody.HasExpandElement || (button.ButtonStyle == eButtonStyle.Default))))) : false;

        public static void LayoutButton(ButtonItem button)
        {
            LayoutButton(button, false);
        }

        public static unsafe void LayoutButton(ButtonItem button, bool startButtonType)
        {
            Control containerControl = button.ContainerControl as Control;
            if ((containerControl != null) && (!containerControl.Disposing && !containerControl.IsDisposed))
            {
                if ((containerControl is ButtonX) && button._FitContainer)
                {
                    LayoutButtonX(button);
                }
                else if ((button.FixedSize.Width > 0) && (button.FixedSize.Height > 0))
                {
                    button.SetDisplayRectangle(new Rectangle(button.DisplayRectangle.Location, button.FixedSize));
                    LayoutButtonX(button);
                }
                else
                {
                    bool flag;
                    if (button.IsOnMenu && (button.Parent is ItemContainer))
                    {
                        flag = false;
                    }
                    bool hasImage = false;
                    bool flag3 = false;
                    eDotNetBarStyle effectiveStyle = button.EffectiveStyle;
                    bool flag4 = false;
                    if (startButtonType && ((effectiveStyle == eDotNetBarStyle.Office2010) || ((effectiveStyle == eDotNetBarStyle.Metro) || (effectiveStyle == eDotNetBarStyle.Metro))))
                    {
                        flag4 = true;
                    }
                    if (!flag4)
                    {
                        if (!string.IsNullOrEmpty(button.Symbol))
                        {
                            hasImage = true;
                            flag3 = true;
                        }
                        else
                        {
                            using (CompositeImage image = button.GetImage())
                            {
                                if ((image != null) || startButtonType)
                                {
                                    hasImage = true;
                                }
                            }
                        }
                    }
                    eImagePosition imagePosition = button.ImagePosition;
                    bool rightToLeft = containerControl.RightToLeft == RightToLeft.Yes;
                    Rectangle empty = Rectangle.Empty;
                    Rectangle rectangle2 = Rectangle.Empty;
                    Rectangle rectangle3 = Rectangle.Empty;
                    Rectangle buttonBounds = new Rectangle(button.DisplayRectangle.Location, Size.Empty);
                    if (rightToLeft && (button.Orientation == eOrientation.Horizontal))
                    {
                        if (imagePosition == eImagePosition.Left)
                        {
                            imagePosition = eImagePosition.Right;
                        }
                        else if (imagePosition == eImagePosition.Right)
                        {
                            imagePosition = eImagePosition.Left;
                        }
                    }
                    int containerWidth = 0;
                    if (button._FitContainer)
                    {
                        containerWidth = button.DisplayRectangle.Width - 4;
                    }
                    buttonBounds.Width = 0;
                    buttonBounds.Height = 0;
                    Graphics g = BarFunctions.CreateGraphics(containerControl);
                    try
                    {
                        eTextFormat textFormat = GetTextFormat(button);
                        Size size = Size.Empty;
                        if (!flag3)
                        {
                            size = GetLayoutImageSize(button, hasImage, flag, startButtonType);
                        }
                        else
                        {
                            Font fontAwesome = Symbols.GetFontAwesome(button.SymbolSize);
                            size = !button.IsOnMenu ? TextDrawing.MeasureString(g, button.Symbol, fontAwesome) : TextDrawing.MeasureString(g, "", fontAwesome);
                            int num2 = (int) Math.Ceiling((double) ((fontAwesome.FontFamily.GetCellDescent(fontAwesome.Style) * fontAwesome.Size) / ((float) fontAwesome.FontFamily.GetEmHeight(fontAwesome.Style))));
                            Size* sizePtr1 = &size;
                            sizePtr1.Height -= num2;
                            button.ImageSize = size;
                        }
                        bool ribbonBarButton = false;
                        if (button._FitContainer && (hasImage && ((imagePosition == eImagePosition.Left) || (imagePosition == eImagePosition.Right))))
                        {
                            containerWidth -= size.Width + 10;
                        }
                        else if (button.RibbonWordWrap && (hasImage && ((imagePosition == eImagePosition.Top) && ((containerControl is RibbonBar) && UseRibbonWordBreak(button)))))
                        {
                            containerWidth = size.Width + 4;
                            textFormat |= eTextFormat.WordBreak;
                            ribbonBarButton = true;
                        }
                        Font font2 = button.GetFont(null, true);
                        SizeF ef = SizeF.Empty;
                        if (((button.Text != "") || (button.TextMarkupBody != null)) && (!hasImage || (flag || ((button.ButtonStyle != eButtonStyle.Default) || ((button.ImagePosition != eImagePosition.Left) && hasImage)))))
                        {
                            ef = (SizeF) MeasureItemText(button, g, containerWidth, font2, textFormat, rightToLeft, ribbonBarButton, imagePosition);
                            int num3 = 0;
                            int num4 = Math.Max(14, size.Width / 2);
                            while (true)
                            {
                                if (!ribbonBarButton || ((ef.Height <= (font2.Height * 2.2)) || (num3 >= 4)))
                                {
                                    if (num3 > 0)
                                    {
                                        ef = (SizeF) MeasureItemText(button, g, containerWidth + num4, font2, textFormat, rightToLeft, ribbonBarButton, imagePosition);
                                    }
                                    if ((containerControl is RibbonBar) && (hasImage && (imagePosition == eImagePosition.Top)))
                                    {
                                        SizeF* efPtr1 = &ef;
                                        efPtr1.Height += 2f;
                                    }
                                    if (startButtonType && flag4)
                                    {
                                        ef.Width = Math.Max(51f, ef.Width);
                                    }
                                    break;
                                }
                                containerWidth += num4;
                                ef = (SizeF) MeasureItemText(button, g, containerWidth, font2, textFormat, rightToLeft, ribbonBarButton, imagePosition);
                                num3++;
                            }
                        }
                        if (flag)
                        {
                            if (size.IsEmpty)
                            {
                                size = new Size(0x10, 0x10);
                            }
                            Size* sizePtr2 = &size;
                            sizePtr2.Height += 2;
                            Size* sizePtr3 = &size;
                            sizePtr3.Width += 7;
                            buttonBounds.Height = (ef.Height <= size.Height) ? (size.Height + 4) : (((int) ef.Height) + 4);
                            Rectangle* rectanglePtr1 = &buttonBounds;
                            rectanglePtr1.Height += button.VerticalPadding;
                            rectangle2 = (!button.IsOnCustomizeMenu || rightToLeft) ? new Rectangle(0, (buttonBounds.Height - size.Height) / 2, size.Width, size.Height) : new Rectangle(buttonBounds.Height + 2, (buttonBounds.Height - size.Height) / 2, size.Width, size.Height);
                            buttonBounds.Width = (int) ef.Width;
                            if (button.DrawShortcutText != "")
                            {
                                Size size2 = TextDrawing.MeasureString(g, button.DrawShortcutText, font2, 0, textFormat);
                                Rectangle* rectanglePtr2 = &buttonBounds;
                                rectanglePtr2.Width += size2.Width + 14;
                            }
                            empty = new Rectangle(rectangle2.Right + 8, 2, buttonBounds.Width, buttonBounds.Height - 4);
                            Rectangle* rectanglePtr3 = &buttonBounds;
                            rectanglePtr3.Width += (rectangle2.Right + 8) + 0x1a;
                            Rectangle* rectanglePtr4 = &buttonBounds;
                            rectanglePtr4.Width += button.HorizontalPadding;
                        }
                        else
                        {
                            bool isThemed = button.IsThemed;
                            if (StyleManager.Style == eStyle.OfficeMobile2014)
                            {
                                Size* sizePtr4 = &size;
                                sizePtr4.Width += 6;
                                Size* sizePtr5 = &size;
                                sizePtr5.Height += 4;
                            }
                            if ((button.Orientation != eOrientation.Horizontal) || ((imagePosition != eImagePosition.Left) && (imagePosition != eImagePosition.Right)))
                            {
                                if (button.Orientation == eOrientation.Horizontal)
                                {
                                    buttonBounds.Width = (ef.Width <= size.Width) ? (size.Width + button.ImagePaddingHorizontal) : (((int) ef.Width) + button.ImagePaddingHorizontal);
                                    buttonBounds.Height = (size.Height + ((int) ef.Height)) + button.ImagePaddingVertical;
                                    Rectangle* rectanglePtr10 = &buttonBounds;
                                    rectanglePtr10.Width += button.HorizontalPadding;
                                    Rectangle* rectanglePtr11 = &buttonBounds;
                                    rectanglePtr11.Height += button.VerticalPadding;
                                    if (imagePosition == eImagePosition.Top)
                                    {
                                        rectangle2 = new Rectangle(0, (button.VerticalPadding / 2) + 2, buttonBounds.Width, size.Height);
                                        empty = new Rectangle((buttonBounds.Width - ((int) ef.Width)) / 2, rectangle2.Bottom, (int) ef.Width, ((int) ef.Height) + 5);
                                    }
                                    else
                                    {
                                        empty = new Rectangle((buttonBounds.Width - ((int) ef.Width)) / 2, button.VerticalPadding / 2, (int) ef.Width, ((int) ef.Height) + 2);
                                        rectangle2 = new Rectangle(0, empty.Bottom, buttonBounds.Width, size.Height + 5);
                                    }
                                }
                                else
                                {
                                    buttonBounds.Width = ((ef.Height <= size.Width) || (button.ButtonStyle == eButtonStyle.Default)) ? (size.Width + 10) : (((int) ef.Height) + 6);
                                    Rectangle* rectanglePtr12 = &buttonBounds;
                                    rectanglePtr12.Width += button.HorizontalPadding;
                                    buttonBounds.Height = ((button.ButtonStyle != eButtonStyle.Default) || !hasImage) ? (!hasImage ? ((int) (ef.Width + 6f)) : ((int) ((size.Height + ef.Width) + 12f))) : (size.Height + 6);
                                    if ((imagePosition != eImagePosition.Top) && (imagePosition != eImagePosition.Left))
                                    {
                                        empty = new Rectangle((buttonBounds.Width - ((int) ef.Height)) / 2, 5, (int) ef.Height, ((int) ef.Width) + 5);
                                        if (hasImage)
                                        {
                                            rectangle2 = new Rectangle(0, empty.Bottom - 3, buttonBounds.Width, size.Height + 5);
                                        }
                                    }
                                    else
                                    {
                                        if (hasImage)
                                        {
                                            rectangle2 = new Rectangle(0, 0, buttonBounds.Width, size.Height + 6);
                                        }
                                        empty = new Rectangle((buttonBounds.Width - ((int) ef.Height)) / 2, rectangle2.Bottom + 2, (int) ef.Height, ((int) ef.Width) + 5);
                                    }
                                    Rectangle* rectanglePtr13 = &buttonBounds;
                                    rectanglePtr13.Height += button.VerticalPadding;
                                }
                            }
                            else
                            {
                                Size* sizePtr6 = &size;
                                sizePtr6.Width += button.ImagePaddingHorizontal;
                                buttonBounds.Height = (ef.Height <= size.Height) ? (size.Height + button.ImagePaddingVertical) : (((int) ef.Height) + button.ImagePaddingVertical);
                                Rectangle* rectanglePtr5 = &buttonBounds;
                                rectanglePtr5.Height += button.VerticalPadding;
                                if (isThemed && !button.IsOnMenuBar)
                                {
                                    Rectangle* rectanglePtr6 = &buttonBounds;
                                    rectanglePtr6.Height += 4;
                                }
                                rectangle2 = Rectangle.Empty;
                                if ((button.ButtonStyle != eButtonStyle.TextOnlyAlways) && hasImage)
                                {
                                    rectangle2 = new Rectangle(0, (buttonBounds.Height - size.Height) / 2, size.Width, size.Height);
                                }
                                empty = Rectangle.Empty;
                                if ((button.ButtonStyle != eButtonStyle.Default) || !hasImage)
                                {
                                    if (rectangle2.Right > 0)
                                    {
                                        buttonBounds.Width = ((int) ef.Width) + 1;
                                        empty = new Rectangle(rectangle2.Right - 2, 2, buttonBounds.Width, buttonBounds.Height - 4);
                                    }
                                    else
                                    {
                                        buttonBounds.Width = ((int) ef.Width) + 6;
                                        if (hasImage || !button.IsOnMenuBar)
                                        {
                                            empty = new Rectangle(2, 2, (buttonBounds.Width + button.HorizontalPadding) - 4, buttonBounds.Height - 4);
                                        }
                                        else
                                        {
                                            Rectangle* rectanglePtr7 = &buttonBounds;
                                            rectanglePtr7.Width += 6;
                                            empty = new Rectangle(2, 2, buttonBounds.Width, buttonBounds.Height - 4);
                                        }
                                    }
                                }
                                Rectangle* rectanglePtr8 = &buttonBounds;
                                rectanglePtr8.Width += rectangle2.Right;
                                if ((imagePosition == eImagePosition.Right) && ((rectangle2.Right > 0) && hasImage))
                                {
                                    empty.X = 3;
                                    rectangle2.X = buttonBounds.Width - rectangle2.Width;
                                }
                                Rectangle* rectanglePtr9 = &buttonBounds;
                                rectanglePtr9.Width += button.HorizontalPadding;
                            }
                            if (HasExpandPart(button))
                            {
                                rectangle3 = GetSubItemsButtonBounds(button, buttonBounds, rightToLeft);
                                Rectangle b = rectangle3;
                                b.Offset(buttonBounds.Location);
                                if (rightToLeft && (!(containerControl is RibbonBar) || ((button.ImagePosition != eImagePosition.Top) && (button.ImagePosition != eImagePosition.Bottom))))
                                {
                                    if (!empty.IsEmpty)
                                    {
                                        empty.Offset(rectangle3.Width + 1, 0);
                                    }
                                    if (!rectangle2.IsEmpty && ((button.Orientation == eOrientation.Horizontal) && ((imagePosition == eImagePosition.Left) || (imagePosition == eImagePosition.Right))))
                                    {
                                        rectangle2.Offset(rectangle3.Width, 0);
                                    }
                                    Rectangle* rectanglePtr14 = &buttonBounds;
                                    rectanglePtr14.X += rectangle3.Width;
                                }
                                buttonBounds = Rectangle.Union(buttonBounds, b);
                            }
                        }
                    }
                    finally
                    {
                        g.TextRenderingHint = TextRenderingHint.SystemDefault;
                        g.SmoothingMode = SmoothingMode.Default;
                        g.Dispose();
                    }
                    containerControl = null;
                    button.SetDisplayRectangle(buttonBounds);
                    button.ImageDrawRect = rectangle2;
                    button.TextDrawRect = empty;
                    button.SubItemsRect = rectangle3;
                }
            }
        }

        public static unsafe void LayoutButtonX(ButtonItem button)
        {
            Control containerControl = button.ContainerControl as Control;
            ButtonX nx = button.ContainerControl as ButtonX;
            if (BarFunctions.IsHandleValid(containerControl))
            {
                bool flag;
                if (button.IsOnMenu && (button.Parent is ItemContainer))
                {
                    flag = false;
                }
                bool flag2 = false;
                if (!string.IsNullOrEmpty(button.Symbol))
                {
                    flag2 = true;
                }
                else
                {
                    using (CompositeImage image = button.GetImage())
                    {
                        if (image != null)
                        {
                            flag2 = true;
                        }
                    }
                }
                eImagePosition imagePosition = button.ImagePosition;
                bool flag3 = containerControl.RightToLeft == RightToLeft.Yes;
                Rectangle empty = Rectangle.Empty;
                Rectangle rectangle2 = Rectangle.Empty;
                Rectangle rectangle3 = Rectangle.Empty;
                Rectangle bounds = button.Bounds;
                if ((button.SubItems.Count > 0) && (button.ShowSubItems && ((button.TextMarkupBody == null) || (!button.TextMarkupBody.HasExpandElement || (button.ButtonStyle == eButtonStyle.Default)))))
                {
                    if (button.Orientation != eOrientation.Horizontal)
                    {
                        rectangle3 = new Rectangle(0, bounds.Height - button.SubItemsExpandWidth, bounds.Width, button.SubItemsExpandWidth);
                        Rectangle* rectanglePtr3 = &bounds;
                        rectanglePtr3.Height -= button.SubItemsExpandWidth + 1;
                    }
                    else
                    {
                        if (flag3)
                        {
                            rectangle3 = new Rectangle(0, 0, button.SubItemsExpandWidth, bounds.Height);
                        }
                        else
                        {
                            rectangle3 = new Rectangle(bounds.Width - button.SubItemsExpandWidth, 0, button.SubItemsExpandWidth, bounds.Height);
                        }
                        if (flag3)
                        {
                            Rectangle* rectanglePtr1 = &bounds;
                            rectanglePtr1.X += button.SubItemsExpandWidth + 1;
                        }
                        Rectangle* rectanglePtr2 = &bounds;
                        rectanglePtr2.Width -= button.SubItemsExpandWidth + 1;
                    }
                }
                if (flag3 && (button.Orientation == eOrientation.Horizontal))
                {
                    if (imagePosition == eImagePosition.Left)
                    {
                        imagePosition = eImagePosition.Right;
                    }
                    else if (imagePosition == eImagePosition.Right)
                    {
                        imagePosition = eImagePosition.Left;
                    }
                }
                int width = 0;
                width = bounds.Width;
                Graphics g = BarFunctions.CreateGraphics(containerControl);
                try
                {
                    Size size = Size.Empty;
                    if (string.IsNullOrEmpty(button.Symbol))
                    {
                        size = button.ImageFixedSize.IsEmpty ? button.ImageSize : button.ImageFixedSize;
                    }
                    else
                    {
                        Font fontAwesome = Symbols.GetFontAwesome(button.SymbolSize);
                        size = TextDrawing.MeasureStringLegacy(g, button.Symbol, fontAwesome, Size.Empty, eTextFormat.Default);
                        int num2 = (int) Math.Ceiling((double) ((fontAwesome.FontFamily.GetCellDescent(fontAwesome.Style) * fontAwesome.Size) / ((float) fontAwesome.FontFamily.GetEmHeight(fontAwesome.Style))));
                        Size* sizePtr1 = &size;
                        sizePtr1.Height -= num2;
                        button.ImageSize = size;
                    }
                    if (flag2 && ((imagePosition == eImagePosition.Left) || (imagePosition == eImagePosition.Right)))
                    {
                        width = (nx == null) ? (width - (size.Width + 8)) : (width - ((size.Width + (nx.ImageTextSpacing * 2)) + 3));
                    }
                    if (flag2 && (!size.IsEmpty && ((nx != null) && (nx.ImageTextSpacing != 0))))
                    {
                        if ((imagePosition != eImagePosition.Left) && (imagePosition != eImagePosition.Right))
                        {
                            Size* sizePtr3 = &size;
                            sizePtr3.Height += nx.ImageTextSpacing * 2;
                        }
                        else
                        {
                            Size* sizePtr2 = &size;
                            sizePtr2.Width += nx.ImageTextSpacing * 2;
                        }
                    }
                    Font currentFont = button.GetFont(null, true);
                    SizeF ef = SizeF.Empty;
                    eTextFormat verticalCenter = eTextFormat.VerticalCenter;
                    if (BarFunctions.IsWindowsXP && BarUtilities.UseTextRenderer)
                    {
                        verticalCenter |= eTextFormat.LeftAndRightPadding;
                    }
                    if ((nx != null) || ((containerControl is RibbonBar) && button.RibbonWordWrap))
                    {
                        verticalCenter |= eTextFormat.WordBreak;
                    }
                    if ((nx != null) && !nx.UseMnemonic)
                    {
                        verticalCenter |= eTextFormat.NoPrefix;
                    }
                    if (button.Text != "")
                    {
                        if (button.TextMarkupBody != null)
                        {
                            Size availableSize = new Size(width, 1);
                            if (width == 0)
                            {
                                availableSize.Width = 0x640;
                            }
                            MarkupDrawContext d = new MarkupDrawContext(g, currentFont, Color.Empty, false) {
                                RightToLeft = flag3
                            };
                            button.TextMarkupBody.Measure(availableSize, d);
                            availableSize = button.TextMarkupBody.Bounds.Size;
                            button.TextMarkupBody.Arrange(new Rectangle(0, 0, availableSize.Width, availableSize.Height), d);
                            ef = (SizeF) button.TextMarkupBody.Bounds.Size;
                        }
                        else if ((button.Orientation == eOrientation.Vertical) && !flag)
                        {
                            ef = (SizeF) TextDrawing.MeasureStringLegacy(g, ButtonItemPainter.GetDrawText(button.Text), currentFont, new Size(width, 0), verticalCenter);
                        }
                        else
                        {
                            ef = (SizeF) TextDrawing.MeasureString(g, ButtonItemPainter.GetDrawText(button.Text), currentFont, width, verticalCenter);
                            if (BarFunctions.IsWindowsXP && BarUtilities.UseTextRenderer)
                            {
                                SizeF* efPtr1 = &ef;
                                efPtr1.Width += 2f;
                            }
                        }
                    }
                    if ((button.Orientation == eOrientation.Horizontal) && ((imagePosition == eImagePosition.Left) || (imagePosition == eImagePosition.Right)))
                    {
                        if ((button.ButtonStyle != eButtonStyle.Default) || !flag2)
                        {
                            Size* sizePtr4 = &size;
                            sizePtr4.Width += 4;
                        }
                        rectangle2 = Rectangle.Empty;
                        if ((button.ButtonStyle != eButtonStyle.TextOnlyAlways) && flag2)
                        {
                            rectangle2 = (imagePosition != eImagePosition.Left) ? (((nx == null) || (nx.TextAlignment != eButtonTextAlignment.Left)) ? (((nx == null) || (nx.TextAlignment != eButtonTextAlignment.Right)) ? ((nx == null) ? new Rectangle(bounds.Width - size.Width, (bounds.Height - size.Height) / 2, size.Width, size.Height) : new Rectangle((bounds.Width - ((bounds.Width - (((int) ef.Width) + size.Width)) / 2)) - size.Width, (bounds.Height - size.Height) / 2, size.Width, size.Height)) : new Rectangle(bounds.Width - size.Width, (bounds.Height - size.Height) / 2, size.Width, size.Height)) : new Rectangle(((int) ef.Width) + 4, (bounds.Height - size.Height) / 2, size.Width, size.Height)) : (((nx == null) || (nx.TextAlignment != eButtonTextAlignment.Left)) ? (((nx == null) || (nx.TextAlignment != eButtonTextAlignment.Right)) ? ((nx == null) ? ((!rectangle3.IsEmpty || (button.ButtonStyle != eButtonStyle.Default)) ? new Rectangle(0, (bounds.Height - size.Height) / 2, size.Width, size.Height) : new Rectangle((bounds.Width - size.Width) / 2, (bounds.Height - size.Height) / 2, size.Width, size.Height)) : new Rectangle((bounds.Width - (((int) ef.Width) + size.Width)) / 2, (bounds.Height - size.Height) / 2, size.Width, size.Height)) : new Rectangle(bounds.Width - ((size.Width + ((int) Math.Ceiling((double) ef.Width))) + 4), (bounds.Height - size.Height) / 2, size.Width, size.Height)) : new Rectangle(2, (bounds.Height - size.Height) / 2, size.Width, size.Height));
                        }
                        empty = Rectangle.Empty;
                        if ((button.ButtonStyle != eButtonStyle.Default) || !flag2)
                        {
                            empty = !flag2 ? ((((nx != null) && (nx.TextAlignment == eButtonTextAlignment.Center)) || button._FixedSizeCenterText) ? new Rectangle((int) ((bounds.Width - ef.Width) / 2f), (int) ((bounds.Height - ef.Height) / 2f), (int) ef.Width, (int) ef.Height) : new Rectangle(3, (int) ((bounds.Height - ef.Height) / 2f), bounds.Width - 6, (int) ef.Height)) : ((imagePosition != eImagePosition.Left) ? (((nx == null) || (nx.TextAlignment != eButtonTextAlignment.Center)) ? (((nx == null) || (nx.TextAlignment != eButtonTextAlignment.Right)) ? new Rectangle(3, (int) ((bounds.Height - ef.Height) / 2f), rectangle2.X - 2, (int) ef.Height) : new Rectangle(rectangle2.X - (((int) ef.Width) + 4), (int) ((bounds.Height - ef.Height) / 2f), ((int) ef.Width) + 2, (int) ef.Height)) : new Rectangle((rectangle2.X - ((int) ef.Width)) - 1, (int) ((bounds.Height - ef.Height) / 2f), (int) ef.Width, (int) ef.Height)) : (((nx == null) || (nx.TextAlignment != eButtonTextAlignment.Center)) ? (((nx == null) || ((nx.TextAlignment != eButtonTextAlignment.Right) && (nx.TextAlignment != eButtonTextAlignment.Left))) ? new Rectangle(rectangle2.Right + 1, (int) ((bounds.Height - ef.Height) / 2f), (bounds.Width - 3) - rectangle2.Width, (int) ef.Height) : new Rectangle(rectangle2.Right + 1, (int) ((bounds.Height - ef.Height) / 2f), (bounds.Width - 3) - rectangle2.Width, (int) ef.Height)) : new Rectangle(rectangle2.Right + 1, (int) ((bounds.Height - ef.Height) / 2f), (int) ef.Width, (int) ef.Height)));
                        }
                    }
                    else if (button.Orientation == eOrientation.Horizontal)
                    {
                        if (imagePosition == eImagePosition.Top)
                        {
                            rectangle2 = new Rectangle(0, (bounds.Height - (size.Height + ((int) ef.Height))) / 2, bounds.Width, size.Height);
                            empty = new Rectangle(0, rectangle2.Bottom, (int) ef.Width, ((int) ef.Height) + 5);
                        }
                        else
                        {
                            empty = new Rectangle((bounds.Width - ((int) ef.Width)) / 2, (bounds.Height - (size.Height + ((int) ef.Height))) / 2, (int) ef.Width, (int) ef.Height);
                            rectangle2 = new Rectangle(0, empty.Bottom, bounds.Width, size.Height + 5);
                        }
                    }
                    else if ((imagePosition != eImagePosition.Top) && (imagePosition != eImagePosition.Left))
                    {
                        empty = new Rectangle((bounds.Width - ((int) ef.Width)) / 2, 0, (int) ef.Height, ((int) ef.Width) + 5);
                        if (flag2)
                        {
                            rectangle2 = new Rectangle(0, empty.Bottom + 2, bounds.Width, size.Height + 5);
                        }
                    }
                    else
                    {
                        if (flag2)
                        {
                            rectangle2 = (!rectangle3.IsEmpty || (button.ButtonStyle != eButtonStyle.Default)) ? new Rectangle(0, 0, bounds.Width, size.Height + 6) : new Rectangle((bounds.Width - size.Width) / 2, (bounds.Height - size.Height) / 2, size.Width, size.Height);
                        }
                        empty = new Rectangle((bounds.Width - ((int) ef.Height)) / 2, rectangle2.Bottom + 2, (int) ef.Height, ((int) ef.Width) + 5);
                    }
                }
                finally
                {
                    g.TextRenderingHint = TextRenderingHint.SystemDefault;
                    g.SmoothingMode = SmoothingMode.Default;
                    g.Dispose();
                }
                button.ImageDrawRect = rectangle2;
                button.TextDrawRect = empty;
                button.SubItemsRect = rectangle3;
            }
        }

        public static Size MeasureItemText(BaseItem item, Graphics g, int containerWidth, Font font, eTextFormat stringFormat, bool rightToLeft) => 
            MeasureItemText(item, g, containerWidth, font, stringFormat, rightToLeft, false, eImagePosition.Left);

        public static Size MeasureItemText(BaseItem item, Graphics g, int containerWidth, Font font, eTextFormat stringFormat, bool rightToLeft, bool ribbonBarButton, eImagePosition imagePosition)
        {
            if ((item.Text == "") && (item.TextMarkupBody == null))
            {
                return Size.Empty;
            }
            Size empty = Size.Empty;
            if (item.TextMarkupBody == null)
            {
                empty = TextDrawing.MeasureString(g, ButtonItemPainter.GetDrawText(item.Text), font, containerWidth, stringFormat);
            }
            else
            {
                Size availableSize = new Size(containerWidth, 1);
                if (containerWidth == 0)
                {
                    availableSize.Width = 0x640;
                }
                MarkupDrawContext d = new MarkupDrawContext(g, font, Color.Empty, false);
                item.TextMarkupBody.Measure(availableSize, d);
                availableSize = item.TextMarkupBody.Bounds.Size;
                if ((containerWidth != 0) && (!ribbonBarButton || (imagePosition != eImagePosition.Top)))
                {
                    availableSize.Width = containerWidth;
                }
                d.RightToLeft = rightToLeft;
                item.TextMarkupBody.Arrange(new Rectangle(0, 0, availableSize.Width, availableSize.Height), d);
                empty = item.TextMarkupBody.Bounds.Size;
            }
            return empty;
        }

        private static bool UseRibbonWordBreak(ButtonItem button) => 
            (button.TextMarkupBody != null) ? (((button.Text.IndexOf(' ') <= 0) || button.TextMarkupBody.HasExpandElement) ? ((button.Text.Split(new char[] { ' ' }).Length > 2) && (button.TextMarkupBody.HasExpandElement && (button.ButtonStyle != eButtonStyle.Default))) : true) : (button.Text.IndexOf(' ') > 0);

        [StructLayout(LayoutKind.Sequential)]
        private struct ButtonTextSize
        {
            public Size TextSize;
            public Size ShortcutTextSize;
        }
    }
}

