namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;

    internal class Office2010SwitchButtonPainter : SwitchButtonPainter, IOffice2007Painter
    {
        private static readonly int SwitchCornerSize;
        private Office2007ColorTable _ColorTable;

        static Office2010SwitchButtonPainter();
        public override void Paint(SwitchButtonRenderEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

