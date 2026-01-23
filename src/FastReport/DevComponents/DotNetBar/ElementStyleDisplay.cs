namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class ElementStyleDisplay
    {
        public static void AddCornerArc(GraphicsPath path, Rectangle bounds, int cornerDiameter, eCornerArc corner)
        {
            if (cornerDiameter > 0)
            {
                ArcData data = GetCornerArc(bounds, cornerDiameter, corner);
                path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
            }
            else if (corner == eCornerArc.TopLeft)
            {
                path.AddLine(bounds.X, bounds.Y + 2, bounds.X, bounds.Y);
            }
            else if (corner == eCornerArc.BottomLeft)
            {
                path.AddLine(bounds.X + 2, bounds.Bottom, bounds.X, bounds.Bottom);
            }
            else if (corner == eCornerArc.TopRight)
            {
                path.AddLine(bounds.Right - 2, bounds.Y, bounds.Right, bounds.Y);
            }
            else if (corner == eCornerArc.BottomRight)
            {
                path.AddLine(bounds.Right, bounds.Bottom - 2, bounds.Right, bounds.Bottom);
            }
        }

        private static Pen CreatePen(eStyleBorderType border, int lineWidth, Color color) => 
            new Pen(color, (float) lineWidth) { 
                Alignment = PenAlignment.Inset,
                DashStyle = GetDashStyle(border)
            };

        private static unsafe void DrawBorderLine(Graphics g, Point[] p, eStyleBorderType border, int lineWidth, Color colorStart, Color colorEnd, Color colorLightStart, Color colorLightEnd, eBorderSide side, BorderDrawInfo drawInfo)
        {
            if ((border != eStyleBorderType.Etched) && (border != eStyleBorderType.Double))
            {
                if (!colorEnd.IsEmpty)
                {
                    DisplayHelp.DrawGradientLine(g, p[0], p[1], colorStart, colorEnd, 90, lineWidth);
                }
                else
                {
                    SmoothingMode smoothingMode = g.SmoothingMode;
                    g.SmoothingMode = SmoothingMode.None;
                    using (Pen pen = CreatePen(border, lineWidth, colorStart))
                    {
                        g.DrawLine(pen, p[0], p[1]);
                    }
                    g.SmoothingMode = smoothingMode;
                }
            }
            else
            {
                if (colorLightStart.IsEmpty)
                {
                    colorLightStart = ControlPaint.Light(colorStart);
                    colorStart = ControlPaint.Dark(colorStart);
                }
                if (drawInfo.IsTwistedDoubleBorder && ((side == eBorderSide.Bottom) || (side == eBorderSide.Right)))
                {
                    Color color = colorStart;
                    Color color2 = colorEnd;
                    colorStart = colorLightStart;
                    colorEnd = colorLightEnd;
                    colorLightStart = color;
                    colorLightEnd = color2;
                }
                DisplayHelp.DrawGradientLine(g, p[0], p[1], colorStart, colorEnd, 90, lineWidth);
                if (side == eBorderSide.Top)
                {
                    Point* pointPtr1 = p;
                    pointPtr1.Y += lineWidth;
                    Point* pointPtr2 = &(p[1]);
                    pointPtr2.Y += lineWidth;
                    if (drawInfo.HasLeftBorder)
                    {
                        Point* pointPtr3 = p;
                        pointPtr3.X++;
                    }
                    if (drawInfo.HasRightBorder)
                    {
                        Point* pointPtr4 = &(p[1]);
                        pointPtr4.X--;
                    }
                }
                else if (side == eBorderSide.Bottom)
                {
                    Point* pointPtr5 = p;
                    pointPtr5.Y -= lineWidth;
                    Point* pointPtr6 = &(p[1]);
                    pointPtr6.Y -= lineWidth;
                    if (!drawInfo.IsTwistedDoubleBorder)
                    {
                        if (drawInfo.HasLeftBorder)
                        {
                            Point* pointPtr7 = p;
                            pointPtr7.X++;
                        }
                        if (drawInfo.HasRightBorder)
                        {
                            Point* pointPtr8 = &(p[1]);
                            pointPtr8.X--;
                        }
                    }
                }
                else if ((side == eBorderSide.Left) || ((side == eBorderSide.BottomLeft) || (side == eBorderSide.TopLeft)))
                {
                    Point* pointPtr9 = p;
                    pointPtr9.X += lineWidth;
                    Point* pointPtr10 = &(p[1]);
                    pointPtr10.X += lineWidth;
                    if (drawInfo.HasTopBorder)
                    {
                        Point* pointPtr11 = p;
                        pointPtr11.Y++;
                    }
                    if (drawInfo.HasBottomBorder)
                    {
                        Point* pointPtr12 = &(p[1]);
                        pointPtr12.Y--;
                    }
                }
                else if ((side == eBorderSide.Right) || ((side == eBorderSide.BottomRight) || (side == eBorderSide.TopRight)))
                {
                    Point* pointPtr13 = p;
                    pointPtr13.X -= lineWidth;
                    Point* pointPtr14 = &(p[1]);
                    pointPtr14.X -= lineWidth;
                    if (!drawInfo.IsTwistedDoubleBorder)
                    {
                        if (drawInfo.HasTopBorder)
                        {
                            Point* pointPtr15 = p;
                            pointPtr15.Y++;
                        }
                        if (drawInfo.HasBottomBorder)
                        {
                            Point* pointPtr16 = &(p[1]);
                            pointPtr16.Y--;
                        }
                    }
                }
                DisplayHelp.DrawGradientLine(g, p[0], p[1], colorLightStart, colorLightEnd, 90, lineWidth);
            }
        }

        private static void DrawCornerArc(Graphics g, ArcData arc, eStyleBorderType border, int lineWidth, Color color)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            if (smoothingMode == SmoothingMode.None)
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
            }
            using (Pen pen = CreatePen(border, lineWidth, color))
            {
                g.DrawArc(pen, (float) arc.X, (float) arc.Y, (float) arc.Width, (float) arc.Height, arc.StartAngle, arc.SweepAngle);
            }
            if (smoothingMode == SmoothingMode.None)
            {
                g.SmoothingMode = smoothingMode;
            }
        }

        public static GraphicsPath GetBackgroundPath(ElementStyle style, Rectangle bounds) => 
            GetBackgroundPath(style, bounds, eStyleBackgroundPathPart.Complete);

        public static unsafe GraphicsPath GetBackgroundPath(ElementStyle style, Rectangle bounds, eStyleBackgroundPathPart pathPart)
        {
            GraphicsPath path = new GraphicsPath();
            Rectangle backgroundRectangle = GetBackgroundRectangle(style, bounds);
            if ((pathPart == eStyleBackgroundPathPart.Complete) && ((style.CornerTypeBottomLeft == eCornerType.Inherit) && ((style.CornerTypeBottomRight == eCornerType.Inherit) && ((style.CornerTypeTopLeft == eCornerType.Inherit) && (style.CornerTypeTopRight == eCornerType.Inherit)))))
            {
                switch (style.CornerType)
                {
                    case eCornerType.Square:
                        path.AddRectangle(backgroundRectangle);
                        break;

                    case eCornerType.Rounded:
                    {
                        ArcData data = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.TopLeft);
                        path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                        data = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.TopRight);
                        path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                        data = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.BottomRight);
                        path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                        data = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.BottomLeft);
                        path.AddArc(data.X, data.Y, data.Width, data.Height, data.StartAngle, data.SweepAngle);
                        path.CloseAllFigures();
                        break;
                    }
                    case eCornerType.Diagonal:
                        path.AddLine(backgroundRectangle.X, (backgroundRectangle.Bottom - style.CornerDiameter) - 1, backgroundRectangle.X, backgroundRectangle.Y + style.CornerDiameter);
                        path.AddLine(backgroundRectangle.X + style.CornerDiameter, backgroundRectangle.Y, backgroundRectangle.Right - style.CornerDiameter, backgroundRectangle.Y);
                        path.AddLine(backgroundRectangle.Right, backgroundRectangle.Y + style.CornerDiameter, backgroundRectangle.Right, (backgroundRectangle.Bottom - style.CornerDiameter) - 1);
                        path.AddLine((backgroundRectangle.Right - style.CornerDiameter) - 1, backgroundRectangle.Bottom, backgroundRectangle.X + style.CornerDiameter, backgroundRectangle.Bottom);
                        path.CloseAllFigures();
                        break;

                    default:
                        break;
                }
            }
            else
            {
                if (pathPart == eStyleBackgroundPathPart.TopHalf)
                {
                    backgroundRectangle.Height /= 2;
                }
                else if (pathPart == eStyleBackgroundPathPart.BottomHalf)
                {
                    int height = backgroundRectangle.Height;
                    backgroundRectangle.Height /= 2;
                    Rectangle* rectanglePtr1 = &backgroundRectangle;
                    rectanglePtr1.Y += (height - backgroundRectangle.Height) - 1;
                }
                eCornerType cornerTypeTopLeft = style.CornerTypeTopLeft;
                cornerTypeTopLeft ??= style.CornerType;
                if (pathPart == eStyleBackgroundPathPart.BottomHalf)
                {
                    cornerTypeTopLeft = eCornerType.Square;
                }
                if (cornerTypeTopLeft == eCornerType.Rounded)
                {
                    ArcData data2 = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.TopLeft);
                    path.AddArc(data2.X, data2.Y, data2.Width, data2.Height, data2.StartAngle, data2.SweepAngle);
                }
                else if (cornerTypeTopLeft == eCornerType.Diagonal)
                {
                    path.AddLine(backgroundRectangle.X, backgroundRectangle.Y + style.CornerDiameter, backgroundRectangle.X + style.CornerDiameter, backgroundRectangle.Y);
                }
                else
                {
                    path.AddLine(backgroundRectangle.X, backgroundRectangle.Y + 2, backgroundRectangle.X, backgroundRectangle.Y);
                    path.AddLine(backgroundRectangle.X, backgroundRectangle.Y, backgroundRectangle.X + 2, backgroundRectangle.Y);
                }
                cornerTypeTopLeft = style.CornerTypeTopRight;
                cornerTypeTopLeft ??= style.CornerType;
                if (pathPart == eStyleBackgroundPathPart.BottomHalf)
                {
                    cornerTypeTopLeft = eCornerType.Square;
                }
                if (cornerTypeTopLeft == eCornerType.Rounded)
                {
                    ArcData data3 = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.TopRight);
                    path.AddArc(data3.X, data3.Y, data3.Width, data3.Height, data3.StartAngle, data3.SweepAngle);
                }
                else if (cornerTypeTopLeft == eCornerType.Diagonal)
                {
                    path.AddLine((backgroundRectangle.Right - style.CornerDiameter) - 1, backgroundRectangle.Y, backgroundRectangle.Right, backgroundRectangle.Y + style.CornerDiameter);
                }
                else
                {
                    path.AddLine(backgroundRectangle.Right - 2, backgroundRectangle.Y, backgroundRectangle.Right, backgroundRectangle.Y);
                    path.AddLine(backgroundRectangle.Right, backgroundRectangle.Y, backgroundRectangle.Right, backgroundRectangle.Y + 2);
                }
                cornerTypeTopLeft = style.CornerTypeBottomRight;
                cornerTypeTopLeft ??= style.CornerType;
                if (pathPart == eStyleBackgroundPathPart.TopHalf)
                {
                    cornerTypeTopLeft = eCornerType.Square;
                }
                if (cornerTypeTopLeft == eCornerType.Rounded)
                {
                    ArcData data4 = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.BottomRight);
                    path.AddArc(data4.X, data4.Y, data4.Width, data4.Height, data4.StartAngle, data4.SweepAngle);
                }
                else if (cornerTypeTopLeft == eCornerType.Diagonal)
                {
                    path.AddLine(backgroundRectangle.Right, (backgroundRectangle.Bottom - style.CornerDiameter) - 1, (backgroundRectangle.Right - style.CornerDiameter) - 1, backgroundRectangle.Bottom);
                }
                else
                {
                    path.AddLine(backgroundRectangle.Right, backgroundRectangle.Bottom - 2, backgroundRectangle.Right, backgroundRectangle.Bottom);
                    path.AddLine(backgroundRectangle.Right, backgroundRectangle.Bottom, backgroundRectangle.Right - 2, backgroundRectangle.Bottom);
                }
                cornerTypeTopLeft = style.CornerTypeBottomLeft;
                cornerTypeTopLeft ??= style.CornerType;
                if (pathPart == eStyleBackgroundPathPart.TopHalf)
                {
                    cornerTypeTopLeft = eCornerType.Square;
                }
                if (cornerTypeTopLeft == eCornerType.Rounded)
                {
                    ArcData data5 = GetCornerArc(backgroundRectangle, style.CornerDiameter, eCornerArc.BottomLeft);
                    path.AddArc(data5.X, data5.Y, data5.Width, data5.Height, data5.StartAngle, data5.SweepAngle);
                }
                else if (cornerTypeTopLeft == eCornerType.Diagonal)
                {
                    path.AddLine(backgroundRectangle.X + 2, backgroundRectangle.Bottom, backgroundRectangle.X, (backgroundRectangle.Bottom - style.CornerDiameter) - 1);
                }
                else
                {
                    path.AddLine(backgroundRectangle.X + 2, backgroundRectangle.Bottom, backgroundRectangle.X, backgroundRectangle.Bottom);
                    path.AddLine(backgroundRectangle.X, backgroundRectangle.Bottom, backgroundRectangle.X, backgroundRectangle.Bottom - 2);
                }
            }
            return path;
        }

        public static unsafe Rectangle GetBackgroundRectangle(ElementStyle style, Rectangle bounds)
        {
            Rectangle* rectanglePtr1 = &bounds;
            rectanglePtr1.X += style.MarginLeft;
            Rectangle* rectanglePtr2 = &bounds;
            rectanglePtr2.Width -= style.MarginLeft + style.MarginRight;
            Rectangle* rectanglePtr3 = &bounds;
            rectanglePtr3.Y += style.MarginTop;
            Rectangle* rectanglePtr4 = &bounds;
            rectanglePtr4.Height -= style.MarginTop + style.MarginBottom;
            return bounds;
        }

        private static unsafe Rectangle GetBorderRectangle(ElementStyle style, Rectangle bounds)
        {
            if (style.PaintRightBorder)
            {
                if (style.BorderRightWidth <= 1)
                {
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Width -= style.BorderRightWidth;
                }
                else
                {
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.Width -= style.BorderRightWidth / 2;
                }
            }
            if (style.PaintBottomBorder)
            {
                if (style.BorderBottomWidth <= 1)
                {
                    Rectangle* rectanglePtr3 = &bounds;
                    rectanglePtr3.Height -= style.BorderBottomWidth;
                }
                else
                {
                    Rectangle* rectanglePtr4 = &bounds;
                    rectanglePtr4.Height -= style.BorderBottomWidth / 2;
                }
            }
            if (style.PaintLeftBorder && (style.BorderLeftWidth > 1))
            {
                Rectangle* rectanglePtr5 = &bounds;
                rectanglePtr5.X += style.BorderLeftWidth / 2;
                Rectangle* rectanglePtr6 = &bounds;
                rectanglePtr6.Width -= style.BorderLeftWidth / 2;
            }
            if (style.PaintTopBorder && (style.BorderTopWidth > 1))
            {
                Rectangle* rectanglePtr7 = &bounds;
                rectanglePtr7.Y += style.BorderTopWidth / 2;
                Rectangle* rectanglePtr8 = &bounds;
                rectanglePtr8.Height -= style.BorderTopWidth / 2;
            }
            return bounds;
        }

        internal static ArcData GetCornerArc(Rectangle bounds, int cornerDiameter, eCornerArc corner)
        {
            ArcData data;
            cornerDiameter ??= 1;
            int width = cornerDiameter * 2;
            switch (corner)
            {
                case eCornerArc.TopLeft:
                    data = new ArcData(bounds.X, bounds.Y, width, width, 180f, 90f);
                    break;

                case eCornerArc.TopRight:
                    data = new ArcData(bounds.Right - width, bounds.Y, width, width, 270f, 90f);
                    break;

                case eCornerArc.BottomLeft:
                    data = new ArcData(bounds.X, bounds.Bottom - width, width, width, 90f, 90f);
                    break;

                default:
                    data = new ArcData(bounds.Right - width, bounds.Bottom - width, width, width, 0f, 90f);
                    break;
            }
            return data;
        }

        private static eCornerType GetCornerType(eCornerType baseType, eCornerType specificType) => 
            (specificType == eCornerType.Inherit) ? baseType : specificType;

        private static DashStyle GetDashStyle(eStyleBorderType border)
        {
            DashStyle solid = DashStyle.Solid;
            switch (border)
            {
                case eStyleBorderType.Dash:
                    solid = DashStyle.Dash;
                    break;

                case eStyleBorderType.DashDot:
                    solid = DashStyle.DashDot;
                    break;

                case eStyleBorderType.DashDotDot:
                    solid = DashStyle.DashDotDot;
                    break;

                case eStyleBorderType.Dot:
                    solid = DashStyle.Dot;
                    break;

                default:
                    break;
            }
            return solid;
        }

        internal static ElementStyle GetElementStyle(ElementStyle style, out bool dispose)
        {
            dispose = false;
            if (style.Class != "")
            {
                IElementStyleClassProvider iElementStyleClassProvider = GetIElementStyleClassProvider();
                if (iElementStyleClassProvider != null)
                {
                    ElementStyle style2 = iElementStyleClassProvider.GetClass(style.Class);
                    if (style2 != null)
                    {
                        if (!style.Custom)
                        {
                            return style2;
                        }
                        ElementStyle style3 = style2.Copy();
                        style3.ApplyStyle(style);
                        dispose = true;
                        return style3;
                    }
                }
            }
            return style;
        }

        private static IElementStyleClassProvider GetIElementStyleClassProvider() => 
            !(GlobalManager.Renderer is Office2007Renderer) ? null : ((Office2007Renderer) GlobalManager.Renderer).ColorTable;

        public static unsafe GraphicsPath GetInsideClip(ElementStyleDisplayInfo e)
        {
            Rectangle bounds = e.Bounds;
            if (e.Style.PaintBorder)
            {
                if (e.Style.PaintTopBorder)
                {
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.Y += e.Style.BorderTopWidth;
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.Height -= e.Style.BorderTopWidth;
                    if ((e.Style.BorderTop == eStyleBorderType.Etched) || (e.Style.BorderTop == eStyleBorderType.Double))
                    {
                        Rectangle* rectanglePtr3 = &bounds;
                        rectanglePtr3.Y += e.Style.BorderTopWidth;
                        Rectangle* rectanglePtr4 = &bounds;
                        rectanglePtr4.Height -= e.Style.BorderTopWidth;
                    }
                }
                if (e.Style.PaintBottomBorder)
                {
                    Rectangle* rectanglePtr5 = &bounds;
                    rectanglePtr5.Height -= e.Style.BorderBottomWidth;
                    if ((e.Style.BorderBottom == eStyleBorderType.Etched) || (e.Style.BorderBottom == eStyleBorderType.Double))
                    {
                        Rectangle* rectanglePtr6 = &bounds;
                        rectanglePtr6.Height -= e.Style.BorderBottomWidth;
                    }
                }
                if (e.Style.PaintLeftBorder)
                {
                    Rectangle* rectanglePtr7 = &bounds;
                    rectanglePtr7.X += e.Style.BorderLeftWidth;
                    Rectangle* rectanglePtr8 = &bounds;
                    rectanglePtr8.Width -= e.Style.BorderLeftWidth;
                    if ((e.Style.BorderLeft == eStyleBorderType.Etched) || (e.Style.BorderLeft == eStyleBorderType.Double))
                    {
                        Rectangle* rectanglePtr9 = &bounds;
                        rectanglePtr9.X += e.Style.BorderLeftWidth;
                        Rectangle* rectanglePtr10 = &bounds;
                        rectanglePtr10.Width -= e.Style.BorderLeftWidth;
                    }
                }
                if (e.Style.PaintRightBorder)
                {
                    Rectangle* rectanglePtr11 = &bounds;
                    rectanglePtr11.Width -= e.Style.BorderRightWidth;
                    if ((e.Style.BorderRight == eStyleBorderType.Etched) || (e.Style.BorderRight == eStyleBorderType.Double))
                    {
                        Rectangle* rectanglePtr12 = &bounds;
                        rectanglePtr12.Width -= e.Style.BorderRightWidth;
                    }
                }
            }
            return GetBackgroundPath(e.Style, bounds);
        }

        public static unsafe Region GetStyleRegion(ElementStyleDisplayInfo e)
        {
            Rectangle bounds = e.Bounds;
            if (e.Style.PaintBorder && (e.Style.CornerType != eCornerType.Square))
            {
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.Width--;
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.Height--;
            }
            Region region = new Region();
            using (GraphicsPath path = GetBackgroundPath(e.Style, bounds))
            {
                region.MakeEmpty();
                region.Union(path);
                if (e.Style.PaintBorder && ((e.Style.CornerType == eCornerType.Rounded) || ((e.Style.CornerType == eCornerType.Diagonal) || ((e.Style.CornerTypeTopLeft == eCornerType.Rounded) || ((e.Style.CornerTypeTopLeft == eCornerType.Diagonal) || ((e.Style.CornerTypeTopRight == eCornerType.Rounded) || ((e.Style.CornerTypeTopRight == eCornerType.Diagonal) || ((e.Style.CornerTypeBottomLeft == eCornerType.Rounded) || ((e.Style.CornerTypeBottomLeft == eCornerType.Diagonal) || ((e.Style.CornerTypeBottomRight == eCornerType.Rounded) || (e.Style.CornerTypeBottomRight == eCornerType.Diagonal)))))))))))
                {
                    using (Pen pen = new Pen(Color.Black, (e.Style.BorderTopWidth > 0) ? ((float) e.Style.BorderTopWidth) : ((float) 1)))
                    {
                        path.Widen(pen);
                    }
                    region.Union(path);
                }
            }
            return region;
        }

        private static unsafe Rectangle GetTextRectangle(ElementStyle style, Rectangle bounds)
        {
            bounds = GetBackgroundRectangle(style, bounds);
            Rectangle* rectanglePtr1 = &bounds;
            rectanglePtr1.X += style.PaddingLeft;
            Rectangle* rectanglePtr2 = &bounds;
            rectanglePtr2.Width -= style.PaddingLeft + style.PaddingRight;
            Rectangle* rectanglePtr3 = &bounds;
            rectanglePtr3.Y += style.PaddingTop;
            Rectangle* rectanglePtr4 = &bounds;
            rectanglePtr4.Height -= style.PaddingTop + style.PaddingBottom;
            return bounds;
        }

        private static bool IsSquareCornerType(ElementStyle style) => 
            ((style.CornerType == eCornerType.Square) || (style.CornerType == eCornerType.Inherit)) ? (((style.CornerTypeTopLeft == eCornerType.Square) || (style.CornerTypeTopLeft == eCornerType.Inherit)) && ((style.CornerTypeTopRight == eCornerType.Square) || (style.CornerTypeTopRight == eCornerType.Inherit))) : false;

        public static void Paint(ElementStyleDisplayInfo e)
        {
            PaintBackground(e);
            PaintBackgroundImage(e);
            PaintBorder(e);
        }

        public static void PaintBackground(ElementStyleDisplayInfo e)
        {
            PaintBackground(e, true);
        }

        public static unsafe void PaintBackground(ElementStyleDisplayInfo e, bool shapeBackground)
        {
            Region clip = e.Graphics.Clip;
            if (clip != null)
            {
                e.Graphics.SetClip(e.Bounds, CombineMode.Intersect);
            }
            else
            {
                e.Graphics.SetClip(e.Bounds, CombineMode.Replace);
            }
            bool dispose = false;
            ElementStyle elementStyle = GetElementStyle(e.Style, out dispose);
            SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.Default;
            Rectangle drawRectangle = DisplayHelp.GetDrawRectangle(GetBackgroundRectangle(elementStyle, e.Bounds));
            GraphicsPath backgroundPath = null;
            if (shapeBackground && !IsSquareCornerType(elementStyle))
            {
                backgroundPath = GetBackgroundPath(elementStyle, GetBorderRectangle(e.Style, e.Bounds));
            }
            else
            {
                new GraphicsPath().AddRectangle(GetBackgroundRectangle(elementStyle, e.Bounds));
            }
            eBackgroundColorBlendType blendType = elementStyle.BackColorBlend.GetBlendType();
            if (blendType != eBackgroundColorBlendType.Invalid)
            {
                if (blendType != eBackgroundColorBlendType.Relative)
                {
                    Graphics graphics = e.Graphics;
                    drawRectangle = e.Bounds;
                    if (clip == null)
                    {
                        e.Graphics.SetClip(backgroundPath, CombineMode.Replace);
                    }
                    else
                    {
                        e.Graphics.SetClip(clip, CombineMode.Replace);
                        e.Graphics.SetClip(backgroundPath, CombineMode.Intersect);
                    }
                    BackgroundColorBlendCollection backColorBlend = elementStyle.BackColorBlend;
                    for (int i = 0; i < backColorBlend.Count; i += 2)
                    {
                        BackgroundColorBlend blend = backColorBlend[i];
                        BackgroundColorBlend blend2 = null;
                        if ((i + 1) < backColorBlend.Count)
                        {
                            blend2 = backColorBlend[i + 1];
                        }
                        if ((blend != null) && (blend2 != null))
                        {
                            Rectangle r = new Rectangle(drawRectangle.X, drawRectangle.Y + ((int) blend.Position), drawRectangle.Width, ((blend2.Position == 1f) ? drawRectangle.Height : ((int) blend2.Position)) - ((int) blend.Position));
                            using (LinearGradientBrush brush3 = DisplayHelp.CreateLinearGradientBrush(r, blend.Color, blend2.Color, (float) elementStyle.BackColorGradientAngle))
                            {
                                graphics.FillRectangle(brush3, r);
                            }
                        }
                    }
                }
                else
                {
                    try
                    {
                        if (elementStyle.BackColorGradientType == eGradientType.Linear)
                        {
                            Rectangle r = drawRectangle;
                            r.Inflate(1, 1);
                            using (LinearGradientBrush brush = DisplayHelp.CreateLinearGradientBrush(r, elementStyle.BackColor, elementStyle.BackColor2, (float) elementStyle.BackColorGradientAngle))
                            {
                                brush.InterpolationColors = elementStyle.BackColorBlend.GetColorBlend();
                                e.Graphics.FillPath(brush, backgroundPath);
                            }
                        }
                        else if (elementStyle.BackColorGradientType == eGradientType.Radial)
                        {
                            int width = ((int) Math.Sqrt((double) ((drawRectangle.Width * drawRectangle.Width) + (drawRectangle.Height * drawRectangle.Height)))) + 4;
                            GraphicsPath path2 = new GraphicsPath();
                            path2.AddEllipse(drawRectangle.X - ((width - drawRectangle.Width) / 2), drawRectangle.Y - ((width - drawRectangle.Height) / 2), width, width);
                            using (PathGradientBrush brush2 = new PathGradientBrush(path2))
                            {
                                brush2.CenterColor = elementStyle.BackColor;
                                brush2.SurroundColors = new Color[] { elementStyle.BackColor2 };
                                brush2.InterpolationColors = elementStyle.BackColorBlend.GetColorBlend();
                                e.Graphics.FillPath(brush2, backgroundPath);
                            }
                            path2.Dispose();
                        }
                    }
                    catch
                    {
                        blendType = eBackgroundColorBlendType.Invalid;
                    }
                }
            }
            if (blendType == eBackgroundColorBlendType.Invalid)
            {
                if (elementStyle.BackColor2.IsEmpty)
                {
                    if (!elementStyle.BackColor.IsEmpty)
                    {
                        using (SolidBrush brush4 = new SolidBrush(elementStyle.BackColor))
                        {
                            e.Graphics.FillPath(brush4, backgroundPath);
                        }
                    }
                }
                else if (!elementStyle.BackColor.IsEmpty)
                {
                    if (elementStyle.BackColorGradientType == eGradientType.Linear)
                    {
                        Rectangle r = drawRectangle;
                        Rectangle* rectanglePtr1 = &r;
                        rectanglePtr1.X--;
                        Rectangle* rectanglePtr2 = &r;
                        rectanglePtr2.Height++;
                        Rectangle* rectanglePtr3 = &r;
                        rectanglePtr3.Width += 2;
                        using (LinearGradientBrush brush5 = DisplayHelp.CreateLinearGradientBrush(r, elementStyle.BackColor, elementStyle.BackColor2, (float) elementStyle.BackColorGradientAngle))
                        {
                            e.Graphics.FillPath(brush5, backgroundPath);
                        }
                    }
                    else if (elementStyle.BackColorGradientType == eGradientType.Radial)
                    {
                        int width = ((int) Math.Sqrt((double) ((drawRectangle.Width * drawRectangle.Width) + (drawRectangle.Height * drawRectangle.Height)))) + 4;
                        GraphicsPath path3 = new GraphicsPath();
                        path3.AddEllipse(drawRectangle.X - ((width - drawRectangle.Width) / 2), drawRectangle.Y - ((width - drawRectangle.Height) / 2), width, width);
                        using (PathGradientBrush brush6 = new PathGradientBrush(path3))
                        {
                            brush6.CenterColor = elementStyle.BackColor;
                            brush6.SurroundColors = new Color[] { elementStyle.BackColor2 };
                            e.Graphics.FillPath(brush6, backgroundPath);
                        }
                        path3.Dispose();
                    }
                }
            }
            if (backgroundPath != null)
            {
                backgroundPath.Dispose();
            }
            e.Graphics.SmoothingMode = smoothingMode;
            if (clip == null)
            {
                e.Graphics.ResetClip();
            }
            else
            {
                e.Graphics.Clip = clip;
                clip.Dispose();
                clip = null;
            }
            if (dispose)
            {
                elementStyle.Dispose();
            }
        }

        public static unsafe void PaintBackgroundImage(ElementStyleDisplayInfo e)
        {
            bool dispose = false;
            ElementStyle elementStyle = GetElementStyle(e.Style, out dispose);
            GraphicsPath path = null;
            try
            {
                if (elementStyle.BackgroundImage != null)
                {
                    Rectangle backgroundRectangle = GetBackgroundRectangle(elementStyle, e.Bounds);
                    path = (e.Graphics.SmoothingMode != SmoothingMode.AntiAlias) ? GetBackgroundPath(elementStyle, e.Bounds) : GetBackgroundPath(elementStyle, e.Bounds);
                    ImageAttributes imageAttr = null;
                    if (elementStyle.BackgroundImageAlpha != 0xff)
                    {
                        float[][] newColorMatrix = new float[5][];
                        newColorMatrix[0] = new float[] { 1f };
                        float[] numArray4 = new float[5];
                        numArray4[1] = 1f;
                        newColorMatrix[1] = numArray4;
                        float[] numArray5 = new float[5];
                        numArray5[2] = 1f;
                        newColorMatrix[2] = numArray5;
                        float[] numArray6 = new float[5];
                        numArray6[3] = ((float) elementStyle.BackgroundImageAlpha) / 255f;
                        newColorMatrix[3] = numArray6;
                        float[] numArray7 = new float[5];
                        numArray7[4] = 1f;
                        newColorMatrix[4] = numArray7;
                        imageAttr = new ImageAttributes();
                        imageAttr.SetColorMatrix(new ColorMatrix(newColorMatrix), ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    }
                    Region clip = e.Graphics.Clip;
                    e.Graphics.SetClip(path, CombineMode.Intersect);
                    eStyleBackgroundImage backgroundImagePosition = elementStyle.BackgroundImagePosition;
                    bool flag2 = false;
                    Image backgroundImage = elementStyle.BackgroundImage;
                    if (e.RightToLeft)
                    {
                        if (backgroundImagePosition == eStyleBackgroundImage.TopLeft)
                        {
                            backgroundImagePosition = eStyleBackgroundImage.TopRight;
                            flag2 = true;
                        }
                        else if (backgroundImagePosition == eStyleBackgroundImage.TopRight)
                        {
                            backgroundImagePosition = eStyleBackgroundImage.TopLeft;
                        }
                        else if (backgroundImagePosition == eStyleBackgroundImage.BottomLeft)
                        {
                            backgroundImagePosition = eStyleBackgroundImage.BottomRight;
                        }
                        else if (backgroundImagePosition == eStyleBackgroundImage.BottomRight)
                        {
                            backgroundImagePosition = eStyleBackgroundImage.BottomLeft;
                        }
                    }
                    if (flag2)
                    {
                        backgroundImage = backgroundImage.Clone() as Image;
                        backgroundImage.RotateFlip(RotateFlipType.RotateNoneFlipX);
                    }
                    switch (backgroundImagePosition)
                    {
                        case eStyleBackgroundImage.Stretch:
                            if (imageAttr != null)
                            {
                                e.Graphics.DrawImage(backgroundImage, backgroundRectangle, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel, imageAttr);
                            }
                            else
                            {
                                e.Graphics.DrawImage(backgroundImage, backgroundRectangle, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel);
                            }
                            break;

                        case eStyleBackgroundImage.Center:
                        {
                            Rectangle destRect = new Rectangle(backgroundRectangle.X, backgroundRectangle.Y, backgroundImage.Width, backgroundImage.Height);
                            if (backgroundRectangle.Width > backgroundImage.Width)
                            {
                                Rectangle* rectanglePtr1 = &destRect;
                                rectanglePtr1.X += (backgroundRectangle.Width - backgroundImage.Width) / 2;
                            }
                            if (backgroundRectangle.Height > backgroundImage.Height)
                            {
                                Rectangle* rectanglePtr2 = &destRect;
                                rectanglePtr2.Y += (backgroundRectangle.Height - backgroundImage.Height) / 2;
                            }
                            if (imageAttr != null)
                            {
                                e.Graphics.DrawImage(backgroundImage, destRect, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel, imageAttr);
                            }
                            else
                            {
                                e.Graphics.DrawImage(backgroundImage, destRect, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel);
                            }
                            break;
                        }
                        case eStyleBackgroundImage.Tile:
                            if (imageAttr == null)
                            {
                                TextureBrush brush = new TextureBrush(backgroundImage) {
                                    WrapMode = WrapMode.Tile
                                };
                                e.Graphics.FillPath(brush, path);
                                brush.Dispose();
                            }
                            else if ((backgroundRectangle.Width <= backgroundImage.Width) && (backgroundRectangle.Height <= backgroundImage.Height))
                            {
                                e.Graphics.DrawImage(backgroundImage, new Rectangle(0, 0, backgroundImage.Width, backgroundImage.Height), 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel, imageAttr);
                            }
                            else
                            {
                                int x = backgroundRectangle.X;
                                int y = backgroundRectangle.Y;
                                while (y < backgroundRectangle.Bottom)
                                {
                                    while (true)
                                    {
                                        if (x >= backgroundRectangle.Right)
                                        {
                                            x = backgroundRectangle.X;
                                            y += backgroundImage.Height;
                                            break;
                                        }
                                        Rectangle destRect = new Rectangle(x, y, backgroundImage.Width, backgroundImage.Height);
                                        if (destRect.Right > backgroundRectangle.Right)
                                        {
                                            destRect.Width -= destRect.Right - backgroundRectangle.Right;
                                        }
                                        if (destRect.Bottom > backgroundRectangle.Bottom)
                                        {
                                            destRect.Height -= destRect.Bottom - backgroundRectangle.Bottom;
                                        }
                                        e.Graphics.DrawImage(backgroundImage, destRect, 0, 0, destRect.Width, destRect.Height, GraphicsUnit.Pixel, imageAttr);
                                        x += backgroundImage.Width;
                                    }
                                }
                            }
                            break;

                        case eStyleBackgroundImage.TopLeft:
                        case eStyleBackgroundImage.TopRight:
                        case eStyleBackgroundImage.BottomLeft:
                        case eStyleBackgroundImage.BottomRight:
                        {
                            Rectangle destRect = new Rectangle(backgroundRectangle.X, backgroundRectangle.Y, backgroundImage.Width, backgroundImage.Height);
                            if (backgroundImagePosition == eStyleBackgroundImage.TopRight)
                            {
                                destRect.X = backgroundRectangle.Right - backgroundImage.Width;
                            }
                            else if (backgroundImagePosition == eStyleBackgroundImage.BottomLeft)
                            {
                                destRect.Y = backgroundRectangle.Bottom - backgroundImage.Height;
                            }
                            else if (backgroundImagePosition == eStyleBackgroundImage.BottomRight)
                            {
                                destRect.Y = backgroundRectangle.Bottom - backgroundImage.Height;
                                destRect.X = backgroundRectangle.Right - backgroundImage.Width;
                            }
                            if (imageAttr != null)
                            {
                                e.Graphics.DrawImage(backgroundImage, destRect, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel, imageAttr);
                            }
                            else
                            {
                                e.Graphics.DrawImage(backgroundImage, destRect, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel);
                            }
                            break;
                        }
                        case eStyleBackgroundImage.Zoom:
                        {
                            Size size = backgroundImage.Size;
                            Rectangle empty = Rectangle.Empty;
                            float num = ((float) backgroundRectangle.Width) / ((float) size.Width);
                            float num2 = ((float) backgroundRectangle.Height) / ((float) size.Height);
                            if (num >= num2)
                            {
                                empty.Height = backgroundRectangle.Height;
                                empty.Width = (int) ((size.Width * num2) + 0.5);
                                if (backgroundRectangle.X >= 0)
                                {
                                    empty.X = (backgroundRectangle.Width - empty.Width) / 2;
                                }
                            }
                            else
                            {
                                empty.Width = backgroundRectangle.Width;
                                empty.Height = (int) ((size.Height * num) + 0.5);
                                if (backgroundRectangle.Y >= 0)
                                {
                                    empty.Y = (backgroundRectangle.Height - empty.Height) / 2;
                                }
                            }
                            backgroundRectangle = empty;
                            if (imageAttr != null)
                            {
                                e.Graphics.DrawImage(backgroundImage, backgroundRectangle, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel, imageAttr);
                            }
                            else
                            {
                                e.Graphics.DrawImage(backgroundImage, backgroundRectangle, 0, 0, backgroundImage.Width, backgroundImage.Height, GraphicsUnit.Pixel);
                            }
                            break;
                        }
                        default:
                            break;
                    }
                    if (flag2)
                    {
                        backgroundImage.Dispose();
                    }
                    if (clip == null)
                    {
                        e.Graphics.ResetClip();
                    }
                    else
                    {
                        e.Graphics.Clip = clip;
                        clip.Dispose();
                    }
                }
            }
            finally
            {
                if (path != null)
                {
                    path.Dispose();
                }
                if (dispose)
                {
                    elementStyle.Dispose();
                }
            }
        }

        public static unsafe void PaintBorder(ElementStyleDisplayInfo e)
        {
            bool dispose = false;
            ElementStyle elementStyle = GetElementStyle(e.Style, out dispose);
            Rectangle borderRectangle = GetBorderRectangle(elementStyle, GetBackgroundRectangle(elementStyle, e.Bounds));
            try
            {
                eCornerType cornerType;
                eCornerType type2;
                eCornerType type3;
                eCornerType type4;
                if (borderRectangle.Width < 2)
                {
                    return;
                }
                else if (borderRectangle.Height >= 2)
                {
                    cornerType = GetCornerType(elementStyle.CornerType, elementStyle.CornerTypeTopLeft);
                    type2 = GetCornerType(elementStyle.CornerType, elementStyle.CornerTypeTopRight);
                    type3 = GetCornerType(elementStyle.CornerType, elementStyle.CornerTypeBottomLeft);
                    type4 = GetCornerType(elementStyle.CornerType, elementStyle.CornerTypeBottomRight);
                    if (!elementStyle.PaintBorder || ((elementStyle.Border != eStyleBorderType.Solid) || ((cornerType != eCornerType.Rounded) || ((type2 != eCornerType.Rounded) || ((type3 != eCornerType.Rounded) || ((type4 != eCornerType.Rounded) || ((elementStyle.BorderLeftWidth != elementStyle.BorderWidth) || ((elementStyle.BorderRightWidth != elementStyle.BorderWidth) || ((elementStyle.BorderTopWidth != elementStyle.BorderWidth) || (elementStyle.BorderBottomWidth != elementStyle.BorderWidth))))))))))
                    {
                        if (!elementStyle.PaintAllBorders || ((elementStyle.Border != eStyleBorderType.Solid) || ((cornerType != eCornerType.Square) || ((type2 != eCornerType.Square) || ((type3 != eCornerType.Square) || ((type4 != eCornerType.Square) || ((elementStyle.BorderLeftWidth != elementStyle.BorderWidth) || ((elementStyle.BorderRightWidth != elementStyle.BorderWidth) || ((elementStyle.BorderTopWidth != elementStyle.BorderWidth) || (elementStyle.BorderBottomWidth != elementStyle.BorderWidth))))))))))
                        {
                            if ((elementStyle.Border != eStyleBorderType.None) || ((elementStyle.BorderRight != eStyleBorderType.Etched) || ((elementStyle.BorderLeft != eStyleBorderType.None) || ((elementStyle.BorderTop != eStyleBorderType.None) || (elementStyle.BorderBottom != eStyleBorderType.None)))))
                            {
                                if (!elementStyle.BorderColor2.IsEmpty || !elementStyle.BorderColorLight.IsEmpty)
                                {
                                    if (elementStyle.Border != eStyleBorderType.Solid)
                                    {
                                        if (elementStyle.Border != eStyleBorderType.Etched)
                                        {
                                            if (((elementStyle.BorderTop == eStyleBorderType.Double) && ((elementStyle.BorderLeft == eStyleBorderType.Double) && ((elementStyle.BorderRight == eStyleBorderType.Double) && (elementStyle.BorderBottom == eStyleBorderType.Double)))) || ((elementStyle.BorderTop == eStyleBorderType.None) && ((elementStyle.BorderLeft == eStyleBorderType.Double) && ((elementStyle.BorderRight == eStyleBorderType.Double) && (elementStyle.BorderBottom == eStyleBorderType.Double)))))
                                            {
                                                Rectangle clientRectangle = borderRectangle;
                                                Region region = null;
                                                bool flag2 = false;
                                                if (elementStyle.BorderTop == eStyleBorderType.None)
                                                {
                                                    Rectangle rect = clientRectangle;
                                                    Rectangle* rectanglePtr7 = &rect;
                                                    rectanglePtr7.Width++;
                                                    Rectangle* rectanglePtr8 = &rect;
                                                    rectanglePtr8.Height++;
                                                    e.Graphics.SetClip(rect);
                                                    Rectangle* rectanglePtr9 = &clientRectangle;
                                                    rectanglePtr9.Y -= 3;
                                                    Rectangle* rectanglePtr10 = &clientRectangle;
                                                    rectanglePtr10.Height += 3;
                                                }
                                                using (GraphicsPath path4 = DisplayHelp.GetBorderPath(clientRectangle, elementStyle.CornerDiameter, eStyleBackgroundPathPart.Complete, cornerType, type2, type3, type4, elementStyle.PaintLeftBorder, elementStyle.PaintRightBorder, elementStyle.PaintTopBorder, elementStyle.PaintBottomBorder))
                                                {
                                                    using (Pen pen = new Pen(elementStyle.BorderColor, (float) elementStyle.BorderWidth))
                                                    {
                                                        path4.Widen(pen);
                                                    }
                                                    DisplayHelp.FillPath(e.Graphics, path4, elementStyle.BorderColor, elementStyle.BorderColor2);
                                                }
                                                clientRectangle.Inflate(-elementStyle.BorderWidth, -elementStyle.BorderWidth);
                                                using (GraphicsPath path5 = DisplayHelp.GetBorderPath(clientRectangle, elementStyle.CornerDiameter, eStyleBackgroundPathPart.Complete, cornerType, type2, type3, type4, elementStyle.PaintLeftBorder, elementStyle.PaintRightBorder, elementStyle.PaintTopBorder, elementStyle.PaintBottomBorder))
                                                {
                                                    using (Pen pen2 = new Pen(elementStyle.BorderColor, (float) elementStyle.BorderWidth))
                                                    {
                                                        path5.Widen(pen2);
                                                    }
                                                    DisplayHelp.FillPath(e.Graphics, path5, elementStyle.BorderColorLight, elementStyle.BorderColorLight2);
                                                }
                                                if (flag2)
                                                {
                                                    e.Graphics.Clip = region;
                                                }
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            Rectangle clientRectangle = borderRectangle;
                                            Rectangle* rectanglePtr5 = &clientRectangle;
                                            rectanglePtr5.Width -= elementStyle.BorderWidth;
                                            Rectangle* rectanglePtr6 = &clientRectangle;
                                            rectanglePtr6.Height -= elementStyle.BorderWidth;
                                            clientRectangle.Offset(elementStyle.BorderWidth, elementStyle.BorderWidth);
                                            if ((clientRectangle.Width > 2) && (clientRectangle.Height > 2))
                                            {
                                                using (GraphicsPath path2 = DisplayHelp.GetRoundedRectanglePath(clientRectangle, elementStyle.CornerDiameter, eStyleBackgroundPathPart.Complete, cornerType, type2, type3, type4))
                                                {
                                                    DisplayHelp.DrawGradientPathBorder(e.Graphics, path2, elementStyle.BorderColorLight, elementStyle.BorderColorLight2, elementStyle.BorderLightGradientAngle, elementStyle.BorderWidth);
                                                }
                                                clientRectangle.Offset(-elementStyle.BorderWidth, -elementStyle.BorderWidth);
                                                using (GraphicsPath path3 = DisplayHelp.GetRoundedRectanglePath(clientRectangle, elementStyle.CornerDiameter, eStyleBackgroundPathPart.Complete, cornerType, type2, type3, type4))
                                                {
                                                    DisplayHelp.DrawGradientPathBorder(e.Graphics, path3, elementStyle.BorderColor, elementStyle.BorderColor2, elementStyle.BorderGradientAngle, elementStyle.BorderWidth);
                                                }
                                            }
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        using (GraphicsPath path = DisplayHelp.GetRoundedRectanglePath(borderRectangle, elementStyle.CornerDiameter, eStyleBackgroundPathPart.Complete, cornerType, type2, type3, type4))
                                        {
                                            DisplayHelp.DrawGradientPathBorder(e.Graphics, path, elementStyle.BorderColor, elementStyle.BorderColor2, elementStyle.BorderGradientAngle, elementStyle.BorderWidth);
                                        }
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                DisplayHelp.DrawGradientRectangle(e.Graphics, new Rectangle(borderRectangle.Right - 2, borderRectangle.Y, 3, borderRectangle.Height + 1), elementStyle.BorderColorLight, elementStyle.BorderColorLight2, 90, 1);
                                DisplayHelp.DrawGradientLine(e.Graphics, new Point(borderRectangle.Right, borderRectangle.Y), new Point(borderRectangle.Right, borderRectangle.Bottom + 1), elementStyle.BorderColor, elementStyle.BorderColor2, 90, 1);
                                return;
                            }
                        }
                        else
                        {
                            if (elementStyle.BorderWidth == 1)
                            {
                                Rectangle* rectanglePtr3 = &borderRectangle;
                                rectanglePtr3.Width++;
                                Rectangle* rectanglePtr4 = &borderRectangle;
                                rectanglePtr4.Height++;
                            }
                            DisplayHelp.DrawGradientRectangle(e.Graphics, borderRectangle, elementStyle.BorderColor, elementStyle.BorderColor2, elementStyle.BorderGradientAngle, elementStyle.BorderWidth);
                            return;
                        }
                    }
                    else
                    {
                        if (elementStyle.BorderWidth == 1)
                        {
                            Rectangle* rectanglePtr1 = &borderRectangle;
                            rectanglePtr1.Width++;
                            Rectangle* rectanglePtr2 = &borderRectangle;
                            rectanglePtr2.Height++;
                        }
                        DisplayHelp.DrawRoundGradientRectangle(e.Graphics, borderRectangle, elementStyle.BorderColor, elementStyle.BorderColor2, elementStyle.BorderGradientAngle, elementStyle.BorderWidth, elementStyle.CornerDiameter);
                        return;
                    }
                }
                else
                {
                    return;
                }
                Color borderColor = elementStyle.BorderColor;
                Color colorEnd = elementStyle.BorderColor2;
                Color borderColorLight = elementStyle.BorderColorLight;
                Color colorLightEnd = elementStyle.BorderColorLight2;
                BorderDrawInfo drawInfo = new BorderDrawInfo(elementStyle.PaintLeftBorder, elementStyle.PaintRightBorder, elementStyle.PaintTopBorder, elementStyle.PaintBottomBorder, e.IsTwistedDoubleBorder);
                if (elementStyle.PaintLeftBorder)
                {
                    Color colorStart = elementStyle.BorderColor;
                    if (!elementStyle.BorderLeftColor.IsEmpty)
                    {
                        colorStart = elementStyle.BorderLeftColor;
                    }
                    Point[] p = new Point[2];
                    p[0] = borderRectangle.Location;
                    p[1].X = borderRectangle.X;
                    p[1].Y = borderRectangle.Bottom;
                    if (cornerType != eCornerType.Square)
                    {
                        Point* pointPtr1 = p;
                        pointPtr1.Y += elementStyle.CornerDiameter;
                    }
                    if (type3 != eCornerType.Square)
                    {
                        Point* pointPtr2 = &(p[1]);
                        pointPtr2.Y -= elementStyle.CornerDiameter;
                    }
                    DrawBorderLine(e.Graphics, p, elementStyle.BorderLeft, elementStyle.BorderLeftWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.Left, drawInfo);
                    if (elementStyle.PaintTopBorder && (cornerType != eCornerType.Square))
                    {
                        if (cornerType == eCornerType.Diagonal)
                        {
                            p[0].X = borderRectangle.X;
                            p[0].Y = borderRectangle.Y + elementStyle.CornerDiameter;
                            p[1].X = borderRectangle.X + elementStyle.CornerDiameter;
                            p[1].Y = borderRectangle.Y;
                            DrawBorderLine(e.Graphics, p, elementStyle.BorderLeft, elementStyle.BorderLeftWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.TopLeft, drawInfo);
                        }
                        else if (cornerType == eCornerType.Rounded)
                        {
                            ArcData arc = GetCornerArc(borderRectangle, elementStyle.CornerDiameter, eCornerArc.TopLeft);
                            DrawCornerArc(e.Graphics, arc, elementStyle.BorderLeft, elementStyle.BorderLeftWidth, colorStart);
                        }
                    }
                    if (elementStyle.PaintBottomBorder && (type3 != eCornerType.Square))
                    {
                        if (type3 == eCornerType.Diagonal)
                        {
                            p[0].X = borderRectangle.X;
                            p[0].Y = borderRectangle.Bottom - elementStyle.CornerDiameter;
                            p[1].X = borderRectangle.X + elementStyle.CornerDiameter;
                            p[1].Y = borderRectangle.Bottom;
                            DrawBorderLine(e.Graphics, p, elementStyle.BorderLeft, elementStyle.BorderLeftWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.BottomLeft, drawInfo);
                        }
                        else if (type3 == eCornerType.Rounded)
                        {
                            ArcData arc = GetCornerArc(borderRectangle, elementStyle.CornerDiameter, eCornerArc.BottomLeft);
                            DrawCornerArc(e.Graphics, arc, elementStyle.BorderLeft, elementStyle.BorderLeftWidth, colorStart);
                        }
                    }
                }
                if (elementStyle.PaintTopBorder)
                {
                    Color colorStart = elementStyle.BorderColor;
                    if (!elementStyle.BorderTopColor.IsEmpty)
                    {
                        colorStart = elementStyle.BorderTopColor;
                    }
                    Point[] p = new Point[2];
                    p[0] = borderRectangle.Location;
                    p[1].X = borderRectangle.Right;
                    p[1].Y = borderRectangle.Y;
                    if (cornerType != eCornerType.Square)
                    {
                        Point* pointPtr3 = p;
                        pointPtr3.X += elementStyle.CornerDiameter;
                    }
                    if (type2 != eCornerType.Square)
                    {
                        Point* pointPtr4 = &(p[1]);
                        pointPtr4.X -= elementStyle.CornerDiameter;
                    }
                    DrawBorderLine(e.Graphics, p, elementStyle.BorderTop, elementStyle.BorderTopWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.Top, drawInfo);
                }
                if (elementStyle.PaintBottomBorder)
                {
                    Color colorStart = elementStyle.BorderColor;
                    if (!elementStyle.BorderBottomColor.IsEmpty)
                    {
                        colorStart = elementStyle.BorderBottomColor;
                    }
                    Point[] p = new Point[2];
                    p[0].X = borderRectangle.X;
                    p[0].Y = borderRectangle.Bottom;
                    p[1].X = borderRectangle.Right;
                    p[1].Y = borderRectangle.Bottom;
                    if (type3 != eCornerType.Square)
                    {
                        Point* pointPtr5 = p;
                        pointPtr5.X += elementStyle.CornerDiameter;
                    }
                    if (type4 != eCornerType.Square)
                    {
                        Point* pointPtr6 = &(p[1]);
                        pointPtr6.X -= elementStyle.CornerDiameter;
                    }
                    DrawBorderLine(e.Graphics, p, elementStyle.BorderBottom, elementStyle.BorderBottomWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.Bottom, drawInfo);
                }
                if (elementStyle.PaintRightBorder)
                {
                    Color colorStart = elementStyle.BorderColor;
                    if (!elementStyle.BorderRightColor.IsEmpty)
                    {
                        colorStart = elementStyle.BorderRightColor;
                    }
                    Point[] p = new Point[2];
                    p[0].X = borderRectangle.Right;
                    p[0].Y = borderRectangle.Y;
                    p[1].X = borderRectangle.Right;
                    p[1].Y = borderRectangle.Bottom;
                    if (type2 != eCornerType.Square)
                    {
                        Point* pointPtr7 = p;
                        pointPtr7.Y += elementStyle.CornerDiameter;
                    }
                    if (type4 != eCornerType.Square)
                    {
                        Point* pointPtr8 = &(p[1]);
                        pointPtr8.Y -= elementStyle.CornerDiameter;
                    }
                    DrawBorderLine(e.Graphics, p, elementStyle.BorderRight, elementStyle.BorderRightWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.Right, drawInfo);
                    if (elementStyle.PaintTopBorder && (type2 != eCornerType.Square))
                    {
                        if (type2 == eCornerType.Diagonal)
                        {
                            p[0].X = borderRectangle.Right - elementStyle.CornerDiameter;
                            p[0].Y = borderRectangle.Y;
                            p[1].X = borderRectangle.Right;
                            p[1].Y = borderRectangle.Y + elementStyle.CornerDiameter;
                            DrawBorderLine(e.Graphics, p, elementStyle.BorderLeft, elementStyle.BorderRightWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.TopRight, drawInfo);
                        }
                        else if (type2 == eCornerType.Rounded)
                        {
                            ArcData arc = GetCornerArc(borderRectangle, elementStyle.CornerDiameter, eCornerArc.TopRight);
                            DrawCornerArc(e.Graphics, arc, elementStyle.BorderLeft, elementStyle.BorderLeftWidth, colorStart);
                        }
                    }
                    if (elementStyle.PaintBottomBorder && (type4 != eCornerType.Square))
                    {
                        if (type4 == eCornerType.Diagonal)
                        {
                            p[0].X = borderRectangle.Right;
                            p[0].Y = borderRectangle.Bottom - elementStyle.CornerDiameter;
                            p[1].X = borderRectangle.Right - elementStyle.CornerDiameter;
                            p[1].Y = borderRectangle.Bottom;
                            DrawBorderLine(e.Graphics, p, elementStyle.BorderLeft, elementStyle.BorderRightWidth, colorStart, colorEnd, borderColorLight, colorLightEnd, eBorderSide.BottomRight, drawInfo);
                        }
                        else if (type4 == eCornerType.Rounded)
                        {
                            ArcData arc = GetCornerArc(borderRectangle, elementStyle.CornerDiameter, eCornerArc.BottomRight);
                            DrawCornerArc(e.Graphics, arc, elementStyle.BorderLeft, elementStyle.BorderLeftWidth, colorStart);
                        }
                    }
                }
            }
            finally
            {
                if (dispose)
                {
                    elementStyle.Dispose();
                }
            }
        }

        public static void PaintText(ElementStyleDisplayInfo e, string text, Font defaultFont)
        {
            PaintText(e, text, defaultFont, false);
        }

        public static void PaintText(ElementStyleDisplayInfo e, string text, Font defaultFont, bool useDefaultFont)
        {
            PaintText(e, text, defaultFont, useDefaultFont, e.Style.TextFormat);
        }

        public static unsafe void PaintText(ElementStyleDisplayInfo e, string text, Font defaultFont, bool useDefaultFont, eTextFormat textFormat)
        {
            Rectangle bounds = e.Bounds;
            bool dispose = false;
            ElementStyle elementStyle = GetElementStyle(e.Style, out dispose);
            if ((text == "") || bounds.IsEmpty)
            {
                if (dispose)
                {
                    elementStyle.Dispose();
                }
            }
            else
            {
                Font font;
                if ((elementStyle.Font == null) || useDefaultFont)
                {
                    font = defaultFont;
                }
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.X += elementStyle.MarginLeft;
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.Width -= elementStyle.MarginLeft + elementStyle.MarginRight;
                Rectangle* rectanglePtr3 = &bounds;
                rectanglePtr3.Y += elementStyle.MarginTop;
                Rectangle* rectanglePtr4 = &bounds;
                rectanglePtr4.Height -= elementStyle.MarginTop + elementStyle.MarginBottom;
                if (!elementStyle.TextShadowColor.IsEmpty && (Math.Abs((float) (elementStyle.TextShadowColor.GetBrightness() - elementStyle.TextColor.GetBrightness())) > 0.2))
                {
                    using (new SolidBrush(elementStyle.TextShadowColor))
                    {
                        Rectangle rectangle2 = bounds;
                        rectangle2.Offset(elementStyle.TextShadowOffset);
                        TextDrawing.DrawString(e.Graphics, text, font, elementStyle.TextShadowColor, rectangle2, textFormat);
                    }
                }
                Color textColor = elementStyle.TextColor;
                if (textColor.IsEmpty && elementStyle.TextShadowColor.IsEmpty)
                {
                    textColor = SystemColors.ControlText;
                }
                if (!textColor.IsEmpty)
                {
                    TextDrawing.DrawString(e.Graphics, text, font, textColor, bounds, textFormat);
                }
                if (dispose)
                {
                    elementStyle.Dispose();
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct BorderDrawInfo
        {
            public bool HasLeftBorder;
            public bool HasRightBorder;
            public bool HasTopBorder;
            public bool HasBottomBorder;
            public bool IsTwistedDoubleBorder;
            public BorderDrawInfo(bool hasLeftBorder, bool hasRightBorder, bool hasTopBorder, bool hasBottomBorder, bool isTwistedDoubleBorder)
            {
                this.HasLeftBorder = hasLeftBorder;
                this.HasRightBorder = hasRightBorder;
                this.HasTopBorder = hasTopBorder;
                this.HasBottomBorder = hasBottomBorder;
                this.IsTwistedDoubleBorder = isTwistedDoubleBorder;
            }
        }

        private enum eBorderSide
        {
            Top,
            Bottom,
            Left,
            Right,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight
        }
    }
}

