namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.ComponentModel;

    public class PropertyCheckBoxNode : PropertyNode
    {
        public PropertyCheckBoxNode(PropertyDescriptor property);
        public override void EnterEditorMode(eTreeAction action, bool focusEditor);
        protected internal override void InvokeNodeClick(object sender, EventArgs e);
        protected override void OnBeforeCellCheck(Cell cell, AdvTreeCellBeforeCheckEventArgs e);
        internal override void OnLoaded();
        protected override void UpdateDisplayedValue(object propertyValue, bool refreshSubProperties);
    }
}

