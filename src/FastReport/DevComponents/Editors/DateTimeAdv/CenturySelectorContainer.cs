namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class CenturySelectorContainer : ItemContainer
    {
        private Size _FixedButtonSize;
        private ItemContainer _YearsContainer;
        private LabelItem _CenturyLabel;
        private EventHandler SelectedCenturyChanged;
        private Color _TextColor;
        private int _CenturyYearStart;
        private int _SelectedYear;

        public event EventHandler SelectedCenturyChanged;

        public CenturySelectorContainer();
        private void CenturyClick(object sender, EventArgs e);
        protected override void OnFixedSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnSelectedCenturyChanged(EventArgs e);
        private void OnTextColorChanged();
        private void SetTextColor(SubItemsCollection subItems);
        private void UpdateYears();
        private void YearsDecreaseClick(object sender, EventArgs e);
        private void YearsIncreaseClick(object sender, EventArgs e);

        public Color TextColor { get; set; }

        public int CenturyYearStart { get; set; }

        public int SelectedCentury { get; set; }
    }
}

