namespace esgUWPH4EWvqb9KnZds
{
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;

    internal class M6mLkVH86y66tomZfSh
    {
        private string IV32A9odqMY;
        private System.IO.Stream vyD2AG5WbmK;
        private bool cuG2A3R93sJ;
        private uint st92AWvtC9k;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public M6mLkVH86y66tomZfSh()
        {
            this.vyD2AG5WbmK = new MemoryStream();
            this.st92AWvtC9k = this.HDj2Av9DBAa(DateTime.Now);
            this.cuG2A3R93sJ = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public M6mLkVH86y66tomZfSh(string  )
        {
            this.IV32A9odqMY =  ;
            this.st92AWvtC9k = this.HDj2Av9DBAa(File.GetLastWriteTime( ));
            this.cuG2A3R93sJ = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public M6mLkVH86y66tomZfSh(string  , System.IO.Stream  )
        {
            this.vyD2AG5WbmK =  ;
            this.IV32A9odqMY =  ;
            this.st92AWvtC9k = this.HDj2Av9DBAa(DateTime.Now);
            this.cuG2A3R93sJ = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private uint HDj2Av9DBAa(DateTime  ) => 
            (uint) (((((((( .Year - 0x7bc) & 0x7f) << 0x19) | (( .Month & 15) << 0x15)) | (( .Day & 0x1f) << 0x10)) | (( .Hour & 0x1f) << 11)) | (( .Minute & 0x3f) << 5)) | ( .Second >> 1));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void IHF2AE8twsY(uint  )
        {
            this.st92AWvtC9k =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint Pxw2AjEsP93() => 
            this.st92AWvtC9k;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RKR2ANGfdVy()
        {
            if (this.vyD2AG5WbmK != null)
            {
                this.vyD2AG5WbmK.Dispose();
                this.vyD2AG5WbmK = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rrL2AR5tUkh(bool  )
        {
            this.cuG2A3R93sJ =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool UFS2AtX8s89() => 
            this.cuG2A3R93sJ;

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IV32A9odqMY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IV32A9odqMY = value;
        }

        public System.IO.Stream Stream =>
            this.vyD2AG5WbmK;
    }
}

