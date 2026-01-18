namespace FastReport.Data
{
    using FastReport.Data.ConnectionEditors;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Common;
    using System.Runtime.CompilerServices;
    using thwSg8Hqa3dFj0eO6Ju;

    public class XmlDataConnection : DataConnectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlDataConnection()
        {
            base.IsSqlBased = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override DataSet CreateDataSet()
        {
            DataSet set = base.CreateDataSet();
            if (!string.IsNullOrEmpty(this.XsdFile))
            {
                set.ReadXmlSchema(this.XsdFile);
            }
            set.ReadXml(this.XmlFile);
            return set;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void CreateTable(TableDataSource source)
        {
            if (!base.DataSet.Tables.Contains(source.TableName))
            {
                source.Table = null;
            }
            else
            {
                source.Table = base.DataSet.Tables[source.TableName];
                base.CreateTable(source);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void DeleteTable(TableDataSource source)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FillTableData(DataTable table, string selectCommand, CommandParameterCollection parameters)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FillTableSchema(DataTable table, string selectCommand, CommandParameterCollection parameters)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string GetConnectionId() => 
            "Xml: " + this.XmlFile;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ConnectionEditorBase GetEditor() => 
            new aLQnR5HAOMgf4SEbuMA();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetTableNames()
        {
            string[] strArray = new string[base.DataSet.Tables.Count];
            for (int i = 0; i < base.DataSet.Tables.Count; i++)
            {
                strArray[i] = base.DataSet.Tables[i].TableName;
            }
            return strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string QuoteIdentifier(string value, DbConnection connection) => 
            value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetConnectionString(string value)
        {
            base.DisposeDataSet();
            base.SetConnectionString(value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void TestConnection()
        {
            using (this.CreateDataSet())
            {
            }
        }

        [Category("Data")]
        public string XsdFile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new XmlConnectionStringBuilder(base.ConnectionString).XsdFile;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ConnectionString = new XmlConnectionStringBuilder(base.ConnectionString) { XsdFile = value }.ToString();
        }

        [Category("Data")]
        public string XmlFile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new XmlConnectionStringBuilder(base.ConnectionString).XmlFile;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ConnectionString = new XmlConnectionStringBuilder(base.ConnectionString) { XmlFile = value }.ToString();
        }
    }
}

