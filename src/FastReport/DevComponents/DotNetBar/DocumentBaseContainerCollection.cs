namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class DocumentBaseContainerCollection : CollectionBase
    {
        private EventHandler DocumentRemoved;
        private EventHandler DocumentAdded;
        private DocumentBaseContainer m_Owner;

        public event EventHandler DocumentAdded;

        public event EventHandler DocumentRemoved;

        public int Add(DocumentBaseContainer tab);
        public void AddRange(DocumentBaseContainer[] documents);
        public bool Contains(DocumentBaseContainer value);
        internal void CopyTo(DocumentBaseContainer[] array);
        public void CopyTo(DocumentBaseContainer[] array, int index);
        public int IndexOf(DocumentBaseContainer value);
        public void Insert(int index, DocumentBaseContainer value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(DocumentBaseContainer value);

        public DocumentBaseContainer this[int index] { get; set; }

        internal DocumentBaseContainer Owner { get; set; }

        public int VisibleCount { get; }
    }
}

