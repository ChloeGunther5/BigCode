namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    public class HyperlinkStyle
    {
        private Color _TextColor;
        private Color _BackColor;
        private eHyperlinkUnderlineStyle _UnderlineStyle;

        public HyperlinkStyle()
        {
            this._TextColor = Color.Empty;
            this._BackColor = Color.Empty;
        }

        public HyperlinkStyle(Color textColor, eHyperlinkUnderlineStyle underlineStyle)
        {
            this._TextColor = Color.Empty;
            this._BackColor = Color.Empty;
            this._TextColor = textColor;
            this._UnderlineStyle = underlineStyle;
        }

        public HyperlinkStyle(Color textColor, Color backColor, eHyperlinkUnderlineStyle underlineStyle)
        {
            this._TextColor = Color.Empty;
            this._BackColor = Color.Empty;
            this._TextColor = textColor;
            this._BackColor = backColor;
            this._UnderlineStyle = underlineStyle;
        }

        public Color TextColor
        {
            get => 
                this._TextColor;
            set
            {
                if (this._TextColor != value)
                {
                    this._TextColor = value;
                }
            }
        }

        public Color BackColor
        {
            get => 
                this._BackColor;
            set
            {
                if (this._BackColor != value)
                {
                    this._BackColor = value;
                }
            }
        }

        public eHyperlinkUnderlineStyle UnderlineStyle
        {
            get => 
                this._UnderlineStyle;
            set
            {
                if (this._UnderlineStyle != value)
                {
                    this._UnderlineStyle = value;
                }
            }
        }

        public bool IsChanged =>
            !this._TextColor.IsEmpty || (!this._BackColor.IsEmpty || (this._UnderlineStyle != eHyperlinkUnderlineStyle.None));
    }
}

