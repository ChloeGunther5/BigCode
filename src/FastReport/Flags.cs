namespace FastReport
{
    using System;

    [Flags]
    public enum Flags
    {
        public const Flags None = Flags.None;,
        public const Flags CanMove = Flags.CanMove;,
        public const Flags CanResize = Flags.CanResize;,
        public const Flags CanDelete = Flags.CanDelete;,
        public const Flags CanEdit = Flags.CanEdit;,
        public const Flags CanChangeOrder = Flags.CanChangeOrder;,
        public const Flags CanChangeParent = Flags.CanChangeParent;,
        public const Flags CanCopy = Flags.CanCopy;,
        public const Flags CanDraw = Flags.CanDraw;,
        public const Flags CanGroup = Flags.CanGroup;,
        public const Flags CanWriteChildren = Flags.CanWriteChildren;,
        public const Flags CanWriteBounds = Flags.CanWriteBounds;,
        public const Flags HasSmartTag = Flags.HasSmartTag;,
        public const Flags HasGlobalName = Flags.HasGlobalName;,
        public const Flags CanShowChildrenInReportTree = Flags.CanShowChildrenInReportTree;,
        public const Flags InterceptsPreviewMouseEvents = Flags.InterceptsPreviewMouseEvents;
    }
}

