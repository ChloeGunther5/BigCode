namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class VS2008DocumentSuperTabItem : SuperTabItemBaseDisplay
    {
        private const int SmRadius = 8;
        private const int LgRadius = 20;

        public VS2008DocumentSuperTabItem(SuperTabItem tabItem);
        private GraphicsPath BottomTabPath();
        internal override Rectangle ContentRectangle();
        private GraphicsPath LeftTabPath();
        private GraphicsPath RightTabPath();
        internal override GraphicsPath TabItemPath();
        private GraphicsPath TopTabPath();
    }
}

