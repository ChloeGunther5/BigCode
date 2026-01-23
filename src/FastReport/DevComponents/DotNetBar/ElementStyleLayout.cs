namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class ElementStyleLayout
    {
        private static readonly eSpacePart LeftWhiteSpaceParts = (eSpacePart.Margin | eSpacePart.Border | eSpacePart.Padding);
        private static readonly eSpacePart RightWhiteSpaceParts = (eSpacePart.Margin | eSpacePart.Border | eSpacePart.Padding);

        public static int BottomWhiteSpace(ElementStyle es) => 
            StyleSpacing(es, eSpacePart.Margin | eSpacePart.Border | eSpacePart.Padding, eStyleSide.Bottom);

        public static int BottomWhiteSpace(ElementStyle es, eSpacePart parts) => 
            StyleSpacing(es, parts, eStyleSide.Bottom);

        public static void CalculateStyleSize(ElementStyle style, Font defaultFont)
        {
            int height = defaultFont.Height;
            bool dispose = false;
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(style, out dispose);
            if (elementStyle.Font != null)
            {
                height = elementStyle.Font.Height;
            }
            if (elementStyle.PaintTopBorder)
            {
                height += elementStyle.BorderTopWidth;
            }
            if (elementStyle.PaintBottomBorder)
            {
                height += elementStyle.BorderBottomWidth;
            }
            height = (height + (elementStyle.MarginTop + style.MarginBottom)) + (elementStyle.PaddingTop + elementStyle.PaddingBottom);
            style.SetSize(new Size(0, height));
        }

        public static unsafe Rectangle GetInnerRect(ElementStyle style, Rectangle bounds)
        {
            Rectangle* rectanglePtr1 = &bounds;
            rectanglePtr1.X += LeftWhiteSpace(style);
            Rectangle* rectanglePtr2 = &bounds;
            rectanglePtr2.Width -= HorizontalStyleWhiteSpace(style);
            Rectangle* rectanglePtr3 = &bounds;
            rectanglePtr3.Y += TopWhiteSpace(style);
            Rectangle* rectanglePtr4 = &bounds;
            rectanglePtr4.Height -= VerticalStyleWhiteSpace(style);
            return bounds;
        }

        public static int HorizontalStyleWhiteSpace(ElementStyle es) => 
            LeftWhiteSpace(es) + RightWhiteSpace(es);

        public static int LeftWhiteSpace(ElementStyle es) => 
            StyleSpacing(es, LeftWhiteSpaceParts, eStyleSide.Left);

        public static int LeftWhiteSpace(ElementStyle es, eSpacePart parts) => 
            StyleSpacing(es, parts, eStyleSide.Left);

        public static int RightWhiteSpace(ElementStyle es) => 
            StyleSpacing(es, RightWhiteSpaceParts, eStyleSide.Right);

        public static int RightWhiteSpace(ElementStyle es, eSpacePart parts) => 
            StyleSpacing(es, parts, eStyleSide.Right);

        public static int StyleSpacing(ElementStyle style, eSpacePart part, eStyleSide side)
        {
            bool dispose = false;
            ElementStyle elementStyle = ElementStyleDisplay.GetElementStyle(style, out dispose);
            int num = 0;
            if ((part & eSpacePart.Margin) == eSpacePart.Margin)
            {
                switch (side)
                {
                    case eStyleSide.Left:
                        num += elementStyle.MarginLeft;
                        break;

                    case eStyleSide.Right:
                        num += elementStyle.MarginRight;
                        break;

                    case eStyleSide.Top:
                        num += elementStyle.MarginTop;
                        break;

                    case eStyleSide.Bottom:
                        num += elementStyle.MarginBottom;
                        break;

                    default:
                        break;
                }
            }
            if ((part & eSpacePart.Padding) == eSpacePart.Padding)
            {
                switch (side)
                {
                    case eStyleSide.Left:
                        num += elementStyle.PaddingLeft;
                        break;

                    case eStyleSide.Right:
                        num += elementStyle.PaddingRight;
                        break;

                    case eStyleSide.Top:
                        num += elementStyle.PaddingTop;
                        break;

                    case eStyleSide.Bottom:
                        num += elementStyle.PaddingBottom;
                        break;

                    default:
                        break;
                }
            }
            if ((part & eSpacePart.Border) == eSpacePart.Border)
            {
                switch (side)
                {
                    case eStyleSide.Left:
                        if (elementStyle.PaintLeftBorder)
                        {
                            num += elementStyle.BorderLeftWidth;
                        }
                        if ((elementStyle.BorderLeft == eStyleBorderType.Etched) || (elementStyle.BorderLeft == eStyleBorderType.Double))
                        {
                            num += elementStyle.BorderLeftWidth;
                        }
                        break;

                    case eStyleSide.Right:
                        if (elementStyle.PaintRightBorder)
                        {
                            num += elementStyle.BorderRightWidth;
                        }
                        if ((elementStyle.BorderRight == eStyleBorderType.Etched) || (elementStyle.BorderRight == eStyleBorderType.Double))
                        {
                            num += elementStyle.BorderRightWidth;
                        }
                        break;

                    case eStyleSide.Top:
                        if (elementStyle.PaintTopBorder)
                        {
                            num += elementStyle.BorderTopWidth;
                        }
                        if ((elementStyle.BorderTop == eStyleBorderType.Etched) || (elementStyle.BorderTop == eStyleBorderType.Double))
                        {
                            num += elementStyle.BorderTopWidth;
                        }
                        break;

                    case eStyleSide.Bottom:
                        if (elementStyle.PaintBottomBorder)
                        {
                            num += elementStyle.BorderBottomWidth;
                        }
                        if ((elementStyle.BorderBottom == eStyleBorderType.Etched) || (elementStyle.BorderBottom == eStyleBorderType.Double))
                        {
                            num += elementStyle.BorderBottomWidth;
                        }
                        break;

                    default:
                        break;
                }
            }
            if (dispose)
            {
                elementStyle.Dispose();
            }
            return num;
        }

        public static int TopWhiteSpace(ElementStyle es) => 
            StyleSpacing(es, eSpacePart.Margin | eSpacePart.Border | eSpacePart.Padding, eStyleSide.Top);

        public static int TopWhiteSpace(ElementStyle es, eSpacePart parts) => 
            StyleSpacing(es, parts, eStyleSide.Top);

        public static int VerticalStyleWhiteSpace(ElementStyle es) => 
            TopWhiteSpace(es) + BottomWhiteSpace(es);
    }
}

