namespace FastReport.Cloud.OAuth
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;

    public static class Parser
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string ejS2Zq2SM3M(string  )
        {
              =  .Trim();
            int index =  .IndexOf("\"");
            int num2 =  .LastIndexOf("\"");
            if ((index != -1) && (num2 != -1))
            {
                  =  .Substring(index + 1, (num2 - index) - 1);
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Dictionary<string, string> g8R2ZKCfOvs(Stream  )
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string str = new StreamReader( ).ReadToEnd();
            if (!string.IsNullOrEmpty(str))
            {
                string[] strArray = str.Split("\r\n".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                int index = 0;
                while (index < strArray.Length)
                {
                    string str2 = strArray[index];
                    int startIndex = str2.IndexOf('{');
                    if (startIndex > -1)
                    {
                        str2 = str2.Remove(startIndex, 1);
                    }
                    startIndex = str2.IndexOf('}');
                    if (startIndex > -1)
                    {
                        str2 = str2.Remove(startIndex, 1);
                    }
                    string[] strArray2 = str2.Split(new char[] { ',' });
                    int num3 = 0;
                    while (true)
                    {
                        if (num3 >= strArray2.Length)
                        {
                            index++;
                            break;
                        }
                        char[] separator = new char[] { ':' };
                        string[] strArray3 = strArray2[num3].Split(separator);
                        if (strArray3.Length == 2)
                        {
                            dictionary.Add(ejS2Zq2SM3M(strArray3[0]), ejS2Zq2SM3M(strArray3[1]));
                        }
                        num3++;
                    }
                }
            }
            return dictionary;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ParseFastCloudToken(Stream stream) => 
            Uri.UnescapeDataString(g8R2ZKCfOvs(stream)["token"]);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ParseGoogleDriveToken(Stream stream) => 
            Uri.UnescapeDataString(g8R2ZKCfOvs(stream)["access_token"]);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ParseSkyDriveToken(Stream stream) => 
            Uri.UnescapeDataString(g8R2ZKCfOvs(stream)["access_token"]);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Token ParseToken(Stream stream)
        {
            Dictionary<string, string> dictionary = WDI2ZD1urBL(stream);
            return new Token(dictionary["oauth_token"], dictionary["oauth_token_secret"]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Dictionary<string, string> WDI2ZD1urBL(Stream  )
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string str = new StreamReader( ).ReadToEnd();
            if (!string.IsNullOrEmpty(str))
            {
                foreach (string str2 in str.Split(new char[] { '&' }))
                {
                    char[] separator = new char[] { '=' };
                    string[] strArray2 = str2.Split(separator);
                    dictionary.Add(strArray2[0], strArray2[1]);
                }
            }
            return dictionary;
        }
    }
}

