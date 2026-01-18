namespace NS4Z51dQOYwCL8PFr0W
{
    using System;
    using System.Runtime.CompilerServices;
    using TUdOu4FxiYJaQeJMUOb;

    internal sealed class ALxjdndB4L61wG9jUKF
    {
        public static readonly ALxjdndB4L61wG9jUKF aFKbg5CXsC = new ALxjdndB4L61wG9jUKF(0x11d);
        private int[] uyVbVYJ1aT = new int[0x100];
        private int[] wP9boqXZR0 = new int[0x100];
        private HfZlFPFsQRgOhtqnQOt tF8bpJkFKG;
        private HfZlFPFsQRgOhtqnQOt dYLbY7YnnL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ALxjdndB4L61wG9jUKF(int  )
        {
            int num = 1;
            for (int i = 0; i < 0x100; i++)
            {
                this.uyVbVYJ1aT[i] = num;
                num = num << 1;
                if (num >= 0x100)
                {
                    num ^=  ;
                }
            }
            for (int j = 0; j < 0xff; j++)
            {
                this.wP9boqXZR0[this.uyVbVYJ1aT[j]] = j;
            }
            this.tF8bpJkFKG = new HfZlFPFsQRgOhtqnQOt(this, new int[1]);
            this.dYLbY7YnnL = new HfZlFPFsQRgOhtqnQOt(this, new int[] { 1 });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int ByEeuw0KKk(int  ) => 
            this.uyVbVYJ1aT[ ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt GhkeB7e5AZ(int  , int  )
        {
            if (  < 0)
            {
                throw new ArgumentException();
            }
            if (  == 0)
            {
                return this.tF8bpJkFKG;
            }
            return new HfZlFPFsQRgOhtqnQOt(this, new int[] {   });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt hRdezG5mJa() => 
            this.tF8bpJkFKG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt HULb2Gh0US() => 
            this.dYLbY7YnnL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int OcuerQfw8V(int  )
        {
            if (  == 0)
            {
                throw new ArgumentException();
            }
            return this.wP9boqXZR0[ ];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int rQOeJvuKur(int  , int  ) => 
            ((  == 0) || (  == 0)) ? 0 : ((  != 1) ? ((  != 1) ? this.uyVbVYJ1aT[(this.wP9boqXZR0[ ] + this.wP9boqXZR0[ ]) % 0xff] :  ) :  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int s43ecrPaZM(int  )
        {
            if (  == 0)
            {
                throw new ArithmeticException();
            }
            return this.uyVbVYJ1aT[0xff - this.wP9boqXZR0[ ]];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static int SiceyVK0sD(int  , int  ) => 
              ^  ;
    }
}

