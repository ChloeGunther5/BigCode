namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using System;
    using System.Drawing;

    internal class Shape
    {
        private FastReport.DevComponents.DotNetBar.Presentation.Location m_Location = new FastReport.DevComponents.DotNetBar.Presentation.Location();
        private SizeInfo m_Size = new SizeInfo();
        private ShapeCollection m_Children;
        private PaddingInfo m_Padding;
        private bool m_SetChildClip;

        protected virtual Region ClipChildren(Graphics g, System.Drawing.Rectangle childBounds)
        {
            Region clip = g.Clip;
            g.SetClip(childBounds);
            return clip;
        }

        protected virtual System.Drawing.Rectangle GetBounds(System.Drawing.Rectangle parentBounds) => 
            new System.Drawing.Rectangle(this.GetLocation(parentBounds), this.GetSize(parentBounds));

        protected virtual Point GetLocation(System.Drawing.Rectangle bounds) => 
            this.GetLocation(bounds, this.m_Location);

        protected virtual Point GetLocation(System.Drawing.Rectangle bounds, FastReport.DevComponents.DotNetBar.Presentation.Location refLocation)
        {
            Point location = bounds.Location;
            if (refLocation.RelativeX == eRelativeLocation.Right)
            {
                location.X = bounds.Right;
            }
            else if (refLocation.RelativeX == eRelativeLocation.Top)
            {
                location.X = bounds.Y;
            }
            else if (refLocation.RelativeX == eRelativeLocation.Bottom)
            {
                location.X = bounds.Bottom;
            }
            if (refLocation.RelativeY == eRelativeLocation.Bottom)
            {
                location.Y = bounds.Bottom;
            }
            else if (refLocation.RelativeY == eRelativeLocation.Right)
            {
                location.Y = bounds.Right;
            }
            else if (refLocation.RelativeY == eRelativeLocation.Left)
            {
                location.Y = bounds.X;
            }
            location.Offset(refLocation.X, refLocation.Y);
            return location;
        }

        protected virtual System.Drawing.Size GetSize(System.Drawing.Rectangle bounds)
        {
            System.Drawing.Size size = bounds.Size;
            if (this.m_Size.RelativeWidth == eRelativeSize.Width)
            {
                size.Width = bounds.Width + this.m_Size.Width;
            }
            else if (this.m_Size.RelativeWidth == eRelativeSize.Height)
            {
                size.Width = bounds.Height + this.m_Size.Height;
            }
            else if (this.m_Size.Width != 0)
            {
                size.Width = this.m_Size.Width;
            }
            if (this.m_Size.RelativeHeight == eRelativeSize.Height)
            {
                size.Height = bounds.Height + this.m_Size.Height;
            }
            else if (this.m_Size.RelativeHeight == eRelativeSize.Width)
            {
                size.Height = bounds.Width + this.m_Size.Height;
            }
            else if (this.m_Size.Height != 0)
            {
                size.Height = this.m_Size.Height;
            }
            return size;
        }

        public virtual unsafe void Paint(ShapePaintInfo p)
        {
            if ((this.m_Children != null) && (this.m_Children.Count > 0))
            {
                System.Drawing.Rectangle bounds = p.Bounds;
                System.Drawing.Rectangle childBounds = new System.Drawing.Rectangle(this.GetLocation(p.Bounds), this.GetSize(p.Bounds));
                if (this.m_Padding != null)
                {
                    System.Drawing.Rectangle* rectanglePtr1 = &childBounds;
                    rectanglePtr1.Width -= this.m_Padding.HorizontalPadding;
                    System.Drawing.Rectangle* rectanglePtr2 = &childBounds;
                    rectanglePtr2.Height -= this.m_Padding.VerticalPadding;
                    System.Drawing.Rectangle* rectanglePtr3 = &childBounds;
                    rectanglePtr3.X += this.m_Padding.Left;
                    System.Drawing.Rectangle* rectanglePtr4 = &childBounds;
                    rectanglePtr4.Y += this.m_Padding.Top;
                }
                p.Bounds = childBounds;
                Region region = this.ClipChildren(p.Graphics, childBounds);
                if (this.m_SetChildClip && (p.Graphics.Clip != null))
                {
                    p.ChildContentClip = p.Graphics.Clip;
                }
                foreach (Shape shape in this.m_Children)
                {
                    shape.Paint(p);
                }
                if (p.ChildContentClip != null)
                {
                    p.ChildContentClip.Dispose();
                    p.ChildContentClip = null;
                }
                if (region == null)
                {
                    p.Graphics.ResetClip();
                }
                else
                {
                    p.Graphics.Clip = region;
                    region.Dispose();
                }
                p.Bounds = bounds;
                if (region != null)
                {
                    region.Dispose();
                }
            }
        }

        public FastReport.DevComponents.DotNetBar.Presentation.Location Location =>
            this.m_Location;

        public SizeInfo Size =>
            this.m_Size;

        public PaddingInfo Padding
        {
            get => 
                this.m_Padding;
            set => 
                this.m_Padding = value;
        }

        public ShapeCollection Children
        {
            get
            {
                this.m_Children ??= new ShapeCollection();
                return this.m_Children;
            }
        }

        public bool SetChildClip
        {
            get => 
                this.m_SetChildClip;
            set => 
                this.m_SetChildClip = value;
        }
    }
}

