namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Xml;

    internal class ExpandElement : MarkupElement
    {
        private Size m_DefaultSize = new Size(5, 4);
        private eExpandDirection m_Direction = eExpandDirection.Default;

        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
        }

        private Point[] GetExpandPolygon(Rectangle r, eExpandDirection direction)
        {
            Point[] pointArray = new Point[3];
            switch (direction)
            {
                case eExpandDirection.Left:
                    pointArray[0].X = r.Left + 3;
                    pointArray[0].Y = (r.Top + ((r.Height - this.m_DefaultSize.Height) / 2)) - 1;
                    pointArray[1].X = pointArray[0].X;
                    pointArray[1].Y = pointArray[0].Y + 6;
                    pointArray[2].X = pointArray[0].X - 3;
                    pointArray[2].Y = pointArray[0].Y + 3;
                    break;

                case eExpandDirection.Right:
                    pointArray[0].X = r.Left + 1;
                    pointArray[0].Y = (r.Top + ((r.Height - this.m_DefaultSize.Height) / 2)) - 1;
                    pointArray[1].X = pointArray[0].X;
                    pointArray[1].Y = pointArray[0].Y + 6;
                    pointArray[2].X = pointArray[0].X + 3;
                    pointArray[2].Y = pointArray[0].Y + 3;
                    break;

                case eExpandDirection.Top:
                    pointArray[0].X = r.Left - 1;
                    pointArray[0].Y = (r.Top + ((r.Height - this.m_DefaultSize.Height) / 2)) + this.m_DefaultSize.Height;
                    pointArray[1].X = pointArray[0].X + 6;
                    pointArray[1].Y = pointArray[0].Y;
                    pointArray[2].X = pointArray[0].X + 3;
                    pointArray[2].Y = pointArray[0].Y - 4;
                    break;

                case eExpandDirection.Bottom:
                case eExpandDirection.PopupDropDown:
                    pointArray[0].X = r.Left;
                    pointArray[0].Y = (r.Top + ((r.Height - this.m_DefaultSize.Height) / 2)) + 1;
                    pointArray[1].X = pointArray[0].X + 5;
                    pointArray[1].Y = pointArray[0].Y;
                    pointArray[2].X = pointArray[0].X + 2;
                    pointArray[2].Y = pointArray[0].Y + 3;
                    break;

                default:
                    break;
            }
            return pointArray;
        }

        public override void Measure(Size availableSize, MarkupDrawContext d)
        {
            base.Bounds = new Rectangle(Point.Empty, this.m_DefaultSize);
        }

        public override void ReadAttributes(XmlTextReader reader)
        {
            this.m_Direction = eExpandDirection.Default;
            int i = 0;
            while (true)
            {
                if (i < reader.AttributeCount)
                {
                    reader.MoveToAttribute(i);
                    if (reader.Name.ToLower() != "direction")
                    {
                        i++;
                        continue;
                    }
                    string str = reader.Value.ToLower();
                    if (str == "left")
                    {
                        this.m_Direction = eExpandDirection.Left;
                        return;
                    }
                    if (str == "right")
                    {
                        this.m_Direction = eExpandDirection.Right;
                        return;
                    }
                    if (str == "top")
                    {
                        this.m_Direction = eExpandDirection.Top;
                        return;
                    }
                    if (str == "bottom")
                    {
                        this.m_Direction = eExpandDirection.Bottom;
                        return;
                    }
                    if (str == "popup")
                    {
                        this.m_Direction = eExpandDirection.PopupDropDown;
                        return;
                    }
                }
                return;
            }
        }

        public override void Render(MarkupDrawContext d)
        {
            Rectangle bounds = base.Bounds;
            bounds.Offset(d.Offset);
            if (d.ClipRectangle.IsEmpty || bounds.IntersectsWith(d.ClipRectangle))
            {
                Graphics graphics = d.Graphics;
                Color currentForeColor = d.CurrentForeColor;
                eExpandDirection bottom = eExpandDirection.Bottom;
                if (this.m_Direction != eExpandDirection.Default)
                {
                    bottom = this.m_Direction;
                }
                if ((d.ContextObject is ButtonItem) && (this.m_Direction == eExpandDirection.Default))
                {
                    ButtonItem contextObject = d.ContextObject as ButtonItem;
                    if (contextObject.IsOnMenu)
                    {
                        bottom = eExpandDirection.Right;
                        if (((contextObject.PopupSide == ePopupSide.Default) && d.RightToLeft) || (contextObject.PopupSide == ePopupSide.Left))
                        {
                            bottom = eExpandDirection.Left;
                        }
                    }
                    else if (contextObject.PopupSide == ePopupSide.Default)
                    {
                        bottom = eExpandDirection.Bottom;
                    }
                    else if (contextObject.PopupSide == ePopupSide.Left)
                    {
                        bottom = eExpandDirection.Left;
                    }
                    else if (contextObject.PopupSide == ePopupSide.Right)
                    {
                        bottom = eExpandDirection.Right;
                    }
                    else if (contextObject.PopupSide == ePopupSide.Bottom)
                    {
                        bottom = eExpandDirection.Bottom;
                    }
                    else if (contextObject.PopupSide == ePopupSide.Top)
                    {
                        bottom = eExpandDirection.Top;
                    }
                }
                SmoothingMode smoothingMode = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.None;
                Rectangle r = bounds;
                if ((bottom == eExpandDirection.Bottom) || (bottom == eExpandDirection.PopupDropDown))
                {
                    r.Offset(0, 1);
                }
                else if (bottom == eExpandDirection.Top)
                {
                    r.Offset(0, -1);
                }
                else if (bottom == eExpandDirection.Left)
                {
                    r.Offset(1, 0);
                }
                else if (bottom == eExpandDirection.Right)
                {
                    r.Offset(-1, 0);
                }
                Point[] expandPolygon = this.GetExpandPolygon(r, bottom);
                expandPolygon = this.GetExpandPolygon(bounds, bottom);
                using (SolidBrush brush = new SolidBrush(currentForeColor))
                {
                    graphics.FillPolygon(brush, expandPolygon);
                }
                if (bottom == eExpandDirection.PopupDropDown)
                {
                    using (Pen pen = new Pen(currentForeColor, 1f))
                    {
                        graphics.DrawLine(pen, bounds.X, bounds.Y - 2, bounds.Right - 1, bounds.Y - 2);
                    }
                }
                graphics.SmoothingMode = smoothingMode;
                base.RenderBounds = bounds;
            }
        }

        public override bool CanStartNewLine =>
            false;

        private enum eExpandDirection
        {
            Left,
            Right,
            Top,
            Bottom,
            Default,
            PopupDropDown
        }
    }
}

