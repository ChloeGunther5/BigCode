namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;

    public class SubItemsCollection : CollectionBase
    {
        private BaseItem m_ParentItem;
        protected bool m_IgnoreEvents;
        private bool m_AllowParentRemove;

        internal SubItemsCollection(BaseItem parent);
        internal int _Add(BaseItem item);
        internal void _Add(BaseItem item, int Position);
        internal void _Clear();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void _Insert(int index, BaseItem item);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void _Remove(BaseItem item);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void _RemoveAt(int index);
        public virtual int Add(BaseItem item);
        public virtual int Add(BaseItem item, int Position);
        public virtual void AddRange(BaseItem[] items);
        public virtual bool Contains(BaseItem value);
        public virtual bool Contains(string name);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void CopyTo(ArrayList list);
        public virtual void CopyTo(BaseItem[] array, int index);
        internal void CopyToFromIndex(BaseItem[] array, int fromCollectionIndex);
        public virtual int IndexOf(BaseItem value);
        public virtual int IndexOf(string name);
        public virtual void Insert(int index, BaseItem item);
        public virtual void InsertRange(int startPosition, BaseItem[] items);
        protected override void OnClear();
        protected override void OnInsert(int index, object value);
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemove(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public virtual void Remove(BaseItem item);
        public void Remove(int index);
        public virtual void Remove(string name);
        protected virtual void RemoveCompleteInternal(int index, object value);
        protected virtual void RemoveInternal(int index, object value);
        public virtual void RemoveRange(BaseItem[] items);
        public void Sort();
        private void Sort(IComparer comparer);

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AllowParentRemove { get; set; }

        public virtual BaseItem this[int index] { get; set; }

        public virtual BaseItem this[string name] { get; set; }

        internal bool IgnoreEvents { get; set; }
    }
}

