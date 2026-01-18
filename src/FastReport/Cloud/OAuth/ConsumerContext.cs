namespace FastReport.Cloud.OAuth
{
    using System;
    using System.Runtime.CompilerServices;

    public class ConsumerContext
    {
        private string B8t2De3wGSe;
        private string DSB2DbrCoTY;
        private string wuI2DwNTLqy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ConsumerContext(string consumerKey, string consumerSecret)
        {
            this.B8t2De3wGSe = consumerKey;
            this.DSB2DbrCoTY = consumerSecret;
            this.wuI2DwNTLqy = "HMAC-SHA1";
        }

        public string ConsumerKey =>
            this.B8t2De3wGSe;

        public string ConsumerSecret =>
            this.DSB2DbrCoTY;

        public string SignatureMethod =>
            this.wuI2DwNTLqy;
    }
}

