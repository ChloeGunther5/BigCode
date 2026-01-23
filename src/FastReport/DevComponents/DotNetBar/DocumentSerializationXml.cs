namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal class DocumentSerializationXml
    {
        public static string Documents;
        public static string DockContainer;
        public static string BarContainer;
        public static string Orientation;
        public static string Width;
        public static string Height;
        public static string DockSite;
        public static string DockingSide;
        public static string DockSiteSize;
        public static string Version;
        public static string OriginalDockSiteSize;

        static DocumentSerializationXml();
        public static DocumentBaseContainer CreateDocument(string xmlName);
    }
}

