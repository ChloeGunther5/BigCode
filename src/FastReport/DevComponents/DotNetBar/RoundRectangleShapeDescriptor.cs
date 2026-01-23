namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    [ToolboxItem(false), DesignTimeVisible(false), TypeConverter(typeof(RoundRectangleShapeDescriptorConverter))]
    public class RoundRectangleShapeDescriptor : ShapeDescriptor
    {
        private int _TopLeft;
        private int _TopRight;
        private int _BottomLeft;
        private int _BottomRight;
        private static RoundRectangleShapeDescriptor _RectangleShape = new RoundRectangleShapeDescriptor();
        private static RoundRectangleShapeDescriptor _RoundCorner2 = new RoundRectangleShapeDescriptor(2);
        private static RoundRectangleShapeDescriptor _RoundCorner3 = new RoundRectangleShapeDescriptor(3);

        public RoundRectangleShapeDescriptor()
        {
        }

        public RoundRectangleShapeDescriptor(int cornerSize) : this(cornerSize, cornerSize, cornerSize, cornerSize)
        {
        }

        public RoundRectangleShapeDescriptor(int topLeft, int topRight, int bottomLeft, int bottomRight)
        {
            this._TopLeft = topLeft;
            this._TopRight = topRight;
            this._BottomLeft = bottomLeft;
            this._BottomRight = bottomRight;
        }

        public override bool CanDrawShape(Rectangle bounds) => 
            (bounds.Width >= (Math.Max((int) (this._TopLeft + this._TopRight), (int) (this._BottomLeft + this._BottomRight)) + 1)) && ((bounds.Height >= (Math.Max((int) (this._TopLeft + this._TopRight), (int) (this._BottomLeft + this._BottomRight)) + 1)) && ((bounds.Height > 1) && (bounds.Width > 1)));

        public override GraphicsPath GetInnerShape(Rectangle bounds, int borderSize) => 
            this.GetShape(bounds, Math.Max(0, this._TopLeft - borderSize), Math.Max(0, this._TopRight - borderSize), Math.Max(0, this._BottomLeft - borderSize), Math.Max(0, this._BottomRight - borderSize));

        public override GraphicsPath GetShape(Rectangle bounds) => 
            this.CanDrawShape(bounds) ? this.GetShape(bounds, this._TopLeft, this._TopRight, this._BottomLeft, this._BottomRight) : null;

        private GraphicsPath GetShape(Rectangle bounds, int topLeft, int topRight, int bottomLeft, int bottomRight)
        {
            if ((topLeft != 0) || ((topRight != 0) || ((bottomLeft != 0) || (bottomRight != 0))))
            {
                return DisplayHelp.GetRoundedRectanglePath(bounds, topLeft, topRight, bottomLeft, bottomRight, eStyleBackgroundPathPart.Complete, eCornerType.Rounded, eCornerType.Rounded, eCornerType.Rounded, eCornerType.Rounded, 0f);
            }
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(bounds);
            return path;
        }

        [Description("Gets or sets the top-left round corner size."), DefaultValue(0)]
        public int TopLeft
        {
            get => 
                this._TopLeft;
            set
            {
                if (this._TopLeft != value)
                {
                    this._TopLeft = Math.Max(0, value);
                }
            }
        }

        [Description("Gets or sets the top-right round corner size."), DefaultValue(0)]
        public int TopRight
        {
            get => 
                this._TopRight;
            set
            {
                if (this._TopRight != value)
                {
                    this._TopRight = Math.Max(0, value);
                }
            }
        }

        [Description("Gets or sets the bottom-left round corner size."), DefaultValue(0)]
        public int BottomLeft
        {
            get => 
                this._BottomLeft;
            set
            {
                if (this._BottomLeft != value)
                {
                    this._BottomLeft = Math.Max(0, value);
                }
            }
        }

        [DefaultValue(0), Description("Gets or sets the bottom-right round corner size.")]
        public int BottomRight
        {
            get => 
                this._BottomRight;
            set
            {
                if (this._BottomRight != value)
                {
                    this._BottomRight = Math.Max(0, value);
                }
            }
        }

        [Browsable(false)]
        public bool IsEmpty =>
            (this._TopLeft == 0) && ((this._TopRight == 0) && ((this._BottomLeft == 0) && (this._BottomRight == 0)));

        [Browsable(false)]
        public bool IsUniform =>
            (this._TopLeft == this._TopRight) && ((this._TopLeft == this._BottomLeft) && (this._TopLeft == this._BottomRight));

        public static RoundRectangleShapeDescriptor RectangleShape =>
            _RectangleShape;

        public static RoundRectangleShapeDescriptor RoundCorner2 =>
            _RoundCorner2;

        public static RoundRectangleShapeDescriptor RoundCorner3 =>
            _RoundCorner3;
    }
}

