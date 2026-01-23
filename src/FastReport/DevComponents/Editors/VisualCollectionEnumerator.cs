namespace FastReport.DevComponents.Editors
{
    using System;
    using System.Collections;

    internal class VisualCollectionEnumerator : IEnumerable, IEnumerator
    {
        private IList _ParentCollection;
        private int _CurrentIndex = -1;
        private int _Direction = 1;
        private int _Start = -1;
        private int _End = -1;

        public VisualCollectionEnumerator(VisualItemCollection parentCollection, bool rightToLeft)
        {
            this._ParentCollection = parentCollection;
            if (!rightToLeft)
            {
                this._Start = 0;
                this._End = parentCollection.Count;
            }
            else
            {
                this._Direction = -1;
                this._Start = parentCollection.Count - 1;
                this._End = -1;
            }
        }

        public IEnumerator GetEnumerator() => 
            this;

        public bool MoveNext()
        {
            if ((this._CurrentIndex == this._End) && (this._CurrentIndex >= 0))
            {
                throw new InvalidOperationException("Enumerator cannot advance beyond the boundaries of array. Use Reset to reset enumerator");
            }
            if (this._CurrentIndex == -1)
            {
                this._CurrentIndex = this._Start - this._Direction;
            }
            this._CurrentIndex += this._Direction;
            return (this._CurrentIndex != this._End);
        }

        public void Reset()
        {
            this._CurrentIndex = -1;
        }

        public object Current
        {
            get
            {
                if (this._CurrentIndex < 0)
                {
                    throw new InvalidOperationException("IEnumerator Pointer is invalid. Use MoveNext to advance enumerator.");
                }
                return this._ParentCollection[this._CurrentIndex];
            }
        }

        internal int CurrentIndex
        {
            get => 
                this._CurrentIndex;
            set => 
                this._CurrentIndex = value;
        }
    }
}

