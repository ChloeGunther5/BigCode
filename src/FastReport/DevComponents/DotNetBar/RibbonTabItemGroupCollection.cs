namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Threading;

    public class RibbonTabItemGroupCollection : CollectionBase
    {
        private EventHandler GroupRemoved;
        private EventHandler GroupAdded;
        private RibbonStrip m_Owner;

        public event EventHandler GroupAdded
        {
            add
            {
                EventHandler groupAdded = this.GroupAdded;
                while (true)
                {
                    EventHandler comparand = groupAdded;
                    EventHandler handler3 = comparand + value;
                    groupAdded = Interlocked.CompareExchange<EventHandler>(ref this.GroupAdded, handler3, comparand);
                    if (ReferenceEquals(groupAdded, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler groupAdded = this.GroupAdded;
                while (true)
                {
                    EventHandler comparand = groupAdded;
                    EventHandler handler3 = comparand - value;
                    groupAdded = Interlocked.CompareExchange<EventHandler>(ref this.GroupAdded, handler3, comparand);
                    if (ReferenceEquals(groupAdded, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler GroupRemoved
        {
            add
            {
                EventHandler groupRemoved = this.GroupRemoved;
                while (true)
                {
                    EventHandler comparand = groupRemoved;
                    EventHandler handler3 = comparand + value;
                    groupRemoved = Interlocked.CompareExchange<EventHandler>(ref this.GroupRemoved, handler3, comparand);
                    if (ReferenceEquals(groupRemoved, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler groupRemoved = this.GroupRemoved;
                while (true)
                {
                    EventHandler comparand = groupRemoved;
                    EventHandler handler3 = comparand - value;
                    groupRemoved = Interlocked.CompareExchange<EventHandler>(ref this.GroupRemoved, handler3, comparand);
                    if (ReferenceEquals(groupRemoved, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public int Add(RibbonTabItemGroup tab) => 
            base.List.Add(tab);

        public void AddRange(RibbonTabItemGroup[] groups)
        {
            foreach (RibbonTabItemGroup group in groups)
            {
                base.List.Add(group);
            }
        }

        public bool Contains(RibbonTabItemGroup value) => 
            base.List.Contains(value);

        internal void CopyTo(RibbonTabItemGroup[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(RibbonTabItemGroup[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        public int IndexOf(RibbonTabItemGroup value) => 
            base.List.IndexOf(value);

        public void Insert(int index, RibbonTabItemGroup value)
        {
            base.List.Insert(index, value);
        }

        protected override void OnClear()
        {
            base.OnClear();
        }

        protected override void OnInsertComplete(int index, object value)
        {
            base.OnInsertComplete(index, value);
            RibbonTabItemGroup sender = value as RibbonTabItemGroup;
            if (this.m_Owner != null)
            {
                sender.ParentRibbonStrip = this.m_Owner;
            }
            if (this.GroupAdded != null)
            {
                this.GroupAdded(sender, new EventArgs());
            }
        }

        protected override void OnRemoveComplete(int index, object value)
        {
            base.OnRemoveComplete(index, value);
            RibbonTabItemGroup sender = value as RibbonTabItemGroup;
            sender.ParentRibbonStrip = null;
            if (this.GroupRemoved != null)
            {
                this.GroupRemoved(sender, new EventArgs());
            }
        }

        public void Remove(RibbonTabItemGroup value)
        {
            base.List.Remove(value);
        }

        public RibbonTabItemGroup this[int index]
        {
            get => 
                (RibbonTabItemGroup) base.List[index];
            set => 
                base.List[index] = value;
        }

        public RibbonTabItemGroup this[string name]
        {
            get
            {
                RibbonTabItemGroup group2;
                using (IEnumerator enumerator = base.List.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            RibbonTabItemGroup current = (RibbonTabItemGroup) enumerator.Current;
                            if (current.Name != name)
                            {
                                continue;
                            }
                            group2 = current;
                        }
                        else
                        {
                            return null;
                        }
                        break;
                    }
                }
                return group2;
            }
        }

        internal RibbonStrip Owner
        {
            get => 
                this.m_Owner;
            set => 
                this.m_Owner = value;
        }
    }
}

