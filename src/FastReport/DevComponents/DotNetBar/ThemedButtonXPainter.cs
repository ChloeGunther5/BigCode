namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Windows.Forms;

    internal class ThemedButtonXPainter
    {
        private static eTextFormat GetStringFormat(ButtonItem button, ItemPaintArgs pa, CompositeImage image)
        {
            eTextFormat buttonStringFormat = pa.ButtonStringFormat;
            if (!IsOnMenu(button, pa) && ((image == null) || ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom))))
            {
                buttonStringFormat |= eTextFormat.HorizontalCenter;
            }
            return buttonStringFormat;
        }

        private static bool IsOnMenu(ButtonItem button, ItemPaintArgs pa)
        {
            bool isOnMenu = pa.IsOnMenu;
            if (isOnMenu && (button.Parent is ItemContainer))
            {
                isOnMenu = false;
            }
            return isOnMenu;
        }

        public static void PaintButton(ButtonItem button, ItemPaintArgs pa)
        {
            Graphics g = pa.Graphics;
            ThemeButton themeButton = pa.ThemeButton;
            ThemeButtonParts pushButton = ThemeButtonParts.PushButton;
            ThemeButtonStates pushButtonNormal = ThemeButtonStates.PushButtonNormal;
            Color textColor = ButtonItemPainterHelper.GetTextColor(button, pa);
            ButtonX containerControl = pa.ContainerControl as ButtonX;
            bool focusCuesEnabled = true;
            if (containerControl != null)
            {
                focusCuesEnabled = containerControl.FocusCuesEnabled;
            }
            Rectangle empty = Rectangle.Empty;
            Rectangle displayRectangle = button.DisplayRectangle;
            Font font = null;
            CompositeImage image = button.GetImage();
            eTextFormat format = GetStringFormat(button, pa, image);
            font = button.GetFont(pa, false);
            bool flag2 = (((button.SubItems.Count > 0) || (button.PopupType == ePopupType.Container)) && button.ShowSubItems) && !button.SubItemsRect.IsEmpty;
            if (image != null)
            {
                if ((button.ImagePosition != eImagePosition.Top) && (button.ImagePosition != eImagePosition.Bottom))
                {
                    empty = new Rectangle(button.ImageDrawRect.X, button.ImageDrawRect.Y, button.ImageDrawRect.Width, button.ImageDrawRect.Height);
                }
                else
                {
                    empty = new Rectangle(button.ImageDrawRect.X, button.ImageDrawRect.Y, displayRectangle.Width, button.ImageDrawRect.Height);
                }
                empty.Offset(displayRectangle.Left, displayRectangle.Top);
                empty.Offset((empty.Width - button.ImageSize.Width) / 2, (empty.Height - button.ImageSize.Height) / 2);
                empty.Width = button.ImageSize.Width;
                empty.Height = button.ImageSize.Height;
            }
            if (!ButtonItemPainter.IsItemEnabled(button, pa))
            {
                pushButtonNormal = ThemeButtonStates.PushButtonDisabled;
            }
            else if (button.IsMouseDown || button.Expanded)
            {
                pushButtonNormal = ThemeButtonStates.PushButtonPressed;
            }
            else if (button.IsMouseOver && button.Checked)
            {
                pushButtonNormal = ThemeButtonStates.PushButtonPressed;
            }
            else if (button.IsMouseOver)
            {
                pushButtonNormal = ThemeButtonStates.PushButtonHot;
            }
            else if (button.Checked || button.Expanded)
            {
                pushButtonNormal = ThemeButtonStates.PushButtonPressed;
            }
            else if (button.Focused || pa.ContainerControl.Focused)
            {
                pushButtonNormal = ThemeButtonStates.PushButtonDefaulted;
            }
            Rectangle r = button.DisplayRectangle;
            if ((button.HotTrackingStyle == eHotTrackingStyle.Image) && (image != null))
            {
                r = empty;
                r.Inflate(3, 3);
            }
            if (button.HotTrackingStyle != eHotTrackingStyle.None)
            {
                themeButton.DrawBackground(g, pushButton, pushButtonNormal, r);
            }
            if ((image != null) && (button.ButtonStyle != eButtonStyle.TextOnlyAlways))
            {
                if (!ReferenceEquals(pushButtonNormal, ThemeButtonStates.PushButtonNormal) || (button.HotTrackingStyle != eHotTrackingStyle.Color))
                {
                    if (!ReferenceEquals(pushButtonNormal, ThemeButtonStates.PushButtonNormal) || image.IsIcon)
                    {
                        image.DrawImage(g, empty);
                    }
                    else
                    {
                        ImageAttributes imageAttrs = new ImageAttributes();
                        imageAttrs.SetGamma(0.7f, ColorAdjustType.Bitmap);
                        image.DrawImage(g, empty, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs);
                    }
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
                    image.DrawImage(g, empty, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttrs);
                }
            }
            if ((button.ButtonStyle == eButtonStyle.ImageAndText) || ((button.ButtonStyle == eButtonStyle.TextOnlyAlways) || (image == null)))
            {
                Rectangle textDrawRect = button.TextDrawRect;
                if ((button.ImagePosition == eImagePosition.Top) || (button.ImagePosition == eImagePosition.Bottom))
                {
                    if (button.Orientation == eOrientation.Vertical)
                    {
                        textDrawRect = new Rectangle(button.TextDrawRect.X, button.TextDrawRect.Y, button.TextDrawRect.Width, button.TextDrawRect.Height);
                    }
                    else
                    {
                        textDrawRect = new Rectangle(button.TextDrawRect.X, button.TextDrawRect.Y, button.TextDrawRect.Width, button.TextDrawRect.Height);
                    }
                    format |= eTextFormat.HorizontalCenter;
                }
                textDrawRect.Offset(displayRectangle.Left, displayRectangle.Top);
                if (button.Orientation == eOrientation.Vertical)
                {
                    g.RotateTransform(90f);
                    TextDrawing.DrawStringLegacy(g, ButtonItemPainter.GetDrawText(button.Text), font, textColor, new Rectangle(textDrawRect.Top, -textDrawRect.Right, textDrawRect.Height, textDrawRect.Width), format);
                    g.ResetTransform();
                }
                else
                {
                    if (textDrawRect.Right > button.DisplayRectangle.Right)
                    {
                        textDrawRect.Width = button.DisplayRectangle.Right - textDrawRect.Left;
                    }
                    TextDrawing.DrawString(g, ButtonItemPainter.GetDrawText(button.Text), font, textColor, textDrawRect, format);
                    if (!button.DesignMode && (button.Focused && (focusCuesEnabled && (!pa.IsOnMenu && !pa.IsOnMenuBar))))
                    {
                        Rectangle bounds = button.Bounds;
                        bounds.Inflate(-3, -3);
                        ControlPaint.DrawFocusRectangle(g, bounds);
                    }
                }
            }
            if (flag2)
            {
                ButtonItemPainter.PaintButtonExpandIndicator(button, pa);
            }
            if (image != null)
            {
                image.Dispose();
            }
        }
    }
}

