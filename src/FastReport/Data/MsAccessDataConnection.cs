namespace FastReport.Data
{
    using FastReport.Data.ConnectionEditors;
    using Q2eTgS6L1kH66tsrSEg;
    using System;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Data.OleDb;
    using System.Runtime.CompilerServices;

    public class MsAccessDataConnection : DataConnectionBase
    {
        internal static string oVSI52xPqP5 = "User ID";
        internal static string NYKI5IT7Cd0 = "Jet OLEDB:Database Password";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MsAccessDataConnection()
        {
            base.ConnectionString = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override DbDataAdapter GetAdapter(string selectCommand, DbConnection connection, CommandParameterCollection parameters)
        {
            OleDbDataAdapter adapter = new OleDbDataAdapter(selectCommand, connection as OleDbConnection);
            foreach (CommandParameter parameter in parameters)
            {
                OleDbParameter parameter2 = adapter.SelectCommand.Parameters.Add(parameter.Name, (OleDbType) parameter.DataType, parameter.Size);
                parameter2.Value = parameter.Value;
            }
            return adapter;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string GetConnectionId()
        {
            OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder(base.ConnectionString);
            return ("MsAccess: " + builder.DataSource);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionStringWithLoginInfo(string userName, string password)
        {
            OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder(base.ConnectionString);
            builder.Remove(oVSI52xPqP5);
            builder.Add(oVSI52xPqP5, userName);
            builder.Remove(NYKI5IT7Cd0);
            builder.Add(NYKI5IT7Cd0, password);
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetConnectionType() => 
            typeof(OleDbConnection);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ConnectionEditorBase GetEditor() => 
            new TBpobX6wabF9QlMaBLG();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetParameterType() => 
            typeof(OleDbType);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string QuoteIdentifier(string value, DbConnection connection) => 
            "[" + value + "]";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void SetConnectionString(string value)
        {
            base.SetConnectionString(new OleDbConnectionStringBuilder(value) { Provider = "Microsoft.Jet.OLEDB.4.0" }.ToString());
        }

        [Category("Data")]
        public string DataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                new OleDbConnectionStringBuilder(base.ConnectionString).DataSource;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ConnectionString = new OleDbConnectionStringBuilder(base.ConnectionString) { DataSource = value }.ToString();
        }

        [Category("Data")]
        public string UserName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                object obj2;
                new OleDbConnectionStringBuilder(base.ConnectionString).TryGetValue(oVSI52xPqP5, out obj2);
                return ((obj2 == null) ? "" : obj2.ToString());
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder(base.ConnectionString);
                if (!string.IsNullOrEmpty(value))
                {
                    builder.Add(oVSI52xPqP5, value);
                }
                else
                {
                    builder.Remove(oVSI52xPqP5);
                }
                base.ConnectionString = builder.ToString();
            }
        }

        [Category("Data")]
        public string Password
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                object obj2;
                new OleDbConnectionStringBuilder(base.ConnectionString).TryGetValue(NYKI5IT7Cd0, out obj2);
                return ((obj2 == null) ? "" : obj2.ToString());
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder(base.ConnectionString);
                if (!string.IsNullOrEmpty(value))
                {
                    builder.Add(NYKI5IT7Cd0, value);
                }
                else
                {
                    builder.Remove(NYKI5IT7Cd0);
                }
                base.ConnectionString = builder.ToString();
            }
        }
    }
}

