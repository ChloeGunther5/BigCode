namespace FastReport.Table
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class TableColumn : ComponentBase
    {
        private float OTVIDv0PAhb;
        private float zV1IDNkRFVX = 500f;
        private bool P5rIDLF0UqL;
        private bool gyhIDTrj4wb;
        private int kc2IDsXUsUy;
        private int CTVIDtAAjU8;
        private float iCeIDRvvM8R;
        private bool EXlIDCUbp1J;
        private float Nv9IDjItHo7;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableColumn()
        {
            this.Width = LykID1b76IW();
            base.SetFlags(Flags.CanWriteBounds | Flags.CanCopy | Flags.CanDelete, false);
            base.BaseName = "Column";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            TableColumn column = source as TableColumn;
            this.MinWidth = column.MinWidth;
            this.MaxWidth = column.MaxWidth;
            this.AutoSize = column.AutoSize;
            this.KeepColumns = column.KeepColumns;
            base.Assign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void AyHIDiFrFBb()
        {
            this.Width = this.iCeIDRvvM8R;
            this.Visible = this.EXlIDCUbp1J;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BonIDn6FJgV(float  , float  )
        {
            TableBase parent = base.Parent as TableBase;
            if (parent != null)
            {
                foreach (TableRow row in parent.Rows)
                {
                    row.TxaItkWQOZ7(this.Index).MjsoNZcdYS(this.Width, row.Height,  ,  );
                }
                foreach (Rectangle rectangle in parent.KfE28hrpn3c())
                {
                    if ((this.Index > rectangle.Left) && (this.Index < rectangle.Right))
                    {
                        TableRow row2 = parent.Rows[rectangle.Top];
                        row2.TxaItkWQOZ7(rectangle.Left).MjsoNZcdYS(parent.Columns[rectangle.Left].Width, row2.Height,  ,  );
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Clear()
        {
            TableBase parent = base.Parent as TableBase;
            if (parent != null)
            {
                int index = parent.Columns.IndexOf(this);
                foreach (TableRow row in parent.Rows)
                {
                    row[index].Dispose();
                }
                base.Clear();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            (base.Parent as TableBase).GetColumnContextMenu(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[0];

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static float LykID1b76IW() => 
            ((int) Math.Round((double) (64f / (0.25f * Units.Centimeters)))) * (0.25f * Units.Centimeters);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void RdIIDXZg1LY(int  )
        {
            this.CTVIDtAAjU8 =  ;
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
            TableColumn diffObject = writer.DiffObject as TableColumn;
            base.Serialize(writer);
            if (base.FloatDiff(this.MinWidth, diffObject.MinWidth))
            {
                writer.WriteFloat("MinWidth", this.MinWidth);
            }
            if (base.FloatDiff(this.MaxWidth, diffObject.MaxWidth))
            {
                writer.WriteFloat("MaxWidth", this.MaxWidth);
            }
            if (base.FloatDiff(this.Width, diffObject.Width))
            {
                writer.WriteFloat("Width", this.Width);
            }
            if (this.AutoSize != diffObject.AutoSize)
            {
                writer.WriteBool("AutoSize", this.AutoSize);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vGHIDMa9Oqb()
        {
            this.iCeIDRvvM8R = this.Width;
            this.EXlIDCUbp1J = this.Visible;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float VncIDSxQCiR() => 
            this.Nv9IDjItHo7;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xgfID7hIZ6J(float value)
        {
            this.Nv9IDjItHo7 = value;
        }

        [TypeConverter(typeof(UnitsConverter))]
        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                value = Converter.DecreasePrecision(value, 2);
                if (value > this.MaxWidth)
                {
                    value = this.MaxWidth;
                }
                if (value < this.MinWidth)
                {
                    value = this.MinWidth;
                }
                if (base.FloatDiff(base.Width, value))
                {
                    this.BonIDn6FJgV(value - base.Width, 0f);
                    base.Width = value;
                }
            }
        }

        [DefaultValue((float) 0f), Category("Layout"), TypeConverter(typeof(UnitsConverter))]
        public float MinWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OTVIDv0PAhb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OTVIDv0PAhb = value;
        }

        [DefaultValue((float) 500f), TypeConverter(typeof(UnitsConverter)), Category("Layout")]
        public float MaxWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zV1IDNkRFVX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zV1IDNkRFVX = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool AutoSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.P5rIDLF0UqL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.P5rIDLF0UqL = value;
        }

        [Browsable(false)]
        public int Index =>
            this.CTVIDtAAjU8;

        [Browsable(false)]
        public override float Left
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
                    num += parent.Columns[i].Width;
                }
                return num;
            }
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
                this.gyhIDTrj4wb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gyhIDTrj4wb = value;
        }

        [Browsable(false)]
        public int KeepColumns
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kc2IDsXUsUy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kc2IDsXUsUy = value;
        }
    }
}

