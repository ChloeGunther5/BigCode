namespace FastReport.DevComponents.DotNetBar.ColorPickers
{
    using System;
    using System.Drawing;

    internal class CombCell
    {
        private const float Tan30 = 0.5773503f;
        private System.Drawing.Color m_Color;
        private Point[] m_HexagonPoints;
        private bool m_MouseOver;
        private bool m_Selected;
        private Rectangle m_Bounds;

        public CombCell();
        public void Draw(Graphics g);
        public void Draw(Graphics g, System.Drawing.Color c);
        public void SetPosition(float x, float y, int nWidth);

        public System.Drawing.Color Color { get; set; }

        public Rectangle Bounds { get; }

        public bool MouseOver { get; set; }

        public bool Selected { get; set; }
    }
}

