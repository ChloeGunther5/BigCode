namespace FastReport.DevComponents.DotNetBar.Primitives
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Reflection;
    using System.Runtime.InteropServices;

    [Serializable, DebuggerDisplay("Count = {Count}"), ComVisible(false)]
    public class CustomCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IList, ICollection, IEnumerable, INotifyPropertyChanged, INotifyCollectionChanged
    {
        private PropertyChangedEventHandler PropertyChanged;
        private CustomCollection<T>.SimpleMonitor _monitor;
        private object _SyncRoot;
        private readonly IList<T> _Items;
        private bool _FloatLastItem;
        private NotifyCollectionChangedEventHandler CollectionChanged;

        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public event PropertyChangedEventHandler PropertyChanged;

        public CustomCollection();
        public CustomCollection(IList<T> list);
        public CustomCollection(int capacity);
        public void Add(T item);
        protected IDisposable BlockReentrancy();
        protected void CheckReentrancy();
        public void Clear();
        protected virtual void ClearItems();
        public bool Contains(T item);
        public void CopyTo(T[] array);
        public void CopyTo(T[] array, int index);
        public void Dispose();
        public IEnumerator<T> GetEnumerator();
        protected IList<T> GetItemsDirect();
        public int IndexOf(T item);
        public void Insert(int index, T item);
        protected virtual void InsertItem(int index, T item);
        private static bool IsCompatibleObject(object value);
        protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e);
        private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index);
        private void OnCollectionChanged(NotifyCollectionChangedAction action, object oldItem, object newItem, int index);
        protected virtual void OnCollectionReadAccess();
        private void OnCollectionReset();
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e);
        public bool Remove(T item);
        public void RemoveAt(int index);
        protected virtual void RemoveItem(int index);
        protected virtual void SetItem(int index, T item);
        void ICollection.CopyTo(Array array, int index);
        IEnumerator IEnumerable.GetEnumerator();
        int IList.Add(object value);
        bool IList.Contains(object value);
        int IList.IndexOf(object value);
        void IList.Insert(int index, object value);
        void IList.Remove(object value);
        private static void VerifyValueType(object value);

        public int Count { get; }

        private string CountString { get; }

        internal bool FloatLastItem { get; set; }

        public T this[int index] { get; set; }

        private string ItemString { get; }

        object IList.this[int index] { get; set; }

        bool IList.IsFixedSize { get; }

        bool IList.IsReadOnly { get; }

        protected IList<T> Items { get; }

        bool ICollection.IsSynchronized { get; }

        bool ICollection<T>.IsReadOnly { get; }

        object ICollection.SyncRoot { get; }

        [Serializable]
        private class SimpleMonitor : IDisposable
        {
            private int _BusyCount;

            public void Dispose();
            public void Enter();

            public bool Busy { get; }
        }
    }
}

