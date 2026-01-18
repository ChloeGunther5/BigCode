namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class FormatPainterCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FormatPainterCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            (base.XIEIFSiCiiU() != null) && ((base.XIEIFSiCiiU().zvj2o2lR4KP() != null) && (base.Yq0IFvZJLdX().Count > 0));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            base.Designer.FormatPainter = !base.Designer.FormatPainter;
        }
    }
}

