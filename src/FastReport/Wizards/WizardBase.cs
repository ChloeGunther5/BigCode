namespace FastReport.Wizards
{
    using FastReport.Design;
    using System;
    using System.Runtime.CompilerServices;

    public abstract class WizardBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected WizardBase()
        {
        }

        public abstract bool Run(Designer designer);
    }
}

