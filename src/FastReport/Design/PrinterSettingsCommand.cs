namespace FastReport.Design
{
    using cYBSJAJLPSCq0gywuX;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class PrinterSettingsCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PrinterSettingsCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontChangeReportOptions && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            using (rQvc6VF4gaqwG99uMA uma = new rQvc6VF4gaqwG99uMA())
            {
                uma.Report = base.avoIFMTCwiT();
                if (uma.ShowDialog() == DialogResult.OK)
                {
                    base.CkOIFnZEIld("EditPrinter");
                }
            }
        }
    }
}

