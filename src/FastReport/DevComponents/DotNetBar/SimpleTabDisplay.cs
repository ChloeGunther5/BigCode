namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class SimpleTabDisplay
    {
        private int m_SideWidth;
        private int m_TextTopOffset;

        public SimpleTabDisplay();
        protected virtual void DrawTabText(Graphics g, ISimpleTab tab, Rectangle rText, TabColors c);
        protected virtual SimpleTabDisplay.Line GetBottomLine(Rectangle r, eTabStripAlignment align);
        protected virtual SimpleTabDisplay.Line GetLeftLine(Rectangle r, eTabStripAlignment align);
        protected virtual SimpleTabDisplay.Line GetRightLine(Rectangle r, eTabStripAlignment align);
        protected virtual eTextFormat GetStringFormat();
        private TabColors GetTabColors(ISimpleTab tab);
        protected virtual GraphicsPath GetTabPath(Rectangle r, eTabStripAlignment align);
        protected virtual Rectangle GetTextRectangle(ISimpleTab tab);
        protected virtual SimpleTabDisplay.Line GetTopLine(Rectangle r, eTabStripAlignment align);
        public virtual void Paint(Graphics g, ISimpleTab[] tabs);
        protected virtual void PaintTab(Graphics g, ISimpleTab tab);

        protected class Line
        {
            public int X1;
            public int Y1;
            public int X2;
            public int Y2;

            public Line(int x1, int y1, int x2, int y2);
        }
    }
}

