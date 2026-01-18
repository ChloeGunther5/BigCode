namespace K7InQgxvdFXCP8FAQHK
{
    using hjbocp0HROY9H1SJ8eM;
    using System;
    using System.Runtime.CompilerServices;

    internal sealed class j9qgRNx7mPV5J4bsnr5
    {
        public static readonly j9qgRNx7mPV5J4bsnr5 Y5ii7oNywv = new j9qgRNx7mPV5J4bsnr5(new int[3], 0, "TERMINATOR");
        public static readonly j9qgRNx7mPV5J4bsnr5 A7ui4lDVfv;
        public static readonly j9qgRNx7mPV5J4bsnr5 T1Yi1619XP;
        public static readonly j9qgRNx7mPV5J4bsnr5 qTViOLwpk2;
        public static readonly j9qgRNx7mPV5J4bsnr5 thsivU7yBL;
        public static readonly j9qgRNx7mPV5J4bsnr5 vDTiNkZje9;
        public static readonly j9qgRNx7mPV5J4bsnr5 w30iLd18y8;
        public static readonly j9qgRNx7mPV5J4bsnr5 M0piTCGI3V;
        public static readonly j9qgRNx7mPV5J4bsnr5 qGkishcFtk;
        private int[] Lc3itUKHNl;
        private int VOmiRMvpW4;
        private string nfniC7rKQK;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static j9qgRNx7mPV5J4bsnr5()
        {
            int[] numArray1 = new int[] { 10, 12, 14 };
            A7ui4lDVfv = new j9qgRNx7mPV5J4bsnr5(numArray1, 1, "NUMERIC");
            int[] numArray3 = new int[] { 9, 11, 13 };
            T1Yi1619XP = new j9qgRNx7mPV5J4bsnr5(numArray3, 2, "ALPHANUMERIC");
            qTViOLwpk2 = new j9qgRNx7mPV5J4bsnr5(new int[3], 3, "STRUCTURED_APPEND");
            int[] numArray4 = new int[] { 8, 0x10, 0x10 };
            thsivU7yBL = new j9qgRNx7mPV5J4bsnr5(numArray4, 4, "BYTE");
            vDTiNkZje9 = new j9qgRNx7mPV5J4bsnr5(null, 7, "ECI");
            int[] numArray5 = new int[] { 8, 10, 12 };
            w30iLd18y8 = new j9qgRNx7mPV5J4bsnr5(numArray5, 8, "KANJI");
            M0piTCGI3V = new j9qgRNx7mPV5J4bsnr5(null, 5, "FNC1_FIRST_POSITION");
            qGkishcFtk = new j9qgRNx7mPV5J4bsnr5(null, 9, "FNC1_SECOND_POSITION");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private j9qgRNx7mPV5J4bsnr5(int[]  , int  , string  )
        {
            this.Lc3itUKHNl =  ;
            this.VOmiRMvpW4 =  ;
            this.nfniC7rKQK =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int MYuiMCuIy0() => 
            this.VOmiRMvpW4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int WdRiX7pIIE(M4cPiL0db6d99kEwEF7  )
        {
            if (this.Lc3itUKHNl == null)
            {
                throw new ArgumentException("Character count doesn't apply to this mode");
            }
            int num =  .GNL2xi8dm90();
            int index = (num > 9) ? ((num > 0x1a) ? 2 : 1) : 0;
            return this.Lc3itUKHNl[index];
        }

        public string Name =>
            this.nfniC7rKQK;
    }
}

