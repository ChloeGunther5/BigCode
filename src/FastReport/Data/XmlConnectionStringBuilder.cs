namespace FastReport.Data
{
    using System;
    using System.Data.Common;
    using System.Runtime.CompilerServices;

    public class XmlConnectionStringBuilder : DbConnectionStringBuilder
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlConnectionStringBuilder()
        {
            base.ConnectionString = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlConnectionStringBuilder(string connectionString)
        {
            base.ConnectionString = connectionString;
        }

        public string XmlFile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                object obj2;
                return (!this.TryGetValue("XmlFile", out obj2) ? "" : ((string) obj2));
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base["XmlFile"] = value;
        }

        public string XsdFile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                object obj2;
                return (!this.TryGetValue("XsdFile", out obj2) ? "" : ((string) obj2));
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base["XsdFile"] = value;
        }
    }
}

