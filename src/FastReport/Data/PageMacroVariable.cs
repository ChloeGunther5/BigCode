namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class PageMacroVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PageMacroVariable()
        {
            this.Name = "Page#";
            base.DataType = typeof(int);
        }

        public override object Value =>
            "[PAGE#]";
    }
}

