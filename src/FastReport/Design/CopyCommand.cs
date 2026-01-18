namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class CopyCommand : CutCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CopyCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if ((base.XIEIFSiCiiU() != null) && (base.XIEIFSiCiiU().zvj2o2lR4KP() == null))
            {
                base.Designer.Editor.hI4I4k0qn1d();
            }
            else if (base.Enabled)
            {
                base.Designer.Clipboard.LO0IA1n4i2w();
            }
        }
    }
}

