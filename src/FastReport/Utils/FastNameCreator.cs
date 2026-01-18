namespace FastReport.Utils
{
    using FastReport;
    using System;
    using System.Collections;
    using System.Runtime.CompilerServices;

    public class FastNameCreator
    {
        private Hashtable HUAIm5g6J15 = new Hashtable();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FastNameCreator(ObjectCollection objects)
        {
            foreach (Base base2 in objects)
            {
                string name = base2.Name;
                if (!string.IsNullOrEmpty(name))
                {
                    int num = name.Length - 1;
                    while (true)
                    {
                        if ((num <= 0) || ((name[num] < '0') || (name[num] > '9')))
                        {
                            if ((num < 0) || (num >= (name.Length - 1)))
                            {
                                this.HUAIm5g6J15[name] = 0;
                            }
                            else
                            {
                                string key = name.Substring(0, num + 1);
                                int result = 1;
                                int.TryParse(name.Substring(num + 1), out result);
                                if (this.HUAIm5g6J15.ContainsKey(key))
                                {
                                    int num3 = (int) this.HUAIm5g6J15[key];
                                    if (result < num3)
                                    {
                                        result = num3;
                                    }
                                }
                                this.HUAIm5g6J15[key] = result;
                            }
                            break;
                        }
                        num--;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateUniqueName(Base obj)
        {
            string baseName = obj.BaseName;
            int num = 1;
            if (this.HUAIm5g6J15.ContainsKey(baseName))
            {
                num = ((int) this.HUAIm5g6J15[baseName]) + 1;
            }
            obj.SetName(baseName + num.ToString());
            this.HUAIm5g6J15[baseName] = num;
        }
    }
}

