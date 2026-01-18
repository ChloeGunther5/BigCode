namespace FastReport.Design
{
    using FastReport;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.Collections;
    using System.Runtime.CompilerServices;

    public class DeleteCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DeleteCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled()
        {
            bool flag = base.iBIIF1EP8MK().Count > 0;
            if (flag && ((base.iBIIF1EP8MK().Count == 1) && (!base.iBIIF1EP8MK()[0].HasFlag(Flags.CanDelete) || base.iBIIF1EP8MK()[0].HasRestriction(Restrictions.DontDelete))))
            {
                flag = false;
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if (!base.iBIIF1EP8MK().IsPageSelected && !base.iBIIF1EP8MK().IsReportSelected)
            {
                using (IEnumerator enumerator = base.iBIIF1EP8MK().GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        Base current = (Base) enumerator.Current;
                        if (current.HasFlag(Flags.CanDelete) && !current.HasRestriction(Restrictions.DontDelete))
                        {
                            if (!current.IsAncestor)
                            {
                                current.Delete();
                                continue;
                            }
                            Dyta3Wx934djXSeCRgt.trRSE409WX(string.Format(Res.Get("Messages,DeleteAncestor"), current.Name));
                            return;
                        }
                    }
                }
                base.CkOIFnZEIld("Delete");
            }
        }
    }
}

