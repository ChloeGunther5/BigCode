namespace igZFKvHcqSOEotT6F5C
{
    using FastReport.Utils;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;

    internal class ScA6HYHklXS8ELFBE9m
    {
        private uint FJe2llvN9Zw = 0x4034b50;
        private ushort yIw2lkUSAdI = 20;
        private ushort B252l8blhuh = 0;
        private ushort DiE2l58Ig6T = 0;
        private uint PS82ln95s5l = 0;
        private uint DMb2lXsHp4o = 0;
        private uint Lmd2lMPmAqg = 0;
        private uint Thh2liAs46v = 0;
        private string pU82lS3eOmy = "";
        private string nRb2l7OCTiW = "";
        private ushort v242l44p0q4 = 0;
        private ushort qHW2l1cY4sU = 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ushort axj2ADh2Js4() => 
            this.B252l8blhuh;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void aYC2Arw02IR(uint  )
        {
            this.Thh2liAs46v =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void C6x2ABDf1Cu(uint  )
        {
            this.Lmd2lMPmAqg =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void co42AHjNV0U(uint  )
        {
            this.DMb2lXsHp4o =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void HCK2Aqp3AqV(ushort  )
        {
            this.B252l8blhuh =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ushort HNa2Aaf3ImY() => 
            this.DiE2l58Ig6T;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint hNI2AbcC03B() => 
            this.FJe2llvN9Zw;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void i7T2AmFJm71(ushort  )
        {
            this.DiE2l58Ig6T =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void iNs2lIXQL40(ushort  )
        {
            this.qHW2l1cY4sU =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint lii2APINi6l() => 
            this.DMb2lXsHp4o;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string NJO2lpU2Mm8() => 
            this.pU82lS3eOmy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint NZU2A6AXsBq() => 
            this.Lmd2lMPmAqg;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint o9y2AfqNlHA() => 
            this.PS82ln95s5l;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PaX2lYrYumq(string  )
        {
            this.pU82lS3eOmy =  ;
            this.qHW2l1cY4sU = (ushort)  .Length;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uint pm02Aul6pER() => 
            this.Thh2liAs46v;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rLa2AQahPRx(uint  )
        {
            this.PS82ln95s5l =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ushort tEW2AJs5VQJ() => 
            this.v242l44p0q4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UKr2AeK6cSc(Stream  )
        {
             .Write(BitConverter.GetBytes(this.FJe2llvN9Zw), 0, 4);
             .Write(BitConverter.GetBytes(this.yIw2lkUSAdI), 0, 2);
             .Write(BitConverter.GetBytes(this.B252l8blhuh), 0, 2);
             .Write(BitConverter.GetBytes(this.DiE2l58Ig6T), 0, 2);
             .Write(BitConverter.GetBytes(this.DMb2lXsHp4o), 0, 4);
             .Write(BitConverter.GetBytes(this.PS82ln95s5l), 0, 4);
             .Write(BitConverter.GetBytes(this.Lmd2lMPmAqg), 0, 4);
             .Write(BitConverter.GetBytes(this.Thh2liAs46v), 0, 4);
             .Write(BitConverter.GetBytes(this.v242l44p0q4), 0, 2);
             .Write(BitConverter.GetBytes(this.qHW2l1cY4sU), 0, 2);
            if (this.v242l44p0q4 > 0)
            {
                 .Write(Converter.StringToByteArray(this.nRb2l7OCTiW), 0, this.v242l44p0q4);
            }
            if (this.qHW2l1cY4sU > 0)
            {
                 .Write(Converter.StringToByteArray(this.pU82lS3eOmy), 0, this.qHW2l1cY4sU);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void XtH2AzsZVt0(ushort  )
        {
            this.v242l44p0q4 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ushort yWt2l2NnSp3() => 
            this.qHW2l1cY4sU;

        public ushort Version
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yIw2lkUSAdI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yIw2lkUSAdI = value;
        }

        public string FileName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nRb2l7OCTiW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.nRb2l7OCTiW = value.Replace('\\', '/');
                this.v242l44p0q4 = (ushort) value.Length;
            }
        }
    }
}

