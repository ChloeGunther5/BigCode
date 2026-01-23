namespace FastReport.DevComponents.Editors
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false), DesignTimeVisible(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class InputControlColors
    {
        private EventHandler ColorChanged;
        private Color _Highlight;
        private Color _HighlightText;

        public event EventHandler ColorChanged;

        public InputControlColors();
        private void OnColorChanged();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHighlight();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHighlightText();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHighlight();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHighlightText();

        public Color Highlight { get; set; }

        public Color HighlightText { get; set; }
    }
}

