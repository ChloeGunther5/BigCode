namespace FastReport.Code
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Text;

    public static class CodeUtils
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool CFO2cvhFRvk(FindTextArgs  )
        {
            if ( .Text[ .StartIndex] != '"')
            {
                return true;
            }
             .StartIndex++;
            while ( .StartIndex <  .Text.Length)
            {
                if (( .Text[ .StartIndex] == '"') && ( .Text[ .StartIndex - 1] != '\\'))
                {
                     .StartIndex++;
                    return true;
                }
                 .StartIndex++;
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool EfN2cNnb8vC(FindTextArgs  , bool  )
        {
            if (! )
            {
                 .StartIndex =  .Text.ToString().IndexOf( .OpenBracket,  .StartIndex);
                if ( .StartIndex == -1)
                {
                    return false;
                }
            }
            int startIndex = 0;
            int num2 = 0;
            while ( .StartIndex <  .Text.Length)
            {
                if (!CFO2cvhFRvk( ))
                {
                    return false;
                }
                if (( .StartIndex +  .OpenBracket.Length) >  .Text.Length)
                {
                    return false;
                }
                if ( .Text.ToString().Substring( .StartIndex,  .OpenBracket.Length) ==  .OpenBracket)
                {
                    if (num2 == 0)
                    {
                        startIndex =  .StartIndex;
                    }
                    num2++;
                }
                else if (( .Text.ToString().Substring( .StartIndex,  .CloseBracket.Length) ==  .CloseBracket) && ((num2 - 1) == 0))
                {
                     .EndIndex =  .StartIndex +  .CloseBracket.Length;
                     .StartIndex = startIndex;
                     .FoundText =  .Text.ToString().Substring( .StartIndex +  .OpenBracket.Length, (( .EndIndex -  .StartIndex) -  .OpenBracket.Length) -  .CloseBracket.Length);
                    return true;
                }
                 .StartIndex++;
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string GetExpression(FindTextArgs args, bool skipStrings) => 
            ((args.StartIndex >= args.Text.Length) || !EfN2cNnb8vC(args, skipStrings)) ? "" : args.FoundText;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string[] GetExpressions(string text, string openBracket, string closeBracket)
        {
            List<string> list = new List<string>();
            FindTextArgs args = new FindTextArgs {
                Text = new StringBuilder(text),
                OpenBracket = openBracket,
                CloseBracket = closeBracket
            };
            while ((args.StartIndex < text.Length) && EfN2cNnb8vC(args, false))
            {
                list.Add(args.FoundText);
                args.StartIndex = args.EndIndex;
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool HNP2cLmbu1D(FindTextArgs  )
        {
            int startIndex =  .StartIndex;
             .StartIndex = 0;
            while ( .StartIndex < startIndex)
            {
                 .StartIndex =  .Text.ToString().IndexOf( .OpenBracket,  .StartIndex);
                if ( .StartIndex == -1)
                {
                    return false;
                }
                if (!EfN2cNnb8vC( , false))
                {
                    return true;
                }
                if (( .StartIndex < startIndex) && ( .EndIndex > startIndex))
                {
                    return true;
                }
                 .StartIndex =  .EndIndex;
            }
            return false;
        }
    }
}

