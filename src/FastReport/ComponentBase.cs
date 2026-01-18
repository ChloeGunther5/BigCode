namespace FastReport
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using RpJsxudpKCtYHGBs9G6;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public abstract class ComponentBase : Base
    {
        private float JARUNHXCt;
        private float mtm9KRvda;
        private float heoGjJbNj;
        private float JE33RgYEN;
        private DockStyle khlWgOcj5;
        private AnchorStyles u46eUINES = (AnchorStyles.Left | AnchorStyles.Top);
        private bool t06bea9jh = true;
        private int zhSwqOvsT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ComponentBase()
        {
            base.SetFlags(Flags.HasGlobalName | Flags.CanWriteBounds, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ComponentBase base2 = source as ComponentBase;
            this.Left = base2.Left;
            this.Top = base2.Top;
            this.Width = base2.Width;
            this.Height = base2.Height;
            this.Dock = base2.Dock;
            this.Anchor = base2.Anchor;
            this.Visible = base2.Visible;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void CheckNegativeSize(FRMouseEventArgs e)
        {
            if ((this.Width < 0f) && (this.Height < 0f))
            {
                e.SizingPoint = LUw2h9d97VH3ENB7IUW.BFkw8FWFsF(e.SizingPoint);
                this.Bounds = new RectangleF(this.Right, this.Bottom, -this.Width, -this.Height);
            }
            else if (this.Width < 0f)
            {
                e.SizingPoint = LUw2h9d97VH3ENB7IUW.Jxxw5fQaOt(e.SizingPoint);
                this.Bounds = new RectangleF(this.Right, this.Top, -this.Width, this.Height);
            }
            else
            {
                if (this.Height >= 0f)
                {
                    return;
                }
                e.SizingPoint = LUw2h9d97VH3ENB7IUW.Ar8wnEhUM4(e.SizingPoint);
                this.Bounds = new RectangleF(this.Left, this.Bottom, this.Width, -this.Height);
            }
            Cursor.Current = LUw2h9d97VH3ENB7IUW.AVUwXFn03K(e.SizingPoint);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void CheckParent(bool immediately)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Draw(FRPaintEventArgs e)
        {
            if (base.IsDesigning && base.IsAncestor)
            {
                e.Graphics.DrawImage(Res.GetImage(0x63), (int) ((this.AbsRight * e.ScaleX) - 9f), (int) ((this.AbsTop * e.ScaleY) + 2f));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void DrawDragAcceptFrame(FRPaintEventArgs e, Color color)
        {
            RectangleF ef = new RectangleF(this.AbsLeft * e.ScaleX, this.AbsTop * e.ScaleY, this.Width * e.ScaleX, this.Height * e.ScaleY);
            Pen pen = e.Cache.GetPen(color, 1f, DashStyle.Dot);
            for (int i = 0; i < 3; i++)
            {
                e.Graphics.DrawRectangle(pen, ef.Left, ef.Top, ef.Width, ef.Height);
                ef.Inflate(-1f, -1f);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void DrawSelection(FRPaintEventArgs e)
        {
            if (base.Page != null)
            {
                bool flag = base.Report.Designer.SelectedObjects.IndexOf(this) == 0;
                Pen p = flag ? Pens.Black : Pens.White;
                Brush b = flag ? Brushes.White : Brushes.Black;
                foreach (SelectionPoint point in this.GetSelectionPoints())
                {
                    this.DrawSelectionPoint(e, p, b, point.X, point.Y);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void DrawSelectionPoint(FRPaintEventArgs e, Pen p, Brush b, float x, float y)
        {
            Graphics graphics = e.Graphics;
            x = (float) Math.Round((double) (x * e.ScaleX));
            y = (float) Math.Round((double) (y * e.ScaleY));
            graphics.FillRectangle(b, (float) (x - 2f), (float) (y - 2f), (float) 4f, (float) 4f);
            graphics.DrawRectangle(p, (float) (x - 2f), (float) (y - 2f), (float) 4f, (float) 4f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new ComponentMenuBase(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual SizeF GetPreferredSize() => 
            new SizeF(Units.Millimeters * 25f, Units.Millimeters * 5f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft, this.AbsTop, SizingPoint.LeftTop), new SelectionPoint(this.AbsLeft + this.Width, this.AbsTop, SizingPoint.RightTop), new SelectionPoint(this.AbsLeft, this.AbsTop + this.Height, SizingPoint.LeftBottom), new SelectionPoint(this.AbsLeft + this.Width, this.AbsTop + this.Height, SizingPoint.RightBottom), new SelectionPoint(this.AbsLeft + (this.Width / 2f), this.AbsTop, SizingPoint.TopCenter), new SelectionPoint(this.AbsLeft + (this.Width / 2f), this.AbsTop + this.Height, SizingPoint.BottomCenter), new SelectionPoint(this.AbsLeft, this.AbsTop + (this.Height / 2f), SizingPoint.LeftCenter), new SelectionPoint(this.AbsLeft + this.Width, this.AbsTop + (this.Height / 2f), SizingPoint.RightCenter) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual SmartTagBase GetSmartTag() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleDoubleClick()
        {
            if (base.HasFlag(Flags.CanEdit) && (!base.HasRestriction(Restrictions.DontEdit) && ((this is IHasEditor) && (this as IHasEditor).InvokeEditor())))
            {
                base.Report.Designer.SetModified(this, "Change");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleDragDrop(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleDragOver(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleKeyDown(Control sender, KeyEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleMouseDown(FRMouseEventArgs e)
        {
            if (this.PointInObject(new PointF(e.X, e.Y)))
            {
                SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
                if ((e.ModifierKeys != Keys.Shift) && (e.ModifierKeys != Keys.Control))
                {
                    if (selectedObjects.IndexOf(this) == -1)
                    {
                        selectedObjects.Clear();
                        selectedObjects.Add(this);
                    }
                }
                else if (selectedObjects.IndexOf(this) == -1)
                {
                    selectedObjects.Add(this);
                }
                else if (selectedObjects.Count > 1)
                {
                    selectedObjects.Remove(this);
                }
                e.Handled = true;
                e.Mode = WorkspaceMode2.Move;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleMouseHover(FRMouseEventArgs e)
        {
            if (this.PointInObject(new PointF(e.X, e.Y)))
            {
                e.Handled = true;
                e.Cursor = Cursors.SizeAll;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleMouseMove(FRMouseEventArgs e)
        {
            if (this.IsSelected)
            {
                if (e.Button == MouseButtons.None)
                {
                    PointF tf = new PointF(e.X, e.Y);
                    e.SizingPoint = SizingPoint.None;
                    SelectionPoint[] selectionPoints = this.GetSelectionPoints();
                    int index = 0;
                    while (true)
                    {
                        if (index < selectionPoints.Length)
                        {
                            SelectionPoint point = selectionPoints[index];
                            if (!this.PointInSelectionPoint(point.X, point.Y, tf))
                            {
                                index++;
                                continue;
                            }
                            e.SizingPoint = point.SizingPoint;
                        }
                        if (e.SizingPoint == SizingPoint.None)
                        {
                            break;
                        }
                        e.Handled = true;
                        e.Mode = WorkspaceMode2.Size;
                        e.Cursor = LUw2h9d97VH3ENB7IUW.AVUwXFn03K(e.SizingPoint);
                        return;
                    }
                }
                else if (!base.IsParentSelected)
                {
                    if (e.Mode == WorkspaceMode2.Move)
                    {
                        this.Left += e.Delta.X;
                        this.Top += e.Delta.Y;
                    }
                    else if (e.Mode == WorkspaceMode2.Size)
                    {
                        if ((e.ModifierKeys & Keys.Shift) <= Keys.None)
                        {
                            switch (e.SizingPoint)
                            {
                                case SizingPoint.LeftTop:
                                    this.Left += e.Delta.X;
                                    this.Width -= e.Delta.X;
                                    this.Top += e.Delta.Y;
                                    this.Height -= e.Delta.Y;
                                    break;

                                case SizingPoint.LeftBottom:
                                    this.Left += e.Delta.X;
                                    this.Width -= e.Delta.X;
                                    this.Height += e.Delta.Y;
                                    break;

                                case SizingPoint.RightTop:
                                    this.Width += e.Delta.X;
                                    this.Top += e.Delta.Y;
                                    this.Height -= e.Delta.Y;
                                    break;

                                case SizingPoint.RightBottom:
                                    this.Width += e.Delta.X;
                                    this.Height += e.Delta.Y;
                                    break;

                                case SizingPoint.TopCenter:
                                    this.Top += e.Delta.Y;
                                    this.Height -= e.Delta.Y;
                                    break;

                                case SizingPoint.BottomCenter:
                                    this.Height += e.Delta.Y;
                                    break;

                                case SizingPoint.LeftCenter:
                                    this.Left += e.Delta.X;
                                    this.Width -= e.Delta.X;
                                    break;

                                case SizingPoint.RightCenter:
                                    this.Width += e.Delta.X;
                                    break;

                                default:
                                    break;
                            }
                        }
                        else
                        {
                            bool flag = Math.Abs(e.Delta.X) > Math.Abs(e.Delta.Y);
                            float width = this.Width;
                            float height = this.Height;
                            switch (e.SizingPoint)
                            {
                                case SizingPoint.LeftTop:
                                    if (flag)
                                    {
                                        this.Left += e.Delta.Y;
                                        this.Width -= e.Delta.Y;
                                        this.Top += this.Height - ((this.Height * this.Width) / width);
                                        this.Height = (this.Height * this.Width) / width;
                                    }
                                    else
                                    {
                                        this.Top += e.Delta.X;
                                        this.Height -= e.Delta.X;
                                        this.Left += this.Width - ((this.Width * this.Height) / height);
                                        this.Width = (this.Width * this.Height) / height;
                                    }
                                    break;

                                case SizingPoint.LeftBottom:
                                    if (flag)
                                    {
                                        this.Left -= e.Delta.Y;
                                        this.Width += e.Delta.Y;
                                        this.Height = (this.Height * this.Width) / width;
                                    }
                                    else
                                    {
                                        this.Height -= e.Delta.X;
                                        this.Left += this.Width - ((this.Width * this.Height) / height);
                                        this.Width = (this.Width * this.Height) / height;
                                    }
                                    break;

                                case SizingPoint.RightTop:
                                    if (flag)
                                    {
                                        this.Width -= e.Delta.Y;
                                        this.Top += this.Height - ((this.Height * this.Width) / width);
                                        this.Height = (this.Height * this.Width) / width;
                                    }
                                    else
                                    {
                                        this.Height += e.Delta.X;
                                        this.Top -= e.Delta.X;
                                        this.Width = (this.Width * this.Height) / height;
                                    }
                                    break;

                                case SizingPoint.RightBottom:
                                    if (flag)
                                    {
                                        this.Width += e.Delta.Y;
                                        this.Height = (this.Height * this.Width) / width;
                                    }
                                    else
                                    {
                                        this.Height += e.Delta.X;
                                        this.Width = (this.Width * this.Height) / height;
                                    }
                                    break;

                                case SizingPoint.TopCenter:
                                    this.Top += e.Delta.Y;
                                    this.Height -= e.Delta.Y;
                                    this.Width = (this.Width * this.Height) / height;
                                    break;

                                case SizingPoint.BottomCenter:
                                    this.Height += e.Delta.Y;
                                    this.Width = (this.Width * this.Height) / height;
                                    break;

                                case SizingPoint.LeftCenter:
                                    this.Left += e.Delta.X;
                                    this.Width -= e.Delta.X;
                                    this.Height = (this.Height * this.Width) / width;
                                    break;

                                case SizingPoint.RightCenter:
                                    this.Width += e.Delta.X;
                                    this.Height = (this.Height * this.Width) / width;
                                    break;

                                default:
                                    break;
                            }
                        }
                        this.CheckNegativeSize(e);
                    }
                    this.CheckParent(false);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleMouseUp(FRMouseEventArgs e)
        {
            if (e.Mode != WorkspaceMode2.SelectionRect)
            {
                if (((e.Mode == WorkspaceMode2.Move) || (e.Mode == WorkspaceMode2.Size)) && this.IsSelected)
                {
                    this.CheckParent(true);
                }
            }
            else if (e.SelectionRect.IntersectsWith(new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height)))
            {
                e.Handled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void HandleMouseWheel(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool PointInObject(PointF point) => 
            this.AbsBounds.Contains(point);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected bool PointInSelectionPoint(float x, float y, PointF point) => 
            (x >= (point.X - 3f)) && ((x <= (point.X + 3f)) && ((y >= (point.Y - 3f)) && (y <= (point.Y + 3f))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ComponentBase diffObject = writer.DiffObject as ComponentBase;
            base.Serialize(writer);
            if (base.HasFlag(Flags.CanWriteBounds))
            {
                if (base.FloatDiff(this.Left, diffObject.Left))
                {
                    writer.WriteFloat("Left", this.Left);
                }
                if (base.FloatDiff(this.Top, diffObject.Top))
                {
                    writer.WriteFloat("Top", this.Top);
                }
                if (base.FloatDiff(this.Width, diffObject.Width))
                {
                    writer.WriteFloat("Width", this.Width);
                }
                if (base.FloatDiff(this.Height, diffObject.Height))
                {
                    writer.WriteFloat("Height", this.Height);
                }
            }
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                if (this.Dock != diffObject.Dock)
                {
                    writer.WriteValue("Dock", this.Dock);
                }
                if (this.Anchor != diffObject.Anchor)
                {
                    writer.WriteValue("Anchor", this.Anchor);
                }
                if (this.Visible != diffObject.Visible)
                {
                    writer.WriteBool("Visible", this.Visible);
                }
                if (this.GroupIndex != diffObject.GroupIndex)
                {
                    writer.WriteInt("GroupIndex", this.GroupIndex);
                }
            }
        }

        [Category("Layout")]
        public virtual float Left
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JARUNHXCt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value = (float) Math.Round((double) value, 2);
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontMove))
                {
                    this.JARUNHXCt = value;
                    if ((this.Dock != DockStyle.None) && (base.Parent != null))
                    {
                        (base.Parent as IParent).UpdateLayout(0f, 0f);
                    }
                }
            }
        }

        [Category("Layout")]
        public virtual float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mtm9KRvda;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value = (float) Math.Round((double) value, 2);
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontMove))
                {
                    this.mtm9KRvda = value;
                    if ((this.Dock != DockStyle.None) && (base.Parent != null))
                    {
                        (base.Parent as IParent).UpdateLayout(0f, 0f);
                    }
                }
            }
        }

        [Category("Layout")]
        public virtual float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.heoGjJbNj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value = (float) Math.Round((double) value, 2);
                if (base.FloatDiff(this.heoGjJbNj, value) && (!base.IsDesigning || !base.HasRestriction(Restrictions.DontResize)))
                {
                    if (this is IParent)
                    {
                        (this as IParent).UpdateLayout(value - this.heoGjJbNj, 0f);
                    }
                    this.heoGjJbNj = value;
                    if ((this.Dock != DockStyle.None) && (base.Parent != null))
                    {
                        (base.Parent as IParent).UpdateLayout(0f, 0f);
                    }
                }
            }
        }

        [Category("Layout")]
        public virtual float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JE33RgYEN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value = (float) Math.Round((double) value, 2);
                if (base.FloatDiff(this.JE33RgYEN, value) && (!base.IsDesigning || !base.HasRestriction(Restrictions.DontResize)))
                {
                    if (this is IParent)
                    {
                        (this as IParent).UpdateLayout(0f, value - this.JE33RgYEN);
                    }
                    this.JE33RgYEN = value;
                    if ((this.Dock != DockStyle.None) && (base.Parent != null))
                    {
                        (base.Parent as IParent).UpdateLayout(0f, 0f);
                    }
                }
            }
        }

        [DefaultValue(0), Category("Layout")]
        public virtual DockStyle Dock
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.khlWgOcj5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.khlWgOcj5 != value)
                {
                    this.khlWgOcj5 = value;
                    if (base.Parent != null)
                    {
                        (base.Parent as IParent).UpdateLayout(0f, 0f);
                    }
                }
            }
        }

        [DefaultValue(5), Category("Layout")]
        public virtual AnchorStyles Anchor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.u46eUINES;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.u46eUINES = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public virtual bool Visible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.t06bea9jh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.t06bea9jh = value;
        }

        [Browsable(false)]
        public int GroupIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zhSwqOvsT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zhSwqOvsT = value;
        }

        [Browsable(false)]
        public float Right =>
            this.Left + this.Width;

        [Browsable(false)]
        public float Bottom =>
            this.Top + this.Height;

        [Browsable(false)]
        public virtual float AbsLeft =>
            (base.Parent is ComponentBase) ? (this.Left + (base.Parent as ComponentBase).AbsLeft) : this.Left;

        [Browsable(false)]
        public virtual float AbsTop =>
            (base.Parent is ComponentBase) ? (this.Top + (base.Parent as ComponentBase).AbsTop) : this.Top;

        [Browsable(false)]
        public float AbsRight =>
            this.AbsLeft + this.Width;

        [Browsable(false)]
        public float AbsBottom =>
            this.AbsTop + this.Height;

        [Browsable(false)]
        public RectangleF Bounds
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new RectangleF(this.Left, this.Top, this.Width, this.Height);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Left = value.Left;
                this.Top = value.Top;
                this.Width = value.Width;
                this.Height = value.Height;
            }
        }

        [Browsable(false)]
        public RectangleF AbsBounds =>
            new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height);

        [Browsable(false)]
        public virtual SizeF ClientSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new SizeF(this.Width, this.Height);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Width = value.Width;
                this.Height = value.Height;
            }
        }
    }
}

