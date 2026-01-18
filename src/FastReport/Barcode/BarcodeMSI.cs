namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;

    public class BarcodeMSI : LinearBarcodeBase
    {
        private static string[] jIG2y0rcQUx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodeMSI()
        {
            string[] strArray = new string[] { "51515151", "51515160", "51516051", "51516060", "51605151", "51605160", "51606051", "51606060", "60515151" };
            strArray[9] = "60515160";
            jIG2y0rcQUx = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int MPm2ymTxQqh(int  )
        {
            int num = 0;
            while (  > 0)
            {
                num +=   % 10;
                  /= 10;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            string str = "60";
            int num = 0;
            int num2 = 0;
            for (int i = 0; i < base.q1Z8Sui38C.Length; i++)
            {
                if ((i % 2) != 0)
                {
                    num2 = (num2 * 10) + base.rFd8sH3qE0(base.q1Z8Sui38C[i]);
                }
                else
                {
                    num += base.rFd8sH3qE0(base.q1Z8Sui38C[i]);
                }
                str = str + jIG2y0rcQUx[base.rFd8sH3qE0(base.q1Z8Sui38C[i])];
            }
            int index = (this.MPm2ymTxQqh(num2 * 2) + num) % 10;
            if (index > 0)
            {
                index = 10 - index;
            }
            if (base.CalcCheckSum)
            {
                str = str + jIG2y0rcQUx[index];
            }
            return (str + "515");
        }
    }
}

