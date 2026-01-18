namespace jk9JCEWEYuQTqAPlfXM
{
    using aEdUXFHJ4RTu8lfSuSU;
    using FastReport.Barcode;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal static class fX3jFhWZvaZoFmgpUtb
    {
        public static readonly ag69ucWKw7NWActs3wE[] JnLI6SNth41;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static fX3jFhWZvaZoFmgpUtb()
        {
            ag69ucWKw7NWActs3wE[] weArray = new ag69ucWKw7NWActs3wE[0x18];
            weArray[0] = new ag69ucWKw7NWActs3wE(typeof(Barcode2of5Interleaved), "2/5 Interleaved");
            weArray[1] = new ag69ucWKw7NWActs3wE(typeof(Barcode2of5Industrial), "2/5 Industrial");
            weArray[2] = new ag69ucWKw7NWActs3wE(typeof(Barcode2of5Matrix), "2/5 Matrix");
            weArray[3] = new ag69ucWKw7NWActs3wE(typeof(BarcodeCodabar), "Codabar");
            weArray[4] = new ag69ucWKw7NWActs3wE(typeof(Barcode128), "Code128");
            weArray[5] = new ag69ucWKw7NWActs3wE(typeof(Barcode39), "Code39");
            weArray[6] = new ag69ucWKw7NWActs3wE(typeof(Barcode39Extended), "Code39 Extended");
            weArray[7] = new ag69ucWKw7NWActs3wE(typeof(Barcode93), "Code93");
            weArray[8] = new ag69ucWKw7NWActs3wE(typeof(Barcode93Extended), "Code93 Extended");
            weArray[9] = new ag69ucWKw7NWActs3wE(typeof(BarcodeEAN8), "EAN8");
            weArray[10] = new ag69ucWKw7NWActs3wE(typeof(BarcodeEAN13), "EAN13");
            weArray[11] = new ag69ucWKw7NWActs3wE(typeof(BarcodeMSI), "MSI");
            weArray[12] = new ag69ucWKw7NWActs3wE(typeof(BarcodePostNet), "PostNet");
            weArray[13] = new ag69ucWKw7NWActs3wE(typeof(BarcodeUPC_A), "UPC-A");
            weArray[14] = new ag69ucWKw7NWActs3wE(typeof(BarcodeUPC_E0), "UPC-E0");
            weArray[15] = new ag69ucWKw7NWActs3wE(typeof(BarcodeUPC_E1), "UPC-E1");
            weArray[0x10] = new ag69ucWKw7NWActs3wE(typeof(BarcodeSupplement2), "Supplement 2");
            weArray[0x11] = new ag69ucWKw7NWActs3wE(typeof(BKGxsqHFA8mRK2BVqVA), "Supplement 5");
            weArray[0x12] = new ag69ucWKw7NWActs3wE(typeof(BarcodePDF417), "PDF417");
            weArray[0x13] = new ag69ucWKw7NWActs3wE(typeof(BarcodeDatamatrix), "Datamatrix");
            weArray[20] = new ag69ucWKw7NWActs3wE(typeof(BarcodeQR), "QR Code");
            weArray[0x15] = new ag69ucWKw7NWActs3wE(typeof(BarcodeAztec), "Aztec");
            weArray[0x16] = new ag69ucWKw7NWActs3wE(typeof(BarcodePlessey), "Plessey");
            weArray[0x17] = new ag69ucWKw7NWActs3wE(typeof(BarcodeEAN128), "GS1-128 (UCC/EAN-128)");
            JnLI6SNth41 = weArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string d8lI6nLVWuD(Type  )
        {
            foreach (ag69ucWKw7NWActs3wE we in JnLI6SNth41)
            {
                if (we.zwKI67nAAIP ==  )
                {
                    return we.BhCI64ngYis;
                }
            }
            return "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Type LZJI6XLOV22(string  )
        {
            foreach (ag69ucWKw7NWActs3wE we in JnLI6SNth41)
            {
                if (we.BhCI64ngYis ==  )
                {
                    return we.zwKI67nAAIP;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string[] xV6I6MDbacf()
        {
            List<string> list = new List<string>();
            MyRes res = new MyRes("ComponentMenu,Barcode,Barcodes");
            for (int i = 0; i < JnLI6SNth41.Length; i++)
            {
                list.Add(res.Get("Barcode" + i.ToString()));
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string[] yHxI6ikul9Z()
        {
            List<string> list = new List<string>();
            foreach (ag69ucWKw7NWActs3wE we in JnLI6SNth41)
            {
                list.Add(we.BhCI64ngYis);
            }
            return list.ToArray();
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct ag69ucWKw7NWActs3wE
        {
            public Type zwKI67nAAIP;
            public string BhCI64ngYis;
            [MethodImpl(MethodImplOptions.NoInlining)]
            public ag69ucWKw7NWActs3wE(Type  , string  )
            {
                this.zwKI67nAAIP =  ;
                this.BhCI64ngYis =  ;
            }
        }
    }
}

