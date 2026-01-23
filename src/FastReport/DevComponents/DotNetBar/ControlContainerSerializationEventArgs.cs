namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Xml;

    public class ControlContainerSerializationEventArgs : EventArgs
    {
        private readonly XmlElement xmlstore;

        public ControlContainerSerializationEventArgs(XmlElement xmlstorage)
        {
            this.xmlstore = xmlstorage;
        }

        public XmlElement XmlStorage =>
            this.xmlstore;
    }
}

