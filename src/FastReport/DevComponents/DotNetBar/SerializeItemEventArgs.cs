namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Xml;

    public class SerializeItemEventArgs : EventArgs
    {
        public BaseItem Item;
        public XmlElement ItemXmlElement;
        public XmlElement CustomXmlElement;

        public SerializeItemEventArgs(BaseItem item, XmlElement itemXmlElement, XmlElement customXmlElement)
        {
            this.Item = item;
            this.ItemXmlElement = itemXmlElement;
            this.CustomXmlElement = customXmlElement;
        }
    }
}

