namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal abstract class ProgressBarItemPainter
    {
        protected ProgressBarItemPainter()
        {
        }

        public abstract void Paint(ProgressBarItemRenderEventArgs e);
    }
}

