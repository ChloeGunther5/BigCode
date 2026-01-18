namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using VWldvE6htBPpRHPEMXD;

    public class OptionsCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal OptionsCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            using (QoXOrY6Y7Z5rmNuiCFu fu = new QoXOrY6Y7Z5rmNuiCFu(base.Designer))
            {
                if (fu.ShowDialog() == DialogResult.OK)
                {
                    base.Designer.UpdatePlugins(null);
                }
            }
        }
    }
}

