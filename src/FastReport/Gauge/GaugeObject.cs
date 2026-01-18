namespace FastReport.Gauge
{
    using FastReport;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    public class GaugeObject : ReportComponentBase
    {
        private double cmyIVrjiFJW;
        private double iqRIVcjiQ5s;
        private double W46IVJKJik6;
        private GaugeScale zpiIVz931nE;
        private GaugePointer xR0IoZRdQLU;
        private string CuIIo2tW4ko;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GaugeObject()
        {
            this.iqRIVcjiQ5s = 0.0;
            this.cmyIVrjiFJW = 100.0;
            this.W46IVJKJik6 = 10.0;
            this.zpiIVz931nE = new GaugeScale(this);
            this.xR0IoZRdQLU = new GaugePointer(this);
            this.CuIIo2tW4ko = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GaugeObject(double minimum, double maximum, double value)
        {
            this.iqRIVcjiQ5s = minimum;
            this.cmyIVrjiFJW = maximum;
            this.W46IVJKJik6 = value;
            this.zpiIVz931nE = new GaugeScale(this);
            this.xR0IoZRdQLU = new GaugePointer(this);
            this.CuIIo2tW4ko = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GaugeObject(double minimum, double maximum, double value, GaugeScale scale, GaugePointer pointer)
        {
            this.iqRIVcjiQ5s = minimum;
            this.cmyIVrjiFJW = maximum;
            this.W46IVJKJik6 = value;
            this.zpiIVz931nE = scale;
            this.xR0IoZRdQLU = pointer;
            this.CuIIo2tW4ko = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            GaugeObject obj2 = source as GaugeObject;
            this.Maximum = obj2.Maximum;
            this.Minimum = obj2.Minimum;
            this.Value = obj2.Value;
            this.Expression = obj2.Expression;
            this.Scale.Assign(obj2.Scale);
            this.Pointer.Assign(obj2.Pointer);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            this.zpiIVz931nE.Draw(e);
            this.xR0IoZRdQLU.Draw(e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!string.IsNullOrEmpty(this.Expression))
            {
                object obj2 = base.Report.Calc(this.Expression);
                if (obj2 != null)
                {
                    try
                    {
                        this.Value = Converter.StringToFloat(obj2.ToString());
                    }
                    catch
                    {
                        this.Value = 0.0;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (!string.IsNullOrEmpty(this.Expression))
            {
                list.Add(this.Expression);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            GaugeObject diffObject = writer.DiffObject as GaugeObject;
            base.Serialize(writer);
            if (this.Maximum != diffObject.Maximum)
            {
                writer.WriteDouble("Maximum", this.Maximum);
            }
            if (this.Minimum != diffObject.Minimum)
            {
                writer.WriteDouble("Minimum", this.Minimum);
            }
            if (this.Value != diffObject.Value)
            {
                writer.WriteDouble("Value", this.Value);
            }
            if (this.Expression != diffObject.Expression)
            {
                writer.WriteStr("Expression", this.Expression);
            }
            this.Scale.Serialize(writer, "Scale", diffObject.Scale);
            this.Pointer.Serialize(writer, "Pointer", diffObject.Pointer);
        }

        [Category("Layout")]
        public double Minimum
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iqRIVcjiQ5s;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value < this.cmyIVrjiFJW)
                {
                    this.iqRIVcjiQ5s = value;
                    if (this.W46IVJKJik6 < this.iqRIVcjiQ5s)
                    {
                        this.W46IVJKJik6 = this.iqRIVcjiQ5s;
                    }
                }
            }
        }

        [Category("Layout")]
        public double Maximum
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cmyIVrjiFJW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value > this.iqRIVcjiQ5s)
                {
                    this.cmyIVrjiFJW = value;
                    if (this.W46IVJKJik6 > this.cmyIVrjiFJW)
                    {
                        this.W46IVJKJik6 = this.cmyIVrjiFJW;
                    }
                }
            }
        }

        [Category("Layout")]
        public double Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.W46IVJKJik6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if ((value >= this.iqRIVcjiQ5s) && (value <= this.cmyIVrjiFJW))
                {
                    this.W46IVJKJik6 = value;
                }
            }
        }

        [Category("Appearance")]
        public GaugeScale Scale
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zpiIVz931nE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zpiIVz931nE = value;
        }

        [Category("Appearance")]
        public GaugePointer Pointer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xR0IoZRdQLU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xR0IoZRdQLU = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CuIIo2tW4ko;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CuIIo2tW4ko = value;
        }

        [Browsable(false)]
        public bool Vertical =>
            this.Width < this.Height;
    }
}

