namespace DwB04PxFgD7MgGFyMlH
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal static class pyTkEwxaCSPWWOPTRDS
    {
        private static int sW25f2rdoN = 0xf9e;
        private static string[,] u405QfC5iM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static pyTkEwxaCSPWWOPTRDS()
        {
            string[,] strArray = new string[9, 4];
            strArray[0, 0] = "M";
            strArray[0, 1] = "C";
            strArray[0, 2] = "X";
            strArray[0, 3] = "I";
            strArray[1, 0] = "MM";
            strArray[1, 1] = "CC";
            strArray[1, 2] = "XX";
            strArray[1, 3] = "II";
            strArray[2, 0] = "MMM";
            strArray[2, 1] = "CCC";
            strArray[2, 2] = "XXX";
            strArray[2, 3] = "III";
            strArray[3, 1] = "CD";
            strArray[3, 2] = "XL";
            strArray[3, 3] = "IV";
            strArray[4, 1] = "D";
            strArray[4, 2] = "L";
            strArray[4, 3] = "V";
            strArray[5, 1] = "DC";
            strArray[5, 2] = "LX";
            strArray[5, 3] = "VI";
            strArray[6, 1] = "DCC";
            strArray[6, 2] = "LXX";
            strArray[6, 3] = "VII";
            strArray[7, 1] = "DCCC";
            strArray[7, 2] = "LXXX";
            strArray[7, 3] = "VIII";
            strArray[8, 1] = "CM";
            strArray[8, 2] = "XC";
            strArray[8, 3] = "IX";
            u405QfC5iM = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string wbv5xg1CkX(int  )
        {
            if (  > sW25f2rdoN)
            {
                throw new ArgumentOutOfRangeException("value");
            }
            StringBuilder builder = new StringBuilder(15);
            for (int i = 0; i < 4; i++)
            {
                int num2 = (int) Math.Pow(10.0, (double) (3 - i));
                int num3 =   / num2;
                  -= num3 * num2;
                if (num3 > 0)
                {
                    builder.Append(u405QfC5iM[num3 - 1, i]);
                }
            }
            return builder.ToString();
        }
    }
}

