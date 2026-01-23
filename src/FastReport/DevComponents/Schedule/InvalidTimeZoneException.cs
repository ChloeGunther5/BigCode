namespace FastReport.DevComponents.Schedule
{
    using System;
    using System.Runtime.Serialization;
    using System.Security.Permissions;

    [Serializable, HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort=true)]
    public class InvalidTimeZoneException : Exception
    {
        public InvalidTimeZoneException();
        public InvalidTimeZoneException(string message);
        protected InvalidTimeZoneException(SerializationInfo info, StreamingContext context);
        public InvalidTimeZoneException(string message, Exception innerException);
    }
}

