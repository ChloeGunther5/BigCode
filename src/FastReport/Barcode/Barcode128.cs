namespace FastReport.Barcode
{
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    public class Barcode128 : LinearBarcodeBase
    {
        private static YwD2KWtVrD9j5W381M[] SwK5IBiOb2;
        private bool VN85gCHmqk;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static Barcode128()
        {
            YwD2KWtVrD9j5W381M[] rdjwmArray = new YwD2KWtVrD9j5W381M[0x6a];
            rdjwmArray[0] = new YwD2KWtVrD9j5W381M(" ", " ", "00", "212222");
            rdjwmArray[1] = new YwD2KWtVrD9j5W381M("!", "!", "01", "222122");
            rdjwmArray[2] = new YwD2KWtVrD9j5W381M("\"", "\"", "02", "222221");
            rdjwmArray[3] = new YwD2KWtVrD9j5W381M("#", "#", "03", "121223");
            rdjwmArray[4] = new YwD2KWtVrD9j5W381M("$", "$", "04", "121322");
            rdjwmArray[5] = new YwD2KWtVrD9j5W381M("%", "%", "05", "131222");
            rdjwmArray[6] = new YwD2KWtVrD9j5W381M("&", "&", "06", "122213");
            rdjwmArray[7] = new YwD2KWtVrD9j5W381M("'", "'", "07", "122312");
            rdjwmArray[8] = new YwD2KWtVrD9j5W381M("(", "(", "08", "132212");
            rdjwmArray[9] = new YwD2KWtVrD9j5W381M(")", ")", "09", "221213");
            rdjwmArray[10] = new YwD2KWtVrD9j5W381M("*", "*", "10", "221312");
            rdjwmArray[11] = new YwD2KWtVrD9j5W381M("+", "+", "11", "231212");
            rdjwmArray[12] = new YwD2KWtVrD9j5W381M(",", ",", "12", "112232");
            rdjwmArray[13] = new YwD2KWtVrD9j5W381M("-", "-", "13", "122132");
            rdjwmArray[14] = new YwD2KWtVrD9j5W381M(".", ".", "14", "122231");
            rdjwmArray[15] = new YwD2KWtVrD9j5W381M("/", "/", "15", "113222");
            rdjwmArray[0x10] = new YwD2KWtVrD9j5W381M("0", "0", "16", "123122");
            rdjwmArray[0x11] = new YwD2KWtVrD9j5W381M("1", "1", "17", "123221");
            rdjwmArray[0x12] = new YwD2KWtVrD9j5W381M("2", "2", "18", "223211");
            rdjwmArray[0x13] = new YwD2KWtVrD9j5W381M("3", "3", "19", "221132");
            rdjwmArray[20] = new YwD2KWtVrD9j5W381M("4", "4", "20", "221231");
            rdjwmArray[0x15] = new YwD2KWtVrD9j5W381M("5", "5", "21", "213212");
            rdjwmArray[0x16] = new YwD2KWtVrD9j5W381M("6", "6", "22", "223112");
            rdjwmArray[0x17] = new YwD2KWtVrD9j5W381M("7", "7", "23", "312131");
            rdjwmArray[0x18] = new YwD2KWtVrD9j5W381M("8", "8", "24", "311222");
            rdjwmArray[0x19] = new YwD2KWtVrD9j5W381M("9", "9", "25", "321122");
            rdjwmArray[0x1a] = new YwD2KWtVrD9j5W381M(":", ":", "26", "321221");
            rdjwmArray[0x1b] = new YwD2KWtVrD9j5W381M(",", ",", "27", "312212");
            rdjwmArray[0x1c] = new YwD2KWtVrD9j5W381M("<", "<", "28", "322112");
            rdjwmArray[0x1d] = new YwD2KWtVrD9j5W381M("=", "=", "29", "322211");
            rdjwmArray[30] = new YwD2KWtVrD9j5W381M(">", ">", "30", "212123");
            rdjwmArray[0x1f] = new YwD2KWtVrD9j5W381M("?", "?", "31", "212321");
            rdjwmArray[0x20] = new YwD2KWtVrD9j5W381M("@", "@", "32", "232121");
            rdjwmArray[0x21] = new YwD2KWtVrD9j5W381M("A", "A", "33", "111323");
            rdjwmArray[0x22] = new YwD2KWtVrD9j5W381M("B", "B", "34", "131123");
            rdjwmArray[0x23] = new YwD2KWtVrD9j5W381M("C", "C", "35", "131321");
            rdjwmArray[0x24] = new YwD2KWtVrD9j5W381M("D", "D", "36", "112313");
            rdjwmArray[0x25] = new YwD2KWtVrD9j5W381M("E", "E", "37", "132113");
            rdjwmArray[0x26] = new YwD2KWtVrD9j5W381M("F", "F", "38", "132311");
            rdjwmArray[0x27] = new YwD2KWtVrD9j5W381M("G", "G", "39", "211313");
            rdjwmArray[40] = new YwD2KWtVrD9j5W381M("H", "H", "40", "231113");
            rdjwmArray[0x29] = new YwD2KWtVrD9j5W381M("I", "I", "41", "231311");
            rdjwmArray[0x2a] = new YwD2KWtVrD9j5W381M("J", "J", "42", "112133");
            rdjwmArray[0x2b] = new YwD2KWtVrD9j5W381M("K", "K", "43", "112331");
            rdjwmArray[0x2c] = new YwD2KWtVrD9j5W381M("L", "L", "44", "132131");
            rdjwmArray[0x2d] = new YwD2KWtVrD9j5W381M("M", "M", "45", "113123");
            rdjwmArray[0x2e] = new YwD2KWtVrD9j5W381M("N", "N", "46", "113321");
            rdjwmArray[0x2f] = new YwD2KWtVrD9j5W381M("O", "O", "47", "133121");
            rdjwmArray[0x30] = new YwD2KWtVrD9j5W381M("P", "P", "48", "313121");
            rdjwmArray[0x31] = new YwD2KWtVrD9j5W381M("Q", "Q", "49", "211331");
            rdjwmArray[50] = new YwD2KWtVrD9j5W381M("R", "R", "50", "231131");
            rdjwmArray[0x33] = new YwD2KWtVrD9j5W381M("S", "S", "51", "213113");
            rdjwmArray[0x34] = new YwD2KWtVrD9j5W381M("T", "T", "52", "213311");
            rdjwmArray[0x35] = new YwD2KWtVrD9j5W381M("U", "U", "53", "213131");
            rdjwmArray[0x36] = new YwD2KWtVrD9j5W381M("V", "V", "54", "311123");
            rdjwmArray[0x37] = new YwD2KWtVrD9j5W381M("W", "W", "55", "311321");
            rdjwmArray[0x38] = new YwD2KWtVrD9j5W381M("X", "X", "56", "331121");
            rdjwmArray[0x39] = new YwD2KWtVrD9j5W381M("Y", "Y", "57", "312113");
            rdjwmArray[0x3a] = new YwD2KWtVrD9j5W381M("Z", "Z", "58", "312311");
            rdjwmArray[0x3b] = new YwD2KWtVrD9j5W381M("[", "[", "59", "332111");
            rdjwmArray[60] = new YwD2KWtVrD9j5W381M(@"\", @"\", "60", "314111");
            rdjwmArray[0x3d] = new YwD2KWtVrD9j5W381M("]", "]", "61", "221411");
            rdjwmArray[0x3e] = new YwD2KWtVrD9j5W381M("^", "^", "62", "431111");
            rdjwmArray[0x3f] = new YwD2KWtVrD9j5W381M("_", "_", "63", "111224");
            rdjwmArray[0x40] = new YwD2KWtVrD9j5W381M("\0", "`", "64", "111422");
            rdjwmArray[0x41] = new YwD2KWtVrD9j5W381M("\x0001", "a", "65", "121124");
            rdjwmArray[0x42] = new YwD2KWtVrD9j5W381M("\x0002", "b", "66", "121421");
            rdjwmArray[0x43] = new YwD2KWtVrD9j5W381M("\x0003", "c", "67", "141122");
            rdjwmArray[0x44] = new YwD2KWtVrD9j5W381M("\x0004", "d", "68", "141221");
            rdjwmArray[0x45] = new YwD2KWtVrD9j5W381M("\x0005", "e", "69", "112214");
            rdjwmArray[70] = new YwD2KWtVrD9j5W381M("\x0006", "f", "70", "112412");
            rdjwmArray[0x47] = new YwD2KWtVrD9j5W381M("\a", "g", "71", "122114");
            rdjwmArray[0x48] = new YwD2KWtVrD9j5W381M("\b", "h", "72", "122411");
            rdjwmArray[0x49] = new YwD2KWtVrD9j5W381M("\t", "i", "73", "142112");
            rdjwmArray[0x4a] = new YwD2KWtVrD9j5W381M("\n", "j", "74", "142211");
            rdjwmArray[0x4b] = new YwD2KWtVrD9j5W381M("\v", "k", "75", "241211");
            rdjwmArray[0x4c] = new YwD2KWtVrD9j5W381M("\f", "l", "76", "221114");
            rdjwmArray[0x4d] = new YwD2KWtVrD9j5W381M("\r", "m", "77", "413111");
            rdjwmArray[0x4e] = new YwD2KWtVrD9j5W381M("\x000e", "n", "78", "241112");
            rdjwmArray[0x4f] = new YwD2KWtVrD9j5W381M("\x000f", "o", "79", "134111");
            rdjwmArray[80] = new YwD2KWtVrD9j5W381M("\x0010", "p", "80", "111242");
            rdjwmArray[0x51] = new YwD2KWtVrD9j5W381M("\x0011", "q", "81", "121142");
            rdjwmArray[0x52] = new YwD2KWtVrD9j5W381M("\x0012", "r", "82", "121241");
            rdjwmArray[0x53] = new YwD2KWtVrD9j5W381M("\x0013", "s", "83", "114212");
            rdjwmArray[0x54] = new YwD2KWtVrD9j5W381M("\x0014", "t", "84", "124112");
            rdjwmArray[0x55] = new YwD2KWtVrD9j5W381M("\x0015", "u", "85", "124211");
            rdjwmArray[0x56] = new YwD2KWtVrD9j5W381M("\x0016", "v", "86", "411212");
            rdjwmArray[0x57] = new YwD2KWtVrD9j5W381M("\x0017", "w", "87", "421112");
            rdjwmArray[0x58] = new YwD2KWtVrD9j5W381M("\x0018", "x", "88", "421211");
            rdjwmArray[0x59] = new YwD2KWtVrD9j5W381M("\x0019", "y", "89", "212141");
            rdjwmArray[90] = new YwD2KWtVrD9j5W381M("\x001a", "z", "90", "214121");
            rdjwmArray[0x5b] = new YwD2KWtVrD9j5W381M("\x001b", "{", "91", "412121");
            rdjwmArray[0x5c] = new YwD2KWtVrD9j5W381M("\x001c", "|", "92", "111143");
            rdjwmArray[0x5d] = new YwD2KWtVrD9j5W381M("\x001d", "}", "93", "111341");
            rdjwmArray[0x5e] = new YwD2KWtVrD9j5W381M("\x001e", "~", "94", "131141");
            rdjwmArray[0x5f] = new YwD2KWtVrD9j5W381M("\x001f", "\x007f", "95", "114113");
            rdjwmArray[0x60] = new YwD2KWtVrD9j5W381M(" ", " ", "96", "114311");
            rdjwmArray[0x61] = new YwD2KWtVrD9j5W381M(" ", " ", "97", "411113");
            rdjwmArray[0x62] = new YwD2KWtVrD9j5W381M(" ", " ", "98", "411311");
            rdjwmArray[0x63] = new YwD2KWtVrD9j5W381M(" ", " ", "99", "113141");
            rdjwmArray[100] = new YwD2KWtVrD9j5W381M(" ", " ", "  ", "114131");
            rdjwmArray[0x65] = new YwD2KWtVrD9j5W381M(" ", " ", "  ", "311141");
            rdjwmArray[0x66] = new YwD2KWtVrD9j5W381M(" ", " ", "  ", "411131");
            rdjwmArray[0x67] = new YwD2KWtVrD9j5W381M(" ", " ", "  ", "211412");
            rdjwmArray[0x68] = new YwD2KWtVrD9j5W381M(" ", " ", "  ", "211214");
            rdjwmArray[0x69] = new YwD2KWtVrD9j5W381M(" ", " ", "  ", "211232");
            SwK5IBiOb2 = rdjwmArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Barcode128()
        {
            this.AutoEncode = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string aaY529SDu9(string  , ref int  , jw52wjOul2LevqPSGR  )
        {
            if (  >=  .Length)
            {
                return "";
            }
            string str = "";
            if (( [ ] == '&') && (((  + 2) <  .Length) && ( [  + 2] == ';')))
            {
                char ch =  [  + 1].ToString().ToUpper()[0];
                if ((ch == 'A') || ((ch == 'B') || ((ch == 'C') || ((ch == 'S') || ((ch == '1') || ((ch == '2') || ((ch == '3') || (ch == '4'))))))))
                {
                      += 3;
                    return ("&" + ch + ";");
                }
            }
            if ((  == ((jw52wjOul2LevqPSGR) 2)) && ((  + 1) <  .Length))
            {
                str =  .Substring( , 2);
                  += 2;
                return str;
            }
            str =  .Substring( , 1);
             ++;
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(BarcodeBase source)
        {
            base.Assign(source);
            this.AutoEncode = (source as Barcode128).AutoEncode;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool EQk8BFFwIK(char  ) => 
            (  >= '0') && (  <= '9');

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string j93jwt3msZ8(string data) => 
            this.VSD8z6bWue(data, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int lAK8c5TLUY(string  )
        {
            for (int i = 0; i < SwK5IBiOb2.Length; i++)
            {
                if (  == SwK5IBiOb2[i].pOT5pfHW7V)
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int O0g8untKC6(char  )
        {
            for (int i = 0; i < SwK5IBiOb2.Length; i++)
            {
                if (  == SwK5IBiOb2[i].EeR5VpeT4p[0])
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int oPc8rS3f6w(char  )
        {
            for (int i = 0; i < SwK5IBiOb2.Length; i++)
            {
                if (  == SwK5IBiOb2[i].BOU5o1hEy9[0])
                {
                    return i;
                }
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool rN88yMANx1(string  , int  , out int  )
        {
              = 0;
            if (this.EQk8BFFwIK( [ ]) && ((  + 4) <  .Length))
            {
                while (((  +  ) <  .Length) && this.EQk8BFFwIK( [  +  ]))
                {
                     ++;
                }
            }
            return (  >= 4);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, BarcodeBase diff)
        {
            base.Serialize(writer, prefix, diff);
            Barcode128 barcode = diff as Barcode128;
            if ((barcode == null) || (this.AutoEncode != barcode.AutoEncode))
            {
                writer.WriteBool(prefix + "AutoEncode", this.AutoEncode);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string sqe8JUxIP2(string  , ref int  , ref jw52wjOul2LevqPSGR  )
        {
            if (  >=  .Length)
            {
                return "";
            }
            string str = "";
            int num = this.O0g8untKC6( [ ]);
            int num2 = this.oPc8rS3f6w( [ ]);
            jw52wjOul2LevqPSGR qpsgr = (jw52wjOul2LevqPSGR) 0;
            if ((num == -1) && (num2 != -1))
            {
                qpsgr = (jw52wjOul2LevqPSGR) 1;
            }
            else if ((num != -1) && (num2 != -1))
            {
                qpsgr = (jw52wjOul2LevqPSGR) 3;
            }
            int num3 = 0;
            if (this.rN88yMANx1( ,  , out num3))
            {
                qpsgr = (jw52wjOul2LevqPSGR) 2;
            }
            if (qpsgr == ((jw52wjOul2LevqPSGR) 2))
            {
                num3 = (num3 / 2) * 2;
                str =  .Substring( , num3);
                  += num3;
                  = (jw52wjOul2LevqPSGR) 2;
                return ("&C;" + str);
            }
            int length = 1;
            while ((  + length) <  .Length)
            {
                num = this.O0g8untKC6( [  + length]);
                num2 = this.oPc8rS3f6w( [  + length]);
                jw52wjOul2LevqPSGR qpsgr2 = (jw52wjOul2LevqPSGR) 0;
                if ((num == -1) && (num2 != -1))
                {
                    qpsgr2 = (jw52wjOul2LevqPSGR) 1;
                }
                else if ((num != -1) && (num2 != -1))
                {
                    qpsgr2 = (jw52wjOul2LevqPSGR) 3;
                }
                if (this.rN88yMANx1( ,   + length, out num3))
                {
                    qpsgr2 = (jw52wjOul2LevqPSGR) 2;
                }
                if ((qpsgr2 != ((jw52wjOul2LevqPSGR) 2)) && (qpsgr2 != qpsgr))
                {
                    if (qpsgr == ((jw52wjOul2LevqPSGR) 3))
                    {
                        qpsgr = qpsgr2;
                    }
                    else if (qpsgr2 == ((jw52wjOul2LevqPSGR) 3))
                    {
                        qpsgr2 = qpsgr;
                    }
                }
                if (qpsgr != qpsgr2)
                {
                    break;
                }
                length++;
            }
            if (qpsgr == ((jw52wjOul2LevqPSGR) 3))
            {
                qpsgr = (jw52wjOul2LevqPSGR) 1;
            }
            string str2 = (qpsgr == ((jw52wjOul2LevqPSGR) 0)) ? "&A;" : "&B;";
            if (((  == qpsgr) || ((length != 1) || ((  != ((jw52wjOul2LevqPSGR) 0)) && (  != ((jw52wjOul2LevqPSGR) 1))))) || ((qpsgr != ((jw52wjOul2LevqPSGR) 0)) && (qpsgr != ((jw52wjOul2LevqPSGR) 1))))
            {
                  = qpsgr;
            }
            else
            {
                str2 = "&S;";
            }
            str = str2 +  .Substring( , length);
              += length;
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string uL05ZjBTaM(string  )
        {
              = this.VSD8z6bWue( , false);
            string str = "";
            int num = 0;
            jw52wjOul2LevqPSGR qpsgr = (jw52wjOul2LevqPSGR) 4;
            while (num <  .Length)
            {
                str = str + this.sqe8JUxIP2( , ref num, ref qpsgr);
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string VSD8z6bWue(string  , bool  )
        {
            string str = "";
            int num = 0;
            while (num <  .Length)
            {
                string str2 = this.aaY529SDu9( , ref num, (jw52wjOul2LevqPSGR) 4);
                if ((str2 != "&A;") && ((str2 != "&B;") && ((str2 != "&C;") && ((str2 != "&S;") && (!  || ((str2 != "&1;") && ((str2 != "&2;") && ((str2 != "&3;") && (str2 != "&4;")))))))))
                {
                    str = str + str2;
                }
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            jw52wjOul2LevqPSGR qpsgr;
            string str2;
            string str4;
            int num3;
            int num4;
            string str = base.q1Z8Sui38C;
            if (this.AutoEncode)
            {
                str = this.uL05ZjBTaM(str);
            }
            int num = 0;
            int index = 0;
            string str3 = "";
            string str5 = this.aaY529SDu9(str, ref num, (jw52wjOul2LevqPSGR) 4);
            if (str5 == null)
            {
                goto TR_0000;
            }
            else
            {
                if (str5 == "&A;")
                {
                    qpsgr = (jw52wjOul2LevqPSGR) 0;
                    index = 0x67;
                    str3 = SwK5IBiOb2[0x67].Ftk5YS6h6u;
                }
                else if (str5 == "&B;")
                {
                    qpsgr = (jw52wjOul2LevqPSGR) 1;
                    index = 0x68;
                    str3 = SwK5IBiOb2[0x68].Ftk5YS6h6u;
                }
                else if (str5 == "&C;")
                {
                    qpsgr = (jw52wjOul2LevqPSGR) 2;
                    index = 0x69;
                    str3 = SwK5IBiOb2[0x69].Ftk5YS6h6u;
                }
                else
                {
                    goto TR_0000;
                }
                str4 = str3;
                num3 = 1;
            }
            goto TR_0017;
        TR_0000:
            throw new Exception(Res.Get("Messages,InvalidBarcode1"));
        TR_0006:
            if (num4 < 0)
            {
                throw new Exception(Res.Get("Messages,InvalidBarcode2"));
            }
            str4 = str4 + SwK5IBiOb2[num4].Ftk5YS6h6u;
            index += num4 * num3;
            num3++;
            if (str2 == "&S;")
            {
                qpsgr = (qpsgr != ((jw52wjOul2LevqPSGR) 0)) ? ((jw52wjOul2LevqPSGR) 0) : ((jw52wjOul2LevqPSGR) 1);
            }
        TR_0017:
            while (true)
            {
                if (num >= str.Length)
                {
                    index = index % 0x67;
                    str4 = str4 + SwK5IBiOb2[index].Ftk5YS6h6u + "2331112";
                    return base.tfc8jroJ6N(str4);
                }
                str2 = this.aaY529SDu9(str, ref num, qpsgr);
                num4 = 0;
                string key = str2;
                if (key != null)
                {
                    int num5;
                    if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x60003b3-1 == null)
                    {
                        Dictionary<string, int> dictionary1 = new Dictionary<string, int>(8);
                        dictionary1.Add("&A;", 0);
                        dictionary1.Add("&B;", 1);
                        dictionary1.Add("&C;", 2);
                        dictionary1.Add("&S;", 3);
                        dictionary1.Add("&1;", 4);
                        dictionary1.Add("&2;", 5);
                        dictionary1.Add("&3;", 6);
                        dictionary1.Add("&4;", 7);
                        <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x60003b3-1 = dictionary1;
                    }
                    if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x60003b3-1.TryGetValue(key, out num5))
                    {
                        switch (num5)
                        {
                            case 0:
                                qpsgr = (jw52wjOul2LevqPSGR) 0;
                                num4 = 0x65;
                                goto TR_0006;

                            case 1:
                                qpsgr = (jw52wjOul2LevqPSGR) 1;
                                num4 = 100;
                                goto TR_0006;

                            case 2:
                                qpsgr = (jw52wjOul2LevqPSGR) 2;
                                num4 = 0x63;
                                goto TR_0006;

                            case 3:
                                qpsgr = (qpsgr != ((jw52wjOul2LevqPSGR) 0)) ? ((jw52wjOul2LevqPSGR) 0) : ((jw52wjOul2LevqPSGR) 1);
                                num4 = 0x62;
                                goto TR_0006;

                            case 4:
                                num4 = 0x66;
                                goto TR_0006;

                            case 5:
                                num4 = 0x61;
                                goto TR_0006;

                            case 6:
                                num4 = 0x60;
                                goto TR_0006;

                            case 7:
                                num4 = (qpsgr == ((jw52wjOul2LevqPSGR) 0)) ? 0x65 : 100;
                                goto TR_0006;

                            default:
                                break;
                        }
                    }
                }
                num4 = (qpsgr != ((jw52wjOul2LevqPSGR) 0)) ? ((qpsgr != ((jw52wjOul2LevqPSGR) 1)) ? this.lAK8c5TLUY(str2) : this.oPc8rS3f6w(str2[0])) : this.O0g8untKC6(str2[0]);
                break;
            }
            goto TR_0006;
        }

        [DefaultValue(true)]
        public bool AutoEncode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VN85gCHmqk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VN85gCHmqk = value;
        }

        public override bool IsNumeric =>
            false;

        private enum jw52wjOul2LevqPSGR
        {
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct YwD2KWtVrD9j5W381M
        {
            public string EeR5VpeT4p;
            public string BOU5o1hEy9;
            public string pOT5pfHW7V;
            public string Ftk5YS6h6u;
            [MethodImpl(MethodImplOptions.NoInlining)]
            public YwD2KWtVrD9j5W381M(string  , string  , string  , string  )
            {
                this.EeR5VpeT4p =  ;
                this.BOU5o1hEy9 =  ;
                this.pOT5pfHW7V =  ;
                this.Ftk5YS6h6u =  ;
            }
        }
    }
}

