namespace FastReport.Controls
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.Design;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.VSDesign.PageControlDesigner, FastReport.VSDesign, Version=1.0.0.0, Culture=neutral, PublicKeyToken=db7e5ce63278458c, processorArchitecture=MSIL")]
    public class PageControl : ContainerControl
    {
        private int UNbIQU1SsqV;
        private int dIlIQ9W45FO = 0x23;
        private int EM7IQGuIlvU;
        private int CBYIQ3kRQWv = -1;
        private EventHandler vJTIQW2JWyr;

        [Category("Action"), Description("Occurs when page is selected.")]
        public event EventHandler PageSelected
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.vJTIQW2JWyr;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.vJTIQW2JWyr, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.vJTIQW2JWyr;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.vJTIQW2JWyr, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PageControl()
        {
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetTabAt(Point pt)
        {
            for (int i = 0; i < base.Controls.Count; i++)
            {
                int x = 2;
                System.Windows.Forms.Padding padding = this.Padding;
                int width = (padding.Left - x) - 1;
                int selectorTabHeight = this.SelectorTabHeight;
                int y = 2 + (i * selectorTabHeight);
                if (i == this.ActivePageIndex)
                {
                    x -= 2;
                    y -= 2;
                    selectorTabHeight += 4;
                    width += 4;
                }
                if (new Rectangle(x, y, width, selectorTabHeight).Contains(pt))
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.HighlightPageIndex = -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            this.HighlightPageIndex = this.GetTabAt(e.Location);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            int tabAt = this.GetTabAt(e.Location);
            if (tabAt != -1)
            {
                this.ActivePageIndex = tabAt;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            if (this.SelectorWidth > 0)
            {
                graphics.DrawRectangle(SystemPens.ControlDark, new Rectangle(this.Padding.Left - 1, 0, base.Width - this.Padding.Left, base.Height - 1));
                int num = 0;
                while (true)
                {
                    if (num >= base.Controls.Count)
                    {
                        this.RrmIQjs6ib6(graphics, this.ActivePageIndex);
                        break;
                    }
                    if (num != this.ActivePageIndex)
                    {
                        this.RrmIQjs6ib6(graphics, num);
                    }
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QI4IQEpeM9w()
        {
            if (this.vJTIQW2JWyr != null)
            {
                this.vJTIQW2JWyr(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RrmIQjs6ib6(Graphics  , int  )
        {
            if (  != -1)
            {
                bool flag =   == this.ActivePageIndex;
                bool flag2 =   == this.HighlightPageIndex;
                int x = 2;
                int width = (this.Padding.Left - x) - 1;
                int selectorTabHeight = this.SelectorTabHeight;
                int y = 2 + (  * selectorTabHeight);
                if (flag)
                {
                    x -= 2;
                    y -= 2;
                    selectorTabHeight += 4;
                    width += 4;
                }
                Point[] points = new Point[] { new Point(x + 2, y), new Point(x + width, y), new Point(x + width, y + selectorTabHeight), new Point(x + 2, y + selectorTabHeight), new Point(x, (y + selectorTabHeight) - 2), new Point(x, y + 2), new Point(x + 2, y) };
                Brush brush = null;
                brush = !flag ? ((Brush) new LinearGradientBrush(new Rectangle(x, y, width, selectorTabHeight), SystemColors.Window, SystemColors.Control, 0f)) : ((Brush) new SolidBrush(SystemColors.Window));
                 .FillPolygon(brush, points);
                 .DrawPolygon(SystemPens.ControlDark, points);
                Pen window = SystemPens.Window;
                if (flag || flag2)
                {
                    window = Pens.Orange;
                }
                 .DrawLine(window, (int) (x + 1), (int) (y + 2), (int) (x + 1), (int) ((y + selectorTabHeight) - 2));
                 .DrawLine(window, (int) (x + 2), (int) (y + 1), (int) (x + 2), (int) ((y + selectorTabHeight) - 1));
                 .DrawLine(window, (int) (x + 3), (int) (y + 1), (int) (x + 3), (int) ((y + selectorTabHeight) - 1));
                Font font = new Font(this.Font, flag ? FontStyle.Bold : FontStyle.Regular);
                TextRenderer.DrawText( , base.Controls[ ].Text, font, new Rectangle(x + 12, y, flag ? (width - 0x10) : (width - 0x18), selectorTabHeight), SystemColors.ControlText, TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter);
                brush.Dispose();
                brush = null;
                font.Dispose();
                font = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SelectNextPage()
        {
            if (this.ActivePageIndex < (this.Pages.Count - 1))
            {
                this.ActivePageIndex++;
            }
            else
            {
                this.ActivePageIndex = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SelectPrevPage()
        {
            if (this.ActivePageIndex > 0)
            {
                this.ActivePageIndex--;
            }
            else
            {
                this.ActivePageIndex = this.Pages.Count - 1;
            }
        }

        [Category("Appearance"), DefaultValue(false), Description("The width of selector area. Set to 0 if you don't want the selector.")]
        public int SelectorWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UNbIQU1SsqV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.UNbIQU1SsqV = value;
                int top = (this.UNbIQU1SsqV > 0) ? 1 : 0;
                this.Padding = new System.Windows.Forms.Padding(this.UNbIQU1SsqV, top, top, top);
                this.Refresh();
            }
        }

        [DefaultValue(0x23), Description("The height of selector tab."), Category("Appearance")]
        public int SelectorTabHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dIlIQ9W45FO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.dIlIQ9W45FO = value;
                this.Refresh();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.Padding Padding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Padding;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Padding = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Panel ActivePage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Controls[this.ActivePageIndex] as Panel;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ActivePageIndex = base.Controls.IndexOf(value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int ActivePageIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (base.Controls.Count == 0) ? -1 : this.EM7IQGuIlvU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value >= base.Controls.Count)
                {
                    value = base.Controls.Count - 1;
                }
                if (value <= 0)
                {
                    value = 0;
                }
                this.EM7IQGuIlvU = value;
                base.SuspendLayout();
                foreach (Control control in base.Controls)
                {
                    control.Visible = true;
                }
                for (int i = 0; i < base.Controls.Count; i++)
                {
                    Control control2 = base.Controls[i];
                    control2.Visible = i == this.EM7IQGuIlvU;
                    if (base.DesignMode && control2.Visible)
                    {
                        ISelectionService service = (ISelectionService) this.GetService(typeof(ISelectionService));
                        if (service != null)
                        {
                            service.SetSelectedComponents(new Control[] { control2 });
                        }
                    }
                }
                base.ResumeLayout();
                this.Refresh();
                this.QI4IQEpeM9w();
            }
        }

        public int HighlightPageIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CBYIQ3kRQWv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.CBYIQ3kRQWv != value)
                {
                    this.CBYIQ3kRQWv = value;
                    this.Refresh();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Control.ControlCollection Pages =>
            base.Controls;
    }
}

