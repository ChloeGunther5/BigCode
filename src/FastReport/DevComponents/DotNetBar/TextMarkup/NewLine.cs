namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    internal class NewLine : MarkupElement
    {
        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d);
        public override void Measure(Size availableSize, MarkupDrawContext d);
        public override void Render(MarkupDrawContext d);

        public override bool IsSizeValid { get; set; }

        public override bool IsNewLineAfterElement { get; }
    }
}

