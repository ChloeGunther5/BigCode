namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Xml;

    public class SerializeNodeEventArgs : EventArgs
    {
        public FastReport.DevComponents.AdvTree.Node Node;
        public XmlElement ItemXmlElement;
        public XmlElement CustomXmlElement;

        public SerializeNodeEventArgs(FastReport.DevComponents.AdvTree.Node node, XmlElement itemXmlElement, XmlElement customXmlElement)
        {
            this.Node = node;
            this.ItemXmlElement = itemXmlElement;
            this.CustomXmlElement = customXmlElement;
        }
    }
}

