namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Windows.Forms;

    internal class KeyNavigation
    {
        private static void CopyKeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs args);
        public static void EnterKeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs e);
        private static void F2KeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs e);
        public static void KeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs e);
        private static bool MinusKeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs e);
        public static bool NavigateKeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs e);
        private static void PasteKeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs args);
        private static bool PlusKeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs e);
        public static void SpaceKeyDown(FastReport.DevComponents.AdvTree.AdvTree tree, KeyEventArgs e);
    }
}

