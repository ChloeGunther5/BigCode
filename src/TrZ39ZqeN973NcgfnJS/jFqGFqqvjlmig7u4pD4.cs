namespace TrZ39ZqeN973NcgfnJS
{
    using GiquxiqxoQIJI87ykVg;
    using System;
    using System.Runtime.CompilerServices;

    internal class jFqGFqqvjlmig7u4pD4 : X2Nm0bqsJUECI6bJ3VH
    {
        public string f3y2qArSPkw;
        public string e472qlEd8Q0;
        public string Lkr2qksS1bn;
        public bool tHt2q8wslrh;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public jFqGFqqvjlmig7u4pD4()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public jFqGFqqvjlmig7u4pD4(string  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void frijmg3MGgt(string  )
        {
            string[] separator = new string[] { "WIFI:T:", ";S:", ";P:", ";H:", ";;" };
            string[] strArray =  .Split(separator, StringSplitOptions.None);
            this.f3y2qArSPkw = (strArray[1] == "nopass") ? "unencrypted" : strArray[1];
            this.e472qlEd8Q0 = strArray[2];
            this.Lkr2qksS1bn = strArray[3];
            this.tHt2q8wslrh = strArray[4] == "true;";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string zvrjmiok5lI()
        {
            string[] strArray = new string[] { "WIFI:T:" };
            strArray[1] = (this.f3y2qArSPkw == "unencrypted") ? "nopass" : this.f3y2qArSPkw;
            strArray[2] = ";S:";
            strArray[3] = this.e472qlEd8Q0;
            strArray[4] = ";P:";
            strArray[5] = (this.f3y2qArSPkw == "unencrypted") ? "" : this.Lkr2qksS1bn;
            strArray[6] = this.tHt2q8wslrh ? ";H:true;" : ";;";
            return string.Concat(strArray);
        }
    }
}

