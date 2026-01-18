namespace FastReport.Data
{
    using FastReport.Data.ConnectionEditors;
    using i24MwKApYoJ96sZvrcT;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Data.OleDb;
    using System.Runtime.CompilerServices;

    public class OleDbDataConnection : DataConnectionBase
    {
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
        public override string GetConnectionId() => 
            "OleDb: " + base.ConnectionString;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetConnectionStringWithLoginInfo(string userName, string password)
        {
            OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder(base.ConnectionString);
            builder.Remove("User ID");
            builder.Add("User ID", userName);
            builder.Remove("Password");
            builder.Add("Password", password);
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetConnectionType() => 
            typeof(OleDbConnection);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetDefaultParameterType() => 
            200;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ConnectionEditorBase GetEditor() => 
            new AkfwnRA97KmDM0OBQqv();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Type GetParameterType() => 
            typeof(OleDbType);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetTableNames()
        {
            List<string> list = new List<string>();
            this.IH3tzmMFxd("TABLE", list);
            this.IH3tzmMFxd("VIEW", list);
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IH3tzmMFxd(string  , List<string> OwYjEqx8UHiX3g3OVOo)
        {
            DbConnection connection = base.GetConnection();
            try
            {
                using (OleDbCommandBuilder builder = new OleDbCommandBuilder())
                {
                    base.OpenConnection(connection);
                    string[] restrictionValues = new string[4];
                    restrictionValues[3] =  ;
                    foreach (DataRow row in connection.GetSchema("Tables", restrictionValues).Rows)
                    {
                        string item = row["TABLE_NAME"].ToString();
                        string str2 = row["TABLE_SCHEMA"].ToString();
                        if (string.IsNullOrEmpty(str2))
                        {
                            OwYjEqx8UHiX3g3OVOo.Add(item);
                            continue;
                        }
                        OwYjEqx8UHiX3g3OVOo.Add(str2 + "." + builder.QuoteIdentifier(item, connection as OleDbConnection));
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
            using (OleDbCommandBuilder builder = new OleDbCommandBuilder())
            {
                return builder.QuoteIdentifier(value, connection as OleDbConnection);
            }
        }
    }
}

