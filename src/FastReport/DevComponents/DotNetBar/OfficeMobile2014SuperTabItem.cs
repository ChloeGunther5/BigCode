namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class OfficeMobile2014SuperTabItem : SuperTabItemBaseDisplay
    {
        private const int Radius = 8;
        private const int Dia = 0x10;
        private const int Offset = 2;
        private const int StripeTop = 7;
        private const int StripeBot = 5;
        private const int PadFill = 3;

        public OfficeMobile2014SuperTabItem(SuperTabItem tabItem);
        private GraphicsPath BottomTabPath();
        internal override Rectangle ContentRectangle();
        private GraphicsPath LeftTabPath();
        private GraphicsPath RightTabPath();
        internal override GraphicsPath TabItemPath();
        private GraphicsPath TopTabPath();
    }
}

