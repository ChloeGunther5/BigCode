namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    public class Barcode39 : LinearBarcodeBase
    {
        private static MRbcSwAKtDDvyXPYVln[] cud2e8PZlNj;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static Barcode39()
        {
            MRbcSwAKtDDvyXPYVln[] vlnArray = new MRbcSwAKtDDvyXPYVln[0x2c];
            vlnArray[0] = new MRbcSwAKtDDvyXPYVln("0", "505160605", 0);
            vlnArray[1] = new MRbcSwAKtDDvyXPYVln("1", "605150506", 1);
            vlnArray[2] = new MRbcSwAKtDDvyXPYVln("2", "506150506", 2);
            vlnArray[3] = new MRbcSwAKtDDvyXPYVln("3", "606150505", 3);
            vlnArray[4] = new MRbcSwAKtDDvyXPYVln("4", "505160506", 4);
            vlnArray[5] = new MRbcSwAKtDDvyXPYVln("5", "605160505", 5);
            vlnArray[6] = new MRbcSwAKtDDvyXPYVln("6", "506160505", 6);
            vlnArray[7] = new MRbcSwAKtDDvyXPYVln("7", "505150606", 7);
            vlnArray[8] = new MRbcSwAKtDDvyXPYVln("8", "605150605", 8);
            vlnArray[9] = new MRbcSwAKtDDvyXPYVln("9", "506150605", 9);
            vlnArray[10] = new MRbcSwAKtDDvyXPYVln("A", "605051506", 10);
            vlnArray[11] = new MRbcSwAKtDDvyXPYVln("B", "506051506", 11);
            vlnArray[12] = new MRbcSwAKtDDvyXPYVln("C", "606051505", 12);
            vlnArray[13] = new MRbcSwAKtDDvyXPYVln("D", "505061506", 13);
            vlnArray[14] = new MRbcSwAKtDDvyXPYVln("E", "605061505", 14);
            vlnArray[15] = new MRbcSwAKtDDvyXPYVln("F", "506061505", 15);
            vlnArray[0x10] = new MRbcSwAKtDDvyXPYVln("G", "505051606", 0x10);
            vlnArray[0x11] = new MRbcSwAKtDDvyXPYVln("H", "605051605", 0x11);
            vlnArray[0x12] = new MRbcSwAKtDDvyXPYVln("I", "506051605", 0x12);
            vlnArray[0x13] = new MRbcSwAKtDDvyXPYVln("J", "505061605", 0x13);
            vlnArray[20] = new MRbcSwAKtDDvyXPYVln("K", "605050516", 20);
            vlnArray[0x15] = new MRbcSwAKtDDvyXPYVln("L", "506050516", 0x15);
            vlnArray[0x16] = new MRbcSwAKtDDvyXPYVln("M", "606050515", 0x16);
            vlnArray[0x17] = new MRbcSwAKtDDvyXPYVln("N", "505060516", 0x17);
            vlnArray[0x18] = new MRbcSwAKtDDvyXPYVln("O", "605060515", 0x18);
            vlnArray[0x19] = new MRbcSwAKtDDvyXPYVln("P", "506060515", 0x19);
            vlnArray[0x1a] = new MRbcSwAKtDDvyXPYVln("Q", "505050616", 0x1a);
            vlnArray[0x1b] = new MRbcSwAKtDDvyXPYVln("R", "605050615", 0x1b);
            vlnArray[0x1c] = new MRbcSwAKtDDvyXPYVln("S", "506050615", 0x1c);
            vlnArray[0x1d] = new MRbcSwAKtDDvyXPYVln("T", "505060615", 0x1d);
            vlnArray[30] = new MRbcSwAKtDDvyXPYVln("U", "615050506", 30);
            vlnArray[0x1f] = new MRbcSwAKtDDvyXPYVln("V", "516050506", 0x1f);
            vlnArray[0x20] = new MRbcSwAKtDDvyXPYVln("W", "616050505", 0x20);
            vlnArray[0x21] = new MRbcSwAKtDDvyXPYVln("X", "515060506", 0x21);
            vlnArray[0x22] = new MRbcSwAKtDDvyXPYVln("Y", "615060505", 0x22);
            vlnArray[0x23] = new MRbcSwAKtDDvyXPYVln("Z", "516060505", 0x23);
            vlnArray[0x24] = new MRbcSwAKtDDvyXPYVln("-", "515050606", 0x24);
            vlnArray[0x25] = new MRbcSwAKtDDvyXPYVln(".", "615050605", 0x25);
            vlnArray[0x26] = new MRbcSwAKtDDvyXPYVln(" ", "516050605", 0x26);
            vlnArray[0x27] = new MRbcSwAKtDDvyXPYVln("*", "515060605", 0);
            vlnArray[40] = new MRbcSwAKtDDvyXPYVln("$", "515151505", 0x27);
            vlnArray[0x29] = new MRbcSwAKtDDvyXPYVln("/", "515150515", 40);
            vlnArray[0x2a] = new MRbcSwAKtDDvyXPYVln("+", "515051515", 0x29);
            vlnArray[0x2b] = new MRbcSwAKtDDvyXPYVln("%", "505151515", 0x2a);
            cud2e8PZlNj = vlnArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Barcode39()
        {
            base.ax28KC29df = 2f;
            base.hxb8ax1IyS = 3f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int JdM2ekVrtIU(string  )
        {
            for (int i = 0; i < cud2e8PZlNj.Length; i++)
            {
                if (  == cud2e8PZlNj[i].Kbk2e57Gkvr)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            int num = 0;
            string str = cud2e8PZlNj[this.JdM2ekVrtIU("*")].osX2enN98Ub + '0';
            foreach (char ch in base.q1Z8Sui38C)
            {
                int index = this.JdM2ekVrtIU(ch.ToString());
                if (index >= 0)
                {
                    str = str + cud2e8PZlNj[index].osX2enN98Ub + '0';
                    num += cud2e8PZlNj[index].lUF2eXIFDTp;
                }
            }
            if (base.CalcCheckSum)
            {
                num = num % 0x2b;
                foreach (MRbcSwAKtDDvyXPYVln vln in cud2e8PZlNj)
                {
                    if (num == vln.lUF2eXIFDTp)
                    {
                        str = str + vln.osX2enN98Ub + '0';
                        break;
                    }
                }
            }
            return (str + cud2e8PZlNj[this.JdM2ekVrtIU("*")].osX2enN98Ub);
        }

        public override bool IsNumeric =>
            false;

        [StructLayout(LayoutKind.Sequential)]
        private struct MRbcSwAKtDDvyXPYVln
        {
            public string Kbk2e57Gkvr;
            public string osX2enN98Ub;
            public short lUF2eXIFDTp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            public MRbcSwAKtDDvyXPYVln(string  , string  , short  )
            {
                this.Kbk2e57Gkvr =  ;
                this.osX2enN98Ub =  ;
                this.lUF2eXIFDTp =  ;
            }
        }
    }
}

