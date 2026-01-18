namespace FastReport.Map
{
    using lmb5ZnqVOgWWlyoge4T;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Text;

    [TypeConverter(typeof(ajNJ42q5lXA0qTZREAA))]
    public class ShapeSpatialData
    {
        private Dictionary<string, string> aQi20cpoZkM = new Dictionary<string, string>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(ShapeSpatialData src)
        {
            this.lBZ20r35U2r(src.Sdw20us3aq2());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public List<string> GetKeys()
        {
            List<string> list = new List<string>();
            foreach (string str in this.aQi20cpoZkM.Keys)
            {
                list.Add(str);
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetValue(string key) => 
            !this.aQi20cpoZkM.ContainsKey(key) ? "" : this.aQi20cpoZkM[key];

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool IsEqual(ShapeSpatialData src) => 
            (src != null) ? (this.Sdw20us3aq2() == src.Sdw20us3aq2()) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void lBZ20r35U2r(string  )
        {
            this.aQi20cpoZkM.Clear();
            if (!string.IsNullOrEmpty( ))
            {
                string[] separator = new string[] { "\r\n" };
                foreach (string str in  .Split(separator, StringSplitOptions.None))
                {
                    char[] chArray = new char[] { '=' };
                    string[] strArray2 = str.Split(chArray);
                    if ((strArray2 != null) && (strArray2.Length == 2))
                    {
                        this.aQi20cpoZkM.Add(strArray2[0], strArray2[1]);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string Sdw20us3aq2()
        {
            StringBuilder builder = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in this.aQi20cpoZkM)
            {
                builder.Append(pair.Key).Append("=").Append(pair.Value).Append("\r\n");
            }
            if (builder.Length > 2)
            {
                builder.Remove(builder.Length - 2, 2);
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetValue(string key, string value)
        {
            this.aQi20cpoZkM[key] = value;
        }
    }
}

