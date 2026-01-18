namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class LineObject : ReportComponentBase
    {
        private bool jgxhIiZXOY;
        private CapSettings BjYhge25NZ = new CapSettings();
        private CapSettings ROehVUvNav = new CapSettings();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LineObject()
        {
            base.FlagSimpleBorder = true;
            base.FlagUseFill = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            LineObject obj2 = source as LineObject;
            this.Diagonal = obj2.Diagonal;
            this.StartCap.Assign(obj2.StartCap);
            this.EndCap.Assign(obj2.EndCap);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void CheckNegativeSize(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool dBHhZVQJZK() => 
            !this.StartCap.Equals(new CapSettings());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            if ((this.Width == 0f) && (this.Height == 0f))
            {
                graphics.DrawLine(Pens.Black, (float) ((this.AbsLeft * e.ScaleX) - 6f), (float) (this.AbsTop * e.ScaleY), (float) ((this.AbsLeft * e.ScaleX) + 6f), (float) (this.AbsTop * e.ScaleY));
                graphics.DrawLine(Pens.Black, (float) (this.AbsLeft * e.ScaleX), (float) ((this.AbsTop * e.ScaleY) - 6f), (float) (this.AbsLeft * e.ScaleX), (float) ((this.AbsTop * e.ScaleY) + 6f));
            }
            else
            {
                Pen pen;
                Report report = base.Report;
                if ((report != null) && report.SmoothGraphics)
                {
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                }
                if ((this.StartCap.Style == CapStyle.None) && (this.EndCap.Style == CapStyle.None))
                {
                    pen = e.Cache.GetPen(this.Border.Color, this.Border.Width * e.ScaleX, this.Border.hJVIciv1Moe());
                }
                else
                {
                    pen = new Pen(this.Border.Color, this.Border.Width * e.ScaleX) {
                        DashStyle = this.Border.hJVIciv1Moe()
                    };
                    CustomLineCap cap = this.StartCap.ppCgS1hXgKb();
                    CustomLineCap cap2 = this.EndCap.ppCgS1hXgKb();
                    if (cap != null)
                    {
                        pen.CustomStartCap = cap;
                    }
                    if (cap2 != null)
                    {
                        pen.CustomEndCap = cap2;
                    }
                }
                float width = this.Width;
                float height = this.Height;
                if (!this.Diagonal)
                {
                    if (Math.Abs(width) > Math.Abs(height))
                    {
                        height = 0f;
                    }
                    else
                    {
                        width = 0f;
                    }
                }
                graphics.DrawLine(pen, (float) (this.AbsLeft * e.ScaleX), (float) (this.AbsTop * e.ScaleY), (float) ((this.AbsLeft + width) * e.ScaleX), (float) ((this.AbsTop + height) * e.ScaleY));
                if ((this.StartCap.Style != CapStyle.None) || (this.EndCap.Style != CapStyle.None))
                {
                    pen.Dispose();
                }
                if ((report != null) && (report.SmoothGraphics && this.Diagonal))
                {
                    graphics.InterpolationMode = InterpolationMode.Default;
                    graphics.SmoothingMode = SmoothingMode.Default;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            new SizeF(0f, 0f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft, this.AbsTop, SizingPoint.LeftTop), new SelectionPoint(this.AbsLeft + this.Width, this.AbsTop + this.Height, SizingPoint.RightBottom) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseMove(FRMouseEventArgs e)
        {
            base.HandleMouseMove(e);
            if (e.Handled)
            {
                e.Cursor = Cursors.Cross;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
            base.HandleMouseUp(e);
            if (e.Mode != WorkspaceMode2.SelectionRect)
            {
                if ((e.Mode == WorkspaceMode2.Size) && !this.Diagonal)
                {
                    if (Math.Abs(this.Width) > Math.Abs(this.Height))
                    {
                        this.Height = 0f;
                    }
                    else
                    {
                        this.Width = 0f;
                    }
                }
            }
            else
            {
                GraphicsPath path = new GraphicsPath();
                Pen pen = null;
                if ((this.Width != 0f) && (this.Height != 0f))
                {
                    path.AddLine(this.AbsLeft, this.AbsTop, base.AbsRight, base.AbsBottom);
                    pen = new Pen(Color.Black, 10f);
                    path.Widen(pen);
                }
                else
                {
                    if (this.Width == 0f)
                    {
                        path.AddLine(this.AbsLeft - 5f, this.AbsTop, base.AbsRight - 5f, base.AbsBottom);
                        path.AddLine(base.AbsRight - 5f, base.AbsBottom, base.AbsRight + 5f, base.AbsBottom);
                        path.AddLine(base.AbsRight + 5f, base.AbsBottom, base.AbsRight + 5f, this.AbsTop);
                    }
                    else
                    {
                        path.AddLine(this.AbsLeft, this.AbsTop - 5f, base.AbsRight, base.AbsBottom - 5f);
                        path.AddLine(base.AbsRight, base.AbsBottom - 5f, base.AbsRight, base.AbsBottom + 5f);
                        path.AddLine(base.AbsRight, base.AbsBottom + 5f, this.AbsLeft, this.AbsTop + 5f);
                    }
                    path.CloseFigure();
                }
                Region region = new Region(path);
                e.Handled = region.IsVisible(e.SelectionRect);
                path.Dispose();
                region.Dispose();
                if (pen != null)
                {
                    pen.Dispose();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool iY1h2ydDpv() => 
            !this.EndCap.Equals(new CapSettings());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            this.jgxhIiZXOY = flags != 0;
            if ((flags == 3) || (flags == 4))
            {
                this.StartCap.Style = CapStyle.Arrow;
            }
            if ((flags == 2) || (flags == 4))
            {
                this.EndCap.Style = CapStyle.Arrow;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool PointInObject(PointF point)
        {
            bool flag;
            using (Pen pen = new Pen(Color.Black, 10f))
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddLine(this.AbsLeft, this.AbsTop, base.AbsRight, base.AbsBottom);
                    flag = path.IsOutlineVisible(point, pen);
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            this.Border.SimpleBorder = true;
            base.Serialize(writer);
            LineObject diffObject = writer.DiffObject as LineObject;
            if (this.Diagonal != diffObject.Diagonal)
            {
                writer.WriteBool("Diagonal", this.Diagonal);
            }
            this.StartCap.Serialize("StartCap", writer, diffObject.StartCap);
            this.EndCap.Serialize("EndCap", writer, diffObject.EndCap);
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Diagonal
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jgxhIiZXOY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jgxhIiZXOY = value;
        }

        [Category("Appearance")]
        public CapSettings StartCap
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BjYhge25NZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BjYhge25NZ = value;
        }

        [Category("Appearance")]
        public CapSettings EndCap
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ROehVUvNav;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ROehVUvNav = value;
        }

        [Browsable(false)]
        public override FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Fill;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Fill = value;
        }
    }
}

