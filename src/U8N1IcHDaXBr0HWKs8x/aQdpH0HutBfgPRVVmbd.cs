namespace U8N1IcHDaXBr0HWKs8x
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal static class aQdpH0HutBfgPRVVmbd
    {
        private static SortedList<string, string> x4W2IoBGAbp = new SortedList<string, string>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        static aQdpH0HutBfgPRVVmbd()
        {
            A872IIf1Sry("l", "Left");
            A872IIf1Sry("t", "Top");
            A872IIf1Sry("w", "Width");
            A872IIf1Sry("h", "Height");
            A872IIf1Sry("x", "Text");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void A872IIf1Sry(string  , string  )
        {
            if (!x4W2IoBGAbp.ContainsKey( ))
            {
                x4W2IoBGAbp.Add( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string gOZ2IVIuYlm(string  )
        {
            int num = x4W2IoBGAbp.IndexOfValue( );
            return ((num == -1) ?   : x4W2IoBGAbp.Keys[num]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string V872IgkT0MJ(string  )
        {
            int num = x4W2IoBGAbp.IndexOfKey( );
            return ((num == -1) ?   : x4W2IoBGAbp.Values[num]);
        }
    }
}

