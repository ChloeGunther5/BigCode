namespace FastReport.Matrix
{
    using A8Vv036RDpuGGpRGJEH;
    using CkeHYmJCjF0ldaAxpZO;
    using ercDTVRSLIdhmJmDHZp;
    using FastReport;
    using FastReport.Data;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Table;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using fcAx2xAy01oXJtB8NEw;
    using fQxjSIWUMjA4tEx2YHw;
    using GQDOtyyWsOV8guHWdgh;
    using jAbo3ORlWYfS91CkMNK;
    using Kx12onT6O4tbnhQl5aQ;
    using m9xXa7P79g5nUncPwEZ;
    using S1cG2G6PYPFpIeX9iwl;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;
    using U7pa8nJ1aGKMBjA9rAx;
    using vmlrfYyOYcEuBcoaljc;
    using YFC6BuR5fXUnnAJ5iyD;

    public class MatrixObject : TableBase
    {
        private bool xV9IdnnZe2m = true;
        private bool tviIdXh49pT;
        private bool y9qIdMvs8Ge;
        private DataSourceBase x1OIdihWbOW;
        private string vtwIdSgUENi;
        private bool nrqId7MVfeK;
        private string mooId4kt76g;
        private MatrixData sbAId1y7ktL = new MatrixData();
        private string ta3IdOfc9r1 = "";
        private string dhDIdvyfENH;
        private Pok1SeTHvMGNkjM9IE7 y7kIdNPY4IV;
        private bool l7KIdLVHGCw;
        private TableCell pGgIdTi4lr1;
        private bool XgfIdsCtepe;
        private TD6lvVWiW6IBSF0FALG qgRIdt2bMmg;
        private uW6I93yR9jcX8pBfCVJ XHNIdRxiQMh;
        private object[] aJEIdCQvLf7;
        private object[] vvLIdjbAWvr;
        private int HGYIdEjZF45;
        private int sXTIdU0VJVC;
        private FastReport.Matrix.MatrixEvenStylePriority FIeId9LTpna;
        private EventHandler KywIdG7dSUd;
        private EventHandler MIWId3Xtmk4;

        public event EventHandler ManualBuild
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.KywIdG7dSUd;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.KywIdG7dSUd, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.KywIdG7dSUd;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.KywIdG7dSUd, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ModifyResult
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.MIWId3Xtmk4;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.MIWId3Xtmk4, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.MIWId3Xtmk4;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.MIWId3Xtmk4, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixObject()
        {
            this.y7kIdNPY4IV = new Pok1SeTHvMGNkjM9IE7(this);
            this.qgRIdt2bMmg = new TD6lvVWiW6IBSF0FALG();
            this.XHNIdRxiQMh = new uW6I93yR9jcX8pBfCVJ();
            this.XHNIdRxiQMh.Load(ResourceLoader.GetStream("cross.frss"));
            this.mooId4kt76g = "";
            this.vtwIdSgUENi = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddValue(object[] columnValues, object[] rowValues, object[] cellValues)
        {
            this.Data.AddValue(columnValues, rowValues, cellValues, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            MatrixObject obj2 = source as MatrixObject;
            this.AutoSize = obj2.AutoSize;
            this.CellsSideBySide = obj2.CellsSideBySide;
            this.KeepCellsSideBySide = obj2.KeepCellsSideBySide;
            this.DataSource = obj2.DataSource;
            this.Filter = obj2.Filter;
            this.ShowTitle = obj2.ShowTitle;
            this.Style = obj2.Style;
            this.MatrixEvenStylePriority = obj2.MatrixEvenStylePriority;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BMeIQzqx2XF(object  , EventArgs  )
        {
            if ((  as DataBand).IsFirstRow)
            {
                this.UfKId2c8jdU().ACQg7bteq8Y();
            }
            object obj2 = true;
            if (!string.IsNullOrEmpty(this.Filter))
            {
                obj2 = base.Report.Calc(this.Filter);
            }
            if ((obj2 as bool) && ((bool) obj2))
            {
                this.UfKId2c8jdU().OFUg7wHTXjP();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BuildTemplate()
        {
            this.UfKId2c8jdU().wGbg7WSJCew();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DeserializeSubItems(FRReader reader)
        {
            if (string.Compare(reader.ItemName, "MatrixColumns", true) == 0)
            {
                reader.Read(this.Data.Columns);
            }
            else if (string.Compare(reader.ItemName, "MatrixRows", true) == 0)
            {
                reader.Read(this.Data.Rows);
            }
            else if (string.Compare(reader.ItemName, "MatrixCells", true) == 0)
            {
                reader.Read(this.Data.Cells);
            }
            else
            {
                base.DeserializeSubItems(reader);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            if (base.IsDesigning && this.AutoSize)
            {
                this.AutoSize = true;
                this.CalcHeight();
            }
            base.Draw(e);
            if (this.pGgIdTi4lr1 != null)
            {
                this.DvrIQQO4cgC(e, this.pGgIdTi4lr1);
            }
            if (this.qgRIdt2bMmg.AfTIdebYjqj != ((vXjD3vWMEpN7nf6G2qJ) 0))
            {
                this.hYFIQdsFtnZ(e);
            }
            if (!this.tYjIdg983gB())
            {
                this.IryIQB1cTAO(false);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DvrIQQO4cgC(FRPaintEventArgs  , TableCell  )
        {
            Pen pen =  .Cache.GetPen(Color.Black, 3f, DashStyle.Solid);
             .Graphics.DrawRectangle(pen, (float) ( .AbsLeft *  .ScaleX), (float) ( .AbsTop *  .ScaleY), (float) ( .Width *  .ScaleX), (float) ( .Height *  .ScaleY));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void E7DIQcjy7wT(object  , EventArgs  )
        {
            this.x1OIdihWbOW = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fa2IQJRLcp0(bool  )
        {
            if (this.hlZId8wapKH())
            {
                DataBand band = this.mrgIdlSsxUj();
                if ( )
                {
                    band.BeforePrint += new EventHandler(this.BMeIQzqx2XF);
                }
                else
                {
                    band.BeforePrint -= new EventHandler(this.BMeIQzqx2XF);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FinalizeComponent()
        {
            base.FinalizeComponent();
            this.fa2IQJRLcp0(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override ContextMenuBar GetCellContextMenu(TableCell cell)
        {
            if (base.Report.Designer.SelectedObjects.Count == 1)
            {
                vXjD3vWMEpN7nf6G2qJ qj;
                MatrixDescriptor descriptor;
                bool flag;
                this.gGQIQ6Q6q6T(cell, out qj, out descriptor, out flag);
                switch (qj)
                {
                    case ((vXjD3vWMEpN7nf6G2qJ) 1):
                    case ((vXjD3vWMEpN7nf6G2qJ) 2):
                        if (flag)
                        {
                            return new PIiVnQRb2Yqyb8Wqvqp(this, qj, descriptor);
                        }
                        if (descriptor == null)
                        {
                            break;
                        }
                        return new Um9gSdRVcpUDlSLKP5M(this, qj, descriptor);

                    case ((vXjD3vWMEpN7nf6G2qJ) 3):
                        if (descriptor == null)
                        {
                            break;
                        }
                        return new dReV28Jc8CZoomxUnfi(this, qj, descriptor);

                    default:
                        break;
                }
            }
            return new uNTvJS62tMk1I7lRRCs(this, (vXjD3vWMEpN7nf6G2qJ) 0, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override SmartTagBase GetCellSmartTag(TableCell cell)
        {
            vXjD3vWMEpN7nf6G2qJ qj;
            MatrixDescriptor descriptor;
            bool flag;
            this.gGQIQ6Q6q6T(cell, out qj, out descriptor, out flag);
            return (((descriptor == null) || flag) ? null : new sWDrhpJn2mnUtmNLiZV(this, descriptor));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new MGIqHgRmZkDCy1NSWim(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!this.hlZId8wapKH())
            {
                this.UfKId2c8jdU().ACQg7bteq8Y();
                this.UfKId2c8jdU().A8Xg7h4lQYn();
            }
            this.UfKId2c8jdU().ubig7FGKptj();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            this.UfKId2c8jdU().RuUg7ePOGrc();
            List<MatrixDescriptor> list2 = new List<MatrixDescriptor>();
            list2.AddRange(this.Data.Columns.ToArray());
            list2.AddRange(this.Data.Rows.ToArray());
            list2.AddRange(this.Data.Cells.ToArray());
            foreach (MatrixDescriptor descriptor in list2)
            {
                list.Add(descriptor.Expression);
                if (descriptor.TemplateCell != null)
                {
                    descriptor.TemplateCell.AllowExpressions = false;
                }
            }
            if (!string.IsNullOrEmpty(this.Filter))
            {
                list.Add(this.Filter);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints()
        {
            if (!this.AutoSize)
            {
                return base.GetSelectionPoints();
            }
            return new SelectionPoint[] { new SelectionPoint(this.AbsLeft, this.AbsTop, SizingPoint.LeftTop) };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gGQIQ6Q6q6T(TableCell  , out vXjD3vWMEpN7nf6G2qJ  , out MatrixDescriptor  , out bool  )
        {
              = (vXjD3vWMEpN7nf6G2qJ) 0;
              = null;
              = false;
            bool flag = this.Data.Columns.Count == 0;
            bool flag2 = this.Data.Rows.Count == 0;
            bool flag3 = this.Data.Cells.Count == 0;
            if (flag)
            {
                this.Data.Columns.Add(new MatrixHeaderDescriptor("", false));
            }
            if (flag2)
            {
                this.Data.Rows.Add(new MatrixHeaderDescriptor("", false));
            }
            if (flag3)
            {
                this.Data.Cells.Add(new MatrixCellDescriptor());
            }
            this.UfKId2c8jdU().RuUg7ePOGrc();
            foreach (MatrixHeaderDescriptor descriptor in this.Data.Columns)
            {
                if (ReferenceEquals(descriptor.TemplateCell,  ) || ReferenceEquals(descriptor.TemplateTotalCell,  ))
                {
                      = (vXjD3vWMEpN7nf6G2qJ) 1;
                    if (!flag)
                    {
                          = descriptor;
                    }
                      = ReferenceEquals(descriptor.TemplateTotalCell,  );
                }
            }
            foreach (MatrixHeaderDescriptor descriptor2 in this.Data.Rows)
            {
                if (ReferenceEquals(descriptor2.TemplateCell,  ) || ReferenceEquals(descriptor2.TemplateTotalCell,  ))
                {
                      = (vXjD3vWMEpN7nf6G2qJ) 2;
                    if (!flag2)
                    {
                          = descriptor2;
                    }
                      = ReferenceEquals(descriptor2.TemplateTotalCell,  );
                }
            }
            foreach (MatrixCellDescriptor descriptor3 in this.Data.Cells)
            {
                if (ReferenceEquals(descriptor3.TemplateCell,  ))
                {
                      = (vXjD3vWMEpN7nf6G2qJ) 3;
                    if (!flag3)
                    {
                          = descriptor3;
                    }
                }
            }
            if (( .Address.X >= this.FixedColumns) && ( .Address.Y >= this.FixedRows))
            {
                  = (vXjD3vWMEpN7nf6G2qJ) 3;
            }
            if (flag)
            {
                this.Data.Columns.Clear();
            }
            if (flag2)
            {
                this.Data.Rows.Clear();
            }
            if (flag3)
            {
                this.Data.Cells.Clear();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GIVIQumMp3u()
        {
            base.ResultTable.Dispose();
            base.Hm528e0K0wD(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void HandleCellDoubleClick(TableCell cell)
        {
            vXjD3vWMEpN7nf6G2qJ qj;
            MatrixDescriptor descriptor;
            bool flag;
            this.gGQIQ6Q6q6T(cell, out qj, out descriptor, out flag);
            if ((descriptor == null) || flag)
            {
                if (cell.HasFlag(Flags.CanEdit) && (!cell.HasRestriction(Restrictions.DontEdit) && cell.InvokeEditor()))
                {
                    base.Report.Designer.SetModified(cell, "Change");
                }
            }
            else
            {
                using (ptu9wPAGbGpydxtnDOJ ndoj = new ptu9wPAGbGpydxtnDOJ(base.Report))
                {
                    ndoj.BCt23EPk9ak(descriptor.Expression);
                    if (ndoj.ShowDialog() == DialogResult.OK)
                    {
                        descriptor.Expression = ndoj.TAZ23jiYV3Z();
                        this.BuildTemplate();
                        base.Report.Designer.SetModified(cell, "Change");
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragDrop(FRMouseEventArgs e)
        {
            if (this.qgRIdt2bMmg.AfTIdebYjqj != ((vXjD3vWMEpN7nf6G2qJ) 0))
            {
                string text = (e.DragSource as TextObject).Text;
                MatrixDescriptor source = this.qgRIdt2bMmg.RDlIdbOX9XR;
                MatrixDescriptor descriptor2 = null;
                switch (this.qgRIdt2bMmg.AfTIdebYjqj)
                {
                    case ((vXjD3vWMEpN7nf6G2qJ) 1):
                        descriptor2 = new MatrixHeaderDescriptor(text);
                        if (source != null)
                        {
                            descriptor2.Assign(source);
                        }
                        if (this.qgRIdt2bMmg.s0dIdWSTilj == ((vXjD3vWMEpN7nf6G2qJ) 3))
                        {
                            descriptor2.TemplateCell = null;
                        }
                        this.Data.Columns.Insert(this.qgRIdt2bMmg.F4PIdwBGb2t, descriptor2 as MatrixHeaderDescriptor);
                        break;

                    case ((vXjD3vWMEpN7nf6G2qJ) 2):
                        descriptor2 = new MatrixHeaderDescriptor(text);
                        if (source != null)
                        {
                            descriptor2.Assign(source);
                        }
                        if (this.qgRIdt2bMmg.s0dIdWSTilj == ((vXjD3vWMEpN7nf6G2qJ) 3))
                        {
                            descriptor2.TemplateCell = null;
                        }
                        this.Data.Rows.Insert(this.qgRIdt2bMmg.F4PIdwBGb2t, descriptor2 as MatrixHeaderDescriptor);
                        break;

                    case ((vXjD3vWMEpN7nf6G2qJ) 3):
                        descriptor2 = new MatrixCellDescriptor(text);
                        if (source != null)
                        {
                            descriptor2.Assign(source);
                        }
                        if (this.qgRIdt2bMmg.s0dIdWSTilj != ((vXjD3vWMEpN7nf6G2qJ) 3))
                        {
                            descriptor2.TemplateCell = null;
                        }
                        this.CellsSideBySide = this.qgRIdt2bMmg.GR4IdFfIyZ6;
                        this.Data.Cells.Insert(this.qgRIdt2bMmg.F4PIdwBGb2t, descriptor2 as MatrixCellDescriptor);
                        break;

                    default:
                        break;
                }
                switch (this.qgRIdt2bMmg.s0dIdWSTilj)
                {
                    case ((vXjD3vWMEpN7nf6G2qJ) 1):
                        this.Data.Columns.Remove(source as MatrixHeaderDescriptor);
                        break;

                    case ((vXjD3vWMEpN7nf6G2qJ) 2):
                        this.Data.Rows.Remove(source as MatrixHeaderDescriptor);
                        break;

                    case ((vXjD3vWMEpN7nf6G2qJ) 3):
                        this.Data.Cells.Remove(source as MatrixCellDescriptor);
                        break;

                    default:
                        break;
                }
                if (this.DataSource == null)
                {
                    if (text.StartsWith("[") && text.EndsWith("]"))
                    {
                        text = text.Substring(1, text.Length - 2);
                    }
                    this.DataSource = waqwZJPTj7IgHv4T2gk.ctv2NQQHT7t(base.Report.Dictionary, text);
                }
                this.UfKId2c8jdU().wGbg7WSJCew();
                if (descriptor2 != null)
                {
                    base.Report.Designer.SelectedObjects.Clear();
                    base.Report.Designer.SelectedObjects.Add(descriptor2.TemplateCell);
                }
            }
            this.qgRIdt2bMmg.AfTIdebYjqj = (vXjD3vWMEpN7nf6G2qJ) 0;
            this.qgRIdt2bMmg.s0dIdWSTilj = (vXjD3vWMEpN7nf6G2qJ) 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragOver(FRMouseEventArgs e)
        {
            if (!base.IsAncestor)
            {
                this.qgRIdt2bMmg.AfTIdebYjqj = (vXjD3vWMEpN7nf6G2qJ) 0;
                this.qgRIdt2bMmg.xYmIdhWCppj = Rectangle.Empty;
                if (e.DragSource is TextObject)
                {
                    bool flag = this.Data.Columns.Count == 0;
                    bool flag2 = this.Data.Rows.Count == 0;
                    bool flag3 = this.Data.Cells.Count == 0;
                    if (flag)
                    {
                        this.Data.Columns.Add(new MatrixHeaderDescriptor("", false));
                    }
                    if (flag2)
                    {
                        this.Data.Rows.Add(new MatrixHeaderDescriptor("", false));
                    }
                    if (flag3)
                    {
                        this.Data.Cells.Add(new MatrixCellDescriptor());
                    }
                    this.UfKId2c8jdU().RuUg7ePOGrc();
                    PointF point = new PointF(e.X, e.Y);
                    foreach (MatrixHeaderDescriptor descriptor in this.Data.Columns)
                    {
                        TableCell templateCell = descriptor.TemplateCell;
                        if (!ReferenceEquals(templateCell, e.DragSource) && templateCell.PointInObject(point))
                        {
                            this.qgRIdt2bMmg.AfTIdebYjqj = (vXjD3vWMEpN7nf6G2qJ) 1;
                            this.qgRIdt2bMmg.F4PIdwBGb2t = this.Data.Columns.IndexOf(descriptor) + 1;
                            this.qgRIdt2bMmg.PwuIdDe3sCZ = templateCell;
                            float bottom = templateCell.Bottom;
                            float width = templateCell.Width;
                            if (flag || (point.Y < (templateCell.AbsTop + (templateCell.Height / 2f))))
                            {
                                if (descriptor.TemplateTotalCell != null)
                                {
                                    width += descriptor.TemplateTotalCell.Width;
                                }
                                bottom = templateCell.Top;
                                this.qgRIdt2bMmg.F4PIdwBGb2t--;
                            }
                            this.qgRIdt2bMmg.xYmIdhWCppj = new RectangleF(templateCell.Left, bottom, flag ? 0f : width, 0f);
                            e.DragMessage = Res.Get("ComponentsMisc,Matrix,NewColumn");
                        }
                    }
                    foreach (MatrixHeaderDescriptor descriptor2 in this.Data.Rows)
                    {
                        TableCell templateCell = descriptor2.TemplateCell;
                        if (!ReferenceEquals(templateCell, e.DragSource) && templateCell.PointInObject(point))
                        {
                            this.qgRIdt2bMmg.AfTIdebYjqj = (vXjD3vWMEpN7nf6G2qJ) 2;
                            this.qgRIdt2bMmg.F4PIdwBGb2t = this.Data.Rows.IndexOf(descriptor2) + 1;
                            this.qgRIdt2bMmg.PwuIdDe3sCZ = templateCell;
                            float right = templateCell.Right;
                            float height = templateCell.Height;
                            if (flag2 || (point.X < (templateCell.AbsLeft + (templateCell.Width / 2f))))
                            {
                                if (descriptor2.TemplateTotalCell != null)
                                {
                                    height += descriptor2.TemplateTotalCell.Height;
                                }
                                right = templateCell.Left;
                                this.qgRIdt2bMmg.F4PIdwBGb2t--;
                            }
                            this.qgRIdt2bMmg.xYmIdhWCppj = new RectangleF(right, templateCell.Top, 0f, flag2 ? 0f : height);
                            e.DragMessage = Res.Get("ComponentsMisc,Matrix,NewRow");
                        }
                    }
                    foreach (MatrixCellDescriptor descriptor3 in this.Data.Cells)
                    {
                        TableCell templateCell = descriptor3.TemplateCell;
                        if (!ReferenceEquals(templateCell, e.DragSource) && templateCell.PointInObject(point))
                        {
                            this.qgRIdt2bMmg.AfTIdebYjqj = (vXjD3vWMEpN7nf6G2qJ) 3;
                            this.qgRIdt2bMmg.PwuIdDe3sCZ = templateCell;
                            bool flag4 = Math.Min((float) (point.X - templateCell.AbsLeft), (float) (templateCell.AbsRight - point.X)) < 10f;
                            if ((this.Data.Cells.Count < 2) || this.CellsSideBySide)
                            {
                                this.qgRIdt2bMmg.F4PIdwBGb2t = this.Data.Cells.IndexOf(descriptor3) + 1;
                                this.qgRIdt2bMmg.GR4IdFfIyZ6 = true;
                                float right = templateCell.Right;
                                if (point.X < (templateCell.AbsLeft + (templateCell.Width / 2f)))
                                {
                                    right = templateCell.Left;
                                    this.qgRIdt2bMmg.F4PIdwBGb2t--;
                                }
                                this.qgRIdt2bMmg.xYmIdhWCppj = new RectangleF(right, templateCell.Top, 0f, templateCell.Height);
                            }
                            if (((this.Data.Cells.Count < 2) && !flag4) || ((this.Data.Cells.Count >= 2) && !this.CellsSideBySide))
                            {
                                this.qgRIdt2bMmg.F4PIdwBGb2t = this.Data.Cells.IndexOf(descriptor3) + 1;
                                this.qgRIdt2bMmg.GR4IdFfIyZ6 = false;
                                float bottom = templateCell.Bottom;
                                if (point.Y < (templateCell.AbsTop + (templateCell.Height / 2f)))
                                {
                                    bottom = templateCell.Top;
                                    this.qgRIdt2bMmg.F4PIdwBGb2t--;
                                }
                                this.qgRIdt2bMmg.xYmIdhWCppj = new RectangleF(templateCell.Left, bottom, templateCell.Width, 0f);
                            }
                            if (flag3)
                            {
                                this.qgRIdt2bMmg.F4PIdwBGb2t = 0;
                                this.qgRIdt2bMmg.xYmIdhWCppj = RectangleF.Empty;
                            }
                            e.DragMessage = Res.Get("ComponentsMisc,Matrix,NewCell");
                        }
                    }
                    if (flag)
                    {
                        this.Data.Columns.Clear();
                    }
                    if (flag2)
                    {
                        this.Data.Rows.Clear();
                    }
                    if (flag3)
                    {
                        this.Data.Cells.Clear();
                    }
                    e.Handled = this.PointInObject(point);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleKeyDown(Control sender, KeyEventArgs e)
        {
            bool flag = false;
            SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
            if (this.IsSelected && (selectedObjects[0] is TableCell))
            {
                vXjD3vWMEpN7nf6G2qJ qj;
                MatrixDescriptor descriptor;
                bool flag2;
                TableCell cell = selectedObjects[0] as TableCell;
                this.gGQIQ6Q6q6T(cell, out qj, out descriptor, out flag2);
                Keys keyCode = e.KeyCode;
                if (keyCode == Keys.Enter)
                {
                    if ((descriptor != null) && !flag2)
                    {
                        this.HandleCellDoubleClick(cell);
                        flag = true;
                    }
                }
                else if ((keyCode == Keys.Delete) && (qj != ((vXjD3vWMEpN7nf6G2qJ) 0)))
                {
                    if ((descriptor != null) && !base.IsAncestor)
                    {
                        if (flag2)
                        {
                            (descriptor as MatrixHeaderDescriptor).Totals = false;
                        }
                        else
                        {
                            switch (qj)
                            {
                                case ((vXjD3vWMEpN7nf6G2qJ) 1):
                                    this.Data.Columns.Remove(descriptor as MatrixHeaderDescriptor);
                                    break;

                                case ((vXjD3vWMEpN7nf6G2qJ) 2):
                                    this.Data.Rows.Remove(descriptor as MatrixHeaderDescriptor);
                                    break;

                                case ((vXjD3vWMEpN7nf6G2qJ) 3):
                                    this.Data.Cells.Remove(descriptor as MatrixCellDescriptor);
                                    break;

                                default:
                                    break;
                            }
                        }
                    }
                    flag = true;
                }
                if (!flag)
                {
                    base.HandleKeyDown(sender, e);
                }
                else
                {
                    e.Handled = true;
                    this.BuildTemplate();
                    base.Report.Designer.SetModified(this, "Change");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
            if (!this.z6RIdoUVDWw())
            {
                base.HandleMouseDown(e);
            }
            else
            {
                e.Handled = true;
                e.Mode = WorkspaceMode2.Custom;
                e.ActiveObject = this;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseMove(FRMouseEventArgs e)
        {
            if (this.z6RIdoUVDWw() && (e.Button == MouseButtons.Left))
            {
                e.DragSource = this.pGgIdTi4lr1;
                this.HandleDragOver(e);
            }
            else
            {
                base.HandleMouseMove(e);
                if (this.AutoSize && ((base.Dja286SrCEH() == ((ICikPf664B17bNUIlJW) 4)) || (base.Dja286SrCEH() == ((ICikPf664B17bNUIlJW) 5))))
                {
                    base.GBV28BkCdtN((ICikPf664B17bNUIlJW) 0);
                    e.Handled = false;
                    e.Mode = WorkspaceMode2.None;
                    e.Cursor = Cursors.Default;
                }
                if ((this.pGgIdTi4lr1 != null) && (e.Button == MouseButtons.None))
                {
                    PointF pt = new PointF(e.X, e.Y);
                    RectangleF absBounds = this.pGgIdTi4lr1.AbsBounds;
                    RectangleF ef2 = absBounds;
                    absBounds.Inflate(-3f, -3f);
                    ef2.Inflate(3f, 3f);
                    this.XgfIdsCtepe = ef2.Contains(pt) && !absBounds.Contains(pt);
                    if (this.XgfIdsCtepe)
                    {
                        e.Handled = true;
                        e.Cursor = Cursors.SizeAll;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
            if (!this.z6RIdoUVDWw())
            {
                base.HandleMouseUp(e);
            }
            else
            {
                this.HandleDragDrop(e);
                this.pGgIdTi4lr1 = null;
                base.Report.Designer.SetModified(this, "Change");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool hlZId8wapKH()
        {
            DataBand band = this.mrgIdlSsxUj();
            return ((band != null) && ReferenceEquals(this.DataSource, band.DataSource));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hYFIQdsFtnZ(FRPaintEventArgs  )
        {
            this.qgRIdt2bMmg.PwuIdDe3sCZ.DrawDragAcceptFrame( , Color.Red);
            if ((this.qgRIdt2bMmg.xYmIdhWCppj.Width > 0f) || (this.qgRIdt2bMmg.xYmIdhWCppj.Height > 0f))
            {
                Graphics graphics =  .Graphics;
                int num = (int) Math.Round((double) ((this.qgRIdt2bMmg.xYmIdhWCppj.Left + this.AbsLeft) *  .ScaleX));
                int num2 = (int) Math.Round((double) ((this.qgRIdt2bMmg.xYmIdhWCppj.Top + this.AbsTop) *  .ScaleY));
                int num3 = ((int) Math.Round((double) (this.qgRIdt2bMmg.xYmIdhWCppj.Width *  .ScaleX))) + num;
                int num4 = ((int) Math.Round((double) (this.qgRIdt2bMmg.xYmIdhWCppj.Height *  .ScaleY))) + num2;
                graphics.DrawLine( .Cache.GetPen(Color.Red, 1f, DashStyle.Solid), num, num2, num3, num4);
                Pen red = Pens.Red;
                Brush brush = Brushes.Red;
                if (this.qgRIdt2bMmg.xYmIdhWCppj.Width == 0f)
                {
                    Point[] points = new Point[] { new Point(num, num2), new Point(num - 4, num2 - 4), new Point(num + 4, num2 - 4), new Point(num, num2) };
                    graphics.FillPolygon(brush, points);
                    graphics.DrawPolygon(red, points);
                    points = new Point[] { new Point(num, num4), new Point(num - 4, num4 + 4), new Point(num + 4, num4 + 4), new Point(num, num4) };
                    graphics.FillPolygon(brush, points);
                    graphics.DrawPolygon(red, points);
                }
                else
                {
                    Point[] points = new Point[] { new Point(num, num2), new Point(num - 4, num2 - 4), new Point(num - 4, num2 + 4), new Point(num, num2) };
                    graphics.FillPolygon(brush, points);
                    graphics.DrawPolygon(red, points);
                    points = new Point[] { new Point(num3, num2), new Point(num3 + 4, num2 - 4), new Point(num3 + 4, num2 + 4), new Point(num3, num2) };
                    graphics.FillPolygon(brush, points);
                    graphics.DrawPolygon(red, points);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            base.InitializeComponent();
            this.fa2IQJRLcp0(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IryIQB1cTAO(bool  )
        {
            this.UfKId2c8jdU().RuUg7ePOGrc();
            int num = 0;
            while (num < this.UfKId2c8jdU().Queg7fbHJlp())
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.UfKId2c8jdU().FlAg7dqviRh())
                    {
                        num++;
                        break;
                    }
                    TableCell cell = base[num + this.FixedColumns, num2 + this.FixedRows];
                    if ( )
                    {
                        cell.Text = "";
                    }
                    else
                    {
                        cell.SetFlags(Flags.CanEdit, false);
                    }
                    num2++;
                }
            }
            int num3 = 0;
            while (num3 < this.ColumnCount)
            {
                int num4 = 0;
                while (true)
                {
                    vXjD3vWMEpN7nf6G2qJ qj;
                    MatrixDescriptor descriptor;
                    bool flag;
                    if (num4 >= this.RowCount)
                    {
                        num3++;
                        break;
                    }
                    TableCell cell2 = base[num3, num4];
                    this.gGQIQ6Q6q6T(cell2, out qj, out descriptor, out flag);
                    cell2.SetFlags(Flags.HasSmartTag, (descriptor != null) && !flag);
                    num4++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private DataBand mrgIdlSsxUj()
        {
            DataBand parent = null;
            if (this.SoRIdY7kmA0() is GroupFooterBand)
            {
                parent = ((this.SoRIdY7kmA0() as GroupFooterBand).Parent as GroupHeaderBand).Bgt2fCLGsVy();
            }
            else if (this.SoRIdY7kmA0() is DataFooterBand)
            {
                parent = this.SoRIdY7kmA0().Parent as DataBand;
            }
            return parent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            this.BuildTemplate();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnManualBuild(EventArgs e)
        {
            if (this.KywIdG7dSUd != null)
            {
                this.KywIdG7dSUd(this, e);
            }
            base.InvokeEvent(this.ManualBuildEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnModifyResult(EventArgs e)
        {
            if (this.MIWId3Xtmk4 != null)
            {
                this.MIWId3Xtmk4(this, e);
            }
            base.InvokeEvent(this.ModifyResultEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            BandBase parent = base.Parent as BandBase;
            if (this.l7KIdLVHGCw && ((parent == null) || parent.Visible))
            {
                if (parent != null)
                {
                    parent.AfterPrint -= new EventHandler(base.ResultTable.IfrgShnUDc4);
                }
                this.GIVIQumMp3u();
                this.Visible = this.l7KIdLVHGCw;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rKgIQySBuFA()
        {
            base.Hm528e0K0wD(new TableResult());
            base.ResultTable.OriginalComponent = base.OriginalComponent;
            base.ResultTable.Alias = base.Alias;
            base.ResultTable.Border = this.Border.Clone();
            base.ResultTable.Fill = this.Fill.Clone();
            base.ResultTable.Bounds = base.Bounds;
            base.ResultTable.RepeatHeaders = base.RepeatHeaders;
            base.ResultTable.Layout = base.Layout;
            base.ResultTable.WrappedGap = base.WrappedGap;
            base.ResultTable.AdjustSpannedCellsWidth = base.AdjustSpannedCellsWidth;
            base.ResultTable.SetReport(base.Report);
            base.ResultTable.AfterData += new EventHandler(this.sodIQrRuLxc);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            this.l7KIdLVHGCw = this.Visible;
            BandBase parent = base.Parent as BandBase;
            if (this.Visible && ((parent == null) || parent.Visible))
            {
                this.rKgIQySBuFA();
                this.Visible = false;
                if (parent != null)
                {
                    parent.Height = this.Top;
                    parent.CanGrow = false;
                    parent.CanShrink = false;
                    parent.AfterPrint += new EventHandler(base.ResultTable.IfrgShnUDc4);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            base.SelectionChanged();
            this.pGgIdTi4lr1 = null;
            this.qgRIdt2bMmg.s0dIdWSTilj = (vXjD3vWMEpN7nf6G2qJ) 0;
            this.qgRIdt2bMmg.RDlIdbOX9XR = null;
            if (this.IsSelected && (base.Report.Designer.SelectedObjects.Count == 1))
            {
                TableCell cell = base.Report.Designer.SelectedObjects[0] as TableCell;
                if (cell != null)
                {
                    bool flag;
                    this.gGQIQ6Q6q6T(cell, out this.qgRIdt2bMmg.s0dIdWSTilj, out this.qgRIdt2bMmg.RDlIdbOX9XR, out flag);
                    if ((this.qgRIdt2bMmg.RDlIdbOX9XR != null) && !flag)
                    {
                        this.pGgIdTi4lr1 = cell;
                    }
                    else
                    {
                        this.qgRIdt2bMmg.s0dIdWSTilj = (vXjD3vWMEpN7nf6G2qJ) 0;
                        this.qgRIdt2bMmg.RDlIdbOX9XR = null;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            if (writer.SerializeTo == SerializeTo.SourcePages)
            {
                this.IryIQB1cTAO(true);
            }
            else
            {
                writer.Write(this.Data.Columns);
                writer.Write(this.Data.Rows);
                writer.Write(this.Data.Cells);
            }
            base.Serialize(writer);
            MatrixObject diffObject = writer.DiffObject as MatrixObject;
            if (this.AutoSize != diffObject.AutoSize)
            {
                writer.WriteBool("AutoSize", this.AutoSize);
            }
            if (this.CellsSideBySide != diffObject.CellsSideBySide)
            {
                writer.WriteBool("CellsSideBySide", this.CellsSideBySide);
            }
            if (this.KeepCellsSideBySide != diffObject.KeepCellsSideBySide)
            {
                writer.WriteBool("KeepCellsSideBySide", this.KeepCellsSideBySide);
            }
            if (!ReferenceEquals(this.DataSource, diffObject.DataSource))
            {
                writer.WriteRef("DataSource", this.DataSource);
            }
            if (this.Filter != diffObject.Filter)
            {
                writer.WriteStr("Filter", this.Filter);
            }
            if (this.ShowTitle != diffObject.ShowTitle)
            {
                writer.WriteBool("ShowTitle", this.ShowTitle);
            }
            if (this.Style != diffObject.Style)
            {
                writer.WriteStr("Style", this.Style);
            }
            if (this.MatrixEvenStylePriority != diffObject.MatrixEvenStylePriority)
            {
                writer.WriteValue("MatrixEvenStylePriority", this.MatrixEvenStylePriority);
            }
            if (this.ManualBuildEvent != diffObject.ManualBuildEvent)
            {
                writer.WriteStr("ManualBuildEvent", this.ManualBuildEvent);
            }
            if (this.ModifyResultEvent != diffObject.ModifyResultEvent)
            {
                writer.WriteStr("ModifyResultEvent", this.ModifyResultEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sodIQrRuLxc(object  , EventArgs  )
        {
            this.OnModifyResult( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private BandBase SoRIdY7kmA0()
        {
            BandBase band = base.Band;
            if (band is ChildBand)
            {
                band = (band as ChildBand).hwY2aJpIxQj();
            }
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool tYjIdg983gB() => 
            !base.IsDesigning && ((this.Data.Columns.Count == 0) && (this.Data.Rows.Count == 0));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Pok1SeTHvMGNkjM9IE7 UfKId2c8jdU() => 
            this.y7kIdNPY4IV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Variant Value(int index)
        {
            object obj2 = this.UfKId2c8jdU().p3Eg7B9mke2()[index];
            return new Variant(0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool z6RIdoUVDWw() => 
            (this.pGgIdTi4lr1 != null) && this.XgfIdsCtepe;

        [Category("Behavior"), DefaultValue(true)]
        public bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xV9IdnnZe2m;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.xV9IdnnZe2m = value;
                foreach (TableColumn column in base.Columns)
                {
                    column.AutoSize = this.AutoSize;
                }
                foreach (TableRow row in base.Rows)
                {
                    row.AutoSize = this.AutoSize;
                }
            }
        }

        [DefaultValue(false), Category("Behavior")]
        public bool CellsSideBySide
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tviIdXh49pT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.tviIdXh49pT != value)
                {
                    this.tviIdXh49pT = value;
                    if (base.IsDesigning)
                    {
                        foreach (MatrixCellDescriptor descriptor in this.Data.Cells)
                        {
                            descriptor.TemplateColumn = null;
                            descriptor.TemplateRow = null;
                        }
                        this.BuildTemplate();
                    }
                }
            }
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool KeepCellsSideBySide
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.y9qIdMvs8Ge;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.y9qIdMvs8Ge = value;
        }

        [Category("Data")]
        public DataSourceBase DataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.x1OIdihWbOW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(this.x1OIdihWbOW, value))
                {
                    if (this.x1OIdihWbOW != null)
                    {
                        this.x1OIdihWbOW.Disposed -= new EventHandler(this.E7DIQcjy7wT);
                    }
                    if (value != null)
                    {
                        value.Disposed += new EventHandler(this.E7DIQcjy7wT);
                    }
                }
                this.x1OIdihWbOW = value;
            }
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vtwIdSgUENi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vtwIdSgUENi = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool ShowTitle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nrqId7MVfeK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.nrqId7MVfeK = value;
                if (base.IsDesigning)
                {
                    this.BuildTemplate();
                }
            }
        }

        [Category("Appearance"), Editor(typeof(rW5UZhyt8yRK3TpibSR), typeof(UITypeEditor))]
        public string Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mooId4kt76g;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.mooId4kt76g = value;
                this.UfKId2c8jdU().o0Tg7De9Z54();
            }
        }

        [DefaultValue(0), Category("Behavior")]
        public FastReport.Matrix.MatrixEvenStylePriority MatrixEvenStylePriority
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FIeId9LTpna;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FIeId9LTpna = value;
        }

        [Category("Build")]
        public string ManualBuildEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ta3IdOfc9r1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ta3IdOfc9r1 = value;
        }

        [Category("Build")]
        public string ModifyResultEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dhDIdvyfENH;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dhDIdvyfENH = value;
        }

        [Browsable(false)]
        public MatrixData Data =>
            this.sbAId1y7ktL;

        [Browsable(false)]
        public object[] ColumnValues
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aJEIdCQvLf7;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aJEIdCQvLf7 = value;
        }

        [Browsable(false)]
        public object[] RowValues
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vvLIdjbAWvr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vvLIdjbAWvr = value;
        }

        [Browsable(false)]
        public int ColumnIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HGYIdEjZF45;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HGYIdEjZF45 = value;
        }

        [Browsable(false)]
        public int RowIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sXTIdU0VJVC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sXTIdU0VJVC = value;
        }

        [Browsable(false)]
        public override int ColumnCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.ColumnCount;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ColumnCount = value;
        }

        [Browsable(false)]
        public override int RowCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.RowCount;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.RowCount = value;
        }

        [Browsable(false)]
        public int FixedRows
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.FixedRows;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.FixedRows = value;
        }

        [Browsable(false)]
        public int FixedColumns
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.FixedColumns;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.FixedColumns = value;
        }

        [Browsable(false)]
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
        public bool GrowToBottom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.GrowToBottom;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.GrowToBottom = value;
        }

        internal uW6I93yR9jcX8pBfCVJ StyleSheet =>
            this.XHNIdRxiQMh;

        private class TD6lvVWiW6IBSF0FALG
        {
            public vXjD3vWMEpN7nf6G2qJ s0dIdWSTilj;
            public vXjD3vWMEpN7nf6G2qJ AfTIdebYjqj;
            public MatrixDescriptor RDlIdbOX9XR;
            public int F4PIdwBGb2t;
            public RectangleF xYmIdhWCppj;
            public bool GR4IdFfIyZ6;
            public TableCell PwuIdDe3sCZ;
        }
    }
}

