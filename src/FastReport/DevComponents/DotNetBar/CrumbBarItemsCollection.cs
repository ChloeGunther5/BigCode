namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;

    public class CrumbBarItemsCollection : CollectionBase
    {
        private CrumbBar _Parent;

        public CrumbBarItemsCollection(CrumbBar parent);
        public int Add(CrumbBarItem ch);
        public bool Contains(CrumbBarItem value);
        internal void CopyTo(CrumbBarItem[] array);
        public void CopyTo(CrumbBarItem[] array, int index);
        private CrumbBarItem GetByName(string name);
        private int GetIndexByName(string name);
        public int IndexOf(CrumbBarItem value);
        public void Insert(int index, CrumbBarItem value);
        protected override void OnClear();
        protected override void OnClearComplete();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        protected override void OnSet(int index, object oldValue, object newValue);
        public void Remove(CrumbBarItem value);
        internal void SetParent(CrumbBar parent);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public CrumbBar Parent { get; }

        public CrumbBarItem this[int index] { get; set; }

        public CrumbBarItem this[string name] { get; set; }
    }
}

