namespace FastReport.Barcode
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class BarcodeEAN8 : BarcodeEAN
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void lu3jw8TZg4y(Graphics g, string barData)
        {
            float num = base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 3));
            base.F3F89q6X86(g, num, base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 20)), barData.Substring(0, 4));
            num = base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x17));
            base.F3F89q6X86(g, num, base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 40)), barData.Substring(4, 4));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            base.q1Z8Sui38C = base.aAy8CWnTZ8(base.q1Z8Sui38C, 8);
            string str = "A0A";
            for (int i = 0; i <= 3; i++)
            {
                str = str + BarcodeEAN.JYs0ev1TUR[base.rFd8sH3qE0(base.q1Z8Sui38C[i])];
            }
            str = str + "0A0A0";
            for (int j = 4; j <= 7; j++)
            {
                str = str + BarcodeEAN.VSK0WT9Auu[base.rFd8sH3qE0(base.q1Z8Sui38C[j])];
            }
            return (str + "A0A");
        }
    }
}

