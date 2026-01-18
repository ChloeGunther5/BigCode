namespace FastReport
{
    using System;
    using System.Runtime.CompilerServices;

    public class DatabaseLoginEventArgs
    {
        private string uCCR3HDixE;
        private string fMQRWqEryc;
        private string gHsRe8gptJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DatabaseLoginEventArgs(string connectionString)
        {
            this.uCCR3HDixE = connectionString;
            this.fMQRWqEryc = "";
            this.gHsRe8gptJ = "";
        }

        public string ConnectionString
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uCCR3HDixE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uCCR3HDixE = value;
        }

        public string UserName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fMQRWqEryc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fMQRWqEryc = value;
        }

        public string Password
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gHsRe8gptJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gHsRe8gptJ = value;
        }
    }
}

