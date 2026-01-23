namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal abstract class QatCustomizeItemPainter
    {
        protected QatCustomizeItemPainter()
        {
        }

        public abstract void Paint(QatCustomizeItemRendererEventArgs e);
    }
}

