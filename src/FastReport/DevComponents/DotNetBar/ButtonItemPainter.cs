namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public abstract class ButtonItemPainter
    {
        protected ButtonItemPainter()
        {
        }

        public abstract Rectangle GetCheckRectangle(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        public abstract Rectangle GetCustomizeMenuCheckRectangle(ButtonItem button, ItemPaintArgs pa);
        public static string GetDrawText(string text) => 
            text;

        public static Point[] GetExpandPolygon(Rectangle r, ePopupSide direction)
        {
            Point[] pointArray = new Point[3];
            Size size = new Size(4, 3);
            switch (direction)
            {
                case ePopupSide.Default:
                case ePopupSide.Bottom:
                    pointArray[0].X = r.Left + ((r.Width - size.Width) / 2);
                    pointArray[0].Y = (r.Top + ((r.Height - size.Height) / 2)) + 1;
                    pointArray[1].X = pointArray[0].X + 5;
                    pointArray[1].Y = pointArray[0].Y;
                    pointArray[2].X = pointArray[0].X + 2;
                    pointArray[2].Y = pointArray[0].Y + 3;
                    break;

                case ePopupSide.Left:
                    pointArray[0].X = r.Left + 3;
                    pointArray[0].Y = (r.Top + ((r.Height - size.Height) / 2)) - 1;
                    pointArray[1].X = pointArray[0].X;
                    pointArray[1].Y = pointArray[0].Y + 6;
                    pointArray[2].X = pointArray[0].X - 3;
                    pointArray[2].Y = pointArray[0].Y + 3;
                    break;

                case ePopupSide.Right:
                    pointArray[0].X = r.Left + 1;
                    pointArray[0].Y = (r.Top + ((r.Height - size.Height) / 2)) - 1;
                    pointArray[1].X = pointArray[0].X;
                    pointArray[1].Y = pointArray[0].Y + 6;
                    pointArray[2].X = pointArray[0].X + 3;
                    pointArray[2].Y = pointArray[0].Y + 3;
                    break;

                case ePopupSide.Top:
                    pointArray[0].X = (r.Left + ((r.Width - size.Width) / 2)) - 1;
                    pointArray[0].Y = (r.Top + ((r.Height - size.Height) / 2)) + size.Height;
                    pointArray[1].X = pointArray[0].X + 6;
                    pointArray[1].Y = pointArray[0].Y;
                    pointArray[2].X = pointArray[0].X + 3;
                    pointArray[2].Y = pointArray[0].Y - 4;
                    break;

                default:
                    break;
            }
            return pointArray;
        }

        public abstract Rectangle GetImageRectangle(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        public abstract Rectangle GetMouseOverRectangle(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        public abstract eTextFormat GetStringFormat(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        public static bool IsItemEnabled(BaseItem item, ItemPaintArgs pa) => 
            item.GetEnabled(pa.ContainerControl);

        public abstract void PaintButton(ButtonItem button, ItemPaintArgs pa);
        public abstract void PaintButtonBackground(ButtonItem button, ItemPaintArgs pa, CompositeImage image);
        public abstract void PaintButtonCheck(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r);
        public static void PaintButtonExpandIndicator(ButtonItem button, ItemPaintArgs pa)
        {
            Graphics graphics = pa.Graphics;
            Rectangle displayRectangle = button.DisplayRectangle;
            Point[] points = new Point[3];
            Rectangle subItemsRect = button.SubItemsRect;
            if (button.PopupSide == ePopupSide.Default)
            {
                if (button.Orientation == eOrientation.Horizontal)
                {
                    points[0].X = (displayRectangle.Left + subItemsRect.Left) + ((subItemsRect.Width - 5) / 2);
                    points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + ((subItemsRect.Height - 3) / 2)) + 1;
                    points[1].X = points[0].X + 5;
                    points[1].Y = points[0].Y;
                    points[2].X = points[0].X + 2;
                    points[2].Y = points[0].Y + 3;
                }
                else
                {
                    points[0].X = (displayRectangle.Left + subItemsRect.Left) + (subItemsRect.Width / 2);
                    points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + (subItemsRect.Height / 2)) - 3;
                    points[1].X = points[0].X;
                    points[1].Y = points[0].Y + 6;
                    points[2].X = points[0].X + 3;
                    points[2].Y = points[0].Y + 3;
                }
            }
            else
            {
                switch (button.PopupSide)
                {
                    case ePopupSide.Left:
                        points[0].X = ((displayRectangle.Left + subItemsRect.Left) + (subItemsRect.Width / 2)) + 3;
                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + (subItemsRect.Height / 2)) - 3;
                        points[1].X = points[0].X;
                        points[1].Y = points[0].Y + 6;
                        points[2].X = points[0].X - 3;
                        points[2].Y = points[0].Y + 3;
                        break;

                    case ePopupSide.Right:
                        points[0].X = (displayRectangle.Left + subItemsRect.Left) + (subItemsRect.Width / 2);
                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + (subItemsRect.Height / 2)) - 3;
                        points[1].X = points[0].X;
                        points[1].Y = points[0].Y + 6;
                        points[2].X = points[0].X + 3;
                        points[2].Y = points[0].Y + 3;
                        break;

                    case ePopupSide.Top:
                        points[0].X = (displayRectangle.Left + subItemsRect.Left) + ((subItemsRect.Width - 5) / 2);
                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + ((subItemsRect.Height - 3) / 2)) + 4;
                        points[1].X = points[0].X + 6;
                        points[1].Y = points[0].Y;
                        points[2].X = points[0].X + 3;
                        points[2].Y = points[0].Y - 4;
                        break;

                    case ePopupSide.Bottom:
                        points[0].X = ((displayRectangle.Left + subItemsRect.Left) + ((subItemsRect.Width - 5) / 2)) + 1;
                        points[0].Y = ((displayRectangle.Top + subItemsRect.Top) + ((subItemsRect.Height - 3) / 2)) + 1;
                        points[1].X = points[0].X + 5;
                        points[1].Y = points[0].Y;
                        points[2].X = points[0].X + 2;
                        points[2].Y = points[0].Y + 3;
                        break;

                    default:
                        break;
                }
            }
            if (IsItemEnabled(button, pa))
            {
                using (SolidBrush brush = new SolidBrush(pa.Colors.ItemText))
                {
                    graphics.FillPolygon(brush, points);
                }
            }
            else
            {
                using (SolidBrush brush2 = new SolidBrush(pa.Colors.ItemDisabledText))
                {
                    graphics.FillPolygon(brush2, points);
                }
            }
        }

        public abstract void PaintButtonImage(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle imagebounds);
        public abstract void PaintButtonMouseOver(ButtonItem button, ItemPaintArgs pa, CompositeImage image, Rectangle r);
        public abstract void PaintButtonText(ButtonItem button, ItemPaintArgs pa, Color textColor, CompositeImage image);
        public abstract void PaintCustomizeCheck(ButtonItem button, ItemPaintArgs pa, Rectangle r);
        public abstract void PaintExpandButton(ButtonItem button, ItemPaintArgs pa);
    }
}

