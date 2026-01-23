namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class ValueChangingSourceEventArgs<T1, T2, T3> : CancelEventArgs
    {
        private T1 _OldValue;
        private T2 _NewValue;
        private T3 _EventSource;

        public ValueChangingSourceEventArgs(T1 oldValue, T2 newValue, T3 eventSource);

        public T1 OldValue { get; }

        public T2 NewValue { get; }

        public T3 EventSource { get; }
    }
}

