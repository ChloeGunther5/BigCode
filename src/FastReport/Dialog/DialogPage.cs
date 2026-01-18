namespace FastReport.Dialog
{
    using DdRGmDy1TIwgp4PT61u;
    using FastReport;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using RRXYovRvd6gPcO3FmLn;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class DialogPage : PageBase, IParent
    {
        private ButtonControl yHb2IeYCN1g;
        private ButtonControl mly2IbT1oai;
        private System.Windows.Forms.Form jpm2IwrMPPW;
        private DialogComponentCollection Syb2Ihs7eAK;
        private Bitmap esV2IFEo4TM;
        private string ihT2IDm745O;
        private string SvF2Iq356S9;
        private string lUH2IKDMJF0;
        private string QN32IacXelD;
        private string iPO2ImAYMoM;
        private string Kwg2I0faYfK;
        private DialogControl OQd2IPof671;
        private Color XEg2IHgcjkf;
        private Timer Xpt2IxZ2oUs;
        private int KhP2IfHicjf;
        private bool mh32IQEskyy;
        private EventHandler rN72Idavdo4;
        private FormClosedEventHandler qTX2I6gh0s2;
        private FormClosingEventHandler aNj2IBjyWjK;
        private EventHandler Dv12Iy4VtmX;
        private EventHandler x1b2IuR5MOW;
        private PaintEventHandler Ym22IriOMXh;

        public event FormClosedEventHandler FormClosed
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                FormClosedEventHandler objA = this.qTX2I6gh0s2;
                while (true)
                {
                    FormClosedEventHandler comparand = objA;
                    FormClosedEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<FormClosedEventHandler>(ref this.qTX2I6gh0s2, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                FormClosedEventHandler objA = this.qTX2I6gh0s2;
                while (true)
                {
                    FormClosedEventHandler comparand = objA;
                    FormClosedEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<FormClosedEventHandler>(ref this.qTX2I6gh0s2, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event FormClosingEventHandler FormClosing
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                FormClosingEventHandler objA = this.aNj2IBjyWjK;
                while (true)
                {
                    FormClosingEventHandler comparand = objA;
                    FormClosingEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<FormClosingEventHandler>(ref this.aNj2IBjyWjK, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                FormClosingEventHandler objA = this.aNj2IBjyWjK;
                while (true)
                {
                    FormClosingEventHandler comparand = objA;
                    FormClosingEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<FormClosingEventHandler>(ref this.aNj2IBjyWjK, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler Load
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.rN72Idavdo4;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.rN72Idavdo4, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.rN72Idavdo4;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.rN72Idavdo4, handler3, comparand);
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
                PaintEventHandler objA = this.Ym22IriOMXh;
                while (true)
                {
                    PaintEventHandler comparand = objA;
                    PaintEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<PaintEventHandler>(ref this.Ym22IriOMXh, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                PaintEventHandler objA = this.Ym22IriOMXh;
                while (true)
                {
                    PaintEventHandler comparand = objA;
                    PaintEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<PaintEventHandler>(ref this.Ym22IriOMXh, handler3, comparand);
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
                EventHandler objA = this.x1b2IuR5MOW;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.x1b2IuR5MOW, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.x1b2IuR5MOW;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.x1b2IuR5MOW, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler Shown
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.Dv12Iy4VtmX;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.Dv12Iy4VtmX, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.Dv12Iy4VtmX;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.Dv12Iy4VtmX, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DialogPage()
        {
            this.Syb2Ihs7eAK = new DialogComponentCollection(this);
            this.jpm2IwrMPPW = new System.Windows.Forms.Form();
            this.jpm2IwrMPPW.ShowIcon = false;
            this.jpm2IwrMPPW.ShowInTaskbar = false;
            this.jpm2IwrMPPW.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.jpm2IwrMPPW.MinimizeBox = false;
            this.jpm2IwrMPPW.MaximizeBox = false;
            this.jpm2IwrMPPW.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.mh32IQEskyy = false;
            base.BaseName = "Form";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void AddChild(Base child)
        {
            if (child is DialogComponentBase)
            {
                this.Syb2Ihs7eAK.Add(child as DialogComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string Am62Ivs6gRV(string  )
        {
            if (base.Report.FindObject( ) == null)
            {
                return  ;
            }
            int num = 1;
            while (base.Report.FindObject(  + num.ToString()) != null)
            {
                num++;
            }
            return (  + num.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ARV2IRgVwEO(object  , EventArgs  )
        {
            this.OnShown( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void BUT2IGORE9a()
        {
            this.Form.Load -= new EventHandler(this.IuL2ITR7DKo);
            this.Form.FormClosed -= new FormClosedEventHandler(this.pGR2IsmhWuK);
            this.Form.FormClosing -= new FormClosingEventHandler(this.x4q2Itap2su);
            this.Form.Shown -= new EventHandler(this.ARV2IRgVwEO);
            this.Form.Resize -= new EventHandler(this.X0S2ICk9uV7);
            this.Form.Paint -= new PaintEventHandler(this.tVd2IjbDxyu);
            foreach (Base base2 in base.AllObjects)
            {
                if (base2 is DialogControl)
                {
                    (base2 as DialogControl).FinalizeControl();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool CanContain(Base child) => 
            child is DialogComponentBase;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                this.Form.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawSelection(FRPaintEventArgs e)
        {
            Pen pen = e.Cache.GetPen(Color.Gray, 1f, DashStyle.Dot);
            e.Graphics.DrawRectangle(pen, (float) (-this.equ2I4Kx0js().X - 2), (float) (-this.equ2I4Kx0js().Y - 2), this.Width + 3f, this.Height + 3f);
            foreach (SelectionPoint point in this.GetSelectionPoints())
            {
                this.hy12IOleY1n(e.Graphics, point.X, point.Y);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ECd2I9pQT0H()
        {
            this.Form.Hide();
            this.Form.StartPosition = FormStartPosition.CenterScreen;
            this.Form.Load += new EventHandler(this.IuL2ITR7DKo);
            this.Form.FormClosed += new FormClosedEventHandler(this.pGR2IsmhWuK);
            this.Form.FormClosing += new FormClosingEventHandler(this.x4q2Itap2su);
            this.Form.Shown += new EventHandler(this.ARV2IRgVwEO);
            this.Form.Resize += new EventHandler(this.X0S2ICk9uV7);
            this.Form.Paint += new PaintEventHandler(this.tVd2IjbDxyu);
            foreach (Base base2 in base.AllObjects)
            {
                if (base2 is DialogControl)
                {
                    (base2 as DialogControl).InitializeControl();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe Point equ2I4Kx0js()
        {
            Point p = new Point(0, 0);
            p = this.Form.PointToScreen(p);
            Point* pointPtr1 = &p;
            pointPtr1.X -= this.Form.Left;
            Point* pointPtr2 = &p;
            pointPtr2.Y -= this.Form.Top;
            return p;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void GetChildObjects(ObjectCollection list)
        {
            foreach (DialogComponentBase base2 in this.Syb2Ihs7eAK)
            {
                list.Add(base2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual int GetChildOrder(Base child) => 
            this.Syb2Ihs7eAK.IndexOf(child as DialogComponentBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetPageDesignerType() => 
            typeof(xrZu6LynThogyDBA4el);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint((this.Width - this.equ2I4Kx0js().X) + 1f, (this.Height - this.equ2I4Kx0js().Y) + 1f, SizingPoint.RightBottom), new SelectionPoint((this.Width / 2f) - this.equ2I4Kx0js().X, (this.Height - this.equ2I4Kx0js().Y) + 1f, SizingPoint.BottomCenter), new SelectionPoint((this.Width - this.equ2I4Kx0js().X) + 1f, (this.Height / 2f) - this.equ2I4Kx0js().Y, SizingPoint.RightCenter) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gKx2INABZB5(object  , EventArgs  )
        {
            this.AcceptButton = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDoubleClick()
        {
            base.Report.Designer.hAp27oTompN().IlF2Vh7kYZT();
            if (!string.IsNullOrEmpty(this.LoadEvent))
            {
                base.Report.RdWgMqf6b8O().DNujmlZcj7j(this.LoadEvent);
            }
            else
            {
                string str = this.Name + "_Load";
                if (base.Report.RdWgMqf6b8O().oXxjmnDuISb(typeof(EventHandler), str))
                {
                    this.LoadEvent = str;
                    base.Report.Designer.SetModified(null, "Change");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
            e.Handled = true;
            e.Mode = WorkspaceMode2.SelectionRect;
            e.ActiveObject = this;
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
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
            base.HandleMouseUp(e);
            if (e.Mode == WorkspaceMode2.SelectionRect)
            {
                SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
                selectedObjects.Clear();
                foreach (DialogComponentBase base2 in this.Controls)
                {
                    e.Handled = false;
                    base2.HandleMouseUp(e);
                    if (e.Handled)
                    {
                        selectedObjects.Add(base2);
                    }
                }
                if (selectedObjects.Count == 0)
                {
                    selectedObjects.Add(this);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hy12IOleY1n(Graphics  , float  , float  )
        {
              = (int)  ;
              = (int)  ;
            Pen black = Pens.Black;
             .FillRectangle(Brushes.White, (float) (  - 2f), (float) (  - 2f), (float) 5f, (float) 5f);
             .DrawLine(black, (float) (  - 2f), (float) (  - 3f), (float) (  + 2f), (float) (  - 3f));
             .DrawLine(black, (float) (  - 2f), (float) (  + 3f), (float) (  + 2f), (float) (  + 3f));
             .DrawLine(black, (float) (  - 3f), (float) (  - 2f), (float) (  - 3f), (float) (  + 2f));
             .DrawLine(black, (float) (  + 3f), (float) (  - 2f), (float) (  + 3f), (float) (  + 2f));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IuL2ITR7DKo(object  , EventArgs  )
        {
            this.OnLoad( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Jp02ISLrHp3() => 
            this.BackColor != SystemColors.Control;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnFormClosed(FormClosedEventArgs e)
        {
            if (this.qTX2I6gh0s2 != null)
            {
                this.qTX2I6gh0s2(this, e);
            }
            base.InvokeEvent(this.FormClosedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.jpm2IwrMPPW.DialogResult == DialogResult.OK)
            {
                this.qtG2IEvY9Cy(null);
                foreach (Base base2 in base.AllObjects)
                {
                    DataFilterBaseControl control = base2 as DataFilterBaseControl;
                    if ((control != null) && control.Enabled)
                    {
                        try
                        {
                            if (control.AutoFilter)
                            {
                                control.FilterData();
                            }
                            control.CTSguGfZOn();
                        }
                        catch
                        {
                            this.qtG2IEvY9Cy(control);
                        }
                    }
                    if (this.OQd2IPof671 != null)
                    {
                        e.Cancel = true;
                        break;
                    }
                }
            }
            if (this.aNj2IBjyWjK != null)
            {
                this.aNj2IBjyWjK(this, e);
            }
            base.InvokeEvent(this.FormClosingEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnLoad(EventArgs e)
        {
            if (this.rN72Idavdo4 != null)
            {
                this.rN72Idavdo4(this, e);
            }
            base.InvokeEvent(this.LoadEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnPaint(PaintEventArgs e)
        {
            if (this.Ym22IriOMXh != null)
            {
                this.Ym22IriOMXh(this, e);
            }
            base.InvokeEvent(this.PaintEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnResize(EventArgs e)
        {
            if (this.x1b2IuR5MOW != null)
            {
                this.x1b2IuR5MOW(this, e);
            }
            base.InvokeEvent(this.ResizeEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnShown(EventArgs e)
        {
            if (this.Dv12Iy4VtmX != null)
            {
                this.Dv12Iy4VtmX(this, e);
            }
            base.InvokeEvent(this.ShownEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pGR2IsmhWuK(object  , FormClosedEventArgs  )
        {
            this.OnFormClosed( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Qlj2I7xZ3FA() => 
            (this.Font.Name != "Tahoma") || ((this.Font.Size != 8f) || (this.Font.Style != FontStyle.Regular));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qtG2IEvY9Cy(DialogControl  )
        {
            this.OQd2IPof671 =  ;
            if (  != null)
            {
                 .Focus();
                if (this.Xpt2IxZ2oUs == null)
                {
                    this.KhP2IfHicjf = 0;
                    this.XEg2IHgcjkf = this.OQd2IPof671.BackColor;
                    this.Xpt2IxZ2oUs = new Timer();
                    this.Xpt2IxZ2oUs.Interval = 300;
                    this.Xpt2IxZ2oUs.Tick += new EventHandler(this.Y1y2IUdKKWh);
                    this.Xpt2IxZ2oUs.Start();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RemoveChild(Base child)
        {
            if (child is DialogComponentBase)
            {
                this.Syb2Ihs7eAK.Remove(child as DialogComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            DialogPage diffObject = writer.DiffObject as DialogPage;
            base.Serialize(writer);
            if (!ReferenceEquals(this.AcceptButton, diffObject.AcceptButton))
            {
                writer.WriteRef("AcceptButton", this.AcceptButton);
            }
            if (!ReferenceEquals(this.CancelButton, diffObject.CancelButton))
            {
                writer.WriteRef("CancelButton", this.CancelButton);
            }
            if (this.BackColor != diffObject.BackColor)
            {
                writer.WriteValue("BackColor", this.BackColor);
            }
            if (!this.Font.Equals(diffObject.Font))
            {
                writer.WriteValue("Font", this.Font);
            }
            if (this.FormBorderStyle != diffObject.FormBorderStyle)
            {
                writer.WriteValue("FormBorderStyle", this.FormBorderStyle);
            }
            if (this.RightToLeft != diffObject.RightToLeft)
            {
                writer.WriteValue("RightToLeft", this.RightToLeft);
            }
            if (this.Text != diffObject.Text)
            {
                writer.WriteStr("Text", this.Text);
            }
            if (this.LoadEvent != diffObject.LoadEvent)
            {
                writer.WriteStr("LoadEvent", this.LoadEvent);
            }
            if (this.FormClosedEvent != diffObject.FormClosedEvent)
            {
                writer.WriteStr("FormClosedEvent", this.FormClosedEvent);
            }
            if (this.FormClosingEvent != diffObject.FormClosingEvent)
            {
                writer.WriteStr("FormClosingEvent", this.FormClosingEvent);
            }
            if (this.ShownEvent != diffObject.ShownEvent)
            {
                writer.WriteStr("ShownEvent", this.ShownEvent);
            }
            if (this.ResizeEvent != diffObject.ResizeEvent)
            {
                writer.WriteStr("ResizeEvent", this.ResizeEvent);
            }
            if (this.PaintEvent != diffObject.PaintEvent)
            {
                writer.WriteStr("PaintEvent", this.PaintEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetChildOrder(Base child, int order)
        {
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
            {
                if (order > this.Syb2Ihs7eAK.Count)
                {
                    order = this.Syb2Ihs7eAK.Count;
                }
                if (zOrder <= order)
                {
                    order--;
                }
                this.Syb2Ihs7eAK.Remove(child as DialogComponentBase);
                this.Syb2Ihs7eAK.Insert(order, child as DialogComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetDefaults()
        {
            ButtonControl control = new ButtonControl {
                Parent = this,
                Name = this.Am62Ivs6gRV("btnOk"),
                Text = Res.Get("Buttons,OK"),
                Location = new Point(((int) this.ClientSize.Width) - 0xa6, ((int) this.ClientSize.Height) - 0x1f),
                Size = new Size(0x4b, 0x17),
                DialogResult = DialogResult.OK,
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom
            };
            ButtonControl control2 = new ButtonControl {
                Parent = this,
                Name = this.Am62Ivs6gRV("btnCancel"),
                Text = Res.Get("Buttons,Cancel"),
                Location = new Point(((int) this.ClientSize.Width) - 0x53, ((int) this.ClientSize.Height) - 0x1f),
                Size = new Size(0x4b, 0x17),
                DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.AcceptButton = control;
            this.CancelButton = control2;
            base.SetDefaults();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DialogResult ShowDialog()
        {
            DialogResult result;
            try
            {
                this.ECd2I9pQT0H();
                result = this.Form.ShowDialog();
            }
            finally
            {
                this.BUT2IGORE9a();
            }
            return result;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tdb2ILgTSev(object  , EventArgs  )
        {
            this.CancelButton = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tVd2IjbDxyu(object  , PaintEventArgs  )
        {
            this.OnPaint( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VJf2I1u6J1h()
        {
            if (this.esV2IFEo4TM != null)
            {
                this.esV2IFEo4TM.Dispose();
                this.esV2IFEo4TM = null;
            }
            if (base.IsDesigning)
            {
                this.esV2IFEo4TM = FNF0rwJJ4ldsuMELpeu.z63ISE3uU4q(this.Form, false);
                FNF0rwJJ4ldsuMELpeu.iZ0ISC4DgOP(this.esV2IFEo4TM, 0, 0, Color.FromArgb(0, 0, 0), Color.White);
                FNF0rwJJ4ldsuMELpeu.iZ0ISC4DgOP(this.esV2IFEo4TM, this.esV2IFEo4TM.Width - 1, 0, Color.FromArgb(0, 0, 0), Color.White);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void X0S2ICk9uV7(object  , EventArgs  )
        {
            this.OnResize( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void x4q2Itap2su(object  , FormClosingEventArgs  )
        {
            this.OnFormClosing( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Y1y2IUdKKWh(object  , EventArgs  )
        {
            this.OQd2IPof671.BackColor = ((this.KhP2IfHicjf % 2) == 0) ? Color.Red : this.XEg2IHgcjkf;
            this.KhP2IfHicjf++;
            if (this.KhP2IfHicjf > 5)
            {
                this.Xpt2IxZ2oUs.Stop();
                this.Xpt2IxZ2oUs.Dispose();
                this.Xpt2IxZ2oUs = null;
            }
        }

        [Browsable(false)]
        public System.Windows.Forms.Form Form =>
            this.jpm2IwrMPPW;

        [Browsable(false)]
        public bool ActiveInWeb
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mh32IQEskyy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mh32IQEskyy = value;
        }

        [Editor(typeof(PageComponentRefEditor), typeof(UITypeEditor)), Category("Misc"), TypeConverter(typeof(ComponentRefConverter))]
        public ButtonControl AcceptButton
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yHb2IeYCN1g;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(this.yHb2IeYCN1g, value))
                {
                    if (this.yHb2IeYCN1g != null)
                    {
                        this.yHb2IeYCN1g.Disposed -= new EventHandler(this.gKx2INABZB5);
                    }
                    if (value != null)
                    {
                        value.Disposed += new EventHandler(this.gKx2INABZB5);
                    }
                }
                this.yHb2IeYCN1g = value;
                this.Form.AcceptButton = value?.Button;
            }
        }

        [Category("Misc"), TypeConverter(typeof(ComponentRefConverter)), Editor(typeof(PageComponentRefEditor), typeof(UITypeEditor))]
        public ButtonControl CancelButton
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mly2IbT1oai;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(this.mly2IbT1oai, value))
                {
                    if (this.mly2IbT1oai != null)
                    {
                        this.mly2IbT1oai.Disposed -= new EventHandler(this.tdb2ILgTSev);
                    }
                    if (value != null)
                    {
                        value.Disposed += new EventHandler(this.tdb2ILgTSev);
                    }
                }
                this.mly2IbT1oai = value;
                this.Form.CancelButton = value?.Button;
            }
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor)), Category("Appearance")]
        public Color BackColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Form.BackColor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Form.BackColor = value;
                this.VJf2I1u6J1h();
            }
        }

        [Category("Appearance")]
        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Form.Font;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Form.Font = value;
        }

        [Category("Appearance"), DefaultValue(3)]
        public System.Windows.Forms.FormBorderStyle FormBorderStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Form.FormBorderStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Form.FormBorderStyle = value;
                this.VJf2I1u6J1h();
            }
        }

        [Category("Appearance"), DefaultValue(0)]
        public System.Windows.Forms.RightToLeft RightToLeft
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Form.RightToLeft;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Form.RightToLeft = value;
                this.VJf2I1u6J1h();
            }
        }

        [Category("Appearance")]
        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Form.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Form.Text = value;
                this.VJf2I1u6J1h();
            }
        }

        [Category("Events")]
        public string LoadEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ihT2IDm745O;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ihT2IDm745O = value;
        }

        [Category("Events")]
        public string FormClosedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SvF2Iq356S9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SvF2Iq356S9 = value;
        }

        [Category("Events")]
        public string FormClosingEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lUH2IKDMJF0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lUH2IKDMJF0 = value;
        }

        [Category("Events")]
        public string ShownEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.QN32IacXelD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.QN32IacXelD = value;
        }

        [Category("Events")]
        public string ResizeEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iPO2ImAYMoM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iPO2ImAYMoM = value;
        }

        [Category("Events")]
        public string PaintEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Kwg2I0faYfK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Kwg2I0faYfK = value;
        }

        [Browsable(false)]
        public DialogComponentCollection Controls =>
            this.Syb2Ihs7eAK;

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

        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) this.Form.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontResize))
                {
                    this.Form.Width = (int) value;
                }
                this.VJf2I1u6J1h();
            }
        }

        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (float) this.Form.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!base.IsDesigning || !base.HasRestriction(Restrictions.DontResize))
                {
                    this.Form.Height = (int) value;
                }
                this.VJf2I1u6J1h();
            }
        }

        public override SizeF SnapSize =>
            new SizeF((float) N8W5hGR7X4Yn3Csc22U.ltwIKjWxvvH.SnapSize, (float) N8W5hGR7X4Yn3Csc22U.ltwIKjWxvvH.SnapSize);

        public override SizeF ClientSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new SizeF((float) this.Form.ClientSize.Width, (float) this.Form.ClientSize.Height);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Form.ClientSize = new Size((int) value.Width, (int) value.Height);
        }

        [Browsable(false)]
        internal Bitmap s6s2IW7cDw7
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.esV2IFEo4TM == null)
                {
                    this.VJf2I1u6J1h();
                }
                return this.esV2IFEo4TM;
            }
        }
    }
}

