namespace FastReport.Table
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using ul5TTqZ9PWE6kZvCVt;

    public class TableCell : TextObject, IParent
    {
        private int JvX2oHAOKwg = 1;
        private int x0N2oxGFO4q = 1;
        private ReportComponentCollection kov2of6M7MQ;
        private bool YEk2oQfQEOr;
        private zihXHYNh8GpSASlViC OwF2odpu95S;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableCell()
        {
            base.Padding = new Padding(2, 1, 2, 1);
            base.SetFlags(Flags.CanWriteBounds | Flags.CanDraw | Flags.CanCopy | Flags.CanChangeParent | Flags.CanDelete | Flags.CanResize | Flags.CanMove, false);
            base.BaseName = "Cell";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            if (child is ReportComponentBase)
            {
                if (this.Objects == null)
                {
                    this.kov2of6M7MQ = new ReportComponentCollection(this);
                    if (this.UhW2ompPemy() != null)
                    {
                        this.UhW2ompPemy().a5aotrt94B(this.kov2of6M7MQ);
                    }
                }
                this.Objects.Add(child as ReportComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            TableCell cell = source as TableCell;
            this.ColSpan = cell.ColSpan;
            this.RowSpan = cell.RowSpan;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child)
        {
            bool flag = false;
            if (this.Table != null)
            {
                flag = this.Table.N9128DmGeAF(this);
            }
            return (!flag && ((child is ReportComponentBase) && (!(child is BandBase) && !(child is TableBase))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableCell Clone()
        {
            TableCell cell = new TableCell();
            cell.AssignAll(this);
            return cell;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Equals(TableCell cell) => 
            (cell != null) && (this.Fill.Equals(cell.Fill) && (base.TextFill.Equals(cell.TextFill) && ((base.HorzAlign == cell.HorzAlign) && ((base.VertAlign == cell.VertAlign) && (this.Border.Equals(cell.Border) && (base.Font.Equals(cell.Font) && (base.Formats.Equals(cell.Formats) && (base.Highlight.Equals(cell.Highlight) && ((base.Restrictions == cell.Restrictions) && ((base.Cursor == cell.Cursor) && (base.Hyperlink.Kmf2LHWPZmf(cell.Hyperlink) && ((base.Padding == cell.Padding) && ((base.AllowExpressions == cell.AllowExpressions) && ((base.Brackets == cell.Brackets) && ((base.HideZeros == cell.HideZeros) && ((base.HideValue == cell.HideValue) && ((base.Angle == cell.Angle) && ((base.RightToLeft == cell.RightToLeft) && ((base.WordWrap == cell.WordWrap) && ((base.Underlines == cell.Underlines) && ((base.Trimming == cell.Trimming) && ((base.FontWidthRatio == cell.FontWidthRatio) && ((base.FirstTabOffset == cell.FirstTabOffset) && ((base.ParagraphOffset == cell.ParagraphOffset) && ((base.TabWidth == cell.TabWidth) && ((base.Clip == cell.Clip) && ((base.Wysiwyg == cell.Wysiwyg) && ((base.LineHeight == cell.LineHeight) && ((base.Style == cell.Style) && ((base.EvenStyle == cell.EvenStyle) && ((base.HoverStyle == cell.HoverStyle) && ((base.HtmlTags == cell.HtmlTags) && ((base.NullValue == cell.NullValue) && ((base.ProcessAt == cell.ProcessAt) && ((base.Printable == cell.Printable) && ((base.Exportable == cell.Exportable) && ((base.BeforePrintEvent == cell.BeforePrintEvent) && ((base.AfterPrintEvent == cell.AfterPrintEvent) && ((base.AfterDataEvent == cell.AfterDataEvent) && ((base.ClickEvent == cell.ClickEvent) && ((base.MouseDownEvent == cell.MouseDownEvent) && ((base.MouseMoveEvent == cell.MouseMoveEvent) && ((base.MouseUpEvent == cell.MouseUpEvent) && ((base.MouseEnterEvent == cell.MouseEnterEvent) && (base.MouseLeaveEvent == cell.MouseLeaveEvent)))))))))))))))))))))))))))))))))))))))))))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            if (this.Objects != null)
            {
                foreach (ReportComponentBase base2 in this.Objects)
                {
                    list.Add(base2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            !(child is ReportComponentBase) ? 0 : this.Objects.IndexOf(child as ReportComponentBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            this.Table.GetCellContextMenu(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if ((this.Table != null) && this.Table.N9128DmGeAF(this))
            {
                this.Text = "";
            }
            if (this.Objects != null)
            {
                foreach (ReportComponentBase base2 in this.Objects)
                {
                    base2.GetData();
                    base2.Ln1Oq6MtXE();
                }
            }
            base.Ln1Oq6MtXE();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (this.Objects != null)
            {
                foreach (ReportComponentBase base2 in this.Objects)
                {
                    list.AddRange(base2.GetExpressions());
                }
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            this.Table.GetCellSmartTag(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDoubleClick()
        {
            this.Table.HandleCellDoubleClick(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragDrop(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragOver(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseHover(FRMouseEventArgs e)
        {
            if (this.PointInObject(new PointF(e.X, e.Y)) && !this.Table.N9128DmGeAF(this))
            {
                e.Handled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseMove(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            if (child is ReportComponentBase)
            {
                this.Objects.Remove(child as ReportComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            this.OnAfterPrint(EventArgs.Empty);
            base.RestoreState();
            if (this.Objects != null)
            {
                foreach (ReportComponentBase base2 in this.Objects)
                {
                    base2.OnAfterPrint(EventArgs.Empty);
                    base2.RestoreState();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            this.OnBeforePrint(EventArgs.Empty);
            if (this.Objects != null)
            {
                foreach (ReportComponentBase base2 in this.Objects)
                {
                    base2.SaveState();
                    base2.OnBeforePrint(EventArgs.Empty);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            base.SelectionChanged();
            if (base.Parent != null)
            {
                base.Parent.SelectionChanged();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            TableCell diffObject = writer.DiffObject as TableCell;
            base.Serialize(writer);
            if (this.ColSpan != diffObject.ColSpan)
            {
                writer.WriteInt("ColSpan", this.ColSpan);
            }
            if (this.RowSpan != diffObject.RowSpan)
            {
                writer.WriteInt("RowSpan", this.RowSpan);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
            if (child is ReportComponentBase)
            {
                int zOrder = child.ZOrder;
                if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
                {
                    if (order > this.Objects.Count)
                    {
                        order = this.Objects.Count;
                    }
                    if (zOrder <= order)
                    {
                        order--;
                    }
                    this.Objects.Remove(child as ReportComponentBase);
                    this.Objects.Insert(order, child as ReportComponentBase);
                    this.UpdateLayout(0f, 0f);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetStyle(TableCell style)
        {
            this.OwF2odpu95S.vZyo1rp9cU(style);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ub42o0efuos(zihXHYNh8GpSASlViC value)
        {
            this.OwF2odpu95S = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal zihXHYNh8GpSASlViC UhW2ompPemy() => 
            this.OwF2odpu95S;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void UpdateLayout(float dx, float dy)
        {
            if (!this.YEk2oQfQEOr && (this.Objects != null))
            {
                this.YEk2oQfQEOr = true;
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
                    this.YEk2oQfQEOr = false;
                }
            }
        }

        [Browsable(false)]
        public ReportComponentCollection Objects =>
            (this.UhW2ompPemy() == null) ? this.kov2of6M7MQ : this.UhW2ompPemy().crvosZN6wB();

        [Category("Appearance"), DefaultValue(1)]
        public int ColSpan
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.UhW2ompPemy() == null) ? this.JvX2oHAOKwg : this.UhW2ompPemy().ColSpan;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.UhW2ompPemy() != null)
                {
                    this.UhW2ompPemy().ColSpan = value;
                }
                this.JvX2oHAOKwg = value;
            }
        }

        [Category("Appearance"), DefaultValue(1)]
        public int RowSpan
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.UhW2ompPemy() == null) ? this.x0N2oxGFO4q : this.UhW2ompPemy().RowSpan;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.UhW2ompPemy() != null)
                {
                    this.UhW2ompPemy().RowSpan = value;
                }
                this.x0N2oxGFO4q = value;
            }
        }

        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.UhW2ompPemy() == null) ? base.Text : this.UhW2ompPemy().Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.UhW2ompPemy() != null)
                {
                    this.UhW2ompPemy().Text = value;
                }
                base.Text = value;
            }
        }

        [Browsable(false)]
        public Point Address
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.UhW2ompPemy() != null)
                {
                    return this.UhW2ompPemy().Address;
                }
                return new Point();
            }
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
        public bool AutoWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoWidth;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoWidth = value;
        }

        [Browsable(false)]
        public FastReport.Duplicates Duplicates
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Duplicates;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Duplicates = value;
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
                (this.UhW2ompPemy() == null) ? base.Width : this.UhW2ompPemy().Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.YEk2oQfQEOr = true;
                base.Width = value;
                this.YEk2oQfQEOr = false;
            }
        }

        [Browsable(false)]
        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (this.UhW2ompPemy() == null) ? base.Height : this.UhW2ompPemy().Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.YEk2oQfQEOr = true;
                base.Height = value;
                this.YEk2oQfQEOr = false;
            }
        }

        public override float AbsLeft =>
            (this.Table != null) ? (this.Table.AbsLeft + this.Left) : base.AbsLeft;

        public override float AbsTop =>
            (this.Table != null) ? (this.Table.AbsTop + this.Top) : base.AbsTop;

        [Browsable(false)]
        public TableBase Table =>
            (base.Parent == null) ? null : (base.Parent.Parent as TableBase);
    }
}

