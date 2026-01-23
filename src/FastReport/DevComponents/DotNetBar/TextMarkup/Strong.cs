namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    internal class Strong : FontChangeElement
    {
        protected override void SetFont(MarkupDrawContext d)
        {
            Font currentFont = d.CurrentFont;
            FontStyle style = d.CurrentFont.Style | FontStyle.Bold;
            if (!currentFont.Bold && currentFont.FontFamily.IsStyleAvailable(style))
            {
                d.CurrentFont = new Font(d.CurrentFont, style);
            }
            else
            {
                currentFont = null;
            }
            if (currentFont != null)
            {
                base.m_OldFont = currentFont;
            }
            base.SetFont(d);
        }
    }
}

