namespace FastReport.Data
{
    using FastReport.Data.ConnectionEditors;
    using niPOhBd7Yogxwelk7SX;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Data.Odbc;
    using System.Runtime.CompilerServices;

    public class OdbcDataConnection : DataConnectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override DbDataAdapter GetAdapter(string selectCommand, DbConnection connection, CommandParameterCollection parameters)
        {
            OdbcDataAdapter adapter = new OdbcDataAdapter(selectCommand, connection as OdbcConnection);
            foreach (CommandParameter parameter in parameters)
            {
                OdbcParameter parameter2 = adapter.SelectCommand.Parameters.Add(parameter.Name, (OdbcType) parameter.DataType, parameter.Size);
                parameter2.Value = parameter.Value;
            }
            return adapter;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string GetConnectionId() => 
            "ODBC: " + base.ConnectionString;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionStringWithLoginInfo(string userName, string password)
        {
            OdbcConnectionStringBuilder builder = new OdbcConnectionStringBuilder(base.ConnectionString);
            builder.Remove("uid");
            builder.Add("uid", userName);
            builder.Remove("pwd");
            builder.Add("pwd", password);
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetConnectionType() => 
            typeof(OdbcConnection);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetDefaultParameterType() => 
            0x16;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ConnectionEditorBase GetEditor() => 
            new UpYVAZdTPj7Kdy0hfkx();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetParameterType() => 
            typeof(OdbcType);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetTableNames()
        {
            List<string> list = new List<string>();
            this.NvrIpQFxHPT("TABLE", list);
            this.NvrIpQFxHPT("SYSTEM TABLE", list);
            this.NvrIpQFxHPT("VIEW", list);
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NvrIpQFxHPT(string  , List<string> IOmHL8aYRMQE4gvsNXu)
        {
            DataTable schema = null;
            DbConnection connection = base.GetConnection();
            try
            {
                using (OdbcCommandBuilder builder = new OdbcCommandBuilder())
                {
                    base.OpenConnection(connection);
                    schema = connection.GetSchema("Tables");
                    foreach (DataRow row in schema.Rows)
                    {
                        string strA = row["TABLE_TYPE"].ToString();
                        if (string.Compare(strA,  ) == 0)
                        {
                            string item = row["TABLE_NAME"].ToString();
                            string str3 = "";
                            if (schema.Columns.IndexOf("TABLE_SCHEM") != -1)
                            {
                                str3 = row["TABLE_SCHEM"].ToString();
                            }
                            if (string.IsNullOrEmpty(str3))
                            {
                                IOmHL8aYRMQE4gvsNXu.Add(item);
                            }
                            else
                            {
                                IOmHL8aYRMQE4gvsNXu.Add(str3 + "." + builder.QuoteIdentifier(item, connection as OdbcConnection));
                            }
                        }
                    }
                }
            }
            finally
            {
                base.DisposeConnection(connection);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string QuoteIdentifier(string value, DbConnection connection)
        {
            if (value.EndsWith("\"") || (value.EndsWith("]") || (value.EndsWith("'") || value.EndsWith("`"))))
            {
                return value;
            }
            using (OdbcCommandBuilder builder = new OdbcCommandBuilder())
            {
                return builder.QuoteIdentifier(value, connection as OdbcConnection);
            }
        }
    }
}

