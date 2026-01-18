namespace nsrMUNap7vT4KGFhpf8
{
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class a56A5ka9aoqNyxeloeK : CheckedListBox
    {
        private Type MZdIgImRLP7;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public a56A5ka9aoqNyxeloeK()
        {
            base.BorderStyle = BorderStyle.None;
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            base.CheckOnClick = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void JILIgZB3OpZ(Enum  )
        {
            this.MZdIgImRLP7 =  .GetType();
            string[] names = Enum.GetNames(this.MZdIgImRLP7);
            Array values = Enum.GetValues(this.MZdIgImRLP7);
            int num = (int) Enum.ToObject(this.MZdIgImRLP7,  );
            float num2 = 0f;
            for (int i = 0; i < names.Length; i++)
            {
                int num4 = (int) values.GetValue(i);
                if ((num4 != 0) && ((num4 & 3) != 3))
                {
                    base.Items.Add(names[i]);
                    base.SetItemChecked(base.Items.Count - 1, (num & num4) != 0);
                    float width = FNF0rwJJ4ldsuMELpeu.dbIISTBLakE(names[i]).Width;
                    if (width > num2)
                    {
                        num2 = width;
                    }
                }
            }
            base.Width = ((int) num2) + 20;
            base.Height = (base.Items.Count + 1) * (FNF0rwJJ4ldsuMELpeu.QudISKcRn2i() + 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Enum LZHIIz4Rmtt()
        {
            string str = "";
            foreach (object obj2 in base.CheckedItems)
            {
                str = str + ((string) obj2) + ", ";
            }
            if (str == "")
            {
                return (Enum) Enum.ToObject(this.MZdIgImRLP7, 0);
            }
            str = str.Remove(str.Length - 2);
            return (Enum) Enum.Parse(this.MZdIgImRLP7, str);
        }
    }
}

