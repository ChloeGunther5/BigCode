namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.ComponentModel.Design;

    public class ComponentFactory
    {
        private IDesignerHost m_Designer;

        public ComponentFactory();
        public ComponentFactory(IDesignerHost designer);
        public object CreateComponent(Type type);
    }
}

