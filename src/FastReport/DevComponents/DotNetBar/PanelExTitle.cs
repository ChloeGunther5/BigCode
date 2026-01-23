namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    [EditorBrowsable(EditorBrowsableState.Never), ToolboxItem(false)]
    public class PanelExTitle : PanelEx
    {
        private ItemContainer m_ItemContainer;
        private ButtonItem m_ExpandChangeButton = new ButtonItem("close");
        private int m_ButtonMargin = 3;
        private eTitleButtonAlignment m_ButtonAlignment = eTitleButtonAlignment.Right;
        private bool m_DrawText = true;
        private EventHandler ExpandedClick;

        public event EventHandler ExpandedClick
        {
            add
            {
                EventHandler expandedClick = this.ExpandedClick;
                while (true)
                {
                    EventHandler comparand = expandedClick;
                    EventHandler handler3 = comparand + value;
                    expandedClick = Interlocked.CompareExchange<EventHandler>(ref this.ExpandedClick, handler3, comparand);
                    if (ReferenceEquals(expandedClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler expandedClick = this.ExpandedClick;
                while (true)
                {
                    EventHandler comparand = expandedClick;
                    EventHandler handler3 = comparand - value;
                    expandedClick = Interlocked.CompareExchange<EventHandler>(ref this.ExpandedClick, handler3, comparand);
                    if (ReferenceEquals(expandedClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PanelExTitle()
        {
            this.m_ExpandChangeButton.Style = eDotNetBarStyle.Office2003;
            this.m_ExpandChangeButton.Image = BarFunctions.LoadBitmap("SystemImages.CollapseTitle.png");
            this.m_ExpandChangeButton.Displayed = true;
            this.m_ExpandChangeButton.Click += new EventHandler(this.m_ExpandChangeButton_Click);
            this.m_ItemContainer = new ItemContainer();
            this.m_ItemContainer.ContainerControl = this;
            this.m_ItemContainer.Style = eDotNetBarStyle.Office2003;
            this.m_ItemContainer.SubItems.Add(this.m_ExpandChangeButton);
            base.MarkupUsesStyleAlignment = true;
        }

        protected virtual void InvokeExpandedClick(EventArgs e)
        {
            if (this.ExpandedClick != null)
            {
                this.ExpandedClick(this, e);
            }
        }

        private void m_ExpandChangeButton_Click(object sender, EventArgs e)
        {
            this.InvokeExpandedClick(e);
        }

        protected override void OnClick(EventArgs e)
        {
            Point point = base.PointToClient(Control.MousePosition);
            this.m_ItemContainer.InternalClick(Control.MouseButtons, new Point(point.X, point.Y));
            base.OnClick(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.UpdateButtonPosition();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            this.m_ItemContainer.InternalMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.m_ItemContainer.InternalMouseEnter();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.m_ItemContainer.InternalMouseLeave();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            this.m_ItemContainer.InternalMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            this.m_ItemContainer.InternalMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            ItemPaintArgs p = new ItemPaintArgs(null, this, e.Graphics, base.ColorScheme);
            this.m_ItemContainer.Paint(p);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (BarFunctions.IsHandleValid(this))
            {
                this.UpdateButtonPosition();
            }
        }

        protected override unsafe void RefreshTextClientRectangle()
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Width -= this.m_ItemContainer.WidthInternal + this.m_ButtonMargin;
            if (this.m_ButtonAlignment == eTitleButtonAlignment.Left)
            {
                Rectangle* rectanglePtr2 = &displayRectangle;
                rectanglePtr2.X += this.m_ItemContainer.WidthInternal + this.m_ButtonMargin;
            }
            if (!this.m_DrawText)
            {
                displayRectangle.Width = 0;
            }
            base.ClientTextRectangle = displayRectangle;
            this.ResizeMarkup();
        }

        public void UpdateButtonPosition()
        {
            this.m_ExpandChangeButton.FixedSize = Size.Empty;
            this.m_ItemContainer.NeedRecalcSize = true;
            this.m_ItemContainer.RecalcSize();
            if ((this.m_ItemContainer.HeightInternal >= base.Height) && (base.Height > 8))
            {
                this.m_ExpandChangeButton.FixedSize = new Size(base.Height - 2, base.Height - 2);
                this.m_ItemContainer.RecalcSize();
            }
            if (this.m_ButtonAlignment == eTitleButtonAlignment.Right)
            {
                this.m_ItemContainer.LeftInternal = (base.Width - this.m_ItemContainer.WidthInternal) - this.m_ButtonMargin;
                this.m_ItemContainer.TopInternal = (base.Height - this.m_ItemContainer.HeightInternal) / 2;
            }
            else
            {
                this.m_ItemContainer.LeftInternal = this.m_ButtonMargin;
                this.m_ItemContainer.TopInternal = (base.Height - this.m_ItemContainer.HeightInternal) / 2;
            }
            this.m_ItemContainer.RecalcSize();
            this.m_ItemContainer.Displayed = true;
            this.RefreshTextClientRectangle();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ButtonItem ExpandChangeButton =>
            this.m_ExpandChangeButton;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DrawText
        {
            get => 
                this.m_DrawText;
            set => 
                this.m_DrawText = value;
        }

        [Description("Indicates whether expand button is visible or not."), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Category("Expand Button")]
        public bool ExpandButtonVisible
        {
            get => 
                this.m_ExpandChangeButton.Visible;
            set
            {
                this.m_ExpandChangeButton.Visible = value;
                this.UpdateButtonPosition();
                base.Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(1), Category("Expand Button"), Description("Indicates the alignment of button.")]
        public eTitleButtonAlignment ButtonAlignment
        {
            get => 
                this.m_ButtonAlignment;
            set
            {
                this.m_ButtonAlignment = value;
                this.UpdateButtonPosition();
                base.Invalidate();
            }
        }

        [Browsable(true), DefaultValue(true), Description("Indicates whether text markup if it occupies less space than control provides uses the Style Alignment and LineAlignment properties to align the markup inside of the control."), Category("Appearance")]
        public override bool MarkupUsesStyleAlignment
        {
            get => 
                base.MarkupUsesStyleAlignment;
            set => 
                base.MarkupUsesStyleAlignment = value;
        }
    }
}

