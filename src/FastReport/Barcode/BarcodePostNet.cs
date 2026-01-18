namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;

    public class BarcodePostNet : LinearBarcodeBase
    {
        private static string[] WxC8HveujC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodePostNet()
        {
            string[] strArray = new string[] { "5151919191", "9191915151", "9191519151", "9191515191", "9151919151", "9151915191", "9151519191", "5191919151", "5191915191" };
            strArray[9] = "5191519191";
            WxC8HveujC = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            string str = "51";
            for (int i = 0; i < base.q1Z8Sui38C.Length; i++)
            {
                str = str + WxC8HveujC[base.rFd8sH3qE0(base.q1Z8Sui38C[i])];
            }
            return (str + "5");
        }
    }
}

