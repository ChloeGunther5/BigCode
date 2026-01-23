namespace FastReport.DevComponents.Editors
{
    using System;

    public class CollectionChangedInfo
    {
        private VisualItem[] _Added;
        private VisualItem[] _Removed;
        private eCollectionChangeType _ChangeType;

        public CollectionChangedInfo(VisualItem[] added, VisualItem[] removed, eCollectionChangeType changeType)
        {
            this._Added = added;
            this._Removed = removed;
            this._ChangeType = changeType;
        }

        public VisualItem[] Added =>
            this._Added;

        public VisualItem[] Removed =>
            this._Removed;

        public eCollectionChangeType ChangeType =>
            this._ChangeType;
    }
}

