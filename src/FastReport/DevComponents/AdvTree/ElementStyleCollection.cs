namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.Reflection;

    public class ElementStyleCollection : CollectionBase
    {
        private FastReport.DevComponents.AdvTree.AdvTree m_TreeControl;

        public int Add(ElementStyle style) => 
            base.List.Add(style);

        public bool Contains(ElementStyle value) => 
            base.List.Contains(value);

        internal void CopyTo(ElementStyle[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(ElementStyle[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        public int IndexOf(ElementStyle value) => 
            base.List.IndexOf(value);

        public void Insert(int index, ElementStyle value)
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
            ElementStyle style = value as ElementStyle;
            if ((style.Parent != null) && !ReferenceEquals(style.Parent, this))
            {
                style.Parent.Remove(style);
            }
            style.Parent = this;
        }

        protected override void OnRemoveComplete(int index, object value)
        {
            base.OnRemoveComplete(index, value);
            (value as ElementStyle).Parent = null;
        }

        public void Remove(ElementStyle value)
        {
            base.List.Remove(value);
        }

        internal FastReport.DevComponents.AdvTree.AdvTree TreeControl
        {
            get => 
                this.m_TreeControl;
            set => 
                this.m_TreeControl = value;
        }

        public ElementStyle this[int index]
        {
            get => 
                (ElementStyle) base.List[index];
            set => 
                base.List[index] = value;
        }

        public ElementStyle this[string name]
        {
            get
            {
                ElementStyle style2;
                using (IEnumerator enumerator = base.List.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            ElementStyle current = (ElementStyle) enumerator.Current;
                            if (current.Name != name)
                            {
                                continue;
                            }
                            style2 = current;
                        }
                        else
                        {
                            return null;
                        }
                        break;
                    }
                }
                return style2;
            }
        }
    }
}

