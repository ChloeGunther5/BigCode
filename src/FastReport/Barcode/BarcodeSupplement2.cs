namespace FastReport.Barcode
{
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class BarcodeSupplement2 : BarcodeUPC_E0
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeSupplement2()
        {
            base.qUd8qAbpNa = true;
            base.a3E8mrhagR = 0f;
            base.nAN80HFd7l = 0f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void lu3jw8TZg4y(Graphics g, string barData)
        {
            base.F3F89q6X86(g, 0f, base.vnM8wdtnnc.Width, barData);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string Vsx0hAkhp1(string  )
        {
            int num = 0;
            string str =  .Substring(0,  .Length - 1);
            int length = str.Length;
            for (int i = 0; i < str.Length; i++)
            {
                char ch = str[i];
                num += int.Parse(ch.ToString()) * (((length % 2) == 0) ? 9 : 3);
                length--;
            }
            num = ((num % 10) % 10) % 10;
            return (str + num.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            string str;
            base.q1Z8Sui38C = base.t6G8tMB6f1(2);
            switch ((int.Parse(base.q1Z8Sui38C) % 4))
            {
                case 0:
                    str = "oo";
                    break;

                case 1:
                    str = "oE";
                    break;

                case 2:
                    str = "Eo";
                    break;

                case 3:
                    str = "EE";
                    break;

                default:
                    str = "";
                    break;
            }
            string str2 = this.Vsx0hAkhp1(base.q1Z8Sui38C + "0");
            string str3 = "506";
            for (int i = 0; i <= 1; i++)
            {
                if (str[i] != 'E')
                {
                    str3 = str3 + BarcodeEAN.JYs0ev1TUR[base.rFd8sH3qE0(str2[i])];
                }
                else
                {
                    for (int j = 0; j <= 3; j++)
                    {
                        str3 = str3 + BarcodeEAN.VSK0WT9Auu[base.rFd8sH3qE0(str2[i])][3 - j];
                    }
                }
                if (i < 1)
                {
                    str3 = str3 + "05";
                }
            }
            return str3;
        }
    }
}

