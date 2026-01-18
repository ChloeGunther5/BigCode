namespace FastReport.Map
{
    using FastReport;
    using FastReport.Utils;
    using lThp04T078tWYKvSJrb;
    using OPY2nPJf5U9Ht5vxIXu;
    using rKqZtM04i1HOVsF8mZ2;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.IO;
    using System.Runtime.CompilerServices;

    public class ShapePolygon : ShapeBase
    {
        private BoundingBox JeMI03Yef4B = new BoundingBox();
        private List<PointD[]> EGEI0WttgMY = new List<PointD[]>();
        private int a9QI0e0Cv5X = -1;
        protected internal RectangleF largestBoundsRect;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapePolygon()
        {
            base.BaseName = "Polygon";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal double af7I0EhpgNm(PointD  , PointD  ) => 
            Math.Sqrt((( .X -  .X) * ( .X -  .X)) + (( .Y -  .Y) * ( .Y -  .Y)));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ShapePolygon polygon = source as ShapePolygon;
            this.Box.Assign(polygon.Box);
            this.ShapeData = polygon.ShapeData;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal GraphicsPath BoUI0UROgKY(FRPaintEventArgs  )
        {
            float num = (base.Map.AbsLeft + base.Map.Padding.Left) + base.Map.iwBI6zDOGhQ();
            float num2 = (base.Map.AbsTop + base.Map.Padding.Top) + base.Map.c7HIB2PIxKp();
            double minX = base.Layer.Box.MinX;
            double maxY = base.Layer.Box.MaxY;
            double num5 = this.Box.MinX + ((this.Box.MaxX - this.Box.MinX) / 2.0);
            double num6 = this.Box.MinY + ((this.Box.MaxY - this.Box.MinY) / 2.0);
            double num7 = ((-num5 * base.ShapeScale) + num5) + base.ShapeOffsetX;
            double num8 = ((-num6 * base.ShapeScale) + num6) + base.ShapeOffsetY;
            float num9 = base.Map.L8sI6cHXWHj();
            this.largestBoundsRect = new RectangleF();
            GraphicsPath path = new GraphicsPath();
            foreach (PointD[] tdArray in this.Parts)
            {
                float x = 1000000f;
                float y = 1000000f;
                float num12 = -1000000f;
                float num13 = -1000000f;
                List<PointF> list = new List<PointF>();
                PointD[] tdArray2 = tdArray;
                int index = 0;
                while (true)
                {
                    if (index >= tdArray2.Length)
                    {
                        if (list.Count > 2)
                        {
                            path.AddPolygon(list.ToArray());
                            if ((num12 - x) > this.largestBoundsRect.Width)
                            {
                                this.largestBoundsRect = new RectangleF(x, y, num12 - x, num13 - y);
                            }
                        }
                        break;
                    }
                    PointD td = tdArray2[index];
                    PointF tf = new PointF((num + XfakwaTqm70Ks1FO1Bg.npag4nLA6Nd((td.X * base.ShapeScale) + num7, minX, num9)) *  .ScaleX, (num2 + XfakwaTqm70Ks1FO1Bg.JpGg4XooDuG((td.Y * base.ShapeScale) + num8, maxY, num9, base.Map.MercatorProjection)) *  .ScaleY);
                    if ((list.Count <= 0) || (this.dJcI0jQAqY5(tf, list[list.Count - 1]) >= base.Layer.Accuracy))
                    {
                        list.Add(tf);
                        if (tf.X < x)
                        {
                            x = tf.X;
                        }
                        if (tf.X > num12)
                        {
                            num12 = tf.X;
                        }
                        if (tf.Y < y)
                        {
                            y = tf.Y;
                        }
                        if (tf.Y > num13)
                        {
                            num13 = tf.Y;
                        }
                    }
                    index++;
                }
            }
            return path;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader)
        {
            base.Deserialize(reader);
            if (reader.HasProperty("BlobIndex"))
            {
                this.a9QI0e0Cv5X = reader.ReadInt("BlobIndex");
                if ((reader.Ha1Sn4OdSq() != null) && (this.a9QI0e0Cv5X != -1))
                {
                    this.ShapeData = reader.Ha1Sn4OdSq().T5nI2IlocmL(this.a9QI0e0Cv5X);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal double dJcI0jQAqY5(PointF  , PointF  ) => 
            Math.Sqrt((double) ((( .X -  .X) * ( .X -  .X)) + (( .Y -  .Y) * ( .Y -  .Y))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            if (this.W4hI0COBf3Z())
            {
                ShapeStyle style = base.UseCustomStyle ? base.CustomStyle : base.Layer.DefaultShapeStyle;
                Pen pen = e.Cache.GetPen(style.BorderColor, style.BorderWidth * e.ScaleX, style.BorderStyle, LineJoin.Bevel);
                Color fillColor = style.FillColor;
                if ((base.Layer.Palette != MapPalette.None) && !base.UseCustomStyle)
                {
                    fillColor = u3LV9i08VdZ5pGtV7q3.XtX2uJwj8Ji(base.MM320JRfJL8(), base.Layer.Palette);
                }
                Brush brush = e.Cache.GetBrush(fillColor);
                bool flag = false;
                if (!base.C8X2P2Igcy0() && (base.Layer.ColorRanges.RangeCount > 0))
                {
                    brush = e.Cache.GetBrush(base.Layer.ColorRanges.GetColor(base.Value));
                }
                Report report = base.Map.Report;
                if ((report != null) && (report.IsDesigning && ((report.Designer != null) && ((report.Designer.SelectedObjects != null) && report.Designer.SelectedObjects.Contains(this)))))
                {
                    brush = e.Cache.GetBrush(Color.Orange);
                }
                if (ReferenceEquals(base.Map.dZPIBgBpJr6(), this))
                {
                    brush = new HatchBrush(HatchStyle.BackwardDiagonal, Color.White, (brush as SolidBrush).Color);
                    flag = true;
                }
                using (GraphicsPath path = this.BoUI0UROgKY(e))
                {
                    if (path.PointCount > 0)
                    {
                        e.Graphics.FillPath(brush, path);
                        e.Graphics.DrawPath(pen, path);
                    }
                }
                if (flag)
                {
                    brush.Dispose();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawLabel(FRPaintEventArgs e)
        {
            if (this.W4hI0COBf3Z())
            {
                ShapeStyle style = base.UseCustomStyle ? base.CustomStyle : base.Layer.DefaultShapeStyle;
                string text = "";
                if (base.Layer.LabelKind != MapLabelKind.Value)
                {
                    text = base.SpatialData.GetValue(base.Layer.LabelColumn);
                }
                if (!base.C8X2P2Igcy0() && ((base.Layer.LabelKind == MapLabelKind.NameAndValue) || (base.Layer.LabelKind == MapLabelKind.Value)))
                {
                    text = text + "\r\n" + base.Value.ToString(base.Layer.LabelFormat);
                }
                Font font = e.Cache.GetFont(style.Font.Name, base.IsPrinting ? style.Font.Size : (((style.Font.Size * e.ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), style.Font.Style);
                if (e.Graphics.MeasureString(text, font).Width < this.largestBoundsRect.Width)
                {
                    RectangleF largestBoundsRect = this.largestBoundsRect;
                    largestBoundsRect.Offset(base.CenterOffsetX * e.ScaleX, base.CenterOffsetY * e.ScaleY);
                    e.Graphics.DrawString(text, font, e.Cache.GetBrush(style.TextColor), largestBoundsRect, e.Cache.GetStringFormat(StringAlignment.Center, StringAlignment.Center, StringTrimming.None, StringFormatFlags.NoClip, 0f, 0f));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FinalizeComponent()
        {
            this.g2GI0tstKme();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void g2GI0tstKme()
        {
            this.a9QI0e0Cv5X = -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RectangleF ghcI0RRiusP()
        {
            double minX = base.Layer.Box.MinX;
            double maxY = base.Layer.Box.MaxY;
            float num3 = base.Map.L8sI6cHXWHj();
            double num4 = this.Box.MinX + ((this.Box.MaxX - this.Box.MinX) / 2.0);
            double num5 = this.Box.MinY + ((this.Box.MaxY - this.Box.MinY) / 2.0);
            double num6 = ((-num4 * base.ShapeScale) + num4) + base.ShapeOffsetX;
            double num7 = ((-num5 * base.ShapeScale) + num5) + base.ShapeOffsetY;
            float num8 = XfakwaTqm70Ks1FO1Bg.npag4nLA6Nd((this.Box.MinX * base.ShapeScale) + num6, minX, num3);
            float num9 = XfakwaTqm70Ks1FO1Bg.JpGg4XooDuG((this.Box.MaxY * base.ShapeScale) + num7, maxY, num3, base.Map.MercatorProjection);
            float num10 = XfakwaTqm70Ks1FO1Bg.npag4nLA6Nd((this.Box.MaxX * base.ShapeScale) + num6, minX, num3);
            float num11 = XfakwaTqm70Ks1FO1Bg.JpGg4XooDuG((this.Box.MinY * base.ShapeScale) + num7, maxY, num3, base.Map.MercatorProjection);
            return new RectangleF(((base.Map.AbsLeft + base.Map.Padding.Left) + base.Map.iwBI6zDOGhQ()) + num8, ((base.Map.AbsTop + base.Map.Padding.Top) + base.Map.c7HIB2PIxKp()) + num9, num10 - num8, num11 - num9);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool HitTest(PointF point)
        {
            if (this.ghcI0RRiusP().Contains(point))
            {
                GraphicsPath path = this.BoUI0UROgKY(new FRPaintEventArgs(null, 1f, 1f, null));
                if (path != null)
                {
                    bool flag = path.IsVisible(point);
                    path.Dispose();
                    return flag;
                }
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            this.g2GI0tstKme();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void mFZI0GructI(Stream  )
        {
            this.Box.UnBg2syvHDY( );
            byte[] bytes = BitConverter.GetBytes(this.Parts.Count);
             .Write(bytes, 0, bytes.Length);
            int num2 = 0;
            foreach (PointD[] tdArray in this.Parts)
            {
                num2 += tdArray.Length;
            }
            bytes = BitConverter.GetBytes(num2);
             .Write(bytes, 0, bytes.Length);
            num2 = 0;
            foreach (PointD[] tdArray2 in this.Parts)
            {
                bytes = BitConverter.GetBytes(num2);
                 .Write(bytes, 0, bytes.Length);
                num2 += tdArray2.Length;
            }
            foreach (PointD[] tdArray3 in this.Parts)
            {
                foreach (PointD td in tdArray3)
                {
                    td.owQIBCRRwhc( );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            if (writer.SerializeTo != SerializeTo.SourcePages)
            {
                if (writer.e5JidhExBO() != null)
                {
                    if ((this.a9QI0e0Cv5X == -1) || (this.a9QI0e0Cv5X >= writer.e5JidhExBO().Count))
                    {
                        this.a9QI0e0Cv5X = writer.e5JidhExBO().JASI22y2UY4(this.ShapeData);
                    }
                    writer.WriteInt("BlobIndex", this.a9QI0e0Cv5X);
                }
                else if (this.Parts.Count > 0)
                {
                    writer.WriteValue("ShapeData", this.ShapeData);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Simplify(double accuracy)
        {
            int num = 0;
            while (num < this.Parts.Count)
            {
                PointD[] item = this.Parts[num];
                List<PointD> list = new List<PointD>();
                PointD[] tdArray2 = item;
                int index = 0;
                while (true)
                {
                    if (index >= tdArray2.Length)
                    {
                        if (list.Count > 2)
                        {
                            this.Parts[num] = list.ToArray();
                        }
                        else
                        {
                            this.Parts.Remove(item);
                            num--;
                        }
                        num++;
                        break;
                    }
                    PointD td = tdArray2[index];
                    if ((list.Count <= 0) || (this.af7I0EhpgNm(td, list[list.Count - 1]) >= accuracy))
                    {
                        list.Add(td);
                    }
                    index++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool W4hI0COBf3Z()
        {
            RectangleF ef = this.ghcI0RRiusP();
            return ((ef.Right >= base.Map.AbsLeft) && ((ef.Bottom >= base.Map.AbsTop) && ((ef.Left <= base.Map.AbsRight) && (ef.Top <= base.Map.AbsBottom))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void XI0I091c808(Stream  )
        {
            this.Box.LgFg2Td5VJ7( );
            byte[] buffer = new byte[4];
             .Read(buffer, 0, buffer.Length);
            int index = BitConverter.ToInt32(buffer, 0);
             .Read(buffer, 0, buffer.Length);
            int num2 = BitConverter.ToInt32(buffer, 0);
            int[] numArray = new int[index + 1];
            for (int i = 0; i < index; i++)
            {
                 .Read(buffer, 0, buffer.Length);
                numArray[i] = BitConverter.ToInt32(buffer, 0);
            }
            numArray[index] = num2;
            this.Parts.Clear();
            int num4 = 0;
            while (num4 < index)
            {
                int num5 = numArray[num4 + 1] - numArray[num4];
                PointD[] item = new PointD[num5];
                this.Parts.Add(item);
                int num6 = 0;
                while (true)
                {
                    if (num6 >= num5)
                    {
                        num4++;
                        break;
                    }
                    PointD td = new PointD();
                    td.yNhIBRyKZ7E( );
                    item[num6] = td;
                    num6++;
                }
            }
        }

        [Browsable(false)]
        public BoundingBox Box
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JeMI03Yef4B;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JeMI03Yef4B = value;
        }

        [Browsable(false)]
        public List<PointD[]> Parts
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EGEI0WttgMY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EGEI0WttgMY = value;
        }

        [Browsable(false)]
        public byte[] ShapeData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    this.mFZI0GructI(stream);
                    return stream.ToArray();
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                using (MemoryStream stream = new MemoryStream(value))
                {
                    this.XI0I091c808(stream);
                }
            }
        }
    }
}

