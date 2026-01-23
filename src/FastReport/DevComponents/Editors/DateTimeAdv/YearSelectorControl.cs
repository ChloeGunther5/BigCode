namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class YearSelectorControl : BaseItemControl
    {
        private YearSelectorContainer _YearSelector;

        public YearSelectorControl();
        protected override void OnResize(EventArgs e);

        public YearSelectorContainer YearSelector { get; }
    }
}

