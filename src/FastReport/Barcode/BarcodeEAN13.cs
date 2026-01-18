namespace FastReport.Barcode
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class BarcodeEAN13 : BarcodeEAN
    {
        private static string[,] gjfInoJOXeS;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodeEAN13()
        {
            string[,] strArray = new string[10, 6];
            strArray[0, 0] = "A";
            strArray[0, 1] = "A";
            strArray[0, 2] = "A";
            strArray[0, 3] = "A";
            strArray[0, 4] = "A";
            strArray[0, 5] = "A";
            strArray[1, 0] = "A";
            strArray[1, 1] = "A";
            strArray[1, 2] = "B";
            strArray[1, 3] = "A";
            strArray[1, 4] = "B";
            strArray[1, 5] = "B";
            strArray[2, 0] = "A";
            strArray[2, 1] = "A";
            strArray[2, 2] = "B";
            strArray[2, 3] = "B";
            strArray[2, 4] = "A";
            strArray[2, 5] = "B";
            strArray[3, 0] = "A";
            strArray[3, 1] = "A";
            strArray[3, 2] = "B";
            strArray[3, 3] = "B";
            strArray[3, 4] = "B";
            strArray[3, 5] = "A";
            strArray[4, 0] = "A";
            strArray[4, 1] = "B";
            strArray[4, 2] = "A";
            strArray[4, 3] = "A";
            strArray[4, 4] = "B";
            strArray[4, 5] = "B";
            strArray[5, 0] = "A";
            strArray[5, 1] = "B";
            strArray[5, 2] = "B";
            strArray[5, 3] = "A";
            strArray[5, 4] = "A";
            strArray[5, 5] = "B";
            strArray[6, 0] = "A";
            strArray[6, 1] = "B";
            strArray[6, 2] = "B";
            strArray[6, 3] = "B";
            strArray[6, 4] = "A";
            strArray[6, 5] = "A";
            strArray[7, 0] = "A";
            strArray[7, 1] = "B";
            strArray[7, 2] = "A";
            strArray[7, 3] = "B";
            strArray[7, 4] = "A";
            strArray[7, 5] = "B";
            strArray[8, 0] = "A";
            strArray[8, 1] = "B";
            strArray[8, 2] = "A";
            strArray[8, 3] = "B";
            strArray[8, 4] = "B";
            strArray[8, 5] = "A";
            strArray[9, 0] = "A";
            strArray[9, 1] = "B";
            strArray[9, 2] = "B";
            strArray[9, 3] = "A";
            strArray[9, 4] = "B";
            strArray[9, 5] = "A";
            gjfInoJOXeS = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeEAN13()
        {
            base.a3E8mrhagR = 8f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void lu3jw8TZg4y(Graphics g, string barData)
        {
            base.F3F89q6X86(g, -8f, -2f, barData.Substring(0, 1));
            float num = base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 3));
            base.F3F89q6X86(g, num, base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x1c)), barData.Substring(1, 6));
            num = base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x1f));
            base.F3F89q6X86(g, num, base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x38)), barData.Substring(7, 6));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            base.q1Z8Sui38C = base.aAy8CWnTZ8(base.q1Z8Sui38C, 13);
            string str = base.q1Z8Sui38C;
            int num = base.rFd8sH3qE0(str[0]);
            str = str.Substring(1, 12);
            string str2 = "A0A";
            for (int i = 0; i <= 5; i++)
            {
                int index = base.rFd8sH3qE0(str[i]);
                string str3 = gjfInoJOXeS[num, i];
                if (str3 != null)
                {
                    if (str3 == "A")
                    {
                        str2 = str2 + BarcodeEAN.JYs0ev1TUR[index];
                    }
                    else if (str3 == "B")
                    {
                        str2 = str2 + BarcodeEAN.Xlp0bEUHpq[index];
                    }
                    else if (str3 == "C")
                    {
                        str2 = str2 + BarcodeEAN.VSK0WT9Auu[index];
                    }
                }
            }
            str2 = str2 + "0A0A0";
            for (int j = 6; j < 12; j++)
            {
                str2 = str2 + BarcodeEAN.VSK0WT9Auu[base.rFd8sH3qE0(str[j])];
            }
            return (str2 + "A0A");
        }
    }
}

