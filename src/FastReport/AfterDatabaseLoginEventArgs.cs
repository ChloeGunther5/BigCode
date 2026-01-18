namespace FastReport
{
    using System;
    using System.Data.Common;
    using System.Runtime.CompilerServices;

    public class AfterDatabaseLoginEventArgs
    {
        private DbConnection SUuRbVuDLu;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public AfterDatabaseLoginEventArgs(DbConnection connection)
        {
            this.SUuRbVuDLu = connection;
        }

        public DbConnection Connection =>
            this.SUuRbVuDLu;
    }
}

