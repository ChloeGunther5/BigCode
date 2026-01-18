namespace FastReport.Data
{
    using dX2a2G0m63mZdLGv1mL;
    using FastReport;
    using FastReport.Data.ConnectionEditors;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Runtime.CompilerServices;

    public class MsSqlDataConnection : DataConnectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override DbDataAdapter GetAdapter(string selectCommand, DbConnection connection, CommandParameterCollection parameters)
        {
            SqlDataAdapter adapter = new SqlDataAdapter(selectCommand, connection as SqlConnection);
            foreach (CommandParameter parameter in parameters)
            {
                SqlParameter parameter2 = adapter.SelectCommand.Parameters.Add(parameter.Name, (SqlDbType) parameter.DataType, parameter.Size);
                object obj2 = parameter.Value;
                if ((parameter.DataType == 14) && ((obj2 is Variant) || (obj2 is string)))
                {
                    obj2 = new Guid(obj2.ToString());
                }
                parameter2.Value = obj2;
            }
            return adapter;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string GetConnectionId()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(base.ConnectionString);
            string initialCatalog = builder.InitialCatalog;
            if (string.IsNullOrEmpty(initialCatalog))
            {
                initialCatalog = builder.AttachDBFilename;
            }
            return ("MS SQL: " + initialCatalog);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionStringWithLoginInfo(string userName, string password)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(base.ConnectionString) {
                IntegratedSecurity = false,
                UserID = userName,
                Password = password
            };
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetConnectionType() => 
            typeof(SqlConnection);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetDefaultParameterType() => 
            0x16;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ConnectionEditorBase GetEditor() => 
            new q5lpQu0lcfMmai7Etey();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetParameterType() => 
            typeof(SqlDbType);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetTableNames()
        {
            List<string> list = new List<string>();
            this.VSdITp2howD("BASE TABLE", list);
            this.VSdITp2howD("VIEW", list);
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string QuoteIdentifier(string value, DbConnection connection)
        {
            if (!value.EndsWith("\""))
            {
                value = "\"" + value + "\"";
            }
            return value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VSdITp2howD(string  , List<string> BTpn04JtuqwAWXaWy20)
        {
            DataTable schema = null;
            DbConnection connection = base.GetConnection();
            try
            {
                base.OpenConnection(connection);
                string[] restrictionValues = new string[4];
                restrictionValues[3] =  ;
                schema = connection.GetSchema("Tables", restrictionValues);
            }
            finally
            {
                base.DisposeConnection(connection);
            }
            foreach (DataRow row in schema.Rows)
            {
                string item = row["TABLE_NAME"].ToString();
                string strA = row["TABLE_SCHEMA"].ToString();
                if (string.Compare(strA, "dbo") == 0)
                {
                    BTpn04JtuqwAWXaWy20.Add(item);
                    continue;
                }
                BTpn04JtuqwAWXaWy20.Add(strA + ".\"" + item + "\"");
            }
        }
    }
}

