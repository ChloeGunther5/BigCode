namespace TkpqkTeOgFVop0egfK
{
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class IRweb2vTKa5jdrOYm6
    {
        private List<int> t4SVjG57rG = new List<int>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public IRweb2vTKa5jdrOYm6(Report  , int  )
        {
            int count =  .PreparedPages.Count;
            if ( .PrintSettings.PageRange == PageRange.Current)
            {
                this.t4SVjG57rG.Add(  - 1);
            }
            else if (!this.F9mVt3poWI( .PrintSettings.PageNumbers, count))
            {
                for (int i = 0; i < count; i++)
                {
                    this.t4SVjG57rG.Add(i);
                }
            }
            if ( .PrintSettings.PrintPages == PrintPages.Odd)
            {
                int index = 0;
                while (index < this.t4SVjG57rG.Count)
                {
                    if ((this.t4SVjG57rG[index] % 2) == 0)
                    {
                        index++;
                        continue;
                    }
                    this.t4SVjG57rG.RemoveAt(index);
                }
            }
            else if ( .PrintSettings.PrintPages == PrintPages.Even)
            {
                int index = 0;
                while (index < this.t4SVjG57rG.Count)
                {
                    if ((this.t4SVjG57rG[index] % 2) != 0)
                    {
                        index++;
                        continue;
                    }
                    this.t4SVjG57rG.RemoveAt(index);
                }
            }
            if ( .PrintSettings.Reverse)
            {
                this.t4SVjG57rG.Reverse();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool F9mVt3poWI(string  , int  )
        {
            this.t4SVjG57rG.Clear();
            string str =  .Replace(" ", "");
            if (str == "")
            {
                return false;
            }
            if (str[str.Length - 1] == '-')
            {
                str = str +  .ToString();
            }
            str = str + ',';
            int num = 0;
            int startIndex = 0;
            int num3 = 0;
            int num4 = 0;
            bool flag = false;
            while (num < str.Length)
            {
                if (str[num] != ',')
                {
                    if (str[num] == '-')
                    {
                        flag = true;
                        num3 = int.Parse(str.Substring(startIndex, num - startIndex));
                        startIndex = num + 1;
                    }
                }
                else
                {
                    num4 = int.Parse(str.Substring(startIndex, num - startIndex));
                    startIndex = num + 1;
                    if (!flag)
                    {
                        this.t4SVjG57rG.Add(num4 - 1);
                    }
                    else
                    {
                        while (num3 <= num4)
                        {
                            this.t4SVjG57rG.Add(num3 - 1);
                            num3++;
                        }
                    }
                    flag = false;
                }
                num++;
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Qb7VRQKZ1q(ref int  )
        {
            if (this.t4SVjG57rG.Count == 0)
            {
                return false;
            }
              = this.t4SVjG57rG[0];
            this.t4SVjG57rG.RemoveAt(0);
            return true;
        }

        public int Count =>
            this.t4SVjG57rG.Count;
    }
}

