namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class CrumbBarItemViewPainter : IOffice2007Painter
    {
        private Office2007ColorTable _ColorTable;

        private GraphicsPath GetExpandPath(ButtonItem item, Rectangle expandRect);
        protected virtual Rectangle GetTextRectangle(ButtonItem button);
        public void Paint(ButtonItem item, ItemPaintArgs pa);
        public void Paint(ButtonItem item, ItemPaintArgs pa, CrumbBarItemViewColorTable itemColorTable);
        private static void PaintBackground(ButtonItem item, Graphics g, CrumbBarItemViewStateColorTable stateTable, CrumbBarItemViewStateColorTable stateTable2, bool isPressed, ref Rectangle rect, ref Rectangle expandRect);
        public void PaintOverflowButton(ButtonItem item, ItemPaintArgs pa);
        public void PaintOverflowButton(ButtonItem item, ItemPaintArgs pa, CrumbBarItemViewColorTable itemColorTable);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

