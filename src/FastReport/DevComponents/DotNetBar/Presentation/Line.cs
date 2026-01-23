namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class Line : Shape
    {
        private Location m_StartPoint;
        private Location m_EndPoint;
        private ShapeBorder m_Border;

        public Line()
        {
            this.m_StartPoint = new Location();
            this.m_EndPoint = new Location();
            this.m_Border = new ShapeBorder();
        }

        public Line(Location startPoint, Location endPoint, ShapeBorder border)
        {
            this.m_StartPoint = new Location();
            this.m_EndPoint = new Location();
            this.m_Border = new ShapeBorder();
            this.m_StartPoint = startPoint;
            this.m_EndPoint = endPoint;
            this.m_Border = border;
        }

        public override void Paint(ShapePaintInfo p)
        {
            Point location = this.GetLocation(p.Bounds, this.m_StartPoint);
            Point end = this.GetLocation(p.Bounds, this.m_EndPoint);
            Graphics g = p.Graphics;
            if (!this.m_Border.Color2.IsEmpty)
            {
                DisplayHelp.DrawGradientLine(g, location, end, this.m_Border.Color1, this.m_Border.Color2, this.m_Border.GradientAngle, this.m_Border.Width);
            }
            else if (!this.m_Border.Color1.IsEmpty)
            {
                DisplayHelp.DrawLine(g, location, end, this.m_Border.Color1, this.m_Border.Width);
            }
            base.Paint(p);
        }

        public Location StartPoint =>
            this.m_StartPoint;

        public Location EndPoint =>
            this.m_EndPoint;

        public ShapeBorder Border =>
            this.m_Border;
    }
}

