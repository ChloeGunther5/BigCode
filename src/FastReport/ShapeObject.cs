namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using U2Us3faFSM1Q21s8Ouf;

    public class ShapeObject : ReportComponentBase, IHasEditor
    {
        private ShapeKind l0HItC6ilFk = ShapeKind.Rectangle;
        private float eWUItj8JF17;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapeObject()
        {
            base.FlagSimpleBorder = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ShapeObject obj2 = source as ShapeObject;
            this.Shape = obj2.Shape;
            this.Curve = obj2.Curve;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            if ((Math.Abs(this.Width) >= 1f) && (Math.Abs(this.Height) >= 1f))
            {
                Graphics graphics = e.Graphics;
                float x = (this.AbsLeft + (this.Border.Width / 2f)) * e.ScaleX;
                float y = (this.AbsTop + (this.Border.Width / 2f)) * e.ScaleY;
                float width = ((this.Width - this.Border.Width) * e.ScaleX) - 1f;
                float height = ((this.Height - this.Border.Width) * e.ScaleY) - 1f;
                float num5 = x + width;
                float num6 = y + height;
                DashStyle[] styleArray2 = new DashStyle[6];
                styleArray2[1] = DashStyle.Dash;
                styleArray2[2] = DashStyle.Dot;
                styleArray2[3] = DashStyle.DashDot;
                styleArray2[4] = DashStyle.DashDotDot;
                DashStyle[] styleArray = styleArray2;
                Pen pen = e.Cache.GetPen(this.Border.Color, this.Border.Width * e.ScaleX, styleArray[(int) this.Border.Style]);
                Brush brush = null;
                brush = !(this.Fill is SolidFill) ? this.Fill.CreateBrush(new RectangleF(x, y, width, height)) : e.Cache.GetBrush((this.Fill as SolidFill).Color);
                Report report = base.Report;
                if ((report != null) && (report.SmoothGraphics && (this.Shape != ShapeKind.Rectangle)))
                {
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                }
                switch (this.Shape)
                {
                    case ShapeKind.Rectangle:
                        graphics.FillRectangle(brush, x, y, width, height);
                        graphics.DrawRectangle(pen, x, y, width, height);
                        break;

                    case ShapeKind.RoundRectangle:
                    {
                        float num7 = Math.Min(width, height);
                        num7 = (this.eWUItj8JF17 != 0f) ? Math.Min(num7, (this.eWUItj8JF17 * e.ScaleX) * 10f) : (num7 / 4f);
                        GraphicsPath path = this.oWuItR1URVP(x, y, num5, num6, num7);
                        graphics.FillPath(brush, path);
                        graphics.DrawPath(pen, path);
                        path.Dispose();
                        break;
                    }
                    case ShapeKind.Ellipse:
                        graphics.FillEllipse(brush, x, y, width, height);
                        graphics.DrawEllipse(pen, x, y, width, height);
                        break;

                    case ShapeKind.Triangle:
                    {
                        PointF[] points = new PointF[] { new PointF(num5, num6), new PointF(x, num6), new PointF(x + (width / 2f), y), new PointF(num5, num6) };
                        graphics.FillPolygon(brush, points);
                        graphics.DrawPolygon(pen, points);
                        break;
                    }
                    case ShapeKind.Diamond:
                    {
                        PointF[] points = new PointF[] { new PointF(x + (width / 2f), y), new PointF(num5, y + (height / 2f)), new PointF(x + (width / 2f), num6), new PointF(x, y + (height / 2f)) };
                        graphics.FillPolygon(brush, points);
                        graphics.DrawPolygon(pen, points);
                        break;
                    }
                    default:
                        break;
                }
                if (!(this.Fill is SolidFill))
                {
                    brush.Dispose();
                }
                if ((report != null) && report.SmoothGraphics)
                {
                    graphics.InterpolationMode = InterpolationMode.Default;
                    graphics.SmoothingMode = SmoothingMode.Default;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            bool flag;
            using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
            {
                sv.Fill = this.Fill.Clone();
                if (sv.ShowDialog() != DialogResult.OK)
                {
                    flag = false;
                }
                else
                {
                    this.Fill = sv.Fill;
                    flag = true;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            this.l0HItC6ilFk = (ShapeKind) flags;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private GraphicsPath oWuItR1URVP(float  , float  , float  , float  , float  )
        {
            GraphicsPath path = new GraphicsPath();
            if (  < 1f)
            {
                  = 1f;
            }
            path.AddArc((  -  ) - 1f,  ,   + 1f,   + 1f, 270f, 90f);
            path.AddArc((float) ((  -  ) - 1f), (float) ((  -  ) - 1f), (float) (  + 1f), (float) (  + 1f), 0f, 90f);
            path.AddArc( , (  -  ) - 1f,   + 1f,   + 1f, 90f, 90f);
            path.AddArc( ,  ,  ,  , 180f, 90f);
            path.CloseFigure();
            return path;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            this.Border.SimpleBorder = true;
            base.Serialize(writer);
            ShapeObject diffObject = writer.DiffObject as ShapeObject;
            if (this.Shape != diffObject.Shape)
            {
                writer.WriteValue("Shape", this.Shape);
            }
            if (this.Curve != diffObject.Curve)
            {
                writer.WriteFloat("Curve", this.Curve);
            }
        }

        [Category("Appearance"), DefaultValue(0)]
        public ShapeKind Shape
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.l0HItC6ilFk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.l0HItC6ilFk = value;
        }

        [DefaultValue((float) 0f), Category("Appearance")]
        public float Curve
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eWUItj8JF17;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.eWUItj8JF17 = value;
        }
    }
}

