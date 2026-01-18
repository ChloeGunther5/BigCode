namespace FastReport.Design
{
    using NAUuupxiLAlwhTJUTdm;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ReportStylesCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ReportStylesCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontChangeReportOptions && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if (base.avoIFMTCwiT() != null)
            {
                using (OEYODuxUbGVtID3FmFb fb = new OEYODuxUbGVtID3FmFb(base.avoIFMTCwiT()))
                {
                    if (fb.ShowDialog() == DialogResult.OK)
                    {
                        base.CkOIFnZEIld("ChangeReport");
                    }
                }
            }
        }
    }
}

