namespace FastReport.DevComponents.Editors
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class VisualItemCollection : CollectionBase
    {
        private VisualGroup _Parent;

        public VisualItemCollection()
        {
        }

        public VisualItemCollection(VisualGroup parent)
        {
            this._Parent = parent;
        }

        public int Add(VisualItem item) => 
            base.List.Add(item);

        public void AddRange(VisualItem[] items)
        {
            foreach (VisualItem item in items)
            {
                this.Add(item);
            }
        }

        public void AddRange(IList items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                this.Add((VisualItem) items[i]);
            }
        }

        public bool Contains(VisualItem value) => 
            base.List.Contains(value);

        internal void CopyTo(VisualItem[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(VisualItem[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        public int IndexOf(VisualItem value) => 
            base.List.IndexOf(value);

        public void Insert(int index, VisualItem value)
        {
            base.List.Insert(index, value);
        }

        protected override void OnClear()
        {
            if (this._Parent != null)
            {
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(null, null, eCollectionChangeType.Clearing));
            }
            base.OnClear();
        }

        protected override void OnClearComplete()
        {
            if (this._Parent != null)
            {
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(null, null, eCollectionChangeType.Cleared));
            }
            base.OnClearComplete();
        }

        protected override void OnInsert(int index, object value)
        {
            if (this._Parent != null)
            {
                VisualItem[] added = new VisualItem[] { (VisualItem) value };
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(added, null, eCollectionChangeType.Adding));
            }
            base.OnInsert(index, value);
        }

        protected override void OnInsertComplete(int index, object value)
        {
            if (this._Parent != null)
            {
                VisualItem[] added = new VisualItem[] { (VisualItem) value };
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(added, null, eCollectionChangeType.Added));
            }
            base.OnInsertComplete(index, value);
        }

        protected override void OnRemove(int index, object value)
        {
            if (this._Parent != null)
            {
                VisualItem[] removed = new VisualItem[] { (VisualItem) value };
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(null, removed, eCollectionChangeType.Removing));
            }
            base.OnRemove(index, value);
        }

        protected override void OnRemoveComplete(int index, object value)
        {
            if (this._Parent != null)
            {
                VisualItem[] removed = new VisualItem[] { (VisualItem) value };
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(null, removed, eCollectionChangeType.Removed));
            }
            base.OnRemoveComplete(index, value);
        }

        protected override void OnSet(int index, object oldValue, object newValue)
        {
            if (this._Parent != null)
            {
                VisualItem[] added = new VisualItem[] { (VisualItem) oldValue };
                VisualItem[] removed = new VisualItem[] { (VisualItem) newValue };
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(added, removed, eCollectionChangeType.Removing));
            }
            base.OnSet(index, oldValue, newValue);
        }

        protected override void OnSetComplete(int index, object oldValue, object newValue)
        {
            if (this._Parent != null)
            {
                VisualItem[] added = new VisualItem[] { (VisualItem) oldValue };
                VisualItem[] removed = new VisualItem[] { (VisualItem) newValue };
                this._Parent.ProcessItemsCollectionChanged(new CollectionChangedInfo(added, removed, eCollectionChangeType.Removed));
            }
            base.OnSetComplete(index, oldValue, newValue);
        }

        public void Remove(VisualItem value)
        {
            base.List.Remove(value);
        }

        internal VisualGroup Parent
        {
            get => 
                this._Parent;
            set => 
                this._Parent = value;
        }

        public VisualItem this[int index]
        {
            get => 
                (VisualItem) base.List[index];
            set => 
                base.List[index] = value;
        }
    }
}

