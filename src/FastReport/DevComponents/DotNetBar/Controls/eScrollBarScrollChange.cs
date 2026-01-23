namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;

    [Flags]
    public enum eScrollBarScrollChange
    {
        public const eScrollBarScrollChange Vertical = eScrollBarScrollChange.Vertical;,
        public const eScrollBarScrollChange Horizontal = eScrollBarScrollChange.Horizontal;,
        public const eScrollBarScrollChange MouseWheel = eScrollBarScrollChange.MouseWheel;
    }
}

