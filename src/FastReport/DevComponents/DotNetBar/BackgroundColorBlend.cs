namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [TypeConverter(typeof(BackgroundColorBlendConverter)), ToolboxItem(false), DesignTimeVisible(false)]
    public class BackgroundColorBlend
    {
        private System.Drawing.Color m_Color;
        private float m_Position;

        public BackgroundColorBlend()
        {
            this.m_Color = System.Drawing.Color.Empty;
        }

        public BackgroundColorBlend(System.Drawing.Color color, float position)
        {
            this.m_Color = System.Drawing.Color.Empty;
            this.m_Color = color;
            this.m_Position = position;
        }

        public BackgroundColorBlend(int color, float position)
        {
            this.m_Color = System.Drawing.Color.Empty;
            this.m_Color = ColorScheme.GetColor(color);
            this.m_Position = position;
        }

        private void OnColorBlendChanged()
        {
        }

        private bool ShouldSerializeColor() => 
            !this.m_Color.IsEmpty;

        [Browsable(true), Description("Indicates the Color to use in multicolor gradient blend at specified position.")]
        public System.Drawing.Color Color
        {
            get => 
                this.m_Color;
            set
            {
                this.m_Color = value;
                this.OnColorBlendChanged();
            }
        }

        [Description(""), Browsable(true), DefaultValue((float) 0f)]
        public float Position
        {
            get => 
                this.m_Position;
            set
            {
                this.m_Position = value;
                this.OnColorBlendChanged();
            }
        }
    }
}

