namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(true), DefaultEvent("ItemClick"), ToolboxBitmap(typeof(ProgressSteps), "ProgressSteps.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.ProgressStepsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false)]
    public class ProgressSteps : ItemControl
    {
        private StepItemContainer _ViewContainer;
        private Size _PreferredSize;
        private string m_LicenseKey;

        public ProgressSteps();
        private void AdjustSize();
        private int GetAutoSizePreferredHeight();
        public override Size GetPreferredSize(Size proposedSize);
        private void InvalidateAutoSize();
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void RecalcSize();
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }

        [Browsable(true), Category("Appearance"), DevCoBrowsable(true), Description("Specifies the visual style of the control."), DefaultValue(9)]
        public eDotNetBarStyle Style { get; set; }

        [Browsable(false), Localizable(true)]
        public System.Windows.Forms.Padding Padding { get; set; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false), EditorBrowsable(EditorBrowsableState.Always)]
        public override bool AutoSize { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Image BackgroundImage { get; set; }

        [Category("Appearance"), DefaultValue(10), Description("Gets or sets the arrow pointer width for the StepItem objects hosted within this container.")]
        public int PointerSize { get; set; }

        [Browsable(false)]
        public override eBarImageSize ImageSize { get; set; }

        [Browsable(false)]
        public override ImageList ImagesLarge { get; set; }

        [Browsable(false)]
        public override ImageList ImagesMedium { get; set; }

        [Browsable(false)]
        public override Font KeyTipsFont { get; set; }

        [Browsable(false)]
        public override bool ShowShortcutKeysInToolTips { get; set; }

        [Browsable(false)]
        public override bool ThemeAware { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text { get; set; }

        [DefaultValue(""), Browsable(false)]
        public string LicenseKey { get; set; }
    }
}

