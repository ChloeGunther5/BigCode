namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;

    public abstract class BarcodeEAN : LinearBarcodeBase
    {
        internal static string[] VSK0WT9Auu;
        internal static string[] JYs0ev1TUR;
        internal static string[] Xlp0bEUHpq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodeEAN()
        {
            string[] strArray = new string[] { "7150", "6160", "6061", "5350", "5071", "5170", "5053", "5251", "5152" };
            strArray[9] = "7051";
            VSK0WT9Auu = strArray;
            string[] strArray2 = new string[] { "2605", "1615", "1516", "0805", "0526", "0625", "0508", "0706", "0607" };
            strArray2[9] = "2506";
            JYs0ev1TUR = strArray2;
            string[] strArray3 = new string[] { "0517", "0616", "1606", "0535", "1705", "0715", "3505", "1525", "2515" };
            strArray3[9] = "1507";
            Xlp0bEUHpq = strArray3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeEAN()
        {
            base.ax28KC29df = 2f;
            base.hxb8ax1IyS = 3f;
        }
    }
}

