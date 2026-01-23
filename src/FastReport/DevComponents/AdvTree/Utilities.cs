namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class Utilities
    {
        internal static int CompareAlpha(string t, string t2);
        internal static int CompareAlphaNumeric(string t, string t2);
        internal static ElementStyle CreateStyle(ComponentFactory factory, string description, Color borderColor, Color backColor, Color backColor2, int gradientAngle, Color textColor);
        public static Node FindNodeForControl(FastReport.DevComponents.AdvTree.AdvTree tree, Control c);
        internal static long GetNumber(string s);
        public static void InitializeTree(FastReport.DevComponents.AdvTree.AdvTree tree);
        public static void InitializeTree(FastReport.DevComponents.AdvTree.AdvTree tree, ComponentFactory factory);
        internal static bool StartsWithNumber(string s);
        internal static string StripNonNumeric(string p);

        private static string NumberDecimalSeparator { get; }

        private static string NumberGroupSeparator { get; }
    }
}

