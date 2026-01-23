namespace FastReport.DevComponents.WinForms.Drawing
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class RectangleShape : Shape
    {
        private FastReport.DevComponents.WinForms.Drawing.Border _Border;
        private FastReport.DevComponents.WinForms.Drawing.Fill _Fill;
        private FastReport.DevComponents.WinForms.Drawing.CornerRadius _CornerRadius;

        public override void Paint(Graphics g, Rectangle bounds)
        {
            if ((bounds.Width >= 2) && ((bounds.Height >= 2) && ((g != null) && ((this._Fill != null) || (this._Border != null)))))
            {
                GraphicsPath path = null;
                if (!this._CornerRadius.IsZero)
                {
                    path = DisplayHelp.GetRoundedRectanglePath(bounds, this._CornerRadius.TopLeft, this._CornerRadius.TopRight, this._CornerRadius.BottomRight, this._CornerRadius.BottomLeft);
                }
                if (this._Fill != null)
                {
                    Brush brush = this._Fill.CreateBrush(bounds);
                    if (brush != null)
                    {
                        SmoothingMode smoothingMode = g.SmoothingMode;
                        if ((brush is SolidBrush) && (path == null))
                        {
                            g.SmoothingMode = SmoothingMode.None;
                        }
                        if (path == null)
                        {
                            g.FillRectangle(brush, bounds);
                        }
                        else
                        {
                            g.FillPath(brush, path);
                        }
                        g.SmoothingMode = smoothingMode;
                        brush.Dispose();
                    }
                }
                if (this._Border != null)
                {
                    Pen pen = this._Border.CreatePen();
                    if (pen != null)
                    {
                        if (path == null)
                        {
                            g.DrawRectangle(pen, bounds);
                        }
                        else
                        {
                            g.DrawPath(pen, path);
                        }
                        pen.Dispose();
                    }
                }
                Shape content = base.Content;
                if (content != null)
                {
                    Rectangle rectangle = FastReport.DevComponents.WinForms.Drawing.Border.Deflate(bounds, this._Border);
                    Region clip = null;
                    if ((path != null) && base.ClipToBounds)
                    {
                        clip = g.Clip;
                        g.SetClip(path, CombineMode.Intersect);
                    }
                    content.Paint(g, rectangle);
                    if (clip != null)
                    {
                        g.Clip = clip;
                    }
                }
                if (path != null)
                {
                    path.Dispose();
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCornerRadius()
        {
            FastReport.DevComponents.WinForms.Drawing.CornerRadius radius = new FastReport.DevComponents.WinForms.Drawing.CornerRadius();
            this.CornerRadius = radius;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCornerRadius() => 
            !this._CornerRadius.IsZero;

        [Description("Indicates shape border."), DefaultValue((string) null)]
        public FastReport.DevComponents.WinForms.Drawing.Border Border
        {
            get => 
                this._Border;
            set => 
                this._Border = value;
        }

        [Description("Indicates shape fill"), DefaultValue((string) null)]
        public FastReport.DevComponents.WinForms.Drawing.Fill Fill
        {
            get => 
                this._Fill;
            set => 
                this._Fill = value;
        }

        public FastReport.DevComponents.WinForms.Drawing.CornerRadius CornerRadius
        {
            get => 
                this._CornerRadius;
            set => 
                this._CornerRadius = value;
        }
    }
}

