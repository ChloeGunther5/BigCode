namespace FastReport
{
    using AXuToOW7MG1Ey9IsDRT;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using NsBvDvq9yqqmlar8hD0;
    using pAGvuHiPyJkKWotIiG;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public abstract class ReportComponentBase : ComponentBase
    {
        private bool vcROmDZMVL;
        private bool I6JO0WagZE;
        private FastReport.Border zQYOPGYFrx = new FastReport.Border();
        private System.Windows.Forms.Cursor HEaOH00LaV = Cursors.Default;
        private FillBase DAgOxbeNL5 = new SolidFill();
        private string EUnOfAu6aa;
        private FastReport.Hyperlink IhhOQQqks6;
        private bool a1dOdk03M1;
        private bool uhKO632qAT;
        private bool FHlOBi7Tja;
        private FastReport.ShiftMode sg2OyPcI3c;
        private string v6JOu07XuW;
        private string XnqOruU0L5;
        private string EijOcXu1Jk;
        private StylePriority dGxOJKbI3v;
        private FastReport.PrintOn evWOzK2UEy;
        private string DrAvZIGVED;
        private string m1tv2BayXC;
        private string FOUvIoXHHi;
        private string pIRvgpBeDJ;
        private string igQvVe6LYM;
        private string actvoDJQ1Q;
        private string wHSvpHNAuX;
        private string m05vYGjWlD;
        private string ESWvAA944q;
        private bool HoJvlJlIj2;
        private bool oIevkO8tCM;
        private bool xfiv8DGBh8;
        private bool GGsv5VDbId;
        private bool MUnvnDcNdZ;
        private bool HJevXPI2og;
        private RectangleF crVvMiIjgp;
        private bool X6VviQyV21;
        private string gtFvSJmoxA;
        private FastReport.Border DT0v7B93XF;
        private FillBase sFCv44MPhV;
        private EventHandler k8Hv1Xs84x;
        private EventHandler sDyvOaFXoA;
        private EventHandler xRivvk15it;
        private EventHandler QNZvNWVHyr;
        private MouseEventHandler MTnvLZGUSN;
        private MouseEventHandler fEqvTh0FfP;
        private MouseEventHandler RnxvsJTUZf;
        private EventHandler It2vtBDfoX;
        private EventHandler HxOvRJfDC3;

        public event EventHandler AfterData
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.xRivvk15it;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.xRivvk15it, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.xRivvk15it;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.xRivvk15it, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler AfterPrint
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler sDyvOaFXoA = this.sDyvOaFXoA;
                while (true)
                {
                    EventHandler comparand = sDyvOaFXoA;
                    EventHandler handler3 = comparand + value;
                    sDyvOaFXoA = Interlocked.CompareExchange<EventHandler>(ref this.sDyvOaFXoA, handler3, comparand);
                    if (ReferenceEquals(sDyvOaFXoA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler sDyvOaFXoA = this.sDyvOaFXoA;
                while (true)
                {
                    EventHandler comparand = sDyvOaFXoA;
                    EventHandler handler3 = comparand - value;
                    sDyvOaFXoA = Interlocked.CompareExchange<EventHandler>(ref this.sDyvOaFXoA, handler3, comparand);
                    if (ReferenceEquals(sDyvOaFXoA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler BeforePrint
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.k8Hv1Xs84x;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.k8Hv1Xs84x, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.k8Hv1Xs84x;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.k8Hv1Xs84x, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler Click
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler qNZvNWVHyr = this.QNZvNWVHyr;
                while (true)
                {
                    EventHandler comparand = qNZvNWVHyr;
                    EventHandler handler3 = comparand + value;
                    qNZvNWVHyr = Interlocked.CompareExchange<EventHandler>(ref this.QNZvNWVHyr, handler3, comparand);
                    if (ReferenceEquals(qNZvNWVHyr, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler qNZvNWVHyr = this.QNZvNWVHyr;
                while (true)
                {
                    EventHandler comparand = qNZvNWVHyr;
                    EventHandler handler3 = comparand - value;
                    qNZvNWVHyr = Interlocked.CompareExchange<EventHandler>(ref this.QNZvNWVHyr, handler3, comparand);
                    if (ReferenceEquals(qNZvNWVHyr, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseDown
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                MouseEventHandler rnxvsJTUZf = this.RnxvsJTUZf;
                while (true)
                {
                    MouseEventHandler comparand = rnxvsJTUZf;
                    MouseEventHandler handler3 = comparand + value;
                    rnxvsJTUZf = Interlocked.CompareExchange<MouseEventHandler>(ref this.RnxvsJTUZf, handler3, comparand);
                    if (ReferenceEquals(rnxvsJTUZf, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MouseEventHandler rnxvsJTUZf = this.RnxvsJTUZf;
                while (true)
                {
                    MouseEventHandler comparand = rnxvsJTUZf;
                    MouseEventHandler handler3 = comparand - value;
                    rnxvsJTUZf = Interlocked.CompareExchange<MouseEventHandler>(ref this.RnxvsJTUZf, handler3, comparand);
                    if (ReferenceEquals(rnxvsJTUZf, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler MouseEnter
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.It2vtBDfoX;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.It2vtBDfoX, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.It2vtBDfoX;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.It2vtBDfoX, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler MouseLeave
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.HxOvRJfDC3;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.HxOvRJfDC3, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.HxOvRJfDC3;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.HxOvRJfDC3, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseMove
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                MouseEventHandler mTnvLZGUSN = this.MTnvLZGUSN;
                while (true)
                {
                    MouseEventHandler comparand = mTnvLZGUSN;
                    MouseEventHandler handler3 = comparand + value;
                    mTnvLZGUSN = Interlocked.CompareExchange<MouseEventHandler>(ref this.MTnvLZGUSN, handler3, comparand);
                    if (ReferenceEquals(mTnvLZGUSN, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MouseEventHandler mTnvLZGUSN = this.MTnvLZGUSN;
                while (true)
                {
                    MouseEventHandler comparand = mTnvLZGUSN;
                    MouseEventHandler handler3 = comparand - value;
                    mTnvLZGUSN = Interlocked.CompareExchange<MouseEventHandler>(ref this.MTnvLZGUSN, handler3, comparand);
                    if (ReferenceEquals(mTnvLZGUSN, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseUp
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                MouseEventHandler objA = this.fEqvTh0FfP;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.fEqvTh0FfP, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MouseEventHandler objA = this.fEqvTh0FfP;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.fEqvTh0FfP, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportComponentBase()
        {
            this.IhhOQQqks6 = new FastReport.Hyperlink(this);
            this.EUnOfAu6aa = "";
            this.vcROmDZMVL = true;
            this.I6JO0WagZE = true;
            this.xfiv8DGBh8 = true;
            this.oIevkO8tCM = true;
            this.GGsv5VDbId = true;
            this.MUnvnDcNdZ = true;
            this.sg2OyPcI3c = FastReport.ShiftMode.Always;
            this.v6JOu07XuW = "";
            this.XnqOruU0L5 = "";
            this.EijOcXu1Jk = "";
            this.evWOzK2UEy = FastReport.PrintOn.SinglePage | FastReport.PrintOn.RepeatedBand | FastReport.PrintOn.EvenPages | FastReport.PrintOn.OddPages | FastReport.PrintOn.LastPage | FastReport.PrintOn.FirstPage;
            this.DrAvZIGVED = "";
            this.m1tv2BayXC = "";
            this.FOUvIoXHHi = "";
            this.pIRvgpBeDJ = "";
            this.igQvVe6LYM = "";
            this.actvoDJQ1Q = "";
            this.wHSvpHNAuX = "";
            this.m05vYGjWlD = "";
            this.ESWvAA944q = "";
            base.SetFlags(Flags.CanGroup, true);
            if (base.BaseName.EndsWith("Object"))
            {
                base.BaseName = base.ClassName.Substring(0, base.ClassName.Length - 6);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void ApplyStyle(FastReport.Style style)
        {
            if (style.ApplyBorder)
            {
                this.Border = style.Border.Clone();
            }
            if (style.ApplyFill)
            {
                this.Fill = style.Fill.Clone();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ReportComponentBase base2 = source as ReportComponentBase;
            this.Printable = base2.Printable;
            this.Exportable = base2.Exportable;
            this.Border = base2.Border.Clone();
            this.Cursor = base2.Cursor;
            this.Fill = base2.Fill.Clone();
            this.Bookmark = base2.Bookmark;
            this.Hyperlink.Assign(base2.Hyperlink);
            this.CanGrow = base2.CanGrow;
            this.CanShrink = base2.CanShrink;
            this.GrowToBottom = base2.GrowToBottom;
            this.ShiftMode = base2.ShiftMode;
            this.v6JOu07XuW = base2.Style;
            this.EvenStyle = base2.EvenStyle;
            this.HoverStyle = base2.HoverStyle;
            this.EvenStylePriority = base2.EvenStylePriority;
            this.PrintOn = base2.PrintOn;
            this.BeforePrintEvent = base2.BeforePrintEvent;
            this.AfterPrintEvent = base2.AfterPrintEvent;
            this.AfterDataEvent = base2.AfterDataEvent;
            this.ClickEvent = base2.ClickEvent;
            this.MouseMoveEvent = base2.MouseMoveEvent;
            this.MouseUpEvent = base2.MouseUpEvent;
            this.MouseDownEvent = base2.MouseDownEvent;
            this.MouseEnterEvent = base2.MouseEnterEvent;
            this.MouseLeaveEvent = base2.MouseLeaveEvent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void AssignFormat(ReportComponentBase source)
        {
            this.Border = source.Border.Clone();
            this.Fill = source.Fill.Clone();
            this.v6JOu07XuW = source.Style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void AssignPreviewEvents(Base source)
        {
            ReportComponentBase base2 = source as ReportComponentBase;
            if (base2 != null)
            {
                this.QNZvNWVHyr = base2.QNZvNWVHyr;
                this.MTnvLZGUSN = base2.MTnvLZGUSN;
                this.fEqvTh0FfP = base2.fEqvTh0FfP;
                this.RnxvsJTUZf = base2.RnxvsJTUZf;
                this.It2vtBDfoX = base2.It2vtBDfoX;
                this.HxOvRJfDC3 = base2.HxOvRJfDC3;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual float CalcHeight() => 
            this.Height;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override unsafe void CheckParent(bool immediately)
        {
            if (((base.Parent is ComponentBase) && (this.IsSelected && (!base.IsAncestor && (this.Dock == DockStyle.None)))) && (immediately || ((this.Left < 0f) || ((this.Left > (base.Parent as ComponentBase).Width) || ((this.Top < 0f) || (this.Top > (base.Parent as ComponentBase).Height))))))
            {
                if (!base.HasFlag(Flags.CanChangeParent))
                {
                    if (this.Left < 0f)
                    {
                        this.Left = 0f;
                    }
                    if (this.Left > (base.Parent as ComponentBase).Width)
                    {
                        this.Left = (base.Parent as ComponentBase).Width - 2f;
                    }
                    if (this.Top < 0f)
                    {
                        this.Top = 0f;
                    }
                    if (this.Top > (base.Parent as ComponentBase).Height)
                    {
                        this.Top = (base.Parent as ComponentBase).Height - 2f;
                    }
                }
                else
                {
                    ObjectCollection allObjects = base.Page.AllObjects;
                    int num = allObjects.Count - 1;
                    while (true)
                    {
                        if (num < 0)
                        {
                            return;
                        }
                        ComponentBase objA = allObjects[num] as ComponentBase;
                        if ((objA != null) && (!ReferenceEquals(objA, this) && ((objA is IParent) && ((objA != null) && (objA as IParent).CanContain(this)))))
                        {
                            int num2 = (!gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM || !base.IsDesigning) ? 4 : BandBase.Pyp2pDaJI5O;
                            if (!(objA is BandBase) ? (((this.AbsLeft > (objA.AbsLeft - 0.0001)) && ((this.AbsLeft < (objA.AbsRight - 0.0001)) && (this.AbsTop > (objA.AbsTop - 0.0001)))) && (this.AbsTop < (objA.AbsBottom - 0.0001))) : ((this.AbsTop > (objA.AbsTop - num2)) && (this.AbsTop < (objA.AbsBottom - 1f))))
                            {
                                if (!ReferenceEquals(base.Parent, objA))
                                {
                                    float absTop = this.AbsTop;
                                    float absLeft = this.AbsLeft;
                                    float num5 = Converter.DecreasePrecision(this.Left - (((int) ((this.Left / base.Page.SnapSize.Width) + 0.0001)) * base.Page.SnapSize.Width), 2);
                                    float num6 = Converter.DecreasePrecision(this.Top - (((int) ((this.Top / base.Page.SnapSize.Height) + 0.0001)) * base.Page.SnapSize.Height), 2);
                                    this.Left = (((int) (((this.AbsLeft - objA.AbsLeft) / base.Page.SnapSize.Width) + 0.0001)) * base.Page.SnapSize.Width) + num5;
                                    this.Top = (((int) (((this.AbsTop - objA.AbsTop) / base.Page.SnapSize.Height) + 0.0001)) * base.Page.SnapSize.Height) + num6;
                                    base.Parent = objA;
                                    RectangleF* efPtr1 = &this.crVvMiIjgp;
                                    efPtr1.X += absLeft - this.AbsLeft;
                                    RectangleF* efPtr2 = &this.crVvMiIjgp;
                                    efPtr2.Y += absTop - this.AbsTop;
                                    if (Math.Abs(this.crVvMiIjgp.X) > base.Page.SnapSize.Width)
                                    {
                                        float num7 = Math.Sign(this.crVvMiIjgp.X) * base.Page.SnapSize.Width;
                                        this.Left += num7;
                                        RectangleF* efPtr3 = &this.crVvMiIjgp;
                                        efPtr3.X -= num7;
                                    }
                                    if (Math.Abs(this.crVvMiIjgp.Y) > base.Page.SnapSize.Height)
                                    {
                                        float num8 = Math.Sign(this.crVvMiIjgp.Y) * base.Page.SnapSize.Height;
                                        this.Top += num8;
                                        RectangleF* efPtr4 = &this.crVvMiIjgp;
                                        efPtr4.Y -= num8 * 0.9f;
                                        return;
                                    }
                                }
                                break;
                            }
                        }
                        num--;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            this.DrawBackground(e);
            base.Draw(e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DrawBackground(FRPaintEventArgs e)
        {
            if ((this.Width >= 0.01) && (this.Height >= 0.01))
            {
                this.Fill.Draw(e, base.AbsBounds);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DrawMarkers(FRPaintEventArgs e)
        {
            if (base.IsDesigning && (this.Border.Lines != BorderLines.All))
            {
                this.nusODKLjAK(e);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DrawMarkers(FRPaintEventArgs e, MarkerStyle style)
        {
            Graphics graphics = e.Graphics;
            if (style != MarkerStyle.Corners)
            {
                if ((Math.Abs(this.Width) > 1f) || (Math.Abs(this.Height) > 1f))
                {
                    graphics.DrawRectangle(Pens.Gainsboro, (float) (this.AbsLeft * e.ScaleX), (float) (this.AbsTop * e.ScaleY), (float) (this.Width * e.ScaleX), (float) (this.Height * e.ScaleY));
                }
            }
            else
            {
                Pen black = Pens.Black;
                int num = (int) Math.Round((double) (this.AbsLeft * e.ScaleX));
                int num2 = (int) Math.Round((double) (this.AbsTop * e.ScaleY));
                int num3 = (int) Math.Round((double) (base.AbsRight * e.ScaleX));
                int num4 = (int) Math.Round((double) (base.AbsBottom * e.ScaleY));
                graphics.DrawLine(black, num, num2, num + 3, num2);
                graphics.DrawLine(black, num, num2, num, num2 + 3);
                graphics.DrawLine(black, num, num4, num + 3, num4);
                graphics.DrawLine(black, num, num4, num, num4 - 3);
                graphics.DrawLine(black, num3, num2, num3 - 3, num2);
                graphics.DrawLine(black, num3, num2, num3, num2 + 3);
                graphics.DrawLine(black, num3, num4, num3 - 3, num4);
                graphics.DrawLine(black, num3, num4, num3, num4 - 3);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void e2aOFHbpZ2()
        {
            this.O6XOwqqUwi(this.HoverStyle);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool e5NObmjQt7() => 
            !(this.Fill is SolidFill) || ((this.Fill as SolidFill).Color != Color.Transparent);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void FinalizeComponent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool FxuOediHOW() => 
            this.Cursor != Cursors.Default;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new ReportComponentBaseMenu(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void GetData()
        {
            this.Hyperlink.GHc2Lfw55xV();
            if (!string.IsNullOrEmpty(this.Bookmark))
            {
                object obj2 = base.Report.Calc(this.Bookmark);
                this.Bookmark = (obj2 == null) ? "" : obj2.ToString();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            if (!string.IsNullOrEmpty(this.Hyperlink.Expression))
            {
                list.Add(this.Hyperlink.Expression);
            }
            if (!string.IsNullOrEmpty(this.Bookmark))
            {
                list.Add(this.Bookmark);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            (!(base.Page is ReportPage) || !(base.Page as ReportPage).IsImperialUnitsUsed) ? base.GetPreferredSize() : new SizeF(Units.Inches * 1f, Units.Inches * 0.2f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
            base.HandleMouseDown(e);
            this.crVvMiIjgp.X = 0f;
            this.crVvMiIjgp.Y = 0f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void InitializeComponent()
        {
            this.Style = this.Style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool IsVisible(FRPaintEventArgs e)
        {
            RectangleF rect = new RectangleF(this.AbsLeft * e.ScaleX, this.AbsTop * e.ScaleY, (this.Width * e.ScaleX) + 1f, (this.Height * e.ScaleY) + 1f);
            return e.Graphics.IsVisible(rect);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void js7OhW8fXS()
        {
            if (!string.IsNullOrEmpty(this.EvenStyle) && (base.Report != null))
            {
                StyleCollection styles = base.Report.Styles;
                int index = styles.IndexOf(this.EvenStyle);
                if (index != -1)
                {
                    FastReport.Style style = styles[index];
                    if (this.EvenStylePriority == StylePriority.UseFill)
                    {
                        this.Fill = style.Fill.Clone();
                    }
                    else
                    {
                        this.ApplyStyle(style);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Ln1Oq6MtXE()
        {
            this.OnAfterData(EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool MLAOWAJIZO() => 
            !this.Border.Equals(new FastReport.Border());

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nusODKLjAK(FRPaintEventArgs  )
        {
            this.DrawMarkers( , gUg4C6qLiXjp1Emnhq7.vhr2KF8YKOj);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void O6XOwqqUwi(string  )
        {
            if (!string.IsNullOrEmpty( ) && (base.Report != null))
            {
                StyleCollection styles = base.Report.Styles;
                int index = styles.IndexOf( );
                if (index != -1)
                {
                    this.ApplyStyle(styles[index]);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnAfterData(EventArgs e)
        {
            if (this.xRivvk15it != null)
            {
                this.xRivvk15it(this, e);
            }
            base.InvokeEvent(this.AfterDataEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnAfterInsert(InsertFrom source)
        {
            if ((this is IHasEditor) && ((source == InsertFrom.NewObject) && gUg4C6qLiXjp1Emnhq7.lr52KKwGX83))
            {
                (this as IHasEditor).InvokeEditor();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnAfterLoad()
        {
            this.Hyperlink.kt12LBVcG51();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnAfterPrint(EventArgs e)
        {
            if (this.sDyvOaFXoA != null)
            {
                this.sDyvOaFXoA(this, e);
            }
            base.InvokeEvent(this.AfterPrintEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnBeforePrint(EventArgs e)
        {
            if (this.k8Hv1Xs84x != null)
            {
                this.k8Hv1Xs84x(this, e);
            }
            base.InvokeEvent(this.BeforePrintEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnClick(EventArgs e)
        {
            if (this.QNZvNWVHyr != null)
            {
                this.QNZvNWVHyr(this, e);
            }
            base.InvokeEvent(this.ClickEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseDown(MouseEventArgs e)
        {
            if (this.RnxvsJTUZf != null)
            {
                this.RnxvsJTUZf(this, e);
            }
            base.InvokeEvent(this.MouseDownEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseEnter(EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.HoverStyle))
            {
                this.SaveStyle();
                this.e2aOFHbpZ2();
                if (base.Page != null)
                {
                    base.Page.Refresh();
                }
            }
            if (this.It2vtBDfoX != null)
            {
                this.It2vtBDfoX(this, e);
            }
            base.InvokeEvent(this.MouseEnterEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseLeave(EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.HoverStyle))
            {
                this.RestoreStyle();
                if (base.Page != null)
                {
                    base.Page.Refresh();
                }
            }
            if (this.HxOvRJfDC3 != null)
            {
                this.HxOvRJfDC3(this, e);
            }
            base.InvokeEvent(this.MouseLeaveEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseMove(MouseEventArgs e)
        {
            if (this.MTnvLZGUSN != null)
            {
                this.MTnvLZGUSN(this, e);
            }
            base.InvokeEvent(this.MouseMoveEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseUp(MouseEventArgs e)
        {
            if (this.fEqvTh0FfP != null)
            {
                this.fEqvTh0FfP(this, e);
            }
            base.InvokeEvent(this.MouseUpEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseWheel(MouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RestoreState()
        {
            base.Bounds = this.crVvMiIjgp;
            this.Visible = this.X6VviQyV21;
            this.Bookmark = this.gtFvSJmoxA;
            this.Hyperlink.XEc2LugcHmA();
            this.Border = this.DT0v7B93XF;
            this.Fill = this.sFCv44MPhV;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RestoreStyle()
        {
            this.Border = this.DT0v7B93XF;
            this.Fill = this.sFCv44MPhV;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SaveState()
        {
            this.crVvMiIjgp = base.Bounds;
            this.X6VviQyV21 = this.Visible;
            this.gtFvSJmoxA = this.Bookmark;
            this.DT0v7B93XF = this.Border;
            this.sFCv44MPhV = this.Fill;
            this.Hyperlink.VAM2Ly8EC08();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SaveStyle()
        {
            this.DT0v7B93XF = this.Border;
            this.sFCv44MPhV = this.Fill;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ReportComponentBase diffObject = writer.DiffObject as ReportComponentBase;
            base.Serialize(writer);
            if (this.Printable != diffObject.Printable)
            {
                writer.WriteBool("Printable", this.Printable);
            }
            if (this.Exportable != diffObject.Exportable)
            {
                writer.WriteBool("Exportable", this.Exportable);
            }
            this.Border.Serialize(writer, "Border", diffObject.Border);
            this.Fill.Serialize(writer, "Fill", diffObject.Fill);
            if (this.Cursor != diffObject.Cursor)
            {
                writer.WriteValue("Cursor", this.Cursor);
            }
            this.Hyperlink.WDl2L64vcnu(writer, diffObject.Hyperlink);
            if (this.Bookmark != diffObject.Bookmark)
            {
                writer.WriteStr("Bookmark", this.Bookmark);
            }
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                if (this.CanGrow != diffObject.CanGrow)
                {
                    writer.WriteBool("CanGrow", this.CanGrow);
                }
                if (this.CanShrink != diffObject.CanShrink)
                {
                    writer.WriteBool("CanShrink", this.CanShrink);
                }
                if (this.GrowToBottom != diffObject.GrowToBottom)
                {
                    writer.WriteBool("GrowToBottom", this.GrowToBottom);
                }
                if (this.ShiftMode != diffObject.ShiftMode)
                {
                    writer.WriteValue("ShiftMode", this.ShiftMode);
                }
                if (this.FlagSerializeStyle && (this.Style != diffObject.Style))
                {
                    writer.WriteStr("Style", this.Style);
                }
                if (this.EvenStyle != diffObject.EvenStyle)
                {
                    writer.WriteStr("EvenStyle", this.EvenStyle);
                }
                if (this.EvenStylePriority != diffObject.EvenStylePriority)
                {
                    writer.WriteValue("EvenStylePriority", this.EvenStylePriority);
                }
                if (this.HoverStyle != diffObject.HoverStyle)
                {
                    writer.WriteStr("HoverStyle", this.HoverStyle);
                }
                if (this.PrintOn != diffObject.PrintOn)
                {
                    writer.WriteValue("PrintOn", this.PrintOn);
                }
                if (this.BeforePrintEvent != diffObject.BeforePrintEvent)
                {
                    writer.WriteStr("BeforePrintEvent", this.BeforePrintEvent);
                }
                if (this.AfterPrintEvent != diffObject.AfterPrintEvent)
                {
                    writer.WriteStr("AfterPrintEvent", this.AfterPrintEvent);
                }
                if (this.AfterDataEvent != diffObject.AfterDataEvent)
                {
                    writer.WriteStr("AfterDataEvent", this.AfterDataEvent);
                }
                if (this.ClickEvent != diffObject.ClickEvent)
                {
                    writer.WriteStr("ClickEvent", this.ClickEvent);
                }
                if (this.MouseMoveEvent != diffObject.MouseMoveEvent)
                {
                    writer.WriteStr("MouseMoveEvent", this.MouseMoveEvent);
                }
                if (this.MouseUpEvent != diffObject.MouseUpEvent)
                {
                    writer.WriteStr("MouseUpEvent", this.MouseUpEvent);
                }
                if (this.MouseDownEvent != diffObject.MouseDownEvent)
                {
                    writer.WriteStr("MouseDownEvent", this.MouseDownEvent);
                }
                if (this.MouseEnterEvent != diffObject.MouseEnterEvent)
                {
                    writer.WriteStr("MouseEnterEvent", this.MouseEnterEvent);
                }
                if (this.MouseLeaveEvent != diffObject.MouseLeaveEvent)
                {
                    writer.WriteStr("MouseLeaveEvent", this.MouseLeaveEvent);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool XMbO3FF1XH() => 
            !this.Hyperlink.Kmf2LHWPZmf(new FastReport.Hyperlink(null));

        [Category("Behavior"), DefaultValue(true)]
        public bool Printable
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vcROmDZMVL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vcROmDZMVL = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool Exportable
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.I6JO0WagZE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.I6JO0WagZE = value;
        }

        [Category("Appearance")]
        public virtual FastReport.Border Border
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zQYOPGYFrx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.zQYOPGYFrx = value;
                if (!string.IsNullOrEmpty(this.Style))
                {
                    this.Style = "";
                }
            }
        }

        [Category("Appearance"), Editor(typeof(FillEditor), typeof(UITypeEditor))]
        public virtual FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DAgOxbeNL5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Fill");
                }
                this.DAgOxbeNL5 = value;
                if (!string.IsNullOrEmpty(this.Style))
                {
                    this.Style = "";
                }
            }
        }

        [Browsable(false)]
        public Color FillColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.Fill is SolidFill) ? (this.Fill as SolidFill).Color : Color.Transparent;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Fill = new SolidFill(value);
        }

        [Category("Appearance")]
        public System.Windows.Forms.Cursor Cursor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HEaOH00LaV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HEaOH00LaV = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Navigation")]
        public string Bookmark
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EUnOfAu6aa;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EUnOfAu6aa = value;
        }

        [Editor(typeof(H2bsc2UPKCunpy6DMX), typeof(UITypeEditor)), Category("Navigation")]
        public FastReport.Hyperlink Hyperlink =>
            this.IhhOQQqks6;

        [DefaultValue(false), Category("Behavior")]
        public bool CanGrow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a1dOdk03M1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.a1dOdk03M1 = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool CanShrink
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uhKO632qAT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uhKO632qAT = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool GrowToBottom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FHlOBi7Tja;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FHlOBi7Tja = value;
        }

        [DefaultValue(1), Category("Behavior")]
        public FastReport.ShiftMode ShiftMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sg2OyPcI3c;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sg2OyPcI3c = value;
        }

        [Editor(typeof(LPMVbGWTGHvNwLS64eQ), typeof(UITypeEditor)), Category("Appearance")]
        public string Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.v6JOu07XuW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.O6XOwqqUwi(value);
                this.v6JOu07XuW = value;
            }
        }

        [Editor(typeof(LPMVbGWTGHvNwLS64eQ), typeof(UITypeEditor)), Category("Appearance")]
        public string EvenStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XnqOruU0L5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.XnqOruU0L5 = value;
        }

        [Category("Appearance"), Editor(typeof(LPMVbGWTGHvNwLS64eQ), typeof(UITypeEditor))]
        public string HoverStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EijOcXu1Jk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EijOcXu1Jk = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public StylePriority EvenStylePriority
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dGxOJKbI3v;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dGxOJKbI3v = value;
        }

        [Editor(typeof(FlagsEditor), typeof(UITypeEditor)), Category("Behavior"), DefaultValue(0x3f)]
        public FastReport.PrintOn PrintOn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.evWOzK2UEy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.evWOzK2UEy = value;
        }

        [Category("Build")]
        public string BeforePrintEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DrAvZIGVED;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DrAvZIGVED = value;
        }

        [Category("Build")]
        public string AfterPrintEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.m1tv2BayXC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.m1tv2BayXC = value;
        }

        [Category("Build")]
        public string AfterDataEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FOUvIoXHHi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FOUvIoXHHi = value;
        }

        [Category("Preview")]
        public string ClickEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pIRvgpBeDJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pIRvgpBeDJ = value;
        }

        [Category("Preview")]
        public string MouseMoveEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.igQvVe6LYM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.igQvVe6LYM = value;
        }

        [Category("Preview")]
        public string MouseUpEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.actvoDJQ1Q;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.actvoDJQ1Q = value;
        }

        [Category("Preview")]
        public string MouseDownEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wHSvpHNAuX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wHSvpHNAuX = value;
        }

        [Category("Preview")]
        public string MouseEnterEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.m05vYGjWlD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.m05vYGjWlD = value;
        }

        [Category("Preview")]
        public string MouseLeaveEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ESWvAA944q;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ESWvAA944q = value;
        }

        [TypeConverter(typeof(UnitsConverter))]
        public override float Left
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Left;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Left = value;
        }

        [TypeConverter(typeof(UnitsConverter))]
        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Top;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Top = value;
        }

        [TypeConverter(typeof(UnitsConverter))]
        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Width = value;
        }

        [TypeConverter(typeof(UnitsConverter))]
        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Height = value;
        }

        [Browsable(false)]
        public bool FlagSimpleBorder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HoJvlJlIj2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HoJvlJlIj2 = value;
        }

        [Browsable(false)]
        public bool FlagUseBorder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oIevkO8tCM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.oIevkO8tCM = value;
        }

        [Browsable(false)]
        public bool FlagUseFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xfiv8DGBh8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xfiv8DGBh8 = value;
        }

        [Browsable(false)]
        public bool FlagPreviewVisible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GGsv5VDbId;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GGsv5VDbId = value;
        }

        [Browsable(false)]
        public bool FlagSerializeStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MUnvnDcNdZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MUnvnDcNdZ = value;
        }

        [Browsable(false)]
        public bool FlagProvidesHyperlinkValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HJevXPI2og;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HJevXPI2og = value;
        }

        internal BandBase Band
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this is BandBase)
                {
                    return (this as BandBase);
                }
                for (Base base2 = base.Parent; base2 != null; base2 = base2.Parent)
                {
                    if (base2 is BandBase)
                    {
                        return (base2 as BandBase);
                    }
                }
                return null;
            }
        }

        internal FastReport.DataBand DataBand
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this is FastReport.DataBand)
                {
                    return (this as FastReport.DataBand);
                }
                Base parent = base.Parent;
                while (true)
                {
                    FastReport.DataBand band;
                    if (parent != null)
                    {
                        if (parent is FastReport.DataBand)
                        {
                            return (parent as FastReport.DataBand);
                        }
                        parent = parent.Parent;
                        continue;
                    }
                    using (IEnumerator enumerator = base.Page.AllObjects.GetEnumerator())
                    {
                        while (true)
                        {
                            if (enumerator.MoveNext())
                            {
                                Base current = (Base) enumerator.Current;
                                if (!(current is FastReport.DataBand))
                                {
                                    continue;
                                }
                                band = current as FastReport.DataBand;
                            }
                            else
                            {
                                break;
                            }
                            break;
                        }
                    }
                    return band;
                }
            }
        }
    }
}

