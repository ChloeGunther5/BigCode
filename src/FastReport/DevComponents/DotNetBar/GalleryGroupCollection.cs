namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class GalleryGroupCollection : CollectionBase
    {
        private EventHandler GroupRemoved;
        private EventHandler GroupAdded;
        private GalleryContainer m_Owner;

        public event EventHandler GroupAdded;

        public event EventHandler GroupRemoved;

        public int Add(GalleryGroup tab);
        public void AddRange(GalleryGroup[] groups);
        public bool Contains(GalleryGroup value);
        internal void CopyTo(GalleryGroup[] array);
        public void CopyTo(GalleryGroup[] array, int index);
        public int IndexOf(GalleryGroup value);
        public void Insert(int index, GalleryGroup value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(GalleryGroup value);

        public GalleryGroup this[int index] { get; set; }

        public GalleryGroup this[string name] { get; }

        internal GalleryContainer Owner { get; set; }
    }
}

