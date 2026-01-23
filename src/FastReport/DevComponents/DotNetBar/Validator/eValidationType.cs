namespace FastReport.DevComponents.DotNetBar.Validator
{
    using System;

    [Flags]
    public enum eValidationType
    {
        public const eValidationType Manual = eValidationType.Manual;,
        public const eValidationType ValidatingEventPerControl = eValidationType.ValidatingEventPerControl;,
        public const eValidationType ValidatingEventOnContainer = eValidationType.ValidatingEventOnContainer;
    }
}

