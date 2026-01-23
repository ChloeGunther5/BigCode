namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal abstract class FormCaptionPainter
    {
        protected FormCaptionPainter()
        {
        }

        public abstract void PaintCaptionBackground(FormCaptionRendererEventArgs e);
    }
}

