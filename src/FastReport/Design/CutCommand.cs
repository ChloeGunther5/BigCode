namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class CutCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CutCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled()
        {
            if ((base.XIEIFSiCiiU() != null) && (base.XIEIFSiCiiU().zvj2o2lR4KP() == null))
            {
                return true;
            }
            bool flag = ((base.XIEIFSiCiiU() != null) && (base.XIEIFSiCiiU().zvj2o2lR4KP() != null)) && (base.iBIIF1EP8MK().Count > 0);
            if (flag)
            {
                flag = false;
                foreach (Base base2 in base.iBIIF1EP8MK())
                {
                    if (base2.HasFlag(Flags.CanCopy))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if ((base.XIEIFSiCiiU() != null) && (base.XIEIFSiCiiU().zvj2o2lR4KP() == null))
            {
                base.Designer.Editor.EVhI48lqKTa();
            }
            else if (base.Enabled)
            {
                base.Designer.Clipboard.cUIIA4Pd1oA();
            }
        }
    }
}

