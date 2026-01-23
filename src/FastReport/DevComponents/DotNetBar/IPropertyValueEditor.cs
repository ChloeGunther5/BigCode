namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public interface IPropertyValueEditor
    {
        event EventHandler EditValueChanged;

        void FocusEditor();

        Font EditorFont { get; set; }

        bool IsEditorFocused { get; }

        object EditValue { get; set; }
    }
}

