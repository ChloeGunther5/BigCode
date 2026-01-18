namespace FastReport.Data
{
    using aOH2mlJltRAN2a5g0qw;
    using FastReport;
    using FastReport.Utils;
    using ModmpPA2fBRVaYmgeGH;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing.Design;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class TableDataSource : DataSourceBase, IHasEditor
    {
        private DataTable hy7IZlTxMMO;
        private string CtpIZk3ElTf;
        private string XVJIZ8IxGQj;
        private CommandParameterCollection PIkIZ5TBlZ8;
        private bool vcbIZnb4oGF;
        private bool P6OIZXTvuM4;
        private string NDJIZMDKfhi;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableDataSource()
        {
            this.TableName = "";
            this.SelectCommand = "";
            this.QbSchema = "";
            this.PIkIZ5TBlZ8 = new CommandParameterCollection(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void AddChild(Base child)
        {
            if (child is CommandParameter)
            {
                this.Parameters.Add(child as CommandParameter);
            }
            else
            {
                base.AddChild(child);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanContain(Base child) => 
            base.CanContain(child) || (child is CommandParameter);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void co8IZgJXxrm()
        {
            if (this.Connection != null)
            {
                this.Connection.DeleteTable(this);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.co8IZgJXxrm();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fSVIZVhUqoS()
        {
            base.Columns.Clear();
            if (this.Table != null)
            {
                foreach (DataColumn column in this.Table.Columns)
                {
                    Column column2 = this.IxHIZIWZaZR(column);
                    base.Columns.Add(column2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetChildObjects(ObjectCollection list)
        {
            base.GetChildObjects(list);
            foreach (CommandParameter parameter in this.Parameters)
            {
                list.Add(parameter);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue(Column column)
        {
            column.zQPh5COC3f ??= this.Table.Columns.IndexOf(column.Name);
            return ((base.CurrentRow == null) ? null : ((DataRow) base.CurrentRow)[(int) column.zQPh5COC3f]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            base.InitializeComponent();
            foreach (CommandParameter parameter in this.Parameters)
            {
                parameter.FR0gVPuoHYh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitSchema()
        {
            if (this.Connection == null)
            {
                this.hy7IZlTxMMO = base.Reference as DataTable;
            }
            else if (!this.StoreData)
            {
                this.Connection.CreateTable(this);
                if (this.Table.Columns.Count == 0)
                {
                    this.Connection.FillTableSchema(this.Table, this.SelectCommand, this.Parameters);
                }
            }
            if (base.Columns.Count == 0)
            {
                this.fSVIZVhUqoS();
            }
            foreach (Column column in base.Columns)
            {
                column.zQPh5COC3f = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (qxfwFPAfQC6OAwL3RXj xj = new qxfwFPAfQC6OAwL3RXj(this))
            {
                return (xj.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Column IxHIZIWZaZR(DataColumn  )
        {
            Column column = new Column {
                Name =  .ColumnName,
                Alias =  .Caption,
                DataType =  .DataType
            };
            column.AnbhAwXDmx(column.DataType);
            return column;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void LoadData(ArrayList rows)
        {
            if (this.Connection != null)
            {
                if (!this.StoreData)
                {
                    this.Connection.gDjj0MOc5ug(this);
                }
            }
            else if (((base.Report != null) && (base.Report.Yn0gM0oMtqA() || base.Report.AutoFillDataSet)) && ((this.Table != null) && (this.Table.Rows.Count == 0)))
            {
                string name = this.Table.GetType().Name;
                if (name.EndsWith("DataTable"))
                {
                    name = name.Substring(0, name.Length - 9);
                }
                name = name + "TableAdapter";
                foreach (Type type in this.Table.GetType().Assembly.GetTypes())
                {
                    if (type.Name == name)
                    {
                        object obj2 = Activator.CreateInstance(type);
                        try
                        {
                            MethodInfo method = obj2.GetType().GetMethod("Fill");
                            if (method != null)
                            {
                                object[] parameters = new object[] { this.Table };
                                method.Invoke(obj2, parameters);
                            }
                        }
                        catch
                        {
                        }
                        finally
                        {
                            if (obj2 is IDisposable)
                            {
                                (obj2 as IDisposable).Dispose();
                            }
                        }
                        break;
                    }
                }
            }
            if (this.Table == null)
            {
                throw new DataTableException(base.Alias);
            }
            base.ewphj7kvpk();
            if ((base.ForceLoadData || (rows.Count == 0)) || (this.Parameters.Count > 0))
            {
                rows.Clear();
                foreach (DataRow row in this.Table.Rows)
                {
                    if ((row.RowState != DataRowState.Deleted) && (row.RowState != DataRowState.Detached))
                    {
                        rows.Add(row);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void lXJIZoi7EKc(bool  )
        {
            if (this.Table != null)
            {
                foreach (DataColumn column in this.Table.Columns)
                {
                    if (base.Columns.FindByName(column.ColumnName) == null)
                    {
                        Column column2 = this.IxHIZIWZaZR(column);
                        column2.Enabled =  ;
                        base.Columns.Add(column2);
                    }
                }
                int num = 0;
                while (num < base.Columns.Count)
                {
                    Column column3 = base.Columns[num];
                    if (!column3.Calculated && !this.Table.Columns.Contains(column3.Name))
                    {
                        column3.Dispose();
                        continue;
                    }
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool mpmIZp0fNvV() => 
            this.P6OIZXTvuM4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RefreshTable()
        {
            this.co8IZgJXxrm();
            this.InitSchema();
            this.lXJIZoi7EKc(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RemoveChild(Base child)
        {
            if (child is CommandParameter)
            {
                this.Parameters.Remove(child as CommandParameter);
            }
            else
            {
                base.RemoveChild(child);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            if (!string.IsNullOrEmpty(this.TableName))
            {
                writer.WriteStr("TableName", this.TableName);
            }
            if (!string.IsNullOrEmpty(this.SelectCommand))
            {
                writer.WriteStr("SelectCommand", this.SelectCommand);
            }
            if (!string.IsNullOrEmpty(this.QbSchema))
            {
                writer.WriteStr("QbSchema", this.QbSchema);
            }
            if (this.StoreData)
            {
                writer.WriteBool("StoreData", true);
                writer.WriteStr("TableData", this.TableData);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetParent(Base value)
        {
            base.SetParent(value);
            base.SetFlags(Flags.CanEdit, !ReferenceEquals(this.Connection, null));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void W1PIZYf7Cki(bool value)
        {
            this.P6OIZXTvuM4 = value;
        }

        [Browsable(false)]
        public DataTable Table
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hy7IZlTxMMO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hy7IZlTxMMO = value;
        }

        [Category("Data")]
        public string TableName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CtpIZk3ElTf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CtpIZk3ElTf = value;
        }

        [Category("Data")]
        public string SelectCommand
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XVJIZ8IxGQj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.XVJIZ8IxGQj = value;
        }

        [Editor(typeof(u67YFGJbGNHPRVgFq3Z), typeof(UITypeEditor)), Category("Data")]
        public CommandParameterCollection Parameters =>
            this.PIkIZ5TBlZ8;

        [Browsable(false)]
        public DataConnectionBase Connection
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mpmIZp0fNvV() ? null : (base.Parent as DataConnectionBase);
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Parent = value;
        }

        [Category("Data"), DefaultValue(false)]
        public bool StoreData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vcbIZnb4oGF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vcbIZnb4oGF = value;
        }

        [Browsable(false)]
        public string TableData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                string str = "";
                if ((this.Table == null) && (this.Connection != null))
                {
                    this.Connection.CreateTable(this);
                    this.Connection.gDjj0MOc5ug(this);
                }
                if (this.Table != null)
                {
                    using (DataSet set = new DataSet())
                    {
                        DataTable table = this.Table.Copy();
                        set.Tables.Add(table);
                        using (MemoryStream stream = new MemoryStream())
                        {
                            set.WriteXml(stream, XmlWriteMode.WriteSchema);
                            str = Convert.ToBase64String(stream.ToArray());
                        }
                        table.Dispose();
                    }
                }
                return str;
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                using (MemoryStream stream = new MemoryStream(Convert.FromBase64String(value)))
                {
                    using (DataSet set = new DataSet())
                    {
                        set.ReadXml(stream);
                        this.hy7IZlTxMMO = set.Tables[0];
                        base.Reference = this.hy7IZlTxMMO;
                        set.Tables.RemoveAt(0);
                    }
                }
            }
        }

        [Browsable(false)]
        public string QbSchema
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NDJIZMDKfhi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NDJIZMDKfhi = value;
        }
    }
}

