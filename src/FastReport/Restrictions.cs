namespace FastReport
{
    using System;

    [Flags]
    public enum Restrictions
    {
        public const Restrictions None = Restrictions.None;,
        public const Restrictions DontMove = Restrictions.DontMove;,
        public const Restrictions DontResize = Restrictions.DontResize;,
        public const Restrictions DontModify = Restrictions.DontModify;,
        public const Restrictions DontEdit = Restrictions.DontEdit;,
        public const Restrictions DontDelete = Restrictions.DontDelete;,
        public const Restrictions HideAllProperties = Restrictions.HideAllProperties;
    }
}

