namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;
    using System.Xml;

    internal class SymbolElement : MarkupElement
    {
        private Size _DefaultSize;
        private SymbolElement.eSymbol _Symbol;

        public SymbolElement();
        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d);
        public override void Measure(Size availableSize, MarkupDrawContext d);
        public override void ReadAttributes(XmlTextReader reader);
        public override void Render(MarkupDrawContext d);

        public override bool CanStartNewLine { get; }

        private enum eSymbol
        {
            public const SymbolElement.eSymbol XInCircle = SymbolElement.eSymbol.XInCircle;
        }
    }
}

