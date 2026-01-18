namespace aEdUXFHJ4RTu8lfSuSU
{
    using FastReport.Barcode;
    using System;
    using System.Runtime.CompilerServices;

    internal class BKGxsqHFA8mRK2BVqVA : BarcodeSupplement2
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            base.q1Z8Sui38C = base.t6G8tMB6f1(5);
            string str = base.Vsx0hAkhp1(base.q1Z8Sui38C + "0");
            char ch = str[5];
            string str2 = "506";
            for (int i = 0; i <= 4; i++)
            {
                if (BarcodeUPC_E0.qkN0wwOW1A[base.rFd8sH3qE0(ch), i] != "E")
                {
                    str2 = str2 + BarcodeEAN.JYs0ev1TUR[base.rFd8sH3qE0(str[i])];
                }
                else
                {
                    for (int j = 0; j <= 3; j++)
                    {
                        str2 = str2 + BarcodeEAN.VSK0WT9Auu[base.rFd8sH3qE0(str[i])][3 - j];
                    }
                }
                if (i < 4)
                {
                    str2 = str2 + "05";
                }
            }
            return str2;
        }
    }
}

