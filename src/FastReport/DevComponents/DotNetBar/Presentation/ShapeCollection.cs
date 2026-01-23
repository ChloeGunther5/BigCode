namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using System;
    using System.Collections;
    using System.Reflection;

    internal class ShapeCollection : CollectionBase
    {
        public int Add(Shape shape);
        public bool Contains(Shape value);
        internal void CopyTo(Shape[] array);
        public void CopyTo(Shape[] array, int index);
        public int IndexOf(Shape value);
        public void Insert(int index, Shape value);
        public void Remove(Shape value);

        public Shape this[int index] { get; set; }
    }
}

