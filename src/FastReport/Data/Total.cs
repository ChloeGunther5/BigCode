namespace FastReport.Data
{
    using ByduY3dgJQL0S3uLvH3;
    using FastReport;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class Total : Base, IHasEditor
    {
        private FastReport.Data.TotalType q46UKPSTm4;
        private string ApFUafTf8s = "";
        private DataBand JCiUmSX0eO;
        private BandBase NhfU06uwaS;
        private string S1lUPmudEh = "";
        private bool EHOUHjW1gm;
        private bool Eu1UxuuDpn = true;
        private bool yS7Ufny95b;
        private object Jr9UQ5y7L3;
        private int hLsUdSvae6;
        private bool oZqU6OhdyY;
        private Total RM5UBbrCbx;
        private TotalCollection sq1Uyayijp = new TotalCollection(null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Total()
        {
            base.SetFlags(Flags.CanCopy, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void A0gUetolGX()
        {
            if (this.qTnUDUy988())
            {
                this.eZ2UGVXdeM("_sub" + base.Report.Engine.HierarchyLevel.ToString()).A0gUetolGX();
            }
            else
            {
                this.Clear();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Clear()
        {
            this.Jr9UQ5y7L3 = null;
            this.hLsUdSvae6 = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Total eZ2UGVXdeM(string  )
        {
            Total total = this.sq1Uyayijp.FindByName( );
            if (total == null)
            {
                total = this.WJ2U3JlVU9();
                total.Name =  ;
                this.sq1Uyayijp.Add(total);
            }
            return total;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private object F4IUU3VL7I() => 
            !this.qTnUDUy988() ? ((this.TotalType != FastReport.Data.TotalType.Avg) ? ((this.TotalType != FastReport.Data.TotalType.Count) ? this.Jr9UQ5y7L3 : this.hLsUdSvae6) : (((this.Jr9UQ5y7L3 == null) || (this.hLsUdSvae6 == 0)) ? null : ((object) (new Variant(this.Jr9UQ5y7L3) / this.hLsUdSvae6)))) : this.eZ2UGVXdeM("_sub" + base.Report.Engine.HierarchyLevel.ToString()).Value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            if (!string.IsNullOrEmpty(this.Expression))
            {
                list.Add(this.Expression);
            }
            if (!string.IsNullOrEmpty(this.EvaluateCondition))
            {
                list.Add(this.EvaluateCondition);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (QPEdQ8d16jTeAEaTSFr fr = new QPEdQ8d16jTeAEaTSFr(base.Report.Designer))
            {
                fr.Total = this;
                return (fr.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool OjYUhqKyKK() => 
            (this.PrintOn is PageFooterBand) || ((this.PrintOn is ColumnFooterBand) || ((this.PrintOn is HeaderFooterBandBase) && (this.PrintOn as HeaderFooterBandBase).RepeatOnEveryPage));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q6QU9ckQM3(object  )
        {
            if ((  != null) && !(  is DBNull))
            {
                if (this.Jr9UQ5y7L3 == null)
                {
                    this.Jr9UQ5y7L3 =  ;
                }
                else
                {
                    IComparable comparable;
                    IComparable comparable2;
                    switch (this.TotalType)
                    {
                        case FastReport.Data.TotalType.Sum:
                        case FastReport.Data.TotalType.Avg:
                            this.Jr9UQ5y7L3 = (new Variant(this.Jr9UQ5y7L3) + new Variant( )).Value;
                            return;

                        case FastReport.Data.TotalType.Min:
                            comparable = this.Jr9UQ5y7L3 as IComparable;
                            comparable2 =   as IComparable;
                            if ((comparable == null) || ((comparable2 == null) || (comparable.CompareTo(comparable2) <= 0)))
                            {
                                break;
                            }
                            this.Jr9UQ5y7L3 =  ;
                            return;

                        case FastReport.Data.TotalType.Max:
                            comparable = this.Jr9UQ5y7L3 as IComparable;
                            comparable2 =   as IComparable;
                            if ((comparable != null) && ((comparable2 != null) && (comparable.CompareTo(comparable2) < 0)))
                            {
                                this.Jr9UQ5y7L3 =  ;
                            }
                            break;

                        default:
                            return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool qTnUDUy988() => 
            (base.Report.Engine.HierarchyLevel > 1) && (!this.Name.StartsWith("_sub") && ((this.PrintOn != null) && ((this.PrintOn.SWB2pIERhRK() != null) && this.PrintOn.SWB2pIERhRK().uor2aWBSaXa())));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void rS2UwfarKq()
        {
            if (this.OjYUhqKyKK() && this.oZqU6OhdyY)
            {
                this.oZqU6OhdyY = false;
                this.q6QU9ckQM3(this.RM5UBbrCbx.Jr9UQ5y7L3);
                this.hLsUdSvae6 += this.RM5UBbrCbx.hLsUdSvae6;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            Total diffObject = writer.DiffObject as Total;
            base.Serialize(writer);
            if (this.TotalType != diffObject.TotalType)
            {
                writer.WriteValue("TotalType", this.TotalType);
            }
            if (this.Expression != diffObject.Expression)
            {
                writer.WriteStr("Expression", this.Expression);
            }
            if (!ReferenceEquals(this.Evaluator, diffObject.Evaluator))
            {
                writer.WriteRef("Evaluator", this.Evaluator);
            }
            if (!ReferenceEquals(this.PrintOn, diffObject.PrintOn))
            {
                writer.WriteRef("PrintOn", this.PrintOn);
            }
            if (this.ResetAfterPrint != diffObject.ResetAfterPrint)
            {
                writer.WriteBool("ResetAfterPrint", this.ResetAfterPrint);
            }
            if (this.ResetOnReprint != diffObject.ResetOnReprint)
            {
                writer.WriteBool("ResetOnReprint", this.ResetOnReprint);
            }
            if (this.EvaluateCondition != diffObject.EvaluateCondition)
            {
                writer.WriteStr("EvaluateCondition", this.EvaluateCondition);
            }
            if (this.IncludeInvisibleRows != diffObject.IncludeInvisibleRows)
            {
                writer.WriteBool("IncludeInvisibleRows", this.IncludeInvisibleRows);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vgrUW2GaHU()
        {
            if (this.qTnUDUy988())
            {
                this.eZ2UGVXdeM("_sub" + base.Report.Engine.HierarchyLevel.ToString()).vgrUW2GaHU();
            }
            else if (((this.Evaluator.Visible || this.IncludeInvisibleRows) && (string.IsNullOrEmpty(this.EvaluateCondition) || ((bool) base.Report.Calc(this.EvaluateCondition)))) && ((this.TotalType == FastReport.Data.TotalType.Count) || !string.IsNullOrEmpty(this.Expression)))
            {
                if (this.oZqU6OhdyY)
                {
                    this.RM5UBbrCbx.vgrUW2GaHU();
                }
                else
                {
                    object obj2 = (this.TotalType == FastReport.Data.TotalType.Count) ? null : base.Report.Calc(this.Expression);
                    this.q6QU9ckQM3(obj2);
                    if ((this.TotalType != FastReport.Data.TotalType.Avg) || ((obj2 != null) && !(obj2 is DBNull)))
                    {
                        this.hLsUdSvae6++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Total WJ2U3JlVU9()
        {
            Total total = new Total();
            total.SetReport(base.Report);
            total.TotalType = this.TotalType;
            total.Expression = this.Expression;
            total.Evaluator = this.Evaluator;
            total.PrintOn = this.PrintOn;
            total.ResetAfterPrint = this.ResetAfterPrint;
            total.ResetOnReprint = this.ResetOnReprint;
            total.EvaluateCondition = this.EvaluateCondition;
            total.IncludeInvisibleRows = this.IncludeInvisibleRows;
            return total;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xvFUbwAmee()
        {
            if (this.OjYUhqKyKK() && !this.oZqU6OhdyY)
            {
                this.oZqU6OhdyY = true;
                this.RM5UBbrCbx = this.WJ2U3JlVU9();
            }
        }

        [DefaultValue(0), Category("Data")]
        public FastReport.Data.TotalType TotalType
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q46UKPSTm4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q46UKPSTm4 = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ApFUafTf8s;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ApFUafTf8s = value;
        }

        [Category("Data")]
        public DataBand Evaluator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JCiUmSX0eO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JCiUmSX0eO = value;
        }

        [Browsable(false), Category("Data")]
        public BandBase Resetter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NhfU06uwaS;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NhfU06uwaS = value;
        }

        [Category("Data")]
        public BandBase PrintOn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NhfU06uwaS;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NhfU06uwaS = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool ResetAfterPrint
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Eu1UxuuDpn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Eu1UxuuDpn = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool ResetOnReprint
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yS7Ufny95b;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yS7Ufny95b = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string EvaluateCondition
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.S1lUPmudEh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.S1lUPmudEh = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool IncludeInvisibleRows
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EHOUHjW1gm;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EHOUHjW1gm = value;
        }

        [Browsable(false)]
        public FastReport.Restrictions Restrictions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Restrictions;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Restrictions = value;
        }

        [Browsable(false)]
        public object Value =>
            this.F4IUU3VL7I();
    }
}

