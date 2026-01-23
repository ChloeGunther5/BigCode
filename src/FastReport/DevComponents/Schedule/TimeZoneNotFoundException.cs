namespace FastReport.DevComponents.Schedule
{
    using System;
    using System.Runtime.Serialization;
    using System.Security.Permissions;

    [Serializable, HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort=true)]
    public class TimeZoneNotFoundException : Exception
    {
        public TimeZoneNotFoundException();
        public TimeZoneNotFoundException(string message);
        protected TimeZoneNotFoundException(SerializationInfo info, StreamingContext context);
        public TimeZoneNotFoundException(string message, Exception innerException);
    }
}

