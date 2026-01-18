namespace FastReport
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using g1lX6mP48MryGaW0vOI;
    using jf7GuK6GR9tLqi1NynU;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public abstract class BandBase : BreakableComponent, IParent
    {
        private ChildBand XEw2pOarFZK;
        private ReportComponentCollection ccs2pvgjRWg;
        private FloatCollection Iwr2pNjSuNj;
        private bool nLj2pLZ65Ji;
        private bool HOB2pTJ19Wi;
        private bool C2l2pseevwY;
        private bool pMp2ptce0ej;
        private string nH32pRipTgu;
        private int dOV2pCeBQI3;
        private int URh2pjg3SjP;
        private bool GB12pEuxtxE;
        private bool Hui2pUp6fgh;
        private bool G682p9kmfpO;
        private bool V3O2pGGT0Xx;
        private bool evj2p3QcapM;
        private bool WMF2pWVQSlO;
        private bool YZN2peU54GS;
        private int TVy2pb3HeB3;
        private float Onp2pw7eYdR;
        private string FkN2phOxTS2;
        private string KlU2pFP3flq;
        internal static int Pyp2pDaJI5O = 20;
        private EventHandler eCg2pqpldDG;
        private EventHandler FMB2pKbO8Ch;

        public event EventHandler AfterLayout
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.FMB2pKbO8Ch;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.FMB2pKbO8Ch, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.FMB2pKbO8Ch;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.FMB2pKbO8Ch, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler BeforeLayout
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.eCg2pqpldDG;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.eCg2pqpldDG, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.eCg2pqpldDG;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.eCg2pqpldDG, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BandBase()
        {
            this.ccs2pvgjRWg = new ReportComponentCollection(this);
            this.Iwr2pNjSuNj = new FloatCollection();
            this.FkN2phOxTS2 = "";
            this.KlU2pFP3flq = "";
            this.nH32pRipTgu = "";
            this.CanBreak = false;
            this.ShiftMode = FastReport.ShiftMode.Never;
            if (base.BaseName.EndsWith("Band"))
            {
                base.BaseName = base.ClassName.Remove(base.ClassName.IndexOf("Band"));
            }
            base.SetFlags(Flags.CanGroup | Flags.CanCopy | Flags.CanChangeParent | Flags.CanChangeOrder | Flags.CanMove, false);
            this.BdO2po0tBAk(true);
            this.KbP2pADLrVB(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void AddChild(Base child)
        {
            if ((child is ChildBand) && !base.IsRunning)
            {
                this.Child = child as ChildBand;
            }
            else
            {
                this.ccs2pvgjRWg.Add(child as ReportComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            BandBase base2 = source as BandBase;
            this.Guides.Assign(base2.Guides);
            this.StartNewPage = base2.StartNewPage;
            this.FirstRowStartsNewPage = base2.FirstRowStartsNewPage;
            this.PrintOnBottom = base2.PrintOnBottom;
            this.KeepChild = base2.KeepChild;
            this.OutlineExpression = base2.OutlineExpression;
            this.BeforeLayoutEvent = base2.BeforeLayoutEvent;
            this.AfterLayoutEvent = base2.AfterLayoutEvent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool aVO2p41I2pr()
        {
            BandBase parent = this;
            if (parent is ChildBand)
            {
                while (parent is ChildBand)
                {
                    parent = parent.Parent as BandBase;
                }
            }
            return ((parent is DataHeaderBand) || ((parent is DataBand) || ((parent is DataFooterBand) || ((parent is GroupHeaderBand) || ((parent is GroupFooterBand) || ((parent is ColumnHeaderBand) || ((parent is ColumnFooterBand) || (parent is ReportSummaryBand))))))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void BdO2po0tBAk(bool value)
        {
            this.evj2p3QcapM = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Break(BreakableComponent breakTo)
        {
            float height = this.Height;
            bool flag = true;
            while (true)
            {
                flag = true;
                foreach (ReportComponentBase base2 in this.Objects)
                {
                    bool flag2 = true;
                    if ((base2.Top < height) && (base2.Bottom > height))
                    {
                        flag2 = false;
                        BreakableComponent source = base2 as BreakableComponent;
                        if ((source != null) && source.CanBreak)
                        {
                            using (BreakableComponent component2 = Activator.CreateInstance(source.GetType()) as BreakableComponent)
                            {
                                component2.AssignAll(source);
                                component2.Height = height - component2.Top;
                                component2.Parent = breakTo;
                                flag2 = component2.Break(null);
                            }
                        }
                    }
                    if (!flag2)
                    {
                        height = Math.Min(base2.Top, height);
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    int num2 = 0;
                    while (num2 < this.Objects.Count)
                    {
                        ReportComponentBase source = this.Objects[num2];
                        if (source.Bottom > height)
                        {
                            if (source.Top >= height)
                            {
                                source.Top -= height;
                                source.Parent = breakTo;
                                continue;
                            }
                            BreakableComponent component3 = Activator.CreateInstance(source.GetType()) as BreakableComponent;
                            component3.AssignAll(source);
                            component3.Parent = breakTo;
                            component3.CanGrow = true;
                            component3.CanShrink = false;
                            component3.Height -= height - source.Top;
                            component3.Top = 0f;
                            source.Height = height - source.Top;
                            (source as BreakableComponent).Break(component3);
                        }
                        num2++;
                    }
                    this.Height = height;
                    breakTo.Height -= height;
                    return (this.Objects.Count > 0);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override float CalcHeight()
        {
            this.OnBeforeLayout(EventArgs.Empty);
            ReportComponentCollection components = this.Objects.E5wI2T3I9n();
            float[] numArray = new float[components.Count];
            for (int i = 0; i < components.Count; i++)
            {
                ReportComponentBase base2 = components[i];
                float height = base2.Height;
                if (base2.Visible && (base2.CanGrow || base2.CanShrink))
                {
                    float num3 = base2.CalcHeight();
                    if ((base2.CanGrow && (num3 > height)) || (base2.CanShrink && (num3 < height)))
                    {
                        height = num3;
                    }
                }
                numArray[i] = height;
            }
            float[] numArray2 = new float[components.Count];
            for (int j = 0; j < components.Count; j++)
            {
                ReportComponentBase base3 = components[j];
                float num5 = numArray[j] - base3.Height;
                if (num5 != 0f)
                {
                    for (int m = j + 1; m < components.Count; m++)
                    {
                        ReportComponentBase base4 = components[m];
                        if ((base4.ShiftMode != FastReport.ShiftMode.Never) && ((base4.Top >= (base3.Bottom - 0.0001)) && ((base4.ShiftMode != FastReport.ShiftMode.WhenOverlapped) || ((base4.Left <= (base3.Right - 0.0001)) && (base3.Left <= (base4.Right - 0.0001))))))
                        {
                            float num7 = numArray2[j];
                            float num8 = numArray2[m];
                            numArray2[m] = (num5 <= 0f) ? Math.Min(num5 + num7, num8) : Math.Max(num5 + num7, num8);
                        }
                    }
                }
            }
            float bottom = 0f;
            for (int k = 0; k < components.Count; k++)
            {
                ReportComponentBase base5 = components[k];
                DockStyle dock = base5.Dock;
                base5.Dock = DockStyle.None;
                base5.Height = numArray[k];
                base5.Top += numArray2[k];
                if (base5.Visible && (base5.Bottom > bottom))
                {
                    bottom = base5.Bottom;
                }
                base5.Dock = dock;
            }
            if ((base.CanGrow && (bottom > this.Height)) || (base.CanShrink && (bottom < this.Height)))
            {
                this.Height = bottom;
            }
            foreach (ReportComponentBase base6 in this.Objects)
            {
                if (base6.GrowToBottom)
                {
                    base6.Height = this.Height - base6.Top;
                }
            }
            this.OnAfterLayout(EventArgs.Empty);
            return this.Height;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool CanContain(Base child) => 
            !base.IsRunning ? ((!(child is ReportComponentBase) || (child is BandBase)) ? (child is ChildBand) : true) : (child is ReportComponentBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            if (this.OH82pZS4yKk())
            {
                base.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override unsafe void Draw(FRPaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            this.UpdateWidth();
            if (!base.IsDesigning)
            {
                base.DrawBackground(e);
                this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
            }
            else
            {
                RectangleF bounds = base.Bounds;
                RectangleF* efPtr1 = &bounds;
                efPtr1.X *= e.ScaleX;
                RectangleF* efPtr2 = &bounds;
                efPtr2.Y *= e.ScaleY;
                bounds.Width = this.qex2pSjLFZ4() * e.ScaleX;
                RectangleF* efPtr3 = &bounds;
                efPtr3.Height *= e.ScaleY;
                if (gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM && (this.Width != 0f))
                {
                    RectangleF ef2 = new RectangleF(bounds.Left, bounds.Top - ((Pyp2pDaJI5O - 1) * e.ScaleY), bounds.Width, (Pyp2pDaJI5O - 1) * e.ScaleY);
                    if (base.Bounds.Top == Pyp2pDaJI5O)
                    {
                        ef2.Y = 0f;
                        RectangleF* efPtr4 = &ef2;
                        efPtr4.Height += e.ScaleY;
                    }
                    this.kZs2oBhBTVW(graphics, ef2, true);
                    string text = Res.Get(RegisteredObjects.H3oIAMctmIp(this).Text);
                    if (this.GetInfoText() != "")
                    {
                        text = text + ": " + this.GetInfoText();
                    }
                    RectangleF* efPtr5 = &ef2;
                    efPtr5.X += 4f;
                    TextRenderer.DrawText(graphics, text, FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q(), new Rectangle((int) ef2.Left, (int) ef2.Top, (int) ef2.Width, (int) ef2.Height), SystemColors.WindowText, TextFormatFlags.VerticalCenter);
                }
                graphics.FillRectangle(SystemBrushes.Window, bounds.Left, (float) ((int) Math.Round((double) bounds.Top)), bounds.Width, bounds.Height + (gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM ? ((float) 1) : ((float) 4)));
                base.DrawBackground(e);
                if (gUg4C6qLiXjp1Emnhq7.doP2Kehajyr)
                {
                    gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.nAh2fZHIITE(graphics, bounds, e.ScaleX);
                }
                if (!gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM)
                {
                    Pen pen = e.Cache.GetPen(Color.Silver, 1f, DashStyle.Dot);
                    graphics.DrawLine(pen, bounds.Left, bounds.Bottom + 1f, bounds.Right + 1f, bounds.Bottom + 1f);
                    graphics.DrawLine(pen, (float) (bounds.Left + 1f), (float) (bounds.Bottom + 2f), (float) (bounds.Right + 1f), (float) (bounds.Bottom + 2f));
                    graphics.DrawLine(pen, bounds.Left, bounds.Bottom + 3f, bounds.Right + 1f, bounds.Bottom + 3f);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawSelection(FRPaintEventArgs e)
        {
            base.DrawSelectionPoint(e, Pens.Black, Brushes.White, this.Left + (this.Width / 2f), (this.Top + this.Height) + 2f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool edP2orWUhn6() => 
            !this.Border.Equals(new Border());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void GetChildObjects(ObjectCollection list)
        {
            foreach (ReportComponentBase base2 in this.ccs2pvgjRWg)
            {
                list.Add(base2);
            }
            if (!base.IsRunning)
            {
                list.Add(this.XEw2pOarFZK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual int GetChildOrder(Base child) => 
            this.ccs2pvgjRWg.IndexOf(child as ReportComponentBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new ca39RU6WnSyho1hjOSV(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            foreach (ReportComponentBase base2 in this.Objects)
            {
                base2.GetData();
                base2.Ln1Oq6MtXE();
                if ((base2 is BreakableComponent) && (((base2 as BreakableComponent).BreakTo != null) && ((base2 as BreakableComponent).BreakTo.GetType() == base2.GetType())))
                {
                    (base2 as BreakableComponent).Break((base2 as BreakableComponent).BreakTo);
                }
            }
            base.Ln1Oq6MtXE();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (!string.IsNullOrEmpty(this.OutlineExpression))
            {
                list.Add(this.OutlineExpression);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual string GetInfoText() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize()
        {
            SizeF ef = new SizeF(0f, 0f);
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    ef = new SizeF(Units.Millimeters * 10f, Units.Millimeters * 10f);
                    break;

                case PageUnits.Centimeters:
                    ef = new SizeF(Units.Centimeters * 1f, Units.Centimeters * 1f);
                    break;

                case PageUnits.Inches:
                    ef = new SizeF(Units.Inches * 0.5f, Units.Inches * 0.5f);
                    break;

                case PageUnits.HundrethsOfInch:
                    ef = new SizeF(Units.HundrethsOfInch * 50f, Units.HundrethsOfInch * 50f);
                    break;

                default:
                    break;
            }
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool GqX2pVGtSkl() => 
            this.evj2p3QcapM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool GZW2pkOTHe2() => 
            this.YZN2peU54GS;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
            base.HandleMouseDown(e);
            if (e.Handled && (e.ModifierKeys != Keys.Shift))
            {
                e.Mode = WorkspaceMode2.SelectionRect;
                e.ActiveObject = this;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseHover(FRMouseEventArgs e)
        {
            base.HandleMouseHover(e);
            if (e.Handled)
            {
                e.Cursor = Cursors.Default;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseMove(FRMouseEventArgs e)
        {
            PointF tf = new PointF(e.X, e.Y);
            if (e.Button == MouseButtons.None)
            {
                e.SizingPoint = SizingPoint.None;
                if ((tf.Y > base.Bounds.Bottom) && (tf.Y < (base.Bounds.Bottom + 4f)))
                {
                    e.Mode = WorkspaceMode2.Size;
                    e.SizingPoint = SizingPoint.BottomCenter;
                    e.Cursor = Cursors.HSplit;
                    e.Handled = true;
                }
            }
            else if (ReferenceEquals(e.ActiveObject, this) && (e.Mode == WorkspaceMode2.Size))
            {
                if (e.SizingPoint == SizingPoint.BottomCenter)
                {
                    this.Height += e.Delta.Y;
                    this.xes2o6Plna4();
                }
                e.Handled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
            if (e.Mode == WorkspaceMode2.SelectionRect)
            {
                ObjectCollection objects = new ObjectCollection();
                int num = 0;
                while (true)
                {
                    if (num >= base.Report.Designer.Objects.Count)
                    {
                        if (objects.Count > 0)
                        {
                            objects.CopyTo(base.Report.Designer.SelectedObjects);
                        }
                        break;
                    }
                    Base base2 = base.Report.Designer.Objects[num];
                    if ((base2 is ComponentBase) && !(base2 is BandBase))
                    {
                        e.Handled = false;
                        (base2 as ComponentBase).HandleMouseUp(e);
                        if (e.Handled)
                        {
                            objects.Add(base2);
                        }
                    }
                    num++;
                }
            }
            this.xes2o6Plna4();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            base.InitializeComponent();
            this.AbsRowNo = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual bool IsEmpty() => 
            true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void KbP2pADLrVB(bool value)
        {
            this.WMF2pWVQSlO = value;
            for (BandBase base2 = this.Child; base2 != null; base2 = base2.Child)
            {
                base2.KbP2pADLrVB(value);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal unsafe void kZs2oBhBTVW(Graphics  , RectangleF  , bool  )
        {
            Color empty = Color.Empty;
            if ((this is GroupHeaderBand) || (this is GroupFooterBand))
            {
                empty = Color.FromArgb(0x90, 0xe4, 0);
            }
            else if (this is DataBand)
            {
                empty = Color.FromArgb(0xff, 0x90, 0);
            }
            Color color3 = Color.FromArgb(180, Color.White);
            Color transparent = Color.Transparent;
             .FillRectangle(Brushes.White,  );
            using (LinearGradientBrush brush = new LinearGradientBrush( , empty, Color.FromArgb(100, empty), 90f))
            {
                 .FillRectangle(brush,  );
            }
            RectangleF* efPtr1 = & ;
            efPtr1.Height /= 3f;
            using (LinearGradientBrush brush2 = new LinearGradientBrush( , color3, transparent, 90f))
            {
                 .FillRectangle(brush2,  );
            }
            if ( )
            {
                using (Pen pen = new Pen(empty))
                {
                     .DrawLine(pen,  .Left,  .Top,  .Right,  .Top);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void nF42p8K8Z9N(bool value)
        {
            this.YZN2peU54GS = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void O2G2oyZJWtd(ReportComponentBase  )
        {
            if (base.Report != null)
            {
                base.Report.Engine.AddBookmark( .Bookmark);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool OH82pZS4yKk()
        {
            ObjectCollection objects2 = new ObjectCollection();
            foreach (Base base2 in base.Page.AllObjects)
            {
                if ((base2 is BandBase) && (ReferenceEquals(base2, this) || !(base2 is ChildBand)))
                {
                    objects2.Add(base2);
                }
            }
            return (objects2.Count > 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnAfterLayout(EventArgs e)
        {
            if (this.FMB2pKbO8Ch != null)
            {
                this.FMB2pKbO8Ch(this, e);
            }
            base.InvokeEvent(this.AfterLayoutEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnBeforeLayout(EventArgs e)
        {
            if (this.eCg2pqpldDG != null)
            {
                this.eCg2pqpldDG(this, e);
            }
            base.InvokeEvent(this.BeforeLayoutEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool PointInObject(PointF point) => 
            (!gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM || !base.IsDesigning) ? new RectangleF(this.Left, this.Top, this.qex2pSjLFZ4(), this.Height).Contains(point) : new RectangleF(this.Left, this.Top - (Pyp2pDaJI5O - 1), this.qex2pSjLFZ4(), (this.Height + Pyp2pDaJI5O) - 1f).Contains(point);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool Q8v2pYBVEbr() => 
            this.WMF2pWVQSlO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float qex2pSjLFZ4()
        {
            ReportPage page = base.Page as ReportPage;
            return (((page == null) || (!page.ExtraDesignWidth || ((page.Columns.Count > 1) && this.aVO2p41I2pr()))) ? this.Width : (this.Width * 5f));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RemoveChild(Base child)
        {
            if ((child is ChildBand) && ReferenceEquals(this.XEw2pOarFZK, child as ChildBand))
            {
                this.Child = null;
            }
            else
            {
                this.ccs2pvgjRWg.Remove(child as ReportComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            this.OnAfterPrint(EventArgs.Empty);
            base.RestoreState();
            while (this.Objects.Count > this.TVy2pb3HeB3)
            {
                this.Objects[this.Objects.Count - 1].Dispose();
            }
            base.M4BMDHRdt(false);
            foreach (ReportComponentBase base2 in this.Objects)
            {
                base2.OnAfterPrint(EventArgs.Empty);
                base2.RestoreState();
                base2.M4BMDHRdt(false);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            this.TVy2pb3HeB3 = this.Objects.Count;
            base.M4BMDHRdt(true);
            base.DM5nZXCln(false);
            this.OnBeforePrint(EventArgs.Empty);
            foreach (ReportComponentBase base2 in this.Objects)
            {
                base2.SaveState();
                base2.M4BMDHRdt(true);
                base2.DM5nZXCln(false);
                base2.OnBeforePrint(EventArgs.Empty);
            }
            if ((this.RowNo % 2) == 0)
            {
                base.js7OhW8fXS();
                foreach (ReportComponentBase base3 in this.Objects)
                {
                    base3.js7OhW8fXS();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            BandBase diffObject = writer.DiffObject as BandBase;
            base.Serialize(writer);
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                if (this.StartNewPage != diffObject.StartNewPage)
                {
                    writer.WriteBool("StartNewPage", this.StartNewPage);
                }
                if (this.FirstRowStartsNewPage != diffObject.FirstRowStartsNewPage)
                {
                    writer.WriteBool("FirstRowStartsNewPage", this.FirstRowStartsNewPage);
                }
                if (this.PrintOnBottom != diffObject.PrintOnBottom)
                {
                    writer.WriteBool("PrintOnBottom", this.PrintOnBottom);
                }
                if (this.KeepChild != diffObject.KeepChild)
                {
                    writer.WriteBool("KeepChild", this.KeepChild);
                }
                if (this.OutlineExpression != diffObject.OutlineExpression)
                {
                    writer.WriteStr("OutlineExpression", this.OutlineExpression);
                }
                if (this.Guides.Count > 0)
                {
                    writer.WriteValue("Guides", this.Guides);
                }
                if (this.BeforeLayoutEvent != diffObject.BeforeLayoutEvent)
                {
                    writer.WriteStr("BeforeLayoutEvent", this.BeforeLayoutEvent);
                }
                if (this.AfterLayoutEvent != diffObject.AfterLayoutEvent)
                {
                    writer.WriteStr("AfterLayoutEvent", this.AfterLayoutEvent);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetChildOrder(Base child, int order)
        {
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
            {
                if (order > this.ccs2pvgjRWg.Count)
                {
                    order = this.ccs2pvgjRWg.Count;
                }
                if (zOrder <= order)
                {
                    order--;
                }
                this.ccs2pvgjRWg.Remove(child as ReportComponentBase);
                this.ccs2pvgjRWg.Insert(order, child as ReportComponentBase);
                this.UpdateLayout(0f, 0f);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float SnZ2pnqEPel() => 
            this.Onp2pw7eYdR;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DataBand SWB2pIERhRK()
        {
            for (Base subreport = base.Parent; subreport != null; subreport = subreport.Parent)
            {
                if (subreport is DataBand)
                {
                    return (subreport as DataBand);
                }
                if ((subreport is ReportPage) && ((subreport as ReportPage).Subreport != null))
                {
                    subreport = (subreport as ReportPage).Subreport;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Tq12oulPswo()
        {
            this.O2G2oyZJWtd(this);
            foreach (ReportComponentBase base2 in this.Objects)
            {
                this.O2G2oyZJWtd(base2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool u9D2oJZvhsp() => 
            !(this.Fill is SolidFill) || ((this.Fill as SolidFill).Color != Color.Transparent);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void uow2pX1sRW6(float value)
        {
            this.Onp2pw7eYdR = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual unsafe void UpdateLayout(float dx, float dy)
        {
            if (!this.V3O2pGGT0Xx)
            {
                this.V3O2pGGT0Xx = true;
                try
                {
                    RectangleF ef = new RectangleF(0f, 0f, this.Width, this.Height);
                    RectangleF* efPtr1 = &ef;
                    efPtr1.Width += dx;
                    RectangleF* efPtr2 = &ef;
                    efPtr2.Height += dy;
                    foreach (ReportComponentBase base2 in this.Objects)
                    {
                        if ((base2.Anchor & AnchorStyles.Right) == AnchorStyles.None)
                        {
                            if ((base2.Anchor & AnchorStyles.Left) == AnchorStyles.None)
                            {
                                base2.Left += dx / 2f;
                            }
                        }
                        else if ((base2.Anchor & AnchorStyles.Left) != AnchorStyles.None)
                        {
                            base2.Width += dx;
                        }
                        else
                        {
                            base2.Left += dx;
                        }
                        if ((base2.Anchor & AnchorStyles.Bottom) == AnchorStyles.None)
                        {
                            if ((base2.Anchor & AnchorStyles.Top) == AnchorStyles.None)
                            {
                                base2.Top += dy / 2f;
                            }
                        }
                        else if ((base2.Anchor & AnchorStyles.Top) != AnchorStyles.None)
                        {
                            base2.Height += dy;
                        }
                        else
                        {
                            base2.Top += dy;
                        }
                        switch (base2.Dock)
                        {
                            case DockStyle.Top:
                            {
                                base2.Bounds = new RectangleF(ef.Left, ef.Top, ef.Width, base2.Height);
                                RectangleF* efPtr5 = &ef;
                                efPtr5.Y += base2.Height;
                                RectangleF* efPtr6 = &ef;
                                efPtr6.Height -= base2.Height;
                                break;
                            }
                            case DockStyle.Bottom:
                            {
                                base2.Bounds = new RectangleF(ef.Left, ef.Bottom - base2.Height, ef.Width, base2.Height);
                                RectangleF* efPtr8 = &ef;
                                efPtr8.Height -= base2.Height;
                                break;
                            }
                            case DockStyle.Left:
                            {
                                base2.Bounds = new RectangleF(ef.Left, ef.Top, base2.Width, ef.Height);
                                RectangleF* efPtr3 = &ef;
                                efPtr3.X += base2.Width;
                                RectangleF* efPtr4 = &ef;
                                efPtr4.Width -= base2.Width;
                                break;
                            }
                            case DockStyle.Right:
                            {
                                base2.Bounds = new RectangleF(ef.Right - base2.Width, ef.Top, base2.Width, ef.Height);
                                RectangleF* efPtr7 = &ef;
                                efPtr7.Width -= base2.Width;
                                break;
                            }
                            case DockStyle.Fill:
                                base2.Bounds = ef;
                                ef.Width = 0f;
                                ef.Height = 0f;
                                break;

                            default:
                                break;
                        }
                    }
                }
                finally
                {
                    this.V3O2pGGT0Xx = false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void UpdateWidth()
        {
            ReportPage page = base.Page as ReportPage;
            if ((page != null) && ((page.Columns.Count <= 1) || !this.aVO2p41I2pr()))
            {
                this.Width = this.PageWidth;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xes2o6Plna4()
        {
            float height = this.Height;
            foreach (ReportComponentBase base2 in this.Objects)
            {
                if (!(base2 is v6laPLP8yWIQZP9Bhgu) && (base2.Bottom > height))
                {
                    height = base2.Bottom;
                }
            }
            if (height < 0f)
            {
                height = 0f;
            }
            this.Height = height;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool StartNewPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nLj2pLZ65Ji;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nLj2pLZ65Ji = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool FirstRowStartsNewPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HOB2pTJ19Wi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HOB2pTJ19Wi = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool PrintOnBottom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.C2l2pseevwY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.C2l2pseevwY = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool KeepChild
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pMp2ptce0ej;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pMp2ptce0ej = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Navigation")]
        public string OutlineExpression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nH32pRipTgu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nH32pRipTgu = value;
        }

        [Browsable(false)]
        public ChildBand Child
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XEw2pOarFZK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.XEw2pOarFZK, value);
                this.XEw2pOarFZK = value;
            }
        }

        [Browsable(false)]
        public ReportComponentCollection Objects =>
            this.ccs2pvgjRWg;

        [Browsable(false)]
        public bool Repeated
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G682p9kmfpO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.G682p9kmfpO = value;
                for (BandBase base2 = this.Child; base2 != null; base2 = base2.Child)
                {
                    base2.Repeated = value;
                }
            }
        }

        [Category("Build")]
        public string BeforeLayoutEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FkN2phOxTS2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FkN2phOxTS2 = value;
        }

        [Category("Build")]
        public string AfterLayoutEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KlU2pFP3flq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KlU2pFP3flq = value;
        }

        [Browsable(false)]
        public override float Left
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Left;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Left = value;
        }

        [Browsable(false)]
        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Top;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Top = value;
        }

        [Browsable(false)]
        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Width = value;
        }

        public override float AbsLeft =>
            base.IsRunning ? base.AbsLeft : this.Left;

        public override float AbsTop =>
            base.IsRunning ? base.AbsTop : this.Top;

        [Browsable(false)]
        public override DockStyle Dock
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Dock;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Dock = value;
        }

        [Browsable(false)]
        public override AnchorStyles Anchor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Anchor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Anchor = value;
        }

        [Browsable(false)]
        public bool GrowToBottom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.GrowToBottom;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.GrowToBottom = value;
        }

        [Browsable(false)]
        public FastReport.ShiftMode ShiftMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.ShiftMode;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ShiftMode = value;
        }

        [DefaultValue(false)]
        public bool CanBreak
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.CanBreak;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.CanBreak = value;
        }

        [Browsable(false)]
        public BreakableComponent BreakTo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.BreakTo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.BreakTo = value;
        }

        [Browsable(false)]
        public FloatCollection Guides
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Iwr2pNjSuNj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Iwr2pNjSuNj = value;
        }

        [Browsable(false)]
        public int RowNo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dOV2pCeBQI3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.dOV2pCeBQI3 = value;
                if (this.Child != null)
                {
                    this.Child.RowNo = value;
                }
            }
        }

        [Browsable(false)]
        public int AbsRowNo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.URh2pjg3SjP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.URh2pjg3SjP = value;
                if (this.Child != null)
                {
                    this.Child.AbsRowNo = value;
                }
            }
        }

        [Browsable(false)]
        public bool IsFirstRow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GB12pEuxtxE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GB12pEuxtxE = value;
        }

        [Browsable(false)]
        public bool IsLastRow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Hui2pUp6fgh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Hui2pUp6fgh = value;
        }

        internal float PageWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                ReportPage page = base.Page as ReportPage;
                return ((page == null) ? 0f : (((page.PaperWidth - page.LeftMargin) - page.RightMargin) * Units.Millimeters));
            }
        }
    }
}

