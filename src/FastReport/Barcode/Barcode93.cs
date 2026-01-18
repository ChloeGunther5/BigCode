namespace FastReport.Barcode
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    public class Barcode93 : LinearBarcodeBase
    {
        private static KsyUeCCPKZS7u5OEK6[] k5R8fk9C10;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static Barcode93()
        {
            KsyUeCCPKZS7u5OEK6[] eccpkzsuoekArray = new KsyUeCCPKZS7u5OEK6[0x2f];
            eccpkzsuoekArray[0] = new KsyUeCCPKZS7u5OEK6("0", "131112");
            eccpkzsuoekArray[1] = new KsyUeCCPKZS7u5OEK6("1", "111213");
            eccpkzsuoekArray[2] = new KsyUeCCPKZS7u5OEK6("2", "111312");
            eccpkzsuoekArray[3] = new KsyUeCCPKZS7u5OEK6("3", "111411");
            eccpkzsuoekArray[4] = new KsyUeCCPKZS7u5OEK6("4", "121113");
            eccpkzsuoekArray[5] = new KsyUeCCPKZS7u5OEK6("5", "121212");
            eccpkzsuoekArray[6] = new KsyUeCCPKZS7u5OEK6("6", "121311");
            eccpkzsuoekArray[7] = new KsyUeCCPKZS7u5OEK6("7", "111114");
            eccpkzsuoekArray[8] = new KsyUeCCPKZS7u5OEK6("8", "131211");
            eccpkzsuoekArray[9] = new KsyUeCCPKZS7u5OEK6("9", "141111");
            eccpkzsuoekArray[10] = new KsyUeCCPKZS7u5OEK6("A", "211113");
            eccpkzsuoekArray[11] = new KsyUeCCPKZS7u5OEK6("B", "211212");
            eccpkzsuoekArray[12] = new KsyUeCCPKZS7u5OEK6("C", "211311");
            eccpkzsuoekArray[13] = new KsyUeCCPKZS7u5OEK6("D", "221112");
            eccpkzsuoekArray[14] = new KsyUeCCPKZS7u5OEK6("E", "221211");
            eccpkzsuoekArray[15] = new KsyUeCCPKZS7u5OEK6("F", "231111");
            eccpkzsuoekArray[0x10] = new KsyUeCCPKZS7u5OEK6("G", "112113");
            eccpkzsuoekArray[0x11] = new KsyUeCCPKZS7u5OEK6("H", "112212");
            eccpkzsuoekArray[0x12] = new KsyUeCCPKZS7u5OEK6("I", "112311");
            eccpkzsuoekArray[0x13] = new KsyUeCCPKZS7u5OEK6("J", "122112");
            eccpkzsuoekArray[20] = new KsyUeCCPKZS7u5OEK6("K", "132111");
            eccpkzsuoekArray[0x15] = new KsyUeCCPKZS7u5OEK6("L", "111123");
            eccpkzsuoekArray[0x16] = new KsyUeCCPKZS7u5OEK6("M", "111222");
            eccpkzsuoekArray[0x17] = new KsyUeCCPKZS7u5OEK6("N", "111321");
            eccpkzsuoekArray[0x18] = new KsyUeCCPKZS7u5OEK6("O", "121122");
            eccpkzsuoekArray[0x19] = new KsyUeCCPKZS7u5OEK6("P", "131121");
            eccpkzsuoekArray[0x1a] = new KsyUeCCPKZS7u5OEK6("Q", "212112");
            eccpkzsuoekArray[0x1b] = new KsyUeCCPKZS7u5OEK6("R", "212211");
            eccpkzsuoekArray[0x1c] = new KsyUeCCPKZS7u5OEK6("S", "211122");
            eccpkzsuoekArray[0x1d] = new KsyUeCCPKZS7u5OEK6("T", "211221");
            eccpkzsuoekArray[30] = new KsyUeCCPKZS7u5OEK6("U", "221121");
            eccpkzsuoekArray[0x1f] = new KsyUeCCPKZS7u5OEK6("V", "222111");
            eccpkzsuoekArray[0x20] = new KsyUeCCPKZS7u5OEK6("W", "112122");
            eccpkzsuoekArray[0x21] = new KsyUeCCPKZS7u5OEK6("X", "112221");
            eccpkzsuoekArray[0x22] = new KsyUeCCPKZS7u5OEK6("Y", "122121");
            eccpkzsuoekArray[0x23] = new KsyUeCCPKZS7u5OEK6("Z", "123111");
            eccpkzsuoekArray[0x24] = new KsyUeCCPKZS7u5OEK6("-", "121131");
            eccpkzsuoekArray[0x25] = new KsyUeCCPKZS7u5OEK6(".", "311112");
            eccpkzsuoekArray[0x26] = new KsyUeCCPKZS7u5OEK6(" ", "311211");
            eccpkzsuoekArray[0x27] = new KsyUeCCPKZS7u5OEK6("$", "321111");
            eccpkzsuoekArray[40] = new KsyUeCCPKZS7u5OEK6("/", "112131");
            eccpkzsuoekArray[0x29] = new KsyUeCCPKZS7u5OEK6("+", "113121");
            eccpkzsuoekArray[0x2a] = new KsyUeCCPKZS7u5OEK6("%", "211131");
            eccpkzsuoekArray[0x2b] = new KsyUeCCPKZS7u5OEK6("[", "121221");
            eccpkzsuoekArray[0x2c] = new KsyUeCCPKZS7u5OEK6("]", "312111");
            eccpkzsuoekArray[0x2d] = new KsyUeCCPKZS7u5OEK6("{", "311121");
            eccpkzsuoekArray[0x2e] = new KsyUeCCPKZS7u5OEK6("}", "122211");
            k5R8fk9C10 = eccpkzsuoekArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int uKZ8xU59h4(string  )
        {
            for (int i = 0; i < k5R8fk9C10.Length; i++)
            {
                if (  == k5R8fk9C10[i].unr8duduI6)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            string str = "111141";
            foreach (char ch in base.q1Z8Sui38C)
            {
                int index = this.uKZ8xU59h4(ch.ToString());
                if (index < 0)
                {
                    throw new Exception(Res.Get("Messages,InvalidBarcode2"));
                }
                str = str + k5R8fk9C10[index].IyC8Q9o367;
            }
            if (base.CalcCheckSum)
            {
                int index = 0;
                int num3 = 0;
                int num4 = 1;
                int num5 = 2;
                int num6 = base.q1Z8Sui38C.Length - 1;
                while (true)
                {
                    if (num6 < 0)
                    {
                        index = index % 0x2f;
                        num3 = (num3 + index) % 0x2f;
                        str = str + k5R8fk9C10[index].IyC8Q9o367 + k5R8fk9C10[num3].IyC8Q9o367;
                        break;
                    }
                    int num7 = this.uKZ8xU59h4(base.q1Z8Sui38C[num6].ToString());
                    index += num7 * num4;
                    num3 += num7 * num5;
                    if ((num4 + 1) > 20)
                    {
                        num4 = 1;
                    }
                    num5++;
                    if (num5 > 15)
                    {
                        num4 = 1;
                    }
                    num6--;
                }
            }
            str = str + "1111411";
            return base.tfc8jroJ6N(str);
        }

        public override bool IsNumeric =>
            false;

        [StructLayout(LayoutKind.Sequential)]
        private struct KsyUeCCPKZS7u5OEK6
        {
            public string IyC8Q9o367;
            public string unr8duduI6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            public KsyUeCCPKZS7u5OEK6(string  , string  )
            {
                this.IyC8Q9o367 =  ;
                this.unr8duduI6 =  ;
            }
        }
    }
}

