namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class OfficeListBoxItemPainter : ListBoxItemPainter
    {
        private Office2007CheckBoxItemPainter _CheckBoxPainter;

        private Office2007CheckBoxStateColorTable GetCheckBoxStateColorTable(eMouseState state);
        public override void Paint(ListBoxItemRendererEventArgs e);

        public Office2007CheckBoxItemPainter CheckBoxPainter { get; set; }
    }
}

