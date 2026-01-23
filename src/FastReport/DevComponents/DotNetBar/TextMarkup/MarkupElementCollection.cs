namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Collections;
    using System.Reflection;

    internal class MarkupElementCollection : CollectionBase
    {
        private MarkupElement m_Parent;

        public MarkupElementCollection(MarkupElement parent);
        public int Add(MarkupElement MarkupElement);
        public bool Contains(MarkupElement value);
        internal void CopyTo(MarkupElement[] array);
        public void CopyTo(MarkupElement[] array, int index);
        public int IndexOf(MarkupElement value);
        public void Insert(int index, MarkupElement value);
        protected override void OnClear();
        protected override void OnInsertComplete(int index, object value);
        protected override void OnRemoveComplete(int index, object value);
        public void Remove(MarkupElement value);

        public MarkupElement Parent { get; set; }

        public MarkupElement this[int index] { get; set; }
    }
}

