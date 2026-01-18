namespace FastReport.Utils
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class SRCategory : CategoryAttribute
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public SRCategory(string value) : base(value)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetLocalizedString(string value) => 
            Res.TryGet("Properties,Categories," + value);
    }
}

