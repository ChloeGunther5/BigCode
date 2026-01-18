namespace UDVCqqf7l4GPQkmaFZk
{
    using FastReport;
    using FastReport.Format;
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Globalization;
    using System.IO;
    using System.IO.Compression;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;

    internal static class w263TxfTVOCeGs55XTA
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void A6VIEUgVDcD(Stream  , byte  )
        {
             .WriteByte( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string avUIEDjAR9o(byte[]  )
        {
            StringBuilder builder = new StringBuilder( .Length);
            foreach (byte num in  )
            {
                builder.Append((char) num);
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string AW1IEWoGZ9x(string  )
        {
            StringBuilder builder = new StringBuilder( .Length * 2);
            foreach (char ch in  )
            {
                builder.Append(((byte) ch).ToString("X2"));
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static byte[] awNIEFN2vEp(string  )
        {
            byte[] buffer = new byte[ .Length * 2];
            for (int i = 0; i <  .Length; i++)
            {
                buffer[i] = (byte) ( [i] >> 8);
                buffer[i + 1] = (byte)  [i];
            }
            return buffer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string DKGIETVdwkE(byte[]  )
        {
            StringBuilder builder = new StringBuilder((int) ( .Length * 1.3));
            int num = 0;
            foreach (byte num2 in  )
            {
                if (num > 0x49)
                {
                    num = 0;
                    builder.Append("=").AppendLine();
                }
                if ((num2 >= 9) && ((num2 != 0x3d) && (num2 <= 0x7e)))
                {
                    builder.Append((char) num2);
                    num++;
                }
                else
                {
                    builder.Append("=").Append("0123456789ABCDEF"[num2 >> 4].ToString()).Append("0123456789ABCDEF"[num2 & 15].ToString());
                    num += 3;
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Color EMUIEK4iPFK(Color  , Color  ) => 
            Color.FromArgb(0xff, ( .R +  .R) / 2, ( .G +  .G) / 2, ( .B +  .B) / 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string exqIERoYeuq(string  , bool  ) => 
            LcXIELy1lDY( ,  , (HtjwTZfviFHSt2OqDLU) 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static Color FaTIEqwDCjK(FillBase  ) => 
            !(  is SolidFill) ? (!(  is GlassFill) ? (!(  is HatchFill) ? (!(  is PathGradientFill) ? (!(  is LinearGradientFill) ? Color.White : EMUIEK4iPFK((  as LinearGradientFill).StartColor, (  as LinearGradientFill).EndColor)) : (  as PathGradientFill).CenterColor) : (  as HatchFill).BackColor) : (  as GlassFill).Color) : (  as SolidFill).Color;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string fvIIE3M1TYK(string  )
        {
            StringBuilder builder = new StringBuilder( .Length);
            int num2 = 0;
            int num =  .Length - 1;
            while (num >= 0)
            {
                builder.Append( [num]);
                num--;
                num2++;
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool G9PIE7bnAQd(string  , FormatBase  , out DateTime  )
        {
              = DateTime.MinValue;
            return ((  is DateFormat) && DateTime.TryParse( , CultureInfo.CurrentCulture.DateTimeFormat, DateTimeStyles.None, out  ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static StringBuilder h2uIEe0cvPl(string  )
        {
            StringBuilder builder = new StringBuilder( .Length * 2);
            foreach (char ch in  )
            {
                builder.Append(((ushort) ch).ToString("X4"));
            }
            return builder;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string iaXIE1yRMo4(Color  )
        {
            string[] strArray = new string[] { "#",  .R.ToString("X2"),  .G.ToString("X2"),  .B.ToString("X2") };
            return string.Join(string.Empty, strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static byte[] iYFIEhsUd9v(string  )
        {
            byte[] buffer = new byte[ .Length];
            for (int i = 0; i <  .Length; i++)
            {
                buffer[i] = (byte)  [i];
            }
            return buffer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string kE0IEtOARbc(string  , bool  ) => 
            LcXIELy1lDY( ,  , (HtjwTZfviFHSt2OqDLU) 1);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string KFAIEaa2Hyx(DateTime  )
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendFormat("{0:R}",  );
            int hours = TimeZone.CurrentTimeZone.GetUtcOffset( ).Hours;
            int minutes = TimeZone.CurrentTimeZone.GetUtcOffset( ).Minutes;
            if ((hours == 0) && (minutes == 0))
            {
                return builder.ToString();
            }
            string newValue = (((hours < 0) || (minutes < 0)) ? "" : "+") + hours.ToString("00") + minutes.ToString("00");
            return builder.ToString().Replace("GMT", newValue);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string LcXIELy1lDY(string  , bool  , HtjwTZfviFHSt2OqDLU  )
        {
            StringBuilder builder = new StringBuilder( .Length);
            if (( .Trim().Length == 0) && (  == ((HtjwTZfviFHSt2OqDLU) 0)))
            {
                builder.Append("&nbsp;");
            }
            else
            {
                int length =  .Length;
                for (int i = 0; i < length; i++)
                {
                    string str = string.Empty;
                    bool flag = false;
                    if (  && ( [i] == '<'))
                    {
                        if ((i + 3) <=  .Length)
                        {
                            str =  .Substring(i, 3).ToLower();
                            flag = ((str == "<b>") || (str == "<i>")) || (str == "<u>");
                            if (flag)
                            {
                                i += 3;
                            }
                        }
                        if (!flag && (((i + 4) <=  .Length) && ( [i + 1] == '/')))
                        {
                            str =  .Substring(i, 4).ToLower();
                            flag = ((str == "</b>") || (str == "</i>")) || (str == "</u>");
                            if (flag)
                            {
                                i += 4;
                            }
                        }
                        if (!flag && ((i + 5) <=  .Length))
                        {
                            str =  .Substring(i, 5).ToLower();
                            flag = (str == "<sub>") || (str == "<sup>");
                            if (flag)
                            {
                                i += 5;
                            }
                        }
                        if (!flag && (((i + 6) <=  .Length) && ( [i + 1] == '/')))
                        {
                            flag = true;
                            str =  .Substring(i, 6).ToLower();
                            flag = (str == "</sub>") || (str == "</sup>");
                            if (flag)
                            {
                                i += 6;
                            }
                        }
                        if (!flag && ((i + 8) <=  .Length))
                        {
                            flag =  .Substring(i, 8).ToLower() == "<strike>";
                            if (flag)
                            {
                                i += 8;
                            }
                        }
                        if (!flag && ((i + 9) <=  .Length))
                        {
                            flag =  .Substring(i, 9).ToLower() == "</strike>";
                            if (flag)
                            {
                                i += 9;
                            }
                        }
                        if (!flag && (((i + 12) <  .Length) && ( .Substring(i, 12).ToLower() == "<font color=")))
                        {
                            int startIndex = i + 12;
                            int num4 = startIndex;
                            while (true)
                            {
                                if ((num4 >=  .Length) || ( [num4] == '>'))
                                {
                                    if (num4 <  .Length)
                                    {
                                        str =  .Substring(i, 12) + "\"" +  .Substring(startIndex, num4 - startIndex) + "\">";
                                        i = num4 + 1;
                                        flag = true;
                                    }
                                    break;
                                }
                                num4++;
                            }
                        }
                        if (!flag && ((i + 7) <=  .Length))
                        {
                            str =  .Substring(i, 7).ToLower();
                            flag = str == "</font>";
                            if (flag)
                            {
                                i += 7;
                            }
                        }
                    }
                    if (flag)
                    {
                        builder.Append(CultureInfo.InvariantCulture.TextInfo.ToTitleCase(str));
                        i--;
                    }
                    else if ( [i] == '&')
                    {
                        builder.Append("&amp;");
                    }
                    else if ((i < ( .Length - 1)) && (( [i] == '\r') && ( [i + 1] == '\n')))
                    {
                        if (  == ((HtjwTZfviFHSt2OqDLU) 1))
                        {
                            builder.Append("&#10;");
                        }
                        else if (  == ((HtjwTZfviFHSt2OqDLU) 2))
                        {
                            builder.Append("<text:line-break />");
                        }
                        else
                        {
                            builder.Append("<br>");
                        }
                        i++;
                    }
                    else if ( [i] == '"')
                    {
                        builder.Append("&quot;");
                    }
                    else if ( [i] == '<')
                    {
                        builder.Append("&lt;");
                    }
                    else if ( [i] == '>')
                    {
                        builder.Append("&gt;");
                    }
                    else
                    {
                        builder.Append( [i]);
                    }
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string LYQIEsnjbdU(string  , bool  ) => 
            LcXIELy1lDY( ,  , (HtjwTZfviFHSt2OqDLU) 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long mDGIEGo3bI5(long  , byte[]  , int  , int  )
        {
            if (  == null)
            {
                return 1L;
            }
            long num =   & 0xffffL;
            long num2 = (  >> 0x10) & 0xffffL;
            while (  > 0)
            {
                int num3 = (  < 0x15b0) ?   : 0x15b0;
                  -= num3;
                while (true)
                {
                    if (num3 < 0x10)
                    {
                        if (num3 != 0)
                        {
                            do
                            {
                                num +=  [ ++] & 0xff;
                                num2 += num;
                            }
                            while (--num3 != 0);
                        }
                        num = num % 0xfff1L;
                        num2 = num2 % 0xfff1L;
                        break;
                    }
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num +=  [ ++] & 0xff;
                    num2 = (((((((((((((((num2 + num) + num) + num) + num) + num) + num) + num) + num) + num) + num) + num) + num) + num) + num) + num) + num;
                    num3 -= 0x10;
                }
            }
            return ((num2 << 0x10) | num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string mSCIEvQCEDC(ushort  ) => 
            new StringBuilder(4).Append(OjjIEOU5Qip((byte) ((  >> 8) & 0xff))).Append(OjjIEOU5Qip((byte) (  & 0xff))).ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void NogIEjc8Wcx(Stream  , string  )
        {
            byte[] bytes = Encoding.UTF8.GetBytes( );
             .Write(bytes, 0, bytes.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string OjjIEOU5Qip(byte  ) => 
            new string(new char[] { "0123456789ABCDEF"[  >> 4], "0123456789ABCDEF"[  & 15] });

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void phZIEwZafJd(Stream  , Stream  )
        {
            int num2;
             .Position = 0L;
            int count = 0x800;
            byte[] buffer = new byte[count];
            while ((num2 =  .Read(buffer, 0, count)) > 0)
            {
                 .Write(buffer, 0, num2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string RHtIEPwBe2J(string  )
        {
              =  .Replace(@"\", "/");
            return (! .StartsWith("/") ?   :  .Remove(0, 1));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string RqRIECOR2Ur(string  )
        {
            StringBuilder builder = new StringBuilder();
            int num = 0;
            goto TR_000C;
        TR_0001:
            num++;
            goto TR_000C;
        TR_0002:
            builder.Append( [num]);
            goto TR_0001;
        TR_0003:
            builder.Append("%" + OjjIEOU5Qip((byte)  [num]));
            goto TR_0001;
        TR_000C:
            while (true)
            {
                if (num >=  .Length)
                {
                    return builder.ToString();
                }
                char ch =  [num];
                if (ch > '&')
                {
                    switch (ch)
                    {
                        case ';':
                        case '<':
                        case '>':
                        case '?':
                            break;

                        case '=':
                            goto TR_0002;

                        default:
                            if (ch == '\\')
                            {
                                builder.Append("/");
                                goto TR_0001;
                            }
                            else
                            {
                                switch (ch)
                                {
                                    case '{':
                                    case '}':
                                        break;

                                    default:
                                        goto TR_0002;
                                }
                            }
                            break;
                    }
                    goto TR_0003;
                }
                else if ((ch == ' ') || (ch == '&'))
                {
                    goto TR_0003;
                }
                break;
            }
            goto TR_0002;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ImageCodecInfo saBIEmAbjQu(string  )
        {
            foreach (ImageCodecInfo info in ImageCodecInfo.GetImageEncoders())
            {
                if (info.MimeType ==  )
                {
                    return info;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void TD4IE01O0rT(Image  , Stream  , int  )
        {
            ImageCodecInfo encoder = saBIEmAbjQu("image/jpeg");
            EncoderParameters encoderParams = new EncoderParameters();
            encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, (long)  );
             .Save( , encoder, encoderParams);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string TdXIE4JytlO(FormatBase  )
        {
            if (!(  is CurrencyFormat))
            {
                if (!(  is NumberFormat))
                {
                    return "";
                }
                NumberFormatInfo info2 = (  as NumberFormat).tkegST9BVxA();
                string str5 = "#,##0";
                if (info2.NumberDecimalDigits > 0)
                {
                    str5 = str5 + ".";
                    for (int i = 0; i < info2.NumberDecimalDigits; i++)
                    {
                        str5 = str5 + "0";
                    }
                }
                string str6 = "";
                string str7 = "";
                str6 = str5;
                switch (info2.NumberNegativePattern)
                {
                    case 0:
                        str7 = "(" + str5 + ")";
                        break;

                    case 1:
                        str7 = "-" + str5;
                        break;

                    case 2:
                        str7 = "- " + str5;
                        break;

                    case 3:
                        str7 = str5 + "-";
                        break;

                    case 4:
                        str7 = str5 + " -";
                        break;

                    default:
                        break;
                }
                return (str6 + ";" + str7);
            }
            NumberFormatInfo info = (  as CurrencyFormat).WUOI1qUH4mg();
            string str = "#,##0";
            if (info.CurrencyDecimalDigits > 0)
            {
                str = str + ".";
                for (int i = 0; i < info.CurrencyDecimalDigits; i++)
                {
                    str = str + "0";
                }
            }
            string str2 = "&quot;" + info.CurrencySymbol + "&quot;";
            string str3 = "";
            string str4 = "";
            switch (info.CurrencyPositivePattern)
            {
                case 0:
                    str3 = str2 + str;
                    break;

                case 1:
                    str3 = str + str2;
                    break;

                case 2:
                    str3 = str2 + " " + str;
                    break;

                case 3:
                    str3 = str + " " + str2;
                    break;

                default:
                    break;
            }
            switch (info.CurrencyNegativePattern)
            {
                case 0:
                    str4 = "(" + str2 + str + ")";
                    break;

                case 1:
                    str4 = "-" + str2 + str;
                    break;

                case 2:
                    str4 = str2 + "-" + str;
                    break;

                case 3:
                    str4 = str2 + str + "-";
                    break;

                case 4:
                    str4 = "(" + str2 + str + ")";
                    break;

                case 5:
                    str4 = "-" + str + str2;
                    break;

                case 6:
                    str4 = str + "-" + str2;
                    break;

                case 7:
                    str4 = str + str2 + "-";
                    break;

                case 8:
                    str4 = "-" + str + " " + str2;
                    break;

                case 9:
                    str4 = "-" + str2 + " " + str;
                    break;

                case 10:
                    str4 = str + " " + str2 + "-";
                    break;

                case 11:
                    str4 = str2 + " " + str + "-";
                    break;

                case 12:
                    str4 = str2 + " -" + str;
                    break;

                case 13:
                    str4 = str + "- " + str2;
                    break;

                case 14:
                {
                    string[] strArray = new string[] { "(", str2, " ", str, ")" };
                    str4 = string.Concat(strArray);
                    break;
                }
                case 15:
                {
                    string[] strArray2 = new string[] { "(", str, " ", str2, ")" };
                    str4 = string.Concat(strArray2);
                    break;
                }
                default:
                    break;
            }
            return (str3 + ";" + str4);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string u4RIEiciERA(double  )
        {
            NumberFormatInfo provider = new NumberFormatInfo {
                NumberGroupSeparator = string.Empty,
                NumberDecimalSeparator = "."
            };
            return Convert.ToString(Math.Round( , 2), provider);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void U70IEEOthpL(Stream  , string  )
        {
            byte[] bytes = Encoding.UTF8.GetBytes( );
             .Write(bytes, 0, bytes.Length);
             .WriteByte(13);
             .WriteByte(10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string uOIIEbapShW() => 
            Guid.NewGuid().ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool VJCIESUOhVd(string  , FormatBase  , out decimal  )
        {
              = 0M;
            return (!(  is NumberFormat) ? ((  is CurrencyFormat) && decimal.TryParse( , NumberStyles.Currency, (  as CurrencyFormat).WUOI1qUH4mg(), out  )) : decimal.TryParse( , NumberStyles.Number, (  as NumberFormat).tkegST9BVxA(), out  ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void xaOIE96UaIC(Stream  , Stream  )
        {
             .WriteByte(120);
             .WriteByte(0xda);
             .Position = 0L;
            long num = 1L;
            using (DeflateStream stream = new DeflateStream( , CompressionMode.Compress, true))
            {
                int num3;
                int count = 0x800;
                byte[] buffer = new byte[count];
                while ((num3 =  .Read(buffer, 0, count)) > 0)
                {
                    num = mDGIEGo3bI5(num, buffer, 0, num3);
                    stream.Write(buffer, 0, num3);
                }
            }
             .WriteByte((byte) ((num >> 0x18) & 0xffL));
             .WriteByte((byte) ((num >> 0x10) & 0xffL));
             .WriteByte((byte) ((num >> 8) & 0xffL));
             .WriteByte((byte) (num & 0xffL));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string XIrIENJySsb(string  )
        {
            int length =  .Length;
            return (((length <= 1) || ( .Substring(length - 2, 2) != "\r\n")) ?   :  .Substring(0, length - 2));
        }

        public enum HtjwTZfviFHSt2OqDLU
        {
        }
    }
}

