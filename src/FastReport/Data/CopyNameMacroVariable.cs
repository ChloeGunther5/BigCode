namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class CopyNameMacroVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CopyNameMacroVariable()
        {
            this.Name = "CopyName#";
            base.DataType = typeof(string);
        }

        public override object Value =>
            "[COPYNAME#]";
    }
}

