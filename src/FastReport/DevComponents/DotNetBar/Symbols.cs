namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Text;
    using System.Runtime.InteropServices;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class Symbols
    {
        private static Dictionary<float, Font> _FontAwesomeCache;
        private static Font _FontAwesome;
        private static PrivateFontCollection _PrivateFontCollection;
        private static GCHandle _FontAwesomeHandle;
        private static IntPtr _FontAwesomePointer;
        private static float _FontAwesomeDefaultSize;

        static Symbols();
        [DllImport("gdi32")]
        private static extern IntPtr AddFontMemResourceEx(IntPtr pbFont, uint cbFont, IntPtr pdv, [In] ref uint pcFonts);
        private static void EnsureFontLoaded();
        public static Font GetFontAwesome(float fontSize);
        internal static byte[] LoadFont(string fontFileName);
        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("gdi32")]
        private static extern bool RemoveFontMemResourceEx(IntPtr fh);

        public static Font FontAwesome { get; }

        public static FontFamily FontAwesomeFamily { get; }

        public static float FontAwesomeDefaultSize { get; }
    }
}

