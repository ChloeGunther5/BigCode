namespace FastReport.DevComponents.WinForms.Drawing
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    internal abstract class Shape
    {
        private Shape _Content;
        private bool _ClipToBounds;

        protected Shape()
        {
        }

        public abstract void Paint(Graphics g, Rectangle bounds);

        [DefaultValue((string) null)]
        public Shape Content
        {
            get => 
                this._Content;
            set => 
                this._Content = value;
        }

        [DefaultValue(false)]
        public bool ClipToBounds
        {
            get => 
                this._ClipToBounds;
            set => 
                this._ClipToBounds = value;
        }
    }
}

