namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class YearSelectorContainer : ItemContainer
    {
        private Size _FixedButtonSize;
        private ItemContainer _YearsContainer;
        private LabelItem _CenturyLabel;
        private EventHandler SelectedYearChanged;
        private Color _TextColor;
        private int _CenturyYearStart;
        private int _SelectedYear;
        private CenturySelectorControl _CenturySelector;

        public event EventHandler SelectedYearChanged;

        public YearSelectorContainer();
        private void AnimationCompleted(object sender, EventArgs e);
        protected override void OnFixedSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnSelectedYearChanged(EventArgs e);
        private void OnTextColorChanged();
        private void SelectedCenturyChanged(object sender, EventArgs e);
        private void SetTextColor(SubItemsCollection subItems);
        private void ShowCenturySelector(object sender, EventArgs e);
        private void UpdateYears();
        private void YearClick(object sender, EventArgs e);
        private void YearsDecreaseClick(object sender, EventArgs e);
        private void YearsIncreaseClick(object sender, EventArgs e);

        public Color TextColor { get; set; }

        public int CenturyYearStart { get; set; }

        public int SelectedYear { get; set; }
    }
}

