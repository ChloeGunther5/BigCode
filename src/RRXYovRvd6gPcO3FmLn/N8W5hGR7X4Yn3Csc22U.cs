namespace RRXYovRvd6gPcO3FmLn
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.Design.ToolWindows;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Dialog;
    using FastReport.Utils;
    using FUiascFLZM0wwINsfGT;
    using n4RD3KHmo5SVOGUsul6;
    using oS2kgIP6nMlWjVqGJ3p;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class N8W5hGR7X4Yn3Csc22U : UserControl
    {
        private GP1vqyHlpY8WBAOSwum gX3IK7n1d8l;
        private FastReport.Design.Designer LjbIK4K5PXs;
        private WorkspaceMode1 PDCIK12iHUm;
        private WorkspaceMode2 ebLIKOCsoGg;
        private bool uRQIKv88Gih;
        private bool ETKIKNmOBVM;
        private PointF rjGIKLBjQCt;
        private RectangleF MciIKTaOAVY;
        private FRMouseEventArgs VhKIKskvOIc;
        private ToolTip tVnIKtGO5vx;
        private e85JXyPHojkZDFtZi9P SaoIKRyO2gE;
        private InsertFrom ko4IKCSR7Ww;
        public static FmX074FwpJJqW9DH5IG ltwIKjWxvvH = new FmX074FwpJJqW9DH5IG();
        public static bool H3YIKEGmjGK;
        public static bool SGwIKUuH2q9;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public N8W5hGR7X4Yn3Csc22U(GP1vqyHlpY8WBAOSwum  )
        {
            this.gX3IK7n1d8l =  ;
            this.LjbIK4K5PXs =  .Designer;
            this.SaoIKRyO2gE = new e85JXyPHojkZDFtZi9P( );
            this.VhKIKskvOIc = new FRMouseEventArgs();
            this.AllowDrop = true;
            SGwIKUuH2q9 = true;
            this.BackColor = SystemColors.Window;
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void a0BIKArf6Gx(ObjectCollection  , InsertFrom  )
        {
            this.ko4IKCSR7Ww =  ;
            float left = 100000f;
            float top = 100000f;
            foreach (Base base2 in  )
            {
                if (base2 is ComponentBase)
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    if (base3.Left < left)
                    {
                        left = base3.Left;
                    }
                    if (base3.Top < top)
                    {
                        top = base3.Top;
                    }
                }
            }
            foreach (Base base4 in  )
            {
                if (base4 is ComponentBase)
                {
                    ComponentBase base5 = base4 as ComponentBase;
                    base5.Left -= left + (ltwIKjWxvvH.SnapSize * 0x3e8);
                    base5.Top -= top + (ltwIKjWxvvH.SnapSize * 0x3e8);
                }
            }
            this.PDCIK12iHUm = WorkspaceMode1.Insert;
            this.ebLIKOCsoGg = WorkspaceMode2.Move;
            this.VhKIKskvOIc.ActiveObject = null;
            this.OnMouseDown(new MouseEventArgs(MouseButtons.Left, 0, (this.Offset.X + 10) - (ltwIKjWxvvH.SnapSize * 0x3e8), (this.Offset.Y + 10) - (ltwIKjWxvvH.SnapSize * 0x3e8), 0));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            this.Xw5IKlLjrat();
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private GraphicCache enHIKiiy2j5() => 
            this.Report.GraphicCache;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void feDIqy3A54k(Graphics  )
        {
            RectangleF rect = this.rLHIquLlE7U();
            Brush brush = this.enHIKiiy2j5().GetBrush(Color.FromArgb(80, SystemColors.Highlight));
             .FillRectangle(brush, rect);
            Pen pen = this.enHIKiiy2j5().GetPen(SystemColors.Highlight, 1f, DashStyle.Dash);
             .DrawRectangle(pen, rect.Left, rect.Top, rect.Width, rect.Height);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FHdIKg7aUwx(string  , int  , int  )
        {
            this.tVnIKtGO5vx ??= new ToolTip();
            if (this.tVnIKtGO5vx != null)
            {
                this.tVnIKtGO5vx.Show( , this,  ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool H1vIK5WGuVb() => 
            this.gX3IK7n1d8l.JEw2oejS3TK();

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool IsInputKey(Keys  ) => 
            ((  & Keys.Up) != Keys.None) || (((  & Keys.Down) != Keys.None) || (((  & Keys.Left) != Keys.None) || (((  & Keys.Right) != Keys.None) || ((  & Keys.Tab) != Keys.None))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jZbIKoQPuH4()
        {
            RectangleF ef = this.lD3IqrKOdI2();
            bool flag = this.Designer.SelectedObjects.IsPageSelected || this.Designer.SelectedObjects.IsReportSelected;
            string location = flag ? "" : (ef.Left.ToString() + "; " + ef.Top.ToString());
            this.Designer.ShowStatus(location, flag ? "" : (ef.Width.ToString() + "; " + ef.Height.ToString()), "");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool jZKIqcoCe4V()
        {
            bool flag = SGwIKUuH2q9;
            if (Control.ModifierKeys == Keys.Alt)
            {
                flag = !flag;
            }
            bool flag2 = true;
            float x = this.VhKIKskvOIc.Delta.X;
            float y = this.VhKIKskvOIc.Delta.Y;
            if (!flag)
            {
                flag2 = (x != 0f) || !(y == 0f);
            }
            else
            {
                flag2 = ((x >= ltwIKjWxvvH.SnapSize) || ((x <= -ltwIKjWxvvH.SnapSize) || (y >= ltwIKjWxvvH.SnapSize))) || (y <= -ltwIKjWxvvH.SnapSize);
                if (flag2)
                {
                    x = ((int) (x / ((float) ltwIKjWxvvH.SnapSize))) * ltwIKjWxvvH.SnapSize;
                    y = ((int) (y / ((float) ltwIKjWxvvH.SnapSize))) * ltwIKjWxvvH.SnapSize;
                }
            }
            this.VhKIKskvOIc.Delta.X = x;
            this.VhKIKskvOIc.Delta.Y = y;
            return flag2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KFuIqJoR1Pj()
        {
            ObjectCollection objects = new ObjectCollection();
            foreach (Base base2 in this.Designer.Objects)
            {
                if ((this.Designer.SelectedObjects.IndexOf(base2) != -1) && base2.HasFlag(Flags.CanCopy))
                {
                    objects.Add(base2);
                }
            }
            this.Designer.SelectedObjects.Clear();
            foreach (Base base3 in objects)
            {
                Base base4 = Activator.CreateInstance(base3.GetType()) as Base;
                base4.Assign(base3);
                base4.Name = "";
                base4.Parent = base3.Parent;
                base4.CreateUniqueName();
                this.Designer.Objects.Add(base4);
                this.Designer.SelectedObjects.Add(base4);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RectangleF lD3IqrKOdI2()
        {
            RectangleF ef = new RectangleF(100000f, 100000f, -100000f, -100000f);
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if (!(base2 is ComponentBase))
                {
                    if (!(base2 is DialogPage))
                    {
                        continue;
                    }
                    ef = new RectangleF(0f, 0f, this.Page.Width, this.Page.Height);
                    continue;
                }
                ComponentBase base3 = base2 as ComponentBase;
                if (base3.Left < ef.Left)
                {
                    ef.X = base3.Left;
                }
                if (base3.Right > ef.Right)
                {
                    ef.Width = base3.Right - ef.Left;
                }
                if (base3.Top < ef.Top)
                {
                    ef.Y = base3.Top;
                }
                if (base3.Bottom > ef.Bottom)
                {
                    ef.Height = base3.Bottom - ef.Top;
                }
            }
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Lj1IKVHg1qV()
        {
            if (this.tVnIKtGO5vx != null)
            {
                this.tVnIKtGO5vx.Hide(this);
                this.tVnIKtGO5vx.Dispose();
                this.tVnIKtGO5vx = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m7uIKIGUeon(bool  )
        {
            int index = 0;
            if (this.Designer.SelectedObjects.Count != 0)
            {
                index = this.Designer.Objects.IndexOf(this.Designer.SelectedObjects[0]);
            }
            index +=   ? 1 : -1;
            if (index < 0)
            {
                index = this.Designer.Objects.Count - 1;
            }
            if (index > (this.Designer.Objects.Count - 1))
            {
                index = 0;
            }
            this.Designer.SelectedObjects.Clear();
            this.Designer.SelectedObjects.Add(this.Designer.Objects[index]);
            this.Designer.SelectionChanged(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mr3IqzYYiC1()
        {
            if ((this.Designer.SelectedObjects.Count == 1) && (this.Designer.SelectedObjects[0] is ComponentBase))
            {
                (this.Designer.SelectedObjects[0] as ComponentBase).HandleDoubleClick();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDragDrop(DragEventArgs  )
        {
            base.OnDragDrop( );
            DictionaryWindow.DraggedItem data = (DictionaryWindow.DraggedItem)  .Data.GetData(typeof(DictionaryWindow.DraggedItem));
            Point point = base.PointToClient(new Point( .X,  .Y));
            this.OnMouseUp(new MouseEventArgs(MouseButtons.Left, 0, point.X, point.Y, 0));
            if (this.VhKIKskvOIc.DragSource != null)
            {
                this.PECIKp6R9GT(point);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDragLeave(EventArgs  )
        {
            base.OnDragLeave( );
            this.Xw5IKlLjrat();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDragOver(DragEventArgs  )
        {
            base.OnDragOver( );
            if (!this.Designer.cmdInsert.Enabled)
            {
                 .Effect = DragDropEffects.None;
            }
            else
            {
                if (this.PDCIK12iHUm != WorkspaceMode1.DragDrop)
                {
                    DictionaryWindow.DraggedItem data = (DictionaryWindow.DraggedItem)  .Data.GetData(typeof(DictionaryWindow.DraggedItem));
                    Type dataType = null;
                    if (data.Obj is Column)
                    {
                        dataType = (data.Obj as Column).DataType;
                    }
                    else if (data.Obj is Parameter)
                    {
                        dataType = (data.Obj as Parameter).DataType;
                    }
                    Type type2 = typeof(NumericUpDownControl);
                    if ((dataType == typeof(string)) || (dataType == typeof(char)))
                    {
                        type2 = typeof(TextBoxControl);
                    }
                    else if ((dataType == typeof(DateTime)) || (dataType == typeof(TimeSpan)))
                    {
                        type2 = typeof(DateTimePickerControl);
                    }
                    else if (dataType == typeof(bool))
                    {
                        type2 = typeof(CheckBoxControl);
                    }
                    else if (dataType == typeof(byte[]))
                    {
                        type2 = null;
                    }
                    if (type2 == null)
                    {
                         .Effect = DragDropEffects.None;
                        return;
                    }
                    bool flag = type2 != typeof(CheckBoxControl);
                    if (!flag)
                    {
                        this.Designer.SMT2ScEYpxl(RegisteredObjects.FindObject(type2), InsertFrom.Dictionary);
                    }
                    else
                    {
                        ObjectInfo[] infoArray = new ObjectInfo[] { RegisteredObjects.FindObject(type2), RegisteredObjects.FindObject(typeof(LabelControl)) };
                        this.Designer.TIi2SrFyBaf(infoArray, InsertFrom.Dictionary);
                    }
                    DataFilterBaseControl control = this.Designer.SelectedObjects[0] as DataFilterBaseControl;
                    control.Top += (0x10 / ltwIKjWxvvH.SnapSize) * ltwIKjWxvvH.SnapSize;
                    if (data.Obj is Column)
                    {
                        control.DataColumn = data.Text;
                    }
                    else if (data.Obj is Parameter)
                    {
                        control.ReportParameter = data.Text;
                    }
                    string alias = "";
                    if (data.Obj is Column)
                    {
                        alias = (data.Obj as Column).Alias;
                    }
                    else if (data.Obj is Parameter)
                    {
                        alias = (data.Obj as Parameter).Description;
                        if (string.IsNullOrEmpty(alias))
                        {
                            alias = (data.Obj as Parameter).Name;
                        }
                    }
                    if (flag)
                    {
                        (this.Designer.SelectedObjects[1] as LabelControl).Text = alias;
                    }
                    else
                    {
                        control.Text = alias;
                    }
                    this.VhKIKskvOIc.DragSource = control;
                }
                this.PDCIK12iHUm = WorkspaceMode1.DragDrop;
                Point point = base.PointToClient(new Point( .X,  .Y));
                this.OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, point.X, point.Y, 0));
                 .Effect =  .AllowedEffect;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnKeyDown(KeyEventArgs  )
        {
            base.OnKeyDown( );
            int num = 0;
            int num2 = 0;
            Keys keyCode =  .KeyCode;
            if (keyCode <= Keys.Enter)
            {
                if (keyCode == Keys.Tab)
                {
                    this.m7uIKIGUeon(( .Modifiers & Keys.Shift) == Keys.None);
                }
                else if (keyCode == Keys.Enter)
                {
                    this.mr3IqzYYiC1();
                }
            }
            else if (keyCode == Keys.Escape)
            {
                this.Designer.xou2SJApITH(true);
                this.Xw5IKlLjrat();
                this.Designer.SelectedObjects.Clear();
                this.Designer.SelectedObjects.Add(this.Page);
                this.Designer.SelectionChanged(null);
            }
            else
            {
                switch (keyCode)
                {
                    case Keys.Left:
                        num = -1;
                        break;

                    case Keys.Up:
                        num2 = -1;
                        break;

                    case Keys.Right:
                        num = 1;
                        break;

                    case Keys.Down:
                        num2 = 1;
                        break;

                    case Keys.Insert:
                        if (( .Modifiers & Keys.Control) != Keys.None)
                        {
                            this.Designer.cmdCopy.Invoke();
                        }
                        else if (( .Modifiers & Keys.Shift) != Keys.None)
                        {
                            this.Designer.cmdPaste.Invoke();
                        }
                        break;

                    case Keys.Delete:
                        if (( .Modifiers & Keys.Shift) == Keys.None)
                        {
                            this.Designer.cmdDelete.Invoke();
                        }
                        else
                        {
                            this.Designer.cmdCut.Invoke();
                        }
                        break;

                    default:
                        break;
                }
            }
            if (( .Modifiers & Keys.Control) != Keys.None)
            {
                Keys keys2 =  .KeyCode;
                switch (keys2)
                {
                    case Keys.A:
                        this.Designer.cmdSelectAll.Invoke();
                        break;

                    case Keys.B:
                        break;

                    case Keys.C:
                        this.Designer.cmdCopy.Invoke();
                        break;

                    default:
                        switch (keys2)
                        {
                            case Keys.V:
                                this.Designer.cmdPaste.Invoke();
                                break;

                            case Keys.X:
                                this.Designer.cmdCut.Invoke();
                                break;

                            default:
                                break;
                        }
                        break;
                }
            }
            if ((num != 0) || (num2 != 0))
            {
                bool flag = ( .Modifiers & Keys.Control) != Keys.None;
                if (( .Modifiers & Keys.Shift) != Keys.None)
                {
                    this.W8aIK2sNm4O(num, num2, flag);
                }
                else
                {
                    this.qDvIKZlmarR(num, num2, flag);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnKeyPress(KeyPressEventArgs  )
        {
            base.OnKeyPress( );
            if (( .KeyChar != '\r') && ( .KeyChar != '\x001b'))
            {
                PropertiesWindow window = this.Designer.Plugins.Find("PropertiesWindow") as PropertiesWindow;
                if (window.get_Visible())
                {
                    window.ASE2OASKi7m( .KeyChar);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDoubleClick(MouseEventArgs  )
        {
            base.OnMouseDoubleClick( );
            if ( .Button == MouseButtons.Left)
            {
                this.mr3IqzYYiC1();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDown(MouseEventArgs  )
        {
            base.OnMouseDown( );
            if (!this.H1vIK5WGuVb())
            {
                ObjectCollection list = new ObjectCollection();
                this.Designer.SelectedObjects.CopyTo(list);
                this.uRQIKv88Gih = true;
                this.ETKIKNmOBVM = false;
                this.VhKIKskvOIc.X =  .X - this.Offset.X;
                this.VhKIKskvOIc.Y =  .Y - this.Offset.Y;
                this.VhKIKskvOIc.Button =  .Button;
                this.VhKIKskvOIc.ModifierKeys = Control.ModifierKeys;
                this.VhKIKskvOIc.Handled = false;
                if (this.ebLIKOCsoGg != WorkspaceMode2.None)
                {
                    if (this.VhKIKskvOIc.ActiveObject != null)
                    {
                        this.VhKIKskvOIc.ActiveObject.HandleMouseDown(this.VhKIKskvOIc);
                    }
                }
                else
                {
                    for (int i = this.Designer.Objects.Count - 1; i >= 0; i--)
                    {
                        ComponentBase base2 = this.Designer.Objects[i] as ComponentBase;
                        if (base2 != null)
                        {
                            base2.HandleMouseDown(this.VhKIKskvOIc);
                            if (this.VhKIKskvOIc.Handled)
                            {
                                this.ebLIKOCsoGg = this.VhKIKskvOIc.Mode;
                                break;
                            }
                        }
                    }
                }
                if (!list.Equals(this.Designer.SelectedObjects))
                {
                    this.Designer.SelectionChanged(this.gX3IK7n1d8l);
                }
                this.rjGIKLBjQCt.X = this.VhKIKskvOIc.X;
                this.rjGIKLBjQCt.Y = this.VhKIKskvOIc.Y;
                this.MciIKTaOAVY = new RectangleF(this.VhKIKskvOIc.X, this.VhKIKskvOIc.Y, 0f, 0f);
                this.SaoIKRyO2gE.V7S2OyEPHN5();
                this.Refresh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override unsafe void OnMouseMove(MouseEventArgs  )
        {
            base.OnMouseMove( );
            if (!this.H1vIK5WGuVb() && ReferenceEquals(this.Designer.ActiveReport, this.Report))
            {
                this.VhKIKskvOIc.X =  .X - this.Offset.X;
                this.VhKIKskvOIc.Y =  .Y - this.Offset.Y;
                this.VhKIKskvOIc.Button = (this.PDCIK12iHUm == WorkspaceMode1.Insert) ? MouseButtons.Left :  .Button;
                this.VhKIKskvOIc.Delta = new PointF(this.VhKIKskvOIc.X - this.rjGIKLBjQCt.X, this.VhKIKskvOIc.Y - this.rjGIKLBjQCt.Y);
                if (( .Button != MouseButtons.None) || (this.PDCIK12iHUm != WorkspaceMode1.Select))
                {
                    if ((this.ebLIKOCsoGg == WorkspaceMode2.Move) || (this.ebLIKOCsoGg == WorkspaceMode2.Size))
                    {
                        if (this.jZKIqcoCe4V())
                        {
                            if ((this.PDCIK12iHUm == WorkspaceMode1.Insert) && (( .Button == MouseButtons.Left) && !this.ETKIKNmOBVM))
                            {
                                this.ebLIKOCsoGg = WorkspaceMode2.Size;
                                foreach (Base base4 in this.Designer.SelectedObjects)
                                {
                                    if (base4 is ComponentBase)
                                    {
                                        (base4 as ComponentBase).Width = 0f;
                                        (base4 as ComponentBase).Height = 0f;
                                    }
                                }
                                this.VhKIKskvOIc.SizingPoint = SizingPoint.RightBottom;
                            }
                            if ((this.PDCIK12iHUm == WorkspaceMode1.Select) && ((Control.ModifierKeys == Keys.Control) && !this.ETKIKNmOBVM))
                            {
                                this.KFuIqJoR1Pj();
                            }
                            this.ETKIKNmOBVM = true;
                            this.VhKIKskvOIc.Mode = this.ebLIKOCsoGg;
                            this.VhKIKskvOIc.Handled = false;
                            if (this.VhKIKskvOIc.ActiveObject != null)
                            {
                                this.VhKIKskvOIc.ActiveObject.HandleMouseMove(this.VhKIKskvOIc);
                            }
                            if (!this.VhKIKskvOIc.Handled)
                            {
                                foreach (Base base5 in this.Designer.Objects)
                                {
                                    if ((base5 is ComponentBase) && !ReferenceEquals(base5, this.VhKIKskvOIc.ActiveObject))
                                    {
                                        (base5 as ComponentBase).HandleMouseMove(this.VhKIKskvOIc);
                                    }
                                }
                            }
                            PointF* tfPtr1 = &this.rjGIKLBjQCt;
                            tfPtr1.X += this.VhKIKskvOIc.Delta.X;
                            PointF* tfPtr2 = &this.rjGIKLBjQCt;
                            tfPtr2.Y += this.VhKIKskvOIc.Delta.Y;
                            this.SaoIKRyO2gE.OJV2Ou8c2lA();
                            string str = "";
                            RectangleF ef = this.lD3IqrKOdI2();
                            if (this.ebLIKOCsoGg == WorkspaceMode2.Move)
                            {
                                str = ef.Left.ToString() + "; " + ef.Top.ToString();
                            }
                            else if (this.ebLIKOCsoGg == WorkspaceMode2.Size)
                            {
                                str = ef.Width.ToString() + "; " + ef.Height.ToString();
                            }
                            this.FHdIKg7aUwx(str,  .X + 20,  .Y + 20);
                            this.Refresh();
                        }
                        return;
                    }
                    if (this.ebLIKOCsoGg == WorkspaceMode2.SelectionRect)
                    {
                        this.MciIKTaOAVY = new RectangleF(this.MciIKTaOAVY.Left, this.MciIKTaOAVY.Top, this.VhKIKskvOIc.X - this.MciIKTaOAVY.Left, this.VhKIKskvOIc.Y - this.MciIKTaOAVY.Top);
                        this.Refresh();
                        return;
                    }
                    if (this.ebLIKOCsoGg == WorkspaceMode2.Custom)
                    {
                        if (!this.jZKIqcoCe4V())
                        {
                            return;
                        }
                        this.ETKIKNmOBVM = true;
                        this.VhKIKskvOIc.Mode = this.ebLIKOCsoGg;
                        if (this.VhKIKskvOIc.ActiveObject != null)
                        {
                            this.VhKIKskvOIc.ActiveObject.HandleMouseMove(this.VhKIKskvOIc);
                        }
                        PointF* tfPtr3 = &this.rjGIKLBjQCt;
                        tfPtr3.X += this.VhKIKskvOIc.Delta.X;
                        PointF* tfPtr4 = &this.rjGIKLBjQCt;
                        tfPtr4.Y += this.VhKIKskvOIc.Delta.Y;
                        this.Refresh();
                    }
                    return;
                }
                else
                {
                    this.Cursor = Cursors.Default;
                    this.ebLIKOCsoGg = WorkspaceMode2.None;
                    this.VhKIKskvOIc.Cursor = this.Cursor;
                    this.VhKIKskvOIc.Mode = this.ebLIKOCsoGg;
                    this.VhKIKskvOIc.ActiveObject = null;
                    this.VhKIKskvOIc.Handled = false;
                    for (int i = this.Designer.Objects.Count - 1; i >= 0; i--)
                    {
                        ComponentBase base2 = this.Designer.Objects[i] as ComponentBase;
                        if (base2 != null)
                        {
                            base2.HandleMouseMove(this.VhKIKskvOIc);
                            if (this.VhKIKskvOIc.Handled)
                            {
                                this.Cursor = this.VhKIKskvOIc.Cursor;
                                this.ebLIKOCsoGg = this.VhKIKskvOIc.Mode;
                                this.VhKIKskvOIc.ActiveObject = base2;
                                break;
                            }
                        }
                    }
                }
                if (!this.VhKIKskvOIc.Handled)
                {
                    for (int i = this.Designer.Objects.Count - 1; i >= 0; i--)
                    {
                        ComponentBase base3 = this.Designer.Objects[i] as ComponentBase;
                        if (base3 != null)
                        {
                            base3.HandleMouseHover(this.VhKIKskvOIc);
                            if (this.VhKIKskvOIc.Handled)
                            {
                                this.Cursor = this.VhKIKskvOIc.Cursor;
                                return;
                            }
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs  )
        {
            base.OnMouseUp( );
            if (!this.H1vIK5WGuVb())
            {
                ObjectCollection list = new ObjectCollection();
                this.Designer.SelectedObjects.CopyTo(list);
                this.Lj1IKVHg1qV();
                this.VhKIKskvOIc.X =  .X - this.Offset.X;
                this.VhKIKskvOIc.Y =  .Y - this.Offset.Y;
                this.VhKIKskvOIc.Button =  .Button;
                this.VhKIKskvOIc.Mode = this.ebLIKOCsoGg;
                this.VhKIKskvOIc.Handled = false;
                if ((this.ebLIKOCsoGg != WorkspaceMode2.Move) && (this.ebLIKOCsoGg != WorkspaceMode2.Size))
                {
                    if (this.ebLIKOCsoGg != WorkspaceMode2.SelectionRect)
                    {
                        if ((this.ebLIKOCsoGg == WorkspaceMode2.Custom) && (this.VhKIKskvOIc.ActiveObject != null))
                        {
                            this.VhKIKskvOIc.ActiveObject.HandleMouseUp(this.VhKIKskvOIc);
                        }
                    }
                    else
                    {
                        this.VhKIKskvOIc.SelectionRect = this.rLHIquLlE7U();
                        if (this.VhKIKskvOIc.ActiveObject != null)
                        {
                            this.VhKIKskvOIc.ActiveObject.HandleMouseUp(this.VhKIKskvOIc);
                        }
                    }
                }
                else
                {
                    int num = 0;
                    while (true)
                    {
                        if (num >= this.Designer.Objects.Count)
                        {
                            if (this.PDCIK12iHUm == WorkspaceMode1.Insert)
                            {
                                for (int i = 0; i < this.Designer.SelectedObjects.Count; i++)
                                {
                                    ComponentBase base3 = this.Designer.SelectedObjects[i] as ComponentBase;
                                    if ((base3 != null) && ((base3.Width == 0f) && (base3.Height == 0f)))
                                    {
                                        this.Designer.Objects.Remove(base3);
                                        this.Designer.SelectedObjects.Remove(base3);
                                        base3.Dispose();
                                        i--;
                                    }
                                }
                            }
                            if (this.PDCIK12iHUm != WorkspaceMode1.Select)
                            {
                                WorkspaceMode1 mode = this.PDCIK12iHUm;
                                this.PDCIK12iHUm = WorkspaceMode1.Select;
                                ObjectCollection objects2 = new ObjectCollection();
                                this.Designer.SelectedObjects.CopyTo(objects2);
                                foreach (Base base4 in objects2)
                                {
                                    base4.OnAfterInsert(this.ko4IKCSR7Ww);
                                }
                                this.PDCIK12iHUm = mode;
                            }
                            if (this.ETKIKNmOBVM || (this.PDCIK12iHUm == WorkspaceMode1.Insert))
                            {
                                this.Designer.SetModified(this.gX3IK7n1d8l, (this.PDCIK12iHUm == WorkspaceMode1.Insert) ? "Insert" : ((this.ebLIKOCsoGg == WorkspaceMode2.Move) ? "Move" : "Size"));
                            }
                            break;
                        }
                        ComponentBase base2 = this.Designer.Objects[num] as ComponentBase;
                        if (base2 != null)
                        {
                            base2.HandleMouseUp(this.VhKIKskvOIc);
                        }
                        num++;
                    }
                }
                bool flag = this.PDCIK12iHUm == WorkspaceMode1.Insert;
                if (!list.Equals(this.Designer.SelectedObjects) || flag)
                {
                    this.Designer.SelectionChanged(this.gX3IK7n1d8l);
                }
                this.uRQIKv88Gih = false;
                this.PDCIK12iHUm = WorkspaceMode1.Select;
                this.ebLIKOCsoGg = WorkspaceMode2.None;
                this.SaoIKRyO2gE.Ejf2Or8fxuS();
                this.Refresh();
                if (flag)
                {
                    this.Designer.xou2SJApITH(false);
                }
                if (( .Button == MouseButtons.Right) && (this.Designer.SelectedObjects.Count > 0))
                {
                    ContextMenuBar contextMenu = this.Designer.SelectedObjects[0].GetContextMenu();
                    if (contextMenu != null)
                    {
                        (contextMenu.get_Items().get_Item(0) as PopupItem).PopupMenu(base.PointToScreen( .Location));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            if (!this.H1vIK5WGuVb())
            {
                base.Size = new Size(((int) this.Page.Width) + 20, ((int) this.Page.Height) + 20);
                Graphics g =  .Graphics;
                FRPaintEventArgs e = new FRPaintEventArgs(g, 1f, 1f, this.enHIKiiy2j5());
                ObjectCollection allObjects = this.Designer.Objects;
                if (!ReferenceEquals(this.Designer.ActiveReport, this.Report))
                {
                    allObjects = this.Page.AllObjects;
                    allObjects.Add(this.Page);
                }
                this.Page.DM5nZXCln(true);
                g.DrawImage(this.Page.s6s2IW7cDw7, 10, 10);
                g.TranslateTransform((float) this.Offset.X, (float) this.Offset.Y);
                if (H3YIKEGmjGK)
                {
                    ltwIKjWxvvH.gpcI8Y64ogp( .Graphics, new Rectangle(0, 0, (int) this.Page.ClientSize.Width, (int) this.Page.ClientSize.Height));
                }
                foreach (Base base2 in allObjects)
                {
                    if (base2 is ComponentBase)
                    {
                        base2.DM5nZXCln(true);
                        (base2 as ComponentBase).Draw(e);
                    }
                }
                if (!this.uRQIKv88Gih && ReferenceEquals(this.Designer.ActiveReport, this.Report))
                {
                    foreach (Base base3 in this.Designer.SelectedObjects)
                    {
                        if (base3 is ComponentBase)
                        {
                            (base3 as ComponentBase).DrawSelection(e);
                        }
                    }
                }
                this.SaoIKRyO2gE.hLP2OBTBBF8(g);
                if (this.ebLIKOCsoGg == WorkspaceMode2.SelectionRect)
                {
                    this.feDIqy3A54k(g);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PECIKp6R9GT(Point  )
        {
            DataFilterBaseControl objB = this.Designer.SelectedObjects[0] as DataFilterBaseControl;
            if (objB is TextBoxControl)
            {
                ContextMenuStrip strip = new ContextMenuStrip {
                    Renderer = Config.DesignerSettings.ToolStripRenderer
                };
                Type[] typeArray2 = new Type[] { typeof(TextBoxControl), typeof(MaskedTextBoxControl), typeof(ComboBoxControl), typeof(CheckedListBoxControl), typeof(ListBoxControl), typeof(DataSelectorControl) };
                foreach (Type type in typeArray2)
                {
                    ObjectInfo info = RegisteredObjects.FindObject(type);
                    ToolStripMenuItem item = new ToolStripMenuItem(Res.Get(info.Text), Res.GetImage(info.ImageIndex));
                    strip.Items.Add(item);
                    item.Tag = type;
                    item.Click += new EventHandler(this.QoDIKYoT2Xj);
                }
                strip.Show(this, new Point(((int) objB.AbsLeft) + this.Offset.X, ((int) objB.AbsBottom) + this.Offset.Y));
            }
            else
            {
                foreach (Base base2 in this.Page.AllObjects)
                {
                    if (!ReferenceEquals(base2, objB) && ((base2.GetType() == objB.GetType()) && ((base2 as DataFilterBaseControl).DataColumn == objB.DataColumn)))
                    {
                        (base2 as DataFilterBaseControl).FilterOperation = FilterOperation.GreaterThanOrEqual;
                        objB.FilterOperation = FilterOperation.LessThanOrEqual;
                        this.Designer.SetModified(this, "Change");
                        break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qDvIKZlmarR(int  , int  , bool  )
        {
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if ((base2 is ComponentBase) && !(base2 is PageBase))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    base3.Left +=   ? ((float)  ) : ((float) (  * ltwIKjWxvvH.SnapSize));
                    base3.Top +=   ? ((float)  ) : ((float) (  * ltwIKjWxvvH.SnapSize));
                    base3.CheckParent(true);
                }
            }
            this.Refresh();
            this.Designer.SetModified(this, "Move");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QoDIKYoT2Xj(object  , EventArgs  )
        {
            DataFilterBaseControl control = this.Designer.SelectedObjects[0] as DataFilterBaseControl;
            DataFilterBaseControl control2 = Activator.CreateInstance((  as ToolStripMenuItem).Tag as Type) as DataFilterBaseControl;
            control2.Parent = control.Parent;
            control2.Location = control.Location;
            control2.DataColumn = control.DataColumn;
            control2.ReportParameter = control.ReportParameter;
            control.Dispose();
            control2.CreateUniqueName();
            this.Designer.SelectedObjects.Clear();
            this.Designer.SelectedObjects.Add(control2);
            this.Designer.SetModified(this, "Insert");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Refresh()
        {
            this.jZbIKoQPuH4();
            base.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RectangleF rLHIquLlE7U()
        {
            RectangleF mciIKTaOAVY = this.MciIKTaOAVY;
            if (this.MciIKTaOAVY.Left > this.MciIKTaOAVY.Right)
            {
                mciIKTaOAVY.X = this.MciIKTaOAVY.Right;
                mciIKTaOAVY.Width = -this.MciIKTaOAVY.Width;
            }
            if (this.MciIKTaOAVY.Top > this.MciIKTaOAVY.Bottom)
            {
                mciIKTaOAVY.Y = this.MciIKTaOAVY.Bottom;
                mciIKTaOAVY.Height = -this.MciIKTaOAVY.Height;
            }
            return mciIKTaOAVY;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rNaIqBFcCL4()
        {
            if (this.Page.Name == "")
            {
                this.Text = this.Page.ClassName + (this.Page.ZOrder + 1).ToString();
            }
            else
            {
                this.Text = this.Page.Name;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W8aIK2sNm4O(int  , int  , bool  )
        {
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if ((base2 is ComponentBase) && !(base2 is PageBase))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    base3.Width +=   ? ((float)  ) : ((float) (  * ltwIKjWxvvH.SnapSize));
                    base3.Height +=   ? ((float)  ) : ((float) (  * ltwIKjWxvvH.SnapSize));
                    base3.CheckNegativeSize(this.VhKIKskvOIc);
                }
            }
            this.Refresh();
            this.Designer.SetModified(this, "Size");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Xw5IKlLjrat()
        {
            if (this.PDCIK12iHUm == WorkspaceMode1.Insert)
            {
                while (true)
                {
                    if (this.Designer.SelectedObjects.Count <= 0)
                    {
                        this.PDCIK12iHUm = WorkspaceMode1.Select;
                        this.ebLIKOCsoGg = WorkspaceMode2.None;
                        this.OnMouseUp(new MouseEventArgs(MouseButtons.None, 0, 0, 0, 0));
                        break;
                    }
                    Base base2 = this.Designer.SelectedObjects[0];
                    this.Designer.SelectedObjects.Remove(base2);
                    this.Designer.Objects.Remove(base2);
                    base2.Dispose();
                }
            }
        }

        public FastReport.Design.Designer Designer =>
            this.LjbIK4K5PXs;

        public DialogPage Page =>
            this.gX3IK7n1d8l.Page as DialogPage;

        public FastReport.Report Report =>
            this.Page.Report;

        public Point Offset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                Form form = this.Page.Form;
                Point p = new Point(0, 0);
                p = form.PointToScreen(p);
                Point* pointPtr1 = &p;
                pointPtr1.X -= form.Left - 10;
                Point* pointPtr2 = &p;
                pointPtr2.Y -= form.Top - 10;
                return p;
            }
        }
    }
}

