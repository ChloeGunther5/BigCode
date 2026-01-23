namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal abstract class Themes : IDisposable
    {
        protected Control m_Parent;
        protected IntPtr m_hTheme;
        public static bool ThemesActive;

        static Themes();
        public Themes(Control parent);
        private static bool _IsThemeActive();
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int CloseThemeData(IntPtr hTheme);
        public void Dispose();
        public static int DrawShadowText(Graphics g, Rectangle bounds, string text, ThemeTextFormat format, Color textColor, Color shadowColor, int shadowOffsetX, int shadowOffsetY);
        [DllImport("ComCtl32.dll", CharSet=CharSet.Auto)]
        public static extern int DrawShadowText(IntPtr hdc, string text, uint textLength, ref Themes.RECT r, int flags, Themes.COLORREF textColor, Themes.COLORREF shadowColor, int shadowXOffset, int shadowYOffset);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int DrawThemeBackground(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT pRect, ref Themes.RECT pClipRect);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int DrawThemeBackground(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT pRect, IntPtr pCliprect);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int DrawThemeEdge(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT pDestRect, uint uEdge, uint uFlags, ref Themes.RECT pContentRect);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int DrawThemeIcon(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT pRect, IntPtr himl, int iImageIndex);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int DrawThemeParentBackground(IntPtr hwnd, IntPtr hdc, ref Themes.RECT prc);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int DrawThemeText(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, string pszText, int iCharCount, int dwTextFlags, int dwTextFlags2, ref Themes.RECT pRect);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        public static extern int DrawThemeTextEx(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, string pszText, int iCharCount, int dwTextFlags, ref Themes.RECT pRect, ref Themes.DTTOPTS options);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int EnableThemeDialogTexture(IntPtr hwnd, long dwFlags);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int EnableTheming(bool fEnable);
        protected override void Finalize();
        [DllImport("uxtheme", CharSet=CharSet.Unicode, ExactSpelling=true)]
        public static extern int GetCurrentThemeName(string stringThemeName, int lengthThemeName, string stringColorName, int lengthColorName, string stringSizeName, int lengthSizeName);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern long GetThemeAppProperties();
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeBackgroundContentRect(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT pBoundingRect, ref Themes.RECT pContentRect);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeBackgroundExtent(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT pContentRect, ref Themes.RECT pExtentRect);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeBackgroundRegion(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT pRect, ref IntPtr pRegion);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeBool(IntPtr hTheme, int iPartId, int iStateId, int iPropId, ref bool pfVal);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeColor(IntPtr hTheme, int iPartId, int iStateId, int iPropId, ref long pColor);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeDocumentationProperty(string pszThemeName, string pszPropertyName, string pszValueBuff, int cchMaxValChars);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeEnumValue(IntPtr hTheme, int iPartId, int iStateId, int iPropId, ref int piVal);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeFilename(IntPtr hTheme, int iPartId, int iStateId, int iPropId, ref string pszThemeFilename, int cchMaxBuffChars);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemeInt(IntPtr hTheme, int iPartId, int iStateId, int iPropId, ref int piVal);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        private static extern int GetThemeMargins(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, int iPropId, ref Themes.RECT prc, ref Themes.MARGINS pMargins);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemePartSize(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, ref Themes.RECT prc, int eSize, ref Themes.SIZE psz);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int GetThemePartSize(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, IntPtr prc, int eSize, ref Themes.SIZE psz);
        protected virtual void InternalDrawBackground(Graphics g, ThemePart part, ThemeState state, Rectangle r);
        protected virtual void InternalDrawBackground(Graphics g, ThemePart part, ThemeState state, Rectangle r, Rectangle clip);
        protected virtual void InternalDrawText(Graphics g, string text, Font font, Rectangle layoutRect, ThemePart part, ThemeState state, ThemeTextFormat format, bool drawdisabled);
        protected virtual void InternalDrawTextEx(Graphics g, string text, Font font, Rectangle layoutRect, ThemePart part, ThemeState state, ThemeTextFormat format, Themes.DTTOPTS options);
        protected virtual IntPtr InternalGetThemeBackgroundRegion(Graphics g, ThemePart part, ThemeState state, Rectangle r);
        public virtual bool IsPartDefined(ThemePart part, ThemeState state);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern bool IsThemeActive();
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern bool IsThemePartDefined(IntPtr hTheme, int iPartId, int iStateId);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern IntPtr OpenThemeData(IntPtr hWnd, string pszClassList);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern IntPtr OpenThemeDataEx(IntPtr hWnd, string pszClassList, int flags);
        public static void RefreshIsThemeActive();
        [DllImport("gdi32.dll", CharSet=CharSet.Auto)]
        protected static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
        public static int SetWindowTheme(Control ctrl, string sTheme);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int SetWindowTheme(IntPtr hwnd, IntPtr pszSubAppName, IntPtr pszSubIdList);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        protected static extern int SetWindowTheme(IntPtr hwnd, IntPtr pszSubAppName, string pszSubIdList);
        [DllImport("UxTheme.dll", CharSet=CharSet.Auto)]
        internal static extern int SetWindowTheme(IntPtr hwnd, string pszSubAppName, string pszSubIdList);
        public virtual Size ThemeDrawSize(Graphics g, ThemePart part, ThemeState state);
        public virtual Size ThemeMinSize(Graphics g, ThemePart part, ThemeState state);
        public virtual Size ThemeTrueSize(Graphics g, ThemePart part, ThemeState state);

        protected abstract string ThemeClass { get; }

        [StructLayout(LayoutKind.Sequential)]
        public struct COLORREF
        {
            public uint ColorDWORD;
            public COLORREF(Color color);
            public Color GetColor();
            public void SetColor(Color color);
        }

        public enum DTT_VALIDBITS
        {
            public const Themes.DTT_VALIDBITS DTT_TEXTCOLOR = Themes.DTT_VALIDBITS.DTT_TEXTCOLOR;,
            public const Themes.DTT_VALIDBITS DTT_BORDERCOLOR = Themes.DTT_VALIDBITS.DTT_BORDERCOLOR;,
            public const Themes.DTT_VALIDBITS DTT_SHADOWCOLOR = Themes.DTT_VALIDBITS.DTT_SHADOWCOLOR;,
            public const Themes.DTT_VALIDBITS DTT_SHADOWTYPE = Themes.DTT_VALIDBITS.DTT_SHADOWTYPE;,
            public const Themes.DTT_VALIDBITS DTT_SHADOWOFFSET = Themes.DTT_VALIDBITS.DTT_SHADOWOFFSET;,
            public const Themes.DTT_VALIDBITS DTT_BORDERSIZE = Themes.DTT_VALIDBITS.DTT_BORDERSIZE;,
            public const Themes.DTT_VALIDBITS DTT_FONTPROP = Themes.DTT_VALIDBITS.DTT_FONTPROP;,
            public const Themes.DTT_VALIDBITS DTT_COLORPROP = Themes.DTT_VALIDBITS.DTT_COLORPROP;,
            public const Themes.DTT_VALIDBITS DTT_STATEID = Themes.DTT_VALIDBITS.DTT_STATEID;,
            public const Themes.DTT_VALIDBITS DTT_CALCRECT = Themes.DTT_VALIDBITS.DTT_CALCRECT;,
            public const Themes.DTT_VALIDBITS DTT_APPLYOVERLAY = Themes.DTT_VALIDBITS.DTT_APPLYOVERLAY;,
            public const Themes.DTT_VALIDBITS DTT_GLOWSIZE = Themes.DTT_VALIDBITS.DTT_GLOWSIZE;,
            public const Themes.DTT_VALIDBITS DTT_CALLBACK = Themes.DTT_VALIDBITS.DTT_CALLBACK;,
            public const Themes.DTT_VALIDBITS DTT_COMPOSITED = Themes.DTT_VALIDBITS.DTT_COMPOSITED;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DTTOPTS
        {
            public int dwSize;
            public int dwFlags;
            public Themes.COLORREF crText;
            public Themes.COLORREF crBorder;
            public Themes.COLORREF crShadow;
            public int iTextShadowType;
            public WinApi.POINT ptShadowOffset;
            public int iBorderSize;
            public int iFontPropId;
            public int iColorPropId;
            public int iStateId;
            public bool fApplyOverlay;
            public int iGlowSize;
            public int pfnDrawTextCallback;
            public int lParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS
        {
            private int cxLeftWidth;
            private int cxRightWidth;
            private int cyTopHeight;
            private int cyBottomHeight;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            private int left;
            private int top;
            private int right;
            private int bottom;
            public RECT(Rectangle r);
            public void Offset(int x, int y);
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int Width;
            public int Height;
        }

        public enum ThemeFontId
        {
            public const Themes.ThemeFontId TMT_CAPTIONFONT = Themes.ThemeFontId.TMT_CAPTIONFONT;,
            public const Themes.ThemeFontId TMT_SMALLCAPTIONFONT = Themes.ThemeFontId.TMT_SMALLCAPTIONFONT;,
            public const Themes.ThemeFontId TMT_MENUFONT = Themes.ThemeFontId.TMT_MENUFONT;,
            public const Themes.ThemeFontId TMT_STATUSFONT = Themes.ThemeFontId.TMT_STATUSFONT;,
            public const Themes.ThemeFontId TMT_MSGBOXFONT = Themes.ThemeFontId.TMT_MSGBOXFONT;,
            public const Themes.ThemeFontId TMT_ICONTITLEFONT = Themes.ThemeFontId.TMT_ICONTITLEFONT;
        }
    }
}

