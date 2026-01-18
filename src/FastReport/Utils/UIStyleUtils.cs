namespace FastReport.Utils
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public static class UIStyleUtils
    {
        public static readonly string[] UIStyleNames;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static UIStyleUtils()
        {
            string[] strArray = new string[] { "Office 2003", "Office 2007 Blue", "Office 2007 Silver", "Office 2007 Black", "Office 2010 Blue", "Office 2010 Silver", "Office 2010 Black", "Office 2013", "VisualStudio 2005" };
            strArray[9] = "VisualStudio 2010";
            strArray[10] = "VisualStudio 2012";
            strArray[11] = "VistaGlass";
            UIStyleNames = strArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Color GetAppWorkspaceColor(UIStyle style)
        {
            switch (style)
            {
                case UIStyle.Office2003:
                    return Color.FromArgb(0x90, 0x99, 0xae);

                case UIStyle.Office2007Blue:
                    return Color.FromArgb(0x65, 0x91, 0xcd);

                case UIStyle.Office2007Silver:
                    return Color.FromArgb(0x9c, 160, 0xa7);

                case UIStyle.Office2007Black:
                    return Color.FromArgb(90, 90, 90);

                case UIStyle.Office2010Blue:
                    return Color.FromArgb(0x65, 0x91, 0xcd);

                case UIStyle.Office2010Silver:
                    return Color.FromArgb(0x9c, 160, 0xa7);

                case UIStyle.Office2010Black:
                    return Color.FromArgb(90, 90, 90);

                case UIStyle.VistaGlass:
                    return Color.FromArgb(90, 90, 90);
            }
            return Color.FromArgb(0xef, 0xef, 0xf2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static eColorSchemeStyle GetColorSchemeStyle(UIStyle style)
        {
            UIStyle style2 = style;
            return ((style2 == UIStyle.Office2003) ? ((eColorSchemeStyle) 0) : ((style2 == UIStyle.VisualStudio2005) ? ((eColorSchemeStyle) 1) : ((eColorSchemeStyle) 2)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Color GetControlColor(UIStyle style)
        {
            switch (style)
            {
                case UIStyle.Office2003:
                    return Color.FromArgb(0xb6, 0xd0, 0xf8);

                case UIStyle.Office2007Blue:
                    return Color.FromArgb(180, 0xd4, 0xff);

                case UIStyle.Office2007Silver:
                    return Color.FromArgb(0xd7, 0xd6, 0xe4);

                case UIStyle.Office2007Black:
                    return Color.FromArgb(0xcc, 0xcf, 0xd4);

                case UIStyle.Office2010Blue:
                    return Color.FromArgb(0xd7, 0xe4, 0xf2);

                case UIStyle.Office2010Silver:
                    return Color.FromArgb(0xe5, 0xe9, 0xed);

                case UIStyle.Office2010Black:
                    return Color.FromArgb(200, 200, 200);

                case UIStyle.VisualStudio2010:
                    return Color.FromArgb(0xbc, 0xc7, 0xd8);

                case UIStyle.VisualStudio2012Light:
                    return Color.FromArgb(230, 0xe7, 0xe8);

                case UIStyle.VistaGlass:
                    return Color.FromArgb(0xda, 0xe0, 0xef);
            }
            return GetAppWorkspaceColor(style);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static eDotNetBarStyle GetDotNetBarStyle(UIStyle style)
        {
            switch (style)
            {
                case UIStyle.Office2003:
                    return 2;

                case UIStyle.Office2007Blue:
                    ((Office2007Renderer) GlobalManager.get_Renderer()).set_ColorTable(new Office2007ColorTable(0));
                    return 4;

                case UIStyle.Office2007Silver:
                    ((Office2007Renderer) GlobalManager.get_Renderer()).set_ColorTable(new Office2007ColorTable(2));
                    return 4;

                case UIStyle.Office2007Black:
                    ((Office2007Renderer) GlobalManager.get_Renderer()).set_ColorTable(new Office2007ColorTable(1));
                    return 4;

                case UIStyle.Office2010Blue:
                    ((Office2007Renderer) GlobalManager.get_Renderer()).set_ColorTable(new Office2010ColorTable(1));
                    return 5;

                case UIStyle.Office2010Silver:
                    ((Office2007Renderer) GlobalManager.get_Renderer()).set_ColorTable(new Office2010ColorTable(0));
                    return 5;

                case UIStyle.Office2010Black:
                    ((Office2007Renderer) GlobalManager.get_Renderer()).set_ColorTable(new Office2010ColorTable(2));
                    return 5;

                case UIStyle.VisualStudio2005:
                    return 3;

                case UIStyle.VistaGlass:
                    ((Office2007Renderer) GlobalManager.get_Renderer()).set_ColorTable(new Office2007ColorTable(3));
                    return 4;
            }
            return 9;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static eOffice2007ColorScheme GetOffice2007ColorScheme(UIStyle style)
        {
            switch (style)
            {
                case UIStyle.Office2007Blue:
                case UIStyle.Office2010Blue:
                    return 0;

                case UIStyle.Office2007Silver:
                case UIStyle.Office2010Silver:
                    return 2;

                case UIStyle.Office2007Black:
                case UIStyle.Office2010Black:
                    return 1;

                case UIStyle.VistaGlass:
                    return 3;
            }
            return 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static eTabStripStyle GetTabStripStyle(UIStyle style)
        {
            switch (style)
            {
                case UIStyle.Office2003:
                    return 2;

                case UIStyle.Office2007Blue:
                case UIStyle.Office2007Silver:
                case UIStyle.Office2007Black:
                case UIStyle.VistaGlass:
                    return 9;

                case UIStyle.Office2010Blue:
                case UIStyle.Office2010Silver:
                case UIStyle.Office2010Black:
                case UIStyle.VisualStudio2010:
                    return 10;

                case UIStyle.VisualStudio2005:
                    return 7;
            }
            return 11;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static eTabStripStyle GetTabStripStyle1(UIStyle style)
        {
            switch (style)
            {
                case UIStyle.Office2003:
                    return 2;

                case UIStyle.Office2007Blue:
                case UIStyle.Office2007Silver:
                case UIStyle.Office2007Black:
                case UIStyle.VistaGlass:
                    return 10;

                case UIStyle.Office2010Blue:
                case UIStyle.Office2010Silver:
                case UIStyle.Office2010Black:
                case UIStyle.VisualStudio2010:
                    return 10;

                case UIStyle.VisualStudio2005:
                    return 4;
            }
            return 11;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool pceIQHgkNle(UIStyle  ) => 
            (  == UIStyle.Office2007Blue) || ((  == UIStyle.Office2007Silver) || ((  == UIStyle.Office2007Black) || ((  == UIStyle.Office2010Blue) || ((  == UIStyle.Office2010Silver) || ((  == UIStyle.Office2010Black) || (  == UIStyle.VistaGlass))))));
    }
}

