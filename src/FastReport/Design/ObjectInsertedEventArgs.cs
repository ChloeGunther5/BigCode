namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class ObjectInsertedEventArgs
    {
        private Base opXkryykEn;
        private InsertFrom VtikcBqaDy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ObjectInsertedEventArgs(Base obj, InsertFrom source)
        {
            this.opXkryykEn = obj;
            this.VtikcBqaDy = source;
        }

        public Base Object =>
            this.opXkryykEn;

        public InsertFrom InsertSource =>
            this.VtikcBqaDy;
    }
}

