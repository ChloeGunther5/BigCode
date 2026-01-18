namespace FastReport.Dialog
{
    using FastReport;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public abstract class DialogControl : DialogComponentBase, IHasEditor
    {
        private System.Windows.Forms.Control najBkHG90;
        private string cbyyGLFEO;
        private string WDyuOSC5s;
        private string ioLrlqdcg;
        private string aS2csqbvY;
        private string cd4JPFHXb;
        private string rXvzyEpx3;
        private string uiW2ZaPmVu;
        private string Bog22Qg3KK;
        private string tKB2IroDCX;
        private string Otq2gnefSs;
        private string lpO2VKSmRy;
        private string kRU2oxkV8U;
        private string peD2pYD0im;
        private string FHZ2YhpyOJ;
        private string VU92AlQKsJ;
        private PropertyInfo pZN2l0iaI4;
        private EventHandler qGk2kcnCFw;
        private EventHandler wtd28j132C;
        private EventHandler WHA252so7C;
        private EventHandler kR72ncLA2f;
        private KeyEventHandler o4N2Xa3kQO;
        private KeyPressEventHandler IJ92MhP7bS;
        private KeyEventHandler ybl2ilfB7B;
        private MouseEventHandler pfH2SDuoLc;
        private MouseEventHandler w8D27h16sG;
        private MouseEventHandler yd024ju1mq;
        private EventHandler GiI21FfBec;
        private EventHandler ESl2OYwgTS;
        private EventHandler mg92vfkAX9;
        private EventHandler c042NrhJvs;
        private PaintEventHandler s2D2LxAJjK;

        public event EventHandler Click
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.qGk2kcnCFw;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.qGk2kcnCFw, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.qGk2kcnCFw;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.qGk2kcnCFw, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler DoubleClick
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.wtd28j132C;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.wtd28j132C, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.wtd28j132C;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.wtd28j132C, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler Enter
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.WHA252so7C;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.WHA252so7C, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.WHA252so7C;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.WHA252so7C, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event KeyEventHandler KeyDown
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                KeyEventHandler objA = this.o4N2Xa3kQO;
                while (true)
                {
                    KeyEventHandler comparand = objA;
                    KeyEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<KeyEventHandler>(ref this.o4N2Xa3kQO, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                KeyEventHandler objA = this.o4N2Xa3kQO;
                while (true)
                {
                    KeyEventHandler comparand = objA;
                    KeyEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<KeyEventHandler>(ref this.o4N2Xa3kQO, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event KeyPressEventHandler KeyPress
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                KeyPressEventHandler objA = this.IJ92MhP7bS;
                while (true)
                {
                    KeyPressEventHandler comparand = objA;
                    KeyPressEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<KeyPressEventHandler>(ref this.IJ92MhP7bS, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                KeyPressEventHandler objA = this.IJ92MhP7bS;
                while (true)
                {
                    KeyPressEventHandler comparand = objA;
                    KeyPressEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<KeyPressEventHandler>(ref this.IJ92MhP7bS, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event KeyEventHandler KeyUp
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                KeyEventHandler objA = this.ybl2ilfB7B;
                while (true)
                {
                    KeyEventHandler comparand = objA;
                    KeyEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<KeyEventHandler>(ref this.ybl2ilfB7B, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                KeyEventHandler objA = this.ybl2ilfB7B;
                while (true)
                {
                    KeyEventHandler comparand = objA;
                    KeyEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<KeyEventHandler>(ref this.ybl2ilfB7B, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler Leave
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.kR72ncLA2f;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kR72ncLA2f, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.kR72ncLA2f;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.kR72ncLA2f, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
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
                MouseEventHandler objA = this.pfH2SDuoLc;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.pfH2SDuoLc, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MouseEventHandler objA = this.pfH2SDuoLc;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.pfH2SDuoLc, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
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
                EventHandler objA = this.GiI21FfBec;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.GiI21FfBec, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.GiI21FfBec;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.GiI21FfBec, handler3, comparand);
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
                EventHandler objA = this.ESl2OYwgTS;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.ESl2OYwgTS, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.ESl2OYwgTS;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.ESl2OYwgTS, handler3, comparand);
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
                MouseEventHandler objA = this.w8D27h16sG;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.w8D27h16sG, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MouseEventHandler objA = this.w8D27h16sG;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.w8D27h16sG, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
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
                MouseEventHandler objA = this.yd024ju1mq;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.yd024ju1mq, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                MouseEventHandler objA = this.yd024ju1mq;
                while (true)
                {
                    MouseEventHandler comparand = objA;
                    MouseEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<MouseEventHandler>(ref this.yd024ju1mq, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event PaintEventHandler Paint
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                PaintEventHandler objA = this.s2D2LxAJjK;
                while (true)
                {
                    PaintEventHandler comparand = objA;
                    PaintEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<PaintEventHandler>(ref this.s2D2LxAJjK, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                PaintEventHandler objA = this.s2D2LxAJjK;
                while (true)
                {
                    PaintEventHandler comparand = objA;
                    PaintEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<PaintEventHandler>(ref this.s2D2LxAJjK, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler Resize
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.mg92vfkAX9;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.mg92vfkAX9, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.mg92vfkAX9;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.mg92vfkAX9, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler TextChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.c042NrhJvs;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.c042NrhJvs, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.c042NrhJvs;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.c042NrhJvs, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected DialogControl()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AIQ6ZyXfp(object  , PaintEventArgs  )
        {
            this.OnPaint( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void AttachEvents()
        {
            this.Control.Click += new EventHandler(this.iSLh05J0W);
            this.Control.DoubleClick += new EventHandler(this.MCnFbvArZ);
            this.Control.Enter += new EventHandler(this.Sl1D8B6m9);
            this.Control.Leave += new EventHandler(this.qYRq6ymOo);
            this.Control.KeyDown += new KeyEventHandler(this.CWcKuYT40);
            this.Control.KeyPress += new KeyPressEventHandler(this.YqdaEKH5W);
            this.Control.KeyUp += new KeyEventHandler(this.c4kmqdWUF);
            this.Control.MouseDown += new MouseEventHandler(this.rCO0976uP);
            this.Control.MouseMove += new MouseEventHandler(this.Lm6Pn2TZ3);
            this.Control.MouseUp += new MouseEventHandler(this.JTRHP8op6);
            this.Control.MouseEnter += new EventHandler(this.ecwxFts0V);
            this.Control.MouseLeave += new EventHandler(this.nulfChfRQ);
            this.Control.Resize += new EventHandler(this.k2TQA9Fkv);
            this.Control.TextChanged += new EventHandler(this.yDCdGbaaV);
            this.Control.Paint += new PaintEventHandler(this.AIQ6ZyXfp);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void c4kmqdWUF(object  , KeyEventArgs  )
        {
            this.OnKeyUp( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void CheckParent(bool immediately)
        {
            if ((this.IsSelected && (!base.IsAncestor && base.HasFlag(Flags.CanChangeParent))) && (immediately || (!(base.Parent is DialogPage) && ((this.Left < 0f) || ((this.Left > (base.Parent as ComponentBase).Width) || ((this.Top < 0f) || (this.Top > (base.Parent as ComponentBase).Height)))))))
            {
                ObjectCollection allObjects = base.Page.AllObjects;
                int index = 0;
                while (true)
                {
                    if (index >= allObjects.Count)
                    {
                        allObjects.Insert(0, base.Page);
                        index = allObjects.Count - 1;
                        while (index >= 0)
                        {
                            ComponentBase objB = allObjects[index] as ComponentBase;
                            if ((objB as IParent).CanContain(this) && ((this.AbsLeft > (objB.AbsLeft - 0.0001)) && ((this.AbsLeft < (objB.AbsRight - 0.0001)) && ((this.AbsTop > (objB.AbsTop - 0.0001)) && (this.AbsTop < (objB.AbsBottom - 0.0001))))))
                            {
                                if (ReferenceEquals(base.Parent, objB))
                                {
                                    break;
                                }
                                this.Left = ((int) Math.Round((double) ((this.AbsLeft - objB.AbsLeft) / base.Page.SnapSize.Width))) * base.Page.SnapSize.Width;
                                this.Top = ((int) Math.Round((double) ((this.AbsTop - objB.AbsTop) / base.Page.SnapSize.Height))) * base.Page.SnapSize.Height;
                                base.Parent = objB;
                                return;
                            }
                            index--;
                        }
                        break;
                    }
                    if ((allObjects[index] is ParentControl) && !ReferenceEquals(allObjects[index], this))
                    {
                        index++;
                        continue;
                    }
                    allObjects.RemoveAt(index);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CWcKuYT40(object  , KeyEventArgs  )
        {
            this.OnKeyDown( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void DetachEvents()
        {
            this.Control.Click -= new EventHandler(this.iSLh05J0W);
            this.Control.DoubleClick -= new EventHandler(this.MCnFbvArZ);
            this.Control.Enter -= new EventHandler(this.Sl1D8B6m9);
            this.Control.Leave -= new EventHandler(this.qYRq6ymOo);
            this.Control.KeyDown -= new KeyEventHandler(this.CWcKuYT40);
            this.Control.KeyPress -= new KeyPressEventHandler(this.YqdaEKH5W);
            this.Control.KeyUp -= new KeyEventHandler(this.c4kmqdWUF);
            this.Control.MouseDown -= new MouseEventHandler(this.rCO0976uP);
            this.Control.MouseMove -= new MouseEventHandler(this.Lm6Pn2TZ3);
            this.Control.MouseUp -= new MouseEventHandler(this.JTRHP8op6);
            this.Control.MouseEnter -= new EventHandler(this.ecwxFts0V);
            this.Control.MouseLeave -= new EventHandler(this.nulfChfRQ);
            this.Control.Resize -= new EventHandler(this.k2TQA9Fkv);
            this.Control.TextChanged -= new EventHandler(this.yDCdGbaaV);
            this.Control.Paint -= new PaintEventHandler(this.AIQ6ZyXfp);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                this.Control.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            if ((this.Control.Width > 0) && (this.Control.Height > 0))
            {
                using (Bitmap bitmap = FNF0rwJJ4ldsuMELpeu.z63ISE3uU4q(this.Control, true))
                {
                    e.Graphics.DrawImage(bitmap, (int) this.AbsLeft, (int) this.AbsTop);
                }
            }
            base.Draw(e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawSelection(FRPaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            bool flag = base.Report.Designer.SelectedObjects.IndexOf(this) == 0;
            Pen p = flag ? Pens.Black : Pens.White;
            Brush b = flag ? Brushes.White : Brushes.Black;
            SelectionPoint[] selectionPoints = this.GetSelectionPoints();
            graphics.DrawRectangle(e.Cache.GetPen(Color.Gray, 1f, DashStyle.Dot), (float) (this.AbsLeft - 2f), (float) (this.AbsTop - 2f), (float) (this.Width + 3f), (float) (this.Height + 3f));
            if (selectionPoints.Length == 1)
            {
                base.DrawSelectionPoint(e, p, b, selectionPoints[0].X, selectionPoints[0].Y);
            }
            else
            {
                foreach (SelectionPoint point in selectionPoints)
                {
                    base.DrawSelectionPoint(e, p, b, point.X, point.Y);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void DrawSelectionPoint(Graphics g, Pen p, Brush b, float x, float y)
        {
            x = (int) x;
            y = (int) y;
            g.FillRectangle(b, (float) (x - 2f), (float) (y - 2f), (float) 5f, (float) 5f);
            g.DrawLine(p, (float) (x - 2f), (float) (y - 3f), (float) (x + 2f), (float) (y - 3f));
            g.DrawLine(p, (float) (x - 2f), (float) (y + 3f), (float) (x + 2f), (float) (y + 3f));
            g.DrawLine(p, (float) (x - 3f), (float) (y - 2f), (float) (x - 3f), (float) (y + 2f));
            g.DrawLine(p, (float) (x + 3f), (float) (y - 2f), (float) (x + 3f), (float) (y + 2f));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ecwxFts0V(object  , EventArgs  )
        {
            this.OnMouseEnter( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void FinalizeControl()
        {
            this.DetachEvents();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Focus()
        {
            this.Control.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft - 2f, this.AbsTop - 2f, SizingPoint.LeftTop), new SelectionPoint((this.AbsLeft + this.Width) + 1f, this.AbsTop - 2f, SizingPoint.RightTop), new SelectionPoint(this.AbsLeft - 2f, (this.AbsTop + this.Height) + 1f, SizingPoint.LeftBottom), new SelectionPoint((this.AbsLeft + this.Width) + 1f, (this.AbsTop + this.Height) + 1f, SizingPoint.RightBottom), new SelectionPoint(this.AbsLeft + (this.Width / 2f), this.AbsTop - 2f, SizingPoint.TopCenter), new SelectionPoint(this.AbsLeft + (this.Width / 2f), (this.AbsTop + this.Height) + 1f, SizingPoint.BottomCenter), new SelectionPoint(this.AbsLeft - 2f, this.AbsTop + (this.Height / 2f), SizingPoint.LeftCenter), new SelectionPoint((this.AbsLeft + this.Width) + 1f, this.AbsTop + (this.Height / 2f), SizingPoint.RightCenter) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Hide()
        {
            this.Control.Hide();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void InitializeControl()
        {
            this.AttachEvents();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            base.Report.Designer.hAp27oTompN().IlF2Vh7kYZT();
            if (!string.IsNullOrEmpty(this.ClickEvent))
            {
                base.Report.RdWgMqf6b8O().DNujmlZcj7j(this.ClickEvent);
                return false;
            }
            string str = this.Name + "_Click";
            if (!base.Report.RdWgMqf6b8O().oXxjmnDuISb(typeof(EventHandler), str))
            {
                return false;
            }
            this.ClickEvent = str;
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iSLh05J0W(object  , EventArgs  )
        {
            this.OnClick( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JTRHP8op6(object  , MouseEventArgs  )
        {
            this.OnMouseUp( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k2TQA9Fkv(object  , EventArgs  )
        {
            this.OnResize( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Lm6Pn2TZ3(object  , MouseEventArgs  )
        {
            this.OnMouseMove( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MCnFbvArZ(object  , EventArgs  )
        {
            this.OnDoubleClick( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nulfChfRQ(object  , EventArgs  )
        {
            this.OnMouseLeave( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            base.OnBeforeInsert(flags);
            try
            {
                this.Text = base.BaseName;
            }
            catch
            {
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnClick(EventArgs e)
        {
            if (this.qGk2kcnCFw != null)
            {
                this.qGk2kcnCFw(this, e);
            }
            base.InvokeEvent(this.ClickEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnDoubleClick(EventArgs e)
        {
            if (this.wtd28j132C != null)
            {
                this.wtd28j132C(this, e);
            }
            base.InvokeEvent(this.DoubleClickEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void OnEnabledChanged()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnEnter(EventArgs e)
        {
            if (this.WHA252so7C != null)
            {
                this.WHA252so7C(this, e);
            }
            base.InvokeEvent(this.EnterEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnKeyDown(KeyEventArgs e)
        {
            if (this.o4N2Xa3kQO != null)
            {
                this.o4N2Xa3kQO(this, e);
            }
            base.InvokeEvent(this.KeyDownEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnKeyPress(KeyPressEventArgs e)
        {
            if (this.IJ92MhP7bS != null)
            {
                this.IJ92MhP7bS(this, e);
            }
            base.InvokeEvent(this.KeyPressEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnKeyUp(KeyEventArgs e)
        {
            if (this.ybl2ilfB7B != null)
            {
                this.ybl2ilfB7B(this, e);
            }
            base.InvokeEvent(this.KeyUpEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnLeave(EventArgs e)
        {
            if (this.kR72ncLA2f != null)
            {
                this.kR72ncLA2f(this, e);
            }
            base.InvokeEvent(this.LeaveEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseDown(MouseEventArgs e)
        {
            if (this.pfH2SDuoLc != null)
            {
                this.pfH2SDuoLc(this, e);
            }
            base.InvokeEvent(this.MouseDownEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseEnter(EventArgs e)
        {
            if (this.GiI21FfBec != null)
            {
                this.GiI21FfBec(this, e);
            }
            base.InvokeEvent(this.MouseEnterEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseLeave(EventArgs e)
        {
            if (this.ESl2OYwgTS != null)
            {
                this.ESl2OYwgTS(this, e);
            }
            base.InvokeEvent(this.MouseLeaveEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseMove(MouseEventArgs e)
        {
            if (this.w8D27h16sG != null)
            {
                this.w8D27h16sG(this, e);
            }
            base.InvokeEvent(this.MouseMoveEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnMouseUp(MouseEventArgs e)
        {
            if (this.yd024ju1mq != null)
            {
                this.yd024ju1mq(this, e);
            }
            base.InvokeEvent(this.MouseUpEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnPaint(PaintEventArgs e)
        {
            if (this.s2D2LxAJjK != null)
            {
                this.s2D2LxAJjK(this, e);
            }
            base.InvokeEvent(this.PaintEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnResize(EventArgs e)
        {
            if (this.mg92vfkAX9 != null)
            {
                this.mg92vfkAX9(this, e);
            }
            base.InvokeEvent(this.ResizeEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnTextChanged(EventArgs e)
        {
            if (this.c042NrhJvs != null)
            {
                this.c042NrhJvs(this, e);
            }
            base.InvokeEvent(this.TextChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qYRq6ymOo(object  , EventArgs  )
        {
            this.OnLeave( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rCO0976uP(object  , MouseEventArgs  )
        {
            this.OnMouseDown( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            DialogControl diffObject = writer.DiffObject as DialogControl;
            base.Serialize(writer);
            if (this.BackColor != diffObject.BackColor)
            {
                writer.WriteValue("BackColor", this.BackColor);
            }
            if (this.Cursor != diffObject.Cursor)
            {
                writer.WriteValue("Cursor", this.Cursor);
            }
            if (this.Enabled != diffObject.Enabled)
            {
                writer.WriteBool("Enabled", this.Enabled);
            }
            if (!this.Font.Equals(diffObject.Font))
            {
                writer.WriteValue("Font", this.Font);
            }
            if (this.ForeColor != diffObject.ForeColor)
            {
                writer.WriteValue("ForeColor", this.ForeColor);
            }
            if (this.RightToLeft != diffObject.RightToLeft)
            {
                writer.WriteValue("RightToLeft", this.RightToLeft);
            }
            writer.WriteInt("TabIndex", this.TabIndex);
            if (this.TabStop != diffObject.TabStop)
            {
                writer.WriteBool("TabStop", this.TabStop);
            }
            if (this.Text != diffObject.Text)
            {
                writer.WriteStr("Text", this.Text);
            }
            if (this.ClickEvent != diffObject.ClickEvent)
            {
                writer.WriteStr("ClickEvent", this.ClickEvent);
            }
            if (this.DoubleClickEvent != diffObject.DoubleClickEvent)
            {
                writer.WriteStr("DoubleClickEvent", this.DoubleClickEvent);
            }
            if (this.EnterEvent != diffObject.EnterEvent)
            {
                writer.WriteStr("EnterEvent", this.EnterEvent);
            }
            if (this.LeaveEvent != diffObject.LeaveEvent)
            {
                writer.WriteStr("LeaveEvent", this.LeaveEvent);
            }
            if (this.KeyDownEvent != diffObject.KeyDownEvent)
            {
                writer.WriteStr("KeyDownEvent", this.KeyDownEvent);
            }
            if (this.KeyPressEvent != diffObject.KeyPressEvent)
            {
                writer.WriteStr("KeyPressEvent", this.KeyPressEvent);
            }
            if (this.KeyUpEvent != diffObject.KeyUpEvent)
            {
                writer.WriteStr("KeyUpEvent", this.KeyUpEvent);
            }
            if (this.MouseDownEvent != diffObject.MouseDownEvent)
            {
                writer.WriteStr("MouseDownEvent", this.MouseDownEvent);
            }
            if (this.MouseMoveEvent != diffObject.MouseMoveEvent)
            {
                writer.WriteStr("MouseMoveEvent", this.MouseMoveEvent);
            }
            if (this.MouseUpEvent != diffObject.MouseUpEvent)
            {
                writer.WriteStr("MouseUpEvent", this.MouseUpEvent);
            }
            if (this.MouseEnterEvent != diffObject.MouseEnterEvent)
            {
                writer.WriteStr("MouseEnterEvent", this.MouseEnterEvent);
            }
            if (this.MouseLeaveEvent != diffObject.MouseLeaveEvent)
            {
                writer.WriteStr("MouseLeaveEvent", this.MouseLeaveEvent);
            }
            if (this.ResizeEvent != diffObject.ResizeEvent)
            {
                writer.WriteStr("ResizeEvent", this.ResizeEvent);
            }
            if (this.TextChangedEvent != diffObject.TextChangedEvent)
            {
                writer.WriteStr("TextChangedEvent", this.TextChangedEvent);
            }
            if (this.PaintEvent != diffObject.PaintEvent)
            {
                writer.WriteStr("PaintEvent", this.PaintEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetParent(Base value)
        {
            base.SetParent(value);
            if (base.Parent is DialogPage)
            {
                this.Control.Parent = (base.Parent as DialogPage).Form;
            }
            else if (base.Parent is ParentControl)
            {
                this.Control.Parent = (base.Parent as ParentControl).Control;
            }
            else if (base.Parent == null)
            {
                this.Control.Parent = null;
            }
            if (this.Control.Parent != null)
            {
                this.Control.BringToFront();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual bool ShouldSerializeBackColor() => 
            this.BackColor != SystemColors.Control;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual bool ShouldSerializeCursor() => 
            this.Cursor != Cursors.Default;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual bool ShouldSerializeFont() => 
            (this.Font.Name != "Tahoma") || ((this.Font.Size != 8f) || (this.Font.Style != FontStyle.Regular));

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual bool ShouldSerializeForeColor() => 
            this.ForeColor != SystemColors.ControlText;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show()
        {
            this.Control.Show();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Sl1D8B6m9(object  , EventArgs  )
        {
            this.OnEnter( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yDCdGbaaV(object  , EventArgs  )
        {
            this.OnTextChanged( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YqdaEKH5W(object  , KeyPressEventArgs  )
        {
            this.OnKeyPress( );
        }

        [Browsable(false)]
        public System.Windows.Forms.Control Control
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.najBkHG90;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.najBkHG90 = value;
        }

        [Category("Appearance"), Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public virtual Color BackColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.BackColor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.BackColor = value;
        }

        [Category("Appearance")]
        public System.Windows.Forms.Cursor Cursor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.Cursor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.Cursor = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool Enabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.Enabled;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Control.Enabled = value;
                this.OnEnabledChanged();
            }
        }

        [Category("Appearance")]
        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.Font;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.Font = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor)), Category("Appearance")]
        public virtual Color ForeColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.ForeColor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.ForeColor = value;
        }

        [DefaultValue(0), Category("Appearance")]
        public System.Windows.Forms.RightToLeft RightToLeft
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.RightToLeft;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.RightToLeft = value;
        }

        [DefaultValue(0), Category("Behavior")]
        public int TabIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.TabIndex;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.TabIndex = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool TabStop
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.TabStop;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.TabStop = value;
        }

        [Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Category("Data")]
        public virtual string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.Text = value;
        }

        [Category("Layout")]
        public override DockStyle Dock
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.Dock;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.Dock = value;
        }

        [Category("Layout")]
        public override AnchorStyles Anchor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Control.Anchor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Control.Anchor = value;
        }

        [Category("Behavior")]
        public override bool Visible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Visible;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Visible = value;
                this.Control.Visible = value;
            }
        }

        [Browsable(false)]
        public PropertyInfo BindableProperty
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pZN2l0iaI4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pZN2l0iaI4 = value;
        }

        [Category("Events")]
        public string ClickEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cbyyGLFEO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cbyyGLFEO = value;
        }

        [Category("Events")]
        public string DoubleClickEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WDyuOSC5s;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WDyuOSC5s = value;
        }

        [Category("Events")]
        public string EnterEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ioLrlqdcg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ioLrlqdcg = value;
        }

        [Category("Events")]
        public string LeaveEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aS2csqbvY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aS2csqbvY = value;
        }

        [Category("Events")]
        public string KeyDownEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cd4JPFHXb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cd4JPFHXb = value;
        }

        [Category("Events")]
        public string KeyPressEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rXvzyEpx3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rXvzyEpx3 = value;
        }

        [Category("Events")]
        public string KeyUpEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uiW2ZaPmVu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uiW2ZaPmVu = value;
        }

        [Category("Events")]
        public string MouseDownEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Bog22Qg3KK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Bog22Qg3KK = value;
        }

        [Category("Events")]
        public string MouseMoveEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tKB2IroDCX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tKB2IroDCX = value;
        }

        [Category("Events")]
        public string MouseUpEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Otq2gnefSs;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Otq2gnefSs = value;
        }

        [Category("Events")]
        public string MouseEnterEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lpO2VKSmRy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lpO2VKSmRy = value;
        }

        [Category("Events")]
        public string MouseLeaveEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kRU2oxkV8U;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kRU2oxkV8U = value;
        }

        [Category("Events")]
        public string ResizeEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.peD2pYD0im;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.peD2pYD0im = value;
        }

        [Category("Events")]
        public string TextChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FHZ2YhpyOJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FHZ2YhpyOJ = value;
        }

        [Category("Events")]
        public string PaintEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VU92AlQKsJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VU92AlQKsJ = value;
        }

        public override float Left
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) this.Control.Left;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontMove))
                {
                    this.Control.Left = (int) value;
                }
            }
        }

        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) this.Control.Top;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontMove))
                {
                    this.Control.Top = (int) value;
                }
            }
        }

        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) this.Control.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontResize))
                {
                    this.Control.Width = (int) value;
                }
            }
        }

        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) this.Control.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontResize))
                {
                    this.Control.Height = (int) value;
                }
            }
        }
    }
}

