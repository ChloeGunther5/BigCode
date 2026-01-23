namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.AdvTree.Interop;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Windows.Forms;

    internal class ColumnHeaderControl : Control
    {
        private int _ColumnMoveMarkerIndex = -1;
        private FastReport.DevComponents.AdvTree.ColumnHeaderCollection _Columns;
        private Cursor _OldCursor;
        private FastReport.DevComponents.AdvTree.ColumnHeader _MouseOverColumnHeader;
        private FastReport.DevComponents.AdvTree.ColumnHeader _MouseDownHeader;
        private Point _MouseDownPoint = Point.Empty;
        internal DateTime IgnoreDoubleClickTime = DateTime.MinValue;

        public ColumnHeaderControl()
        {
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(ControlStyles.DoubleBuffer, true);
            base.SetStyle(ControlStyles.Selectable, false);
            base.SetStyle(ControlStyles.StandardDoubleClick | ControlStyles.StandardClick, true);
        }

        private Point GetLayoutPosition(float zoom, int x, int y)
        {
            if (zoom == 1f)
            {
                return new Point(x, y);
            }
            Point[] pts = new Point[] { new Point(x, y) };
            using (Matrix matrix = this.GetTranslationMatrix(zoom))
            {
                matrix.Invert();
                matrix.TransformPoints(pts);
            }
            return pts[0];
        }

        private Matrix GetTranslationMatrix(float zoom) => 
            new Matrix(zoom, 0f, 0f, zoom, 0f, 0f);

        private FastReport.DevComponents.AdvTree.AdvTree GetTree() => 
            base.Parent as FastReport.DevComponents.AdvTree.AdvTree;

        protected override void OnClick(EventArgs e)
        {
            FastReport.DevComponents.AdvTree.AdvTree tree = this.GetTree();
            Point empty = Point.Empty;
            if (tree != null)
            {
                Point point2 = tree.PointToClient(Control.MousePosition);
                empty = this.GetLayoutPosition(tree.Zoom, point2.X, point2.Y);
                FastReport.DevComponents.AdvTree.ColumnHeader header = tree.GetColumnAt(empty.X, empty.Y, this._Columns);
                if (header != null)
                {
                    header.OnClick(e);
                }
            }
            base.Invalidate();
            base.OnClick(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            FastReport.DevComponents.AdvTree.AdvTree tree = this.GetTree();
            Point empty = Point.Empty;
            if (tree != null)
            {
                Point point2 = tree.PointToClient(Control.MousePosition);
                empty = this.GetLayoutPosition(tree.Zoom, point2.X, point2.Y);
                FastReport.DevComponents.AdvTree.ColumnHeader header = tree.GetColumnAt(empty.X, empty.Y, this._Columns);
                if (header != null)
                {
                    DateTime now = DateTime.Now;
                    if ((this.IgnoreDoubleClickTime != DateTime.MinValue) && (now.Subtract(this.IgnoreDoubleClickTime).TotalMilliseconds <= SystemInformation.DoubleClickTime))
                    {
                        this.IgnoreDoubleClickTime = DateTime.MinValue;
                        return;
                    }
                    this.IgnoreDoubleClickTime = DateTime.MinValue;
                    header.OnDoubleClick(e);
                }
            }
            base.Invalidate();
            base.OnDoubleClick(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            FastReport.DevComponents.AdvTree.AdvTree tree = this.GetTree();
            Point empty = Point.Empty;
            bool flag = false;
            this._MouseDownPoint = e.Location;
            if (tree != null)
            {
                empty = this.GetLayoutPosition(tree.Zoom, e.X, e.Y);
            }
            if ((tree != null) && (tree.AllowUserToResizeColumns && (e.Button == MouseButtons.Left)))
            {
                flag = tree.CanResizeColumnAt(empty.X, empty.Y);
            }
            if (tree != null)
            {
                empty = this.GetLayoutPosition(tree.Zoom, e.X, e.Y);
                FastReport.DevComponents.AdvTree.ColumnHeader header = tree.GetColumnAt(empty.X, empty.Y, this._Columns);
                if (header != null)
                {
                    this._MouseDownHeader = header;
                    if (!flag)
                    {
                        header.OnMouseDown(e);
                    }
                }
            }
            if ((tree != null) && ((e.Button == MouseButtons.Left) && tree.AllowUserToResizeColumns))
            {
                if (flag)
                {
                    tree.StartColumnResize(empty.X, empty.Y);
                }
                base.Invalidate();
                base.OnMouseDown(e);
            }
        }

        protected override void OnMouseHover(EventArgs e)
        {
            if (Control.MouseButtons == MouseButtons.None)
            {
                FastReport.DevComponents.AdvTree.AdvTree tree = this.GetTree();
                Point point = base.PointToClient(Control.MousePosition);
                point = this.GetLayoutPosition(tree.Zoom, point.X, point.Y);
                FastReport.DevComponents.AdvTree.ColumnHeader header = tree.GetColumnAt(point.X, point.Y, this._Columns);
                if (header != null)
                {
                    header.InternalMouseHover(e);
                }
            }
            base.OnMouseHover(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (this._MouseOverColumnHeader != null)
            {
                this._MouseOverColumnHeader.InternalMouseLeave(e);
                this._MouseOverColumnHeader = null;
            }
            if (Control.MouseButtons != MouseButtons.Left)
            {
                this.ReleaseCursor();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            FastReport.DevComponents.AdvTree.AdvTree tree = this.GetTree();
            Point point = this.GetLayoutPosition(tree.Zoom, e.X, e.Y);
            FastReport.DevComponents.AdvTree.ColumnHeader objB = tree.GetColumnAt(point.X, point.Y, this._Columns);
            if (!ReferenceEquals(this._MouseOverColumnHeader, objB))
            {
                if (this._MouseOverColumnHeader != null)
                {
                    this._MouseOverColumnHeader.InternalMouseLeave(e);
                }
                this._MouseOverColumnHeader = objB;
                if (this._MouseOverColumnHeader != null)
                {
                    this._MouseOverColumnHeader.InternalMouseEnter(e);
                    FastReport.DevComponents.AdvTree.Interop.WinApi.ResetHover(this);
                }
            }
            if (objB != null)
            {
                objB.InternalMouseMove(e);
            }
            if ((e.Button == MouseButtons.Left) && ((this._MouseDownHeader != null) && (tree.AllowUserToReorderColumns && (Math.Abs((int) (this._MouseDownPoint.X - e.X)) > 1))))
            {
                tree.StartColumnReorder(point.X, point.Y);
            }
            else if ((tree != null) && ((e.Button == MouseButtons.None) && tree.AllowUserToResizeColumns))
            {
                if (!tree.CanResizeColumnAt(point.X, point.Y))
                {
                    this.ReleaseCursor();
                }
                else if (this._OldCursor == null)
                {
                    this._OldCursor = this.Cursor;
                    this.Cursor = Cursors.VSplit;
                }
                base.OnMouseMove(e);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            this.ReleaseCursor();
            this._MouseDownPoint = Point.Empty;
            if (this._MouseDownHeader != null)
            {
                this._MouseDownHeader.OnMouseUp(e);
                this._MouseDownHeader = null;
            }
            base.Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            DisplayHelp.FillRectangle(g, base.ClientRectangle, this.BackColor);
            if (this._Columns != null)
            {
                FastReport.DevComponents.AdvTree.AdvTree tree = this.GetTree();
                if (tree != null)
                {
                    SmoothingMode smoothingMode = g.SmoothingMode;
                    TextRenderingHint textRenderingHint = g.TextRenderingHint;
                    if (tree.AntiAlias)
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                    }
                    if (tree.Zoom != 1f)
                    {
                        g.Transform = this.GetTranslationMatrix(tree.Zoom);
                    }
                    tree.NodeDisplay.PaintColumnHeaders(this._Columns, g, true);
                    int columnMoveMarkerIndex = this._ColumnMoveMarkerIndex;
                    if (columnMoveMarkerIndex >= 0)
                    {
                        ColumnHeaderDisplay.PaintColumnMoveMarker(g, tree, columnMoveMarkerIndex, this._Columns);
                    }
                    if (tree.AntiAlias)
                    {
                        g.SmoothingMode = smoothingMode;
                        g.TextRenderingHint = textRenderingHint;
                    }
                }
                base.OnPaint(e);
            }
        }

        private void ReleaseCursor()
        {
            if (this._OldCursor != null)
            {
                this.Cursor = this._OldCursor;
                this._OldCursor = null;
            }
        }

        internal int ColumnMoveMarkerIndex
        {
            get => 
                this._ColumnMoveMarkerIndex;
            set
            {
                this._ColumnMoveMarkerIndex = value;
                base.Invalidate();
            }
        }

        public FastReport.DevComponents.AdvTree.ColumnHeaderCollection Columns
        {
            get => 
                this._Columns;
            set => 
                this._Columns = value;
        }
    }
}

