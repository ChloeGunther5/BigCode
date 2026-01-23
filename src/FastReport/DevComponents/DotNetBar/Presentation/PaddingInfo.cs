namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using System;

    internal class PaddingInfo
    {
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;

        public PaddingInfo()
        {
        }

        public PaddingInfo(int left, int top, int right, int bottom)
        {
            this.Left = left;
            this.Top = top;
            this.Right = right;
            this.Bottom = bottom;
        }

        public int HorizontalPadding =>
            this.Left + this.Right;

        public int VerticalPadding =>
            this.Top + this.Bottom;
    }
}

