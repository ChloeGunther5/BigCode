namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class PasteCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PasteCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            ((base.XIEIFSiCiiU() == null) || (base.XIEIFSiCiiU().zvj2o2lR4KP() != null)) ? ((base.XIEIFSiCiiU() != null) && ((base.XIEIFSiCiiU().zvj2o2lR4KP() != null) && base.Designer.Clipboard.m2fIAvelRPs())) : true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if ((base.XIEIFSiCiiU() != null) && (base.XIEIFSiCiiU().zvj2o2lR4KP() == null))
            {
                base.Designer.Editor.xYOI450AUBc();
            }
            else
            {
                base.Designer.Clipboard.iPQIAOEHu7K();
            }
        }
    }
}

