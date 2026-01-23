namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeHeaderStates : ThemeState
    {
        public static ThemeHeaderStates ItemNormal;
        public static ThemeHeaderStates ItemHot;
        public static ThemeHeaderStates ItemPressed;
        public static ThemeHeaderStates SortArrowSortedUp;
        public static ThemeHeaderStates SortArrowSortedDown;

        static ThemeHeaderStates();
        protected ThemeHeaderStates(int themestatevalue);
    }
}

