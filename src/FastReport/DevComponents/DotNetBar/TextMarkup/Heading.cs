namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    internal class Heading : ContainerElement
    {
        private int m_Level;
        private Font m_OldFont;

        public Heading();
        public Heading(int level);
        public override void Measure(Size availableSize, MarkupDrawContext d);
        public override void Render(MarkupDrawContext d);
        protected virtual void SetFont(MarkupDrawContext d);

        public int Level { get; set; }
    }
}

