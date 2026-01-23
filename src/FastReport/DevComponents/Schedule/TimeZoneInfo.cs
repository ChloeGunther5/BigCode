namespace FastReport.DevComponents.Schedule
{
    using Microsoft.Win32;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Runtime.Serialization;
    using System.Security;
    using System.Security.Permissions;
    using System.Text;

    [Serializable, HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort=true)]
    public sealed class TimeZoneInfo : IEquatable<TimeZoneInfo>, ISerializable, IDeserializationCallback
    {
        private const string c_daylightValue = "Dlt";
        private const string c_disableDST = "DisableAutoDaylightTimeSet";
        private const string c_disableDynamicDST = "DynamicDaylightTimeDisabled";
        private const string c_displayValue = "Display";
        private const string c_firstEntryValue = "FirstEntry";
        private const string c_lastEntryValue = "LastEntry";
        private const string c_localId = "Local";
        private const int c_maxKeyLength = 0xff;
        private const string c_muiDaylightValue = "MUI_Dlt";
        private const string c_muiDisplayValue = "MUI_Display";
        private const string c_muiStandardValue = "MUI_Std";
        private const string c_standardValue = "Std";
        private const long c_ticksPerDay = 0xc92a69c000L;
        private const long c_ticksPerDayRange = 0xc92a6998f0L;
        private const long c_ticksPerHour = 0x861c46800L;
        private const long c_ticksPerMillisecond = 0x2710L;
        private const long c_ticksPerMinute = 0x23c34600L;
        private const long c_ticksPerSecond = 0x989680L;
        private const string c_timeZoneInfoRegistryHive = @"SYSTEM\CurrentControlSet\Control\TimeZoneInformation";
        private const string c_timeZoneInfoRegistryHivePermissionList = @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\TimeZoneInformation";
        private const string c_timeZoneInfoValue = "TZI";
        private const string c_timeZonesRegistryHive = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Time Zones";
        private const string c_timeZonesRegistryHivePermissionList = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Time Zones";
        private const string c_utcId = "UTC";
        private TimeZoneInfo.AdjustmentRule[] m_adjustmentRules;
        private TimeSpan m_baseUtcOffset;
        private string m_daylightDisplayName;
        private string m_displayName;
        private string m_id;
        private string m_standardDisplayName;
        private bool m_supportsDaylightSavingTime;
        private static bool s_allSystemTimeZonesRead;
        private static object s_hiddenInternalSyncObject;
        private static Dictionary<string, TimeZoneInfo> s_hiddenSystemTimeZones;
        private static TimeZoneInfo s_localTimeZone;
        private static List<TimeZoneInfo> s_readOnlySystemTimeZones;
        private static TimeZoneInfo s_utcTimeZone;

        static TimeZoneInfo();
        private TimeZoneInfo(NativeMethods.TimeZoneInformation zone, bool dstDisabled);
        private TimeZoneInfo(SerializationInfo info, StreamingContext context);
        private TimeZoneInfo(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime);
        [SecurityCritical, SecurityTreatAsSafe]
        private static bool CheckDaylightSavingTimeDisabled();
        private static bool CheckDaylightSavingTimeNotSupported(NativeMethods.TimeZoneInformation timeZone);
        private static bool CheckIsDst(DateTime startTime, DateTime time, DateTime endTime);
        public static void ClearCachedData();
        public static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo destinationTimeZone);
        public static DateTimeOffset ConvertTime(DateTimeOffset dateTimeOffset, TimeZoneInfo destinationTimeZone);
        public static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone);
        internal static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone, TimeZoneInfoOptions flags);
        public static DateTime ConvertTimeBySystemTimeZoneId(DateTime dateTime, string destinationTimeZoneId);
        public static DateTimeOffset ConvertTimeBySystemTimeZoneId(DateTimeOffset dateTimeOffset, string destinationTimeZoneId);
        public static DateTime ConvertTimeBySystemTimeZoneId(DateTime dateTime, string sourceTimeZoneId, string destinationTimeZoneId);
        public static DateTime ConvertTimeFromUtc(DateTime dateTime, TimeZoneInfo destinationTimeZone);
        public static DateTime ConvertTimeToUtc(DateTime dateTime);
        public static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfo sourceTimeZone);
        private static DateTime ConvertUtcToTimeZone(long ticks, TimeZoneInfo destinationTimeZone);
        private static TimeZoneInfo.AdjustmentRule CreateAdjustmentRuleFromTimeZoneInformation(NativeMethods.RegistryTimeZoneInformation timeZoneInformation, DateTime startDate, DateTime endDate);
        public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName);
        public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules);
        public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime);
        public bool Equals(TimeZoneInfo other);
        [SecurityTreatAsSafe, SecurityCritical]
        private static string FindIdFromTimeZoneInformation(NativeMethods.TimeZoneInformation timeZone, out bool dstDisabled);
        public static TimeZoneInfo FindSystemTimeZoneById(string id);
        public static TimeZoneInfo FromSerializedString(string source);
        private TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForTime(DateTime dateTime);
        public TimeZoneInfo.AdjustmentRule[] GetAdjustmentRules();
        public TimeSpan[] GetAmbiguousTimeOffsets(DateTime dateTime);
        public TimeSpan[] GetAmbiguousTimeOffsets(DateTimeOffset dateTimeOffset);
        private DateTimeKind GetCorrespondingKind();
        private static DaylightTime GetDaylightTime(int year, TimeZoneInfo.AdjustmentRule rule);
        public override int GetHashCode();
        private static bool GetIsAmbiguousTime(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTime daylightTime);
        private static bool GetIsDaylightSavings(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTime daylightTime);
        private static bool GetIsDaylightSavingsFromUtc(DateTime time, int Year, TimeSpan utc, TimeZoneInfo.AdjustmentRule rule);
        private static bool GetIsInvalidTime(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTime daylightTime);
        [SecurityCritical]
        private static TimeZoneInfo GetLocalTimeZone();
        private static TimeZoneInfo GetLocalTimeZoneFromWin32Data(NativeMethods.TimeZoneInformation timeZoneInformation, bool dstDisabled);
        [SecurityCritical, SecurityTreatAsSafe]
        public static List<TimeZoneInfo> GetSystemTimeZones();
        private static TimeZoneInfo GetTimeZone(string id);
        public TimeSpan GetUtcOffset(DateTime dateTime);
        public TimeSpan GetUtcOffset(DateTimeOffset dateTimeOffset);
        private static TimeSpan GetUtcOffset(DateTime time, TimeZoneInfo zone);
        private static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone);
        private static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings);
        public bool HasSameRules(TimeZoneInfo other);
        public bool IsAmbiguousTime(DateTime dateTime);
        public bool IsAmbiguousTime(DateTimeOffset dateTimeOffset);
        public bool IsDaylightSavingTime(DateTime dateTime);
        public bool IsDaylightSavingTime(DateTimeOffset dateTimeOffset);
        public bool IsInvalidTime(DateTime dateTime);
        void IDeserializationCallback.OnDeserialization(object sender);
        [SecurityPermission(SecurityAction.LinkDemand, Flags=SecurityPermissionFlag.SerializationFormatter)]
        void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context);
        public string ToSerializedString();
        public override string ToString();
        private static TimeZoneInfo.TransitionTime? TransitionTimeFromTimeZoneInformation(NativeMethods.RegistryTimeZoneInformation timeZoneInformation, bool readStartDate);
        private static DateTime TransitionTimeToDateTime(int year, TimeZoneInfo.TransitionTime transitionTime);
        private static bool TryCompareStandardDate(NativeMethods.TimeZoneInformation timeZone, NativeMethods.RegistryTimeZoneInformation registryTimeZoneInfo);
        [SecurityCritical, SecurityTreatAsSafe]
        private static bool TryCompareTimeZoneInformationToRegistry(NativeMethods.TimeZoneInformation timeZone, string id, out bool dstDisabled);
        private static bool TryCreateAdjustmentRules(string id, NativeMethods.RegistryTimeZoneInformation defaultTimeZoneInformation, out TimeZoneInfo.AdjustmentRule[] rules, out Exception e);
        [SecurityTreatAsSafe, SecurityCritical, FileIOPermission(SecurityAction.Assert, AllLocalFiles=FileIOPermissionAccess.PathDiscovery)]
        private static string TryGetLocalizedNameByMuiNativeResource(string resource);
        [SecurityCritical]
        private static string TryGetLocalizedNameByNativeResource(string filePath, int resource);
        private static bool TryGetLocalizedNamesByRegistryKey(RegistryKey key, out string displayName, out string standardName, out string daylightName);
        private static TimeZoneInfo.TimeZoneInfoResult TryGetTimeZone(string id, bool dstDisabled, out TimeZoneInfo value, out Exception e);
        [SecurityCritical, SecurityTreatAsSafe]
        private static TimeZoneInfo.TimeZoneInfoResult TryGetTimeZoneByRegistryKey(string id, out TimeZoneInfo value, out Exception e);
        internal static bool UtcOffsetOutOfRange(TimeSpan offset);
        private static void ValidateTimeZoneInfo(string id, TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule[] adjustmentRules, out bool adjustmentRulesSupportDst);

        public TimeSpan BaseUtcOffset { get; }

        public string DaylightName { get; }

        public string DisplayName { get; }

        public string Id { get; }

        public static TimeZoneInfo Local { [SecurityCritical] get; }

        private static object s_internalSyncObject { get; }

        private static Dictionary<string, TimeZoneInfo> s_systemTimeZones { get; set; }

        public string StandardName { get; }

        public bool SupportsDaylightSavingTime { get; }

        public static TimeZoneInfo Utc { get; }

        [Serializable, HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort=true), HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort=true)]
        public sealed class AdjustmentRule : IEquatable<TimeZoneInfo.AdjustmentRule>, ISerializable, IDeserializationCallback
        {
            private DateTime m_dateEnd;
            private DateTime m_dateStart;
            private TimeSpan m_daylightDelta;
            private TimeZoneInfo.TransitionTime m_daylightTransitionEnd;
            private TimeZoneInfo.TransitionTime m_daylightTransitionStart;

            private AdjustmentRule();
            private AdjustmentRule(SerializationInfo info, StreamingContext context);
            public static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd);
            public bool Equals(TimeZoneInfo.AdjustmentRule other);
            public override int GetHashCode();
            void IDeserializationCallback.OnDeserialization(object sender);
            [SecurityPermission(SecurityAction.LinkDemand, Flags=SecurityPermissionFlag.SerializationFormatter)]
            void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context);
            private static void ValidateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd);

            public DateTime DateEnd { get; }

            public DateTime DateStart { get; }

            public TimeSpan DaylightDelta { get; }

            public TimeZoneInfo.TransitionTime DaylightTransitionEnd { get; }

            public TimeZoneInfo.TransitionTime DaylightTransitionStart { get; }
        }

        private sealed class StringSerializer
        {
            private const string dateTimeFormat = "MM:dd:yyyy";
            private const char esc = '\\';
            private const string escapedEsc = @"\\";
            private const string escapedLhs = @"\[";
            private const string escapedRhs = @"\]";
            private const string escapedSep = @"\;";
            private const string escString = @"\";
            private const int initialCapacityForString = 0x40;
            private const char lhs = '[';
            private const string lhsString = "[";
            private const char rhs = ']';
            private const string rhsString = "]";
            private const char sep = ';';
            private const string sepString = ";";
            private const string timeOfDayFormat = "HH:mm:ss.FFF";
            private int m_currentTokenStartIndex;
            private string m_serializedText;
            private TimeZoneInfo.StringSerializer.State m_state;

            private StringSerializer(string str);
            public static TimeZoneInfo GetDeserializedTimeZoneInfo(string source);
            private TimeZoneInfo.AdjustmentRule[] GetNextAdjustmentRuleArrayValue(bool canEndWithoutSeparator);
            private TimeZoneInfo.AdjustmentRule GetNextAdjustmentRuleValue(bool canEndWithoutSeparator);
            private DateTime GetNextDateTimeValue(bool canEndWithoutSeparator, string format);
            private int GetNextInt32Value(bool canEndWithoutSeparator);
            private string GetNextStringValue(bool canEndWithoutSeparator);
            private TimeSpan GetNextTimeSpanValue(bool canEndWithoutSeparator);
            private TimeZoneInfo.TransitionTime GetNextTransitionTimeValue(bool canEndWithoutSeparator);
            public static string GetSerializedString(TimeZoneInfo zone);
            private static string SerializeSubstitute(string text);
            private static void SerializeTransitionTime(TimeZoneInfo.TransitionTime time, StringBuilder serializedText);
            private void SkipVersionNextDataFields(int depth);
            private static void VerifyIsEscapableCharacter(char c);

            private enum State
            {
                public const TimeZoneInfo.StringSerializer.State Escaped = TimeZoneInfo.StringSerializer.State.Escaped;,
                public const TimeZoneInfo.StringSerializer.State NotEscaped = TimeZoneInfo.StringSerializer.State.NotEscaped;,
                public const TimeZoneInfo.StringSerializer.State StartOfToken = TimeZoneInfo.StringSerializer.State.StartOfToken;,
                public const TimeZoneInfo.StringSerializer.State EndOfLine = TimeZoneInfo.StringSerializer.State.EndOfLine;
            }
        }

        private class TimeZoneInfoComparer : IComparer<TimeZoneInfo>
        {
            int IComparer<TimeZoneInfo>.Compare(TimeZoneInfo x, TimeZoneInfo y);
        }

        private enum TimeZoneInfoResult
        {
            public const TimeZoneInfo.TimeZoneInfoResult Success = TimeZoneInfo.TimeZoneInfoResult.Success;,
            public const TimeZoneInfo.TimeZoneInfoResult TimeZoneNotFoundException = TimeZoneInfo.TimeZoneInfoResult.TimeZoneNotFoundException;,
            public const TimeZoneInfo.TimeZoneInfoResult InvalidTimeZoneException = TimeZoneInfo.TimeZoneInfoResult.InvalidTimeZoneException;,
            public const TimeZoneInfo.TimeZoneInfoResult SecurityException = TimeZoneInfo.TimeZoneInfoResult.SecurityException;
        }

        [Serializable, StructLayout(LayoutKind.Sequential), HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort=true), HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort=true)]
        public struct TransitionTime : IEquatable<TimeZoneInfo.TransitionTime>, ISerializable, IDeserializationCallback
        {
            private DateTime m_timeOfDay;
            private byte m_month;
            private byte m_week;
            private byte m_day;
            private System.DayOfWeek m_dayOfWeek;
            private bool m_isFixedDateRule;
            public DateTime TimeOfDay { get; }
            public int Month { get; }
            public int Week { get; }
            public int Day { get; }
            public System.DayOfWeek DayOfWeek { get; }
            public bool IsFixedDateRule { get; }
            public override bool Equals(object obj);
            public static bool operator ==(TimeZoneInfo.TransitionTime left, TimeZoneInfo.TransitionTime right);
            public static bool operator !=(TimeZoneInfo.TransitionTime left, TimeZoneInfo.TransitionTime right);
            public bool Equals(TimeZoneInfo.TransitionTime other);
            public override int GetHashCode();
            public static TimeZoneInfo.TransitionTime CreateFixedDateRule(DateTime timeOfDay, int month, int day);
            public static TimeZoneInfo.TransitionTime CreateFloatingDateRule(DateTime timeOfDay, int month, int week, System.DayOfWeek dayOfWeek);
            private static TimeZoneInfo.TransitionTime CreateTransitionTime(DateTime timeOfDay, int month, int week, int day, System.DayOfWeek dayOfWeek, bool isFixedDateRule);
            private static void ValidateTransitionTime(DateTime timeOfDay, int month, int week, int day, System.DayOfWeek dayOfWeek);
            void IDeserializationCallback.OnDeserialization(object sender);
            [SecurityPermission(SecurityAction.LinkDemand, Flags=SecurityPermissionFlag.SerializationFormatter)]
            void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context);
            private TransitionTime(SerializationInfo info, StreamingContext context);
        }
    }
}

