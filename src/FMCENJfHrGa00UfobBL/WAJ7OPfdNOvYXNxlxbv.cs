namespace FMCENJfHrGa00UfobBL
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    internal class WAJ7OPfdNOvYXNxlxbv
    {
        private static bool gUvIssyd2u1;
        private static bool xFRIsta1lAO;
        private static bool xmZIsROIuEP;
        private static bool qfLIsCEPk15;
        private static int SxkIsjd0d4n;
        private static bool mdSIsElxDvv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static WAJ7OPfdNOvYXNxlxbv()
        {
            XmlItem item = Config.Root.FindItem("Designer").FindItem("Code");
            EnableCodeCompletion = item.GetProp("EnableCodeCompletion") != "0";
            EnableVirtualSpace = item.GetProp("EnableVirtualSpace") != "0";
            UseSpaces = item.GetProp("UseSpaces") != "0";
            AllowOutlining = item.GetProp("AllowOutlining") != "0";
            string prop = item.GetProp("TabSize");
            if (string.IsNullOrEmpty(prop))
            {
                prop = "2";
            }
            TabSize = int.Parse(prop);
            LineNumbers = item.GetProp("LineNumbers") != "0";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void mGKIsnSrlE5()
        {
            XmlItem item = Config.Root.FindItem("Designer").FindItem("Code");
            item.SetProp("EnableCodeCompletion", EnableCodeCompletion ? "1" : "0");
            item.SetProp("EnableVirtualSpace", EnableVirtualSpace ? "1" : "0");
            item.SetProp("UseSpaces", UseSpaces ? "1" : "0");
            item.SetProp("AllowOutlining", AllowOutlining ? "1" : "0");
            item.SetProp("TabSize", TabSize.ToString());
            item.SetProp("LineNumbers", LineNumbers ? "1" : "0");
        }

        public static bool EnableCodeCompletion
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                gUvIssyd2u1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                gUvIssyd2u1 = value;
        }

        public static bool EnableVirtualSpace
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                xFRIsta1lAO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                xFRIsta1lAO = value;
        }

        public static bool UseSpaces
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                xmZIsROIuEP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                xmZIsROIuEP = value;
        }

        public static bool AllowOutlining
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                qfLIsCEPk15;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                qfLIsCEPk15 = value;
        }

        public static int TabSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                SxkIsjd0d4n;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                SxkIsjd0d4n = value;
        }

        public static bool LineNumbers
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                mdSIsElxDvv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                mdSIsElxDvv = value;
        }
    }
}

