namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Windows.Forms;

    internal class TextElement : MarkupElement
    {
        private static bool PadText;
        private string m_Text = "";
        private bool m_TrailingSpace;
        private bool m_EnablePrefixHandling = true;

        static TextElement()
        {
            if (Application.CurrentCulture.TwoLetterISOLanguageName == "ja")
            {
                PadText = true;
            }
        }

        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
        }

        public override unsafe void Measure(Size availableSize, MarkupDrawContext d)
        {
            if (BarUtilities.UseTextRenderer)
            {
                eTextFormat noPadding = eTextFormat.NoPadding;
                if (!d.HotKeyPrefixVisible || this.m_EnablePrefixHandling)
                {
                    noPadding |= eTextFormat.HidePrefix;
                }
                Size empty = Size.Empty;
                if (!this.m_TrailingSpace)
                {
                    empty = Size.Ceiling((SizeF) TextDrawing.MeasureString(d.Graphics, this.m_Text, d.CurrentFont, 0, noPadding));
                }
                else if (!d.CurrentFont.Italic)
                {
                    empty = Size.Ceiling((SizeF) TextDrawing.MeasureString(d.Graphics, this.m_Text + ((!BarFunctions.IsVista || (this.m_Text.Length <= 0)) ? "||" : "|"), d.CurrentFont, 0, noPadding));
                }
                else
                {
                    empty = Size.Ceiling((SizeF) TextDrawing.MeasureString(d.Graphics, this.m_Text, d.CurrentFont, 0, noPadding));
                    Size* sizePtr1 = &empty;
                    sizePtr1.Width += (int) (d.Graphics.MeasureString("||", d.CurrentFont).Width / 4f);
                }
                if (PadText)
                {
                    Size* sizePtr2 = &empty;
                    sizePtr2.Width += BarUtilities.TextMarkupCultureSpecificPadding;
                    Size* sizePtr3 = &empty;
                    sizePtr3.Height += BarUtilities.TextMarkupCultureSpecificPadding;
                }
                base.Bounds = new Rectangle(Point.Empty, empty);
            }
            else
            {
                using (StringFormat format2 = new StringFormat(StringFormat.GenericTypographic))
                {
                    format2.FormatFlags = StringFormatFlags.NoWrap;
                    format2.HotkeyPrefix = (d.HotKeyPrefixVisible || !this.m_EnablePrefixHandling) ? HotkeyPrefix.Show : HotkeyPrefix.Hide;
                    if (!this.m_TrailingSpace)
                    {
                        Size size = Size.Ceiling(d.Graphics.MeasureString(this.m_Text, d.CurrentFont, 0, format2));
                        if (PadText)
                        {
                            Size* sizePtr9 = &size;
                            sizePtr9.Width += BarUtilities.TextMarkupCultureSpecificPadding;
                            Size* sizePtr10 = &size;
                            sizePtr10.Height += BarUtilities.TextMarkupCultureSpecificPadding;
                        }
                        base.Bounds = new Rectangle(Point.Empty, size);
                    }
                    else if (!d.CurrentFont.Italic)
                    {
                        Size size = Size.Ceiling(d.Graphics.MeasureString(this.m_Text + "|", d.CurrentFont, 0, format2));
                        if (PadText)
                        {
                            Size* sizePtr7 = &size;
                            sizePtr7.Width += BarUtilities.TextMarkupCultureSpecificPadding;
                            Size* sizePtr8 = &size;
                            sizePtr8.Height += BarUtilities.TextMarkupCultureSpecificPadding;
                        }
                        base.Bounds = new Rectangle(Point.Empty, size);
                    }
                    else
                    {
                        Size size = Size.Ceiling(d.Graphics.MeasureString(this.m_Text, d.CurrentFont, 0, format2));
                        Size* sizePtr4 = &size;
                        sizePtr4.Width += (int) (d.Graphics.MeasureString("|", d.CurrentFont).Width / 4f);
                        if (PadText)
                        {
                            Size* sizePtr5 = &size;
                            sizePtr5.Width += BarUtilities.TextMarkupCultureSpecificPadding;
                            Size* sizePtr6 = &size;
                            sizePtr6.Height += BarUtilities.TextMarkupCultureSpecificPadding;
                        }
                        base.Bounds = new Rectangle(Point.Empty, size);
                    }
                }
            }
            this.IsSizeValid = true;
        }

        public override unsafe void Render(MarkupDrawContext d)
        {
            Rectangle bounds = base.Bounds;
            bounds.Offset(d.Offset);
            if (d.ClipRectangle.IsEmpty || bounds.IntersectsWith(d.ClipRectangle))
            {
                Graphics g = d.Graphics;
                if (BarUtilities.UseTextRenderer)
                {
                    eTextFormat format = eTextFormat.NoPadding | eTextFormat.NoClipping;
                    if (d.RightToLeft)
                    {
                        format |= eTextFormat.RightToLeft;
                    }
                    if (!d.HotKeyPrefixVisible)
                    {
                        format |= eTextFormat.HidePrefix;
                    }
                    if (!d.ClipRectangle.IsEmpty && (bounds.Right > d.ClipRectangle.Right))
                    {
                        format |= eTextFormat.EndEllipsis;
                        Rectangle* rectanglePtr1 = &bounds;
                        rectanglePtr1.Width -= bounds.Right - d.ClipRectangle.Right;
                    }
                    TextDrawing.DrawString(g, this.m_Text, d.CurrentFont, d.CurrentForeColor, bounds, format);
                }
                else
                {
                    using (StringFormat format2 = new StringFormat(StringFormat.GenericTypographic))
                    {
                        format2.FormatFlags |= StringFormatFlags.NoWrap;
                        if (d.RightToLeft)
                        {
                            format2.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
                        }
                        format2.HotkeyPrefix = !d.HotKeyPrefixVisible ? HotkeyPrefix.Hide : HotkeyPrefix.Show;
                        if (!d.ClipRectangle.IsEmpty && (bounds.Right > d.ClipRectangle.Right))
                        {
                            format2.Trimming = StringTrimming.EllipsisCharacter;
                            Rectangle* rectanglePtr2 = &bounds;
                            rectanglePtr2.Width -= bounds.Right - d.ClipRectangle.Right;
                        }
                        using (SolidBrush brush = new SolidBrush(d.CurrentForeColor))
                        {
                            g.DrawString(this.m_Text, d.CurrentFont, brush, bounds, format2);
                        }
                    }
                }
                if (d.StrikeOut)
                {
                    float num = ((d.CurrentFont.FontFamily.GetCellDescent(d.CurrentFont.Style) * d.CurrentFont.Size) / ((float) d.CurrentFont.FontFamily.GetEmHeight(d.CurrentFont.Style))) + 1f;
                    using (Pen pen = new Pen(d.CurrentForeColor, 1f))
                    {
                        g.SmoothingMode = SmoothingMode.Default;
                        float num2 = bounds.Top + ((bounds.Height + num) / 2f);
                        g.DrawLine(pen, (float) bounds.X, num2, (float) (bounds.Right - 1), num2);
                        g.SmoothingMode = g.SmoothingMode;
                    }
                }
                if ((d.HyperLink && ((d.HyperlinkStyle == null) || (d.HyperlinkStyle.UnderlineStyle != eHyperlinkUnderlineStyle.None))) || d.Underline)
                {
                    float num3 = (d.CurrentFont.FontFamily.GetCellDescent(d.CurrentFont.Style) * d.CurrentFont.Size) / ((float) d.CurrentFont.FontFamily.GetEmHeight(d.CurrentFont.Style));
                    using (Pen pen2 = new Pen(d.CurrentForeColor, 1f))
                    {
                        if (d.HyperLink && ((d.HyperlinkStyle != null) && (d.HyperlinkStyle.UnderlineStyle == eHyperlinkUnderlineStyle.DashedLine)))
                        {
                            pen2.DashStyle = DashStyle.Dash;
                        }
                        num3--;
                        g.SmoothingMode = SmoothingMode.Default;
                        g.DrawLine(pen2, (float) bounds.X, bounds.Bottom - num3, (float) (bounds.Right - 1), bounds.Bottom - num3);
                        g.SmoothingMode = g.SmoothingMode;
                    }
                }
                base.RenderBounds = bounds;
            }
        }

        public string Text
        {
            get => 
                this.m_Text;
            set
            {
                this.m_Text = value;
                this.IsSizeValid = false;
            }
        }

        public bool TrailingSpace
        {
            get => 
                this.m_TrailingSpace;
            set
            {
                this.m_TrailingSpace = value;
                this.IsSizeValid = false;
            }
        }

        public bool EnablePrefixHandling
        {
            get => 
                this.m_EnablePrefixHandling;
            set => 
                this.m_EnablePrefixHandling = value;
        }
    }
}

