namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;

    public class BarcodeUPC_E1 : BarcodeUPC_E0
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            base.q1Z8Sui38C = base.aAy8CWnTZ8(base.q1Z8Sui38C, 7);
            int num = base.rFd8sH3qE0(base.q1Z8Sui38C[6]);
            string str = "A0A";
            for (int i = 0; i <= 5; i++)
            {
                if (BarcodeUPC_E0.qkN0wwOW1A[num, i] == "E")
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

