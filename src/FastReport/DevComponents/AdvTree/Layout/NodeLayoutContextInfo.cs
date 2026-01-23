namespace FastReport.DevComponents.AdvTree.Layout
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.Drawing;

    internal class NodeLayoutContextInfo
    {
        public Node ContextNode;
        public Rectangle ClientRectangle = Rectangle.Empty;
        public int Left;
        public int Top;
        public NodeColumnInfo DefaultColumns;
        public NodeColumnInfo ChildColumns;
        public ElementStyle DefaultCellStyle;
        public ElementStyle DefaultNodeStyle;
        public Size DefaultHeaderSize = Size.Empty;
        public bool LeftToRight = true;
        public bool HasExpandPart = true;
        public System.Drawing.Graphics Graphics;
        public ElementStyleCollection Styles;
        public eCellLayout CellLayout;
        public eCellPartLayout CellPartLayout = eCellPartLayout.Horizontal;
        public bool MapPositionNear;
        public bool ExpandPartAlignedLeft;
        public ColumnHeaderCollection TreeColumns;
        public ArrayList FullRowBackgroundNodes;
        public int ExpandPartWidth;
        public int CurrentLineHeight;
        public int CurrentLevelLeft;
        public eView View;
        public Size TileSize = Size.Empty;
        public bool IsViewGroupping;
        public ElementStyle ColumnStyle;
        public int LayoutNodeExpandPartWidth;
        public int Indent;
        private Font _DefaultFont;
        public int DefaultFontHeight;

        public Font DefaultFont
        {
            get => 
                this._DefaultFont;
            set
            {
                if (!ReferenceEquals(this._DefaultFont, value))
                {
                    this._DefaultFont = value;
                    if (this._DefaultFont != null)
                    {
                        this.DefaultFontHeight = this._DefaultFont.Height;
                    }
                    else
                    {
                        this.DefaultFontHeight = 0;
                    }
                }
            }
        }
    }
}

