namespace v4w3dLPZDfCDBquN9co
{
    using fTDFqV0Vv6euMPUAe1D;
    using QVNKN50n3L7tV174c6x;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using YBtdFhPiot30Sh1RqZv;

    internal class tUylTIPNfaepBmStdN9 : BQhN7CPU8rD30lDg45Y
    {
        private static Dictionary<string, HObawF0Sq2mUq8AriY8> Bs02sRJm751;
        private static string[] LSQ2sCElusL;
        private static string[] p2I2sjUFhiD;
        private static string[] B5u2sEUngbq;
        private static SilE6Y053JnmEt0glLr pwR2sUMPRN1;
        private static SilE6Y053JnmEt0glLr mVZ2s9CBvZP;
        private static SilE6Y053JnmEt0glLr rnA2sGojjf0;
        private static SilE6Y053JnmEt0glLr XG42s3JW1rn;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static tUylTIPNfaepBmStdN9()
        {
            string[] strArray = new string[] { "", "one", "two", "three", "four", "five", "six", "seven", "eight" };
            strArray[9] = "nine";
            strArray[10] = "ten";
            strArray[11] = "eleven";
            strArray[12] = "twelve";
            strArray[13] = "thirteen";
            strArray[14] = "fourteen";
            strArray[15] = "fifteen";
            strArray[0x10] = "sixteen";
            strArray[0x11] = "seventeen";
            strArray[0x12] = "eighteen";
            strArray[0x13] = "nineteen";
            LSQ2sCElusL = strArray;
            string[] strArray2 = new string[] { "", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty" };
            strArray2[9] = "ninety";
            p2I2sjUFhiD = strArray2;
            string[] strArray3 = new string[] { "", "one hundred", "two hundred", "three hundred", "four hundred", "five hundred", "six hundred", "seven hundred", "eight hundred" };
            strArray3[9] = "nine hundred";
            B5u2sEUngbq = strArray3;
            pwR2sUMPRN1 = new SilE6Y053JnmEt0glLr("thousand");
            mVZ2s9CBvZP = new SilE6Y053JnmEt0glLr("million");
            rnA2sGojjf0 = new SilE6Y053JnmEt0glLr("billion");
            XG42s3JW1rn = new SilE6Y053JnmEt0glLr("trillion");
            Bs02sRJm751 = new Dictionary<string, HObawF0Sq2mUq8AriY8>();
            Bs02sRJm751.Add("USD", new HObawF0Sq2mUq8AriY8(new SilE6Y053JnmEt0glLr("dollar", "dollars"), new SilE6Y053JnmEt0glLr("cent", "cents")));
            Bs02sRJm751.Add("EUR", new HObawF0Sq2mUq8AriY8(new SilE6Y053JnmEt0glLr("euro", "euros"), new SilE6Y053JnmEt0glLr("cent", "cents")));
            Bs02sRJm751.Add("GBP", new HObawF0Sq2mUq8AriY8(new SilE6Y053JnmEt0glLr("pound", "pounds"), new SilE6Y053JnmEt0glLr("penny", "pence")));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string cT6jIbjr4oM(bool  , long  ) => 
            p2I2sjUFhiD[(int) ((IntPtr)  )];

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SilE6Y053JnmEt0glLr FBwjIiw24Ru() => 
            pwR2sUMPRN1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string KIMjI5jaFA3() => 
            "zero";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SilE6Y053JnmEt0glLr kT1jIPpMd4S() => 
            rnA2sGojjf0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string MrojI1Qcbqy() => 
            "-";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string oOgjIQtPrew() => 
            "minus";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string QvAjIJhyGU8() => 
            "and ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SilE6Y053JnmEt0glLr rakjIgJ61Vb() => 
            mVZ2s9CBvZP;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string RLIjIRpPauL() => 
            " and ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SilE6Y053JnmEt0glLr rm3jI2HDAa3() => 
            XG42s3JW1rn;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string VaHjISg0IL2(bool  , long  ) => 
            LSQ2sCElusL[(int) ((IntPtr)  )];

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override HObawF0Sq2mUq8AriY8 wMqjIWh0ALP(string  )
        {
              =  .ToUpper();
            if (  == "CAD")
            {
                  = "USD";
            }
            return Bs02sRJm751[ ];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string xGVjIO1Lr8L(bool  , long  ) => 
            B5u2sEUngbq[(int) ((IntPtr) (  / ((long) 100)))];
    }
}

