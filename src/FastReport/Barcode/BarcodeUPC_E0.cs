namespace FastReport.Barcode
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class BarcodeUPC_E0 : BarcodeEAN
    {
        internal static string[,] qkN0wwOW1A;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodeUPC_E0()
        {
            string[,] strArray = new string[10, 6];
            strArray[0, 0] = "E";
            strArray[0, 1] = "E";
            strArray[0, 2] = "E";
            strArray[0, 3] = "o";
            strArray[0, 4] = "o";
            strArray[0, 5] = "o";
            strArray[1, 0] = "E";
            strArray[1, 1] = "E";
            strArray[1, 2] = "o";
            strArray[1, 3] = "E";
            strArray[1, 4] = "o";
            strArray[1, 5] = "o";
            strArray[2, 0] = "E";
            strArray[2, 1] = "E";
            strArray[2, 2] = "o";
            strArray[2, 3] = "o";
            strArray[2, 4] = "E";
            strArray[2, 5] = "o";
            strArray[3, 0] = "E";
            strArray[3, 1] = "E";
            strArray[3, 2] = "o";
            strArray[3, 3] = "o";
            strArray[3, 4] = "o";
            strArray[3, 5] = "E";
            strArray[4, 0] = "E";
            strArray[4, 1] = "o";
            strArray[4, 2] = "E";
            strArray[4, 3] = "E";
            strArray[4, 4] = "o";
            strArray[4, 5] = "o";
            strArray[5, 0] = "E";
            strArray[5, 1] = "o";
            strArray[5, 2] = "o";
            strArray[5, 3] = "E";
            strArray[5, 4] = "E";
            strArray[5, 5] = "o";
            strArray[6, 0] = "E";
            strArray[6, 1] = "o";
            strArray[6, 2] = "o";
            strArray[6, 3] = "o";
            strArray[6, 4] = "E";
            strArray[6, 5] = "E";
            strArray[7, 0] = "E";
            strArray[7, 1] = "o";
            strArray[7, 2] = "E";
            strArray[7, 3] = "o";
            strArray[7, 4] = "E";
            strArray[7, 5] = "o";
            strArray[8, 0] = "E";
            strArray[8, 1] = "o";
            strArray[8, 2] = "E";
            strArray[8, 3] = "o";
            strArray[8, 4] = "o";
            strArray[8, 5] = "E";
            strArray[9, 0] = "E";
            strArray[9, 1] = "o";
            strArray[9, 2] = "o";
            strArray[9, 3] = "E";
            strArray[9, 4] = "o";
            strArray[9, 5] = "E";
            qkN0wwOW1A = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeUPC_E0()
        {
            base.a3E8mrhagR = 8f;
            base.nAN80HFd7l = 8f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void lu3jw8TZg4y(Graphics g, string barData)
        {
            base.kvA8GbTgJ6(g, -8f, -2f, "0", true);
            float num = base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 3));
            base.F3F89q6X86(g, num, base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x1b)), barData.Substring(0, 6));
            num = base.e728UG1YwH(base.i5p8P0sHAQ) + 1f;
            base.kvA8GbTgJ6(g, num, num + 7f, barData.Substring(6, 1), true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            base.q1Z8Sui38C = base.aAy8CWnTZ8(base.q1Z8Sui38C, 7);
            int num = base.rFd8sH3qE0(base.q1Z8Sui38C[6]);
            string str = "A0A";
            for (int i = 0; i <= 5; i++)
            {
                if (qkN0wwOW1A[num, i] != "E")
                {
                    str = str + BarcodeEAN.JYs0ev1TUR[base.rFd8sH3qE0(base.q1Z8Sui38C[i])];
                }
                else
                {
                    for (int j = 0; j <= 3; j++)
                    {
                        str = str + BarcodeEAN.VSK0WT9Auu[base.rFd8sH3qE0(base.q1Z8Sui38C[i])][3 - j];
                    }
                }
            }
            return (str + "0A0A0A");
        }
    }
}

