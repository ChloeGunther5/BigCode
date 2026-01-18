namespace FastReport
{
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using qneR63FEgTkoiIZsLPi;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class CheckBoxObject : ReportComponentBase
    {
        private bool hVE2LAEdoSi = true;
        private FastReport.CheckedSymbol Wu72LleKaM3 = FastReport.CheckedSymbol.Check;
        private FastReport.UncheckedSymbol hNH2Lk3vR3C = FastReport.UncheckedSymbol.None;
        private Color yhT2L8lFKUc = Color.Black;
        private string u5Y2L5NuhY3 = "";
        private string co62LnfP85e = "";
        private float Hhq2LXGi96i = 1f;
        private bool nBf2LMTnOqh;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CheckBoxObject()
        {
            base.SetFlags(Flags.HasSmartTag, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            CheckBoxObject obj2 = source as CheckBoxObject;
            this.Checked = obj2.Checked;
            this.CheckedSymbol = obj2.CheckedSymbol;
            this.UncheckedSymbol = obj2.UncheckedSymbol;
            this.CheckColor = obj2.CheckColor;
            this.DataColumn = obj2.DataColumn;
            this.Expression = obj2.Expression;
            this.CheckWidthRatio = obj2.CheckWidthRatio;
            this.HideIfUnchecked = obj2.HideIfUnchecked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            this.uAo2LYxT9Yx(e);
            base.DrawMarkers(e);
            this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                object columnValue = base.Report.GetColumnValue(this.DataColumn);
                Variant variant = (columnValue == null) ? new Variant(0) : new Variant(columnValue);
                this.Checked = variant || (variant.IsNumeric && (variant != 0));
            }
            else if (!string.IsNullOrEmpty(this.Expression))
            {
                object obj3 = base.Report.Calc(this.Expression);
                this.Checked = (obj3 as bool) && ((bool) obj3);
            }
            if (!this.Checked && this.HideIfUnchecked)
            {
                this.Visible = false;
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
            !(base.Page as ReportPage).IsImperialUnitsUsed ? new SizeF(Units.Millimeters * 5f, Units.Millimeters * 5f) : new SizeF(Units.Inches * 0.2f, Units.Inches * 0.2f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            new WEMeIlFZE8Pc5veT5aj(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool q5a2Lp97Gnk() => 
            this.CheckColor != Color.Black;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            CheckBoxObject diffObject = writer.DiffObject as CheckBoxObject;
            base.Serialize(writer);
            if (this.Checked != diffObject.Checked)
            {
                writer.WriteBool("Checked", this.Checked);
            }
            if (this.CheckedSymbol != diffObject.CheckedSymbol)
            {
                writer.WriteValue("CheckedSymbol", this.CheckedSymbol);
            }
            if (this.UncheckedSymbol != diffObject.UncheckedSymbol)
            {
                writer.WriteValue("UncheckedSymbol", this.UncheckedSymbol);
            }
            if (this.CheckColor != diffObject.CheckColor)
            {
                writer.WriteValue("CheckColor", this.CheckColor);
            }
            if (this.DataColumn != diffObject.DataColumn)
            {
                writer.WriteStr("DataColumn", this.DataColumn);
            }
            if (this.Expression != diffObject.Expression)
            {
                writer.WriteStr("Expression", this.Expression);
            }
            if (this.CheckWidthRatio != diffObject.CheckWidthRatio)
            {
                writer.WriteFloat("CheckWidthRatio", this.CheckWidthRatio);
            }
            if (this.HideIfUnchecked != diffObject.HideIfUnchecked)
            {
                writer.WriteBool("HideIfUnchecked", this.HideIfUnchecked);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uAo2LYxT9Yx(FRPaintEventArgs  )
        {
            RectangleF rect = new RectangleF(this.AbsLeft *  .ScaleX, this.AbsTop *  .ScaleY, this.Width *  .ScaleX, this.Height *  .ScaleY);
            float num = this.Width / (Units.Millimeters * 5f);
            rect.Inflate((-4f * num) *  .ScaleX, (-4f * num) *  .ScaleY);
            Pen pen =  .Cache.GetPen(this.CheckColor, ((1.6f * num) * this.CheckWidthRatio) *  .ScaleX, DashStyle.Solid);
            Graphics graphics =  .Graphics;
            SmoothingMode smoothingMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (!this.Checked)
            {
                switch (this.UncheckedSymbol)
                {
                    case FastReport.UncheckedSymbol.Cross:
                        graphics.DrawLine(pen, rect.Left, rect.Top, rect.Right, rect.Bottom);
                        graphics.DrawLine(pen, rect.Left, rect.Bottom, rect.Right, rect.Top);
                        break;

                    case FastReport.UncheckedSymbol.Minus:
                        graphics.DrawLine(pen, rect.Left, rect.Top + (rect.Height / 2f), rect.Right, rect.Top + (rect.Height / 2f));
                        break;

                    default:
                        break;
                }
            }
            else
            {
                switch (this.CheckedSymbol)
                {
                    case FastReport.CheckedSymbol.Check:
                    {
                        PointF[] points = new PointF[] { new PointF(rect.Left, rect.Top + ((rect.Height / 10f) * 5f)), new PointF(rect.Left + ((rect.Width / 10f) * 4f), rect.Bottom - (rect.Height / 10f)), new PointF(rect.Right, rect.Top + (rect.Height / 10f)) };
                        graphics.DrawLines(pen, points);
                        break;
                    }
                    case FastReport.CheckedSymbol.Cross:
                        graphics.DrawLine(pen, rect.Left, rect.Top, rect.Right, rect.Bottom);
                        graphics.DrawLine(pen, rect.Left, rect.Bottom, rect.Right, rect.Top);
                        break;

                    case FastReport.CheckedSymbol.Plus:
                        graphics.DrawLine(pen, rect.Left, rect.Top + (rect.Height / 2f), rect.Right, rect.Top + (rect.Height / 2f));
                        graphics.DrawLine(pen, rect.Left + (rect.Width / 2f), rect.Top, rect.Left + (rect.Width / 2f), rect.Bottom);
                        break;

                    case FastReport.CheckedSymbol.Fill:
                        graphics.FillRectangle( .Cache.GetBrush(this.CheckColor), rect);
                        break;

                    default:
                        break;
                }
            }
            graphics.SmoothingMode = smoothingMode;
        }

        [DefaultValue(true), Category("Data")]
        public bool Checked
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hVE2LAEdoSi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hVE2LAEdoSi = value;
        }

        [Category("Appearance"), DefaultValue(0)]
        public FastReport.CheckedSymbol CheckedSymbol
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Wu72LleKaM3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Wu72LleKaM3 = value;
        }

        [DefaultValue(0), Category("Appearance")]
        public FastReport.UncheckedSymbol UncheckedSymbol
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hNH2Lk3vR3C;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hNH2Lk3vR3C = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor)), Category("Appearance")]
        public Color CheckColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yhT2L8lFKUc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yhT2L8lFKUc = value;
        }

        [Category("Data"), Editor(typeof(DataColumnEditor), typeof(UITypeEditor))]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.u5Y2L5NuhY3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.u5Y2L5NuhY3 = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.co62LnfP85e;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.co62LnfP85e = value;
        }

        [DefaultValue((float) 1f), Category("Appearance")]
        public float CheckWidthRatio
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Hhq2LXGi96i;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value <= 0.2f)
                {
                    value = 0.2f;
                }
                if (value > 2f)
                {
                    value = 2f;
                }
                this.Hhq2LXGi96i = value;
            }
        }

        [DefaultValue(false), Category("Behavior")]
        public bool HideIfUnchecked
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nBf2LMTnOqh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nBf2LMTnOqh = value;
        }
    }
}

