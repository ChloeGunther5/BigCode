namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal abstract class RibbonTabGroupPainter
    {
        protected RibbonTabGroupPainter()
        {
        }

        public abstract void PaintTabGroup(RibbonTabGroupRendererEventArgs e);
    }
}

