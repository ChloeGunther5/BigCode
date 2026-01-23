namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.IO;
    using System.Xml;

    public class TreeSerializer
    {
        private static string XmlNodeName;
        private static string XmlCellsName;
        private static string XmlCellName;
        private static string XmlCellImagesName;
        private static string XmlAdvTreeName;
        private static string XmlCustomName;

        static TreeSerializer();
        public static void Load(FastReport.DevComponents.AdvTree.AdvTree tree, Stream inStream);
        public static void Load(FastReport.DevComponents.AdvTree.AdvTree tree, TextReader reader);
        public static void Load(FastReport.DevComponents.AdvTree.AdvTree tree, string fileName);
        public static void Load(FastReport.DevComponents.AdvTree.AdvTree tree, XmlDocument document);
        public static void Load(FastReport.DevComponents.AdvTree.AdvTree tree, XmlElement parent);
        public static void Load(FastReport.DevComponents.AdvTree.AdvTree tree, XmlReader reader);
        private static void LoadCells(Node parentNode, XmlElement xmlCells);
        public static void LoadNode(Node nodeToLoad, NodeSerializationContext context);
        public static XmlDocument Save(FastReport.DevComponents.AdvTree.AdvTree tree);
        public static void Save(FastReport.DevComponents.AdvTree.AdvTree tree, Stream outStream);
        public static void Save(FastReport.DevComponents.AdvTree.AdvTree tree, TextWriter writer);
        public static void Save(FastReport.DevComponents.AdvTree.AdvTree tree, string fileName);
        public static void Save(FastReport.DevComponents.AdvTree.AdvTree tree, XmlDocument document);
        public static void Save(FastReport.DevComponents.AdvTree.AdvTree tree, XmlElement parent);
        public static void Save(FastReport.DevComponents.AdvTree.AdvTree tree, XmlWriter writer);
        public static void Save(Node node, NodeSerializationContext context);
    }
}

