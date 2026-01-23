namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2010NavPaneButtonPainter : Office2007ButtonItemPainter
    {
        protected override unsafe void PaintStateBackground(ButtonItem button, Graphics g, Office2007ButtonItemStateColorTable stateColors, Rectangle r, IShapeDescriptor shape, bool isDefault, bool paintBorder)
        {
            if ((stateColors != null) && ((stateColors.Background != null) && !stateColors.Background.IsEmpty))
            {
                ShadowPaintInfo p = new ShadowPaintInfo {
                    Graphics = g,
                    Rectangle = r
                };
                ShadowPainter.Paint3(p);
                Rectangle* rectanglePtr1 = &r;
                rectanglePtr1.Width -= 4;
                Rectangle* rectanglePtr2 = &r;
                rectanglePtr2.Height -= 4;
                r.Offset(1, 1);
                DisplayHelp.FillRectangle(g, r, stateColors.Background);
                if ((stateColors.BottomBackgroundHighlight != null) && !stateColors.BottomBackgroundHighlight.IsEmpty)
                {
                    Rectangle rect = new Rectangle(r.X, (r.Y + (r.Height / 2)) - 2, r.Width, r.Height + 4);
                    GraphicsPath path = new GraphicsPath();
                    path.AddEllipse(rect);
                    PathGradientBrush brush = new PathGradientBrush(path) {
                        CenterColor = stateColors.BottomBackgroundHighlight.Start
                    };
                    brush.SurroundColors = new Color[] { stateColors.BottomBackgroundHighlight.End };
                    brush.CenterPoint = new PointF((float) (rect.X + (rect.Width / 2)), (float) r.Bottom);
                    Blend blend = new Blend();
                    float[] numArray = new float[3];
                    numArray[1] = 0.5f;
                    numArray[2] = 0.6f;
                    blend.Factors = numArray;
                    float[] numArray2 = new float[3];
                    numArray2[1] = 0.4f;
                    numArray2[2] = 1f;
                    blend.Positions = numArray2;
                    brush.Blend = blend;
                    g.FillRectangle(brush, r);
                    brush.Dispose();
                    path.Dispose();
                }
                DisplayHelp.DrawGradientRectangle(g, r, stateColors.OuterBorder, 1);
                r.Inflate(-1, -1);
                DisplayHelp.DrawGradientRectangle(g, r, stateColors.InnerBorder, 1);
            }
        }
    }
}

