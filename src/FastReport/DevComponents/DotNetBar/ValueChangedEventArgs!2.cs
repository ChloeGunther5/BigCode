namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ValueChangedEventArgs<T1, T2> : EventArgs
    {
        private T1 _OldValue;
        private T2 _NewValue;

        public ValueChangedEventArgs(T1 oldValue, T2 newValue);

        public T1 OldValue { get; }

        public T2 NewValue { get; }
    }
}

