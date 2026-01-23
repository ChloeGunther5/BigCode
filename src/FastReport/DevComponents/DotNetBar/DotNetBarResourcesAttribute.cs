namespace FastReport.DevComponents.DotNetBar
{
    using System;

    [AttributeUsage(AttributeTargets.Assembly)]
    public class DotNetBarResourcesAttribute : Attribute
    {
        private string m_NamespacePrefix = "";

        public DotNetBarResourcesAttribute(string namespacePrefix)
        {
            this.m_NamespacePrefix = namespacePrefix;
        }

        public virtual string NamespacePrefix =>
            this.m_NamespacePrefix;
    }
}

