namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Reflection;

    public class BubbleButtonCollection : CollectionBase
    {
        private BubbleBarTab m_Parent;
        private bool m_IgnoreEvents;

        internal BubbleButtonCollection(BubbleBarTab parent)
        {
            this.m_Parent = parent;
        }

        internal int _Add(BubbleButton item)
        {
            this.m_IgnoreEvents = true;
            int num = 0;
            try
            {
                num = base.List.Add(item);
            }
            finally
            {
                this.m_IgnoreEvents = false;
            }
            return num;
        }

        internal void _Add(BubbleButton item, int Position)
        {
            this.m_IgnoreEvents = true;
            try
            {
                base.List.Insert(Position, item);
            }
            finally
            {
                this.m_IgnoreEvents = false;
            }
        }

        internal void _Clear()
        {
            this.m_IgnoreEvents = true;
            try
            {
                base.List.Clear();
            }
            finally
            {
                this.m_IgnoreEvents = false;
            }
        }

        internal void _Remove(BubbleButton item)
        {
            this.m_IgnoreEvents = true;
            try
            {
                base.List.Remove(item);
            }
            finally
            {
                this.m_IgnoreEvents = false;
            }
        }

        public virtual int Add(BubbleButton item) => 
            this.Add(item, -1);

        public virtual int Add(BubbleButton item, int Position)
        {
            int num = Position;
            if (Position >= 0)
            {
                base.List.Insert(Position, item);
            }
            else
            {
                num = base.List.Add(item);
            }
            return num;
        }

        public virtual void AddRange(BubbleButton[] items)
        {
            foreach (BubbleButton button in items)
            {
                this.Add(button);
            }
        }

        public virtual bool Contains(BubbleButton value) => 
            base.List.Contains(value);

        public virtual bool Contains(string name)
        {
            bool flag;
            using (IEnumerator enumerator = base.List.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BubbleButton current = (BubbleButton) enumerator.Current;
                        if (current.Name != name)
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        internal void CopyTo(IBlock[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(ArrayList list)
        {
            if (list != null)
            {
                foreach (BubbleButton button in this)
                {
                    list.Add(button);
                }
            }
        }

        public virtual void CopyTo(BubbleButton[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        public virtual int IndexOf(BubbleButton value) => 
            base.List.IndexOf(value);

        public virtual int IndexOf(string name)
        {
            int num2;
            int num = -1;
            using (IEnumerator enumerator = base.List.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BubbleButton current = (BubbleButton) enumerator.Current;
                        num++;
                        if (current.Name != name)
                        {
                            continue;
                        }
                        num2 = num;
                    }
                    else
                    {
                        return -1;
                    }
                    break;
                }
            }
            return num2;
        }

        public virtual void Insert(int index, BubbleButton item)
        {
            this.Add(item, index);
        }

        protected override void OnClear()
        {
            if (!this.m_IgnoreEvents && (this.m_Parent != null))
            {
                this.m_Parent.OnButtonsCollectionClear();
            }
            base.OnClear();
        }

        protected override void OnInsert(int index, object value)
        {
            BubbleButton item = value as BubbleButton;
            if ((item.Parent != null) && !ReferenceEquals(item.Parent, this.Parent))
            {
                item.Parent.Buttons.Remove(item);
            }
            base.OnInsert(index, value);
        }

        protected override void OnInsertComplete(int index, object value)
        {
            if (!this.m_IgnoreEvents)
            {
                BubbleButton button = value as BubbleButton;
                button.SetParentCollection(this);
                this.m_Parent.OnButtonInserted(button);
            }
            base.OnInsertComplete(index, value);
        }

        protected override void OnRemove(int index, object value)
        {
            base.OnRemove(index, value);
        }

        protected override void OnRemoveComplete(int index, object value)
        {
            if (!this.m_IgnoreEvents)
            {
                BubbleButton button = value as BubbleButton;
                button.SetParentCollection(null);
                this.m_Parent.OnButtonRemoved(button);
            }
            base.OnRemoveComplete(index, value);
        }

        protected override void OnSet(int index, object oldValue, object newValue)
        {
            if (newValue == null)
            {
                throw new InvalidOperationException("Setting of null values to BubbleButtonCollection is not allowed.");
            }
            BubbleButton item = newValue as BubbleButton;
            if (item.Parent != null)
            {
                item.Parent.Buttons.Remove(item);
            }
            base.OnSet(index, oldValue, newValue);
        }

        protected override void OnSetComplete(int index, object oldValue, object newValue)
        {
            if (!this.m_IgnoreEvents)
            {
                BubbleButton button = newValue as BubbleButton;
                button.SetParentCollection(this);
                this.m_Parent.OnButtonInserted(button);
            }
            base.OnSetComplete(index, oldValue, newValue);
        }

        public virtual void Remove(BubbleButton item)
        {
            base.List.Remove(item);
        }

        public void Remove(int index)
        {
            this.Remove((BubbleButton) base.List[index]);
        }

        public virtual void Remove(string name)
        {
            this.Remove(this[name]);
        }

        internal BubbleBarTab Parent =>
            this.m_Parent;

        public virtual BubbleButton this[int index]
        {
            get => 
                (BubbleButton) base.List[index];
            set => 
                base.List[index] = value;
        }

        public virtual BubbleButton this[string name]
        {
            get => 
                (BubbleButton) base.List[this.IndexOf(name)];
            set => 
                base.List[this.IndexOf(name)] = value;
        }
    }
}

