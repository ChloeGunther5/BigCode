namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ValueChangedEventArgs<T1, T2, T3> : EventArgs
    {
        private T1 _OldValue;
        private T2 _NewValue;
        private T3 _EventSource;

        public ValueChangedEventArgs(T1 oldValue, T2 newValue, T3 eventSource);

        public T1 OldValue { get; }

        public T2 NewValue { get; }

        public T3 EventSource { get; }
    }
}

