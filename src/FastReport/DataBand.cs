namespace FastReport
{
    using aE5Kx5RUDHoPLlbrEGv;
    using FastReport.Data;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using irLVNM0bORGrCEbd5Gn;
    using MMllPR0U9j0eaOcvaNQ;
    using MVS7CG6x5JCSQGycXXH;
    using OKEomafR4e1ccF8ZFiE;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class DataBand : BandBase, IHasEditor
    {
        private DataHeaderBand LlR2ahsFsT5;
        private DataFooterBand Dkv2aF9frI7;
        private BandCollection flu2aDW7Oxw;
        private DataSourceBase gCY2aqAwtV5;
        private SortCollection w5j2aKoB1Je;
        private string OPn2aa68Vy3;
        private BandColumns UF32amYbyGi;
        private bool PJ02a0jkw7h;
        private bool aPw2aP6V4S7;
        private bool CVA2aHjIAHB;
        private bool NbH2axdyImJ;
        private string z5R2afrftxC;
        private string erT2aQ0If11;
        private float WvX2adjpt9F;
        private bool FN02a6PiqoC;
        private FastReport.Data.Relation q7G2aB8dITh;
        private bool ib32aydLJsR;
        private int FZR2au7RhOA;
        private int T262artLTIY;
        private bool GOL2acOBkum;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataBand()
        {
            this.flu2aDW7Oxw = new BandCollection(this);
            this.w5j2aKoB1Je = new SortCollection();
            this.OPn2aa68Vy3 = "";
            this.UF32amYbyGi = new BandColumns(this);
            this.z5R2afrftxC = "";
            this.erT2aQ0If11 = "";
            this.WvX2adjpt9F = 37.8f;
            this.FZR2au7RhOA = 1;
            base.SetFlags(Flags.HasSmartTag, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void AddChild(Base child)
        {
            if (base.IsRunning)
            {
                base.AddChild(child);
            }
            else if (child is DataHeaderBand)
            {
                this.Header = child as DataHeaderBand;
            }
            else if (child is DataFooterBand)
            {
                this.Footer = child as DataFooterBand;
            }
            else if (!(child is DataBand) && !(child is GroupHeaderBand))
            {
                base.AddChild(child);
            }
            else
            {
                this.flu2aDW7Oxw.Add(child as BandBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            DataBand band = source as DataBand;
            this.DataSource = band.DataSource;
            this.RowCount = band.RowCount;
            this.MaxRows = band.MaxRows;
            this.Relation = band.Relation;
            this.Sort.Assign(band.Sort);
            this.Filter = band.Filter;
            this.Columns.Assign(band.Columns);
            this.PrintIfDetailEmpty = band.PrintIfDetailEmpty;
            this.PrintIfDatasourceEmpty = band.PrintIfDatasourceEmpty;
            this.KeepTogether = band.KeepTogether;
            this.KeepDetail = band.KeepDetail;
            this.IdColumn = band.IdColumn;
            this.ParentIdColumn = band.ParentIdColumn;
            this.Indent = band.Indent;
            this.CollectChildRows = band.CollectChildRows;
            this.ResetPageNumber = band.ResetPageNumber;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanContain(Base child) => 
            base.CanContain(child) || ((child is DataHeaderBand) || ((child is DataFooterBand) || ((child is DataBand) || (child is GroupHeaderBand))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            if (base.OH82pZS4yKk() && ((base.Parent is ReportPage) || (base.Parent is DataBand)))
            {
                Base parent = base.Parent;
                int zOrder = base.ZOrder;
                base.Parent = null;
                while (true)
                {
                    if (this.Bands.Count <= 0)
                    {
                        base.Dispose();
                        break;
                    }
                    BandBase base3 = this.Bands[this.Bands.Count - 1];
                    base3.Parent = parent;
                    base3.ZOrder = zOrder;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DeserializeSubItems(FRReader reader)
        {
            if (string.Compare(reader.ItemName, "Sort", true) == 0)
            {
                reader.Read(this.Sort);
            }
            else
            {
                base.DeserializeSubItems(reader);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetChildObjects(ObjectCollection list)
        {
            base.GetChildObjects(list);
            if (!base.IsRunning)
            {
                list.Add(this.LlR2ahsFsT5);
                foreach (BandBase base2 in this.flu2aDW7Oxw)
                {
                    list.Add(base2);
                }
                list.Add(this.Dkv2aF9frI7);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetChildOrder(Base child) => 
            (!(child is BandBase) || base.IsRunning) ? base.GetChildOrder(child) : this.flu2aDW7Oxw.IndexOf(child as BandBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new njGfTHRMhU1FBtUMgFT(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            foreach (FastReport.Sort sort in this.Sort)
            {
                list.Add(sort.Expression);
            }
            list.Add(this.Filter);
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string GetInfoText() => 
            (this.DataSource == null) ? "" : this.DataSource.xtKhMU1j9b();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            new hHsftw0MV3JNZ6r1krV(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void InitDataSource()
        {
            if (this.DataSource == null)
            {
                this.DataSource = new af41ig0jFChRCYljnDn();
                this.DataSource.SetReport(base.Report);
            }
            if (this.DataSource is af41ig0jFChRCYljnDn)
            {
                (this.DataSource as af41ig0jFChRCYljnDn).wMU2yntOmwB(this.RowCount);
            }
            DataSourceBase dataSource = base.SWB2pIERhRK()?.DataSource;
            bool flag = (base.SWB2pIERhRK() != null) && base.SWB2pIERhRK().CollectChildRows;
            if (this.Relation != null)
            {
                this.DataSource.D5qhG2eBo4(this.Relation, this.Filter, this.Sort, flag);
            }
            else
            {
                this.DataSource.ONSh9IHlK3(dataSource, this.Filter, this.Sort, flag);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            base.InitializeComponent();
            this.sd82aGJKfNj(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (Oa4c1wf2ycXq9kIlMoa moa = new Oa4c1wf2ycXq9kIlMoa(this))
            {
                return (moa.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override bool IsEmpty()
        {
            this.InitDataSource();
            if (this.pUe2abxb4ZF())
            {
                return !this.PrintIfDatasourceEmpty;
            }
            this.DataSource.First();
            while (this.DataSource.HasMoreRows)
            {
                if (!this.m592ajWd5hs())
                {
                    return false;
                }
                this.DataSource.Next();
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool m592ajWd5hs()
        {
            bool flag;
            if (this.PrintIfDetailEmpty || (this.Bands.Count == 0))
            {
                return false;
            }
            using (IEnumerator enumerator = this.Bands.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BandBase current = (BandBase) enumerator.Current;
                        if (current.IsEmpty())
                        {
                            continue;
                        }
                        flag = false;
                    }
                    else
                    {
                        return true;
                    }
                    break;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool pUe2abxb4ZF() => 
            (this.DataSource == null) || (this.DataSource.RowCount == 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RemoveChild(Base child)
        {
            base.RemoveChild(child);
            if (!base.IsRunning)
            {
                if ((child is DataHeaderBand) && ReferenceEquals(this.LlR2ahsFsT5, child as DataHeaderBand))
                {
                    this.Header = null;
                }
                if ((child is DataFooterBand) && ReferenceEquals(this.Dkv2aF9frI7, child as DataFooterBand))
                {
                    this.Footer = null;
                }
                if ((child is DataBand) || (child is GroupHeaderBand))
                {
                    this.flu2aDW7Oxw.Remove(child as BandBase);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool rKQ2aRJEOhS() => 
            this.Columns.Count > 1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void sd82aGJKfNj(bool value)
        {
            this.FN02a6PiqoC = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            DataBand diffObject = writer.DiffObject as DataBand;
            base.Serialize(writer);
            if (writer.SerializeTo != SerializeTo.Preview)
            {
                if (!ReferenceEquals(this.DataSource, diffObject.DataSource))
                {
                    writer.WriteRef("DataSource", this.DataSource);
                }
                if (this.RowCount != diffObject.RowCount)
                {
                    writer.WriteInt("RowCount", this.RowCount);
                }
                if (this.MaxRows != diffObject.MaxRows)
                {
                    writer.WriteInt("MaxRows", this.MaxRows);
                }
                if (!ReferenceEquals(this.Relation, diffObject.Relation))
                {
                    writer.WriteRef("Relation", this.Relation);
                }
                if (this.Sort.Count > 0)
                {
                    writer.Write(this.Sort);
                }
                if (this.Filter != diffObject.Filter)
                {
                    writer.WriteStr("Filter", this.Filter);
                }
                this.Columns.YA8IQe6MDaf(writer, diffObject.Columns);
                if (this.PrintIfDetailEmpty != diffObject.PrintIfDetailEmpty)
                {
                    writer.WriteBool("PrintIfDetailEmpty", this.PrintIfDetailEmpty);
                }
                if (this.PrintIfDatasourceEmpty != diffObject.PrintIfDatasourceEmpty)
                {
                    writer.WriteBool("PrintIfDatasourceEmpty", this.PrintIfDatasourceEmpty);
                }
                if (this.KeepTogether != diffObject.KeepTogether)
                {
                    writer.WriteBool("KeepTogether", this.KeepTogether);
                }
                if (this.KeepDetail != diffObject.KeepDetail)
                {
                    writer.WriteBool("KeepDetail", this.KeepDetail);
                }
                if (this.IdColumn != diffObject.IdColumn)
                {
                    writer.WriteStr("IdColumn", this.IdColumn);
                }
                if (this.ParentIdColumn != diffObject.ParentIdColumn)
                {
                    writer.WriteStr("ParentIdColumn", this.ParentIdColumn);
                }
                if (base.FloatDiff(this.Indent, diffObject.Indent))
                {
                    writer.WriteFloat("Indent", this.Indent);
                }
                if (this.CollectChildRows != diffObject.CollectChildRows)
                {
                    writer.WriteBool("CollectChildRows", this.CollectChildRows);
                }
                if (this.ResetPageNumber != diffObject.ResetPageNumber)
                {
                    writer.WriteBool("ResetPageNumber", this.ResetPageNumber);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetChildOrder(Base child, int order)
        {
            if (!(child is BandBase) || base.IsRunning)
            {
                base.SetChildOrder(child, order);
            }
            else
            {
                if (order > this.flu2aDW7Oxw.Count)
                {
                    order = this.flu2aDW7Oxw.Count;
                }
                int zOrder = child.ZOrder;
                if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
                {
                    if (zOrder <= order)
                    {
                        order--;
                    }
                    this.flu2aDW7Oxw.Remove(child as BandBase);
                    this.flu2aDW7Oxw.Insert(order, child as BandBase);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ukq2aCp8YNe(object  , EventArgs  )
        {
            this.gCY2aqAwtV5 = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool uor2aWBSaXa() => 
            !string.IsNullOrEmpty(this.IdColumn) && !string.IsNullOrEmpty(this.ParentIdColumn);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void UpdateWidth()
        {
            if (this.Columns.Count > 1)
            {
                this.Width = this.Columns.JZQIQbwq1Nk();
            }
            else if (string.IsNullOrEmpty(this.IdColumn) || string.IsNullOrEmpty(this.ParentIdColumn))
            {
                base.UpdateWidth();
            }
            else if (base.PageWidth != 0f)
            {
                this.Width = base.PageWidth - this.Left;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool WD92a9dy4Bi() => 
            this.FN02a6PiqoC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool yYv2aE76Z8q() => 
            this.Bands.Count == 0;

        [Browsable(false)]
        public DataHeaderBand Header
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LlR2ahsFsT5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.LlR2ahsFsT5, value);
                this.LlR2ahsFsT5 = value;
            }
        }

        [Browsable(false)]
        public BandCollection Bands =>
            this.flu2aDW7Oxw;

        [Browsable(false)]
        public DataFooterBand Footer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Dkv2aF9frI7;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.SetProp(this.Dkv2aF9frI7, value);
                this.Dkv2aF9frI7 = value;
            }
        }

        [Category("Data")]
        public DataSourceBase DataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gCY2aqAwtV5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (!ReferenceEquals(this.gCY2aqAwtV5, value))
                {
                    if (this.gCY2aqAwtV5 != null)
                    {
                        this.gCY2aqAwtV5.Disposed -= new EventHandler(this.Ukq2aCp8YNe);
                    }
                    if (value != null)
                    {
                        value.Disposed += new EventHandler(this.Ukq2aCp8YNe);
                    }
                }
                this.gCY2aqAwtV5 = value;
            }
        }

        [DefaultValue(1), Category("Data")]
        public int RowCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FZR2au7RhOA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FZR2au7RhOA = value;
        }

        [DefaultValue(0), Category("Data")]
        public int MaxRows
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.T262artLTIY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.T262artLTIY = value;
        }

        [Editor(typeof(IhoFrW6soUkmVVRfoI8), typeof(UITypeEditor)), Category("Data")]
        public FastReport.Data.Relation Relation
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.q7G2aB8dITh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.q7G2aB8dITh = value;
        }

        [Browsable(false)]
        public SortCollection Sort =>
            this.w5j2aKoB1Je;

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OPn2aa68Vy3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OPn2aa68Vy3 = value;
        }

        [Category("Appearance")]
        public BandColumns Columns =>
            this.UF32amYbyGi;

        [DefaultValue(false), Category("Behavior")]
        public bool PrintIfDetailEmpty
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PJ02a0jkw7h;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PJ02a0jkw7h = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool PrintIfDatasourceEmpty
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aPw2aP6V4S7;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aPw2aP6V4S7 = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool KeepTogether
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CVA2aHjIAHB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CVA2aHjIAHB = value;
        }

        [DefaultValue(false), Category("Behavior")]
        public bool KeepDetail
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NbH2axdyImJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NbH2axdyImJ = value;
        }

        [Editor(typeof(DataColumnEditor), typeof(UITypeEditor)), Category("Hierarchy")]
        public string IdColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.z5R2afrftxC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.z5R2afrftxC = value;
        }

        [Editor(typeof(DataColumnEditor), typeof(UITypeEditor)), Category("Hierarchy")]
        public string ParentIdColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.erT2aQ0If11;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.erT2aQ0If11 = value;
        }

        [DefaultValue((float) 37.8f), Category("Hierarchy"), TypeConverter(typeof(UnitsConverter))]
        public float Indent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WvX2adjpt9F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WvX2adjpt9F = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool CollectChildRows
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ib32aydLJsR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ib32aydLJsR = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        public bool ResetPageNumber
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GOL2acOBkum;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GOL2acOBkum = value;
        }
    }
}

