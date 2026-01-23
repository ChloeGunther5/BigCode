namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.ComponentModel.Design;
    using System.Xml;

    public class ItemSerializationContext
    {
        public XmlElement ItemXmlElement;
        public bool HasSerializeItemHandlers;
        public bool HasDeserializeItemHandlers;
        public ICustomSerialization Serializer;
        [EditorBrowsable(EditorBrowsableState.Never)]
        public IDesignerHost _DesignerHost;
        internal Hashtable DockControls;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public BaseItem CreateItemFromXml(XmlElement xmlItem);
    }
}

