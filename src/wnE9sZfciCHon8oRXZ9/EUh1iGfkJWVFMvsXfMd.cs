namespace wnE9sZfciCHon8oRXZ9
{
    using gqKJ9Yf4fisGTJ6nJtc;
    using System;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal class EUh1iGfkJWVFMvsXfMd : umfSWof8Mwla1bdnFij
    {
        protected DBgX9KfC6VAX7cXA2ZQ OfeI3APY2d1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EUh1iGfkJWVFMvsXfMd(IntPtr  )
        {
            this.OfeI3APY2d1 = (DBgX9KfC6VAX7cXA2ZQ) Marshal.PtrToStructure( , typeof(DBgX9KfC6VAX7cXA2ZQ));
            this.EOEIGd6Bm23();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EUh1iGfkJWVFMvsXfMd(EUh1iGfkJWVFMvsXfMd  )
        {
            this.OfeI3APY2d1 =  .OfeI3APY2d1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint A42IGrVBt4B() => 
            this.OfeI3APY2d1.fnkI3l9Gj0m;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Ae5I3puxETY() => 
            Marshal.SizeOf(this.OfeI3APY2d1);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual uint CjZjFpmHP4B(IntPtr  , uint  ) => 
            this.elKIG6qmjwP( ,  ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private uint elKIG6qmjwP(IntPtr  , IntPtr  , uint  )
        {
            int length = (int) ((this.OfeI3APY2d1.ObXI35y3Xik + 3) / 4);
            IntPtr source = edHIGQ3eujh( , (int) this.OfeI3APY2d1.ecqI387y6MF);
            IntPtr destination = edHIGQ3eujh( , (int)  );
            if (source != destination)
            {
                int[] numArray = new int[length];
                Marshal.Copy(source, numArray, 0, length);
                Marshal.Copy(numArray, 0, destination, length);
                numArray = null;
                this.OfeI3APY2d1.ecqI387y6MF =  ;
            }
              += (uint) (length * 4);
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EOEIGd6Bm23()
        {
            this.OfeI3APY2d1.eIUI3kKNqwo = H2CIGHJUaNU(this.OfeI3APY2d1.eIUI3kKNqwo);
            this.OfeI3APY2d1.ecqI387y6MF = H2CIGHJUaNU(this.OfeI3APY2d1.ecqI387y6MF);
            this.OfeI3APY2d1.ObXI35y3Xik = H2CIGHJUaNU(this.OfeI3APY2d1.ObXI35y3Xik);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void jMxI3VoONAK(uint  )
        {
            this.OfeI3APY2d1.eIUI3kKNqwo =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint KVfIGJZddQU() => 
            this.OfeI3APY2d1.ObXI35y3Xik;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal IntPtr LUCIGBUAI5b(IntPtr  )
        {
            this.EOEIGd6Bm23();
            Marshal.StructureToPtr(this.OfeI3APY2d1,  , false);
            this.EOEIGd6Bm23();
            return edHIGQ3eujh( , Marshal.SizeOf(this.OfeI3APY2d1));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void nGJjFFTEQWl(IntPtr  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SKdIGzFCkES(uint  )
        {
            this.OfeI3APY2d1.ObXI35y3Xik =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string TXDIGyLJLIG()
        {
            object[] objArray = new object[] { (char) (0xff & this.OfeI3APY2d1.fnkI3l9Gj0m), (char) (0xff & (this.OfeI3APY2d1.fnkI3l9Gj0m >> 8)), (char) (0xff & (this.OfeI3APY2d1.fnkI3l9Gj0m >> 0x10)), (char) (0xff & (this.OfeI3APY2d1.fnkI3l9Gj0m >> 0x18)) };
            return string.Concat(objArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint wIpI3gU5P4u() => 
            this.OfeI3APY2d1.eIUI3kKNqwo;

        public uint offset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OfeI3APY2d1.ecqI387y6MF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OfeI3APY2d1.ecqI387y6MF = value;
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct DBgX9KfC6VAX7cXA2ZQ
        {
            [FieldOffset(0)]
            public uint fnkI3l9Gj0m;
            [FieldOffset(4)]
            public uint eIUI3kKNqwo;
            [FieldOffset(8)]
            public uint ecqI387y6MF;
            [FieldOffset(12)]
            public uint ObXI35y3Xik;
        }
    }
}

