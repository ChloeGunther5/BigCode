namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Threading;
    using System.Windows.Forms;

    internal class BodyElement : ContainerElement
    {
        private MarkupElementCollection m_ActiveElements = new MarkupElementCollection(null);
        private IActiveMarkupElement m_MouseOverElement;
        internal bool HasExpandElement;
        internal string PlainText = "";
        private EventHandler HyperLinkClick;

        public event EventHandler HyperLinkClick
        {
            add
            {
                EventHandler hyperLinkClick = this.HyperLinkClick;
                while (true)
                {
                    EventHandler comparand = hyperLinkClick;
                    EventHandler handler3 = comparand + value;
                    hyperLinkClick = Interlocked.CompareExchange<EventHandler>(ref this.HyperLinkClick, handler3, comparand);
                    if (ReferenceEquals(hyperLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler hyperLinkClick = this.HyperLinkClick;
                while (true)
                {
                    EventHandler comparand = hyperLinkClick;
                    EventHandler handler3 = comparand - value;
                    hyperLinkClick = Interlocked.CompareExchange<EventHandler>(ref this.HyperLinkClick, handler3, comparand);
                    if (ReferenceEquals(hyperLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public void Click(Control parent)
        {
            if (this.m_MouseOverElement != null)
            {
                this.m_MouseOverElement.Click(parent);
                if ((this.m_MouseOverElement is HyperLink) && (this.HyperLinkClick != null))
                {
                    this.HyperLinkClick(this.m_MouseOverElement, new EventArgs());
                }
            }
        }

        public void MouseDown(Control parent, MouseEventArgs e)
        {
            if (this.m_MouseOverElement != null)
            {
                this.m_MouseOverElement.MouseDown(parent, e);
            }
        }

        public void MouseLeave(Control parent)
        {
            if (this.m_MouseOverElement != null)
            {
                this.m_MouseOverElement.MouseLeave(parent);
            }
            this.m_MouseOverElement = null;
        }

        public void MouseMove(Control parent, MouseEventArgs e)
        {
            if ((this.m_MouseOverElement == null) || !this.m_MouseOverElement.HitTest(e.X, e.Y))
            {
                if (this.m_MouseOverElement != null)
                {
                    this.m_MouseOverElement.MouseLeave(parent);
                }
                this.m_MouseOverElement = null;
                foreach (IActiveMarkupElement element in this.m_ActiveElements)
                {
                    if (element.HitTest(e.X, e.Y))
                    {
                        this.m_MouseOverElement = element;
                        this.m_MouseOverElement.MouseEnter(parent);
                    }
                }
            }
        }

        public void MouseUp(Control parent, MouseEventArgs e)
        {
            if (this.m_MouseOverElement != null)
            {
                this.m_MouseOverElement.MouseUp(parent, e);
            }
        }

        public MarkupElementCollection ActiveElements =>
            this.m_ActiveElements;
    }
}

