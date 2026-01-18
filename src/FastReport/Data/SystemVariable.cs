namespace FastReport.Data
{
    using FastReport;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class SystemVariable : Parameter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanContain(Base child) => 
            false;

        [Browsable(false)]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Expression;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Expression = value;
        }

        [Browsable(false)]
        public string Description
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Description;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Description = value;
        }
    }
}

