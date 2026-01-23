namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    public class VisualUpDownButton : VisualButtonBase
    {
        private bool _MouseOverButtonUp;
        private bool _MouseOverButtonDown;
        private bool _MouseDownButtonUp;
        private bool _MouseDownButtonDown;
        private Rectangle _DownButtonRectangle = Rectangle.Empty;
        private Rectangle _UpButtonRectangle = Rectangle.Empty;
        private EventHandler UpClick;
        private EventHandler DownClick;
        private Image _UpImage;
        private Image _DownImage;
        private int _ButtonWidth = 15;
        private eUpDownButtonAutoChange _AutoChange;
        private VisualItem _AutoChangeItem;
        private bool _UpEnabled = true;
        private bool _DownEnabled = true;

        public event EventHandler DownClick
        {
            add
            {
                EventHandler downClick = this.DownClick;
                while (true)
                {
                    EventHandler comparand = downClick;
                    EventHandler handler3 = comparand + value;
                    downClick = Interlocked.CompareExchange<EventHandler>(ref this.DownClick, handler3, comparand);
                    if (ReferenceEquals(downClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler downClick = this.DownClick;
                while (true)
                {
                    EventHandler comparand = downClick;
                    EventHandler handler3 = comparand - value;
                    downClick = Interlocked.CompareExchange<EventHandler>(ref this.DownClick, handler3, comparand);
                    if (ReferenceEquals(downClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler UpClick
        {
            add
            {
                EventHandler upClick = this.UpClick;
                while (true)
                {
                    EventHandler comparand = upClick;
                    EventHandler handler3 = comparand + value;
                    upClick = Interlocked.CompareExchange<EventHandler>(ref this.UpClick, handler3, comparand);
                    if (ReferenceEquals(upClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler upClick = this.UpClick;
                while (true)
                {
                    EventHandler comparand = upClick;
                    EventHandler handler3 = comparand - value;
                    upClick = Interlocked.CompareExchange<EventHandler>(ref this.UpClick, handler3, comparand);
                    if (ReferenceEquals(upClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public VisualUpDownButton()
        {
            base.Focusable = false;
            base.ClickAutoRepeat = true;
        }

        private void DownClickFocusedInputValue()
        {
            VisualItem autoChangeItem = this.GetAutoChangeItem();
            if (autoChangeItem != null)
            {
                VisualInputGroup parent = null;
                if ((autoChangeItem.Parent is VisualInputGroup) && !((VisualInputGroup) base.Parent).IsUserInput)
                {
                    parent = (VisualInputGroup) base.Parent;
                    parent.IsUserInput = true;
                }
                if (autoChangeItem is VisualNumericInput)
                {
                    ((VisualNumericInput) autoChangeItem).DecreaseValue();
                }
                else if (autoChangeItem is VisualListInput)
                {
                    ((VisualListInput) autoChangeItem).SelectNext();
                }
                if (parent != null)
                {
                    parent.IsUserInput = false;
                }
            }
        }

        private void ExecuteClickAction()
        {
            if (this.MouseOverButtonUp)
            {
                if ((this._AutoChange != eUpDownButtonAutoChange.None) || (this._AutoChangeItem != null))
                {
                    this.UpClickFocusedInputValue();
                }
                this.OnUpClick(new EventArgs());
            }
            else if (this.MouseOverButtonDown)
            {
                if ((this._AutoChange != eUpDownButtonAutoChange.None) || (this._AutoChangeItem != null))
                {
                    this.DownClickFocusedInputValue();
                }
                this.OnDownClick(new EventArgs());
            }
        }

        private VisualItem GetAutoChangeItem()
        {
            if (this._AutoChangeItem != null)
            {
                return this._AutoChangeItem;
            }
            if ((this._AutoChange == eUpDownButtonAutoChange.None) || ((base.Parent == null) || (base.Parent == null)))
            {
                return null;
            }
            VisualGroup parent = base.Parent;
            if (this._AutoChange != eUpDownButtonAutoChange.FocusedItem)
            {
                for (int i = parent.Items.IndexOf(this); i >= 0; i--)
                {
                    VisualItem item2 = parent.Items[i];
                    if ((item2 is VisualInputBase) && item2.Visible)
                    {
                        return item2;
                    }
                }
                return null;
            }
            if (parent.FocusedItem is VisualInputGroup)
            {
                VisualInputGroup focusedItem = parent.FocusedItem as VisualInputGroup;
                while (focusedItem.FocusedItem is VisualInputGroup)
                {
                    focusedItem = focusedItem.FocusedItem as VisualInputGroup;
                }
                return focusedItem.FocusedItem;
            }
            if (!(parent.FocusedItem is VisualInputBase))
            {
                using (IEnumerator enumerator = parent.Items.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        VisualItem current = (VisualItem) enumerator.Current;
                        if ((current is VisualInputBase) && (current.Enabled && (current.Visible && current.Focusable)))
                        {
                            return current;
                        }
                    }
                }
            }
            return parent.FocusedItem;
        }

        protected Office2007ButtonItemStateColorTable GetOffice2007StateColorTableButtonDown(PaintInfo p)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                return null;
            }
            Office2007ButtonItemColorTable table2 = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.ButtonItemColors[Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground)];
            return ((!this.GetIsEnabled(p) || !this._DownEnabled) ? table2.Disabled : (!this.MouseDownButtonDown ? (!this.MouseOverButtonDown ? table2.Default : table2.MouseOver) : table2.Pressed));
        }

        protected Office2007ButtonItemStateColorTable GetOffice2007StateColorTableButtonUp(PaintInfo p)
        {
            if (!(GlobalManager.Renderer is Office2007Renderer))
            {
                return null;
            }
            Office2007ButtonItemColorTable table2 = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.ButtonItemColors[Enum.GetName(typeof(eButtonColor), eButtonColor.OrangeWithBackground)];
            return ((!this.GetIsEnabled(p) || !this._UpEnabled) ? table2.Disabled : (!this.MouseDownButtonUp ? (!this.MouseOverButtonUp ? table2.Default : table2.MouseOver) : table2.Pressed));
        }

        protected override void OnClickAutoRepeat()
        {
            this.ExecuteClickAction();
            base.OnClickAutoRepeat();
        }

        protected virtual void OnDownClick(EventArgs e)
        {
            if (this.DownClick != null)
            {
                this.DownClick(this, e);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if ((e.Button == MouseButtons.Left) && this.GetIsEnabled())
            {
                if (this.MouseOverButtonUp)
                {
                    this.MouseDownButtonUp = true;
                }
                else if (this.MouseOverButtonDown)
                {
                    this.MouseDownButtonDown = true;
                }
                this.ExecuteClickAction();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseLeave()
        {
            this.MouseOverButtonDown = false;
            this.MouseOverButtonUp = false;
            base.OnMouseLeave();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this.GetIsEnabled())
            {
                if (this._DownButtonRectangle.Contains(e.X, e.Y))
                {
                    this.MouseOverButtonDown = true;
                    this.MouseOverButtonUp = false;
                }
                else if (this._UpButtonRectangle.Contains(e.X, e.Y))
                {
                    this.MouseOverButtonUp = true;
                    this.MouseOverButtonDown = false;
                }
                else
                {
                    this.MouseOverButtonUp = false;
                    this.MouseOverButtonDown = false;
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            this.MouseDownButtonDown = false;
            this.MouseDownButtonUp = false;
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintInfo p)
        {
            Graphics graphics = p.Graphics;
            Rectangle renderBounds = base.RenderBounds;
            if ((renderBounds.Width > 0) && (renderBounds.Height > 0))
            {
                Rectangle r = new Rectangle(renderBounds.X, renderBounds.Y, renderBounds.Width, renderBounds.Height / 2);
                if (this._UpImage != null)
                {
                    graphics.DrawImage(this._UpImage, r.Location);
                }
                else
                {
                    Office2007ButtonItemStateColorTable ct = this.GetOffice2007StateColorTableButtonUp(p);
                    this.PaintButtonBackground(p, ct, r);
                    using (SolidBrush brush = new SolidBrush(ct.Text))
                    {
                        p.Graphics.FillPolygon(brush, ButtonItemPainter.GetExpandPolygon(r, ePopupSide.Top));
                    }
                }
                this._UpButtonRectangle = r;
                r = new Rectangle(renderBounds.X, r.Bottom, renderBounds.Width, renderBounds.Height - r.Height);
                if (this._DownImage != null)
                {
                    graphics.DrawImage(this._DownImage, r.Location);
                }
                else
                {
                    Office2007ButtonItemStateColorTable ct = this.GetOffice2007StateColorTableButtonDown(p);
                    this.PaintButtonBackground(p, ct, r);
                    using (SolidBrush brush2 = new SolidBrush(ct.Text))
                    {
                        p.Graphics.FillPolygon(brush2, ButtonItemPainter.GetExpandPolygon(r, ePopupSide.Bottom));
                    }
                }
                this._DownButtonRectangle = r;
                base.OnPaint(p);
            }
        }

        protected virtual void OnUpClick(EventArgs e)
        {
            if (this.UpClick != null)
            {
                this.UpClick(this, e);
            }
        }

        protected virtual void PaintButtonBackground(PaintInfo p, Office2007ButtonItemStateColorTable ct, Rectangle r)
        {
            Graphics g = p.Graphics;
            if (this.RenderBackground(p))
            {
                Office2007ButtonItemPainter.PaintBackground(g, ct, r, RoundRectangleShapeDescriptor.RectangleShape);
            }
        }

        public override void PerformLayout(PaintInfo pi)
        {
            int height = pi.AvailableSize.Height;
            if ((height % 2) != 0)
            {
                height++;
            }
            Size size = new Size(this._ButtonWidth, height);
            if ((this._UpImage != null) && (this._DownImage != null))
            {
                size.Width = Math.Max(this._UpImage.Width, this._DownImage.Width);
            }
            base.Size = size;
            base.CalculatedSize = size;
            base.PerformLayout(pi);
        }

        private bool RenderBackground(PaintInfo p) => 
            !base.RenderDefaultBackground ? ((p.MouseOver || (this.MouseDownButtonUp || (this.MouseDownButtonDown || (this.MouseOverButtonUp || this.MouseOverButtonDown)))) ? this.GetIsEnabled() : false) : true;

        private void UpClickFocusedInputValue()
        {
            VisualItem autoChangeItem = this.GetAutoChangeItem();
            if (autoChangeItem != null)
            {
                VisualInputGroup parent = null;
                if ((autoChangeItem.Parent is VisualInputGroup) && !((VisualInputGroup) base.Parent).IsUserInput)
                {
                    parent = (VisualInputGroup) base.Parent;
                    parent.IsUserInput = true;
                }
                if (autoChangeItem is VisualNumericInput)
                {
                    ((VisualNumericInput) autoChangeItem).IncreaseValue();
                }
                else if (autoChangeItem is VisualListInput)
                {
                    ((VisualListInput) autoChangeItem).SelectPrevious();
                }
                if (parent != null)
                {
                    parent.IsUserInput = false;
                }
            }
        }

        [DefaultValue((string) null)]
        public Image UpImage
        {
            get => 
                this._UpImage;
            set
            {
                if (!ReferenceEquals(this._UpImage, value))
                {
                    this._UpImage = value;
                    this.InvalidateArrange();
                }
            }
        }

        [DefaultValue((string) null)]
        public Image DownImage
        {
            get => 
                this._DownImage;
            set
            {
                if (!ReferenceEquals(this._DownImage, value))
                {
                    this._DownImage = value;
                    this.InvalidateArrange();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool MouseOverButtonUp
        {
            get => 
                this._MouseOverButtonUp;
            set
            {
                if (this._MouseOverButtonUp != value)
                {
                    this._MouseOverButtonUp = value;
                    this.InvalidateRender();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool MouseOverButtonDown
        {
            get => 
                this._MouseOverButtonDown;
            set
            {
                if (this._MouseOverButtonDown != value)
                {
                    this._MouseOverButtonDown = value;
                    this.InvalidateRender();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool MouseDownButtonDown
        {
            get => 
                this._MouseDownButtonDown;
            set
            {
                if (this._MouseDownButtonDown != value)
                {
                    this._MouseDownButtonDown = value;
                    this.InvalidateRender();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool MouseDownButtonUp
        {
            get => 
                this._MouseDownButtonUp;
            set
            {
                if (this._MouseDownButtonUp != value)
                {
                    this._MouseDownButtonUp = value;
                    this.InvalidateRender();
                }
            }
        }

        [DefaultValue(15)]
        public int ButtonWidth
        {
            get => 
                this._ButtonWidth;
            set
            {
                if (this._ButtonWidth != value)
                {
                    this._ButtonWidth = value;
                    this.InvalidateArrange();
                }
            }
        }

        [DefaultValue(0)]
        public eUpDownButtonAutoChange AutoChange
        {
            get => 
                this._AutoChange;
            set => 
                this._AutoChange = value;
        }

        [DefaultValue((string) null)]
        public VisualItem AutoChangeItem
        {
            get => 
                this._AutoChangeItem;
            set => 
                this._AutoChangeItem = value;
        }

        [DefaultValue(true)]
        public bool UpEnabled
        {
            get => 
                this._UpEnabled;
            set
            {
                if (this._UpEnabled != value)
                {
                    this._UpEnabled = value;
                    this.InvalidateRender();
                }
            }
        }

        [DefaultValue(true)]
        public bool DownEnabled
        {
            get => 
                this._DownEnabled;
            set
            {
                if (this._DownEnabled != value)
                {
                    this._DownEnabled = value;
                    this.InvalidateRender();
                }
            }
        }
    }
}

