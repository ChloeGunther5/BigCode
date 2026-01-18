namespace Vq5ceLfP8YnqSCuwcwy
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal static class sSm26Cf6xvYvivLBfN6
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string BniIs9FpbSv(Dictionary<string, string> WuMsA3fAm6qmEk7gOHS)
        {
            StringBuilder builder = new StringBuilder();
            string format = "{0}={1}";
            bool flag = true;
            foreach (KeyValuePair<string, string> pair in WuMsA3fAm6qmEk7gOHS)
            {
                builder.AppendFormat(format, pair.Key, pair.Value);
                if (flag)
                {
                    format = "&{0}={1}";
                    flag = false;
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string I1MIsUTOwBy(string  )
        {
            StringBuilder builder = new StringBuilder();
            StringReader reader = new StringReader( );
            for (int i = reader.Read(); i != -1; i = reader.Read())
            {
                if ((((i >= 0x30) && (i <= 0x39)) || ((i >= 0x41) && (i <= 90))) || ((i >= 0x61) && (i <= 0x7a)))
                {
                    builder.Append((char) i);
                }
                else if (i == 0x20)
                {
                    builder.Append("+");
                }
                else
                {
                    builder.AppendFormat("%{0:x2}", i);
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Xq0IsGnPHCi(string  ) => 
            Uri.UnescapeDataString( );
    }
}

