namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;

    public static class MarkupSettings
    {
        private static HyperlinkStyle _NormalHyperlink = new HyperlinkStyle(Color.Blue, eHyperlinkUnderlineStyle.SolidLine);
        private static HyperlinkStyle _MouseOverHyperlink = new HyperlinkStyle();
        private static HyperlinkStyle _VisitedHyperlink = new HyperlinkStyle();
        private static ResolveImageEventHandler ResolveImage;

        public static event ResolveImageEventHandler ResolveImage
        {
            add
            {
                ResolveImageEventHandler resolveImage = ResolveImage;
                while (true)
                {
                    ResolveImageEventHandler comparand = resolveImage;
                    ResolveImageEventHandler handler3 = comparand + value;
                    resolveImage = Interlocked.CompareExchange<ResolveImageEventHandler>(ref ResolveImage, handler3, comparand);
                    if (ReferenceEquals(resolveImage, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ResolveImageEventHandler resolveImage = ResolveImage;
                while (true)
                {
                    ResolveImageEventHandler comparand = resolveImage;
                    ResolveImageEventHandler handler3 = comparand - value;
                    resolveImage = Interlocked.CompareExchange<ResolveImageEventHandler>(ref ResolveImage, handler3, comparand);
                    if (ReferenceEquals(resolveImage, comparand))
                    {
                        return;
                    }
                }
            }
        }

        internal static void InvokeResolveImage(ResolveImageEventArgs e)
        {
            if (ResolveImage != null)
            {
                ResolveImage(null, e);
            }
        }

        public static HyperlinkStyle NormalHyperlink =>
            _NormalHyperlink;

        public static HyperlinkStyle MouseOverHyperlink =>
            _MouseOverHyperlink;

        public static HyperlinkStyle VisitedHyperlink =>
            _VisitedHyperlink;

        public delegate void ResolveImageEventHandler(object sender, ResolveImageEventArgs e);
    }
}

