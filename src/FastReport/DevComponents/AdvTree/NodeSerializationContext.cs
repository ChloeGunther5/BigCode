namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Xml;

    public class NodeSerializationContext
    {
        public XmlElement RefXmlElement;
        public bool HasSerializeNodeHandlers;
        public bool HasDeserializeNodeHandlers;
        public FastReport.DevComponents.AdvTree.AdvTree AdvTree;
    }
}

