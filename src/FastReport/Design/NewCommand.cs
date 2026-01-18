namespace FastReport.Design
{
    using HaRwFAwf5pQ0oj4eV6;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class NewCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal NewCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontCreateReport && (base.Designer.MdiMode || !ReferenceEquals(base.XIEIFSiCiiU(), null));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            using (B1F4JioLO3aspqGBKP qgbkp = new B1F4JioLO3aspqGBKP(base.Designer))
            {
                if (qgbkp.ShowDialog() == DialogResult.OK)
                {
                    qgbkp.MqQVcMIeRX().Run(base.Designer);
                }
            }
        }
    }
}

