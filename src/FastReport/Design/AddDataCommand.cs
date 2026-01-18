namespace FastReport.Design
{
    using FastReport.Data;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using V6Q2xYRocOrReouwCXW;

    public class AddDataCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal AddDataCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontCreateData && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            using (MLLWgjRDW0VQarwgnQK nqk = new MLLWgjRDW0VQarwgnQK(base.avoIFMTCwiT()))
            {
                if ((base.Designer.SelectedObjects.Count == 1) && (base.Designer.SelectedObjects[0] is DataConnectionBase))
                {
                    nqk.Connection = base.Designer.SelectedObjects[0] as DataConnectionBase;
                    nqk.KVIIah3faxD(true);
                    nqk.VisiblePanelIndex = 1;
                }
                if (nqk.ShowDialog() == DialogResult.OK)
                {
                    base.CkOIFnZEIld("EditData");
                }
            }
        }
    }
}

