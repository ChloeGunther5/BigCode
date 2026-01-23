namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class ThemeComboBoxStates : ThemeState
    {
        public static ThemeComboBoxStates Normal;
        public static ThemeComboBoxStates Hot;
        public static ThemeComboBoxStates Pressed;
        public static ThemeComboBoxStates Disabled;

        static ThemeComboBoxStates();
        protected ThemeComboBoxStates(int themestatevalue);
    }
}

