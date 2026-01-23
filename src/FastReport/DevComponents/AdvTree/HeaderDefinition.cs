namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.ComponentModel;

    public class HeaderDefinition
    {
        private string m_Name;
        private ColumnHeaderCollection m_Columns;

        public HeaderDefinition();

        [Category("Columns"), Description("Gets the reference to the collection that contains the columns associated with header."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public ColumnHeaderCollection Columns { get; }

        [Browsable(true), Category("Design"), DefaultValue(""), Description("Indicates name associated with this header definition.")]
        public string Name { get; set; }
    }
}

