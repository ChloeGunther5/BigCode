namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.ComponentModel;

    public class PropertyOptionListNode : PropertyNode
    {
        public PropertyOptionListNode(PropertyDescriptor property);
        protected override void Dispose(bool disposing);
        public override void EnterEditorMode(eTreeAction action, bool focusEditor);
        private void ItemCheckedChanging(object sender, CheckBoxChangeEventArgs e);
        internal override void OnLoaded();
        protected override void UpdateDisplayedValue(object propertyValue, bool refreshSubProperties);
    }
}

