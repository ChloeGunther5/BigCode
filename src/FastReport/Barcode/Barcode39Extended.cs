namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;

    public class Barcode39Extended : Barcode39
    {
        private static string[] J8d2eM4eJUr;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static Barcode39Extended()
        {
            string[] strArray = new string[] { "%U", "$A", "$B", "$C", "$D", "$E", "$F", "$G", "$H" };
            strArray[9] = "$I";
            strArray[10] = "$J";
            strArray[11] = "$K";
            strArray[12] = "$L";
            strArray[13] = "$M";
            strArray[14] = "$N";
            strArray[15] = "$O";
            strArray[0x10] = "$P";
            strArray[0x11] = "$Q";
            strArray[0x12] = "$R";
            strArray[0x13] = "$S";
            strArray[20] = "$T";
            strArray[0x15] = "$U";
            strArray[0x16] = "$V";
            strArray[0x17] = "$W";
            strArray[0x18] = "$X";
            strArray[0x19] = "$Y";
            strArray[0x1a] = "$Z";
            strArray[0x1b] = "%A";
            strArray[0x1c] = "%B";
            strArray[0x1d] = "%C";
            strArray[30] = "%D";
            strArray[0x1f] = "%E";
            strArray[0x20] = " ";
            strArray[0x21] = "/A";
            strArray[0x22] = "/B";
            strArray[0x23] = "/C";
            strArray[0x24] = "/D";
            strArray[0x25] = "/E";
            strArray[0x26] = "/F";
            strArray[0x27] = "/G";
            strArray[40] = "/H";
            strArray[0x29] = "/I";
            strArray[0x2a] = "/J";
            strArray[0x2b] = "/K";
            strArray[0x2c] = "/L";
            strArray[0x2d] = "/M";
            strArray[0x2e] = "/N";
            strArray[0x2f] = "/O";
            strArray[0x30] = "0";
            strArray[0x31] = "1";
            strArray[50] = "2";
            strArray[0x33] = "3";
            strArray[0x34] = "4";
            strArray[0x35] = "5";
            strArray[0x36] = "6";
            strArray[0x37] = "7";
            strArray[0x38] = "8";
            strArray[0x39] = "9";
            strArray[0x3a] = "/Z";
            strArray[0x3b] = "%F";
            strArray[60] = "%G";
            strArray[0x3d] = "%H";
            strArray[0x3e] = "%I";
            strArray[0x3f] = "%J";
            strArray[0x40] = "%V";
            strArray[0x41] = "A";
            strArray[0x42] = "B";
            strArray[0x43] = "C";
            strArray[0x44] = "D";
            strArray[0x45] = "E";
            strArray[70] = "F";
            strArray[0x47] = "G";
            strArray[0x48] = "H";
            strArray[0x49] = "I";
            strArray[0x4a] = "J";
            strArray[0x4b] = "K";
            strArray[0x4c] = "L";
            strArray[0x4d] = "M";
            strArray[0x4e] = "N";
            strArray[0x4f] = "O";
            strArray[80] = "P";
            strArray[0x51] = "Q";
            strArray[0x52] = "R";
            strArray[0x53] = "S";
            strArray[0x54] = "T";
            strArray[0x55] = "U";
            strArray[0x56] = "V";
            strArray[0x57] = "W";
            strArray[0x58] = "X";
            strArray[0x59] = "Y";
            strArray[90] = "Z";
            strArray[0x5b] = "%K";
            strArray[0x5c] = "%L";
            strArray[0x5d] = "%M";
            strArray[0x5e] = "%N";
            strArray[0x5f] = "%O";
            strArray[0x60] = "%W";
            strArray[0x61] = "+A";
            strArray[0x62] = "+B";
            strArray[0x63] = "+C";
            strArray[100] = "+D";
            strArray[0x65] = "+E";
            strArray[0x66] = "+F";
            strArray[0x67] = "+G";
            strArray[0x68] = "+H";
            strArray[0x69] = "+I";
            strArray[0x6a] = "+J";
            strArray[0x6b] = "+K";
            strArray[0x6c] = "+L";
            strArray[0x6d] = "+M";
            strArray[110] = "+N";
            strArray[0x6f] = "+O";
            strArray[0x70] = "+P";
            strArray[0x71] = "+Q";
            strArray[0x72] = "+R";
            strArray[0x73] = "+S";
            strArray[0x74] = "+T";
            strArray[0x75] = "+U";
            strArray[0x76] = "+V";
            strArray[0x77] = "+W";
            strArray[120] = "+X";
            strArray[0x79] = "+Y";
            strArray[0x7a] = "+Z";
            strArray[0x7b] = "%P";
            strArray[0x7c] = "%Q";
            strArray[0x7d] = "%R";
            strArray[0x7e] = "%S";
            strArray[0x7f] = "%T";
            J8d2eM4eJUr = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            string str = base.q1Z8Sui38C;
            base.q1Z8Sui38C = "";
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] <= '\x007f')
                {
                    base.q1Z8Sui38C = base.q1Z8Sui38C + J8d2eM4eJUr[str[i]];
                }
            }
            string str2 = base.WVrjwl3eGOH();
            base.q1Z8Sui38C = str;
            return str2;
        }
    }
}

