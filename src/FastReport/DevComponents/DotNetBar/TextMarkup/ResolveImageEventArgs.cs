namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;

    public class ResolveImageEventArgs : EventArgs
    {
        public bool Handled;
        public string Key = "";
        public Image ResolvedImage;
    }
}

