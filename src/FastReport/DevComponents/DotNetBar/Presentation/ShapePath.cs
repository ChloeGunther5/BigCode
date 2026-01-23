namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class ShapePath : Shape
    {
        private ShapeBorder m_Border;
        private ShapeFill m_Fill;
        private GraphicsPath m_Path;

        public ShapePath()
        {
        }

        public ShapePath(ShapeBorder border)
        {
            this.m_Border = border;
        }

        public ShapePath(ShapeFill fill)
        {
            this.m_Fill = fill;
        }

        public ShapePath(ShapeBorder border, ShapeFill fill)
        {
            this.m_Border = border;
            this.m_Fill = fill;
        }

        public override void Paint(ShapePaintInfo p)
        {
            if (this.m_Path != null)
            {
                System.Drawing.Rectangle bounds = this.GetBounds(p.Bounds);
                Graphics g = p.Graphics;
                if (this.m_Fill != null)
                {
                    this.PaintFill(g, bounds);
                }
                if (this.m_Border != null)
                {
                    this.PaintBorder(g, bounds);
                }
                base.Paint(p);
            }
        }

        protected virtual void PaintBorder(Graphics g, System.Drawing.Rectangle r)
        {
            if (!this.m_Border.Color1.IsEmpty)
            {
                ShapeBorder border = this.m_Border;
                using (GraphicsPath path = this.m_Path.Clone() as GraphicsPath)
                {
                    path.Transform(new Matrix(1f, 0f, 0f, 1f, (float) r.X, (float) r.Y));
                    DisplayHelp.DrawGradientPathBorder(g, path, border.Color1, border.Color2, border.GradientAngle, border.Width);
                }
            }
        }

        protected virtual void PaintFill(Graphics g, System.Drawing.Rectangle r)
        {
            if ((r.Width > 0) && ((r.Height > 0) && (this.m_Fill != null)))
            {
                using (GraphicsPath path = this.m_Path.Clone() as GraphicsPath)
                {
                    System.Drawing.Rectangle rectangle = System.Drawing.Rectangle.Ceiling(path.GetBounds());
                    int num2 = r.Y + ((r.Height - rectangle.Height) / 2);
                    using (Matrix matrix = new Matrix(1f, 0f, 0f, 1f, (float) (r.X + ((int) Math.Ceiling((double) (((double) (Math.Max(r.Width, rectangle.Width) - rectangle.Width)) / 2.0)))), (float) num2))
                    {
                        path.Transform(matrix);
                    }
                    rectangle = System.Drawing.Rectangle.Ceiling(path.GetBounds());
                    Brush brush = this.m_Fill.CreateBrush(rectangle);
                    if (brush != null)
                    {
                        g.FillPath(brush, path);
                        brush.Dispose();
                    }
                }
            }
        }

        public GraphicsPath Path
        {
            get => 
                this.m_Path;
            set => 
                this.m_Path = value;
        }

        public ShapeBorder Border
        {
            get => 
                this.m_Border;
            set => 
                this.m_Border = value;
        }

        public ShapeFill Fill
        {
            get => 
                this.m_Fill;
            set => 
                this.m_Fill = value;
        }
    }
}

