namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;

    public class ConnectorPointsCollection : CollectionBase
    {
        private Node m_ParentNode;

        public int Add(Point p) => 
            base.List.Add(p);

        public void AddRange(Point[] ap)
        {
            foreach (Point point in ap)
            {
                this.Add(point);
            }
        }

        public bool Contains(Point value) => 
            base.List.Contains(value);

        internal void CopyTo(Point[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(Point[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        public int IndexOf(Point value) => 
            base.List.IndexOf(value);

        public void Insert(int index, Point value)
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
        }

        protected override void OnRemoveComplete(int index, object value)
        {
            base.OnRemoveComplete(index, value);
        }

        public void Remove(Point value)
        {
            base.List.Remove(value);
        }

        internal void SetParentNode(Node parent)
        {
            this.m_ParentNode = parent;
        }

        public Point[] ToArray()
        {
            Point[] array = new Point[base.Count];
            this.CopyTo(array);
            return array;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Node ParentNode =>
            this.m_ParentNode;

        public Point this[int index]
        {
            get => 
                (Point) base.List[index];
            set => 
                base.List[index] = value;
        }
    }
}

