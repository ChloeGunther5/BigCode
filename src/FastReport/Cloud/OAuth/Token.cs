namespace FastReport.Cloud.OAuth
{
    using System;
    using System.Runtime.CompilerServices;

    public class Token
    {
        private string vvN2Zhc8iZr;
        private string CZp2ZFGC70L;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Token(string tokenKey, string tokenSecret)
        {
            this.vvN2Zhc8iZr = tokenKey;
            this.CZp2ZFGC70L = tokenSecret;
        }

        public string TokenKey
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vvN2Zhc8iZr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vvN2Zhc8iZr = value;
        }

        public string TokenSecret
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CZp2ZFGC70L;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CZp2ZFGC70L = value;
        }
    }
}

