namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ItemContainerAutoSizeBag : BaseItemAutoSizeBag
    {
        private bool m_MultiLine;
        private eOrientation m_LayoutOrientation;

        public override void RecordSetting(BaseItem item);
        public override void RestoreSettings();
    }
}

