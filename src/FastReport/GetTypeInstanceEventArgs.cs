namespace FastReport
{
    using System;
    using System.Runtime.CompilerServices;

    public class GetTypeInstanceEventArgs
    {
        private System.Type E3kRKJQSE9;
        private object uXZRaZ2Btq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal GetTypeInstanceEventArgs(System.Type type)
        {
            this.E3kRKJQSE9 = type;
        }

        public System.Type Type =>
            this.E3kRKJQSE9;

        public object Instance
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uXZRaZ2Btq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uXZRaZ2Btq = value;
        }
    }
}

