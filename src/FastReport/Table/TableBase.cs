namespace FastReport.Table
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using h4NBuMAoIlRPhQNAZK4;
    using LR4c2QWQ0GV3ZiaHUbw;
    using Npa4wDXQbNyX6JiXk8;
    using OPY2nPJf5U9Ht5vxIXu;
    using S1cG2G6PYPFpIeX9iwl;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using ul5TTqZ9PWE6kZvCVt;

    public class TableBase : BreakableComponent, IParent
    {
        private TableRowCollection EBg25ZkkBp9;
        private TableColumnCollection kPC252u4pnQ;
        private nkMX2ErPxsYIRBagC2 r2h25ItN23k;
        private int C4n25gf0w2I;
        private int yN025VKfcDf;
        private bool J5w25oj9sYp;
        private TableLayout S7K25pLxD8s;
        private float MZc25YJFVdo;
        private bool pbq25AWbosj;
        private bool F7v25leQQR4;
        private bool et325kB3MR1;
        private ICikPf664B17bNUIlJW aDm258jFWDE;
        private Point aTI255e8sct;
        private XeK6YZWBrv1kQqOCg7R LeE25nc73Xl;
        private List<Rectangle> tAK25XonPs7;
        private TableResult An325M5DdZg;
        private zihXHYNh8GpSASlViC yJ225ikyqbA;
        private bool zLH25SxC4Er;
        private static Cursor mjy257MwgpT = ResourceLoader.GetCursor("DownArrow.cur");
        private static Cursor EBj254u1r0Q = ResourceLoader.GetCursor("RightArrow.cur");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableBase()
        {
            this.EBg25ZkkBp9 = new TableRowCollection(this);
            this.kPC252u4pnQ = new TableColumnCollection(this);
            this.LeE25nc73Xl = new XeK6YZWBrv1kQqOCg7R(this);
            this.r2h25ItN23k = new nkMX2ErPxsYIRBagC2();
            this.J5w25oj9sYp = true;
            this.CanGrow = true;
            this.CanShrink = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            if (child is TableRow)
            {
                this.Rows.Add(child as TableRow);
            }
            else if (child is TableColumn)
            {
                this.Columns.Add(child as TableColumn);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            TableBase base2 = source as TableBase;
            this.FixedRows = base2.FixedRows;
            this.FixedColumns = base2.FixedColumns;
            this.RepeatHeaders = base2.RepeatHeaders;
            this.Layout = base2.Layout;
            this.WrappedGap = base2.WrappedGap;
            this.AdjustSpannedCellsWidth = base2.AdjustSpannedCellsWidth;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object Avg(TableCell aggregateCell)
        {
            Variant variant = 0;
            int num = 0;
            bool flag = true;
            foreach (zihXHYNh8GpSASlViC ic in this.mhW28mSuymL(aggregateCell))
            {
                if (ic.Value != null)
                {
                    Variant variant2 = new Variant(ic.Value);
                    variant = !flag ? (variant + variant2) : variant2;
                    num++;
                    flag = false;
                }
            }
            return (variant / ((num == 0) ? 1 : num));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BFT28joUXef(FRPaintEventArgs  , TableCell  )
        {
             .DrawBackground( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Break(BreakableComponent breakTo)
        {
            // Invalid method body.
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override float CalcHeight()
        {
            if ((this.ColumnCount * this.RowCount) > 0x3e8)
            {
                Config.ReportSettings.MoS236G2jHZ(base.Report, Res.Get("ComponentsMisc,Table,CalcBounds"), 0, 0);
            }
            this.CalcWidth();
            for (int i = 0; i < this.Rows.Count; i++)
            {
                TableRow row = this.Rows[i];
                if (row.AutoSize)
                {
                    float num2 = base.IsDesigning ? ((float) 0x10) : ((float) (-1));
                    int num3 = 0;
                    while (true)
                    {
                        if (num3 >= this.Columns.Count)
                        {
                            if (num2 != -1f)
                            {
                                row.Height = num2;
                            }
                            break;
                        }
                        zihXHYNh8GpSASlViC ic = this.tdK28bJWxMM(num3, i);
                        if (ic.RowSpan == 1)
                        {
                            float num4 = ic.imtovxrfIx(ic.Width);
                            if (num4 > num2)
                            {
                                num2 = num4;
                            }
                        }
                        num3++;
                    }
                }
            }
            int num5 = 0;
            while (num5 < this.Rows.Count)
            {
                int num6 = 0;
                while (true)
                {
                    if (num6 >= this.Columns.Count)
                    {
                        num5++;
                        break;
                    }
                    zihXHYNh8GpSASlViC ic2 = this.tdK28bJWxMM(num6, num5);
                    if (ic2.RowSpan > 1)
                    {
                        float num7 = ic2.imtovxrfIx(ic2.Width);
                        float num8 = 0f;
                        int num9 = 0;
                        while (true)
                        {
                            if (num9 >= ic2.RowSpan)
                            {
                                TableRow row2 = this.Rows[(num5 + ic2.RowSpan) - 1];
                                if ((num8 < num7) && row2.AutoSize)
                                {
                                    row2.Height += num7 - num8;
                                }
                                break;
                            }
                            num8 += this.Rows[num5 + num9].Height;
                            num9++;
                        }
                    }
                    num6++;
                }
            }
            float num10 = 0f;
            for (int j = 0; j < this.Rows.Count; j++)
            {
                num10 += this.Rows[j].Visible ? this.Rows[j].Height : 0f;
            }
            return num10;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float CalcWidth()
        {
            for (int i = 0; i < this.Columns.Count; i++)
            {
                TableColumn column = this.Columns[i];
                if (column.AutoSize)
                {
                    float num2 = base.IsDesigning ? ((float) 0x10) : ((float) (-1));
                    int num3 = 0;
                    while (true)
                    {
                        if (num3 >= this.Rows.Count)
                        {
                            if (num2 != -1f)
                            {
                                column.Width = num2;
                            }
                            break;
                        }
                        zihXHYNh8GpSASlViC ic = this.tdK28bJWxMM(i, num3);
                        if (ic.ColSpan == 1)
                        {
                            float num4 = ic.KQjoOq0Lr9();
                            if (num4 > num2)
                            {
                                num2 = num4;
                            }
                        }
                        num3++;
                    }
                }
            }
            int num5 = 0;
            while (num5 < this.Columns.Count)
            {
                this.Columns[num5].xgfID7hIZ6J(0f);
                int num6 = 0;
                while (true)
                {
                    if (num6 >= this.Rows.Count)
                    {
                        num5++;
                        break;
                    }
                    zihXHYNh8GpSASlViC ic2 = this.tdK28bJWxMM(num5, num6);
                    if (ic2.ColSpan > 1)
                    {
                        float num7 = ic2.KQjoOq0Lr9();
                        if (this.AdjustSpannedCellsWidth && (num7 > this.Columns[num5].VncIDSxQCiR()))
                        {
                            this.Columns[num5].xgfID7hIZ6J(num7);
                        }
                        float num8 = 0f;
                        int num9 = 0;
                        while (true)
                        {
                            if (num9 >= ic2.ColSpan)
                            {
                                TableColumn column2 = this.Columns[(num5 + ic2.ColSpan) - 1];
                                if ((num8 < num7) && column2.AutoSize)
                                {
                                    column2.Width += num7 - num8;
                                }
                                break;
                            }
                            num8 += this.Columns[num5 + num9].Width;
                            num9++;
                        }
                    }
                    num6++;
                }
            }
            float num10 = 0f;
            for (int j = 0; j < this.Columns.Count; j++)
            {
                num10 += this.Columns[j].Width;
            }
            this.F7v25leQQR4 = true;
            this.Width = num10;
            this.F7v25leQQR4 = false;
            return num10;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child) => 
            (child is TableRow) || ((child is TableColumn) || (child is TableCell));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object Count(TableCell aggregateCell)
        {
            int num = 0;
            foreach (zihXHYNh8GpSASlViC ic in this.mhW28mSuymL(aggregateCell))
            {
                if (ic.Value != null)
                {
                    num++;
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateUniqueNames()
        {
            if (base.Report != null)
            {
                FastNameCreator creator = new FastNameCreator(base.Report.Y1wgM6VIkH9());
                foreach (TableRow row in this.Rows)
                {
                    if (string.IsNullOrEmpty(row.Name))
                    {
                        creator.CreateUniqueName(row);
                    }
                }
                foreach (TableColumn column in this.Columns)
                {
                    if (string.IsNullOrEmpty(column.Name))
                    {
                        creator.CreateUniqueName(column);
                    }
                }
                int num = 0;
                while (num < this.Rows.Count)
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >= this.Columns.Count)
                        {
                            num++;
                            break;
                        }
                        TableCell cell = this[num2, num];
                        if (string.IsNullOrEmpty(cell.Name))
                        {
                            creator.CreateUniqueName(cell);
                            cell.Font = FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI();
                        }
                        if (cell.Objects != null)
                        {
                            foreach (ReportComponentBase base2 in cell.Objects)
                            {
                                if (string.IsNullOrEmpty(base2.Name))
                                {
                                    creator.CreateUniqueName(base2);
                                }
                            }
                        }
                        num2++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ICikPf664B17bNUIlJW Dja286SrCEH() => 
            this.aDm258jFWDE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            if ((this.ColumnCount != 0) && (this.RowCount != 0))
            {
                this.F7v25leQQR4 = true;
                this.Width = this.Columns[this.Columns.Count - 1].Right;
                this.Height = this.Rows[this.Rows.Count - 1].Bottom;
                this.F7v25leQQR4 = false;
                base.Draw(e);
                this.pBZ28WmBItw(e);
                this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
                if (base.IsDesigning && this.IsSelected)
                {
                    e.Graphics.DrawImage(Res.GetImage(0x4b), (int) ((this.AbsLeft * e.ScaleX) + 8f), (int) ((this.AbsTop * e.ScaleY) - 8f));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Point fdG28tnewcD(PointF  , bool  )
        {
            Point pt = new Point();
            float absLeft = this.AbsLeft;
            int num2 = 0;
            while (true)
            {
                if (num2 < this.Columns.Count)
                {
                    float width = this.Columns[num2].Width;
                    if (( .X < absLeft) || ( .X >= (absLeft + width)))
                    {
                        absLeft += width;
                        num2++;
                        continue;
                    }
                    pt.X = num2;
                }
                if ( .X >= base.AbsRight)
                {
                    pt.X = this.Columns.Count - 1;
                }
                float absTop = this.AbsTop;
                int num5 = 0;
                while (true)
                {
                    if (num5 < this.Rows.Count)
                    {
                        float height = this.Rows[num5].Height;
                        if (( .Y < absTop) || ( .Y >= (absTop + height)))
                        {
                            absTop += height;
                            num5++;
                            continue;
                        }
                        pt.Y = num5;
                    }
                    if ( .Y >= base.AbsBottom)
                    {
                        pt.Y = this.Rows.Count - 1;
                    }
                    if ( )
                    {
                        foreach (Rectangle rectangle in this.KfE28hrpn3c())
                        {
                            if (rectangle.Contains(pt))
                            {
                                pt = rectangle.Location;
                                break;
                            }
                        }
                    }
                    return pt;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void GBV28BkCdtN(ICikPf664B17bNUIlJW value)
        {
            this.aDm258jFWDE = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Rectangle GdS28wwrgso()
        {
            int x = 0x3e8;
            int y = 0x3e8;
            int num3 = 0;
            int num4 = 0;
            foreach (Base base2 in base.Report.Designer.SelectedObjects)
            {
                if (base2 is TableCell)
                {
                    Point address = (base2 as TableCell).Address;
                    if (address.X < x)
                    {
                        x = address.X;
                    }
                    if (address.X > num3)
                    {
                        num3 = address.X;
                    }
                    if (address.Y < y)
                    {
                        y = address.Y;
                    }
                    if (address.Y > num4)
                    {
                        num4 = address.Y;
                    }
                }
            }
            return new Rectangle(x, y, (num3 - x) + 1, (num4 - y) + 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual ContextMenuBar GetCellContextMenu(TableCell cell) => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual SmartTagBase GetCellSmartTag(TableCell cell) => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void GetChildObjects(ObjectCollection list)
        {
            foreach (TableColumn column in this.Columns)
            {
                if (!this.zLH25SxC4Er || column.Visible)
                {
                    list.Add(column);
                }
            }
            foreach (TableRow row in this.Rows)
            {
                if (!this.zLH25SxC4Er || row.Visible)
                {
                    list.Add(row);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            !(child is TableColumn) ? (!(child is TableRow) ? 0 : this.Rows.IndexOf(child as TableRow)) : this.Columns.IndexOf(child as TableColumn);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual ContextMenuBar GetColumnContextMenu(TableColumn column) => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new WuDVwaADHqG5bZTYY9i(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual ContextMenuBar GetRowContextMenu(TableRow row) => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool GkO28uiuSV7()
        {
            if (base.Report == null)
            {
                return false;
            }
            SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
            return ((selectedObjects.Count > 0) && ((!(selectedObjects[0] is TableRow) || !ReferenceEquals((selectedObjects[0] as TableRow).Parent, this)) ? (((selectedObjects[0] is TableColumn) && ReferenceEquals((selectedObjects[0] as TableColumn).Parent, this)) || ((selectedObjects[0] is TableCell) && (((selectedObjects[0] as TableCell).Parent != null) && ReferenceEquals((selectedObjects[0] as TableCell).Parent.Parent, this)))) : true));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void h7a28aft7pQ()
        {
            int num = 0;
            while (num < this.RowCount)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.ColumnCount)
                    {
                        num++;
                        break;
                    }
                    TableCell cell = this[num2, num];
                    if ((num2 == 0) && ((this.Border.Lines & BorderLines.Left) != BorderLines.None))
                    {
                        cell.Border.LeftLine.jM9IcII3Tyw(this.Border.LeftLine);
                        Border border = cell.Border;
                        border.Lines |= BorderLines.Left;
                    }
                    if (((num2 + cell.ColSpan) == this.ColumnCount) && ((this.Border.Lines & BorderLines.Right) != BorderLines.None))
                    {
                        cell.Border.RightLine.jM9IcII3Tyw(this.Border.RightLine);
                        Border border = cell.Border;
                        border.Lines |= BorderLines.Right;
                    }
                    if ((num == 0) && ((this.Border.Lines & BorderLines.Top) != BorderLines.None))
                    {
                        cell.Border.TopLine.jM9IcII3Tyw(this.Border.TopLine);
                        Border border = cell.Border;
                        border.Lines |= BorderLines.Top;
                    }
                    if (((num + cell.RowSpan) == this.RowCount) && ((this.Border.Lines & BorderLines.Bottom) != BorderLines.None))
                    {
                        cell.Border.BottomLine.jM9IcII3Tyw(this.Border.BottomLine);
                        Border border = cell.Border;
                        border.Lines |= BorderLines.Bottom;
                    }
                    num2++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void H8Z28EOS2Rk(FRPaintEventArgs  , TableCell  )
        {
             .DrawText( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void HandleCellDoubleClick(TableCell cell)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleKeyDown(Control sender, KeyEventArgs e)
        {
            SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
            if (this.IsSelected && (selectedObjects[0] is TableCell))
            {
                TableCell cell = selectedObjects[0] as TableCell;
                int x = cell.Address.X;
                int y = cell.Address.Y;
                bool flag = false;
                Keys keyCode = e.KeyCode;
                if (keyCode == Keys.Enter)
                {
                    cell.HandleKeyDown(sender, e);
                }
                else
                {
                    switch (keyCode)
                    {
                        case Keys.Left:
                            x--;
                            flag = true;
                            break;

                        case Keys.Up:
                            y--;
                            flag = true;
                            break;

                        case Keys.Right:
                            x += cell.ColSpan;
                            flag = true;
                            break;

                        case Keys.Down:
                            y += cell.RowSpan;
                            flag = true;
                            break;

                        default:
                            if (keyCode == Keys.Delete)
                            {
                                foreach (Base base2 in selectedObjects)
                                {
                                    if (base2 is TableCell)
                                    {
                                        (base2 as TableCell).Text = "";
                                    }
                                }
                                base.Report.Designer.SetModified(null, "Change", this.Name);
                            }
                            break;
                    }
                }
                if (flag)
                {
                    if (x < 0)
                    {
                        x = 0;
                    }
                    if (x >= this.Columns.Count)
                    {
                        x = this.Columns.Count - 1;
                    }
                    if (y < 0)
                    {
                        y = 0;
                    }
                    if (y >= this.Rows.Count)
                    {
                        y = this.Rows.Count - 1;
                    }
                    this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 3;
                    this.LWp28Rd3tqf(x, y, x, y);
                    base.Report.Designer.SelectionChanged(null);
                }
                e.Handled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
            if (this.aDm258jFWDE != ((ICikPf664B17bNUIlJW) 0))
            {
                if (e.Button == MouseButtons.Left)
                {
                    this.aTI255e8sct = this.fdG28tnewcD(new PointF(e.X, e.Y), false);
                    if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 1))
                    {
                        this.LWp28Rd3tqf(this.aTI255e8sct.X, 0, this.aTI255e8sct.X, this.Rows.Count - 1);
                    }
                    else if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 2))
                    {
                        this.LWp28Rd3tqf(0, this.aTI255e8sct.Y, this.Columns.Count - 1, this.aTI255e8sct.Y);
                    }
                }
            }
            else
            {
                this.HandleMouseHover(e);
                if (e.Handled)
                {
                    e.Mode = WorkspaceMode2.Move;
                    if (this.IsSelected)
                    {
                        SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
                        if (!selectedObjects.Contains(this))
                        {
                            selectedObjects.Clear();
                            selectedObjects.Add(this);
                        }
                    }
                }
                else if (this.PointInObject(new PointF(e.X, e.Y)))
                {
                    e.Handled = true;
                    e.Mode = WorkspaceMode2.Custom;
                    e.ActiveObject = this;
                    this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 3;
                    SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
                    if (e.Button != MouseButtons.Left)
                    {
                        if (e.Button == MouseButtons.Right)
                        {
                            Point pt = this.fdG28tnewcD(new PointF(e.X, e.Y), true);
                            if (!this.GdS28wwrgso().Contains(pt))
                            {
                                selectedObjects.Clear();
                                selectedObjects.Add(this[pt.X, pt.Y]);
                            }
                        }
                    }
                    else
                    {
                        this.aTI255e8sct = this.fdG28tnewcD(new PointF(e.X, e.Y), true);
                        TableCell cell = this[this.aTI255e8sct.X, this.aTI255e8sct.Y];
                        if (e.ModifierKeys != Keys.Shift)
                        {
                            selectedObjects.Clear();
                            selectedObjects.Add(cell);
                        }
                        else if (!selectedObjects.Contains(cell))
                        {
                            selectedObjects.Add(cell);
                        }
                        else if (selectedObjects.Count > 1)
                        {
                            selectedObjects.Remove(cell);
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseHover(FRMouseEventArgs e)
        {
            if (this.IsSelected && new RectangleF(this.AbsLeft + 8f, this.AbsTop - 8f, 16f, 16f).Contains(new PointF(e.X, e.Y)))
            {
                e.Handled = true;
                e.Cursor = Cursors.SizeAll;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseMove(FRMouseEventArgs e)
        {
            PointF tf;
            base.HandleMouseMove(e);
            if (e.Handled || (e.Button != MouseButtons.None))
            {
                if ((e.Mode == WorkspaceMode2.Custom) && (e.Button == MouseButtons.Left))
                {
                    switch (this.aDm258jFWDE)
                    {
                        case ((ICikPf664B17bNUIlJW) 1):
                            this.LWp28Rd3tqf(this.aTI255e8sct.X, 0, this.fdG28tnewcD(new PointF(e.X, e.Y), false).X, this.Rows.Count - 1);
                            return;

                        case ((ICikPf664B17bNUIlJW) 2):
                            this.LWp28Rd3tqf(0, this.aTI255e8sct.Y, this.Columns.Count - 1, this.fdG28tnewcD(new PointF(e.X, e.Y), false).Y);
                            return;

                        case ((ICikPf664B17bNUIlJW) 3):
                        {
                            Point point5 = this.fdG28tnewcD(new PointF(e.X, e.Y), false);
                            this.LWp28Rd3tqf(this.aTI255e8sct.X, this.aTI255e8sct.Y, point5.X, point5.Y);
                            return;
                        }
                        case ((ICikPf664B17bNUIlJW) 4):
                        {
                            TableColumn data = e.Data as TableColumn;
                            data.Width += e.Delta.X;
                            if (((e.ModifierKeys & Keys.Control) != Keys.None) && (data.Index < (this.ColumnCount - 1)))
                            {
                                TableColumn column2;
                                this.Columns[data.Index + 1].Width = column2.Width - e.Delta.X;
                            }
                            if (data.Width > 0f)
                            {
                                break;
                            }
                            data.Width = 1f;
                            return;
                        }
                        case ((ICikPf664B17bNUIlJW) 5):
                        {
                            TableRow data = e.Data as TableRow;
                            data.Height += e.Delta.Y;
                            if (((e.ModifierKeys & Keys.Control) != Keys.None) && (data.Index < (this.RowCount - 1)))
                            {
                                TableRow row2;
                                this.Rows[data.Index + 1].Height = row2.Height - e.Delta.Y;
                            }
                            if (data.Height <= 0f)
                            {
                                data.Height = 1f;
                            }
                            break;
                        }
                        default:
                            return;
                    }
                }
                return;
            }
            else
            {
                tf = new PointF(e.X, e.Y);
                this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 0;
                this.HandleMouseHover(e);
                if (e.Handled)
                {
                    e.Handled = false;
                    return;
                }
                if (!this.IsSelected)
                {
                    goto TR_0003;
                }
                else
                {
                    float absLeft = this.AbsLeft;
                    for (int i = 0; i < this.Columns.Count; i++)
                    {
                        float width = this.Columns[i].Width;
                        absLeft += width;
                        if ((tf.Y <= this.AbsTop) || ((tf.Y >= base.AbsBottom) || ((tf.X <= (absLeft - 3f)) || (tf.X >= (absLeft + 3f)))))
                        {
                            if ((tf.Y > (this.AbsTop - 8f)) && ((tf.Y < (this.AbsTop + 2f)) && ((tf.X > (absLeft - width)) && (tf.X < absLeft))))
                            {
                                this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 1;
                                e.Cursor = mjy257MwgpT;
                                e.Data = this.Columns[i];
                                break;
                            }
                        }
                        else
                        {
                            PointF tf2 = new PointF(e.X + 3f, e.Y);
                            if (this.fdG28tnewcD(tf2, false) == this.fdG28tnewcD(tf2, true))
                            {
                                this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 4;
                                e.Cursor = Cursors.VSplit;
                                e.Data = this.Columns[i];
                                break;
                            }
                        }
                    }
                }
            }
            if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 0))
            {
                float absTop = this.AbsTop;
                for (int i = 0; i < this.Rows.Count; i++)
                {
                    float height = this.Rows[i].Height;
                    absTop += height;
                    if ((tf.X <= this.AbsLeft) || ((tf.X >= base.AbsRight) || ((tf.Y <= (absTop - 3f)) || (tf.Y >= (absTop + 3f)))))
                    {
                        if ((tf.X > (this.AbsLeft - 8f)) && ((tf.X < (this.AbsLeft + 2f)) && ((tf.Y > (absTop - height)) && (tf.Y < absTop))))
                        {
                            this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 2;
                            e.Cursor = EBj254u1r0Q;
                            e.Data = this.Rows[i];
                            break;
                        }
                    }
                    else
                    {
                        PointF tf3 = new PointF(e.X, e.Y + 3f);
                        if (this.fdG28tnewcD(tf3, false) == this.fdG28tnewcD(tf3, true))
                        {
                            this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 5;
                            e.Cursor = Cursors.HSplit;
                            e.Data = this.Rows[i];
                            break;
                        }
                    }
                }
            }
        TR_0003:
            if (this.aDm258jFWDE != ((ICikPf664B17bNUIlJW) 0))
            {
                e.Handled = true;
                e.Mode = WorkspaceMode2.Custom;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
            base.HandleMouseUp(e);
            if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 5))
            {
                if (base.Parent is BandBase)
                {
                    (base.Parent as BandBase).xes2o6Plna4();
                }
                base.Report.Designer.SetModified(null, "Size", (e.Data as TableRow).Name);
            }
            if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 4))
            {
                base.Report.Designer.SetModified(null, "Size", (e.Data as TableColumn).Name);
            }
            this.aDm258jFWDE = (ICikPf664B17bNUIlJW) 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HFC28GHE12G(FRPaintEventArgs  , TableCell  )
        {
            if (base.Report.Designer.SelectedObjects.Contains( ))
            {
                Brush brush =  .Cache.GetBrush(Color.FromArgb(0x80, SystemColors.Highlight));
                 .Graphics.FillRectangle(brush, (float) ( .AbsLeft *  .ScaleX), (float) ( .AbsTop *  .ScaleY), (float) ( .Width *  .ScaleX), (float) ( .Height *  .ScaleY));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Hm528e0K0wD(TableResult  )
        {
            this.An325M5DdZg =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool IsVisible(FRPaintEventArgs e)
        {
            if ((this.RowCount == 0) || (this.ColumnCount == 0))
            {
                return false;
            }
            this.Width = this.Columns[this.Columns.Count - 1].Right;
            this.Height = this.Rows[this.Rows.Count - 1].Bottom;
            RectangleF rect = new RectangleF(this.AbsLeft * e.ScaleX, this.AbsTop * e.ScaleY, (this.Width * e.ScaleX) + 1f, (this.Height * e.ScaleY) + 1f);
            return e.Graphics.IsVisible(rect);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool jW528H7DYvI() => 
            this is TableResult;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal List<Rectangle> KfE28hrpn3c()
        {
            if (this.tAK25XonPs7 == null)
            {
                this.tAK25XonPs7 = new List<Rectangle>();
                int num = 0;
                while (num < this.Rows.Count)
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >= this.Columns.Count)
                        {
                            num++;
                            break;
                        }
                        zihXHYNh8GpSASlViC ic = this.tdK28bJWxMM(num2, num);
                        if ((ic.ColSpan > 1) || (ic.RowSpan > 1))
                        {
                            this.tAK25XonPs7.Add(new Rectangle(num2, num, ic.ColSpan, ic.RowSpan));
                        }
                        num2++;
                    }
                }
            }
            return this.tAK25XonPs7;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Kk028JBgrpD(bool value)
        {
            this.et325kB3MR1 = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal zihXHYNh8GpSASlViC lgu28fmD5o0() => 
            this.yJ225ikyqbA;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void LWp28Rd3tqf(int  , int  , int  , int  )
        {
            Rectangle rectangle = new Rectangle {
                X = (  <  ) ?   :  ,
                Y = (  <  ) ?   :  ,
                Width = Math.Abs((int) (  -  )) + 1,
                Height = Math.Abs((int) (  -  )) + 1
            };
            SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
            selectedObjects.Clear();
            if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 2))
            {
                for (int i = rectangle.Top; i < rectangle.Bottom; i++)
                {
                    selectedObjects.Add(this.Rows[i]);
                }
            }
            else if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 1))
            {
                for (int i = rectangle.Left; i < rectangle.Right; i++)
                {
                    selectedObjects.Add(this.Columns[i]);
                }
            }
            else if (this.aDm258jFWDE == ((ICikPf664B17bNUIlJW) 3))
            {
                foreach (Rectangle rectangle2 in this.KfE28hrpn3c())
                {
                    if (rectangle.IntersectsWith(rectangle2))
                    {
                        if (rectangle2.X < rectangle.X)
                        {
                            Rectangle* rectanglePtr1 = &rectangle;
                            rectanglePtr1.Width += rectangle.X - rectangle2.X;
                            rectangle.X = rectangle2.X;
                        }
                        if (rectangle2.Right > rectangle.Right)
                        {
                            Rectangle* rectanglePtr2 = &rectangle;
                            rectanglePtr2.Width += rectangle2.Right - rectangle.Right;
                        }
                        if (rectangle2.Y < rectangle.Y)
                        {
                            Rectangle* rectanglePtr3 = &rectangle;
                            rectanglePtr3.Height += rectangle.Y - rectangle2.Y;
                            rectangle.Y = rectangle2.Y;
                        }
                        if (rectangle2.Bottom > rectangle.Bottom)
                        {
                            Rectangle* rectanglePtr4 = &rectangle;
                            rectanglePtr4.Height += rectangle2.Bottom - rectangle.Bottom;
                        }
                    }
                }
                int left = rectangle.Left;
                while (left < rectangle.Right)
                {
                    int top = rectangle.Top;
                    while (true)
                    {
                        if (top >= rectangle.Bottom)
                        {
                            left++;
                            break;
                        }
                        selectedObjects.Add(this[left, top]);
                        top++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void M4o28CJUr2w(FRPaintEventArgs  , uNEw7B6AwV4R0oH3Tf9  )
        {
            float num = 0f;
            int num2 = 0;
            while (num2 < this.Rows.Count)
            {
                float num3 = 0f;
                float height = this.Rows[num2].Height;
                int num5 = 0;
                while (true)
                {
                    if (num5 >= this.Columns.Count)
                    {
                        num += height;
                        num2++;
                        break;
                    }
                    TableCell cell = this[num5, num2];
                    float width = this.Columns[num5].Width;
                    if (!this.N9128DmGeAF(cell) && (!base.IsPrinting || cell.Printable))
                    {
                        cell.Left = num3;
                        cell.Top = num;
                        cell.Iv3XF2xKH(base.IsPrinting);
                         ( , cell);
                    }
                    num3 += width;
                    num5++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object Max(TableCell aggregateCell)
        {
            Variant variant = (float) -1.0 / (float) 0.0;
            bool flag = true;
            foreach (zihXHYNh8GpSASlViC ic in this.mhW28mSuymL(aggregateCell))
            {
                if (ic.Value != null)
                {
                    Variant variant2 = new Variant(ic.Value);
                    if (flag || (variant2 > variant))
                    {
                        variant = variant2;
                    }
                    flag = false;
                }
            }
            return variant.Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<zihXHYNh8GpSASlViC> mhW28mSuymL(TableCell  )
        {
            List<zihXHYNh8GpSASlViC> list = new List<zihXHYNh8GpSASlViC>();
            int x = this.lgu28fmD5o0().Address.X;
            int y = this.lgu28fmD5o0().Address.Y;
            TableColumn column = this.ResultTable.Columns[x];
            TableRow row = this.ResultTable.Rows[y];
            TableColumn column2 = this.Columns[ .Address.X];
            TableRow row2 = this.Rows[ .Address.Y];
            bool flag = ReferenceEquals(row.OriginalComponent, row2.OriginalComponent);
            bool flag2 = ReferenceEquals(column.OriginalComponent, column2.OriginalComponent);
            int num3 = y;
            while (true)
            {
                if ((num3 < 0) || ((num3 != y) && ReferenceEquals(this.ResultTable.Rows[num3].OriginalComponent, row.OriginalComponent)))
                {
                    break;
                }
                int num4 = x;
                while (true)
                {
                    if ((num4 >= 0) && ((num4 == x) || !ReferenceEquals(this.ResultTable.Columns[num4].OriginalComponent, column.OriginalComponent)))
                    {
                        zihXHYNh8GpSASlViC item = this.ResultTable.tdK28bJWxMM(num4, num3);
                        if (ReferenceEquals(item.CaeoKROVKS(),  ))
                        {
                            list.Add(item);
                        }
                        if (!flag2)
                        {
                            num4--;
                            continue;
                        }
                    }
                    if (flag)
                    {
                        return list;
                    }
                    else
                    {
                        num3--;
                    }
                    break;
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object Min(TableCell aggregateCell)
        {
            Variant variant = (float) 1.0 / (float) 0.0;
            bool flag = true;
            foreach (zihXHYNh8GpSASlViC ic in this.mhW28mSuymL(aggregateCell))
            {
                if (ic.Value != null)
                {
                    Variant variant2 = new Variant(ic.Value);
                    if (flag || (variant2 < variant))
                    {
                        variant = variant2;
                    }
                    flag = false;
                }
            }
            return variant.Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void MoU28QbU2y4(zihXHYNh8GpSASlViC value)
        {
            this.yJ225ikyqbA = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool N9128DmGeAF(TableCell  )
        {
            bool flag;
            Point address =  .Address;
            using (List<Rectangle>.Enumerator enumerator = this.KfE28hrpn3c().GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Rectangle current = enumerator.Current;
                        if (!current.Contains(address) || !(current.Location != address))
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnAfterInsert(InsertFrom source)
        {
            this.CreateUniqueNames();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            this.Width = TableColumn.LykID1b76IW() * 5f;
            this.Height = TableRow.SMYItMT7Ahn() * 5f;
            this.RowCount = 5;
            this.ColumnCount = 5;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oYQ2897Dp3S(FRPaintEventArgs  , TableCell  )
        {
             .Border.Draw( ,  .AbsBounds);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pBZ28WmBItw(FRPaintEventArgs  )
        {
            this.M4o28CJUr2w( , new uNEw7B6AwV4R0oH3Tf9(this.BFT28joUXef));
            this.M4o28CJUr2w( , new uNEw7B6AwV4R0oH3Tf9(this.H8Z28EOS2Rk));
            if (base.IsDesigning)
            {
                this.M4o28CJUr2w( , new uNEw7B6AwV4R0oH3Tf9(this.WN928UsiZKy));
            }
            this.M4o28CJUr2w( , new uNEw7B6AwV4R0oH3Tf9(this.oYQ2897Dp3S));
            if (base.IsDesigning && this.IsSelected)
            {
                this.M4o28CJUr2w( , new uNEw7B6AwV4R0oH3Tf9(this.HFC28GHE12G));
                this.vnC283hm3xx( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            if (child is TableRow)
            {
                this.Rows.Remove(child as TableRow);
            }
            else if (child is TableColumn)
            {
                this.Columns.Remove(child as TableColumn);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            base.RestoreState();
            foreach (TableRow row in this.Rows)
            {
                row.w51ItXX6lHR();
            }
            foreach (TableColumn column in this.Columns)
            {
                column.AyHIDiFrFBb();
            }
            int num = 0;
            while (num < this.Rows.Count)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.Columns.Count)
                    {
                        num++;
                        break;
                    }
                    this[num2, num].RestoreState();
                    num2++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            foreach (TableRow row in this.Rows)
            {
                row.w2eItnfCUjt();
            }
            foreach (TableColumn column in this.Columns)
            {
                column.vGHIDMa9Oqb();
            }
            int num = 0;
            while (num < this.Rows.Count)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.Columns.Count)
                    {
                        num++;
                        break;
                    }
                    this[num2, num].SaveState();
                    num2++;
                }
            }
            this.CanGrow = true;
            this.CanShrink = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            TableBase diffObject = writer.DiffObject as TableBase;
            this.zLH25SxC4Er = writer.SerializeTo == SerializeTo.Preview;
            base.Serialize(writer);
            if (this.FixedRows != diffObject.FixedRows)
            {
                writer.WriteInt("FixedRows", this.FixedRows);
            }
            if (this.FixedColumns != diffObject.FixedColumns)
            {
                writer.WriteInt("FixedColumns", this.FixedColumns);
            }
            if (this.RepeatHeaders != diffObject.RepeatHeaders)
            {
                writer.WriteBool("RepeatHeaders", this.RepeatHeaders);
            }
            if (this.Layout != diffObject.Layout)
            {
                writer.WriteValue("Layout", this.Layout);
            }
            if (this.WrappedGap != diffObject.WrappedGap)
            {
                writer.WriteFloat("WrappedGap", this.WrappedGap);
            }
            if (this.AdjustSpannedCellsWidth != diffObject.AdjustSpannedCellsWidth)
            {
                writer.WriteBool("AdjustSpannedCellsWidth", this.AdjustSpannedCellsWidth);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
            this.et325kB3MR1 = true;
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
            {
                if (child is TableColumn)
                {
                    if (order > this.Columns.Count)
                    {
                        order = this.Columns.Count;
                    }
                    if (zOrder <= order)
                    {
                        order--;
                    }
                    this.Columns.Remove(child as TableColumn);
                    this.Columns.Insert(order, child as TableColumn);
                }
                else if (child is TableRow)
                {
                    if (order > this.Rows.Count)
                    {
                        order = this.Rows.Count;
                    }
                    if (zOrder <= order)
                    {
                        order--;
                    }
                    this.Rows.Remove(child as TableRow);
                    this.Rows.Insert(order, child as TableRow);
                }
            }
            this.et325kB3MR1 = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool snj28cCMFtN() => 
            this.et325kB3MR1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object Sum(TableCell aggregateCell)
        {
            Variant variant = 0;
            bool flag = true;
            foreach (zihXHYNh8GpSASlViC ic in this.mhW28mSuymL(aggregateCell))
            {
                if (ic.Value != null)
                {
                    Variant variant2 = new Variant(ic.Value);
                    variant = !flag ? (variant + variant2) : variant2;
                    flag = false;
                }
            }
            return variant.Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal zihXHYNh8GpSASlViC tdK28bJWxMM(int  , int  ) => 
            ((  < 0) || ((  >= this.kPC252u4pnQ.Count) || ((  < 0) || (  >= this.EBg25ZkkBp9.Count)))) ? null : this.EBg25ZkkBp9[ ].TxaItkWQOZ7( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vnC283hm3xx(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Brush brush =  .Cache.GetBrush(Color.FromArgb(0x80, SystemColors.Highlight));
            foreach (Base base2 in base.Report.Designer.SelectedObjects)
            {
                if (base2 is TableRow)
                {
                    TableRow row = base2 as TableRow;
                    graphics.FillRectangle(brush, (float) (this.AbsLeft *  .ScaleX), (float) ((row.Top + this.AbsTop) *  .ScaleY), (float) (this.Width *  .ScaleX), (float) (row.Height *  .ScaleY));
                    continue;
                }
                if (base2 is TableColumn)
                {
                    TableColumn column = base2 as TableColumn;
                    graphics.FillRectangle(brush, (float) ((column.Left + this.AbsLeft) *  .ScaleX), (float) (this.AbsTop *  .ScaleY), (float) (column.Width *  .ScaleX), (float) (this.Height *  .ScaleY));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void VWI28KBteDP(int  , int  )
        {
            if (!this.et325kB3MR1 && ((  != 1) || (  < this.Columns.Count)))
            {
                int num = 0;
                while (num < this.Rows.Count)
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >=  )
                        {
                            this.Rows[num].VHVIt8HsgNJ( ,  );
                            num++;
                            break;
                        }
                        zihXHYNh8GpSASlViC ic = this.tdK28bJWxMM(num2, num);
                        if (  < (num2 + ic.ColSpan))
                        {
                            ic.ColSpan +=  ;
                        }
                        num2++;
                    }
                }
                this.xd328Fig89C();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void wCp28qyNmAW(int  , int  )
        {
            if (!this.et325kB3MR1 && ((  != 1) || (  < this.Rows.Count)))
            {
                int num = 0;
                while (num <  )
                {
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >= this.Columns.Count)
                        {
                            num++;
                            break;
                        }
                        zihXHYNh8GpSASlViC ic = this.tdK28bJWxMM(num2, num);
                        if (  < (num + ic.RowSpan))
                        {
                            ic.RowSpan +=  ;
                        }
                        num2++;
                    }
                }
                this.xd328Fig89C();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WN928UsiZKy(FRPaintEventArgs  , TableCell  )
        {
            if (( .Fill is SolidFill) && ((( .Fill as SolidFill).Color == Color.Transparent) || (( .Fill as SolidFill).Color == Color.White)))
            {
                 .DrawMarkers( , MarkerStyle.Rectangle);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xd328Fig89C()
        {
            this.tAK25XonPs7 = null;
        }

        [Browsable(false)]
        public TableRowCollection Rows =>
            this.EBg25ZkkBp9;

        [Browsable(false)]
        public TableColumnCollection Columns =>
            this.kPC252u4pnQ;

        internal nkMX2ErPxsYIRBagC2 Styles =>
            this.r2h25ItN23k;

        [Category("Layout"), DefaultValue(0)]
        public int FixedRows
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                int num = this.C4n25gf0w2I;
                if (num >= this.Rows.Count)
                {
                    num = this.Rows.Count - 1;
                }
                if (num < 0)
                {
                    num = 0;
                }
                return num;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.C4n25gf0w2I = value;
        }

        [Category("Layout"), DefaultValue(0)]
        public int FixedColumns
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                int num = this.yN025VKfcDf;
                if (num >= this.Columns.Count)
                {
                    num = this.Columns.Count - 1;
                }
                if (num < 0)
                {
                    num = 0;
                }
                return num;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yN025VKfcDf = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool RepeatHeaders
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.J5w25oj9sYp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.J5w25oj9sYp = value;
        }

        [DefaultValue(0), Category("Behavior")]
        public TableLayout Layout
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.S7K25pLxD8s;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.S7K25pLxD8s = value;
        }

        [DefaultValue((float) 0f), TypeConverter(typeof(UnitsConverter)), Category("Behavior")]
        public float WrappedGap
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MZc25YJFVdo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MZc25YJFVdo = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool AdjustSpannedCellsWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pbq25AWbosj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pbq25AWbosj = value;
        }

        [Browsable(false)]
        public TableCell this[int col, int row]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                ((col < 0) || ((col >= this.kPC252u4pnQ.Count) || ((row < 0) || (row >= this.EBg25ZkkBp9.Count)))) ? null : this.EBg25ZkkBp9[row][col];
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if ((col >= 0) && ((col < this.kPC252u4pnQ.Count) && ((row >= 0) && (row < this.EBg25ZkkBp9.Count))))
                {
                    this.EBg25ZkkBp9[row][col] = value;
                }
            }
        }

        [Category("Appearance")]
        public virtual int ColumnCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Columns.Count;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                int num = value - this.Columns.Count;
                for (int i = 0; i < num; i++)
                {
                    TableColumn column = new TableColumn();
                    this.Columns.Add(column);
                }
                while (value < this.Columns.Count)
                {
                    this.Columns.RemoveAt(this.Columns.Count - 1);
                }
            }
        }

        [Category("Appearance")]
        public virtual int RowCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Rows.Count;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                int num = value - this.Rows.Count;
                for (int i = 0; i < num; i++)
                {
                    TableRow row = new TableRow();
                    this.Rows.Add(row);
                }
                while (value < this.Rows.Count)
                {
                    this.Rows.RemoveAt(this.Rows.Count - 1);
                }
            }
        }

        [Browsable(false)]
        public bool CanGrow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.CanGrow;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.CanGrow = value;
        }

        [Browsable(false)]
        public bool CanShrink
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.CanShrink;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.CanShrink = value;
        }

        [Browsable(false)]
        public FastReport.Hyperlink Hyperlink =>
            base.Hyperlink;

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

        internal XeK6YZWBrv1kQqOCg7R Clipboard =>
            this.LeE25nc73Xl;

        [Browsable(false)]
        public TableResult ResultTable =>
            this.An325M5DdZg;

        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (base.IsDesigning && !this.F7v25leQQR4)
                {
                    foreach (TableColumn column in this.Columns)
                    {
                        column.Width += (value - base.Width) / ((float) this.Columns.Count);
                    }
                }
                base.Width = value;
            }
        }

        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (base.IsDesigning && !this.F7v25leQQR4)
                {
                    foreach (TableRow row in this.Rows)
                    {
                        row.Height += (value - base.Height) / ((float) this.Rows.Count);
                    }
                }
                base.Height = value;
            }
        }

        public override bool IsSelected =>
            (base.Report != null) ? ((base.Report.Designer.SelectedObjects.IndexOf(this) != -1) || this.GkO28uiuSV7()) : false;

        private delegate void uNEw7B6AwV4R0oH3Tf9(FRPaintEventArgs e, TableCell cell);
    }
}

