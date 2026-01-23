namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class NodeExpandEllipseDisplay : NodeExpandDisplay
    {
        public override void DrawExpandButton(NodeExpandPartRendererEventArgs e)
        {
            if (!e.ExpandPartBounds.IsEmpty)
            {
                Brush backgroundBrush = base.GetBackgroundBrush(e);
                if (backgroundBrush != null)
                {
                    e.Graphics.FillEllipse(backgroundBrush, e.ExpandPartBounds);
                    backgroundBrush.Dispose();
                }
                Pen borderPen = base.GetBorderPen(e);
                if (borderPen != null)
                {
                    SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawEllipse(borderPen, e.ExpandPartBounds);
                    e.Graphics.SmoothingMode = smoothingMode;
                    borderPen.Dispose();
                    borderPen = null;
                }
                if (e.Node.Expanded)
                {
                    borderPen = base.GetExpandPen(e);
                    if (borderPen != null)
                    {
                        e.Graphics.DrawLine(borderPen, (int) (e.ExpandPartBounds.X + 2), (int) (e.ExpandPartBounds.Y + (e.ExpandPartBounds.Height / 2)), (int) (e.ExpandPartBounds.Right - 2), (int) (e.ExpandPartBounds.Y + (e.ExpandPartBounds.Height / 2)));
                        borderPen.Dispose();
                    }
                }
                else
                {
                    borderPen = base.GetExpandPen(e);
                    if (borderPen != null)
                    {
                        e.Graphics.DrawLine(borderPen, (int) (e.ExpandPartBounds.X + 2), (int) (e.ExpandPartBounds.Y + (e.ExpandPartBounds.Height / 2)), (int) (e.ExpandPartBounds.Right - 2), (int) (e.ExpandPartBounds.Y + (e.ExpandPartBounds.Height / 2)));
                        e.Graphics.DrawLine(borderPen, (int) (e.ExpandPartBounds.X + (e.ExpandPartBounds.Width / 2)), (int) (e.ExpandPartBounds.Y + 2), (int) (e.ExpandPartBounds.X + (e.ExpandPartBounds.Width / 2)), (int) (e.ExpandPartBounds.Bottom - 2));
                        borderPen.Dispose();
                    }
                }
            }
        }
    }
}

