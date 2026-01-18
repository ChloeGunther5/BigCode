namespace FastReport.Barcode
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class BarcodeUPC_A : BarcodeUPC_E0
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void lu3jw8TZg4y(Graphics g, string barData)
        {
            base.kvA8GbTgJ6(g, -8f, -2f, barData.Substring(0, 1), true);
            float num = base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 7));
            base.F3F89q6X86(g, num, base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x1b)), barData.Substring(1, 5));
            num = base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x20));
            base.F3F89q6X86(g, num, base.e728UG1YwH(base.i5p8P0sHAQ.Substring(0, 0x34)), barData.Substring(6, 5));
            num = base.e728UG1YwH(base.i5p8P0sHAQ) + 1f;
            base.kvA8GbTgJ6(g, num, num + 7f, barData.Substring(11, 1), true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            base.q1Z8Sui38C = base.aAy8CWnTZ8(base.q1Z8Sui38C, 12);
            string str = "A0A";
            for (int i = 0; i <= 5; i++)
            {
                string str2 = BarcodeEAN.JYs0ev1TUR[base.rFd8sH3qE0(base.q1Z8Sui38C[i])];
                str = str + ((i == 0) ? base.zjn8E2fcRy(str2) : str2);
            }
            str = str + "0A0A0";
            for (int j = 6; j <= 11; j++)
            {
                string str3 = BarcodeEAN.VSK0WT9Auu[base.rFd8sH3qE0(base.q1Z8Sui38C[j])];
                str = str + ((j == 11) ? base.zjn8E2fcRy(str3) : str3);
            }
            return (str + "A0A");
        }
    }
}

