namespace FastReport.Design
{
    using G2FHpoRBeQvbtt6JGa7;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ChooseDataCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ChooseDataCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontEditData && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            using (nq3v7wRewuxU319AOGK xuaogk = new nq3v7wRewuxU319AOGK(base.avoIFMTCwiT()))
            {
                if (xuaogk.ShowDialog() == DialogResult.OK)
                {
                    base.CkOIFnZEIld("SelectData");
                }
            }
        }
    }
}

