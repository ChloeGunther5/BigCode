namespace FastReport.Utils
{
    using fK9JAHP8E6A1iddD7E;
    using System;
    using System.Collections;
    using System.Collections.Specialized;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;

    public static class Converter
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static object ConvertNull(Type type) => 
            !(type == typeof(string)) ? (!(type == typeof(char)) ? (!(type == typeof(DateTime)) ? (!(type == typeof(TimeSpan)) ? (!(type == typeof(bool)) ? (!(type == typeof(byte[])) ? (!type.IsClass ? ((!type.IsGenericType || !(type.GetGenericTypeDefinition() == typeof(Nullable<>))) ? Convert.ChangeType(0, type) : null) : null) : null) : false) : TimeSpan.Zero) : DateTime.MinValue) : ' ') : "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float DecreasePrecision(float value, int precision) => 
            (float) Math.Round((double) value, precision);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static object FromString(string value, Type converterType) => 
            (Activator.CreateInstance(converterType) as TypeConverter).ConvertFromInvariantString(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static object FromString(Type type, string value)
        {
            if (type == typeof(string))
            {
                return value;
            }
            if ((value == null) || (value == ""))
            {
                return null;
            }
            if (type == typeof(float))
            {
                return float.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
            }
            if (type == typeof(double))
            {
                return double.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
            }
            if (type == typeof(Enum))
            {
                return Enum.Parse(type, value);
            }
            if ((type == typeof(Image)) || (type == typeof(Bitmap)))
            {
                return DlOe2X6fE2j2I94S5B.IXSpYc717(Convert.FromBase64String(value));
            }
            if (type == typeof(Stream))
            {
                return new MemoryStream(Convert.FromBase64String(value));
            }
            if (type == typeof(byte[]))
            {
                return Convert.FromBase64String(value);
            }
            if (type == typeof(Type))
            {
                return Type.GetType(value);
            }
            if (!(type == typeof(string[])))
            {
                return (!(type == typeof(Color)) ? TypeDescriptor.GetConverter(type).ConvertFromInvariantString(value) : new ColorConverter().ConvertFromInvariantString(value));
            }
            value = value.Replace("\r\n", "\r");
            return value.Split(new char[] { '\r' });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FromXml(string s)
        {
            StringBuilder builder = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != '&')
                {
                    builder.Append(s[i]);
                }
                else if (((i + 3) < s.Length) && (s[i + 1] == '#'))
                {
                    int num2 = i + 3;
                    while (true)
                    {
                        if (s[num2] == ';')
                        {
                            builder.Append((char) int.Parse(s.Substring(i + 2, (num2 - i) - 2)));
                            i = num2;
                            break;
                        }
                        num2++;
                    }
                }
                else if (((i + 5) < s.Length) && (s.Substring(i + 1, 5) == "quot;"))
                {
                    builder.Append('"');
                    i += 5;
                }
                else if (((i + 4) < s.Length) && (s.Substring(i + 1, 4) == "amp;"))
                {
                    builder.Append('&');
                    i += 4;
                }
                else if (((i + 3) < s.Length) && (s.Substring(i + 1, 3) == "lt;"))
                {
                    builder.Append('<');
                    i += 3;
                }
                else if (((i + 3) >= s.Length) || (s.Substring(i + 1, 3) != "gt;"))
                {
                    builder.Append(s[i]);
                }
                else
                {
                    builder.Append('>');
                    i += 3;
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string IListToString(IList list)
        {
            string str = "";
            foreach (object obj2 in list)
            {
                str = str + obj2.ToString() + "\r\n";
            }
            if (str.EndsWith("\r\n"))
            {
                str = str.Remove(str.Length - 2);
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static byte[] StringToByteArray(string Str) => 
            new ASCIIEncoding().GetBytes(Str);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float StringToFloat(string value) => 
            (float) FromString(typeof(float), value.Replace(',', '.'));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float StringToFloat(string value, bool removeNonDigit)
        {
            float num2;
            string str = "";
            int num = 0;
            while (true)
            {
                if (num >= value.Length)
                {
                    try
                    {
                        if (str != "")
                        {
                            num2 = (float) FromString(typeof(float), str);
                            break;
                        }
                    }
                    catch
                    {
                    }
                    return 0f;
                }
                if (((value[num] >= '0') && (value[num] <= '9')) || (value[num] == '-'))
                {
                    str = str + value[num];
                }
                if ((value[num] == '.') || (value[num] == ','))
                {
                    str = str + '.';
                }
                num++;
            }
            return num2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void StringToIList(string text, IList list)
        {
            list.Clear();
            string[] separator = new string[] { "\r\n" };
            foreach (string str in text.Split(separator, StringSplitOptions.None))
            {
                list.Add(str);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static NameValueCollection StringToNameValueCollection(string text)
        {
            NameValueCollection values = new NameValueCollection();
            int startIndex = 0;
            while (true)
            {
                string str;
                string str2;
                while (true)
                {
                    if (startIndex < text.Length)
                    {
                        while (true)
                        {
                            if ((startIndex < text.Length) && (text[startIndex] == ' '))
                            {
                                startIndex++;
                                continue;
                            }
                            int num2 = startIndex;
                            while (true)
                            {
                                if ((num2 < text.Length) && (text[num2] != '='))
                                {
                                    num2++;
                                    continue;
                                }
                                if (num2 < text.Length)
                                {
                                    str = text.Substring(startIndex, num2 - startIndex);
                                    str2 = "";
                                    startIndex = num2 + 1;
                                    if (startIndex < text.Length)
                                    {
                                        if (text[startIndex] != '"')
                                        {
                                            num2 = startIndex;
                                            while (true)
                                            {
                                                if ((num2 >= text.Length) || (text[num2] == ' '))
                                                {
                                                    str2 = text.Substring(startIndex, num2 - startIndex);
                                                    startIndex = num2;
                                                    break;
                                                }
                                                num2++;
                                            }
                                            break;
                                        }
                                        startIndex++;
                                        num2 = startIndex;
                                        while (true)
                                        {
                                            if ((num2 < text.Length) && (text[num2] != '"'))
                                            {
                                                num2++;
                                                continue;
                                            }
                                            if (num2 != text.Length)
                                            {
                                                str2 = text.Substring(startIndex, num2 - startIndex);
                                                startIndex = num2 + 1;
                                            }
                                            break;
                                        }
                                    }
                                }
                                return values;
                            }
                            break;
                        }
                    }
                    else
                    {
                        return values;
                    }
                    break;
                }
                values.Add(str, str2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToString(object value)
        {
            switch (value)
            {
                case (null):
                    return "";
                    break;
            }
            if (value is string)
            {
                return (string) value;
            }
            if (value is float)
            {
                return ((float) value).ToString(CultureInfo.InvariantCulture.NumberFormat);
            }
            if (value is double)
            {
                return ((double) value).ToString(CultureInfo.InvariantCulture.NumberFormat);
            }
            if (value is Enum)
            {
                return Enum.Format(value.GetType(), value, "G");
            }
            if (value is Image)
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    DlOe2X6fE2j2I94S5B.wkPIMYGXt(value as Image, stream);
                    return Convert.ToBase64String(stream.ToArray());
                }
            }
            if (value is Stream)
            {
                Stream stream2 = value as Stream;
                byte[] buffer = new byte[stream2.Length];
                stream2.Position = 0L;
                stream2.Read(buffer, 0, buffer.Length);
                return Convert.ToBase64String(buffer);
            }
            if (value is byte[])
            {
                return Convert.ToBase64String((byte[]) value);
            }
            if (!(value is string[]))
            {
                if (!(value is Type))
                {
                    return TypeDescriptor.GetConverter(value).ConvertToInvariantString(value);
                }
                Type type = (Type) value;
                return (!(type.Assembly.FullName.StartsWith("mscorlib") || (type.Assembly == typeof(Converter).Assembly)) ? type.AssemblyQualifiedName : type.FullName);
            }
            string str = "";
            foreach (string str2 in value as string[])
            {
                str = str + str2 + "\r\n";
            }
            if (str.EndsWith("\r\n"))
            {
                str = str.Remove(str.Length - 2);
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToString(object value, Type converterType) => 
            (Activator.CreateInstance(converterType) as TypeConverter).ConvertToInvariantString(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToXml(object value) => 
            ToXml(ToString(value));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToXml(string s) => 
            ToXml(s, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToXml(string s, bool convertCrlf)
        {
            StringBuilder builder = new StringBuilder(s.Length * 2);
            int num = 0;
            goto TR_0011;
        TR_0001:
            num++;
        TR_0011:
            while (true)
            {
                if (num >= s.Length)
                {
                    return builder.ToString();
                }
                char ch = s[num];
                if (ch > '\r')
                {
                    if (ch == '"')
                    {
                        builder.Append("&quot;");
                        break;
                    }
                    if (ch == '&')
                    {
                        builder.Append("&amp;");
                        break;
                    }
                    switch (ch)
                    {
                        case '<':
                            builder.Append("&lt;");
                            goto TR_0001;

                        case '>':
                            builder.Append("&gt;");
                            goto TR_0001;

                        default:
                            break;
                    }
                }
                else if ((ch == '\n') || (ch == '\r'))
                {
                    if (convertCrlf)
                    {
                        builder.Append("&#" + ((int) s[num]) + ";");
                    }
                    else
                    {
                        builder.Append(s[num]);
                    }
                    break;
                }
                builder.Append(s[num]);
                break;
            }
            goto TR_0001;
        }
    }
}

