namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Runtime.Serialization;
    using System.Xml;

    [Serializable]
    public sealed class DotNetBarStreamer : IDisposable, ISerializable
    {
        private XmlDocument m_XmlDoc;
        private DotNetBarManager m_Owner;

        private DotNetBarStreamer()
        {
        }

        public DotNetBarStreamer(DotNetBarManager owner)
        {
            this.m_Owner = owner;
        }

        private DotNetBarStreamer(SerializationInfo info, StreamingContext c)
        {
            SerializationInfoEnumerator enumerator = info.GetEnumerator();
            while (enumerator.MoveNext())
            {
                if (enumerator.Name == "dotnetbardata")
                {
                    string xml = (string) enumerator.Value;
                    this.m_XmlDoc = new XmlDocument();
                    this.m_XmlDoc.LoadXml(xml);
                    return;
                }
            }
        }

        void IDisposable.Dispose()
        {
            this.m_Owner = null;
        }

        void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if ((this.m_Owner != null) || (this.m_XmlDoc != null))
            {
                string[] strArray = info.AssemblyName.Split(new char[] { ',' });
                string str = "";
                for (int i = 0; i < strArray.Length; i++)
                {
                    if (!((string) strArray.GetValue(i)).ToLower().Trim().StartsWith("version"))
                    {
                        if (str != "")
                        {
                            str = str + ",";
                        }
                        str = str + strArray.GetValue(i);
                    }
                }
                info.AssemblyName = str;
                if (this.m_Owner == null)
                {
                    info.AddValue("dotnetbardata", this.m_XmlDoc.OuterXml);
                }
                else
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    this.m_Owner.SaveDefinition(xmlDoc);
                    info.AddValue("dotnetbardata", xmlDoc.OuterXml);
                }
            }
        }

        internal XmlDocument Data =>
            this.m_XmlDoc;
    }
}

