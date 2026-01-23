namespace FastReport.DevComponents.Editors
{
    using System;
    using System.Drawing;

    public class PaintInfo
    {
        private System.Drawing.Graphics _Graphics;
        private Point _RenderOffset;
        private Font _DefaultFont;
        private Color _ForeColor = SystemColors.ControlText;
        private Color _DisabledForeColor = SystemColors.ControlDark;
        private bool _WatermarkEnabled;
        private Font _WatermarkFont;
        private Color _WatermarkColor = Color.Empty;
        private Size _AvailableSize;
        private bool _ParentEnabled = true;
        private bool _MouseOver;
        private InputControlColors _Colors;
        private bool _RenderSystemItemsOnly;

        public System.Drawing.Graphics Graphics
        {
            get => 
                this._Graphics;
            set => 
                this._Graphics = value;
        }

        public Point RenderOffset
        {
            get => 
                this._RenderOffset;
            set => 
                this._RenderOffset = value;
        }

        public Font DefaultFont
        {
            get => 
                this._DefaultFont;
            set => 
                this._DefaultFont = value;
        }

        public Color ForeColor
        {
            get => 
                this._ForeColor;
            set => 
                this._ForeColor = value;
        }

        public Color DisabledForeColor
        {
            get => 
                this._DisabledForeColor;
            set => 
                this._DisabledForeColor = value;
        }

        public bool WatermarkEnabled
        {
            get => 
                this._WatermarkEnabled;
            set => 
                this._WatermarkEnabled = value;
        }

        public Font WatermarkFont
        {
            get => 
                this._WatermarkFont;
            set => 
                this._WatermarkFont = value;
        }

        public Color WatermarkColor
        {
            get => 
                this._WatermarkColor;
            set => 
                this._WatermarkColor = value;
        }

        public Size AvailableSize
        {
            get => 
                this._AvailableSize;
            set => 
                this._AvailableSize = value;
        }

        public bool ParentEnabled
        {
            get => 
                this._ParentEnabled;
            set => 
                this._ParentEnabled = value;
        }

        public bool MouseOver
        {
            get => 
                this._MouseOver;
            set => 
                this._MouseOver = value;
        }

        public InputControlColors Colors
        {
            get => 
                this._Colors;
            set => 
                this._Colors = value;
        }

        public bool RenderSystemItemsOnly
        {
            get => 
                this._RenderSystemItemsOnly;
            set => 
                this._RenderSystemItemsOnly = value;
        }
    }
}

