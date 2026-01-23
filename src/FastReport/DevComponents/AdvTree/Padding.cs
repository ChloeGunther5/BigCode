namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.ComponentModel;

    public class Padding
    {
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;

        public Padding(int left, int right, int top, int bottom);

        [Browsable(false)]
        public int Horizontal { get; }

        [Browsable(false)]
        public int Vertical { get; }

        public bool IsEmpty { get; }
    }
}

