namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Presentation;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class MetroScrollBarPainter : ScrollBarPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;
        private bool m_AppStyleScrollBar;
        private ShapeBorder m_ThumbOuterBorder = new ShapeBorder(1);
        private ShapeBorder m_ThumbInnerBorder = new ShapeBorder(1);
        private ShapeFill m_ThumbInnerFill = new ShapeFill();
        private ShapeFill m_ThumbSignFill = new ShapeFill();
        private Shape m_ThumbShape;
        private ShapePath m_ThumbSignShape;
        private Size m_ThumbSignSize = new Size(9, 5);
        private Shape m_TrackShape;
        private ShapeBorder m_TrackOuterBorder = new ShapeBorder(1);
        private ShapeBorder m_TrackInnerBorder = new ShapeBorder(1);
        private ShapeFill m_TrackInnerFill = new ShapeFill();
        private Shape m_BackgroundShape;
        private ShapeBorder m_BackgroundBorder = new ShapeBorder(1);
        private ShapeFill m_BackgroundFill = new ShapeFill();

        public MetroScrollBarPainter()
        {
            this.m_ThumbShape = this.GetThumbShape();
            this.m_TrackShape = this.GetTrackShape();
            this.m_BackgroundShape = this.GetBackgroundShape();
        }

        private Shape GetBackgroundShape() => 
            new FastReport.DevComponents.DotNetBar.Presentation.Rectangle { 
                Border = this.m_BackgroundBorder,
                Fill = this.m_BackgroundFill
            };

        private Office2007ScrollBarStateColorTable GetColorTable(eScrollBarState state)
        {
            Office2007ScrollBarColorTable table = this.m_AppStyleScrollBar ? this.m_ColorTable.AppScrollBar : this.m_ColorTable.ScrollBar;
            return ((state != eScrollBarState.Normal) ? ((state != eScrollBarState.Disabled) ? ((state != eScrollBarState.ControlMouseOver) ? ((state != eScrollBarState.PartMouseOver) ? ((state != eScrollBarState.Pressed) ? null : table.Pressed) : table.MouseOver) : table.MouseOverControl) : table.Disabled) : table.Default);
        }

        private Shape GetThumbShape()
        {
            FastReport.DevComponents.DotNetBar.Presentation.Rectangle rectangle = new FastReport.DevComponents.DotNetBar.Presentation.Rectangle {
                Padding = new PaddingInfo(1, 1, 1, 1)
            };
            this.m_ThumbSignShape = new ShapePath();
            this.m_ThumbSignShape.Fill = this.m_ThumbSignFill;
            rectangle.Children.Add(this.m_ThumbSignShape);
            return rectangle;
        }

        private unsafe GraphicsPath GetThumbSignPath(eScrollThumbPosition pos)
        {
            GraphicsPath path = new GraphicsPath();
            Size thumbSignSize = this.m_ThumbSignSize;
            if ((pos == eScrollThumbPosition.Left) || (pos == eScrollThumbPosition.Right))
            {
                thumbSignSize.Width = thumbSignSize.Height;
                thumbSignSize.Height = thumbSignSize.Width;
            }
            if (pos == eScrollThumbPosition.Top)
            {
                PointF[] points = new PointF[] { new PointF(-1f, (float) thumbSignSize.Height), new PointF((float) (thumbSignSize.Width / 2), -1f), new PointF((float) (thumbSignSize.Width / 2), -1f), new PointF((float) thumbSignSize.Width, (float) thumbSignSize.Height), new PointF((float) thumbSignSize.Width, (float) thumbSignSize.Height), new PointF(-1f, (float) thumbSignSize.Height) };
                path.AddPolygon(points);
                path.CloseAllFigures();
            }
            else if (pos == eScrollThumbPosition.Bottom)
            {
                path.AddLine(thumbSignSize.Width / 2, thumbSignSize.Height + 1, thumbSignSize.Width, 1);
                path.AddLine(thumbSignSize.Width, 1, 0, 1);
                path.AddLine(0, 1, thumbSignSize.Width / 2, thumbSignSize.Height + 1);
                path.CloseAllFigures();
            }
            else if (pos == eScrollThumbPosition.Left)
            {
                Size* sizePtr1 = &thumbSignSize;
                sizePtr1.Height++;
                int num2 = thumbSignSize.Height / 2;
                path.AddLine(0, num2, thumbSignSize.Width, 0);
                path.AddLine(thumbSignSize.Width, 0, thumbSignSize.Width, thumbSignSize.Height);
                path.AddLine(thumbSignSize.Width, thumbSignSize.Height, 0, num2);
                path.CloseAllFigures();
            }
            else if (pos == eScrollThumbPosition.Right)
            {
                Size* sizePtr2 = &thumbSignSize;
                sizePtr2.Height++;
                path.AddLine(thumbSignSize.Width, thumbSignSize.Height / 2, 0, 0);
                path.AddLine(0, 0, 0, thumbSignSize.Height);
                path.AddLine(0, thumbSignSize.Height, thumbSignSize.Width, thumbSignSize.Height / 2);
                path.CloseAllFigures();
            }
            return path;
        }

        private Shape GetTrackShape()
        {
            FastReport.DevComponents.DotNetBar.Presentation.Rectangle rectangle = new FastReport.DevComponents.DotNetBar.Presentation.Rectangle {
                Padding = new PaddingInfo(1, 1, 1, 1)
            };
            FastReport.DevComponents.DotNetBar.Presentation.Rectangle shape = new FastReport.DevComponents.DotNetBar.Presentation.Rectangle {
                Padding = new PaddingInfo(2, 2, 2, 2),
                Fill = this.m_TrackInnerFill
            };
            rectangle.Children.Add(shape);
            return rectangle;
        }

        public override void PaintBackground(Graphics g, System.Drawing.Rectangle bounds, eScrollBarState state, bool horizontal, bool sideBorderOnly, bool rtl)
        {
            Office2007ScrollBarStateColorTable colorTable = this.GetColorTable(state);
            if (colorTable != null)
            {
                if (sideBorderOnly)
                {
                    this.m_BackgroundBorder.Apply(null);
                }
                else
                {
                    this.m_BackgroundBorder.Apply(colorTable.Border);
                }
                this.m_BackgroundFill.Apply(colorTable.Background);
                this.m_BackgroundFill.GradientAngle = horizontal ? 90 : 0;
                this.m_BackgroundShape.Paint(new ShapePaintInfo(g, bounds));
                if (sideBorderOnly && !colorTable.Border.Start.IsEmpty)
                {
                    if (horizontal)
                    {
                        DisplayHelp.DrawLine(g, bounds.X, bounds.Y, bounds.Right, bounds.Y, colorTable.Border.Start, 1);
                    }
                    else if (rtl)
                    {
                        DisplayHelp.DrawLine(g, bounds.Right - 1, bounds.Y, bounds.Right - 1, bounds.Bottom, colorTable.Border.Start, 1);
                    }
                    else
                    {
                        DisplayHelp.DrawLine(g, 0, bounds.Y, 0, bounds.Bottom, colorTable.Border.Start, 1);
                    }
                }
            }
        }

        public override void PaintThumb(Graphics g, System.Drawing.Rectangle bounds, eScrollThumbPosition position, eScrollBarState state)
        {
            Office2007ScrollBarStateColorTable colorTable = this.GetColorTable(state);
            if (colorTable != null)
            {
                this.m_ThumbOuterBorder.Apply(colorTable.ThumbOuterBorder);
                this.m_ThumbSignFill.Apply(colorTable.ThumbSignBackground);
                this.m_ThumbSignShape.Path = this.GetThumbSignPath(position);
                this.m_ThumbShape.Paint(new ShapePaintInfo(g, bounds));
                this.m_ThumbSignShape.Path.Dispose();
                this.m_ThumbSignShape.Path = null;
            }
        }

        public override void PaintTrackHorizontal(Graphics g, System.Drawing.Rectangle bounds, eScrollBarState state)
        {
            Office2007ScrollBarStateColorTable colorTable = this.GetColorTable(state);
            if (colorTable != null)
            {
                this.m_TrackInnerFill.Apply(colorTable.TrackSignBackground);
                this.m_TrackShape.Paint(new ShapePaintInfo(g, bounds));
            }
        }

        public override void PaintTrackVertical(Graphics g, System.Drawing.Rectangle bounds, eScrollBarState state)
        {
            Office2007ScrollBarStateColorTable colorTable = this.GetColorTable(state);
            if (colorTable != null)
            {
                this.m_TrackInnerFill.Apply(colorTable.TrackSignBackground);
                this.m_TrackShape.Paint(new ShapePaintInfo(g, bounds));
            }
        }

        public Office2007ColorTable ColorTable
        {
            get => 
                this.m_ColorTable;
            set => 
                this.m_ColorTable = value;
        }

        public bool AppStyleScrollBar
        {
            get => 
                this.m_AppStyleScrollBar;
            set => 
                this.m_AppStyleScrollBar = value;
        }
    }
}

