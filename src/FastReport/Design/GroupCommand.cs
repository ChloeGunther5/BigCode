namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    public class GroupCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal GroupCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            base.iBIIF1EP8MK().Count > 1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            Dictionary<int, int> dictionary = new Dictionary<int, int>();
            ObjectCollection allObjects = base.avoIFMTCwiT().AllObjects;
            foreach (Base base2 in base.Designer.Objects)
            {
                if (base2 is ComponentBase)
                {
                    int groupIndex = (base2 as ComponentBase).GroupIndex;
                    if (!dictionary.ContainsKey(groupIndex))
                    {
                        dictionary.Add(groupIndex, 0);
                    }
                }
            }
            int key = 1;
            while (dictionary.ContainsKey(key))
            {
                key++;
            }
            foreach (Base base3 in base.iBIIF1EP8MK())
            {
                ComponentBase base4 = base3 as ComponentBase;
                if ((base4 != null) && base4.HasFlag(Flags.CanGroup))
                {
                    base4.GroupIndex = key;
                }
            }
        }
    }
}

