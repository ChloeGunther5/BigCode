namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class CenturySelectorControl : BaseItemControl
    {
        private CenturySelectorContainer _CenturySelector;

        public CenturySelectorControl();
        protected override void OnResize(EventArgs e);

        public CenturySelectorContainer CenturySelector { get; }
    }
}

