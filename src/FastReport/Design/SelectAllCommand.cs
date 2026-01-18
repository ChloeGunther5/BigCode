namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class SelectAllCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SelectAllCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            (base.XIEIFSiCiiU() != null) && !ReferenceEquals(base.XIEIFSiCiiU().zvj2o2lR4KP(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if (base.XIEIFSiCiiU() != null)
            {
                base.XIEIFSiCiiU().JoW2oV4eio0().SelectAll();
            }
        }
    }
}

