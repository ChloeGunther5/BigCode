namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.MetroAppButtonDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignTimeVisible(false), DefaultEvent("Click")]
    public class MetroAppButton : ButtonItem
    {
        private bool _ThumbTucked;
        private MetroTabItem _LastSelectedTabItem;
        private bool _BackstageTabEnabled;
        private SuperTabControl _BackstageTab;

        public MetroAppButton();
        internal void BackstageMnemonicProcessed(char charCode);
        private void BackstageTabLeave(object sender, EventArgs e);
        public override void ContainerLostFocus(bool appLostFocus);
        protected override void Dispose(bool disposing);
        private void OnBackstageTabChanged(SuperTabControl oldValue, SuperTabControl newValue);
        protected override void OnCommandChanged();
        protected internal override void OnExpandChange();
        internal void OnMenuPaint(ItemPaintArgs pa);
        protected override void OnStyleChanged();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ProcessEscapeKey(Keys keyData);
        public override void RecalcSize();
        private void UpdateBackstageTabSize();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue(false)]
        public override bool Expanded { get; set; }

        internal override bool PopupPositionAdjusted { get; set; }

        protected override bool IsRightHanded { get; }

        protected override bool IsPulseEnabed { get; }

        private FastReport.DevComponents.DotNetBar.Metro.MetroTabStrip MetroTabStrip { get; }

        [DefaultValue(true), Description("Indicates whether control set on BackstageTab property is used on application menu popup."), Category("Behavior")]
        public bool BackstageTabEnabled { get; set; }

        [Category("Behavior"), Description("Indicates backstage tab that is displayed instead of popup menu."), DefaultValue((string) null)]
        public SuperTabControl BackstageTab { get; set; }

        protected override bool CanShowPopup { get; }
    }
}

