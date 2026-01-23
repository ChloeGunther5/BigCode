namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Presentation;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2007QatCustomizeItemPainter : QatCustomizeItemPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        protected virtual Office2007ButtonItemColorTable GetColorTable()
        {
            Office2007ColorTable colorTable = this.ColorTable;
            Office2007ButtonItemColorTable table2 = null;
            eButtonColor orange = eButtonColor.Orange;
            table2 = colorTable.ButtonItemColors[Enum.GetName(typeof(eButtonColor), orange)];
            return ((table2 != null) ? table2 : colorTable.ButtonItemColors[0]);
        }

        public override void Paint(QatCustomizeItemRendererEventArgs e)
        {
            Graphics g = e.Graphics;
            QatCustomizeItem customizeItem = e.CustomizeItem;
            System.Drawing.Rectangle displayRectangle = customizeItem.DisplayRectangle;
            Region clip = null;
            if (g.Clip != null)
            {
                clip = g.Clip;
            }
            g.SetClip(customizeItem.DisplayRectangle, CombineMode.Intersect);
            Office2007ButtonItemColorTable colorTable = this.GetColorTable();
            Office2007ButtonItemStateColorTable stateColors = colorTable.Default;
            if (customizeItem.Expanded)
            {
                stateColors = colorTable.Expanded;
            }
            else if (customizeItem.IsMouseOver)
            {
                stateColors = colorTable.MouseOver;
            }
            if (StyleManager.IsMetro(customizeItem.EffectiveStyle))
            {
                Office2007ButtonItemPainter.PaintBackground(g, stateColors, displayRectangle, RoundRectangleShapeDescriptor.RectangleShape);
            }
            else
            {
                Office2007ButtonItemPainter.PaintBackground(g, stateColors, displayRectangle, RoundRectangleShapeDescriptor.RoundCorner2);
            }
            g.SmoothingMode = SmoothingMode.Default;
            Shape shape = new Shape();
            ShapeBorder border = new ShapeBorder(stateColors.ExpandLight, 1);
            ShapeBorder border2 = new ShapeBorder(stateColors.ExpandBackground, 1);
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(0, 0), new Location(4, 0), border2));
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(0, 1), new Location(4, 1), border));
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(0, 3), new Location(4, 3), border2));
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(4, 3), new Location(2, 5), border2));
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(2, 5), new Location(0, 3), border2));
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(1, 4), new Location(3, 4), border2));
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(4, 4), new Location(2, 6), border));
            shape.Children.Add(new FastReport.DevComponents.DotNetBar.Presentation.Line(new Location(2, 6), new Location(0, 4), border));
            System.Drawing.Rectangle bounds = new System.Drawing.Rectangle(displayRectangle.X + ((displayRectangle.Width - 5) / 2), displayRectangle.Y + ((displayRectangle.Height - 7) / 2), 5, 7);
            shape.Paint(new ShapePaintInfo(g, bounds));
            g.SmoothingMode = g.SmoothingMode;
            if (clip == null)
            {
                g.ResetClip();
            }
            else
            {
                g.Clip = clip;
                clip.Dispose();
            }
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this.m_ColorTable;
            set => 
                this.m_ColorTable = value;
        }
    }
}

