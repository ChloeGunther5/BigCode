namespace Lc241bq7BNTuAqVwrM2
{
    using GiquxiqxoQIJI87ykVg;
    using System;
    using System.Runtime.CompilerServices;

    internal class JXVmcoqTmNUZt4VfPso : X2Nm0bqsJUECI6bJ3VH
    {
        public string BEN2qo1c6d2;
        public DateTime VvD2qp1QWZG;
        public DateTime h5n2qY4l8kD;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public JXVmcoqTmNUZt4VfPso()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public JXVmcoqTmNUZt4VfPso(string  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void frijmg3MGgt(string  )
        {
            string[] separator = new string[] { "\n" };
            string str = "";
            string str2 = "";
            foreach (string str3 in  .Split(separator, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] strArray5 = new string[] { ":" };
                string[] strArray2 = str3.Split(strArray5, 2, StringSplitOptions.None);
                string str4 = strArray2[0];
                if (str4 != null)
                {
                    if (str4 == "SUMMARY")
                    {
                        this.BEN2qo1c6d2 = strArray2[1];
                    }
                    else if (str4 == "DTSTART")
                    {
                        str = strArray2[1];
                    }
                    else if (str4 == "DTEND")
                    {
                        str2 = strArray2[1];
                    }
                }
            }
            this.VvD2qp1QWZG = new DateTime(int.Parse(str.Substring(0, 4)), int.Parse(str.Substring(4, 2)), int.Parse(str.Substring(6, 2)), int.Parse(str.Substring(9, 2)), int.Parse(str.Substring(11, 2)), int.Parse(str.Substring(13, 2)));
            this.h5n2qY4l8kD = new DateTime(int.Parse(str2.Substring(0, 4)), int.Parse(str2.Substring(4, 2)), int.Parse(str2.Substring(6, 2)), int.Parse(str2.Substring(9, 2)), int.Parse(str2.Substring(11, 2)), int.Parse(str2.Substring(13, 2)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string zvrjmiok5lI()
        {
            string[] strArray = new string[] { "BEGIN:VEVENT\nSUMMARY:", this.BEN2qo1c6d2, "\nDTSTART:", this.VvD2qp1QWZG.Year.ToString("D4"), this.VvD2qp1QWZG.Month.ToString("D2"), this.VvD2qp1QWZG.Day.ToString("D2"), "T", this.VvD2qp1QWZG.Hour.ToString("D2"), this.VvD2qp1QWZG.Minute.ToString("D2") };
            strArray[9] = this.VvD2qp1QWZG.Second.ToString("D2");
            strArray[10] = "Z\nDTEND:";
            strArray[11] = this.h5n2qY4l8kD.Year.ToString("D4");
            strArray[12] = this.h5n2qY4l8kD.Month.ToString("D2");
            strArray[13] = this.h5n2qY4l8kD.Day.ToString("D2");
            strArray[14] = "T";
            strArray[15] = this.h5n2qY4l8kD.Hour.ToString("D2");
            strArray[0x10] = this.h5n2qY4l8kD.Minute.ToString("D2");
            strArray[0x11] = this.h5n2qY4l8kD.Second.ToString("D2");
            strArray[0x12] = "Z\nEND:VEVENT";
            return string.Concat(strArray);
        }
    }
}

