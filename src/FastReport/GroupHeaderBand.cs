namespace FastReport
{
    using FastReport.Data;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using m9xXa7P79g5nUncPwEZ;
    using PtafkCFrYjQq2AFhOhv;
    using Sta3xbAWpQLTIVfAGDl;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class GroupHeaderBand : HeaderFooterBandBase, IHasEditor
    {
        private GroupHeaderBand RPn2fE1dV7w;
        private DataBand Bwc2fUuEYxn;
        private GroupFooterBand a5c2f9AFCBK;
        private DataHeaderBand E5a2fGvY5iW;
        private DataFooterBand pyZ2f3UWyOC;
        private string a5Q2fWMMr7R = "";
        private FastReport.SortOrder CAh2ferZl2y = FastReport.SortOrder.Ascending;
        private bool VHP2fbSmoU4;
        private bool jyR2fwqPsRb;
        private object JV42fhWLiUx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void AddChild(Base child)
        {
            if (base.IsRunning)
            {
                base.AddChild(child);
            }
            else if (child is GroupHeaderBand)
            {
                this.NestedGroup = child as GroupHeaderBand;
            }
            else if (child is DataBand)
            {
                this.Data = child as DataBand;
            }
            else if (child is GroupFooterBand)
            {
                this.GroupFooter = child as GroupFooterBand;
            }
            else if (child is DataHeaderBand)
            {
                this.Header = child as DataHeaderBand;
            }
            else if (child is DataFooterBand)
            {
                this.Footer = child as DataFooterBand;
            }
            else
            {
                base.AddChild(child);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            GroupHeaderBand band = source as GroupHeaderBand;
            this.Condition = band.Condition;
            this.SortOrder = band.SortOrder;
            this.KeepTogether = band.KeepTogether;
            this.ResetPageNumber = band.ResetPageNumber;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DataBand Bgt2fCLGsVy()
        {
            for (GroupHeaderBand band = this; band != null; band = band.NestedGroup)
            {
                if (band.Data != null)
                {
                    return band.Data;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanContain(Base child) => 
            base.CanContain(child) || (((child is DataBand) && ((this.RPn2fE1dV7w == null) && (this.Bwc2fUuEYxn == null))) || (((child is GroupHeaderBand) && ((this.RPn2fE1dV7w == null) && (this.Bwc2fUuEYxn == null))) || ((child is GroupFooterBand) || ((child is DataHeaderBand) || (child is DataFooterBand)))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void D1p2fTf6tDH()
        {
            DataBand band = this.Bgt2fCLGsVy();
            for (GroupHeaderBand band2 = this; band2 != null; band2 = band2.NestedGroup)
            {
                if (band2.SortOrder != FastReport.SortOrder.None)
                {
                    band.Sort.RemoveAt(0);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            if (base.OH82pZS4yKk())
            {
                BandBase nestedGroup = null;
                if (this.NestedGroup != null)
                {
                    nestedGroup = this.NestedGroup;
                }
                else if (this.Data != null)
                {
                    nestedGroup = this.Data;
                }
                nestedGroup.Parent = null;
                base.Dispose();
                nestedGroup.Parent = base.Parent;
                nestedGroup.ZOrder = base.ZOrder;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool fG92ft6DXdf()
        {
            object obj2 = base.Report.Calc(this.Condition);
            return ((this.JV42fhWLiUx != null) ? !this.JV42fhWLiUx.Equals(obj2) : (obj2 != null));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetChildObjects(ObjectCollection list)
        {
            base.GetChildObjects(list);
            if (!base.IsRunning)
            {
                list.Add(this.E5a2fGvY5iW);
                list.Add(this.RPn2fE1dV7w);
                list.Add(this.Bwc2fUuEYxn);
                list.Add(this.a5c2f9AFCBK);
                list.Add(this.pyZ2f3UWyOC);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new HDE9kVARGQUdIhTZoF1(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions() => 
            new string[] { this.Condition };

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string GetInfoText()
        {
            string str = this.Condition.Replace("[", "").Replace("]", "");
            if (!waqwZJPTj7IgHv4T2gk.vVh2NBp4LMZ(base.Report.Dictionary, str))
            {
                return this.Condition;
            }
            string[] strArray = str.Split(new char[] { '.' });
            return strArray[strArray.Length - 1];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (N9pZxlFiIiy0DYOnWbj wbj = new N9pZxlFiIiy0DYOnWbj(this))
            {
                return (wbj.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override bool IsEmpty() => 
            (this.NestedGroup == null) ? ((this.Data == null) ? base.IsEmpty() : this.Data.IsEmpty()) : this.NestedGroup.IsEmpty();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RemoveChild(Base child)
        {
            base.RemoveChild(child);
            if (!base.IsRunning)
            {
                if ((child is GroupHeaderBand) && ReferenceEquals(this.RPn2fE1dV7w, child))
                {
                    this.NestedGroup = null;
                }
                if ((child is DataBand) && ReferenceEquals(this.Bwc2fUuEYxn, child as DataBand))
                {
                    this.Data = null;
                }
                if ((child is GroupFooterBand) && ReferenceEquals(this.a5c2f9AFCBK, child))
                {
                    this.GroupFooter = null;
                }
                if ((child is DataHeaderBand) && ReferenceEquals(this.E5a2fGvY5iW, child))
                {
                    this.Header = null;
                }
                if ((child is DataFooterBand) && ReferenceEquals(this.pyZ2f3UWyOC, child))
                {
                    this.Footer = null;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Sbj2fsJx1ry()
        {
            this.JV42fhWLiUx = base.Report.Calc(this.Condition);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            GroupHeaderBand diffObject = writer.DiffObject as GroupHeaderBand;
            base.Serialize(writer);
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                if (this.Condition != diffObject.Condition)
                {
                    writer.WriteStr("Condition", this.Condition);
                }
                if (this.SortOrder != diffObject.SortOrder)
                {
                    writer.WriteValue("SortOrder", this.SortOrder);
                }
                if (this.KeepTogether != diffObject.KeepTogether)
                {
                    writer.WriteBool("KeepTogether", this.KeepTogether);
                }
                if (this.ResetPageNumber != diffObject.ResetPageNumber)
                {
                    writer.WriteBool("ResetPageNumber", this.ResetPageNumber);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xMt2fLKqsq2()
        {
            DataBand band = this.Bgt2fCLGsVy();
            GroupHeaderBand nestedGroup = this;
            int index = 0;
            while (nestedGroup != null)
            {
                if (nestedGroup.SortOrder != FastReport.SortOrder.None)
                {
                    band.Sort.Insert(index, new Sort(nestedGroup.Condition, nestedGroup.SortOrder == FastReport.SortOrder.Descending));
                    index++;
                }
                nestedGroup = nestedGroup.NestedGroup;
            }
            band.InitDataSource();
        }

        [Browsable(false)]
        public GroupHeaderBand NestedGroup
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RPn2fE1dV7w;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.RPn2fE1dV7w, value);
                this.RPn2fE1dV7w = value;
            }
        }

        [Browsable(false)]
        public DataBand Data
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Bwc2fUuEYxn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.Bwc2fUuEYxn, value);
                this.Bwc2fUuEYxn = value;
            }
        }

        [Browsable(false)]
        public GroupFooterBand GroupFooter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a5c2f9AFCBK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.a5c2f9AFCBK, value);
                this.a5c2f9AFCBK = value;
            }
        }

        [Browsable(false)]
        public DataHeaderBand Header
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.E5a2fGvY5iW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.E5a2fGvY5iW, value);
                this.E5a2fGvY5iW = value;
            }
        }

        [Browsable(false)]
        public DataFooterBand Footer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pyZ2f3UWyOC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.pyZ2f3UWyOC, value);
                this.pyZ2f3UWyOC = value;
            }
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string Condition
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a5Q2fWMMr7R;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.a5Q2fWMMr7R = value;
        }

        [Category("Behavior"), DefaultValue(1)]
        public FastReport.SortOrder SortOrder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CAh2ferZl2y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CAh2ferZl2y = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool KeepTogether
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VHP2fbSmoU4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VHP2fbSmoU4 = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool ResetPageNumber
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jyR2fwqPsRb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jyR2fwqPsRb = value;
        }

        internal DataSourceBase DataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                DataBand band = this.Bgt2fCLGsVy();
                return band?.DataSource;
            }
        }
    }
}

