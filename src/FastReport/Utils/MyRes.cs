namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class MyRes
    {
        private string g8d21JJGL9Y;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MyRes(string category)
        {
            this.g8d21JJGL9Y = category;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string Get(string id) => 
            (id == "") ? Res.Get(this.g8d21JJGL9Y) : Res.Get(this.g8d21JJGL9Y + "," + id);
    }
}

