namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;

    public class ShortcutsCollection : CollectionBase
    {
        private BaseItem m_Parent;

        public ShortcutsCollection(BaseItem parent);
        public int Add(eShortcut key);
        public bool Contains(eShortcut value);
        public void CopyTo(eShortcut[] array, int index);
        public void FromString(string Data, string Delimiter);
        public int IndexOf(eShortcut value);
        public void Insert(int index, eShortcut value);
        protected override void OnClear();
        protected override void OnClearComplete();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemove(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        private void RefreshOwnerShortcuts();
        public void Remove(eShortcut value);
        private void RemoveOwnerShortcuts();
        public string ToString(string Delimiter);

        public eShortcut this[int index] { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public BaseItem Parent { get; set; }
    }
}

