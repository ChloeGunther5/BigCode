namespace FastReport.Map
{
    using FastReport;
    using FastReport.Utils;
    using lThp04T078tWYKvSJrb;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.IO;
    using System.Runtime.CompilerServices;

    public class ShapePoint : ShapeBase
    {
        private PointD STMIEzKf5rX = new PointD();
        private RectangleF GUUIUZj9qdN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapePoint()
        {
            base.BaseName = "Point";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ShapePoint point = source as ShapePoint;
            this.X = point.X;
            this.Y = point.Y;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override unsafe void Draw(FRPaintEventArgs e)
        {
            PointF tf = this.jbkIErpv2cL();
            PointF* tfPtr1 = &tf;
            tfPtr1.X *= e.ScaleX;
            PointF* tfPtr2 = &tf;
            tfPtr2.Y *= e.ScaleY;
            ShapeStyle style = base.UseCustomStyle ? base.CustomStyle : base.Layer.DefaultShapeStyle;
            float pointSize = style.PointSize;
            Pen pen = e.Cache.GetPen(style.BorderColor, 1f, DashStyle.Solid);
            Brush brush = e.Cache.GetBrush(style.FillColor);
            if (!base.C8X2P2Igcy0())
            {
                brush = e.Cache.GetBrush(base.Layer.ColorRanges.GetColor(base.Value));
                float size = base.Layer.SizeRanges.GetSize(base.Value);
                if (size != 0f)
                {
                    pointSize = size;
                }
            }
            Report report = base.Map.Report;
            if ((report != null) && (report.IsDesigning && ((report.Designer != null) && ((report.Designer.SelectedObjects != null) && report.Designer.SelectedObjects.Contains(this)))))
            {
                brush = e.Cache.GetBrush(Color.Orange);
            }
            if (ReferenceEquals(base.Map.dZPIBgBpJr6(), this))
            {
                pointSize *= 1.5f;
            }
            if (base.Map.Zoom >= base.Layer.LabelsVisibleAtZoom)
            {
                e.Graphics.FillEllipse(brush, tf.X - (pointSize / 2f), tf.Y - (pointSize / 2f), pointSize, pointSize);
                e.Graphics.DrawEllipse(pen, tf.X - (pointSize / 2f), tf.Y - (pointSize / 2f), pointSize, pointSize);
            }
            this.GUUIUZj9qdN = new RectangleF(tf.X - 100f, tf.Y - 20f, 200f, 20f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawLabel(FRPaintEventArgs e)
        {
            ShapeStyle style = base.UseCustomStyle ? base.CustomStyle : base.Layer.DefaultShapeStyle;
            string s = "";
            if (base.Layer.LabelKind != MapLabelKind.Value)
            {
                s = base.SpatialData.GetValue(base.Layer.LabelColumn);
            }
            if (!base.C8X2P2Igcy0() && ((base.Layer.LabelKind == MapLabelKind.NameAndValue) || (base.Layer.LabelKind == MapLabelKind.Value)))
            {
                s = s + "\r\n" + base.Value.ToString(base.Layer.LabelFormat);
            }
            RectangleF layoutRectangle = this.GUUIUZj9qdN;
            layoutRectangle.Offset(base.CenterOffsetX * e.ScaleX, base.CenterOffsetY * e.ScaleY);
            e.Graphics.DrawString(s, e.Cache.GetFont(style.Font.Name, base.IsPrinting ? style.Font.Size : (((style.Font.Size * e.ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), style.Font.Style), e.Cache.GetBrush(style.TextColor), layoutRectangle, e.Cache.GetStringFormat(StringAlignment.Center, StringAlignment.Center, StringTrimming.None, StringFormatFlags.NoClip, 0f, 0f));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool HitTest(PointF point)
        {
            PointF tf = this.jbkIErpv2cL();
            RectangleF ef = new RectangleF(tf.X - 16f, tf.Y - 16f, 16f, 16f);
            return ef.Contains(point);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private PointF jbkIErpv2cL()
        {
            float num2 = (base.Map.AbsTop + base.Map.Padding.Top) + base.Map.c7HIB2PIxKp();
            double minX = base.Layer.Box.MinX;
            double maxY = base.Layer.Box.MaxY;
            float num5 = base.Map.L8sI6cHXWHj();
            return new PointF(((base.Map.AbsLeft + base.Map.Padding.Left) + base.Map.iwBI6zDOGhQ()) + XfakwaTqm70Ks1FO1Bg.npag4nLA6Nd(this.STMIEzKf5rX.X + base.ShapeOffsetX, minX, num5), num2 + XfakwaTqm70Ks1FO1Bg.JpGg4XooDuG(this.STMIEzKf5rX.Y + base.ShapeOffsetY, maxY, num5, base.Map.MercatorProjection));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void L6oIEcEt0D1(Stream  )
        {
            this.STMIEzKf5rX.yNhIBRyKZ7E( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ShapePoint diffObject = writer.DiffObject as ShapePoint;
            base.Serialize(writer);
            if (this.X != diffObject.X)
            {
                writer.WriteDouble("X", this.X);
            }
            if (this.Y != diffObject.Y)
            {
                writer.WriteDouble("Y", this.Y);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void wyFIEJDOE8j(Stream  )
        {
            this.STMIEzKf5rX.owQIBCRRwhc( );
        }

        public double X
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.STMIEzKf5rX.X;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.STMIEzKf5rX.X = value;
        }

        public double Y
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.STMIEzKf5rX.Y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.STMIEzKf5rX.Y = value;
        }
    }
}

