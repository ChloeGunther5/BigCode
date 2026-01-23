namespace FastReport.DevComponents.DotNetBar.Animation
{
    using System;
    using System.Reflection;

    internal class AnimationRequest
    {
        private PropertyInfo _TargetProperty;
        private object _Target;
        private object _From;
        private object _To;
        private double _ToValue;
        private double _FromValue;

        public AnimationRequest(object target, string targetPropertyName, object to);
        public AnimationRequest(object target, string targetPropertyName, object from, object to);
        private static double GetDoubleValue(object value);
        internal double GetFromValue();
        internal double GetToValue();

        public object Target { get; set; }

        public object From { get; set; }

        public object To { get; set; }

        internal PropertyInfo Property { get; }
    }
}

