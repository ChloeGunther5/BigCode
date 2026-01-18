namespace FastReport
{
    using dkAAmCHQ18nHVAf6hEo;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using S0lJRyxBUQN81udyZIB;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class ZipCodeObject : ReportComponentBase
    {
        private float aW92xm2sqTL = (Units.Centimeters * 0.5f);
        private float U1Y2x0U1ZbP = (Units.Centimeters * 1f);
        private float crp2xPAN7Ep = (Units.Centimeters * 0.9f);
        private int v4t2xHM1763 = 6;
        private bool rww2xxjna6b = true;
        private bool qbN2xfKp5mD = true;
        private string xwZ2xQQJ7de = "";
        private string Ebh2xdFCeme = "";
        private string yq12x6SN0uh = "123456";
        private static List<Point[]> Toj2xBMvMy4 = new List<Point[]>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        static ZipCodeObject()
        {
            Point[] item = new Point[] { new Point(0, 0), new Point(5, 0), new Point(5, 10), new Point(0, 10), new Point(0, 0) };
            Toj2xBMvMy4.Add(item);
            Point[] pointArray2 = new Point[] { new Point(0, 5), new Point(5, 0), new Point(5, 10) };
            Toj2xBMvMy4.Add(pointArray2);
            Point[] pointArray3 = new Point[] { new Point(0, 0), new Point(5, 0), new Point(5, 5), new Point(0, 10), new Point(5, 10) };
            Toj2xBMvMy4.Add(pointArray3);
            Point[] pointArray4 = new Point[] { new Point(0, 0), new Point(5, 0), new Point(0, 5), new Point(5, 5), new Point(0, 10) };
            Toj2xBMvMy4.Add(pointArray4);
            Point[] pointArray5 = new Point[] { new Point(0, 0), new Point(0, 5), new Point(5, 5), new Point(5, 0), new Point(5, 10) };
            Toj2xBMvMy4.Add(pointArray5);
            Point[] pointArray6 = new Point[] { new Point(5, 0), new Point(0, 0), new Point(0, 5), new Point(5, 5), new Point(5, 10), new Point(0, 10) };
            Toj2xBMvMy4.Add(pointArray6);
            Point[] pointArray7 = new Point[] { new Point(5, 0), new Point(0, 5), new Point(0, 10), new Point(5, 10), new Point(5, 5), new Point(0, 5) };
            Toj2xBMvMy4.Add(pointArray7);
            Point[] pointArray8 = new Point[] { new Point(0, 0), new Point(5, 0), new Point(0, 5), new Point(0, 10) };
            Toj2xBMvMy4.Add(pointArray8);
            Point[] pointArray9 = new Point[] { new Point(0, 5), new Point(0, 0), new Point(5, 0), new Point(5, 10), new Point(0, 10), new Point(0, 5), new Point(5, 5) };
            Toj2xBMvMy4.Add(pointArray9);
            Point[] pointArray10 = new Point[] { new Point(5, 5), new Point(0, 5), new Point(0, 0), new Point(5, 0), new Point(5, 5), new Point(0, 10) };
            Toj2xBMvMy4.Add(pointArray10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ZipCodeObject()
        {
            base.FlagSimpleBorder = true;
            this.Border.Width = 3f;
            base.SetFlags(Flags.HasSmartTag, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ZipCodeObject obj2 = source as ZipCodeObject;
            this.SegmentWidth = obj2.SegmentWidth;
            this.SegmentHeight = obj2.SegmentHeight;
            this.Spacing = obj2.Spacing;
            this.SegmentCount = obj2.SegmentCount;
            this.ShowMarkers = obj2.ShowMarkers;
            this.ShowGrid = obj2.ShowGrid;
            this.DataColumn = obj2.DataColumn;
            this.Expression = obj2.Expression;
            this.Text = obj2.Text;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            this.Width = ((this.rww2xxjna6b ? 1 : 0) + this.v4t2xHM1763) * this.crp2xPAN7Ep;
            this.Height = (this.rww2xxjna6b ? (this.U1Y2x0U1ZbP + (Units.Millimeters * 4f)) : this.U1Y2x0U1ZbP) + this.Border.Width;
            base.Draw(e);
            float num = 0f;
            if (this.rww2xxjna6b)
            {
                this.vc62xaClh7q(e, -1, 0f);
                num += this.crp2xPAN7Ep;
            }
            foreach (char ch in this.Text.PadLeft(this.v4t2xHM1763, '0').Substring(0, this.v4t2xHM1763))
            {
                int num2 = -1;
                if ((ch >= '0') && (ch <= '9'))
                {
                    num2 = ch - '0';
                }
                this.vc62xaClh7q(e, num2, num);
                num += this.crp2xPAN7Ep;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eAP2xqS9uy6(FRPaintEventArgs  , float  , float  )
        {
            Graphics graphics =  .Graphics;
            SmoothingMode smoothingMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Brush brush =  .Cache.GetBrush(this.Border.Color);
            int[] numArray1 = new int[] { 0x1b207, 0x1adb1, 0x18a89, 0x18705, 0x186ab, 0x1b207, 0x1adb1, 0x18a89, 0x18705, 0x186ab, 0x1b207 };
            float num = this.aW92xm2sqTL / (Units.Centimeters * 0.5f);
            float num2 = this.U1Y2x0U1ZbP / (Units.Centimeters * 1f);
            float num3 = Units.Millimeters * 0.25f;
            float absTop = this.AbsTop;
            int[] numArray2 = numArray1;
            int index = 0;
            while (index < numArray2.Length)
            {
                int num6 = numArray2[index];
                float absLeft = this.AbsLeft;
                while (true)
                {
                    if (num6 <= 0)
                    {
                        absTop += (Units.Millimeters * 1f) * num2;
                        index++;
                        break;
                    }
                    if ((num6 % 10) == 1)
                    {
                        graphics.FillEllipse(brush, (float) (((absLeft +  ) - (num3 / 2f)) *  .ScaleX), (float) (((absTop +  ) - (num3 / 2f)) *  .ScaleY), (float) (num3 *  .ScaleX), (float) (num3 *  .ScaleY));
                    }
                    num6 /= 10;
                    absLeft += (Units.Millimeters * 1f) * num;
                }
            }
            graphics.SmoothingMode = smoothingMode;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new OcOmyFHBuvVZYwQYKp8(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                object columnValue = base.Report.GetColumnValue(this.DataColumn);
                this.Text = (columnValue == null) ? "" : columnValue.ToString();
            }
            else if (!string.IsNullOrEmpty(this.Expression))
            {
                object obj3 = base.Report.Calc(this.Expression);
                this.Text = (obj3 == null) ? "" : obj3.ToString();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                list.Add(this.DataColumn);
            }
            if (!string.IsNullOrEmpty(this.Expression))
            {
                list.Add(this.Expression);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            !(base.Page as ReportPage).IsImperialUnitsUsed ? new SizeF(Units.Centimeters * 5f, Units.Centimeters * 1f) : new SizeF(Units.Inches * 2f, Units.Inches * 0.5f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints() => 
            new SelectionPoint[] { new SelectionPoint(this.AbsLeft, this.AbsTop, SizingPoint.LeftTop) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            new O4Fl82xeBeCr05AGlnq(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnAfterInsert(InsertFrom source)
        {
            base.OnAfterInsert(source);
            if (source != InsertFrom.Clipboard)
            {
                this.Border.Width = 3f;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ZipCodeObject diffObject = writer.DiffObject as ZipCodeObject;
            this.Border.SimpleBorder = true;
            base.Serialize(writer);
            if (base.FloatDiff(this.SegmentWidth, diffObject.SegmentWidth))
            {
                writer.WriteFloat("SegmentWidth", this.SegmentWidth);
            }
            if (base.FloatDiff(this.SegmentHeight, diffObject.SegmentHeight))
            {
                writer.WriteFloat("SegmentHeight", this.SegmentHeight);
            }
            if (base.FloatDiff(this.Spacing, diffObject.Spacing))
            {
                writer.WriteFloat("Spacing", this.Spacing);
            }
            if (this.SegmentCount != diffObject.SegmentCount)
            {
                writer.WriteInt("SegmentCount", this.SegmentCount);
            }
            if (this.ShowMarkers != diffObject.ShowMarkers)
            {
                writer.WriteBool("ShowMarkers", this.ShowMarkers);
            }
            if (this.ShowGrid != diffObject.ShowGrid)
            {
                writer.WriteBool("ShowGrid", this.ShowGrid);
            }
            if (this.DataColumn != diffObject.DataColumn)
            {
                writer.WriteStr("DataColumn", this.DataColumn);
            }
            if (this.Expression != diffObject.Expression)
            {
                writer.WriteStr("Expression", this.Expression);
            }
            if (this.Text != diffObject.Text)
            {
                writer.WriteStr("Text", this.Text);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sOf2xKojYsy(FRPaintEventArgs  , float  )
        {
            Graphics graphics =  .Graphics;
            Brush brush =  .Cache.GetBrush(this.Border.Color);
            graphics.FillRectangle(brush, new RectangleF((this.AbsLeft +  ) *  .ScaleX, this.AbsTop *  .ScaleY, (Units.Millimeters * 7f) *  .ScaleX, (Units.Millimeters * 2f) *  .ScaleY));
            if (  == 0f)
            {
                graphics.FillRectangle(brush, new RectangleF((this.AbsLeft +  ) *  .ScaleX, (this.AbsTop + (Units.Millimeters * 3f)) *  .ScaleY, (Units.Millimeters * 7f) *  .ScaleX, (Units.Millimeters * 1f) *  .ScaleY));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vc62xaClh7q(FRPaintEventArgs  , int  , float  )
        {
            Graphics graphics =  .Graphics;
            float num = 0f;
            if (!this.rww2xxjna6b)
            {
                  += this.Border.Width / 2f;
                num += this.Border.Width / 2f;
            }
            else
            {
                this.sOf2xKojYsy( ,  );
                if (  == 0f)
                {
                    return;
                }
                  += Units.Millimeters * 1f;
                num = Units.Millimeters * 4f;
            }
            if (this.qbN2xfKp5mD)
            {
                this.eAP2xqS9uy6( ,  , num);
            }
            if (  != -1)
            {
                Point[] pointArray = Toj2xBMvMy4[ ];
                PointF[] points = new PointF[pointArray.Length];
                float num2 = this.aW92xm2sqTL / (Units.Centimeters * 0.5f);
                float num3 = this.U1Y2x0U1ZbP / (Units.Centimeters * 1f);
                int index = 0;
                while (true)
                {
                    if (index >= pointArray.Length)
                    {
                        using (Pen pen = new Pen(this.Border.Color, this.Border.Width *  .ScaleX))
                        {
                            pen.StartCap = LineCap.Round;
                            pen.EndCap = LineCap.Round;
                            pen.LineJoin = LineJoin.Round;
                            graphics.DrawLines(pen, points);
                        }
                        break;
                    }
                    points[index] = new PointF(((this.AbsLeft + ((pointArray[index].X * Units.Millimeters) * num2)) +  ) *  .ScaleX, ((this.AbsTop + ((pointArray[index].Y * Units.Millimeters) * num3)) + num) *  .ScaleY);
                    index++;
                }
            }
        }

        [Category("Layout"), TypeConverter(typeof(UnitsConverter))]
        public float SegmentWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aW92xm2sqTL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aW92xm2sqTL = value;
        }

        [Category("Layout"), TypeConverter(typeof(UnitsConverter))]
        public float SegmentHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U1Y2x0U1ZbP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U1Y2x0U1ZbP = value;
        }

        [TypeConverter(typeof(UnitsConverter)), Category("Layout")]
        public float Spacing
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.crp2xPAN7Ep;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.crp2xPAN7Ep = value;
        }

        [DefaultValue(6), Category("Layout")]
        public int SegmentCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.v4t2xHM1763;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.v4t2xHM1763 = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool ShowMarkers
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rww2xxjna6b;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rww2xxjna6b = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool ShowGrid
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qbN2xfKp5mD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qbN2xfKp5mD = value;
        }

        [Category("Data"), Editor(typeof(DataColumnEditor), typeof(UITypeEditor))]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xwZ2xQQJ7de;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xwZ2xQQJ7de = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ebh2xdFCeme;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Ebh2xdFCeme = value;
        }

        [Category("Data")]
        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yq12x6SN0uh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yq12x6SN0uh = value;
        }
    }
}

