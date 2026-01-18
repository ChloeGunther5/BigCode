namespace FastReport.Design
{
    using FastReport.Data;
    using System;
    using System.Runtime.CompilerServices;

    public class CustomQueryBuilderEventArgs
    {
        private DataConnectionBase y2W8MncrDF;
        private string l5H8i4IR0T;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CustomQueryBuilderEventArgs(DataConnectionBase connection, string sql)
        {
            this.y2W8MncrDF = connection;
            this.l5H8i4IR0T = sql;
        }

        public DataConnectionBase Connection =>
            this.y2W8MncrDF;

        public string SQL
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.l5H8i4IR0T;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.l5H8i4IR0T = value;
        }
    }
}

