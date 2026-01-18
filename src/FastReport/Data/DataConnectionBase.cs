namespace FastReport.Data
{
    using FastReport;
    using FastReport.Data.ConnectionEditors;
    using FastReport.Design;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Common;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using V6Q2xYRocOrReouwCXW;
    using XqKvHXcRsL9iYDJdeD;

    public abstract class DataConnectionBase : DataComponentBase, IHasEditor, IParent
    {
        private System.Data.DataSet QLZtdWNRr1;
        private TableCollection HYit6u3jBf;
        private bool R98tBm1bJX;
        private string rn6tygs7JE;
        private string kZ1turofVm;
        private bool OqctrYb8JF;
        private int tmNtc1DOvS;
        private string sTotJds5IO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataConnectionBase()
        {
            this.HYit6u3jBf = new TableCollection(this);
            this.rn6tygs7JE = "";
            this.kZ1turofVm = "";
            this.IsSqlBased = true;
            this.tmNtc1DOvS = 30;
            base.SetFlags(Flags.CanEdit, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            this.Tables.Add(child as TableDataSource);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child) => 
            child is TableDataSource;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateAllTables()
        {
            this.CreateAllTables(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateAllTables(bool initSchema)
        {
            List<string> list = new List<string>();
            list.AddRange(this.GetTableNames());
            for (int i = 0; i < list.Count; i++)
            {
                FilterConnectionTablesEventArgs args = new FilterConnectionTablesEventArgs(this, list[i]);
                Config.DesignerSettings.tZJmPri8O8(this, args);
                if (args.Skip)
                {
                    list.RemoveAt(i);
                    i--;
                }
            }
            for (int j = 0; j < this.Tables.Count; j++)
            {
                TableDataSource source = this.Tables[j];
                bool flag = !string.IsNullOrEmpty(source.SelectCommand);
                if (!flag)
                {
                    foreach (string str in list)
                    {
                        if (string.Compare(source.TableName, str, true) == 0)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    source.Dispose();
                    j--;
                }
            }
            foreach (string str2 in list)
            {
                bool flag2 = false;
                foreach (TableDataSource source2 in this.Tables)
                {
                    if (string.Compare(source2.TableName, str2, true) == 0)
                    {
                        flag2 = true;
                        break;
                    }
                }
                if (!flag2)
                {
                    TableDataSource source3 = new TableDataSource();
                    string name = str2.Replace(".", "_").Replace("[", "").Replace("]", "").Replace("\"", "");
                    if (base.Report == null)
                    {
                        source3.Name = name;
                    }
                    else
                    {
                        source3.Name = base.Report.Dictionary.CreateUniqueName(name);
                        source3.Alias = base.Report.Dictionary.CreateUniqueAlias(source3.Alias);
                    }
                    source3.TableName = str2;
                    source3.Connection = this;
                    source3.Enabled = false;
                    this.Tables.Add(source3);
                }
            }
            if (initSchema)
            {
                foreach (TableDataSource source4 in this.Tables)
                {
                    source4.InitSchema();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual System.Data.DataSet CreateDataSet() => 
            new System.Data.DataSet { EnforceConstraints = false };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateRelations()
        {
            if (base.Report != null)
            {
                foreach (DataRelation relation in this.DataSet.Relations)
                {
                    Relation rel = new Relation {
                        Name = relation.RelationName,
                        ParentDataSource = this.xeEtfDGAwU(relation.ParentTable),
                        ChildDataSource = this.xeEtfDGAwU(relation.ChildTable)
                    };
                    string[] strArray = new string[relation.ParentColumns.Length];
                    string[] strArray2 = new string[relation.ChildColumns.Length];
                    int index = 0;
                    while (true)
                    {
                        if (index >= relation.ParentColumns.Length)
                        {
                            int num2 = 0;
                            while (true)
                            {
                                if (num2 >= relation.ChildColumns.Length)
                                {
                                    rel.ParentColumns = strArray;
                                    rel.ChildColumns = strArray2;
                                    if (base.Report.Dictionary.Relations.FindEqual(rel) == null)
                                    {
                                        base.Report.Dictionary.Relations.Add(rel);
                                    }
                                    break;
                                }
                                strArray2[num2] = relation.ChildColumns[num2].Caption;
                                num2++;
                            }
                            break;
                        }
                        strArray[index] = relation.ParentColumns[index].Caption;
                        index++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void CreateTable(TableDataSource source)
        {
            if (source.Table == null)
            {
                source.Table = new DataTable(source.TableName);
                this.DataSet.Tables.Add(source.Table);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Delete()
        {
            base.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void DeleteTable(TableDataSource source)
        {
            if (source.Table != null)
            {
                if (this.QLZtdWNRr1 != null)
                {
                    this.QLZtdWNRr1.Tables.Remove(source.Table);
                }
                source.Table.Dispose();
                source.Table = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                this.DisposeDataSet();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DisposeConnection(DbConnection connection)
        {
            if (!ReferenceEquals(connection, Config.DesignerSettings.ApplicationConnection) && (connection != null))
            {
                connection.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void DisposeDataSet()
        {
            if (this.QLZtdWNRr1 != null)
            {
                this.QLZtdWNRr1.Dispose();
            }
            this.QLZtdWNRr1 = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void FillTableData(DataTable table, string selectCommand, CommandParameterCollection parameters)
        {
            DbConnection connection = this.GetConnection();
            try
            {
                this.OpenConnection(connection);
                selectCommand = this.H9otxsXn7I(selectCommand, table.TableName, connection);
                using (DbDataAdapter adapter = this.GetAdapter(selectCommand, connection, parameters))
                {
                    adapter.SelectCommand.CommandTimeout = this.CommandTimeout;
                    table.Clear();
                    adapter.Fill(table);
                }
            }
            finally
            {
                this.DisposeConnection(connection);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void FillTableSchema(DataTable table, string selectCommand, CommandParameterCollection parameters)
        {
            DbConnection connection = this.GetConnection();
            try
            {
                this.OpenConnection(connection);
                selectCommand = this.H9otxsXn7I(selectCommand, table.TableName, connection);
                using (DbDataAdapter adapter = this.GetAdapter(selectCommand, connection, parameters))
                {
                    adapter.SelectCommand.CommandTimeout = this.CommandTimeout;
                    adapter.FillSchema(table, SchemaType.Source);
                }
            }
            finally
            {
                this.DisposeConnection(connection);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void gDjj0MOc5ug(TableDataSource source)
        {
            if (source.Table != null)
            {
                bool flag = false;
                foreach (CommandParameter parameter in source.Parameters)
                {
                    object objA = parameter.Value;
                    if (!Equals(objA, parameter.SjpgVf4qJtO()))
                    {
                        parameter.FBigVQJohRD(objA);
                        flag = true;
                    }
                }
                if (source.ForceLoadData || ((source.Table.Rows.Count == 0) || flag))
                {
                    this.FillTableData(source.Table, source.SelectCommand, source.Parameters);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual DbDataAdapter GetAdapter(string selectCommand, DbConnection connection, CommandParameterCollection parameters) => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            foreach (TableDataSource source in this.Tables)
            {
                list.Add(source);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DbConnection GetConnection()
        {
            Type connectionType = this.GetConnectionType();
            if (connectionType == null)
            {
                return null;
            }
            if ((Config.DesignerSettings.kCxmxPX7B9() == base.GetType()) && (Config.DesignerSettings.ApplicationConnection != null))
            {
                return Config.DesignerSettings.ApplicationConnection;
            }
            DbConnection connection = Activator.CreateInstance(connectionType) as DbConnection;
            connection.ConnectionString = this.ConnectionString;
            return connection;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual string GetConnectionId() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string GetConnectionStringWithLoginInfo(string userName, string password) => 
            this.ConnectionString;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual Type GetConnectionType() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual int GetDefaultParameterType() => 
            0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual ConnectionEditorBase GetEditor() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions() => 
            new string[] { this.ConnectionStringExpression };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual Type GetParameterType() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual string[] GetTableNames()
        {
            List<string> list = new List<string>();
            this.MOctHpwBem("TABLE", list);
            this.MOctHpwBem("VIEW", list);
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string H9otxsXn7I(string  , string  , DbConnection  )
        {
            if (string.IsNullOrEmpty( ))
            {
                  = "select * from " + this.QuoteIdentifier( ,  );
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (MLLWgjRDW0VQarwgnQK nqk = new MLLWgjRDW0VQarwgnQK(base.Report))
            {
                nqk.Connection = this;
                nqk.KVIIah3faxD(true);
                return (nqk.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MOctHpwBem(string  , List<string> Jbbg7JxgjVIVTeJs6pw)
        {
            DataTable schema = null;
            DbConnection connection = this.GetConnection();
            try
            {
                this.OpenConnection(connection);
                string[] restrictionValues = new string[4];
                restrictionValues[3] =  ;
                schema = connection.GetSchema("Tables", restrictionValues);
            }
            finally
            {
                this.DisposeConnection(connection);
            }
            foreach (DataRow row in schema.Rows)
            {
                Jbbg7JxgjVIVTeJs6pw.Add(row["TABLE_NAME"].ToString());
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OpenConnection(DbConnection connection)
        {
            if (connection.State != ConnectionState.Open)
            {
                if (!string.IsNullOrEmpty(this.sTotJds5IO))
                {
                    connection.ConnectionString = this.sTotJds5IO;
                }
                else
                {
                    string connectionString = this.ConnectionString;
                    DatabaseLoginEventArgs args = new DatabaseLoginEventArgs(this.ConnectionString);
                    Config.ReportSettings.vSY23yZUgRO(this, args);
                    if (connectionString != args.ConnectionString)
                    {
                        this.sTotJds5IO = args.ConnectionString;
                    }
                    else if (!string.IsNullOrEmpty(args.UserName) || !string.IsNullOrEmpty(args.Password))
                    {
                        this.sTotJds5IO = this.GetConnectionStringWithLoginInfo(args.UserName, args.Password);
                    }
                    else if (this.LoginPrompt && string.IsNullOrEmpty(this.sTotJds5IO))
                    {
                        using (CS2AXhkgK1oyipNAs7 as2 = new CS2AXhkgK1oyipNAs7())
                        {
                            if (as2.ShowDialog() == DialogResult.OK)
                            {
                                this.sTotJds5IO = this.GetConnectionStringWithLoginInfo(as2.Login, as2.Password);
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(this.sTotJds5IO))
                    {
                        connection.ConnectionString = this.sTotJds5IO;
                    }
                }
                connection.Open();
                Config.ReportSettings.cNx23ugU3PT(this, new AfterDatabaseLoginEventArgs(connection));
            }
        }

        public abstract string QuoteIdentifier(string value, DbConnection connection);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            this.Tables.Remove(child as TableDataSource);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            writer.ItemName = base.ClassName;
            if (this.Name != "")
            {
                writer.WriteStr("Name", this.Name);
            }
            if (base.Restrictions != Restrictions.None)
            {
                writer.WriteValue("Restrictions", base.Restrictions);
            }
            if (!string.IsNullOrEmpty(this.ConnectionString))
            {
                writer.WriteStr("ConnectionString", Crypter.EncryptString(this.ConnectionString));
            }
            if (!string.IsNullOrEmpty(this.ConnectionStringExpression))
            {
                writer.WriteStr("ConnectionStringExpression", this.ConnectionStringExpression);
            }
            if (this.LoginPrompt)
            {
                writer.WriteBool("LoginPrompt", true);
            }
            if (this.CommandTimeout != 30)
            {
                writer.WriteInt("CommandTimeout", this.CommandTimeout);
            }
            if (writer.SaveChildren)
            {
                foreach (TableDataSource source in this.Tables)
                {
                    if (source.Enabled)
                    {
                        writer.Write(source);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void SetConnectionString(string value)
        {
            this.rn6tygs7JE = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void TestConnection()
        {
            DbConnection connection = this.GetConnection();
            if (connection != null)
            {
                try
                {
                    this.OpenConnection(connection);
                }
                finally
                {
                    this.DisposeConnection(connection);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TableDataSource xeEtfDGAwU(DataTable  )
        {
            TableDataSource source2;
            using (IEnumerator enumerator = this.Tables.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        TableDataSource current = (TableDataSource) enumerator.Current;
                        if (!ReferenceEquals(current.Table,  ))
                        {
                            continue;
                        }
                        source2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return source2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string xshtQjNCu7()
        {
            string str;
            DbConnection connection = this.GetConnection();
            try
            {
                this.OpenConnection(connection);
                str = this.QuoteIdentifier("", connection);
            }
            finally
            {
                this.DisposeConnection(connection);
            }
            return str;
        }

        [Browsable(false)]
        public System.Data.DataSet DataSet
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                this.QLZtdWNRr1 ??= this.CreateDataSet();
                return this.QLZtdWNRr1;
            }
        }

        [Browsable(false)]
        public TableCollection Tables =>
            this.HYit6u3jBf;

        [Category("Data")]
        public string ConnectionString
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                ((base.Report == null) || (!base.Report.IsRunning || string.IsNullOrEmpty(this.ConnectionStringExpression))) ? this.rn6tygs7JE : base.Report.Calc(this.ConnectionStringExpression).ToString();
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SetConnectionString(Crypter.DecryptString(value));
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string ConnectionStringExpression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kZ1turofVm;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kZ1turofVm = value;
        }

        [Browsable(false)]
        public bool IsSqlBased
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.R98tBm1bJX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.R98tBm1bJX = value;
        }

        [DefaultValue(false), Category("Data")]
        public bool LoginPrompt
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OqctrYb8JF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OqctrYb8JF = value;
        }

        [Category("Data"), DefaultValue(30)]
        public int CommandTimeout
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tmNtc1DOvS;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tmNtc1DOvS = value;
        }
    }
}

