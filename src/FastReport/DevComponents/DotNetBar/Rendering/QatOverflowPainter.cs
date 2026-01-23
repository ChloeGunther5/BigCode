namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal abstract class QatOverflowPainter
    {
        protected QatOverflowPainter()
        {
        }

        public abstract void Paint(QatOverflowItemRendererEventArgs e);
    }
}

