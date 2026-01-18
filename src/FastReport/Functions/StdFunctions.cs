namespace FastReport.Functions
{
    using DwB04PxFgD7MgGFyMlH;
    using FastReport;
    using FastReport.Utils;
    using m9xXa7P79g5nUncPwEZ;
    using Og3JDsyua4QCoUxSgUj;
    using System;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using TAyS6jPK7sG3J785sOE;
    using tKI8csPXrqdS1EyiXMT;
    using v4w3dLPZDfCDBquN9co;

    public static class StdFunctions
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DateTime AddDays(DateTime date, double value) => 
            date.AddDays(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DateTime AddHours(DateTime date, double value) => 
            date.AddHours(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DateTime AddMinutes(DateTime date, double value) => 
            date.AddMinutes(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DateTime AddMonths(DateTime date, int value) => 
            date.AddMonths(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DateTime AddSeconds(DateTime date, double value) => 
            date.AddSeconds(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DateTime AddYears(DateTime date, int value) => 
            date.AddYears(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Asc(char c) => 
            c;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static object Choose(double index, params object[] choice)
        {
            int num = ((int) index) - 1;
            return (((num < 0) || (num >= choice.Length)) ? null : choice[num]);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static char Chr(int i) => 
            (char) i;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static TimeSpan DateDiff(DateTime date1, DateTime date2) => 
            date1.Subtract(date2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DateTime DateSerial(int year, int month, int day) => 
            new DateTime(year, month, day);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Day(DateTime date) => 
            date.Day;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string DayOfWeek(DateTime date) => 
            date.ToString("dddd");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int DayOfYear(DateTime date) => 
            date.DayOfYear;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int DaysInMonth(int year, int month) => 
            DateTime.DaysInMonth(year, month);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Format(string format, params object[] args)
        {
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (args[i] is Variant)
                    {
                        args[i] = ((Variant) args[i]).Value;
                    }
                }
            }
            return string.Format(format, args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatCurrency(object value)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            return $"{value:c}";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatCurrency(object value, int decimalDigits)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            NumberFormatInfo provider = CultureInfo.CurrentCulture.NumberFormat.Clone() as NumberFormatInfo;
            provider.CurrencyDecimalDigits = decimalDigits;
            object[] args = new object[] { value };
            return string.Format(provider, "{0:c}", args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatDateTime(DateTime value)
        {
            string format = "G";
            if (value.TimeOfDay.Ticks == value.Ticks)
            {
                format = "T";
            }
            else if (value.TimeOfDay.Ticks == 0L)
            {
                format = "d";
            }
            return value.ToString(format, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatDateTime(DateTime value, string format)
        {
            string str2 = format.ToLower().Replace(" ", "");
            if (str2 != null)
            {
                if (str2 == "longdate")
                {
                    return value.ToString("D", null);
                }
                if (str2 == "shortdate")
                {
                    return value.ToString("d", null);
                }
                if (str2 == "longtime")
                {
                    return value.ToString("T", null);
                }
                if (str2 == "shorttime")
                {
                    return value.ToString("HH:mm", null);
                }
            }
            return value.ToString(format, null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatNumber(object value)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            return $"{value:n}";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatNumber(object value, int decimalDigits)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            NumberFormatInfo provider = CultureInfo.CurrentCulture.NumberFormat.Clone() as NumberFormatInfo;
            provider.NumberDecimalDigits = decimalDigits;
            object[] args = new object[] { value };
            return string.Format(provider, "{0:n}", args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatPercent(object value)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            return $"{value:p}";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string FormatPercent(object value, int decimalDigits)
        {
            if (value is Variant)
            {
                value = ((Variant) value).Value;
            }
            NumberFormatInfo provider = CultureInfo.CurrentCulture.NumberFormat.Clone() as NumberFormatInfo;
            provider.PercentDecimalDigits = decimalDigits;
            object[] args = new object[] { value };
            return string.Format(provider, "{0:p}", args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Hour(DateTime date) => 
            date.Hour;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static object IIf(bool expression, object truePart, object falsePart) => 
            expression ? truePart : falsePart;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Insert(string s, int startIndex, string value) => 
            (s == null) ? "" : s.Insert(startIndex, value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool IsNull(Report thisReport, string name)
        {
            object columnValueNullable = null;
            if (waqwZJPTj7IgHv4T2gk.vVh2NBp4LMZ(thisReport.Dictionary, name))
            {
                columnValueNullable = thisReport.GetColumnValueNullable(name);
            }
            else if (waqwZJPTj7IgHv4T2gk.gYr2Nuk0doA(thisReport.Dictionary, name))
            {
                columnValueNullable = thisReport.GetParameterValue(name);
            }
            else if (waqwZJPTj7IgHv4T2gk.CZe2Nr87otl(thisReport.Dictionary, name))
            {
                columnValueNullable = thisReport.GetTotalValueNullable(name).Value;
            }
            return ((columnValueNullable == null) || (columnValueNullable == DBNull.Value));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Length(string s) => 
            (s == null) ? 0 : s.Length;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string LowerCase(string s) => 
            (s == null) ? "" : s.ToLower();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static decimal Maximum(decimal val1, decimal val2) => 
            Math.Max(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static double Maximum(double val1, double val2) => 
            Math.Max(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Maximum(int val1, int val2) => 
            Math.Max(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long Maximum(long val1, long val2) => 
            Math.Max(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float Maximum(float val1, float val2) => 
            Math.Max(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static decimal Minimum(decimal val1, decimal val2) => 
            Math.Min(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static double Minimum(double val1, double val2) => 
            Math.Min(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Minimum(int val1, int val2) => 
            Math.Min(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long Minimum(long val1, long val2) => 
            Math.Min(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static float Minimum(float val1, float val2) => 
            Math.Min(val1, val2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Minute(DateTime date) => 
            date.Minute;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Month(DateTime date) => 
            date.Month;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string MonthName(int month) => 
            new DateTime(0x7d0, month, 1).ToString("MMMM");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string PadLeft(string s, int totalWidth) => 
            (s == null) ? "" : s.PadLeft(totalWidth);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string PadLeft(string s, int totalWidth, char paddingChar) => 
            (s == null) ? "" : s.PadLeft(totalWidth, paddingChar);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string PadRight(string s, int totalWidth) => 
            (s == null) ? "" : s.PadRight(totalWidth);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string PadRight(string s, int totalWidth, char paddingChar) => 
            (s == null) ? "" : s.PadRight(totalWidth, paddingChar);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Remove(string s, int startIndex) => 
            (s == null) ? "" : s.Remove(startIndex);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Remove(string s, int startIndex, int count) => 
            (s == null) ? "" : s.Remove(startIndex, count);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Replace(string s, string oldValue, string newValue) => 
            (s == null) ? "" : s.Replace(oldValue, newValue);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Second(DateTime date) => 
            date.Second;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Substring(string s, int startIndex) => 
            (s == null) ? "" : s.Substring(startIndex);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Substring(string s, int startIndex, int length) => 
            (s == null) ? "" : s.Substring(startIndex, length);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static object Switch(params object[] expressions)
        {
            for (int i = 0; (i + 1) < expressions.Length; i += 2)
            {
                if (Convert.ToBoolean(expressions[i]))
                {
                    return expressions[i + 1];
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string TitleCase(string s) => 
            (s == null) ? "" : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToRoman(object value) => 
            pyTkEwxaCSPWWOPTRDS.wbv5xg1CkX(Convert.ToInt32(value));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWords(object value) => 
            ToWords(value, "USD");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWords(object value, string currencyName) => 
            new tUylTIPNfaepBmStdN9().rAH2sS62hE7(Convert.ToDecimal(value), currencyName);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWords(object value, string one, string many) => 
            new tUylTIPNfaepBmStdN9().N8E2s7FWh9T(Convert.ToDecimal(value), true, one, many, many);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsEnGb(object value) => 
            ToWordsEnGb(value, "GBP");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsEnGb(object value, string currencyName) => 
            new xiN2cHPE3mk9MkQBpZs().rAH2sS62hE7(Convert.ToDecimal(value), currencyName);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsEnGb(object value, string one, string many) => 
            new xiN2cHPE3mk9MkQBpZs().N8E2s7FWh9T(Convert.ToDecimal(value), true, one, many, many);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsEs(object value) => 
            ToWordsEs(value, "EUR");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsEs(object value, string currencyName) => 
            new I4T949PrMTybxyItqyk().rAH2sS62hE7(Convert.ToDecimal(value), currencyName);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsEs(object value, string one, string many) => 
            new I4T949PrMTybxyItqyk().N8E2s7FWh9T(Convert.ToDecimal(value), true, one, many, many);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsRu(object value) => 
            ToWordsRu(value, "RUR");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsRu(object value, string currencyName) => 
            new tTv3fLyQbutTASmcoQY().rAH2sS62hE7(Convert.ToDecimal(value), currencyName);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ToWordsRu(object value, bool male, string one, string two, string many) => 
            new tTv3fLyQbutTASmcoQY().N8E2s7FWh9T(Convert.ToDecimal(value), male, one, two, many);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Trim(string s) => 
            (s == null) ? "" : s.Trim();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string UpperCase(string s) => 
            (s == null) ? "" : s.ToUpper();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void Vm42sMNhi5I()
        {
            RegisteredObjects.AddFunctionCategory("Math", "Functions,Math");
            Type type = typeof(Math);
            Type[] types = new Type[] { typeof(sbyte) };
            RegisteredObjects.AddFunction(type.GetMethod("Abs", types), "Math,Abs");
            Type[] typeArray2 = new Type[] { typeof(short) };
            RegisteredObjects.AddFunction(type.GetMethod("Abs", typeArray2), "Math,Abs");
            Type[] typeArray3 = new Type[] { typeof(int) };
            RegisteredObjects.AddFunction(type.GetMethod("Abs", typeArray3), "Math,Abs");
            Type[] typeArray4 = new Type[] { typeof(long) };
            RegisteredObjects.AddFunction(type.GetMethod("Abs", typeArray4), "Math,Abs");
            Type[] typeArray5 = new Type[] { typeof(float) };
            RegisteredObjects.AddFunction(type.GetMethod("Abs", typeArray5), "Math,Abs");
            Type[] typeArray6 = new Type[] { typeof(double) };
            RegisteredObjects.AddFunction(type.GetMethod("Abs", typeArray6), "Math,Abs");
            Type[] typeArray7 = new Type[] { typeof(decimal) };
            RegisteredObjects.AddFunction(type.GetMethod("Abs", typeArray7), "Math,Abs");
            RegisteredObjects.AddFunction(type.GetMethod("Acos"), "Math");
            RegisteredObjects.AddFunction(type.GetMethod("Asin"), "Math");
            RegisteredObjects.AddFunction(type.GetMethod("Atan"), "Math");
            Type[] typeArray8 = new Type[] { typeof(double) };
            RegisteredObjects.AddFunction(type.GetMethod("Ceiling", typeArray8), "Math,Ceiling");
            Type[] typeArray9 = new Type[] { typeof(decimal) };
            RegisteredObjects.AddFunction(type.GetMethod("Ceiling", typeArray9), "Math,Ceiling");
            RegisteredObjects.AddFunction(type.GetMethod("Cos"), "Math");
            RegisteredObjects.AddFunction(type.GetMethod("Exp"), "Math");
            Type[] typeArray10 = new Type[] { typeof(double) };
            RegisteredObjects.AddFunction(type.GetMethod("Floor", typeArray10), "Math,Floor");
            Type[] typeArray11 = new Type[] { typeof(decimal) };
            RegisteredObjects.AddFunction(type.GetMethod("Floor", typeArray11), "Math,Floor");
            Type[] typeArray12 = new Type[] { typeof(double) };
            RegisteredObjects.AddFunction(type.GetMethod("Log", typeArray12), "Math");
            Type type2 = typeof(StdFunctions);
            Type[] typeArray13 = new Type[] { typeof(int), typeof(int) };
            RegisteredObjects.AddFunction(type2.GetMethod("Maximum", typeArray13), "Math,Maximum");
            Type[] typeArray14 = new Type[] { typeof(long), typeof(long) };
            RegisteredObjects.AddFunction(type2.GetMethod("Maximum", typeArray14), "Math,Maximum");
            Type[] typeArray15 = new Type[] { typeof(float), typeof(float) };
            RegisteredObjects.AddFunction(type2.GetMethod("Maximum", typeArray15), "Math,Maximum");
            Type[] typeArray16 = new Type[] { typeof(double), typeof(double) };
            RegisteredObjects.AddFunction(type2.GetMethod("Maximum", typeArray16), "Math,Maximum");
            Type[] typeArray17 = new Type[] { typeof(decimal), typeof(decimal) };
            RegisteredObjects.AddFunction(type2.GetMethod("Maximum", typeArray17), "Math,Maximum");
            Type[] typeArray18 = new Type[] { typeof(int), typeof(int) };
            RegisteredObjects.AddFunction(type2.GetMethod("Minimum", typeArray18), "Math,Minimum");
            Type[] typeArray19 = new Type[] { typeof(long), typeof(long) };
            RegisteredObjects.AddFunction(type2.GetMethod("Minimum", typeArray19), "Math,Minimum");
            Type[] typeArray20 = new Type[] { typeof(float), typeof(float) };
            RegisteredObjects.AddFunction(type2.GetMethod("Minimum", typeArray20), "Math,Minimum");
            Type[] typeArray21 = new Type[] { typeof(double), typeof(double) };
            RegisteredObjects.AddFunction(type2.GetMethod("Minimum", typeArray21), "Math,Minimum");
            Type[] typeArray22 = new Type[] { typeof(decimal), typeof(decimal) };
            RegisteredObjects.AddFunction(type2.GetMethod("Minimum", typeArray22), "Math,Minimum");
            Type[] typeArray23 = new Type[] { typeof(double) };
            RegisteredObjects.AddFunction(type.GetMethod("Round", typeArray23), "Math,Round");
            Type[] typeArray24 = new Type[] { typeof(decimal) };
            RegisteredObjects.AddFunction(type.GetMethod("Round", typeArray24), "Math,Round");
            Type[] typeArray25 = new Type[] { typeof(double), typeof(int) };
            RegisteredObjects.AddFunction(type.GetMethod("Round", typeArray25), "Math,Round");
            Type[] typeArray26 = new Type[] { typeof(decimal), typeof(int) };
            RegisteredObjects.AddFunction(type.GetMethod("Round", typeArray26), "Math,Round");
            RegisteredObjects.AddFunction(type.GetMethod("Sin"), "Math");
            RegisteredObjects.AddFunction(type.GetMethod("Sqrt"), "Math");
            RegisteredObjects.AddFunction(type.GetMethod("Tan"), "Math");
            Type[] typeArray27 = new Type[] { typeof(double) };
            RegisteredObjects.AddFunction(type.GetMethod("Truncate", typeArray27), "Math,Truncate");
            Type[] typeArray28 = new Type[] { typeof(decimal) };
            RegisteredObjects.AddFunction(type.GetMethod("Truncate", typeArray28), "Math,Truncate");
            RegisteredObjects.AddFunctionCategory("Text", "Functions,Text");
            Type type3 = typeof(StdFunctions);
            RegisteredObjects.AddFunction(type3.GetMethod("Asc"), "Text");
            RegisteredObjects.AddFunction(type3.GetMethod("Chr"), "Text");
            RegisteredObjects.AddFunction(type3.GetMethod("Insert"), "Text");
            RegisteredObjects.AddFunction(type3.GetMethod("Length"), "Text");
            RegisteredObjects.AddFunction(type3.GetMethod("LowerCase"), "Text");
            Type[] typeArray29 = new Type[] { typeof(string), typeof(int) };
            RegisteredObjects.AddFunction(type3.GetMethod("PadLeft", typeArray29), "Text,PadLeft");
            Type[] typeArray30 = new Type[] { typeof(string), typeof(int), typeof(char) };
            RegisteredObjects.AddFunction(type3.GetMethod("PadLeft", typeArray30), "Text,PadLeft");
            Type[] typeArray31 = new Type[] { typeof(string), typeof(int) };
            RegisteredObjects.AddFunction(type3.GetMethod("PadRight", typeArray31), "Text,PadRight");
            Type[] typeArray32 = new Type[] { typeof(string), typeof(int), typeof(char) };
            RegisteredObjects.AddFunction(type3.GetMethod("PadRight", typeArray32), "Text,PadRight");
            Type[] typeArray33 = new Type[] { typeof(string), typeof(int) };
            RegisteredObjects.AddFunction(type3.GetMethod("Remove", typeArray33), "Text,Remove");
            Type[] typeArray34 = new Type[] { typeof(string), typeof(int), typeof(int) };
            RegisteredObjects.AddFunction(type3.GetMethod("Remove", typeArray34), "Text,Remove");
            RegisteredObjects.AddFunction(type3.GetMethod("Replace"), "Text");
            Type[] typeArray35 = new Type[] { typeof(string), typeof(int) };
            RegisteredObjects.AddFunction(type3.GetMethod("Substring", typeArray35), "Text,Substring");
            Type[] typeArray36 = new Type[] { typeof(string), typeof(int), typeof(int) };
            RegisteredObjects.AddFunction(type3.GetMethod("Substring", typeArray36), "Text,Substring");
            RegisteredObjects.AddFunction(type3.GetMethod("TitleCase"), "Text");
            RegisteredObjects.AddFunction(type3.GetMethod("Trim"), "Text");
            RegisteredObjects.AddFunction(type3.GetMethod("UpperCase"), "Text");
            RegisteredObjects.AddFunctionCategory("DateTime", "Functions,DateTime");
            Type type4 = typeof(StdFunctions);
            RegisteredObjects.AddFunction(type4.GetMethod("AddDays"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("AddHours"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("AddMinutes"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("AddMonths"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("AddSeconds"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("AddYears"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("DateDiff"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("DateSerial"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("Day"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("DayOfWeek"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("DayOfYear"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("DaysInMonth"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("Hour"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("Minute"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("Month"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("MonthName"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("Second"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("WeekOfYear"), "DateTime");
            RegisteredObjects.AddFunction(type4.GetMethod("Year"), "DateTime");
            RegisteredObjects.AddFunctionCategory("Formatting", "Functions,Formatting");
            Type type5 = typeof(StdFunctions);
            Type[] typeArray37 = new Type[] { typeof(string), typeof(object[]) };
            RegisteredObjects.AddFunction(type5.GetMethod("Format", typeArray37), "Formatting");
            Type[] typeArray38 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatCurrency", typeArray38), "Formatting,FormatCurrency");
            Type[] typeArray39 = new Type[] { typeof(object), typeof(int) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatCurrency", typeArray39), "Formatting,FormatCurrency");
            Type[] typeArray40 = new Type[] { typeof(DateTime) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatDateTime", typeArray40), "Formatting,FormatDateTime");
            Type[] typeArray41 = new Type[] { typeof(DateTime), typeof(string) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatDateTime", typeArray41), "Formatting,FormatDateTime");
            Type[] typeArray42 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatNumber", typeArray42), "Formatting,FormatNumber");
            Type[] typeArray43 = new Type[] { typeof(object), typeof(int) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatNumber", typeArray43), "Formatting,FormatNumber");
            Type[] typeArray44 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatPercent", typeArray44), "Formatting,FormatPercent");
            Type[] typeArray45 = new Type[] { typeof(object), typeof(int) };
            RegisteredObjects.AddFunction(type5.GetMethod("FormatPercent", typeArray45), "Formatting,FormatPercent");
            RegisteredObjects.AddFunctionCategory("Conversion", "Functions,Conversion");
            Type type6 = typeof(Convert);
            Type type7 = typeof(StdFunctions);
            Type[] typeArray46 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToBoolean", typeArray46), "Conversion");
            Type[] typeArray47 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToByte", typeArray47), "Conversion");
            Type[] typeArray48 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToChar", typeArray48), "Conversion");
            Type[] typeArray49 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToDateTime", typeArray49), "Conversion");
            Type[] typeArray50 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToDecimal", typeArray50), "Conversion");
            Type[] typeArray51 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToDouble", typeArray51), "Conversion");
            Type[] typeArray52 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToInt32", typeArray52), "Conversion");
            RegisteredObjects.AddFunction(type7.GetMethod("ToRoman"), "Conversion");
            Type[] typeArray53 = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToSingle", typeArray53), "Conversion");
            types = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type6.GetMethod("ToString", types), "Conversion");
            types = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWords", types), "Conversion,ToWords");
            types = new Type[] { typeof(object), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWords", types), "Conversion,ToWords");
            types = new Type[] { typeof(object), typeof(string), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWords", types), "Conversion,ToWords");
            types = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsEnGb", types), "Conversion,ToWordsEnGb");
            types = new Type[] { typeof(object), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsEnGb", types), "Conversion,ToWordsEnGb");
            types = new Type[] { typeof(object), typeof(string), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsEnGb", types), "Conversion,ToWordsEnGb");
            types = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsEs", types), "Conversion,ToWordsEs");
            types = new Type[] { typeof(object), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsEs", types), "Conversion,ToWordsEs");
            types = new Type[] { typeof(object), typeof(string), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsEs", types), "Conversion,ToWordsEs");
            types = new Type[] { typeof(object) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsRu", types), "Conversion,ToWordsRu");
            types = new Type[] { typeof(object), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsRu", types), "Conversion,ToWordsRu");
            types = new Type[] { typeof(object), typeof(bool), typeof(string), typeof(string), typeof(string) };
            RegisteredObjects.AddFunction(type7.GetMethod("ToWordsRu", types), "Conversion,ToWordsRu");
            RegisteredObjects.AddFunctionCategory("ProgramFlow", "Functions,ProgramFlow");
            Type type8 = typeof(StdFunctions);
            RegisteredObjects.AddFunction(type8.GetMethod("Choose"), "ProgramFlow");
            RegisteredObjects.AddFunction(type8.GetMethod("IIf"), "ProgramFlow");
            RegisteredObjects.AddFunction(type8.GetMethod("Switch"), "ProgramFlow");
            RegisteredObjects.AddFunction(type8.GetMethod("IsNull"), "ProgramFlow");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int WeekOfYear(DateTime date)
        {
            CalendarWeekRule calendarWeekRule = CultureInfo.CurrentCulture.DateTimeFormat.CalendarWeekRule;
            return CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, calendarWeekRule, CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int Year(DateTime date) => 
            date.Year;
    }
}

