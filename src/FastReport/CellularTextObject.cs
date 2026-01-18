namespace FastReport
{
    using FastReport.Table;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class CellularTextObject : TextObject
    {
        private float MID2293h2cK;
        private float IaQ22GvY3rO;
        private float RYe2235wW5Z;
        private float HCb22WQJLA5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CellularTextObject()
        {
            this.CanBreak = false;
            this.Border.Lines = BorderLines.All;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TableObject ALu22j8pLE9(bool  )
        {
            TableObject obj2 = new TableObject();
            obj2.Iv3XF2xKH(base.IsPrinting);
            obj2.SetReport(base.Report);
            float cellWidth = this.CellWidth;
            float cellHeight = this.CellHeight;
            if ((cellWidth == 0f) || (cellHeight == 0f))
            {
                cellWidth = ((int) Math.Round((double) ((((base.Font.GetHeight() * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())) + 10f) / base.Page.SnapSize.Width))) * base.Page.SnapSize.Width;
                cellHeight = cellWidth;
            }
            int num4 = (int) (((this.Width + this.HorzSpacing) + 1f) / (cellWidth + this.HorzSpacing));
            num4 ??= 1;
            int num5 = (int) (((this.Height + this.VertSpacing) + 1f) / (cellHeight + this.VertSpacing));
            if ((num5 == 0) ||  )
            {
                num5 = 1;
            }
            obj2.ColumnCount = num4;
            obj2.RowCount = num5;
            int num6 = 0;
            int startIndex = 0;
            int num8 = 0;
            string str = this.Text.Replace("\r\n", "\n");
            for (int i = 0; i < str.Length; i++)
            {
                bool flag = str[i] == '\n';
                if ((str[i] == ' ') || flag)
                {
                    num8 = i;
                }
                if ((((i - startIndex) + 1) > num4) || flag)
                {
                    if (base.WordWrap && (num8 > startIndex))
                    {
                        this.SYs22EADfxS(obj2, num6, str.Substring(startIndex, num8 - startIndex));
                        startIndex = num8 + 1;
                    }
                    else if ((i - startIndex) <= 0)
                    {
                        startIndex = i + 1;
                    }
                    else
                    {
                        this.SYs22EADfxS(obj2, num6, str.Substring(startIndex, i - startIndex));
                        startIndex = i;
                    }
                    num8 = startIndex;
                    num6++;
                    if (  && (num6 >= num5))
                    {
                        num5++;
                        obj2.RowCount++;
                    }
                }
            }
            if (startIndex < str.Length)
            {
                this.SYs22EADfxS(obj2, num6, str.Substring(startIndex, str.Length - startIndex));
            }
            int num10 = 0;
            while (num10 < num4)
            {
                int num11 = 0;
                while (true)
                {
                    if (num11 >= num5)
                    {
                        num10++;
                        break;
                    }
                    TableCell cell = obj2[num10, num11];
                    cell.Border = this.Border.Clone();
                    cell.Fill = this.Fill.Clone();
                    cell.Font = base.Font;
                    cell.TextFill = base.TextFill.Clone();
                    cell.HorzAlign = HorzAlign.Center;
                    cell.VertAlign = VertAlign.Center;
                    num11++;
                }
            }
            for (int j = 0; j < num4; j++)
            {
                obj2.Columns[j].Width = cellWidth;
            }
            for (int k = 0; k < num5; k++)
            {
                obj2.Rows[k].Height = cellHeight;
            }
            if (this.HorzSpacing > 0f)
            {
                for (int m = 0; m < (num4 - 1); m++)
                {
                    TableColumn column = new TableColumn {
                        Width = this.HorzSpacing
                    };
                    obj2.Columns.Insert((m * 2) + 1, column);
                }
            }
            if (this.VertSpacing > 0f)
            {
                for (int m = 0; m < (num5 - 1); m++)
                {
                    TableRow row = new TableRow {
                        Height = this.VertSpacing
                    };
                    obj2.Rows.Insert((m * 2) + 1, row);
                }
            }
            obj2.Left = this.AbsLeft;
            obj2.Top = this.AbsTop;
            obj2.Width = obj2.Columns[obj2.ColumnCount - 1].Right;
            obj2.Height = obj2.Rows[obj2.RowCount - 1].Bottom;
            return obj2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            CellularTextObject obj2 = source as CellularTextObject;
            this.CellWidth = obj2.CellWidth;
            this.CellHeight = obj2.CellHeight;
            this.HorzSpacing = obj2.HorzSpacing;
            this.VertSpacing = obj2.VertSpacing;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override float CalcHeight()
        {
            using (TableObject obj2 = this.ALu22j8pLE9(true))
            {
                return obj2.Height;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            using (TableObject obj2 = this.EXf22UbSxIM())
            {
                obj2.Draw(e);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal TableObject EXf22UbSxIM() => 
            this.ALu22j8pLE9(false);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            !(base.Page as ReportPage).IsImperialUnitsUsed ? new SizeF(Units.Centimeters * 6f, Units.Centimeters * 0.75f) : new SizeF(Units.Inches * 2.5f, Units.Inches * 0.3f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            base.OnBeforeInsert(flags);
            this.Border.Lines = BorderLines.All;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            CellularTextObject diffObject = writer.DiffObject as CellularTextObject;
            base.Serialize(writer);
            if (base.FloatDiff(this.CellWidth, diffObject.CellWidth))
            {
                writer.WriteFloat("CellWidth", this.CellWidth);
            }
            if (base.FloatDiff(this.CellHeight, diffObject.CellHeight))
            {
                writer.WriteFloat("CellHeight", this.CellHeight);
            }
            if (base.FloatDiff(this.HorzSpacing, diffObject.HorzSpacing))
            {
                writer.WriteFloat("HorzSpacing", this.HorzSpacing);
            }
            if (base.FloatDiff(this.VertSpacing, diffObject.VertSpacing))
            {
                writer.WriteFloat("VertSpacing", this.VertSpacing);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SYs22EADfxS(TableObject  , int  , string  )
        {
            if (  <  .RowCount)
            {
                  =  .TrimEnd(new char[] { ' ' });
                if ( .Length >  .ColumnCount)
                {
                      =  .Substring(0,  .ColumnCount);
                }
                int num = 0;
                if (base.HorzAlign == HorzAlign.Right)
                {
                    num =  .ColumnCount -  .Length;
                }
                else if (base.HorzAlign == HorzAlign.Center)
                {
                    num = ( .ColumnCount -  .Length) / 2;
                }
                for (int i = 0; i <  .Length; i++)
                {
                     [i + num,  ].Text =  [i].ToString();
                }
            }
        }

        [Category("Appearance"), TypeConverter(typeof(UnitsConverter))]
        public float CellWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MID2293h2cK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MID2293h2cK = value;
        }

        [Category("Appearance"), TypeConverter(typeof(UnitsConverter))]
        public float CellHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IaQ22GvY3rO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IaQ22GvY3rO = value;
        }

        [TypeConverter(typeof(UnitsConverter)), Category("Appearance")]
        public float HorzSpacing
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RYe2235wW5Z;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RYe2235wW5Z = value;
        }

        [TypeConverter(typeof(UnitsConverter)), Category("Appearance")]
        public float VertSpacing
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HCb22WQJLA5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HCb22WQJLA5 = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool AutoWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoWidth;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoWidth = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public AutoShrinkMode AutoShrink
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoShrink;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoShrink = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public float AutoShrinkMinSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoShrinkMinSize;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoShrinkMinSize = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public int Angle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Angle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Angle = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool Underlines
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Underlines;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Underlines = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool RightToLeft
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.RightToLeft;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.RightToLeft = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public StringTrimming Trimming
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Trimming;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Trimming = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public float FontWidthRatio
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.FontWidthRatio;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.FontWidthRatio = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public float LineHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.LineHeight;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.LineHeight = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public float FirstTabOffset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.FirstTabOffset;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.FirstTabOffset = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public float TabWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.TabWidth;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.TabWidth = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool Clip
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Clip;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Clip = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Wysiwyg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Wysiwyg = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ForceJustify
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.ForceJustify;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ForceJustify = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool HtmlTags
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.HtmlTags;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.HtmlTags = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.Padding Padding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Padding;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Padding = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool CanBreak
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.CanBreak;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.CanBreak = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public BreakableComponent BreakTo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.BreakTo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.BreakTo = value;
        }
    }
}

