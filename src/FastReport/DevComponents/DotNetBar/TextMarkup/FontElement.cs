namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;
    using System.Xml;

    internal class FontElement : FontChangeElement
    {
        private Color m_ForeColor;
        private Color m_OldForeColor;
        private int m_Size;
        private bool m_RelativeSize;
        private string m_Face;
        private string m_SystemColorName;

        public FontElement();
        private Color GetColorFromName(string name);
        public override void MeasureEnd(System.Drawing.Size availableSize, MarkupDrawContext d);
        public override void ReadAttributes(XmlTextReader reader);
        public override void RenderEnd(MarkupDrawContext d);
        protected virtual void RestoreForeColor(MarkupDrawContext d);
        protected override void SetFont(MarkupDrawContext d);

        public Color ForeColor { get; set; }

        public int Size { get; set; }

        public string Face { get; set; }
    }
}

