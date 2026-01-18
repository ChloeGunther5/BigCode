namespace FastReport.Table
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using ul5TTqZ9PWE6kZvCVt;

    public class TableRow : ComponentBase, IParent
    {
        private List<zihXHYNh8GpSASlViC> UiWItSVhSuh = new List<zihXHYNh8GpSASlViC>();
        private float zqGIt72dVsA;
        private float JsSIt4692Qk = 500f;
        private bool wIpIt1RUq85;
        private bool Or4ItOUs3ih;
        private int rmGItv231cx;
        private int wdKItNFxasL;
        private float NtVItLQ8wwr;
        private bool XVOItTg2arQ;
        private bool BXlItsjCjXh;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableRow()
        {
            this.Height = SMYItMT7Ahn();
            base.SetFlags(Flags.CanWriteBounds | Flags.CanCopy | Flags.CanDelete, false);
            base.BaseName = "Row";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            if (child is TableCell)
            {
                this[this.UiWItSVhSuh.Count] = child as TableCell;
                child.SetParent(this);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            TableRow row = source as TableRow;
            this.MinHeight = row.MinHeight;
            this.MaxHeight = row.MaxHeight;
            this.AutoSize = row.AutoSize;
            this.KeepRows = row.KeepRows;
            base.Assign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child) => 
            child is TableCell;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Clear()
        {
            base.Clear();
            foreach (zihXHYNh8GpSASlViC ic in this.UiWItSVhSuh)
            {
                ic.Dispose();
            }
            this.UiWItSVhSuh.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            TableBase parent = base.Parent as TableBase;
            if (parent != null)
            {
                for (int i = 0; i < parent.Columns.Count; i++)
                {
                    if (!this.BXlItsjCjXh || parent.Columns[i].Visible)
                    {
                        list.Add(this[i]);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child)
        {
            zihXHYNh8GpSASlViC item = this.jYPItlB1qS1(child as TableCell);
            return ((item == null) ? 0 : this.UiWItSVhSuh.IndexOf(item));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            (base.Parent as TableBase).GetRowContextMenu(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[0];

        [MethodImpl(MethodImplOptions.NoInlining)]
        private zihXHYNh8GpSASlViC jYPItlB1qS1(TableCell  )
        {
            zihXHYNh8GpSASlViC ic2;
            using (List<zihXHYNh8GpSASlViC>.Enumerator enumerator = this.UiWItSVhSuh.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        zihXHYNh8GpSASlViC current = enumerator.Current;
                        if (!ReferenceEquals(current.Cell,  ))
                        {
                            continue;
                        }
                        ic2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return ic2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void S9wIt5TS1XV(int  )
        {
            this.wdKItNFxasL =  ;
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
            TableRow diffObject = writer.DiffObject as TableRow;
            this.BXlItsjCjXh = writer.SerializeTo == SerializeTo.Preview;
            base.Serialize(writer);
            if (base.FloatDiff(this.MinHeight, diffObject.MinHeight))
            {
                writer.WriteFloat("MinHeight", this.MinHeight);
            }
            if (base.FloatDiff(this.MaxHeight, diffObject.MaxHeight))
            {
                writer.WriteFloat("MaxHeight", this.MaxHeight);
            }
            if (base.FloatDiff(this.Height, diffObject.Height))
            {
                writer.WriteFloat("Height", this.Height);
            }
            if (this.AutoSize != diffObject.AutoSize)
            {
                writer.WriteBool("AutoSize", this.AutoSize);
            }
            if (base.Parent is TableResult)
            {
                base.SetFlags(Flags.CanWriteChildren, true);
                writer.SaveChildren = true;
                foreach (TableColumn column in (base.Parent as TableResult).A4pgSdKrEis())
                {
                    TableCell cell = this[column.Index];
                    writer.Write(cell);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
            zihXHYNh8GpSASlViC item = this.jYPItlB1qS1(child as TableCell);
            if (item != null)
            {
                int zOrder = child.ZOrder;
                if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
                {
                    if (order > this.UiWItSVhSuh.Count)
                    {
                        order = this.UiWItSVhSuh.Count;
                    }
                    if (zOrder <= order)
                    {
                        order--;
                    }
                    this.UiWItSVhSuh.Remove(item);
                    this.UiWItSVhSuh.Insert(order, item);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static float SMYItMT7Ahn() => 
            ((int) Math.Round((double) (18f / (0.25f * Units.Centimeters)))) * (0.25f * Units.Centimeters);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal zihXHYNh8GpSASlViC TxaItkWQOZ7(int  )
        {
            while (  >= this.UiWItSVhSuh.Count)
            {
                this.UiWItSVhSuh.Add(new zihXHYNh8GpSASlViC());
            }
            zihXHYNh8GpSASlViC ic = this.UiWItSVhSuh[ ];
            ic.Table = base.Parent as TableBase;
            ic.Address = new Point( , this.Index);
            return ic;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
            TableBase parent = base.Parent as TableBase;
            if (parent != null)
            {
                for (int i = 0; i < parent.Columns.Count; i++)
                {
                    this.TxaItkWQOZ7(i).MjsoNZcdYS(parent.Columns[i].Width, this.Height, dx, dy);
                }
                foreach (Rectangle rectangle in parent.KfE28hrpn3c())
                {
                    if ((this.Index > rectangle.Top) && (this.Index < rectangle.Bottom))
                    {
                        TableRow row = parent.Rows[rectangle.Top];
                        row.TxaItkWQOZ7(rectangle.Left).MjsoNZcdYS(parent.Columns[rectangle.Left].Width, row.Height, dx, dy);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void VHVIt8HsgNJ(int  , int  )
        {
            if (  == 1)
            {
                this.UiWItSVhSuh.Insert( , new zihXHYNh8GpSASlViC());
            }
            else if (  < this.UiWItSVhSuh.Count)
            {
                this.UiWItSVhSuh.RemoveAt( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void w2eItnfCUjt()
        {
            this.NtVItLQ8wwr = this.Height;
            this.XVOItTg2arQ = this.Visible;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void w51ItXX6lHR()
        {
            this.Height = this.NtVItLQ8wwr;
            this.Visible = this.XVOItTg2arQ;
        }

        [TypeConverter(typeof(UnitsConverter))]
        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value = Converter.DecreasePrecision(value, 2);
                if (value > this.MaxHeight)
                {
                    value = this.MaxHeight;
                }
                if (value < this.MinHeight)
                {
                    value = this.MinHeight;
                }
                if (base.FloatDiff(base.Height, value))
                {
                    this.UpdateLayout(0f, value - base.Height);
                    base.Height = value;
                }
            }
        }

        [DefaultValue((float) 0f), TypeConverter(typeof(UnitsConverter)), Category("Layout")]
        public float MinHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zqGIt72dVsA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zqGIt72dVsA = value;
        }

        [TypeConverter(typeof(UnitsConverter)), Category("Layout"), DefaultValue((float) 500f)]
        public float MaxHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JsSIt4692Qk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JsSIt4692Qk = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wIpIt1RUq85;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wIpIt1RUq85 = value;
        }

        [Browsable(false)]
        public int Index =>
            this.wdKItNFxasL;

        [Browsable(false)]
        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                TableBase parent = base.Parent as TableBase;
                if (parent == null)
                {
                    return 0f;
                }
                float num = 0f;
                for (int i = 0; i < this.Index; i++)
                {
                    num += parent.Rows[i].Height;
                }
                return num;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Top = value;
        }

        [Browsable(false)]
        public TableCell this[int col]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                zihXHYNh8GpSASlViC ic = this.TxaItkWQOZ7(col);
                TableCell cell = ic.Cell;
                cell.SetParent(this);
                cell.uAfRnyFrXo(ic.Value);
                return cell;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TxaItkWQOZ7(col).xAToSbDgOL(value);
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
        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Width = value;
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
        public bool PageBreak
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Or4ItOUs3ih;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Or4ItOUs3ih = value;
        }

        [Browsable(false)]
        public int KeepRows
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rmGItv231cx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rmGItv231cx = value;
        }
    }
}

