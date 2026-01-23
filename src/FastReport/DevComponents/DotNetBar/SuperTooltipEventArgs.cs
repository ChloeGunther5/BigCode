namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SuperTooltipEventArgs : EventArgs
    {
        public bool Cancel;
        public readonly object Source;
        public readonly SuperTooltipInfo TooltipInfo;
        public Point Location;
        public Size TooltipSize;

        public SuperTooltipEventArgs(object source, SuperTooltipInfo info, Point location)
        {
            this.Source = source;
            this.TooltipInfo = info;
            this.Location = location;
        }
    }
}

