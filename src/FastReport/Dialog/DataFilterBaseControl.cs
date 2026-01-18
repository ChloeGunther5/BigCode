namespace FastReport.Dialog
{
    using FastReport.Data;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using K6Eys8WX7kW1nZoPMoU;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using uZEDU79L5IlFMThm1O;

    public abstract class DataFilterBaseControl : DialogControl
    {
        private bool XHQgrtLUOI = true;
        private bool KjXgcXsuIl = true;
        private string xEXgJijM1U = "";
        private string GA4gzO0RJF = "";
        private FastReport.Data.FilterOperation c6HVZhrdCp;
        private DataFilterBaseControl PkgV2nPdf2;
        private zCL6E7Wr1ehc59YPGvf.y8m5ewWNo5dJ08QcMZd rAjVIKDmv8;
        private string c9sVgJdvx2 = "";
        private EventHandler Q3rVVjA0hL;

        public event EventHandler DataLoaded
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler objA = this.Q3rVVjA0hL;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.Q3rVVjA0hL, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler objA = this.Q3rVVjA0hL;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.Q3rVVjA0hL, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void CTSguGfZOn()
        {
            if (!string.IsNullOrEmpty(this.ReportParameter) && (base.Report != null))
            {
                object obj2 = this.GetValue();
                Parameter parameter = base.Report.GetParameter(this.ReportParameter);
                if (parameter != null)
                {
                    if (obj2 is string)
                    {
                        parameter.AsString = (string) obj2;
                    }
                    else
                    {
                        parameter.Value = obj2;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FillData()
        {
            this.FillData((DataSourceBase) null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FillData(DataSourceBase parentData)
        {
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                Column column = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(base.Report.Dictionary, this.DataColumn);
                if (column != null)
                {
                    if (parentData != null)
                    {
                        parentData.Init();
                    }
                    DataSourceBase parent = column.Parent as DataSourceBase;
                    parent.ONSh9IHlK3(parentData, "", null, true);
                    this.FillData(parent, column);
                    this.OnDataLoaded(EventArgs.Empty);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FillData(DataFilterBaseControl parentControl)
        {
            if (!string.IsNullOrEmpty(parentControl.DataColumn))
            {
                Column column = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(base.Report.Dictionary, parentControl.DataColumn);
                if (column != null)
                {
                    DataSourceBase parent = column.Parent as DataSourceBase;
                    this.FillData(parent);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void FillData(DataSourceBase dataSource, Column column)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FilterData()
        {
            zCL6E7Wr1ehc59YPGvf gvf = this.jelgysYmjx();
            if (gvf != null)
            {
                this.ResetFilter();
                if (base.Enabled)
                {
                    this.GYlgBl5CAo(gvf);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string[] GetListOfData(DataSourceBase dataSource, Column column)
        {
            List<string> list = new List<string>();
            Hashtable hashtable = new Hashtable();
            dataSource.First();
            while (dataSource.HasMoreRows)
            {
                string key = column.Value.ToString();
                if (!hashtable.ContainsKey(key))
                {
                    list.Add(key);
                    hashtable.Add(key, null);
                }
                dataSource.Next();
            }
            return list.ToArray();
        }

        protected abstract object GetValue();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GYlgBl5CAo(zCL6E7Wr1ehc59YPGvf  )
        {
            object obj2 = this.GetValue();
            if (obj2 is string)
            {
                Column column = waqwZJPTj7IgHv4T2gk.sVP2NdAJ9rL(base.Report.Dictionary, this.DataColumn);
                if (column != null)
                {
                    obj2 = Convert.ChangeType((string) obj2, column.DataType);
                }
            }
            this.rAjVIKDmv8 =  .Fn9IdKTOJXb(obj2, this.FilterOperation);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeControl()
        {
            base.InitializeControl();
            if (this.AutoFill)
            {
                this.FillData();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private zCL6E7Wr1ehc59YPGvf jelgysYmjx()
        {
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                DataSourceBase base2 = waqwZJPTj7IgHv4T2gk.ctv2NQQHT7t(base.Report.Dictionary, this.DataColumn);
                if (base2 != null)
                {
                    zCL6E7Wr1ehc59YPGvf gvf = base2.OsIhWQlrj3()[this.DataColumn] as zCL6E7Wr1ehc59YPGvf;
                    if (gvf == null)
                    {
                        gvf = new zCL6E7Wr1ehc59YPGvf();
                        base2.OsIhWQlrj3()[this.DataColumn] = gvf;
                    }
                    return gvf;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnDataLoaded(EventArgs e)
        {
            if (this.Q3rVVjA0hL != null)
            {
                this.Q3rVVjA0hL(this, e);
            }
            base.InvokeEvent(this.DataLoadedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnEnabledChanged()
        {
            base.OnEnabledChanged();
            this.ResetFilter();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void OnFilterChanged()
        {
            if (this.DetailControl != null)
            {
                this.ResetFilter();
                if (base.Enabled)
                {
                    this.FilterData();
                }
                this.DetailControl.ResetFilter();
                if (this.DetailControl.Enabled)
                {
                    this.DetailControl.FillData(this);
                    this.DetailControl.OnFilterChanged();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ResetFilter()
        {
            zCL6E7Wr1ehc59YPGvf gvf = this.jelgysYmjx();
            if (gvf != null)
            {
                gvf.dEgIda9wTpD(this.rAjVIKDmv8);
            }
            this.rAjVIKDmv8 = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            DataFilterBaseControl diffObject = writer.DiffObject as DataFilterBaseControl;
            base.Serialize(writer);
            if (this.AutoFill != diffObject.AutoFill)
            {
                writer.WriteBool("AutoFill", this.AutoFill);
            }
            if (this.AutoFilter != diffObject.AutoFilter)
            {
                writer.WriteBool("AutoFilter", this.AutoFilter);
            }
            if (this.DataColumn != diffObject.DataColumn)
            {
                writer.WriteStr("DataColumn", this.DataColumn);
            }
            if (this.ReportParameter != diffObject.ReportParameter)
            {
                writer.WriteStr("ReportParameter", this.ReportParameter);
            }
            if (this.FilterOperation != diffObject.FilterOperation)
            {
                writer.WriteValue("FilterOperation", this.FilterOperation);
            }
            if (!ReferenceEquals(this.DetailControl, diffObject.DetailControl))
            {
                writer.WriteRef("DetailControl", this.DetailControl);
            }
            if (this.DataLoadedEvent != diffObject.DataLoadedEvent)
            {
                writer.WriteStr("DataLoadedEvent", this.DataLoadedEvent);
            }
        }

        [Category("Data Filtering"), DefaultValue(true)]
        public bool AutoFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XHQgrtLUOI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.XHQgrtLUOI = value;
        }

        [DefaultValue(true), Category("Data Filtering")]
        public bool AutoFilter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KjXgcXsuIl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KjXgcXsuIl = value;
        }

        [Category("Data Filtering"), Editor(typeof(DataColumnEditor), typeof(UITypeEditor))]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xEXgJijM1U;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xEXgJijM1U = value;
        }

        [Category("Data Filtering"), Editor(typeof(aYgjsILPf7L6iQ1YPw), typeof(UITypeEditor))]
        public string ReportParameter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GA4gzO0RJF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GA4gzO0RJF = value;
        }

        [Category("Data Filtering"), DefaultValue(0)]
        public FastReport.Data.FilterOperation FilterOperation
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.c6HVZhrdCp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.c6HVZhrdCp = value;
        }

        [Category("Data Filtering"), Editor(typeof(PageComponentRefEditor), typeof(UITypeEditor)), TypeConverter(typeof(ComponentRefConverter))]
        public DataFilterBaseControl DetailControl
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PkgV2nPdf2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.PkgV2nPdf2 = value;
                if (base.IsDesigning && (value != null))
                {
                    this.AutoFilter = false;
                    value.AutoFill = false;
                }
            }
        }

        [Category("Events")]
        public string DataLoadedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.c9sVgJdvx2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.c9sVgJdvx2 = value;
        }
    }
}

