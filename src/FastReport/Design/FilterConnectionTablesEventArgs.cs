namespace FastReport.Design
{
    using FastReport.Data;
    using System;
    using System.Runtime.CompilerServices;

    public class FilterConnectionTablesEventArgs
    {
        private DataConnectionBase F5485CSZa4;
        private string Ixs8nXMiD6;
        private bool Kqn8XFSOxE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FilterConnectionTablesEventArgs(DataConnectionBase connection, string tableName)
        {
            this.F5485CSZa4 = connection;
            this.Ixs8nXMiD6 = tableName;
        }

        public DataConnectionBase Connection =>
            this.F5485CSZa4;

        public string TableName =>
            this.Ixs8nXMiD6;

        public bool Skip
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Kqn8XFSOxE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Kqn8XFSOxE = value;
        }
    }
}

