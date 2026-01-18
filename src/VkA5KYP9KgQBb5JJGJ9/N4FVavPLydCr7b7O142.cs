namespace VkA5KYP9KgQBb5JJGJ9
{
    using eJqKf7PwL8ctnPVKnQN;
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class N4FVavPLydCr7b7O142 : IComparer<HNlwhnPo16Tpn2E0JQm>
    {
        public SortOrder WUE2TMPVVsk;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public N4FVavPLydCr7b7O142(SortOrder  )
        {
            this.WUE2TMPVVsk =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Compare(HNlwhnPo16Tpn2E0JQm  , HNlwhnPo16Tpn2E0JQm  )
        {
            int num = 0;
            IComparable name =  .SUD2TXDHt2h.Name;
            IComparable comparable2 =  .SUD2TXDHt2h.Name;
            if (name != null)
            {
                num = name.CompareTo(comparable2);
            }
            else if (comparable2 != null)
            {
                num = -1;
            }
            if (this.WUE2TMPVVsk == SortOrder.Descending)
            {
                num = -num;
            }
            return num;
        }
    }
}

