namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing.Drawing2D;

    public class WinMediaPlayer12SuperTabItem : SuperTabItemBaseDisplay
    {
        private const int Radius = 4;

        public WinMediaPlayer12SuperTabItem(SuperTabItem tabItem);
        private GraphicsPath BottomTabPath();
        private GraphicsPath LeftTabPath();
        private GraphicsPath RightTabPath();
        internal override GraphicsPath TabItemPath();
        private GraphicsPath TopTabPath();
    }
}

