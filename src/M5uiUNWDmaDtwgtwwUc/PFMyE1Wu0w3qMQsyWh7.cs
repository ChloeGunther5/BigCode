namespace M5uiUNWDmaDtwgtwwUc
{
    using FastReport;
    using FastReport.Preview;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class PFMyE1Wu0w3qMQsyWh7 : IDisposable
    {
        private List<ls4LfrWoRBH7uPEtxLo> yGuIQsrOtTL;
        private PreparedPages yASIQtbAHwp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PFMyE1Wu0w3qMQsyWh7(PreparedPages  )
        {
            this.yASIQtbAHwp =  ;
            this.yGuIQsrOtTL = new List<ls4LfrWoRBH7uPEtxLo>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void dDZIQLCu8Hn(int  )
        {
            int num = this.FL2IQOop6VH( );
            if (num != -1)
            {
                this.GbjIQvvbTAZ(num);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.e7UIQToG4Wg();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void e7UIQToG4Wg()
        {
            while (this.yGuIQsrOtTL.Count > 0)
            {
                this.GbjIQvvbTAZ(0);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int FL2IQOop6VH(int  )
        {
            for (int i = 0; i < this.yGuIQsrOtTL.Count; i++)
            {
                if (this.yGuIQsrOtTL[i].S6rIQR65xSt ==  )
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GbjIQvvbTAZ(int  )
        {
            ls4LfrWoRBH7uPEtxLo lo = this.yGuIQsrOtTL[ ];
            this.yGuIQsrOtTL.RemoveAt( );
            lo.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportPage nhCIQN5u00R(int  )
        {
            int index = this.FL2IQOop6VH( );
            if (index != -1)
            {
                ls4LfrWoRBH7uPEtxLo item = this.yGuIQsrOtTL[index];
                this.yGuIQsrOtTL.RemoveAt(index);
                this.yGuIQsrOtTL.Insert(0, item);
                return item.Q7HIQCYp37v;
            }
            ReportPage page = this.yASIQtbAHwp.GetPage( );
            this.yGuIQsrOtTL.Insert(0, new ls4LfrWoRBH7uPEtxLo( , page));
            while (this.yGuIQsrOtTL.Count > Config.PreviewSettings.PagesInCache)
            {
                this.GbjIQvvbTAZ(this.yGuIQsrOtTL.Count - 1);
            }
            return page;
        }

        private class ls4LfrWoRBH7uPEtxLo : IDisposable
        {
            public int S6rIQR65xSt;
            public ReportPage Q7HIQCYp37v;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ls4LfrWoRBH7uPEtxLo(int  , ReportPage  )
            {
                this.S6rIQR65xSt =  ;
                this.Q7HIQCYp37v =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void Dispose()
            {
                this.Q7HIQCYp37v.Dispose();
            }
        }
    }
}

