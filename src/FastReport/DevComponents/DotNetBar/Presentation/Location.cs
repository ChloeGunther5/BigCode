namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using System;

    internal class Location
    {
        public int X;
        public int Y;
        public eRelativeLocation RelativeX;
        public eRelativeLocation RelativeY;

        public Location();
        public Location(int x, int y);
        public Location(int x, int y, eRelativeLocation relativeX, eRelativeLocation relativeY);
    }
}

