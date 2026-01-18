namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class EditCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal EditCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            (base.iBIIF1EP8MK().Count == 1) && (base.iBIIF1EP8MK()[0] is IHasEditor);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if (!base.iBIIF1EP8MK()[0].HasRestriction(Restrictions.DontEdit) && (base.iBIIF1EP8MK()[0] as IHasEditor).InvokeEditor())
            {
                base.CkOIFnZEIld("EditObject");
            }
        }
    }
}

