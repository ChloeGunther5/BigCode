namespace FastReport
{
    using FastReport.Data;
    using System;
    using System.Runtime.CompilerServices;

    public class GetPropertyKindEventArgs
    {
        private string EyfRFD04vB;
        private Type N22RD3o6Ud;
        private FastReport.Data.PropertyKind GlfRqIXfUc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal GetPropertyKindEventArgs(string propertyName, Type propertyType, FastReport.Data.PropertyKind propertyKind)
        {
            this.EyfRFD04vB = propertyName;
            this.N22RD3o6Ud = propertyType;
            this.GlfRqIXfUc = propertyKind;
        }

        public string PropertyName =>
            this.EyfRFD04vB;

        public Type PropertyType =>
            this.N22RD3o6Ud;

        public FastReport.Data.PropertyKind PropertyKind
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GlfRqIXfUc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.GlfRqIXfUc = value;
        }
    }
}

