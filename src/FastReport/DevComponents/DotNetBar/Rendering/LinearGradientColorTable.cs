namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class LinearGradientColorTable
    {
        public static readonly LinearGradientColorTable Empty;
        private Color _Start;
        private Color _End;
        private int _GradientAngle;

        static LinearGradientColorTable();
        public LinearGradientColorTable();
        public LinearGradientColorTable(Color start);
        public LinearGradientColorTable(Color start, Color end);
        public LinearGradientColorTable(int start, int end);
        public LinearGradientColorTable(string start, string end);
        public LinearGradientColorTable(Color start, Color end, int gradientAngle);
        public LinearGradientColorTable(int start, int end, int gradientAngle);

        public Color Start { get; set; }

        public Color End { get; set; }

        public int GradientAngle { get; set; }

        [Browsable(false)]
        public virtual bool IsEmpty { get; }
    }
}

