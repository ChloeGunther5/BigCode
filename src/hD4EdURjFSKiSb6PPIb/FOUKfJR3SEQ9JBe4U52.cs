namespace hD4EdURjFSKiSb6PPIb
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class FOUKfJR3SEQ9JBe4U52
    {
        private Point vLHImxVsZJ2;
        private int xbqImfY6bXU;
        private int a0EImQLn2lR;
        public int cqmImd6CFjn = 10;
        public int eXZIm6R3FvJ = 10;
        public int POCImBgv8Qd = 100;
        public int z13ImybovVm = 100;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FOUKfJR3SEQ9JBe4U52(int  , int  )
        {
            this.vLHImxVsZJ2.X =   - this.cqmImd6CFjn;
            this.vLHImxVsZJ2.Y =   - this.eXZIm6R3FvJ;
            this.xbqImfY6bXU =  ;
            this.a0EImQLn2lR =  ;
        }

        public Point Next
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                Point* pointPtr1 = &this.vLHImxVsZJ2;
                pointPtr1.Y += this.eXZIm6R3FvJ;
                Point* pointPtr2 = &this.vLHImxVsZJ2;
                pointPtr2.X += this.cqmImd6CFjn;
                if (this.vLHImxVsZJ2.X > this.POCImBgv8Qd)
                {
                    this.vLHImxVsZJ2.X = this.xbqImfY6bXU;
                }
                if (this.vLHImxVsZJ2.Y > this.z13ImybovVm)
                {
                    this.vLHImxVsZJ2.Y = this.a0EImQLn2lR;
                }
                return this.vLHImxVsZJ2;
            }
        }
    }
}

