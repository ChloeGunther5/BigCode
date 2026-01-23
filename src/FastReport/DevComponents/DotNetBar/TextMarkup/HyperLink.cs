namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;
    using System.Xml;

    internal class HyperLink : MarkupElement, IActiveMarkupElement
    {
        private Color m_ForeColor = Color.Empty;
        private Color m_OldForeColor = Color.Empty;
        private string m_HRef = "";
        private string m_Name = "";
        private Cursor m_OldCursor;
        private bool m_IsMouseOver;
        private bool m_Visited;

        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
        }

        public void Click(Control parent)
        {
            this.m_Visited = true;
            if (MarkupSettings.VisitedHyperlink.IsChanged)
            {
                this.InvalidateElements(parent);
            }
        }

        private Color GetColorFromName(string name) => 
            Color.FromName(name);

        private HyperlinkStyle GetHyperlinkStyle() => 
            (!this.m_IsMouseOver || !MarkupSettings.MouseOverHyperlink.IsChanged) ? ((!this.m_Visited || !MarkupSettings.VisitedHyperlink.IsChanged) ? MarkupSettings.NormalHyperlink : MarkupSettings.VisitedHyperlink) : MarkupSettings.MouseOverHyperlink;

        public bool HitTest(int x, int y)
        {
            if (this.Parent == null)
            {
                return false;
            }
            MarkupElementCollection elements = this.Parent.Elements;
            int num2 = elements.IndexOf(this) + 1;
            while (true)
            {
                if (num2 < elements.Count)
                {
                    MarkupElement element = elements[num2];
                    if (!(element is EndMarkupElement) || !ReferenceEquals(((EndMarkupElement) element).StartElement, this))
                    {
                        if (elements[num2].RenderBounds.Contains(x, y))
                        {
                            return true;
                        }
                        num2++;
                        continue;
                    }
                }
                return false;
            }
        }

        private void InvalidateElements(Control parent)
        {
            if (this.Parent != null)
            {
                MarkupElementCollection elements = this.Parent.Elements;
                for (int i = elements.IndexOf(this) + 1; i < elements.Count; i++)
                {
                    MarkupElement element = elements[i];
                    if (element.Visible)
                    {
                        if ((element is EndMarkupElement) && ReferenceEquals(((EndMarkupElement) element).StartElement, this))
                        {
                            return;
                        }
                        parent.Invalidate(element.RenderBounds);
                    }
                }
            }
        }

        public override void Measure(Size availableSize, MarkupDrawContext d)
        {
            base.Bounds = Rectangle.Empty;
            this.SetForeColor(d);
        }

        public override void MeasureEnd(Size availableSize, MarkupDrawContext d)
        {
            this.RestoreForeColor(d);
            base.MeasureEnd(availableSize, d);
        }

        public void MouseDown(Control parent, MouseEventArgs e)
        {
        }

        public void MouseEnter(Control parent)
        {
            this.m_OldCursor = parent.Cursor;
            parent.Cursor = Cursors.Hand;
            this.m_IsMouseOver = true;
            if (MarkupSettings.MouseOverHyperlink.IsChanged)
            {
                this.InvalidateElements(parent);
            }
        }

        public void MouseLeave(Control parent)
        {
            if ((this.m_OldCursor != null) && (parent != null))
            {
                parent.Cursor = this.m_OldCursor;
            }
            this.m_OldCursor = null;
            this.m_IsMouseOver = false;
            if (MarkupSettings.MouseOverHyperlink.IsChanged)
            {
                this.InvalidateElements(parent);
            }
        }

        public void MouseUp(Control parent, MouseEventArgs e)
        {
        }

        public override void ReadAttributes(XmlTextReader reader)
        {
            for (int i = 0; i < reader.AttributeCount; i++)
            {
                reader.MoveToAttribute(i);
                if (reader.Name.ToLower() == "href")
                {
                    this.m_HRef = reader.Value;
                }
                else if (reader.Name.ToLower() == "name")
                {
                    this.m_Name = reader.Value;
                }
                else if (reader.Name.ToLower() == "color")
                {
                    try
                    {
                        string name = reader.Value;
                        if (!name.StartsWith("#"))
                        {
                            this.m_ForeColor = this.GetColorFromName(name);
                        }
                        else if (name.Length == 7)
                        {
                            this.m_ForeColor = ColorScheme.GetColor(name.Substring(1));
                        }
                    }
                    catch
                    {
                        this.m_ForeColor = Color.Empty;
                    }
                }
            }
        }

        public override void Render(MarkupDrawContext d)
        {
            d.HyperLink = true;
            d.HyperlinkStyle = this.GetHyperlinkStyle();
            if (!d.HyperlinkStyle.BackColor.IsEmpty)
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    MarkupElementCollection elements = this.Parent.Elements;
                    for (int i = elements.IndexOf(this) + 1; i < elements.Count; i++)
                    {
                        MarkupElement element = elements[i];
                        if (element.Visible)
                        {
                            if ((element is EndMarkupElement) && ReferenceEquals(((EndMarkupElement) element).StartElement, this))
                            {
                                break;
                            }
                            path.AddRectangle(element.RenderBounds);
                        }
                    }
                    using (SolidBrush brush = new SolidBrush(d.HyperlinkStyle.BackColor))
                    {
                        d.Graphics.FillPath(brush, path);
                    }
                }
            }
            this.SetForeColor(d);
        }

        public override void RenderEnd(MarkupDrawContext d)
        {
            this.RestoreForeColor(d);
            d.HyperLink = false;
            d.HyperlinkStyle = null;
            base.RenderEnd(d);
        }

        protected virtual void RestoreForeColor(MarkupDrawContext d)
        {
            if (d != null)
            {
                if (!this.m_OldForeColor.IsEmpty)
                {
                    d.CurrentForeColor = this.m_OldForeColor;
                }
                this.m_OldForeColor = Color.Empty;
            }
        }

        protected virtual void SetForeColor(MarkupDrawContext d)
        {
            Color empty = Color.Empty;
            HyperlinkStyle hyperlinkStyle = this.GetHyperlinkStyle();
            if ((hyperlinkStyle != null) && !hyperlinkStyle.TextColor.IsEmpty)
            {
                empty = hyperlinkStyle.TextColor;
            }
            if (!this.m_ForeColor.IsEmpty)
            {
                empty = this.m_ForeColor;
            }
            if (!empty.IsEmpty)
            {
                this.m_OldForeColor = d.CurrentForeColor;
                d.CurrentForeColor = empty;
            }
        }

        public Color ForeColor
        {
            get => 
                this.m_ForeColor;
            set => 
                this.m_ForeColor = value;
        }

        public string HRef
        {
            get => 
                this.m_HRef;
            set => 
                this.m_HRef = value;
        }

        public string Name
        {
            get => 
                this.m_Name;
            set => 
                this.m_Name = value;
        }
    }
}

