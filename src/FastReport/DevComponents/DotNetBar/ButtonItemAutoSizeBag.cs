namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class ButtonItemAutoSizeBag : BaseItemAutoSizeBag
    {
        private eButtonStyle m_ButtonStyle;
        private eImagePosition m_ImagePosition;
        private Size m_ImageFixedSize;
        private string m_Text;

        public ButtonItemAutoSizeBag();
        public override void RecordSetting(BaseItem item);
        public override void RestoreSettings();
    }
}

