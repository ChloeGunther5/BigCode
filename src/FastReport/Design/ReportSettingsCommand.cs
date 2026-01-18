namespace FastReport.Design
{
    using kO41ugdbE42rFloFTJq;
    using MemXXHJeim9sI0EXOeg;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ReportSettingsCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ReportSettingsCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontChangeReportOptions && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            using (nvNnD8djhwLuM8BjsC2 sc = new nvNnD8djhwLuM8BjsC2(base.avoIFMTCwiT()))
            {
                base.avoIFMTCwiT().ScriptText = base.XIEIFSiCiiU().Script;
                if (sc.ShowDialog() == DialogResult.OK)
                {
                    base.XIEIFSiCiiU().Script = base.avoIFMTCwiT().ScriptText;
                    (base.XIEIFSiCiiU().Plugins.Find("Code") as e2aK0oJvrewt68IdeCL).wYkI4AB3erR();
                    base.CkOIFnZEIld("EditReport");
                }
            }
        }
    }
}

