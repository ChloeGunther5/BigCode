namespace FastReport.DevComponents.DotNetBar.ScrollBar
{
    using FastReport.DevComponents.DotNetBar.Presentation;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2007ScrollBarPainter : ScrollBarPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;
        private bool m_AppStyleScrollBar;
        private ShapeBorder m_ThumbOuterBorder;
        private ShapeBorder m_ThumbInnerBorder;
        private ShapeFill m_ThumbInnerFill;
        private ShapeFill m_ThumbSignFill;
        private Shape m_ThumbShape;
        private ShapePath m_ThumbSignShape;
        private Size m_ThumbSignSize;
        private Shape m_TrackShape;
        private ShapeBorder m_TrackOuterBorder;
        private ShapeBorder m_TrackInnerBorder;
        private ShapeFill m_TrackInnerFill;
        private Shape m_BackgroundShape;
        private ShapeBorder m_BackgroundBorder;
        private ShapeFill m_BackgroundFill;

        public Office2007ScrollBarPainter();
        private Shape GetBackgroundShape();
        private Office2007ScrollBarStateColorTable GetColorTable(eScrollBarState state);
        private Shape GetThumbShape();
        private GraphicsPath GetThumbSignPath(eScrollThumbPosition pos);
        private Shape GetTrackShape();
        public override void PaintBackground(Graphics g, Rectangle bounds, eScrollBarState state, bool horizontal, bool sideBorderOnly, bool rtl);
        public override void PaintThumb(Graphics g, Rectangle bounds, eScrollThumbPosition position, eScrollBarState state);
        public override void PaintTrackHorizontal(Graphics g, Rectangle bounds, eScrollBarState state);
        public override void PaintTrackVertical(Graphics g, Rectangle bounds, eScrollBarState state);

        public Office2007ColorTable ColorTable { get; set; }

        public bool AppStyleScrollBar { get; set; }
    }
}

