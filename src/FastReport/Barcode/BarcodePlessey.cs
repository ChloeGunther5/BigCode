namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;

    public class BarcodePlessey : LinearBarcodeBase
    {
        private static readonly int[] kDOiE76am8;
        private static readonly int[] xaaiUPIZ08;
        private static readonly int[] kf5i9AuVFD;
        private static readonly int[][] wYPiGORJtB;
        private static readonly byte[] vt4i3KXvdo;
        private static readonly int[] hPwiWshCxf;
        private static readonly int[] T8sieLDS1k;
        private static readonly string xU8ibSCUVb;
        private static readonly string CNFiwlPcVG;
        private static readonly string[] FjYih2FcK9;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodePlessey()
        {
            int[] numArray6;
            int[] numArray7;
            int[] numArray8;
            int[] numArray9;
            int[] numArray10;
            int[] numArray11;
            int[] numArray12;
            int[] numArray13;
            int[] numArray14;
            kDOiE76am8 = new int[] { 14, 11, 14, 11, 5, 20, 14, 11 };
            xaaiUPIZ08 = new int[] { 0x19 };
            kf5i9AuVFD = new int[] { 20, 5, 20, 5, 14, 11, 14, 11 };
            int[][] numArray2 = new int[][] { numArray6, numArray7, numArray8, numArray9, numArray10, numArray11, numArray12, numArray13, numArray14 };
            numArray6 = new int[] { 5, 20, 5, 20, 5, 20, 5, 20 };
            numArray7 = new int[] { 14, 11, 5, 20, 5, 20, 5, 20 };
            numArray8 = new int[] { 5, 20, 14, 11, 5, 20, 5, 20 };
            numArray9 = new int[] { 14, 11, 14, 11, 5, 20, 5, 20 };
            numArray10 = new int[] { 5, 20, 5, 20, 14, 11, 5, 20 };
            numArray11 = new int[] { 14, 11, 5, 20, 14, 11, 5, 20 };
            numArray12 = new int[] { 5, 20, 14, 11, 14, 11, 5, 20 };
            numArray13 = new int[] { 14, 11, 14, 11, 14, 11, 5, 20 };
            numArray14 = new int[] { 5, 20, 5, 20, 5, 20, 14, 11 };
            numArray2[9] = new int[] { 14, 11, 5, 20, 5, 20, 14, 11 };
            numArray2[10] = new int[] { 5, 20, 14, 11, 5, 20, 14, 11 };
            numArray2[11] = new int[] { 14, 11, 14, 11, 5, 20, 14, 11 };
            numArray2[12] = new int[] { 5, 20, 5, 20, 14, 11, 14, 11 };
            numArray2[13] = new int[] { 14, 11, 5, 20, 14, 11, 14, 11 };
            numArray2[14] = new int[] { 5, 20, 14, 11, 14, 11, 14, 11 };
            numArray2[15] = new int[] { 14, 11, 14, 11, 14, 11, 14, 11 };
            wYPiGORJtB = numArray2;
            vt4i3KXvdo = new byte[] { 1, 1, 1, 1, 0, 1, 0, 0, 1 };
            hPwiWshCxf = new int[] { 5, 20 };
            T8sieLDS1k = new int[] { 14, 11 };
            xU8ibSCUVb = "606050060";
            CNFiwlPcVG = "70050050606";
            string[] strArray = new string[] { "500500500500", "60500500500", "50060500500", "6060500500", "50050060500", "6050060500", "5006060500", "606060500", "50050050060" };
            strArray[9] = "6050050060";
            strArray[10] = "5006050060";
            strArray[11] = "606050060";
            strArray[12] = "5005006060";
            strArray[13] = "605006060";
            strArray[14] = "500606060";
            strArray[15] = "60606060";
            FjYih2FcK9 = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override unsafe string WVrjwl3eGOH()
        {
            string str = base.q1Z8Sui38C;
            int length = str.Length;
            for (int i = 0; i < length; i++)
            {
                int index = "0123456789ABCDEF".IndexOf(str[i]);
                if (index < 0)
                {
                    throw new ArgumentException("Requested contents contains a not encodable character: '" + str[i] + "'");
                }
            }
            bool[] flagArray = new bool[((((200 + (length * 100)) + 200) + 0x19) + 100) + 100];
            byte[] buffer = new byte[(4 * length) + 8];
            int num5 = 0;
            int num6 = 100;
            num6 += this.YMXij5f89r(flagArray, num6, kDOiE76am8, true);
            for (int j = 0; j < length; j++)
            {
                int index = "0123456789ABCDEF".IndexOf(str[j]);
                int[] numArray = wYPiGORJtB[index];
                num6 += this.YMXij5f89r(flagArray, num6, numArray, true);
                buffer[num5++] = (byte) (index & 1);
                buffer[num5++] = (byte) ((index >> 1) & 1);
                buffer[num5++] = (byte) ((index >> 2) & 1);
                buffer[num5++] = (byte) ((index >> 3) & 1);
            }
            for (int k = 0; k < (4 * length); k++)
            {
                if (buffer[k] != 0)
                {
                    for (int num10 = 0; num10 < 9; num10++)
                    {
                        byte* numPtr1 = &(buffer[k + num10]);
                        numPtr1[0] = (byte) (numPtr1[0] ^ vt4i3KXvdo[num10]);
                    }
                }
            }
            for (int m = 0; m < 8; m++)
            {
                byte num14 = buffer[(length * 4) + m];
                switch (num14)
                {
                    case 0:
                        num6 += this.YMXij5f89r(flagArray, num6, hPwiWshCxf, true);
                        break;

                    case 1:
                        num6 += this.YMXij5f89r(flagArray, num6, T8sieLDS1k, true);
                        break;

                    default:
                        break;
                }
            }
            this.YMXij5f89r(flagArray, num6 + this.YMXij5f89r(flagArray, num6, xaaiUPIZ08, true), kf5i9AuVFD, false);
            string str2 = xU8ibSCUVb ?? "";
            foreach (char ch in base.q1Z8Sui38C)
            {
                int num12;
                if (int.TryParse(ch, out num12))
                {
                    str2 = str2 + FjYih2FcK9[num12];
                }
                else
                {
                    switch (ch)
                    {
                        case 'A':
                            str2 = str2 + FjYih2FcK9[10];
                            break;

                        case 'B':
                            str2 = str2 + FjYih2FcK9[11];
                            break;

                        case 'C':
                            str2 = str2 + FjYih2FcK9[12];
                            break;

                        case 'D':
                            str2 = str2 + FjYih2FcK9[13];
                            break;

                        case 'E':
                            str2 = str2 + FjYih2FcK9[14];
                            break;

                        case 'F':
                            str2 = str2 + FjYih2FcK9[15];
                            break;

                        default:
                            throw new Exception("internal Error");
                    }
                }
            }
            for (int n = 0; n < 8; n++)
            {
                byte num16 = buffer[(base.q1Z8Sui38C.Length * 4) + n];
                switch (num16)
                {
                    case 0:
                        str2 = str2 + "500";
                        break;

                    case 1:
                        str2 = str2 + "60";
                        break;

                    default:
                        break;
                }
            }
            return (str2 + CNFiwlPcVG);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int YMXij5f89r(bool[]  , int  , int[]  , bool  )
        {
            bool flag =  ;
            int num = 0;
            int[] numArray =  ;
            int index = 0;
            while (index < numArray.Length)
            {
                int num2 = numArray[index];
                int num3 = 0;
                while (true)
                {
                    if (num3 >= num2)
                    {
                        num += num2;
                        flag = !flag;
                        index++;
                        break;
                    }
                     [ ++] = flag;
                    num3++;
                }
            }
            return num;
        }
    }
}

