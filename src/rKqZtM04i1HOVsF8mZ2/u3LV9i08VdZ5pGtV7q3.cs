namespace rKqZtM04i1HOVsF8mZ2
{
    using FastReport.Map;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class u3LV9i08VdZ5pGtV7q3
    {
        private static Color[] D4W2uzyOi7Z = new Color[] { Color.FromArgb(230, 230, 250), Color.FromArgb(0xff, 240, 0xf5), Color.FromArgb(0xff, 0xda, 0xb9), Color.FromArgb(0xff, 250, 0xcd), Color.FromArgb(0xff, 0xe4, 0xe1), Color.FromArgb(240, 0xff, 240), Color.FromArgb(240, 0xf8, 0xff), Color.FromArgb(0xf5, 0xf5, 0xf5) };
        private static Color[] TVi2rZkHkFf = new Color[] { Color.FromArgb(0xbf, 0xe0, 0x89), Color.FromArgb(200, 0xbd, 0xb7), Color.FromArgb(0xff, 250, 0x9c), Color.FromArgb(0xf4, 0xc5, 0x8a), Color.FromArgb(0x87, 0xce, 0xe2), Color.FromArgb(230, 160, 150), Color.FromArgb(160, 160, 220), Color.FromArgb(0xff, 0x95, 0x95) };
        private static Color[] EKN2r2bajxp = new Color[] { Color.FromArgb(200, 200, 200), Color.FromArgb(0xbc, 0xbc, 0xbc), Color.FromArgb(0xb2, 0xb2, 0xb2), Color.FromArgb(0xa8, 0xa8, 0xa8), Color.FromArgb(0x9d, 0x9d, 0x9d), Color.FromArgb(0x93, 0x93, 0x93), Color.FromArgb(0x88, 0x88, 0x88), Color.FromArgb(0x7d, 0x7d, 0x7d) };
        private static Color[] pUZ2rIX4V2h = new Color[] { Color.FromArgb(0xff, 0x80, 0), Color.FromArgb(0xb8, 0x86, 11), Color.FromArgb(0xc0, 0x40, 0), Color.FromArgb(0x6b, 0x8e, 0x23), Color.FromArgb(0xcd, 0x85, 0x3f), Color.FromArgb(0xc0, 0xc0, 0), Color.FromArgb(0x22, 0x8b, 0x22), Color.FromArgb(210, 0x69, 30) };
        private static Color[] inX2rgewmyT = new Color[] { Color.FromArgb(0x2e, 0x8b, 0x57), Color.FromArgb(0x66, 0xcd, 170), Color.FromArgb(70, 130, 180), Color.FromArgb(0, 0x8b, 0x8b), Color.FromArgb(0x5f, 0x9e, 160), Color.FromArgb(60, 0xb3, 0x71), Color.FromArgb(0x48, 0xd1, 0xcc), Color.FromArgb(0x8f, 0xbc, 0x8b) };
        private static Color[] G2O2rVplCNZ = new Color[] { Color.FromArgb(0x41, 140, 240), Color.FromArgb(0xfc, 180, 0x41), Color.FromArgb(0xe0, 0x40, 10), Color.FromArgb(5, 100, 0x92), Color.FromArgb(0xf1, 0xb9, 0xa8), Color.FromArgb(80, 0x63, 0x81), Color.FromArgb(0xff, 0xe3, 130), Color.FromArgb(0x12, 0x9c, 0xdd) };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Color XtX2uJwj8Ji(int  , MapPalette  )
        {
            switch ( )
            {
                case MapPalette.Light:
                    return D4W2uzyOi7Z[  % D4W2uzyOi7Z.Length];

                case MapPalette.Pastel:
                    return TVi2rZkHkFf[  % TVi2rZkHkFf.Length];

                case MapPalette.Grayscale:
                    return EKN2r2bajxp[  % EKN2r2bajxp.Length];

                case MapPalette.Earth:
                    return pUZ2rIX4V2h[  % pUZ2rIX4V2h.Length];

                case MapPalette.Sea:
                    return inX2rgewmyT[  % inX2rgewmyT.Length];

                case MapPalette.BrightPastel:
                    return G2O2rVplCNZ[  % G2O2rVplCNZ.Length];
            }
            return Color.Transparent;
        }
    }
}

