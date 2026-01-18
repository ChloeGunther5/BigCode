namespace FastReport.Design
{
    using d6s1DrHbJD27dn2iZDF;
    using System;
    using System.Runtime.CompilerServices;
    using uAgmdyGsjuS4J1qE4BU;
    using VFrm7NH3fRSC7VZeRUo;

    public class SaveAllCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SaveAllCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled()
        {
            bool flag = base.Designer.MdiMode && (base.Designer.cS027lEHExO().Count > 0);
            if ((base.Designer.cS027lEHExO().Count == 1) && (base.Designer.cS027lEHExO()[0] is Q2V2BbWzEEwbDTIJGhD))
            {
                flag = false;
            }
            return (!base.Restrictions.DontSaveReport && flag);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            foreach (MtnZLNHIyeQj1IO87JF qjiojf in base.Designer.cS027lEHExO())
            {
                if (qjiojf is w33GJAHjonATNbX9poH)
                {
                    (qjiojf as w33GJAHjonATNbX9poH).Ovm2VfUD9FL(false);
                }
            }
        }
    }
}

