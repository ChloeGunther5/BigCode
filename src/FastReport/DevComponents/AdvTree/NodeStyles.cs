namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class NodeStyles
    {
        private static ElementStyle s_AppleStyle;
        private static ElementStyle s_BlueStyle;
        private static ElementStyle s_BlueLightStyle;
        private static ElementStyle s_BlueNightStyle;
        private static ElementStyle s_BlueMistStyle;
        private static ElementStyle s_CyanStyle;
        private static ElementStyle s_GreenStyle;
        private static ElementStyle s_LemonStyle;
        private static ElementStyle s_MagentaStyle;
        private static ElementStyle s_OrangeStyle;
        private static ElementStyle s_OrangeLightStyle;
        private static ElementStyle s_PurpleStyle;
        private static ElementStyle s_PurpleMistStyle;
        private static ElementStyle s_RedStyle;
        private static ElementStyle s_SilverStyle;
        private static ElementStyle s_SilverMistStyle;
        private static ElementStyle s_TanStyle;
        private static ElementStyle s_TealStyle;
        private static ElementStyle s_YellowStyle;
        private static ElementStyle s_GrayStyle;

        private static ElementStyle GetStyle(ePredefinedElementStyle c)
        {
            Color empty = Color.Empty;
            Color navy = Color.Empty;
            int gradientAngle = 90;
            Color black = Color.Black;
            Color darkGray = Color.DarkGray;
            switch (c)
            {
                case ePredefinedElementStyle.Blue:
                    empty = Color.FromArgb(0xdd, 230, 0xf7);
                    navy = Color.FromArgb(0x8a, 0xa8, 0xe4);
                    break;

                case ePredefinedElementStyle.BlueLight:
                    empty = Color.FromArgb(0xff, 0xff, 0xff);
                    navy = Color.FromArgb(210, 0xe0, 0xfc);
                    black = Color.FromArgb(0x45, 0x54, 0x73);
                    break;

                case ePredefinedElementStyle.BlueNight:
                    empty = Color.FromArgb(0x4d, 0x6c, 0x98);
                    navy = Color.Navy;
                    black = Color.White;
                    darkGray = Color.Navy;
                    break;

                case ePredefinedElementStyle.Yellow:
                    empty = Color.FromArgb(0xff, 0xf4, 0xd5);
                    navy = Color.FromArgb(0xff, 0xd8, 0x69);
                    break;

                case ePredefinedElementStyle.Green:
                    empty = Color.FromArgb(0xea, 240, 0xe2);
                    navy = Color.FromArgb(0xb7, 0xc9, 0x97);
                    break;

                case ePredefinedElementStyle.Red:
                    empty = Color.FromArgb(0xf9, 0xe1, 0xe2);
                    navy = Color.FromArgb(0xee, 0x95, 0x97);
                    break;

                case ePredefinedElementStyle.Purple:
                    empty = Color.FromArgb(0xea, 0xe3, 0xf5);
                    navy = Color.FromArgb(180, 0x9e, 0xde);
                    break;

                case ePredefinedElementStyle.Cyan:
                    empty = Color.FromArgb(0xe3, 0xec, 0xf3);
                    navy = Color.FromArgb(0x9b, 0xbb, 210);
                    break;

                case ePredefinedElementStyle.Orange:
                    empty = Color.FromArgb(0xfc, 0xe9, 0xd9);
                    navy = Color.FromArgb(0xf6, 0xb0, 120);
                    break;

                case ePredefinedElementStyle.OrangeLight:
                    empty = Color.FromArgb(0xff, 0xef, 0xc9);
                    navy = Color.FromArgb(0xf2, 210, 0x84);
                    black = Color.FromArgb(0x75, 0x53, 2);
                    break;

                case ePredefinedElementStyle.Magenta:
                    empty = Color.FromArgb(0xf3, 0xe5, 0xec);
                    navy = Color.FromArgb(0xd5, 0xa4, 0xbb);
                    break;

                case ePredefinedElementStyle.BlueMist:
                    empty = Color.FromArgb(0xe3, 0xec, 0xf3);
                    navy = Color.FromArgb(0x9b, 0xbb, 210);
                    break;

                case ePredefinedElementStyle.PurpleMist:
                    empty = Color.FromArgb(0xe8, 0xe3, 0xea);
                    navy = Color.FromArgb(0xab, 0x9c, 0xb7);
                    break;

                case ePredefinedElementStyle.Tan:
                    empty = Color.FromArgb(0xf8, 0xf2, 0xe2);
                    navy = Color.FromArgb(0xe8, 0xd1, 0x99);
                    break;

                case ePredefinedElementStyle.Lemon:
                    empty = Color.FromArgb(0xfc, 0xfd, 0xd7);
                    navy = Color.FromArgb(0xf5, 0xf9, 0x6f);
                    break;

                case ePredefinedElementStyle.Apple:
                    empty = Color.FromArgb(0xe8, 0xf8, 0xe0);
                    navy = Color.FromArgb(0xad, 0xe7, 0x92);
                    break;

                case ePredefinedElementStyle.Teal:
                    empty = Color.FromArgb(0xcd, 0xec, 240);
                    navy = Color.FromArgb(0x4e, 0xbc, 0xca);
                    break;

                case ePredefinedElementStyle.Silver:
                    empty = Color.FromArgb(0xe1, 0xe1, 0xe8);
                    navy = Color.FromArgb(0x95, 0x95, 170);
                    break;

                case ePredefinedElementStyle.SilverMist:
                    empty = Color.FromArgb(0xf3, 0xf4, 250);
                    navy = Color.FromArgb(0x9b, 0x99, 0xb7);
                    black = Color.FromArgb(0x57, 0x56, 0x71);
                    break;

                case ePredefinedElementStyle.Gray:
                    empty = Color.White;
                    navy = ColorScheme.GetColor("E4E4F0");
                    break;

                default:
                    break;
            }
            return Utilities.CreateStyle(new ComponentFactory(), Enum.GetName(typeof(ePredefinedElementStyle), c), darkGray, empty, navy, gradientAngle, black);
        }

        public static ElementStyle Apple
        {
            get
            {
                s_AppleStyle ??= GetStyle(ePredefinedElementStyle.Apple);
                return s_AppleStyle;
            }
        }

        public static ElementStyle Blue
        {
            get
            {
                s_BlueStyle ??= GetStyle(ePredefinedElementStyle.Blue);
                return s_BlueStyle;
            }
        }

        public static ElementStyle BlueLight
        {
            get
            {
                s_BlueLightStyle ??= GetStyle(ePredefinedElementStyle.BlueLight);
                return s_BlueLightStyle;
            }
        }

        public static ElementStyle BlueNight
        {
            get
            {
                s_BlueNightStyle ??= GetStyle(ePredefinedElementStyle.BlueNight);
                return s_BlueNightStyle;
            }
        }

        public static ElementStyle BlueMist
        {
            get
            {
                s_BlueMistStyle ??= GetStyle(ePredefinedElementStyle.BlueMist);
                return s_BlueMistStyle;
            }
        }

        public static ElementStyle Cyan
        {
            get
            {
                s_CyanStyle ??= GetStyle(ePredefinedElementStyle.Cyan);
                return s_CyanStyle;
            }
        }

        public static ElementStyle Green
        {
            get
            {
                s_GreenStyle ??= GetStyle(ePredefinedElementStyle.Green);
                return s_GreenStyle;
            }
        }

        public static ElementStyle Lemon
        {
            get
            {
                s_LemonStyle ??= GetStyle(ePredefinedElementStyle.Lemon);
                return s_LemonStyle;
            }
        }

        public static ElementStyle Magenta
        {
            get
            {
                s_MagentaStyle ??= GetStyle(ePredefinedElementStyle.Magenta);
                return s_MagentaStyle;
            }
        }

        public static ElementStyle Orange
        {
            get
            {
                s_OrangeStyle ??= GetStyle(ePredefinedElementStyle.Orange);
                return s_OrangeStyle;
            }
        }

        public static ElementStyle OrangeLight
        {
            get
            {
                s_OrangeLightStyle ??= GetStyle(ePredefinedElementStyle.OrangeLight);
                return s_OrangeLightStyle;
            }
        }

        public static ElementStyle Purple
        {
            get
            {
                s_PurpleStyle ??= GetStyle(ePredefinedElementStyle.Purple);
                return s_PurpleStyle;
            }
        }

        public static ElementStyle PurpleMist
        {
            get
            {
                s_PurpleMistStyle ??= GetStyle(ePredefinedElementStyle.PurpleMist);
                return s_PurpleMistStyle;
            }
        }

        public static ElementStyle Red
        {
            get
            {
                s_RedStyle ??= GetStyle(ePredefinedElementStyle.Red);
                return s_RedStyle;
            }
        }

        public static ElementStyle Silver
        {
            get
            {
                s_SilverStyle ??= GetStyle(ePredefinedElementStyle.Silver);
                return s_SilverStyle;
            }
        }

        public static ElementStyle SilverMist
        {
            get
            {
                s_SilverMistStyle ??= GetStyle(ePredefinedElementStyle.SilverMist);
                return s_SilverMistStyle;
            }
        }

        public static ElementStyle Tan
        {
            get
            {
                s_TanStyle ??= GetStyle(ePredefinedElementStyle.Tan);
                return s_TanStyle;
            }
        }

        public static ElementStyle Teal
        {
            get
            {
                s_TealStyle ??= GetStyle(ePredefinedElementStyle.Teal);
                return s_TealStyle;
            }
        }

        public static ElementStyle Yellow
        {
            get
            {
                s_YellowStyle ??= GetStyle(ePredefinedElementStyle.Yellow);
                return s_YellowStyle;
            }
        }

        public static ElementStyle Gray
        {
            get
            {
                s_GrayStyle ??= GetStyle(ePredefinedElementStyle.Gray);
                return s_GrayStyle;
            }
        }
    }
}

