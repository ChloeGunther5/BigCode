namespace xsnpIQJ8rmKZhSCepyG
{
    using FastReport;
    using FastReport.Matrix;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class gpd0YrJgbu7ydaXbVro : MatrixDescriptor
    {
        private gpd0YrJgbu7ydaXbVro yLXILaO6dHo;
        private List<gpd0YrJgbu7ydaXbVro> ieFILm0tkUp;
        private object mByIL0ggViI;
        private int KkbILPCCZKJ;
        private bool wtrILHghZGZ;
        private int eUuILxADTu5;
        private bool JAWILfY009w;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public gpd0YrJgbu7ydaXbVro(gpd0YrJgbu7ydaXbVro  )
        {
            this.yLXILaO6dHo =  ;
            this.ieFILm0tkUp = new List<gpd0YrJgbu7ydaXbVro>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void aMRILNmgB0D()
        {
            this.vcfILtmNqTO().Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int CZFILhpBT1c() => 
            this.eUuILxADTu5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public List<gpd0YrJgbu7ydaXbVro> DU8ILTqr5ao()
        {
            List<gpd0YrJgbu7ydaXbVro> list = new List<gpd0YrJgbu7ydaXbVro>();
            this.vpwILLLUCsd(list);
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void H9yILFrsajB(int  )
        {
            this.eUuILxADTu5 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool iNDILWe8Kme() => 
            this.wtrILHghZGZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void m8RILe0Qid5(bool  )
        {
            this.wtrILHghZGZ =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int oy1ILvd2LYO(object  , SortOrder  )
        {
            if (this.vcfILtmNqTO().Count == 0)
            {
                return -1;
            }
            if (  != SortOrder.None)
            {
                gpd0YrJgbu7ydaXbVro item = new gpd0YrJgbu7ydaXbVro(null) {
                    Value =  
                };
                return this.vcfILtmNqTO().BinarySearch(item, new gDrbp2Jkc0ndLgyCs20( ));
            }
            for (int i = 0; i < this.vcfILtmNqTO().Count; i++)
            {
                IComparable comparable = this.vcfILtmNqTO()[i].Value as IComparable;
                int num2 = 0;
                if (comparable != null)
                {
                    num2 = comparable.CompareTo( );
                }
                else if (  != null)
                {
                    num2 = -1;
                }
                if (num2 == 0)
                {
                    return i;
                }
            }
            return ~this.vcfILtmNqTO().Count;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UIhILUyVxdt(int  )
        {
            this.KkbILPCCZKJ =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public List<gpd0YrJgbu7ydaXbVro> vcfILtmNqTO() => 
            this.ieFILm0tkUp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vpwILLLUCsd(List<gpd0YrJgbu7ydaXbVro> MK3UHRJ4ux56fRWRd0F)
        {
            if (this.vcfILtmNqTO().Count == 0)
            {
                MK3UHRJ4ux56fRWRd0F.Add(this);
            }
            else
            {
                foreach (gpd0YrJgbu7ydaXbVro vro in this.vcfILtmNqTO())
                {
                    vro.vpwILLLUCsd(MK3UHRJ4ux56fRWRd0F);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int WH7ILGPJRlO()
        {
            List<gpd0YrJgbu7ydaXbVro> list = new List<gpd0YrJgbu7ydaXbVro>();
            this.vpwILLLUCsd(list);
            return list.Count;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int zwfILECSkRn() => 
            this.KkbILPCCZKJ;

        public gpd0YrJgbu7ydaXbVro Parent =>
            this.yLXILaO6dHo;

        public object Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mByIL0ggViI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mByIL0ggViI = value;
        }

        public object[] Values
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                gpd0YrJgbu7ydaXbVro parent;
                int num = 0;
                for (parent = this; parent.Parent != null; parent = parent.Parent)
                {
                    num++;
                }
                object[] objArray = new object[num];
                parent = this;
                int index = num - 1;
                while (parent.Parent != null)
                {
                    objArray[index] = parent.Value;
                    index--;
                    parent = parent.Parent;
                }
                return objArray;
            }
        }

        public bool PageBreak
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JAWILfY009w;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JAWILfY009w = value;
        }

        private class gDrbp2Jkc0ndLgyCs20 : IComparer<gpd0YrJgbu7ydaXbVro>
        {
            private SortOrder aaKILQulFTe;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public gDrbp2Jkc0ndLgyCs20(SortOrder  )
            {
                this.aaKILQulFTe =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public int Compare(gpd0YrJgbu7ydaXbVro  , gpd0YrJgbu7ydaXbVro  )
            {
                int num = 0;
                IComparable comparable =  .Value as IComparable;
                IComparable comparable2 =  .Value as IComparable;
                if (comparable != null)
                {
                    num = comparable.CompareTo(comparable2);
                }
                else if (comparable2 != null)
                {
                    num = -1;
                }
                if (this.aaKILQulFTe == SortOrder.Descending)
                {
                    num = -num;
                }
                return num;
            }
        }
    }
}

