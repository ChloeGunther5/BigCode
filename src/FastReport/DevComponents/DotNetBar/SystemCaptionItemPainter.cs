namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class SystemCaptionItemPainter
    {
        public virtual void Paint(SystemCaptionItemRendererEventArgs e)
        {
            if (e.SystemCaptionItem.IsSystemIcon)
            {
                this.PaintSystemIcon(e, e.SystemCaptionItem.GetEnabled());
            }
            else
            {
                this.PaintFormButtons(e);
            }
        }

        public virtual void PaintFormButtons(SystemCaptionItemRendererEventArgs e)
        {
        }

        public virtual void PaintSystemIcon(SystemCaptionItemRendererEventArgs e, bool isEnabled)
        {
        }
    }
}

