namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class ValueChangingEventArgs<T1, T2> : CancelEventArgs
    {
        private T1 _OldValue;
        private T2 _NewValue;

        public ValueChangingEventArgs(T1 oldValue, T2 newValue);

        public T1 OldValue { get; }

        public T2 NewValue { get; }
    }
}

