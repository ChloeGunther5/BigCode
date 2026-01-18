namespace FastReport.Map
{
    using FastReport.Utils;
    using lThp04T078tWYKvSJrb;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class ShapePolyLine : ShapePolygon
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapePolyLine()
        {
            base.BaseName = "Line";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            if (base.W4hI0COBf3Z())
            {
                float num = base.Map.AbsLeft + base.Map.iwBI6zDOGhQ();
                float num2 = base.Map.AbsTop + base.Map.c7HIB2PIxKp();
                double minX = base.Layer.Box.MinX;
                double maxY = base.Layer.Box.MaxY;
                double num5 = base.Box.MinX + ((base.Box.MaxX - base.Box.MinX) / 2.0);
                double num6 = base.Box.MinY + ((base.Box.MaxY - base.Box.MinY) / 2.0);
                double num7 = ((-num5 * base.ShapeScale) + num5) + base.ShapeOffsetX;
                double num8 = ((-num6 * base.ShapeScale) + num6) + base.ShapeOffsetY;
                float num9 = base.Map.L8sI6cHXWHj();
                ShapeStyle defaultShapeStyle = base.Layer.DefaultShapeStyle;
                using (GraphicsPath path = new GraphicsPath())
                {
                    foreach (PointD[] tdArray in base.Parts)
                    {
                        List<PointF> list = new List<PointF>();
                        PointD[] tdArray2 = tdArray;
                        int index = 0;
                        while (true)
                        {
                            if (index >= tdArray2.Length)
                            {
                                if (list.Count >= 2)
                                {
                                    path.AddLines(list.ToArray());
                                }
                                break;
                            }
                            PointD td = tdArray2[index];
                            PointF tf = new PointF((num + XfakwaTqm70Ks1FO1Bg.npag4nLA6Nd((td.X * base.ShapeScale) + num7, minX, num9)) * e.ScaleX, (num2 + XfakwaTqm70Ks1FO1Bg.JpGg4XooDuG((td.Y * base.ShapeScale) + num8, maxY, num9, base.Map.MercatorProjection)) * e.ScaleY);
                            if ((list.Count <= 0) || (base.dJcI0jQAqY5(tf, list[list.Count - 1]) >= base.Layer.Accuracy))
                            {
                                list.Add(tf);
                            }
                            index++;
                        }
                    }
                    Pen pen = e.Cache.GetPen(defaultShapeStyle.BorderColor, defaultShapeStyle.BorderWidth * e.ScaleX, defaultShapeStyle.BorderStyle, LineJoin.Bevel);
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawLabel(FRPaintEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool HitTest(PointF point) => 
            base.ghcI0RRiusP().Contains(point);
    }
}

