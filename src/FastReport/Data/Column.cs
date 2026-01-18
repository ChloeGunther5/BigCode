namespace FastReport.Data
{
    using FastReport;
    using FastReport.Format;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using x7HQU9derdhatLMLIDd;

    public class Column : DataComponentBase, IParent
    {
        private string mXJhSDTXTr;
        private PropertyDescriptor hKah7GTsPr;
        private Type veRh4d76Y4;
        private ColumnBindableControl hZsh1eBcDo;
        private ColumnFormat STqhOf5ewl;
        private string oZAhvl8LV9;
        private bool OKXhN0fD56;
        private string k1VhLqSWpO;
        private ColumnCollection BNYhTrewtW;
        private object zNChsEsWX9;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Column()
        {
            this.DataType = typeof(int);
            this.PropName = "";
            this.BindableControl = ColumnBindableControl.Text;
            this.CustomBindableControl = "";
            this.Expression = "";
            this.BNYhTrewtW = new ColumnCollection(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void AddChild(Base child)
        {
            if (child is Column)
            {
                this.Columns.Add(child as Column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Type aEMhYfuBQM()
        {
            switch (this.BindableControl)
            {
                case ColumnBindableControl.Text:
                    return typeof(TextObject);

                case ColumnBindableControl.RichText:
                    return typeof(RichObject);

                case ColumnBindableControl.Picture:
                    return typeof(PictureObject);

                case ColumnBindableControl.CheckBox:
                    return typeof(CheckBoxObject);

                case ColumnBindableControl.Custom:
                {
                    Type type = RegisteredObjects.kiKIAXOoZfS(this.CustomBindableControl);
                    return ((type != null) ? type : typeof(TextObject));
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void AnbhAwXDmx(Type  )
        {
            if ((  == typeof(byte[])) || typeof(Image).IsAssignableFrom( ))
            {
                this.BindableControl = ColumnBindableControl.Picture;
            }
            else if (  == typeof(bool))
            {
                this.BindableControl = ColumnBindableControl.CheckBox;
            }
            else
            {
                this.BindableControl = ColumnBindableControl.Text;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool CanContain(Base child) => 
            child is Column;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            if (this.Calculated)
            {
                base.Dispose();
            }
            else
            {
                base.Delete();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int dNEhobwCZa() => 
            !this.Calculated ? (!(this is DataSourceBase) ? ((this.Columns.Count <= 0) ? wXqfWTdvpfEAS2Z8h5t.acVeKn6fQI(this.DataType) : 0xe9) : 0xde) : 230;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void GetChildObjects(ObjectCollection list)
        {
            foreach (Column column in this.Columns)
            {
                list.Add(column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            if (!this.Calculated)
            {
                return null;
            }
            return new string[] { this.Expression };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RemoveChild(Base child)
        {
            if (child is Column)
            {
                this.Columns.Remove(child as Column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteValue("DataType", this.DataType);
            if (this.PropName != this.Name)
            {
                writer.WriteStr("PropName", this.PropName);
            }
            if (this.BindableControl != ColumnBindableControl.Text)
            {
                writer.WriteValue("BindableControl", this.BindableControl);
            }
            if (!string.IsNullOrEmpty(this.CustomBindableControl))
            {
                writer.WriteStr("CustomBindableControl", this.CustomBindableControl);
            }
            if (this.Format != ColumnFormat.Auto)
            {
                writer.WriteValue("Format", this.Format);
            }
            if (this.Calculated)
            {
                writer.WriteBool("Calculated", this.Calculated);
                writer.WriteStr("Expression", this.Expression);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetName(string value)
        {
            base.SetName(value);
            if (string.IsNullOrEmpty(this.PropName))
            {
                this.PropName = this.Name;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Column U35hpjFrB7(string  )
        {
            Column column2;
            using (IEnumerator enumerator = this.Columns.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Column current = (Column) enumerator.Current;
                        if (current.PropName !=  )
                        {
                            continue;
                        }
                        column2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return column2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FormatBase v23hl8aRpo()
        {
            switch (this.Format)
            {
                case ColumnFormat.Auto:
                    if (this.DataType == typeof(decimal))
                    {
                        return new CurrencyFormat();
                    }
                    if ((this.DataType == typeof(float)) || (this.DataType == typeof(double)))
                    {
                        return new NumberFormat();
                    }
                    if (!(this.DataType == typeof(DateTime)))
                    {
                        break;
                    }
                    return new DateFormat();

                case ColumnFormat.Number:
                    return new NumberFormat();

                case ColumnFormat.Currency:
                    return new CurrencyFormat();

                case ColumnFormat.Date:
                    return new DateFormat();

                case ColumnFormat.Time:
                    return new TimeFormat();

                case ColumnFormat.Percent:
                    return new PercentFormat();

                case ColumnFormat.Boolean:
                    return new BooleanFormat();

                default:
                    break;
            }
            return new GeneralFormat();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string xtKhMU1j9b() => 
            !(base.Parent is Column) ? base.Alias : ((base.Parent as Column).xtKhMU1j9b() + "." + base.Alias);

        [Browsable(false)]
        public string PropName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mXJhSDTXTr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mXJhSDTXTr = value;
        }

        [Browsable(false)]
        public PropertyDescriptor PropDescriptor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hKah7GTsPr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hKah7GTsPr = value;
        }

        [Editor(typeof(DataTypeEditor), typeof(UITypeEditor)), TypeConverter(typeof(DataTypeConverter)), Category("Data")]
        public Type DataType
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.veRh4d76Y4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.veRh4d76Y4 = value;
        }

        [Category("Design"), DefaultValue(0)]
        public ColumnBindableControl BindableControl
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hZsh1eBcDo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hZsh1eBcDo = value;
        }

        [Category("Design")]
        public string CustomBindableControl
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oZAhvl8LV9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.oZAhvl8LV9 = value;
                if (!string.IsNullOrEmpty(value))
                {
                    this.BindableControl = ColumnBindableControl.Custom;
                }
            }
        }

        [Category("Design"), DefaultValue(0)]
        public ColumnFormat Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.STqhOf5ewl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.STqhOf5ewl = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.k1VhLqSWpO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.k1VhLqSWpO = value;
        }

        [Category("Data"), DefaultValue(false)]
        public bool Calculated
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OKXhN0fD56;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OKXhN0fD56 = value;
        }

        [Browsable(false)]
        public ColumnCollection Columns =>
            this.BNYhTrewtW;

        [Browsable(false)]
        internal object zQPh5COC3f
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zNChsEsWX9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zNChsEsWX9 = value;
        }

        internal object Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.Calculated)
                {
                    if (!string.IsNullOrEmpty(this.Expression))
                    {
                        return base.Report.Calc(this.Expression);
                    }
                }
                else
                {
                    DataSourceBase parentDataSource = this.ParentDataSource;
                    if (parentDataSource != null)
                    {
                        return parentDataSource[this];
                    }
                }
                return null;
            }
        }

        internal DataSourceBase ParentDataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                for (Base base2 = base.Parent; base2 != null; base2 = base2.Parent)
                {
                    if (base2 is DataSourceBase)
                    {
                        return (base2 as DataSourceBase);
                    }
                }
                return null;
            }
        }
    }
}

